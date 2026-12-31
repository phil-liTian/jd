# 文档索引

本目录包含 Mallcoo.PromotionV1 项目的所有开发文档，帮助开发者快速定位代码和理解项目结构。

**最后更新：** 2026-08-13

---

## 文档结构

```
docs/
├── README.md                          # 本文件
├── architecture/                      # 架构文档
│   └── PROJECT_STRUCTURE.md          # 项目结构文档
├── api/                               # 接口文档
│   └── ACTIVITY_FAVORITE_API.md      # 活动收藏接口文档
├── change-records/                    # 变更记录
│   └── CHANGELOG_TEMPLATE.md         # 变更记录模板
└── module-index/                      # 模块索引
    ├── ACTIVITY_MODULE.md            # 活动模块索引
    ├── PROMOTION_MODULE.md           # 优惠模块索引
    ├── ORDER_MODULE.md               # 订单模块索引
    └── PAYMENT_MODULE.md             # 支付模块索引
```

---

## 快速导航

### 新手入门

1. 阅读项目根目录的 [AGENTS.md](../AGENTS.md) 了解开发规范
2. 阅读 [项目结构文档](architecture/PROJECT_STRUCTURE.md) 了解整体架构
3. 根据需求查看相应模块的索引文档

### 修改需求时

1. **定位代码**
   - 查看 [项目结构文档](architecture/PROJECT_STRUCTURE.md) 找到对应层级
   - 查看相关 [模块索引](module-index/) 找到具体文件和方法

2. **实施修改**
   - 遵循 [AGENTS.md](../AGENTS.md) 中的代码规范
   - 参考现有代码风格

3. **记录变更**
   - 使用 [变更记录模板](change-records/CHANGELOG_TEMPLATE.md) 创建变更记录
   - 更新相关模块索引文档

### 添加新功能时

1. 确定功能所属模块
2. 阅读模块索引理解现有结构
3. 按照分层架构添加代码：
   - 实体层 → 仓储层 → 服务层 → API层
4. 更新相关文档

---

## 核心文档

### 架构文档

| 文档 | 说明 | 使用场景 |
|------|------|----------|
| [PROJECT_STRUCTURE.md](architecture/PROJECT_STRUCTURE.md) | 项目整体结构和架构说明 | 了解项目结构、定位代码位置 |

### 接口文档

| 文档 | 说明 | 使用场景 |
|------|------|----------|
| [ACTIVITY_FAVORITE_API.md](api/ACTIVITY_FAVORITE_API.md) | 活动收藏接口文档（收藏/取消收藏/收藏列表） | 前端对接活动收藏相关接口 |
| [GET_XGZD_SIGN_LIST_INDEXES.md](api/GET_XGZD_SIGN_LIST_INDEXES.md) | 香港置地报名记录索引与性能说明 | 数据库索引评估与查询优化 |

### 模块索引

| 文档 | 说明 | 使用场景 |
|------|------|----------|
| [ACTIVITY_MODULE.md](module-index/ACTIVITY_MODULE.md) | 活动模块详细索引 | 修改活动相关功能 |
| [PROMOTION_MODULE.md](module-index/PROMOTION_MODULE.md) | 优惠模块详细索引 | 修改优惠相关功能 |
| [ORDER_MODULE.md](module-index/ORDER_MODULE.md) | 订单模块详细索引 | 修改订单相关功能 |
| [PAYMENT_MODULE.md](module-index/PAYMENT_MODULE.md) | 支付模块详细索引 | 修改支付相关功能 |

### 变更记录

| 文档 | 说明 | 使用场景 |
|------|------|----------|
| [CHANGELOG_TEMPLATE.md](change-records/CHANGELOG_TEMPLATE.md) | 变更记录模板和规范 | 创建变更记录 |

---

## 按场景查找

### 场景1：修改活动报名逻辑

