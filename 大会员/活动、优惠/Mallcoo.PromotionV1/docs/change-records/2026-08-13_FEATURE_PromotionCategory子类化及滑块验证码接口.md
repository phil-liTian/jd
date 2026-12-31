# FEATURE: PromotionCategory 子类化及滑块验证码 CommonController 接口

**变更日期：** 2026-08-13
**变更人员：** xiongyongchen
**需求来源：** 活动分类实体需扩展"是否开启活动筛选项标签""是否开启滑块验证码"两个开关字段；同时将已实现的滑块验证码客户端能力暴露为对外接口
**影响范围：** 活动分类实体、活动分类仓储、活动/优惠服务层、CommonController（公共接口）

---

## 一、变更背景

`Mc.Mall.Entity.PromotionCategory`（来自 NuGet 包 `Mc.Mall.SPEntity 2.3.2-release`）需要扩展两个业务开关字段：

- `IsOpenActFilterTag`（默认 false）— 是否开启活动筛选项标签
- `IsEnableSliderVerification`（默认 false）— 是否开启滑块验证码

该实体在 NuGet 包中无法直接修改。仓库既有模式是在 `Mc.Mall.ClientApp.ActivityEntity` 项目里建**同名子类**继承 NuGet 基类（参考 `ActPromotion.cs` 中 `Promotion : Mc.Mall.Entity.Promotion`），仓储改用子类，读取同一 MongoDB 集合。

同时 `SlideCaptchaClient`（`Mc.Mall.ClientApp.Service/Proxy/SlideCaptchaClient.cs`）已实现 `VerifySlideTokenAsync` / `GetSlideSessionIdAsync` / `GetCaptchaVersionAsync` 三个方法，并在 `ServiceConfig.cs` 通过 `SlideCaptchaClient.Init(...)` 完成初始化，但尚未在控制器层暴露。本次在 `CommonController` 新增查询验证码版本、获取滑块会话 ID 两个接口。

---

## 二、变更内容

### 2.1 新增内容

- `ActPromotionCategory.cs` — 继承 `Mc.Mall.Entity.PromotionCategory` 的子类实体，扩展两个开关字段
- `CommonController.GetCaptchaVersion` — 查询验证码版本接口（`POST /Common/GetCaptchaVersion`）
- `CommonController.GetSlideSessionId` — 获取滑块验证码会话 ID 接口（`POST /Common/GetSlideSessionId`）

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.ActivityEntity/ActPromotionCategory.cs`（新建）

**新增类：**
```csharp
[Serializable]
[BsonIgnoreExtraElements]
public class PromotionCategory : Mc.Mall.Entity.PromotionCategory
{
    /// <summary>
    /// 是否开启活动筛选项标签（默认 false）
    /// </summary>
    public bool IsOpenActFilterTag { get; set; } = false;

    /// <summary>
    /// 是否开启滑块验证码（默认 false）
    /// </summary>
    public bool IsEnableSliderVerification { get; set; } = false;
}
```

**要点：**
- `[BsonIgnoreExtraElements]` 与同项目其他实体一致，历史文档缺少新字段时读取为默认 false。
- 简单名仍为 `PromotionCategory`，MongoDB 集合名按 `typeof(TEntity).Name` 取（见反编译 `MallCoo.Framework.MongoDB.MongoBaseRepository` 构造函数 `CollectionName = collectionName ?? typeof(TEntity).Name`），因此集合名保持 `"PromotionCategory"`，读同一集合、兼容历史数据。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionCategoryRepo.cs`

**修改位置：** 顶部 using

**修改前：**
```csharp
using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
```

**修改后：**
```csharp
using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Enum;
```

**修改原因：** 让仓储类声明 `MallSPBaseRepository_Mongo<PromotionCategory, long>` 中的 `PromotionCategory` 简单名指向新子类。方法体内 `nameof(PromotionCategory.XXX)`、`List<PromotionCategory>` 等自动跟随，无需逐行改。`Status` / `PromotionUsedForType` 仍来自 `Mc.Mall.Enum`。

---

#### 文件：13 个 Service 文件（顶部 using 区新增别名）

在每个文件顶部 `using` 区新增一行：

```csharp
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
```

涉及文件：

