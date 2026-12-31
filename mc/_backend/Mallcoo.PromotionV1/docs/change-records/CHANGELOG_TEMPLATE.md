# 变更记录模板

本文档提供变更记录的标准格式，每次需求修改时请复制此模板创建新的变更记录。

---

## 变更记录格式

### 文件命名规范

```
YYYY-MM-DD_[变更类型]_[简短描述].md

示例：
2024-01-15_FEATURE_新增活动分享功能.md
2024-01-16_BUGFIX_修复报名数量统计错误.md
2024-01-17_REFACTOR_重构活动查询逻辑.md
2024-01-18_UPDATE_优化缓存策略.md
```

### 变更类型

- **FEATURE** - 新增功能
- **BUGFIX** - 修复缺陷
- **REFACTOR** - 代码重构
- **UPDATE** - 功能优化
- **DELETE** - 删除功能
- **CONFIG** - 配置变更

---

## 变更记录模板内容

```markdown
# [变更类型]: [变更标题]

**变更日期：** YYYY-MM-DD
**变更人员：** [姓名]
**需求来源：** [需求单号/来源]
**影响范围：** [模块名称]

---

## 一、变更背景

[描述为什么需要这次变更，业务背景是什么]

---

## 二、变更内容

### 2.1 新增内容

- [新增的文件、类、方法]
- [新增的配置]

### 2.2 修改内容

#### 文件：`相对路径/文件名.cs`

**修改位置：** 行号范围 或 方法名

**修改前：**
```csharp
// 原代码
```

**修改后：**
```csharp
// 新代码
```

**修改原因：** [说明为什么这样修改]

---

#### 文件：`另一个文件路径`

[重复上述格式]

### 2.3 删除内容

- [删除的文件、类、方法]

---

## 三、影响分析

### 3.1 受影响模块

- **模块A：** [说明影响]
- **模块B：** [说明影响]

### 3.2 兼容性

- [ ] 向后兼容
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [ ] 需要前端配合修改
- [ ] 需要通知其他系统

### 3.3 风险点

1. [风险点1及应对措施]
2. [风险点2及应对措施]

---

## 四、测试要点

### 4.1 功能测试

- [ ] 测试点1
- [ ] 测试点2

### 4.2 回归测试

- [ ] 相关功能点1
- [ ] 相关功能点2

### 4.3 测试环境

- [ ] 开发环境测试通过
- [ ] 测试环境测试通过
- [ ] 预发布环境验证

---

## 五、部署说明

### 5.1 部署前准备

- [ ] 备份数据库
- [ ] 备份配置文件
- [ ] 通知相关人员

### 5.2 部署步骤

1. [步骤1]
2. [步骤2]
3. [步骤3]

### 5.3 部署后验证

- [ ] 验证点1
- [ ] 验证点2

---

## 六、回滚方案

### 6.1 代码回滚

```bash
# 回滚命令
git revert [commit-hash]
```

### 6.2 数据回滚

[数据回滚脚本或步骤]

### 6.3 配置回滚

[配置回滚步骤]

---

## 七、相关文档

- [需求文档链接]
- [设计文档链接]
- [API文档链接]

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | YYYY-MM-DD | [姓名] | 初始版本 |

```

---

## 示例：实际变更记录

### 2024-01-15_FEATURE_新增活动分享功能.md

```markdown
# FEATURE: 新增活动分享功能

**变更日期：** 2024-01-15
**变更人员：** 张三
**需求来源：** REQ-2024-001
**影响范围：** 活动模块

---

## 一、变更背景

为提升活动传播效果，需要为活动详情页添加分享功能，支持微信分享和生成分享海报。

---

## 二、变更内容

### 2.1 新增内容

- `ActivityShareService.cs` - 分享服务
- `ActivityShareRequest.cs` - 分享请求模型
- `ActivityShareResponse.cs` - 分享响应模型

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.ActivityEntity/ActPromotion.cs`

**修改位置：** 第 30-35 行

**修改前：**
```csharp
public class Promotion : Mc.Mall.Entity.Promotion
{
    public int? DayCycleSessionLimit { get; set; }
    public int? DayCyclePersionLimit { get; set; }
}
```

