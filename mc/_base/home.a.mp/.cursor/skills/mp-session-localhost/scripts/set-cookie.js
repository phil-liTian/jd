#!/usr/bin/env node
/**
 * Minimal localhost cookie setter.
 *
 * Why this exists:
 * - Cookies ignore port, so a Set-Cookie from localhost:31888 applies to localhost:8080 too.
 * - This avoids having to edit browser cookies manually.
 */

const http = require("http");
const { URL } = require("url");

const MP_SESSION_VALUE =
  "78E1067B6400EF77527EBE8F63B3E66BC5A7868185DB3AFE3CECDA91672A68D63A2738E0306DCCBD005F331CDAFAA4859072DC33A73A175D";

function parseArgs(argv) {
  const args = { port: 31888, target: "http://localhost:8080/" };
  for (let i = 2; i < argv.length; i++) {
    const a = argv[i];
    if (a === "--port" && argv[i + 1]) {
      args.port = Number(argv[++i]);
    } else if (a === "--target" && argv[i + 1]) {
      args.target = argv[++i];
    }
  }
  return args;
}

const { port, target } = parseArgs(process.argv);

let targetUrl;
try {
  targetUrl = new URL(target);
} catch (e) {
  console.error(`Invalid --target URL: ${target}`);
  process.exit(1);
}

const server = http.createServer((req, res) => {
  if (!req.url || req.url === "/favicon.ico") {
    res.statusCode = 204;
    return res.end();
  }

  // Cookie for localhost. Keep it simple; no Domain attribute needed.
  const cookie = [
    `mp_session=${MP_SESSION_VALUE}`,
    "Path=/",
    "SameSite=Lax",
  ].join("; ");

  res.statusCode = 302;
  res.setHeader("Set-Cookie", cookie);
  res.setHeader("Location", targetUrl.toString());
  res.setHeader("Content-Type", "text/plain; charset=utf-8");
  res.end("mp_session cookie set for localhost. Redirecting...");
});

// Bind to all local interfaces so both IPv4 (127.0.0.1) and IPv6 (::1) work.
// Some Windows setups resolve `localhost` to ::1 first, which would fail if we only bind IPv4.
server.listen(port, () => {
  console.log("");
  console.log("mp_session localhost cookie helper running:");
  console.log(`  Open: http://localhost:${port}/`);
  console.log(`  Then you will be redirected to: ${targetUrl.toString()}`);
  console.log("");
});

server.on("error", err => {
  console.error("Failed to start cookie helper:", err);
  process.exit(1);
});