- `Mc.Mall.ClientApp.Service/PromotionCategoryService.cs`
- `Mc.Mall.ClientApp.Service/ActivityService.cs`
- `Mc.Mall.ClientApp.Service/ActivityDZService.cs`
- `Mc.Mall.ClientApp.Service/ActivityRemindService.cs`
- `Mc.Mall.ClientApp.Service/ActivityOrderService.cs`
- `Mc.Mall.ClientApp.Service/ActivityBillingService.cs`
- `Mc.Mall.ClientApp.Service/IFSActivityService.cs`
- `Mc.Mall.ClientApp.Service/ActivityCategoryService.cs`
- `Mc.Mall.ClientApp.Service/ActivityCycleService.cs`
- `Mc.Mall.ClientApp.Service/CustomizedService.cs`
- `Mc.Mall.ClientApp.Service/PromotionService.cs`
- `Mc.Mall.ClientApp.Service/JRCActService.cs`
- `Mc.Mall.ClientApp.Service/ChenDuGuangHuan/GHActivityService.cs`

**修改原因：** 这些文件原本 `using Mc.Mall.Entity;` 解析 `PromotionCategory` 简单名指向 NuGet 基类。仓储切到子类后，返回类型变为子类，简单名需指向子类。但直接加 `using Mc.Mall.ClientApp.ActivityEntity;` 会与 `Mc.Mall.Entity` 命名空间中的同名 `PromotionCategory` 产生二义性编译错误。采用与既有 `using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;` 完全一致的别名模式，最小侵入消除歧义，保留原 `using Mc.Mall.Entity;`（仍承担 `Status` 等类型解析）。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/CommonController.cs`

**修改位置 1：** 顶部 using 区新增

```csharp
using Mc.Mall.ClientApp.Service.Proxy;
```

**修改位置 2：** `RefundCode` 方法之后新增两个方法

```csharp
#region 获取验证码版本
/// <summary>
/// 获取验证码版本
/// </summary>
/// <param name="request">入参（scene：场景标识）</param>
/// <returns></returns>
[CheckUserToken]
[HttpPost]
public async Task<GetCaptchaVersionResponse> GetCaptchaVersion(GetCaptchaVersionRequest request)
{
    return await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(request);
}
#endregion

