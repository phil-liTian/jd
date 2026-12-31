# 活动收藏接口文档

**最后更新：** 2026-07-22
**模块：** 活动收藏
**控制器：** `ActivityController`（路由前缀 `[Route("[controller]/[action]")]` → `Activity/`）
**相关文件：**
- 控制器：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/ActivityController.cs`（`#region 活动收藏`）
- 服务：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActivityFavoriteService.cs`
- 仓储：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/ActivityFavoriteRepo.cs`
- 契约模型：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/ActivityFavoriteModel.cs`

---

## 一、通用约定

### 1.1 请求约定

- **HTTP 方法：** 全部为 `POST`
- **Content-Type：** `application/json`（也兼容 `text/plain`、`text/html`，详见 `Program.cs` 的 `AddTextFormatters`）
- **请求体：** JSON 对象，字段名**大小写敏感**，按 C# 模型属性名原样输出（`DefaultContractResolver`，PascalCase）
- **模型校验：** 已关闭 ASP.NET Core 的自动模型校验（`SuppressModelStateInvalidFilter = true`），枚举值不存在等不会自动返回 400，由业务代码自行校验

### 1.2 鉴权约定

- 标注 `[CheckUserToken]` 的接口为**需登录接口**
- 客户端需在请求中携带用户 Token（`UserToken`，通常置于请求头）；过滤器 `CheckUserTokenAttribute` 通过 `UserAuthClient.GetUIDByTokenAsync` 解析出当前用户 `UID` 并注入到 `BaseApiController.UID`
- **Token 无效 / 过期：** 抛出 `UserTokenErrorException`，由 `CustomExceptionAttribute` 拦截并返回 `BaseApiController.UserTokenError()`（即 `CodeEnum.UserTokenError` 对应的错误响应），客户端应引导用户重新登录

### 1.3 响应约定

所有响应均为 `ResponseModel` / `ResponseModel<TData>` 结构，序列化后 JSON 字段如下（见 `ResponseModel.cs` 的 `[DataMember]` 标注，且 `NullValueHandling.Ignore` 会**省略值为 null 的字段**）：

| JSON 字段 | C# 属性 | 类型 | 说明 |
|-----------|---------|------|------|
| `m` | `Code` | int | 状态码，见下表 |
| `e` | `Message` | string | 提示信息 |
| `d` | `Data` | object/array | 业务数据（仅 `ResponseModel<TData>` 携带；`ResponseModel` 无 `d`） |

> 注：由于使用 `DefaultContractResolver`，C# 属性名（如 `TotalCount`、`ID`、`Name`）在 JSON 中保持原样大小写；仅 `Code`/`Message`/`Data` 三个基类字段因 `[DataMember(Name=...)]` 被序列化为 `m`/`e`/`d`。日期统一格式 `yyyy/MM/dd HH:mm:ss`。

### 1.4 状态码（CodeEnum，节选）

| Code | 枚举 | 说明 |
|------|------|------|
| 1 | `Success` | 成功（`ResponseModel` 构造默认值） |
| -1 | `Error` | 未知异常 / 通用失败 |
| 2 | `ParamsError` | 参数异常 |
| - | `UserTokenError` | 用户 Token 无效（未登录 / 登录过期，具体数值由框架定义） |

---

## 二、接口列表

| 接口 | 路径 | 鉴权 | 功能 |
|------|------|------|------|
| 收藏活动 | `Activity/AddFavorite` | ✅ 需登录 | 收藏指定活动 |
| 取消收藏活动 | `Activity/CancelFavorite` | ✅ 需登录 | 取消收藏指定活动 |
| 获取活动收藏列表 | `Activity/GetFavoriteList` | ✅ 需登录 | 分页查询当前用户收藏的活动 |

---

## 三、接口详情

### 3.1 收藏活动

**路径：** `Activity/AddFavorite`
**方法：** `POST`
**鉴权：** 需登录（`[CheckUserToken]`，当前用户由 `UID` 注入）

#### 请求参数（`ActivityFavoriteRequest`）

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| `MallID` | long | 是 | 商场ID，必须 > 0 |
| `ActivityID` | long | 是 | 活动ID，必须 > 0 |
| `ActivityName` | string | 否 | 活动名称（收藏时快照，用于列表降级展示） |

#### 请求示例

```json
{
  "MallID": 1001,
  "ActivityID": 88001,
  "ActivityName": "夏日积分秒杀季"
}
```

#### 响应（`ActivityFavoriteResponse : ResponseModel`）

无 `Data` 字段，仅返回状态码与提示信息。

| Code | Message | 触发条件 |
|------|---------|----------|
| 1 | 成功 | 收藏成功 |
| 2 | 参数异常 | `request == null` 或 `MallID <= 0` 或 `ActivityID <= 0` |
| -1 | 活动已收藏 | 该用户在此商场已收藏过该活动 |

#### 响应示例

成功：
```json
{
  "m": 1,
  "e": "成功"
}
```
已收藏：
```json
{
  "m": -1,
  "e": "活动已收藏"
}
```

#### 业务逻辑

1. 校验 `MallID > 0` 且 `ActivityID > 0`
2. 调用 `ActivityFavoriteRepo.IsFavorited(userId, activityId, mallId)` 判断是否已收藏；已收藏则返回 `Error` + "活动已收藏"
3. 插入 `ActivityFavorite` 记录（`UserID`、`MallID`、`ActivityID`、`ActivityName`，`CreateTime` 由仓储层 `Add` 写入 `DateTime.Now`）

---

### 3.2 取消收藏活动

**路径：** `Activity/CancelFavorite`
**方法：** `POST`
**鉴权：** 需登录（`[CheckUserToken]`）

#### 请求参数（`CancelActivityFavoriteRequest`）

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| `MallID` | long | 是 | 商场ID，必须 > 0 |
| `ActivityID` | long | 是 | 活动ID，必须 > 0 |

#### 请求示例

```json
{
  "MallID": 1001,
  "ActivityID": 88001
}
```

#### 响应（`CancelActivityFavoriteResponse : ResponseModel`）

无 `Data` 字段。

| Code | Message | 触发条件 |
|------|---------|----------|
| 1 | 成功 | 取消成功 |
| 2 | 参数异常 | `request == null` 或 `MallID <= 0` 或 `ActivityID <= 0` |
| -1 | 活动已取消收藏 | 该用户在此商场未收藏该活动（无可取消记录） |

#### 响应示例

成功：
```json
{
  "m": 1,
  "e": "成功"
}
```
未收藏：
```json
{
  "m": -1,
  "e": "活动已取消收藏"
}
```

#### 业务逻辑

1. 校验 `MallID > 0` 且 `ActivityID > 0`
2. 调用 `IsFavorited` 判断收藏记录是否存在；不存在则返回 `Error` + "活动已取消收藏"
3. 删除 `ActivityFavorite` 收藏记录
4. 写入 `ActivityFavoriteCancelLog` 取消收藏日志（`UserID`、`MallID`、`ActivityID`）

---

### 3.3 获取活动收藏列表

**路径：** `Activity/GetFavoriteList`
**方法：** `POST`
**鉴权：** 需登录（`[CheckUserToken]`）

#### 请求参数（`GetActivityFavoriteListRequest`）

| 字段 | 类型 | 必填 | 默认 | 说明 |
|------|------|------|------|------|
| `MallID` | long | 是 | - | 商场ID，必须 > 0 |
| `PageIndex` | int | 否 | 1 | 页码，从 1 开始；< 1 时按 1 处理 |
| `PageSize` | int | 否 | 10 | 每页条数；< 1 时按 10 处理 |

#### 请求示例

```json
{
  "MallID": 1001,
  "PageIndex": 1,
  "PageSize": 10
}
```

#### 响应（`GetActivityFavoriteListResponse : ResponseModel<List<GetActivityFavoriteListItem>>`）

顶层字段：

| 字段 | 类型 | 说明 |
|------|------|------|
| `m` | int | 状态码 |
| `e` | string | 提示信息 |
| `d` | array | 收藏列表（`List<GetActivityFavoriteListItem>`） |
| `TotalCount` | long | 当前用户在该商场的收藏总数（不受分页影响） |

> `TotalCount` 是响应模型上**新增的顶层字段**（与 `d` 同级），用于前端分页展示总数。

`d` 数组元素（`GetActivityFavoriteListItem`，仅 3 个字段）：

| 字段 | 类型 | 说明 |
|------|------|------|
| `ID` | long | 活动ID |
| `Name` | string | 活动名称（优先取 Promotion 实时数据；活动已下架时取收藏时快照 `ActivityName`） |
| `HeadImage` | string | 活动头图（取 `Promotion.Photo`；活动已下架时为 null，会被序列化省略） |

#### 状态码

| Code | Message | 触发条件 |
|------|---------|----------|
| 1 | 成功 | 查询成功（包括无收藏时返回空列表） |
| 2 | 参数异常 | `request == null` 或 `MallID <= 0` |

#### 响应示例

有收藏：
```json
{
  "m": 1,
  "e": "成功",
  "TotalCount": 2,
  "d": [
    {
      "ID": 88001,
      "Name": "夏日积分秒杀季",
      "HeadImage": "https://cdn.example.com/act/88001.jpg"
    },
    {
      "ID": 88002,
      "Name": "会员专享亲子工坊"
    }
  ]
}
```

无收藏：
```json
{
  "m": 1,
  "e": "成功",
  "TotalCount": 0,
  "d": []
}
```

> 上述示例中第二条记录没有 `HeadImage` 字段，是因为对应活动已下架（`Promotion` 查不到），`HeadImage` 为 null，按 `NullValueHandling.Ignore` 序列化时被省略。前端需容忍 `HeadImage` 缺失。

#### 业务逻辑

1. 校验 `MallID > 0`；规整 `PageIndex`（< 1 → 1）、`PageSize`（< 1 → 10）
2. 调用 `ActivityFavoriteRepo.GetList(userId, mallId, pageIndex, pageSize)` 分页查询收藏记录，**按 `ID` 倒序**（即最近插入的在前）
3. 调用 `ActivityFavoriteRepo.GetCount(userId, mallId)` 获取收藏总数 → 赋给 `TotalCount`
4. 收集当页收藏记录的 `ActivityID` 列表，调用 `PromotionRepo.GetPromotionListByIDList(activityIdList)` 一次性批量查询活动详情
5. 逐条组装列表项：
   - `ID` = `favorite.ActivityID`
   - `Name` 默认取 `favorite.ActivityName`（收藏时快照）；若 `Promotion` 存在则覆盖为 `promotion.Name`
   - 若 `Promotion` 存在，`HeadImage` = `promotion.Photo`
6. 返回 `Data`（列表）、`TotalCount`、`Code = Success`

---

## 四、数据实体参考

### ActivityFavorite（收藏记录，MongoDB 集合，DB `SP_Mall`）

| 字段 | 类型 | 说明 |
|------|------|------|
| `ID` | long | 主键（`BsonId`，作为排序与分页依据） |
| `MallID` | long | 商场ID |
| `UserID` | long | 用户ID |
| `ActivityID` | long | 活动ID |
| `ActivityName` | string | 收藏时的活动名称快照 |
| `CreateTime` | DateTime | 收藏时间（仓储层 `Add` 写入 `DateTime.Now`） |

### ActivityFavoriteCancelLog（取消收藏日志）

记录用户取消收藏行为，字段含 `MallID`、`UserID`、`ActivityID` 等，用于审计/统计。

---

## 五、注意事项

1. **列表仅返回 3 个字段：** `ID`、`Name`、`HeadImage`。不再返回时间、标签、报名人数、支付信息、状态、收藏时间等。如需更多活动信息，请单独调用活动详情接口。
2. **活动下架降级：** 收藏记录对应的 `Promotion` 可能已被删除/失效，此时 `HeadImage` 为空（序列化省略），`Name` 回退到收藏时快照。前端需容忍 `HeadImage` 缺失。
3. **排序：** 列表按 `ActivityFavorite.ID` 倒序（最近收藏的在前）。`ID` 为 MongoDB 主键，近似按插入顺序递增。
4. **幂等性：**
   - `AddFavorite` 对同一用户+商场+活动重复调用返回"活动已收藏"（不会重复插入）
   - `CancelFavorite` 对未收藏的活动调用返回"活动已取消收藏"（不会报错）
5. **登录态：** 三个接口均需登录，Token 失效时返回 `UserTokenError` 错误响应，客户端应引导重新登录。

---

## 六、相关文档

- 模块索引：`docs/module-index/ACTIVITY_MODULE.md`
- 变更记录：`docs/change-records/2026-07-22_FEATURE_增加活动收藏列表接口.md`
- 运行时交互式文档：启动项目后访问 `/swagger`
