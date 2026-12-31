---
name: docs/apis 是接口定义入口(按模块分子文件)
description: >-
  项目明确的接口定义统一登记在 docs/apis/，按业务模块拆分子 md 文件（如 gift.md /
  promotion.md），新增/确认接口须先查此目录
type: project
---

接口定义的唯一权威文档位于 `docs/apis/`，按业务模块拆分子文件：

- `docs/apis/api-docs.md`：通用接口总览（如会员卡）
- `docs/apis/gift.md`：积分换礼相关
- `docs/apis/promotion.md`：优惠活动相关
- 其他模块按需新建 `<模块名>.md`

**Why:** 项目约定接口定义统一沉淀在 `docs/apis/`，避免接口散落在代码注释、YAPI、聊天记录中。子文件命名按业务模块（gift/promotion/...），与 `custom/新天地V3/extra/apis/` 下的接口文件一一对应。

**How to apply:**
- 接到「新增/修改/排查」接口需求时，先到 `docs/apis/` 查对应模块的 `.md` 看请求参数、响应字段、调用位置
- 若新接口尚未登记，必须在 `docs/apis/<模块名>.md` 内补全定义（接口路径、请求方式、参数表、响应字段、调用文件位置）
- 不要把接口文档写进代码注释、CLAUDE.md、临时文件——`docs/apis/` 是唯一落点
- 模块无现成 `.md` 时，新建 `docs/apis/<模块名>.md`（参考 gift.md 的章节结构：接口信息 → 请求参数 → 响应数据）