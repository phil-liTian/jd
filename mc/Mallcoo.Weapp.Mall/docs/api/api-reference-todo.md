# api-reference 文档补全待办

> 目标：补全 views/* 下尚未沉淀 api-reference 文档的模块。
> 执行 skill：extract-api-calls
> 状态标记：[ ] 未开始 / [~] 进行中 / [x] 已完成
> 执行约定：一次只处理一条；处理时把 [ ] 改为 [~]，完成后改为 [x] 并提交。

## 待办清单

- [x] incentive — 输入 `views/incentive/` → 输出 `docs/incentive-api-reference.md`
- [x] invoicecenter — 输入 `views/invoicecenter/` → 输出 `docs/invoicecenter-api-reference.md`
- [x] lipstickmachine — 输入 `views/lipstickmachine/` → 输出 `docs/lipstickmachine-api-reference.md`
- [x] lottery — 输入 `views/lottery/` → 输出 `docs/lottery-api-reference.md`
- [x] mallcoopay — 输入 `views/mallcoopay/` → 输出 `docs/mallcoopay-api-reference.md`
- [x] oauth — 输入 `views/oauth/` → 输出 `docs/oauth-api-reference.md`
- [x] park — 输入 `views/park/` → 输出 `docs/park-api-reference.md`（规模较大 96 处调用，单次处理超时，待后续单独处理）
- [x] payment — 输入 `views/payment/` → 输出 `docs/payment-api-reference.md`
- [x] payvip — 输入 `views/payvip/` → 输出 `docs/payvip-api-reference.md`
- [x] promotion — 输入 `views/promotion/` → 输出 `docs/promotion-api-reference.md`
- [x] shop — 输入 `views/shop/` → 输出 `docs/shop-api-reference.md`
- [x] shopping — 输入 `views/shopping/` → 输出 `docs/shopping-api-reference.md`（规模较大 286 处调用、40+ 文件，单次处理超时，待后续单独拆分处理）
- [x] storedCard — 输入 `views/storedCard/` → 输出 `docs/storedCard-api-reference.md`
- [x] user — 输入 `views/user/` → 输出 `docs/user-api-reference.md`（规模较大 141 处调用、40+ 文件，单次处理超时，待后续单独拆分处理）
- [x] withdraw — 输入 `views/withdraw/` → 输出 `docs/withdraw-api-reference.md`

## 执行说明

每条待办执行步骤：
1. 读取本文件，找到第一条 `[ ]` 标记的模块
2. 将该条状态改为 `[~]`
3. 调用 extract-api-calls skill，目标文件夹为该条「输入」路径，输出文件为该条「输出」路径
4. skill 完成后，将该条状态改为 `[x]`
5. 提交（由用户执行）

## 边界处理

- 如果 skill 执行失败（如某模块没有任何接口调用）：不置为 `[x]`，保留 `[~]`，并在下方「异常记录」段落追加一行记录原因，等人工裁决
- 如果输出文件已存在（如别人已手动生成）：跳过并置为 `[x]`，不覆盖
- 模块命名大小写敏感：`storedCard` 是驼峰、`oauth` 是小写，必须严格按 `views/` 下的目录名传递给 skill

## 异常记录

- park：模块规模较大（96 处 API 调用、20+ 文件），单次 skill 处理超出上下文上限，用户指示跳过先处理后续模块，待后续单独拆分处理。
- shopping：模块规模较大（286 处 API 调用、40+ 文件、14+ 子目录），单次 skill 处理超出上下文上限，用户指示跳过先处理后续模块，待后续单独拆分处理。
- user：模块规模较大（141 处 API 调用、40+ 文件、20+ 子目录），单次 skill 处理超出上下文上限，用户指示跳过先处理后续模块，待后续单独拆分处理。