1. 阅读 [活动模块索引](module-index/ACTIVITY_MODULE.md)
2. 定位到"核心业务流程" → "活动报名流程"
3. 找到关键文件：
   - `ActivityController.cs` (API入口)
   - `ActivityService.cs` (业务逻辑)
   - `PromotionSignRepo.cs` (数据访问)

### 场景2：添加新字段

1. 确定字段所属实体
2. 在实体层添加属性
3. 在模型层添加对应属性
4. 在服务层添加数据处理逻辑
5. 更新相关文档

### 场景3：修复Bug

1. 根据错误信息定位模块
2. 查看模块索引找到相关文件
3. 分析业务流程和代码逻辑
4. 修复并测试
5. 创建变更记录

### 场景4：性能优化

1. 查看 [项目结构文档](architecture/PROJECT_STRUCTURE.md) 的缓存策略部分
2. 定位需要优化的服务方法
3. 添加或调整缓存逻辑
4. 测试性能提升效果

---

## 开发规范速查

### 命名规范

- 类/接口：`PascalCase`
- 方法：`PascalCase`
- 属性：`PascalCase`
- 私有字段：`_camelCase`
- 局部变量：`camelCase`

### 分层架构

```
前端请求
    ↓
API层 (Controllers)
    ↓
服务层 (Service)
    ↓
仓储层 (Repository)
    ↓
数据库 (MongoDB)
```

### 错误处理

```csharp
if (request == null)
{
    result.Code = CodeEnum.ParamsError.GetValue();
    result.Message = CodeEnum.ParamsError.GetDesc();
    return result;
}
```

### 缓存使用

```csharp
var data = await HuiLocalCache<T>.Instance().GetCache(
    "cache_key",
    async () => await repo.GetAsync(...),
    seconds: 60
);
```

---

## 相关资源

### 外部文档

- [.NET 6 官方文档](https://docs.microsoft.com/dotnet/)
- [MongoDB C# Driver](https://mongodb.github.io/mongo-csharp-driver/)
- [StackExchange.Redis](https://stackexchange.github.io/StackExchange.Redis/)

### 内部资源

- [AGENTS.md](../AGENTS.md) - 开发规范指南
- API文档：`/swagger` (运行项目后访问)

---

## 文档维护

### 更新原则

1. **及时更新：** 代码变更后立即更新相关文档
2. **保持一致：** 文档内容与代码实际情况保持一致
3. **简洁明了：** 文档应简洁、清晰、易于理解
4. **定期review：** 定期检查文档的准确性和完整性

### 更新流程

1. 代码修改后，确定受影响的文档
2. 更新相关文档内容
3. 更新文档的"最后更新时间"
4. 提交文档变更到版本控制

### 文档模板

- 变更记录：使用 [CHANGELOG_TEMPLATE.md](change-records/CHANGELOG_TEMPLATE.md)
- 新模块索引：参考现有模块索引格式

---

## 联系方式

如有文档相关问题，请联系：
- 技术负责人：[待指定]
- 文档维护：[待指定]

---

## 历史更新

| 日期 | 更新人 | 更新内容 |
|------|--------|----------|
| 2026-06-18 | OpenCode | 初始化文档体系 |
| 2026-07-22 | xiongyongchen | 新增 `api/` 接口文档目录及活动收藏接口文档 |
| 2026-07-22 | xiongyongchen | 活动详情接口响应新增 `IsFavorite` 字段及变更记录 |
| 2026-08-13 | xiongyongchen | PromotionCategory 子类化扩展字段 + CommonController 新增滑块验证码两接口（变更记录见 `change-records/2026-08-13_FEATURE_PromotionCategory子类化及滑块验证码接口.md`） |
| 2026-08-13 | xiongyongchen | 活动详情返回 `IsEnableSliderVerification` + 报名接口新增 GraphicVCode 入参及滑块验证逻辑（变更记录见 `change-records/2026-08-13_FEATURE_活动详情返回滑块开关及报名接口滑块验证.md`） |
