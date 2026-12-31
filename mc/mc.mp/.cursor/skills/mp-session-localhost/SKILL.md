---
name: mp-session-localhost
description: Create a localhost cookie named mp_session to bypass local login when debugging MP pages on localhost. Use when login fails locally, Nexus login blocks dev, or the user asks to set mp_session cookie on localhost.
disable-model-invocation: true
---

# mp-session-localhost

## What this skill does

你可以建一个Skill，当登录不上时，可以在localhost上建一个Cookie，Cookie名为：mp_session，值为78E1067B6400EF77527EBE8F63B3E66BC5A7868185DB3AFE3CECDA91672A68D63A2738E0306DCCBD005F331CDAFAA4859072DC33A73A175D，自然就可以登录上

## Quick start

1. Make sure your local dev server is running (usually `http://localhost:8080/`).
2. Run the cookie setter helper:

```bash
node .cursor/skills/mp-session-localhost/scripts/set-cookie.js
```

3. Open the printed URL in your browser (default `http://localhost:31888/`). It will:
   - set `mp_session` cookie for `localhost`
   - redirect to `http://localhost:8080/`

## Options

- Change target URL:

```bash
node .cursor/skills/mp-session-localhost/scripts/set-cookie.js --target http://localhost:8080/a/home/mall/index?mallID=10008
```

- Change helper port:

```bash
node .cursor/skills/mp-session-localhost/scripts/set-cookie.js --port 31888
```

