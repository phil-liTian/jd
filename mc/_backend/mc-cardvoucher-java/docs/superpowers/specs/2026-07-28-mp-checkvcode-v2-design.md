# 后台 CheckVCode V2 设计（CardVoucher/V2/checkvcode）

## 目标

在后台站点 `CardVoucherV2Controller` 新增券核销前校验接口，逻辑参考
V1 `CardVoucherController.checkVCode`（调用 coupon-api `CheckVCode`），
出参按产品 UE「券核销 → 点击校验」展示内容组装。

## 决策

- 路径：`POST CardVoucher/V2/checkvcode`
- 入参 JSON：`{ "vCode": "..." }`
- `NodeIDList`：前端不传，后端从当前登录账号 `orgIdList` 自动带入
- 出参：新建 MP 专用 `CheckVCodeV2Response`（按 UE 字段），不透传
  coupon-api `CheckVCodeModel`
- 暂不加 `@CheckPermission`
- 架构：Controller 薄封装 + `CheckVCodeV2Service`（方案 1）

## 接口

`POST CardVoucher/V2/checkvcode`

### 入参 `CheckVCodeV2Request`

| 字段 | 类型 | 说明 |
|------|------|------|
| vCode | String | 券码，必填 |

### 出参 `BizResult<CheckVCodeV2Response>`

#### 券信息

| UE 字段 | 出参字段 | 来源 |
|--------|---------|------|
| 券模板编号 | ruleNo | CardVoucherRuleV2.ruleNo（按 api 回的 cardVoucherRuleID 查） |
| 券码来源 | isThirdVCode + codeSource | 布尔值原样返回；文案按 isThirdVCode →「内部券」/「三方券」 |
| 券模板创建方 | createNodeName | 模板 createNodeName |
| 三方名 | tprName | 模板 tprName，无则 "-" |
| 券类型 | type + typeName | api couponInfos 匹配券 type |
| 券名称 | name | api CheckVCodeModel.name |
| 券码 | vCode | 入参/匹配券 |
| 券状态 | state | 匹配券 state |
| 券说明信息 | desc | api CheckVCodeModel.desc |
| 券码有效期 | enableTime / overdueTime | 匹配券 |
| 可用时段 | usePartTime | api usePartTime |

#### 用户信息

| UE 字段 | 出参字段 | 来源 |
|--------|---------|------|
| 用户昵称 | nickName | 匹配券 |
| 用户手机号 | mobile | 匹配券 |
| UID | userID | 匹配券 |

#### 核销信息（校验态）

| UE 字段 | 出参字段 | 来源 |
|--------|---------|------|
| 券使用状态 | useState | 匹配券 |
| 同模板用户剩余可用张数 | availableCount | couponInfos.size() |
| 可选核销主体 | nodeList | api 交集节点 |
| 核销业务 | useSourceName | 固定「后台核销」 |
| 核销人账号 | operatorAccount | 当前登录用户 `CMSUserDTO.getName()` |
| 相关可用券码 | relatedVCodes | couponInfos 的 vCode 列表 |

**前端自管（本接口不返回最终值）**：核销数量、当前选中核销主体、
核销方类型、核销时间（校验态展示「待核销」）。

## 调用链

1. `CardVoucherV2Controller.checkVCode` → `CheckVCodeV2Service.checkVCode(req)`
2. Service 取 `AuthContextUtil.getCurrentUser().getOrgIdList()`
3. `vCode` 空或 `orgIdList` 空 → 参数错误
4. 组装 `CheckVCodeParam(vCode, nodeIDList=orgIdList)`，调用
   `CouponClient.checkVCode`
5. coupon-api 非成功 → 透传 code/message
6. 成功：按 `cardVoucherRuleID` 查 `CardVoucherRuleV2`，组装 UE 出参

## 错误处理

| 场景 | 行为 |
|------|------|
| vCode 为空 | BizResult 参数错误 |
| 未登录或 orgIdList 空 | 参数错误 |
| coupon-api 失败（含 626/641 等） | 透传 api code + message |
| api 成功但 couponInfos 空 | 数据异常失败 |
| 查不到模板 | 软降级：模板字段用 "-" / null，其余仍返回 |

## 边界

- vCode trim 并去掉空格后再调 api
- 匹配券：优先 couponInfos 中 vCode 等于入参者，否则取第一张
- availableCount / relatedVCodes 受 coupon-api `check_vcode_api_maxdata` 上限约束
- nodeList 原样透传 api 交集结果
- 本接口不传 changeChannel

## 文件清单

| 文件 | 动作 |
|------|------|
| `mc-cardvoucher-contractmodel/.../mp/verification/CheckVCodeV2Request.java` | 新建 |
| `mc-cardvoucher-contractmodel/.../mp/verification/CheckVCodeV2Response.java` | 新建 |
| `mc-cardvoucher-mp-service/.../use/CheckVCodeV2Service.java` | 新建 |
| `mc-cardvoucher-mp-website/.../CardVoucherV2Controller.java` | 增加 checkvcode |

## 不变项

- 不修改 coupon-api `CheckVCode` 核心逻辑
- 不在本接口执行真正核销（Use）
- 不加权限注解（后续按需补）

## 测试要点

- 合法券码 + 账号节点有交集 → 成功，UE 字段齐
- 账号节点无交集 → 透传 641
- 空券码 / 无 org → 参数错误
- 同模板多张可用 → availableCount、relatedVCodes 正确
