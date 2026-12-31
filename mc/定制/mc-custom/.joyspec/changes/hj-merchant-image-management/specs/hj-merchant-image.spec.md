# Spec Delta: 荟聚集团商户图片管理

## ADDED Requirements

### Requirement: 商户列表读取

后台管理员可查询指定商场下的商户列表，用于选择绑定图片的目标商户。

#### Scenario: 正常查询商户列表
- Given 管理员拥有 `HJ_MerchantImage` 权限
- When 调用 `POST /HJ/Merchant/GetMerchantList`，传入有效 `MallID`
- Then 返回该商场下的商户列表，每条含 `MerchantID`、`MerchantName`

#### Scenario: 无权限拒绝访问
- Given 管理员不具备 `HJ_MerchantImage` 权限
- When 调用商户列表接口
- Then 返回 HTTP 响应码 1009（无权限）

---

### Requirement: 商户图片上传并入库

管理员选择商户后，可上传图片 URL，系统将商户ID、商户名称、图片地址作为一条记录写入 MongoDB。

#### Scenario: 成功保存商户图片
- Given 管理员拥有 `HJ_MerchantImage_Edit` 权限
- When 调用 `POST /HJ/Merchant/Image/Save`，传入 `MallID`、`MerchantID`、`MerchantName`、`ImageUrl`
- Then 数据库新增一条状态为 `1`（正常）的 `HJMerchantImage` 记录，返回 `true`

#### Scenario: 必填参数缺失时拒绝保存
- Given 请求缺少 `MerchantID` 或 `ImageUrl`
- When 调用保存接口
- Then 返回业务异常，提示参数不完整

---

### Requirement: 商户图片记录列表查询

管理员可分页查询商户图片记录，支持按商户名称模糊搜索和按状态过滤。

#### Scenario: 分页查询全部记录
- Given 管理员拥有 `HJ_MerchantImage` 权限
- When 调用 `POST /HJ/Merchant/Image/PageList`，传入 `MallID`、`PageIndex`、`PageSize`
- Then 返回分页数据，每条记录含 `Id`、`MerchantName`、`ImageUrl`、`Status`、`StatusDesc`、`CreateTimeStr`

#### Scenario: 按商户名称模糊搜索
- Given 传入 `MerchantName` 关键字
- When 调用列表接口
- Then 仅返回商户名称包含关键字的记录

#### Scenario: 按状态过滤
- Given 传入 `Status=0`（冻结）
- When 调用列表接口
- Then 仅返回状态为冻结的记录

---

### Requirement: 商户图片记录状态管理（冻结/删除）

管理员可对已有图片记录进行冻结或删除操作。

#### Scenario: 冻结图片记录
- Given 管理员拥有 `HJ_MerchantImage_Edit` 权限，且记录当前状态为正常（Status=1）
- When 调用 `POST /HJ/Merchant/Image/UpdateStatus`，传入 `Id`、`MallID`、`Status=0`
- Then 记录状态更新为 `0`（冻结），返回 `true`

#### Scenario: 删除图片记录
- Given 管理员拥有 `HJ_MerchantImage_Edit` 权限
- When 调用 `POST /HJ/Merchant/Image/UpdateStatus`，传入 `Id`、`MallID`、`Status=-1`
- Then 记录状态更新为 `-1`（删除），`IsDel` 标记置为 `true`，返回 `true`

#### Scenario: 记录不存在时操作失败
- Given 传入的 `Id` 在数据库中不存在
- When 调用状态变更接口
- Then 返回业务异常，提示记录不存在

#### Scenario: 无权限拒绝操作
- Given 管理员不具备 `HJ_MerchantImage_Edit` 权限
- When 调用状态变更接口
- Then 返回 1009（无权限）