#region 获取滑块验证码会话ID
/// <summary>
/// 获取滑块验证码会话ID
/// </summary>
/// <param name="request">入参（ip/userAgent/clientType/clientVersion/uuid/fingerPrint 均由客户端传入）</param>
/// <returns></returns>
[CheckUserToken]
[HttpPost]
public async Task<GetSlideSessionIdResponse> GetSlideSessionId(GetSlideSessionIdRequest request)
{
    return await SlideCaptchaClient.GetInstance.GetSlideSessionIdAsync(request);
}
#endregion
```

**修改原因：**
- 两接口都加 `[CheckUserToken]`，与同控制器 `RefreshVCode` 鉴权风格一致。
- `GetSlideSessionIdRequest` 六字段（ip/userAgent/clientType/clientVersion/uuid/fingerPrint）全部由客户端传入（已与需求方确认）。
- `GetCaptchaVersionAsync` 内部已做服务降级（`slidecaptcha` 服务异常时返回 `Data=1`，见 `SlideCaptchaClient.cs`），控制器层保持薄接口风格，不重复包 try/catch。
- `SlideCaptchaClient` 为静态单例（`SlideCaptchaClient.GetInstance`），已在 `ServiceConfig.cs:114-116` 初始化，无需新增 DI 注册。

### 2.3 删除内容

- 无

---

## 三、影响分析

### 3.1 受影响模块

- **活动分类实体：** 仓储返回的 `PromotionCategory` 由 NuGet 基类变为子类，新增两个默认 false 字段。读取历史文档时字段缺省为 false，写入时仅增量写新字段，不影响既有字段。
- **活动/优惠服务层：** 13 个 Service 文件通过 `using` 别名解析 `PromotionCategory`，方法签名、返回类型不变，调用方无感。
- **CommonController：** 新增两个对外接口，不修改既有接口。
- **依赖注入：** 无变化。`SlideCaptchaClient` 为静态单例；`CommonController` 既有依赖 `ActivityThirdService` 不变。

### 3.2 兼容性

- [x] 向后兼容（实体仅新增字段且默认 false；接口仅新增端点）
- [ ] 需要数据迁移（MongoDB 文档无新字段时读取为默认值，无需迁移）
- [ ] 需要配置更新（`SlideCaptchaClient.Init` 及 `Common_Code_Service` 配置已存在）
- [x] 需要前端配合修改（前端可读取新字段 / 调用新接口；不读取则无影响）
- [ ] 需要通知其他系统

### 3.3 风险点

1. **集合名一致性：** 子类简单名仍为 `PromotionCategory`，集合名不变。已通过反编译 `MongoBaseRepository` 构造函数确认集合命名规则为 `typeof(TEntity).Name`，且仓库内无 `[BsonCollection]` 特性或重写 `CollectionName` 的仓储。
2. **二义性编译：** Service 层引入子类后，`PromotionCategory` 简单名在 `Mc.Mall.Entity` 与 `Mc.Mall.ClientApp.ActivityEntity` 两个命名空间均存在。已通过 `using` 别名消除，编译通过（0 error）。
3. **`GetCaptchaVersion` 降级行为：** `slidecaptcha` 服务异常时返回 `Data=1`（默认版本），调用方需感知此降级语义。
4. **`GetSlideSessionId` 入参安全性：** ip/userAgent 等由客户端传入，存在被伪造的可能。如后续有防刷需求，可改为服务端从 `HttpContext` 解析 IP（参考 `PromotionController.GetClientRealIpAddress()`）。

---

## 四、测试要点

### 4.1 功能测试

- [ ] 活动分类查询接口（`GetCategoryTypeList`、`GetActivityCategoryList`、`GetListIndex`、`GetCategoryList`）返回结构不变
- [ ] 子类新字段 `IsOpenActFilterTag` / `IsEnableSliderVerification` 默认 false，历史数据读取正确
- [ ] `POST /Common/GetCaptchaVersion`（带 UserToken，body `{"scene":"xxx"}`）返回 `{"m":1,"d":<version>,...}`
- [ ] `POST /Common/GetSlideSessionId`（带 UserToken，body 含 6 字段）返回 `code` / `sessionId`
- [ ] 未带 UserToken 访问两新接口被 `[CheckUserToken]` 拦截

### 4.2 回归测试

- [ ] 活动报名、活动详情、活动列表等既有流程正常
- [ ] 优惠分类、优惠列表等既有流程正常
- [ ] `RefreshVCode`、`RefundCode` 等既有 CommonController 接口正常

### 4.3 测试环境

- [ ] 开发环境编译通过（已验证 `dotnet build` 0 error）
- [ ] 测试环境测试通过
- [ ] 预发布环境验证

---

## 五、部署说明

### 5.1 部署前准备

- [ ] 确认 `appsettings.test.json` / `appsettings.product.json` 中 `Common_Code_Service` 指向可达的 `slidecaptcha` 服务
- [ ] 备份配置文件

### 5.2 部署步骤

1. 发布 `Mc.Mall.ClientApp.ActivityEntity`、`Mc.Mall.ClientApp.Repository`、`Mc.Mall.ClientApp.Service`、`Mc.Mall.ClientApp.API.HostCore` 等相关程序集
2. 重启应用程序
3. 验证两新接口可用

### 5.3 部署后验证

- [ ] 调用 `POST /Common/GetCaptchaVersion` 返回正确版本号（或降级为 1）
- [ ] 调用 `POST /Common/GetSlideSessionId` 返回会话 ID
- [ ] 活动分类相关接口回归正常
- [ ] 检查日志无异常

---

## 六、回滚方案

### 6.1 代码回滚

```bash
git revert <commit-hash>
```

### 6.2 数据回滚

无需数据回滚，未修改任何集合结构。若需清理新写入的字段：

```javascript
// MongoDB 清理脚本（通常不需要执行）
db.PromotionCategory.updateMany(
    { "IsOpenActFilterTag": { $exists: true } },
    { $unset: { "IsOpenActFilterTag": "", "IsEnableSliderVerification": "" } }
)
```

### 6.3 配置回滚

无配置变更。

---

## 七、相关文档

- 文档索引：`docs/README.md`
- 变更模板：`docs/change-records/CHANGELOG_TEMPLATE.md`
- 实现计划：`~/.claude/plans/cuddly-tinkering-parnas.md`

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2026-08-13 | xiongyongchen | 初始版本：PromotionCategory 子类化扩展两字段 + CommonController 新增滑块验证码两接口 |
