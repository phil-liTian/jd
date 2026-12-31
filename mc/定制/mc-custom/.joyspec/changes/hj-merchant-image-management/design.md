# 设计方案：荟聚集团商户图片管理后台接口

## 架构层级

遵循现有 MPAPI 分层规范：

```
mc-custom-host-mp       → HuiJuMpController（新增4个接口）
mc-custom-mpcore        → HuiJuService（新增4个方法）
mc-custom-mpcontract    → 新增 Request/Response DTO（huiju 子目录）
mc-custom-pojo          → 新增 HJMerchantImage（MongoDB 文档）
```

## 数据流

```
后台管理员
    │
    ├─ GET 商户列表 ──→ /HJ/Merchant/GetMerchantList
    │                       └→ HuiJuService.queryMerchantList()
    │                               └→ 调用 ClientUser / CustomClient 获取商户数据
    │
    ├─ 上传图片 ──────→ /HJ/Merchant/Image/Save
    │                       └→ HuiJuService.saveMerchantImage()
    │                               └→ 写入 MongoDB: HJMerchantImage
    │
    ├─ 查询记录 ──────→ /HJ/Merchant/Image/PageList
    │                       └→ HuiJuService.queryMerchantImagePageList()
    │                               └→ 读取 MongoDB: HJMerchantImage（分页）
    │
    └─ 状态变更 ──────→ /HJ/Merchant/Image/UpdateStatus
                            └→ HuiJuService.updateMerchantImageStatus()
                                    └→ 更新 MongoDB: HJMerchantImage.Status
```

## 数据模型设计

### MongoDB 文档：HJMerchantImage

```
集合名：hj_merchant_image
包路径：com.jd.mallcoo.custom.pojo.mongo.custom.hj

字段：
  - _id         : Long（自增，复用 AutoIncrementedRepository）
  - MallID      : Long（商场ID）
  - MerchantID  : String（商户ID）
  - MerchantName: String（商户名称）
  - ImageUrl    : String（图片地址）
  - Status      : Integer（1=正常, 0=冻结, -1=删除）
  - Remark      : String（备注，可选）
  - CreateTime  : LocalDateTime
  - UpdateTime  : LocalDateTime
  - IsDel       : Boolean（逻辑删除标记，配合 Status=-1 使用）
```

## 契约设计（mpcontract/huiju 子目录）

### HJMerchantImagePageRequest（分页查询）
```
- MallID       : Long（必须）
- MerchantName : String（可选，模糊搜索）
- Status       : Integer（可选，过滤状态）
- PageIndex    : int
- PageSize     : int
```

### HJMerchantImageSaveRequest（保存）
```
- MallID       : Long（必须）
- MerchantID   : String（必须）
- MerchantName : String（必须）
- ImageUrl     : String（必须，图片URL）
- Remark       : String（可选）
```

### HJMerchantImageStatusRequest（状态变更）
```
- Id     : Long（必须）
- MallID : Long（必须）
- Status : Integer（必须：0=冻结, -1=删除）
```

### HJMerchantImageResponse（响应DTO）
```
- Id           : Long
- MallID       : Long
- MerchantID   : String
- MerchantName : String
- ImageUrl     : String
- Status       : Integer
- StatusDesc   : String（状态描述文字）
- Remark       : String
- CreateTime   : LocalDateTime
- CreateTimeStr: String
```

## 接口设计

### 1. 获取商户列表
- **路径**：`POST /HJ/Merchant/GetMerchantList`
- **权限**：`@CheckPermission(PermissionList.HJ_MerchantImage)`
- **入参**：`BaseMallIDRequest`（含商场ID + 可选商户名称关键字）
- **出参**：`BizResult<List<HJMerchantDto>>`
- **说明**：复用 `clientUser` 或 `customClient` 的商户查询能力

### 2. 保存商户图片
- **路径**：`POST /HJ/Merchant/Image/Save`
- **权限**：`@CheckPermission(PermissionList.HJ_MerchantImage_Edit)`
- **入参**：`HJMerchantImageSaveRequest`
- **出参**：`BizResult<Boolean>`

### 3. 查询图片记录列表
- **路径**：`POST /HJ/Merchant/Image/PageList`
- **权限**：`@CheckPermission(PermissionList.HJ_MerchantImage)`
- **入参**：`HJMerchantImagePageRequest`
- **出参**：`BizResult<Pager<HJMerchantImageResponse>>`

### 4. 更新记录状态（冻结/删除）
- **路径**：`POST /HJ/Merchant/Image/UpdateStatus`
- **权限**：`@CheckPermission(PermissionList.HJ_MerchantImage_Edit)`
- **入参**：`HJMerchantImageStatusRequest`
- **出参**：`BizResult<Boolean>`
- **状态规则**：Status=0（冻结），Status=-1（删除，同时设 IsDel=true）

## 权限点（PermissionList）

```java
// 荟聚集团 商户图片管理
public static final String HJ_MerchantImage = "HJMerchantImage";
public static final String HJ_MerchantImage_Edit = "HJMerchantImageEdit";
```

## 关键依赖

- 商户列表数据源：`CustomClient` 或 `ClientUser`（沿用已有封装，待确认具体方法）
- MongoDB 操作：继承 `BaseRepository`，实现分页与条件查询
- 分页模型：`com.jd.mallcoo.custom.mp.contract.base.Pager<T>`