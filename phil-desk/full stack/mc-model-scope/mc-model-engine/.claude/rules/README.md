# Rules 索引

`.claude/rules/` 下的规范文件，通过 `CLAUDE.md` 的 `@import` 全量注入会话上下文。

## 文件清单

| 文件 | 作用域 | 说明 |
|------|--------|------|
| `directory-structure.md` | 全局 | 模块划分、Contract-Core-Host 三层、包名、命名约定、新功能创建顺序 |
| `database-guidelines.md` | 数据访问 | BaseRepository、Query/Update 规则（按模块区分）、实体设计、分页 |
| `error-handling.md` | 异常/响应 | Service 抛 `BizException`、Controller 包 `success`、GlobalExceptionHandler、CodeEnum 码段 |
| `quality-guidelines.md` | 代码质量 | 简洁性、Early Return、工具类约定（BaseEntityUtil/AsyncUtil/TryUtil/Opt 等）、Review Checklist |
| `logging-guidelines.md` | 日志 | Logger 手动声明、级别选择、必打场景、`{}` 占位符 |
| `redis-guidelines.md` | 缓存 | RedisKeyConstant 常量体系、空值防穿透、key 命名 |
| `config-guidelines.md` | 配置 | application.properties 分组顺序、注释规约、占位符约定 |
| `alibaba-java-guidelines.md` | 命名/语法 | 阿里巴巴泰山版强制规约（命名、常量、集合、并发、控制语句、异常） |
| `karpathy-skills.md` | 行为准则 | LLM 编码通用准则（先想后写、简洁、外科手术式改动、目标驱动、不编造） |
| `pitfalls.md` | 踩坑记录 | auto-learn 机制记录的真实踩坑（含来源日期），非规范复述 |
| `comet-workflow-guard.md` | Comet 工作流 | Native/Classic 需求阶段权限、Hook 约束 |

## 维护原则

- **规范正文写在前 10 个 `*-guidelines.md` / `directory-structure.md`**，pitfalls 只记"踩坑原因 + 来源日期"，不复述规范。
- 新增踩坑追加到 `pitfalls.md` 的 `<!-- auto-learn: rules -->` 块内，格式：`- **[标题]** 现象/原因/正确做法。（来源：YYYY-MM-DD）`。
- 决策记录追加到 `<!-- auto-learn: decisions -->` 块；偏好记录追加到 `<!-- auto-learn: preferences -->` 块。
- 单文件宜精简，避免触发会话初始化时的上下文截断（总量当前约 27K 字符）。
