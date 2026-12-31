---
name: mining-sessions
description: 扫描 pi / Claude Code / JC 的历史会话，自动挖掘纠正、报错、重复犯错的模式，输出候选学习卡和频次报告。触发词：挖掘会话、session mining、分析历史、找纠正模式、会话挖掘、提取经验、mining-sessions、看看最近犯了哪些错。
---

# 会话挖掘（mining-sessions）

## 0. 一句话定位

扫描 pi / Claude Code / JC 三个 agent 的历史会话 JSONL，自动提取被纠正、构建报错、重复犯错的模式，按频次排序输出候选学习卡，供 `consolidate-knowledge` 审核合并。

**核心原则**：从真实历史中提取高频问题，比单次反思覆盖面更广、更客观。

## 1. 何时触发

- 用户说"挖掘会话" / "分析历史" / "找纠正模式" / "看看最近犯了哪些错"
- 定期维护时（建议每 2 周跑一次）
- `consolidate-knowledge` 合并前想先看全局模式
- 感觉 agent 最近总犯同类错误，想找根因

## 2. 使用流程

### 基本用法

```bash
# 扫描近 30 天所有 agent 的 weapp 项目会话，输出摘要 + 候选学习卡
python3 .joycode/skills/mining-sessions/scripts/mine_sessions.py --days 30

# 只看 pi 的会话
python3 .joycode/skills/mining-sessions/scripts/mine_sessions.py --days 30 --agent pi

# 输出 JSON（便于后续自动化处理）
python3 .joycode/skills/mining-sessions/scripts/mine_sessions.py --days 30 --output json

# 只输出候选学习卡（不含统计摘要）
python3 .joycode/skills/mining-sessions/scripts/mine_sessions.py --days 30 --output cards
```

### 参数

| 参数 | 默认 | 说明 |
|---|---|---|
| `--days N` | 30 | 扫描近 N 天的会话 |
| `--agent` | all | `pi` / `claude` / `jc` / `all` |
| `--output` | summary | `summary`（摘要+候选卡）/ `cards`（仅候选卡）/ `json`（机读） |
| `--project` | weapp | 只扫 cwd 含此关键词的会话 |
| `--write-pending` | 关 | 加上则直接把候选卡写入 `pending/`（默认只输出不写） |

### 输出内容

**summary 模式输出两部分：**

1. **频次报告**：按纠正类型和关键词分组，统计出现次数，高频项标红
2. **候选学习卡**：每个高频纠正点生成一张结构化学习卡预览

## 3. 挖掘维度

| 维度 | 信号 | 提取方式 |
|---|---|---|
| 用户纠正 | "不对"/"应该是"/"错了"/"别这样"/"no"/"wrong" | 用户消息关键词匹配 + 上下文窗口 |
| 构建报错 | "eslint"/"error"/"failed"/"typecheck"/exit 1 | 工具输出中匹配 |
| 重复犯错 | 同类纠正在多次会话出现 | 跨会话关键词聚类 |
| 规则缺口 | 高频纠正但 rules 未覆盖 | 与 `.joycode/rules/` 比对 |

## 4. 与其他 skill 的关系

```
capture-learning    ← 单次即时捕获（点状）
reflect             ← 单次会话反思（面状）
mining-sessions     ← 跨会话历史挖掘（全局）  ← 本 skill
       ↓
consolidate-knowledge ← 审核合并（固化）
```

## 5. Quick Reference

| 操作 | 命令 |
|---|---|
| 扫描近 30 天 | `python3 .joycode/skills/mining-sessions/scripts/mine_sessions.py --days 30` |
| 只看 pi | `--agent pi` |
| 输出 JSON | `--output json` |
| 直接写 pending | `--write-pending`（谨慎，建议先 summary 预览） |

## 6. Common Mistakes

- 不加 `--days` 扫全部历史 → 会很慢，建议限定近 30-90 天
- 直接 `--write-pending` 不先预览 → ❌ 先 `--output summary` 预览再决定
- 期望 100% 准确 → 脚本是候选提取，仍需 `consolidate-knowledge` 人工审核
- 忽略低频但高价值的纠正 → 频次不是唯一标准，`--output cards` 逐条看
