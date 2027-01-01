from flask import Flask, render_template, request, make_response, g, jsonify
from redis import Redis
import os
import socket
import random
import json
import logging


# Application configuration
APP_ENV = os.getenv("APP_ENV", "development")

OPTION_A = os.getenv("OPTION_A", "Cats")
OPTION_B = os.getenv("OPTION_B", "Dogs")

VOTE_PORT = int(os.getenv("VOTE_PORT", "80"))

# Redis configuration
REDIS_HOST = os.environ["REDIS_HOST"]
REDIS_PORT = int(os.getenv("REDIS_PORT", "6379"))
REDIS_DB = int(os.getenv("REDIS_DB", "0"))

hostname = socket.gethostname()

app = Flask(__name__)


# Logging configuration
gunicorn_error_logger = logging.getLogger("gunicorn.error")
app.logger.handlers.extend(gunicorn_error_logger.handlers)
app.logger.setLevel(logging.INFO)


# Redis connection
def get_redis():
    if not hasattr(g, "redis"):
        g.redis = Redis(
            host=REDIS_HOST,
            port=REDIS_PORT,
            db=REDIS_DB,
            socket_timeout=5
        )

    return g.redis


# Release Redis resources
@app.teardown_appcontext
def close_redis(exception=None):
    redis = g.pop("redis", None)

    if redis is not None:
        redis.close()


# Voting endpoint
@app.route("/", methods=["POST", "GET"])
def hello():

    voter_id = request.cookies.get("voter_id")

    if not voter_id:
        voter_id = hex(random.getrandbits(64))[2:-1]

    vote = None

    if request.method == "POST":

        vote = request.form.get("vote")

        if vote not in ("a", "b"):
            return "Invalid voting option", 400

        redis = get_redis()

        app.logger.info("Received vote for %s", vote)

        data = json.dumps({
            "voter_id": voter_id,
            "vote": vote
        })

        redis.rpush("votes", data)

    resp = make_response(
        render_template(
            "index.html",
            option_a=OPTION_A,
            option_b=OPTION_B,
            hostname=hostname,
            vote=vote
        )
    )

    resp.set_cookie(
        "voter_id",
        voter_id,
        httponly=True,
        samesite="Lax"
    )

    return resp


# ------------------------------------------
# Kubernetes Health Endpoints
# ------------------------------------------

@app.route("/health/startup", methods=["GET"])
def startup_health():
    return jsonify({
        "service": "vote",
        "status": "started"
    }), 200


@app.route("/health/live", methods=["GET"])
def liveness_health():
    return jsonify({
        "service": "vote",
        "status": "alive"
    }), 200


@app.route("/health/ready", methods=["GET"])
def readiness_health():
    try:
        with Redis(
            host=REDIS_HOST,
            port=REDIS_PORT,
            db=REDIS_DB,
            socket_connect_timeout=1,
            socket_timeout=1
        ) as health_redis:

            if health_redis.ping():
                return jsonify({
                    "service": "vote",
                    "status": "ready",
                    "redis": "available"
                }), 200

    except RedisError:
        pass

    return jsonify({
        "service": "vote",
        "status": "not_ready",
        "redis": "unavailable"
    }), 503


if __name__ == "__main__":
    app.run(
        host="0.0.0.0",
        port=VOTE_PORT,
        debug=False,
        threaded=True
    )