**修改后：**
```csharp
public class Promotion : Mc.Mall.Entity.Promotion
{
    public int? DayCycleSessionLimit { get; set; }
    public int? DayCyclePersionLimit { get; set; }
    
    /// <summary>
    /// 是否支持分享
    /// </summary>
    public bool IsSupportShare { get; set; }
    
    /// <summary>
    /// 分享配置
    /// </summary>
    public ShareConfig ShareConfig { get; set; }
}
```

**修改原因：** 添加分享相关字段

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Controllers/ActivityController.cs`

**修改位置：** 新增方法，第 700 行后

**新增方法：**
```csharp
/// <summary>
/// 获取活动分享信息
/// </summary>
[HttpPost]
public async Task<ActivityShareResponse> GetShareInfo(ActivityShareRequest request)
{
    if (request == null || request.PromotionID < 1)
    {
        return new ActivityShareResponse 
        { 
            Code = CodeEnum.ParamsError.GetValue(),
            Message = CodeEnum.ParamsError.GetDesc()
        };
    }
    return await activityShareService.GetShareInfo(request);
}
```

---

## 三、影响分析

### 3.1 受影响模块

- **活动模块：** 新增分享功能
- **数据库：** 需要更新 Promotion 集合结构

### 3.2 兼容性

- [x] 向后兼容
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [x] 需要前端配合修改
- [ ] 需要通知其他系统

### 3.3 风险点

1. **数据库兼容性：** 新增字段有默认值，不影响旧数据
2. **性能影响：** 分享信息查询需添加缓存

---

## 四、测试要点

### 4.1 功能测试

- [x] 微信分享功能正常
- [x] 分享海报生成正常
- [x] 未配置分享的活动不显示分享按钮

### 4.2 回归测试

- [x] 活动详情查询正常
- [x] 活动报名功能正常

### 4.3 测试环境

- [x] 开发环境测试通过
- [x] 测试环境测试通过
- [ ] 预发布环境验证

---

## 五、部署说明

### 5.1 部署前准备

- [ ] 备份 MongoDB 数据库
- [ ] 备份 appsettings.json

### 5.2 部署步骤

1. 更新 WebSite 和 API.HostCore 项目
2. 重启 IIS 应用程序池
3. 验证分享接口可用

### 5.3 部署后验证

- [ ] 检查活动详情页分享按钮显示
- [ ] 测试分享功能
- [ ] 检查日志无异常

---

## 六、回滚方案

### 6.1 代码回滚

```bash
git revert abc123def456
```

### 6.2 数据回滚

```javascript
// MongoDB 回滚脚本
db.Promotion.updateMany(
    { "IsSupportShare": { $exists: true } },
    { $unset: { "IsSupportShare": "", "ShareConfig": "" } }
)
```

---

## 七、相关文档

- 需求文档：[链接]
- API文档：/docs/api/share.md

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2024-01-15 | 张三 | 初始版本 |
```

---

## 变更记录目录结构

```
docs/change-records/
├── CHANGELOG_TEMPLATE.md              # 本文件
├── 2024-01-15_FEATURE_新增活动分享功能.md
├── 2024-01-16_BUGFIX_修复报名数量统计错误.md
├── 2024-01-17_REFACTOR_重构活动查询逻辑.md
└── 2024-01-18_UPDATE_优化缓存策略.md
```

---

## 最佳实践

1. **及时记录：** 每次修改后立即创建变更记录
2. **详细描述：** 清楚说明修改原因和影响范围
3. **代码示例：** 提供修改前后的代码对比
4. **风险提示：** 标注可能的风险点和注意事项
5. **回滚准备：** 始终准备回滚方案
6. **关联文档：** 链接到相关的需求和设计文档

---

## 如何使用

### 创建新变更记录

1. 复制本模板内容
2. 按命名规范创建新文件
3. 填写所有必填项
4. 提交到版本控制

### 查找历史变更

1. 浏览 `docs/change-records/` 目录
2. 根据日期或关键词查找相关记录
3. 查看变更详情和影响范围
