
const express = require("express");
const async = require("async");
const { Pool } = require("pg");
const cookieParser = require("cookie-parser");
const path = require("path");

const app = express();
const server = require("http").Server(app);
const io = require("socket.io")(server);


// Validate required environment variables
function requiredEnv(name) {
  const value = process.env[name];

  if (!value) {
    throw new Error(`Missing required environment variable: ${name}`);
  }

  return value;
}


// Application configuration
const appEnv = process.env.APP_ENV || "development";

const port = Number(
  process.env.RESULT_PORT || process.env.PORT || 4000
);


// PostgreSQL configuration
const pool = new Pool({
  host: requiredEnv("DB_HOST"),
  port: Number(process.env.DB_PORT || 5432),
  database: requiredEnv("DB_NAME"),
  user: requiredEnv("DB_USER"),
  password: requiredEnv("DB_PASSWORD")
});


// Handle unexpected errors from idle database clients
pool.on("error", function (err) {
  console.error("Unexpected database pool error:", err.message);
});


// Socket.IO connections
io.on("connection", function (socket) {

  socket.emit("message", {
    text: "Welcome!"
  });

  socket.on("subscribe", function (data) {
    socket.join(data.channel);
  });

});


// Verify database connectivity
async.retry(
  { times: 1000, interval: 1000 },

  function (callback) {

    pool.query("SELECT 1", function (err) {

      if (err) {
        console.error("Waiting for db");
      }

      callback(err);

    });

  },

  function (err) {

    if (err) {
      console.error("Unable to connect to database");
      process.exit(1);
    }

    console.log("Connected to db");

    getVotes();

  }
);


// Retrieve voting results
function getVotes() {

  pool.query(
    "SELECT vote, COUNT(id) AS count FROM votes GROUP BY vote",
    [],
    function (err, result) {

      if (err) {

        console.error("Error performing query:", err.message);

      } else {

        const votes = collectVotesFromResult(result);

        io.sockets.emit(
          "scores",
          JSON.stringify(votes)
        );

      }

      setTimeout(getVotes, 1000);

    }
  );

}


// Convert database results into voting totals
function collectVotesFromResult(result) {

  const votes = {
    a: 0,
    b: 0
  };

  result.rows.forEach(function (row) {

    if (row.vote === "a" || row.vote === "b") {
      votes[row.vote] = parseInt(row.count, 10);
    }

  });

  return votes;

}


// Express middleware
app.use(cookieParser());

app.use(
  express.urlencoded({
    extended: false
  })
);

app.use(
  express.static(
    path.join(__dirname, "views")
  )
);


// Application endpoint
app.get("/", function (req, res) {

  res.sendFile(
    path.join(__dirname, "views", "index.html")
  );

});


// ------------------------------------------
// Kubernetes Health Endpoints
// ------------------------------------------

app.get("/health/startup", (req, res) => {
    res.status(200).json({
        service: "result",
        status: "started"
    });
});


app.get("/health/live", (req, res) => {
    res.status(200).json({
        service: "result",
        status: "alive"
    });
});


app.get("/health/ready", async (req, res) => {
    try {
        await pool.query("SELECT 1 FROM votes LIMIT 1");

        res.status(200).json({
            service: "result",
            status: "ready",
            database: "available"
        });

    } catch (error) {
        res.status(503).json({
            service: "result",
            status: "not_ready",
            database: "unavailable"
        });
    }
});

// Start HTTP server
server.listen(port, "0.0.0.0", function () {

  console.log(`Environment: ${appEnv}`);
  console.log(`App running on port ${port}`);

});
