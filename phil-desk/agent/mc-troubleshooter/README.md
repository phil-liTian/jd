# mc-troubleshooter

商场排障助手 MVP——对话型 agent，帮助开发和运维排查问题。

## 架构

- 后端：Python 3.11+ / FastAPI / Anthropic SDK（走代理调 glm-5.2）/ Motor / MongoDB
- 前端：React 18 / TypeScript / Vite / Zustand / Tailwind CSS
- DB：MongoDB（localhost:27017，库名 mc-troubleshooter）

## 目录

```
mc-troubleshooter/
├── backend/      # FastAPI 后端
├── frontend/     # React 前端
└── docs/         # 设计文档与实施计划
```

## 启动

### 后端

```bash
cd backend
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
cp .env.example .env  # 填入真实凭证
uvicorn app.main:app --reload --port 8000
```

### 前端

```bash
cd frontend
npm install
npm run dev
```

## 文档

- [设计文档](docs/superpowers/specs/2026-08-05-mc-troubleshooter-design.md)
- [实施计划](docs/superpowers/plans/2026-08-05-mc-troubleshooter.md)
