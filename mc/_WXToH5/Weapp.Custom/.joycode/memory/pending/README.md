# 待审学习队列

本目录存放 agent 在会话中捕获的、尚未合并到正式 `memory/` 或 `rules/` 的学习卡。

## 工作流

```
agent 被纠正 / 构建报错 / 发现新坑
        ↓
capture-learning（即时捕获）或 reflect（会话结束批量反思）
        ↓
写入本目录：YYYY-MM-DD-<关键词>.md
        ↓
consolidate-knowledge（定期审核合并）
        ↓
用户确认 → 合并到正式 memory/rules，原卡直接删除
```

## 文件格式

见 `.joycode/skills/capture-learning/SKILL.md` 第 2 节。

## 目录结构

```
pending/
  ├── README.md          ← 本文件
  └── YYYY-MM-DD-xxx.md  ← 待审学习卡
```

## 注意

- 本目录的卡是 **待审** 状态，不保证准确，合并前必须人工审核
- 合并后的卡 **直接删除**，不归档（内容已进入正式库，归档副本是纯重复）
- 不要手动直接改正式 `memory/` 或 `rules/`，统一走 `consolidate-knowledge` skill
