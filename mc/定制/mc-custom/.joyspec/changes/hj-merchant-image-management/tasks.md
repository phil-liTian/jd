# 任务清单：荟聚集团商户图片管理后台接口

## T1 — 新增 MongoDB 文档实体

- [x] 在 `mc-custom-pojo` 的 `com.jd.mallcoo.custom.pojo.mongo.custom.hj` 包下创建 `HJMerchantImage.java`
  - 字段：`MallID`、`MerchantID`、`MerchantName`、`ImageUrl`、`Status`（1/0/-1）、`Remark`、`CreateTime`、`UpdateTime`、`IsDel`
  - 继承项目现有 MongoDB 基类（参考同包下 `HJEmployee.java` 等实体）

## T2 — 新增 Repository（MongoDB 数据访问层）

- [x] 在 `mc-custom-mpcore` 下新增 `HJMerchantImageRepository.java`
  - 实现分页查询（按 MallID、MerchantName 模糊、Status 过滤）
  - 实现按 ID 更新 Status（冻结/删除）

## T3 — 新增契约类（mpcontract）

- [x] 在 `mc-custom-mpcontract` 的 `com.jd.mallcoo.custom.mp.contract` 下 `request/huiju` 子目录中新增：
  - `HJMerchantImagePageRequest.java`（列表查询请求）
  - `HJMerchantImageSaveRequest.java`（保存请求）
  - `HJMerchantImageStatusRequest.java`（状态变更请求）
- [x] 在 `response/huiju` 子目录中新增：
  - `HJMerchantImageResponse.java`（响应 DTO，含 `StatusDesc` 文字描述字段）

## T4 — 新增权限点

- [x] 在 `mc-custom-host-mp` 的 `PermissionList.java` 中新增：
  ```java
  // 荟聚集团 商户图片管理
  public static final String HJ_MerchantImage = "HJMerchantImage";
  public static final String HJ_MerchantImage_Edit = "HJMerchantImageEdit";
  ```

## T5 — HuiJuService 新增业务方法

- [x] 在 `mc-custom-mpcore` 的 `HuiJuService.java` 中新增以下方法：
  - `queryMerchantList(BaseMallIDRequest request)` — 查询商户列表
  - `saveMerchantImage(HJMerchantImageSaveRequest request)` — 保存图片记录
  - `queryMerchantImagePageList(HJMerchantImagePageRequest request)` — 分页查询图片记录
  - `updateMerchantImageStatus(HJMerchantImageStatusRequest request)` — 更新状态（冻结/删除）

## T6 — HuiJuMpController 新增接口

- [x] 在 `mc-custom-host-mp` 的 `HuiJuMpController.java` 中新增以下接口：
  - `POST /HJ/Merchant/GetMerchantList`（权限：`HJ_MerchantImage`）
  - `POST /HJ/Merchant/Image/Save`（权限：`HJ_MerchantImage_Edit`）
  - `POST /HJ/Merchant/Image/PageList`（权限：`HJ_MerchantImage`）
  - `POST /HJ/Merchant/Image/UpdateStatus`（权限：`HJ_MerchantImage_Edit`）
  - 所有方法加 `@ApiOperation` 注解

## 验收标准

- 所有接口返回 `BizResult` 包装格式
- 列表接口支持分页（PageIndex/PageSize）
- 状态变更：Status=0 仅冻结，Status=-1 同时设 `IsDel=true`
- 权限注解正确添加，无权限时返回 1009
- 代码命名符合项目规范（HJ 前缀、PascalCase 路径）