# api-reference 文档补全待办清单 - 设计文档

> 创建日期：2026-08-06
> 模块：Mallcoo.Weapp.Mall
> 范围：为 `views/*` 下尚未沉淀 api-reference 文档的模块生成接口调用清单

## 背景与目标

项目 `views/` 下共有 33 个业务子模块（剔除根目录），`docs/` 下已沉淀 18 份 `*-api-reference.md` 接口调用清单。剩余 15 个模块尚未生成对应文档。

本设计输出一份可被 skill 遍历执行的待办清单，让 `extract-api-calls` skill 按"一条一条"的方式补全缺失文档。

## 范围

**包含**：
- 在 `docs/api-reference-todo.md` 中列出 15 个缺失模块的待办
- 定义清单文件的结构、状态机、执行约定
- 定义 skill 读取清单与执行单条待办的接口契约

**不包含**：
- 修改已有 18 份 api-reference 文档
- 重构 `views/` 下任何代码
- 接口字段准确性的人工复核（后续单独工作）

## 现状对照

已有文档的模块（18 个）：
activity、article、cinema、comment、commonPackage、consumeAssistant、consumeAssistant2、content、coupon、general、gift、giftbag、goldtransition、home、identity、index、mix、tuan

缺失文档的模块（15 个，按字母序）：
incentive、invoicecenter、lipstickmachine、lottery、mallcoopay、oauth、park、payment、payvip、promotion、shop、shopping、storedCard、user、withdraw

## 文件位置与命名

| 用途 | 路径 |
|------|------|
| 待办清单文件 | `docs/api-reference-todo.md` |
| 设计文档（本文件） | `docs/superpowers/specs/2026-08-06-api-reference-todo-design.md` |
| 后续生成的接口文档 | `docs/<module>-api-reference.md` |

**命名约定**：
- 待办清单文件名固定为 `api-reference-todo.md`
- 生成的接口文档严格按 `views/` 下的目录名命名（驼峰保留、小写保留），仅去掉路径分隔符，不加额外前缀
- 例外：`views/consumeAssistant2.0/` 目录名带 `.0`，文档名约定为 `consumeAssistant2-api-reference.md`（去掉 `.0`）。本次缺失清单不含此模块，但写明以防未来再遇

## 待办清单文件结构

`docs/api-reference-todo.md` 的骨架：

```markdown
# api-reference 文档补全待办

> 目标：补全 views/* 下尚未沉淀 api-reference 文档的模块。
> 执行 skill：extract-api-calls
> 状态标记：[ ] 未开始 / [~] 进行中 / [x] 已完成
> 执行约定：一次只处理一条；处理时把 [ ] 改为 [~]，完成后改为 [x] 并提交。

## 待办清单

- [ ] incentive — 输入 `views/incentive/` → 输出 `docs/incentive-api-reference.md`
- [ ] invoicecenter — 输入 `views/invoicecenter/` → 输出 `docs/invoicecenter-api-reference.md`
- [ ] lipstickmachine — 输入 `views/lipstickmachine/` → 输出 `docs/lipstickmachine-api-reference.md`
- [ ] lottery — 输入 `views/lottery/` → 输出 `docs/lottery-api-reference.md`
- [ ] mallcoopay — 输入 `views/mallcoopay/` → 输出 `docs/mallcoopay-api-reference.md`
- [ ] oauth — 输入 `views/oauth/` → 输出 `docs/oauth-api-reference.md`
- [ ] park — 输入 `views/park/` → 输出 `docs/park-api-reference.md`
- [ ] payment — 输入 `views/payment/` → 输出 `docs/payment-api-reference.md`
- [ ] payvip — 输入 `views/payvip/` → 输出 `docs/payvip-api-reference.md`
- [ ] promotion — 输入 `views/promotion/` → 输出 `docs/promotion-api-reference.md`
- [ ] shop — 输入 `views/shop/` → 输出 `docs/shop-api-reference.md`
- [ ] shopping — 输入 `views/shopping/` → 输出 `docs/shopping-api-reference.md`
- [ ] storedCard — 输入 `views/storedCard/` → 输出 `docs/storedCard-api-reference.md`
- [ ] user — 输入 `views/user/` → 输出 `docs/user-api-reference.md`
- [ ] withdraw — 输入 `views/withdraw/` → 输出 `docs/withdraw-api-reference.md`

## 执行说明

每条待办执行步骤：
1. 读取本文件，找到第一条 `[ ]` 标记的模块
2. 将该条状态改为 `[~]`
3. 调用 extract-api-calls skill，目标文件夹为该条「输入」路径，输出文件为该条「输出」路径
4. skill 完成后，将该条状态改为 `[x]`
5. 提交（由用户执行）
```

### 设计要点

- **状态机三态**：`[ ]` 未开始 / `[~]` 进行中 / `[x]` 已完成。三态让 skill 能定位"下一条该做什么"，并避免重复执行
- **每条自包含**：输入路径 + 输出文件名都写明，skill 不需要查别处
- **顺序**：字母序 a-z，简单可预测
- **执行说明**放在清单下方，让遍历逻辑显式可读

## skill 执行接口契约

**入口契约**（skill 读取清单后该做什么）：

1. **读取** `docs/api-reference-todo.md`
2. **定位** 第一条状态为 `[ ]` 的待办
3. **置为 `[~]`** 并保存文件（标记进行中，避免重复执行）
4. **解析** 该条目的「输入路径」与「输出文件名」
5. **调用** `extract-api-calls` skill，参数：
   - `target_folder` = 输入路径
   - `output_file` = 输出路径
6. **校验** 输出文件已生成且非空
7. **置为 `[x]`** 并保存文件
8. **停止**，等待下一轮调用处理下一条

### 遍历方式

执行方可选以下三种之一：
- **手动逐条**：每次跟 skill 说"处理下一条待办"，重复 15 次
- **/loop 自驱**：`/loop 处理 docs/api-reference-todo.md 中的下一条 [ ] 待办`，skill 自驱到清单清空
- **subagent 批处理**：用 `superpowers:subagent-driven-development` 一次性把 15 条派给 subagent 队列

### 边界处理

- 如果 skill 执行失败（如某模块没有任何接口调用）：不置为 `[x]`，保留 `[~]`，并在文件末尾追加 `## 异常记录` 段落记录原因，等人工裁决
- 如果输出文件已存在（如别人已手动生成）：跳过并置为 `[x]`，不覆盖
- 模块命名大小写敏感：`storedCard` 是驼峰、`oauth` 是小写，必须严格按 `views/` 下的目录名传递给 skill，不能改写

## 验收标准

1. `docs/api-reference-todo.md` 存在且 15 条待办全部为 `[x]`
2. `docs/` 下对应 15 个 `<module>-api-reference.md` 文件均存在且非空
3. 每个生成的文档符合 `extract-api-calls` skill 的格式规范（二级标题、列表项、`---` 分隔）
4. 抽查 1-2 份文档，与 `views/<module>/` 下的实际接口调用一致

## 后续工作

本设计落地后：
- 立即可执行：创建 `docs/api-reference-todo.md`
- 后续执行：按上述遍历方式逐条调用 `extract-api-calls` skill 补全 15 份文档
- 长期：本清单文件清空后可保留作为模板，未来新增模块时复制一份再次启用
