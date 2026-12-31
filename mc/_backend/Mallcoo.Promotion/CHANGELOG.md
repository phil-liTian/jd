# 修改记录 (Changelog)

本文档记录项目的所有重要修改。

格式基于 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.0.0/)，
版本号遵循 [语义化版本](https://semver.org/lang/zh-CN/)。

## [Unreleased]

### Changed - 2026-06-24

#### 报名次数限制调整

**修改原因：** 业务需求变更，调整报名次数上限

**修改内容：**

1. **用户最多可报名人次调整**
   - 从 99 人次调整为 999 人次
   - 输入框长度限制从2位改为3位数字
   - 涉及文件：
     - `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views/Activity/ActivityEdit.cshtml` (第1021行)
     - `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts/activity/activityedit.js` (第4335-4337行)
     - `source-net6/Mc.Promotion.Service/Mc.Promotion.Service/MarketService.cs` (第251、255、600、604行)

2. **单场次最多可报名人次新增限制**
   - 新增单场次最多可报名 99 人次的限制
   - 当输入值大于 99 时，前端提示错误
   - 当未设置单场次报名人次时，后端默认取"用户最多可报名人次"和 99 的最小值
   - 涉及文件：
     - `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts/activity/activityedit.js` (第4345-4351行)
     - `source-net6/Mc.Promotion.Service/Mc.Promotion.Service/MarketService.cs` (第264-266行、第615-617行)

**影响范围：**
- 活动报名次数限制功能
- 活动创建/编辑页面
- 活动列表展示

**测试建议：**
1. 创建活动时，设置用户最多可报名次数为 100-999 之间的值，验证保存成功
2. 创建活动时，设置用户最多可报名次数大于 999，验证前端提示错误
3. 创建活动时，设置单场次最多可报名次数大于 99，验证前端提示错误
4. 创建活动时，设置单场次最多可报名次数大于用户最多可报名次数，验证前端提示错误
5. 不设置单场次最多可报名次数，用户最多可报名次数设置为 150，验证后端默认单场次限制为 99
6. 不设置单场次最多可报名次数，用户最多可报名次数设置为 50，验证后端默认单场次限制为 50

**代码修改详情：**

```javascript
// 前端输入限制 - ActivityEdit.cshtml

// 修改前：
onkeyup="value = value.replace(/[^\d]/g, '');value=value.length>2?value.substr(0,2):value;"

// 修改后：
onkeyup="value = value.replace(/[^\d]/g, '');value=value.length>3?value.substr(0,3):value;"

// 前端验证 - activityedit.js

// 修改前：
if (SignLimitCount > 99) {
    alert("用户最多可报名次数不能大于99");
    return false;
}

// 修改后：
if (SignLimitCount > 999) {
    alert("用户最多可报名次数不能大于999");
    return false;
}

// 新增单场次99的限制：
var SingleSignCount = $("#txtSingleSignCount").val();
if (SingleSignCount != "") {
    if (parseInt(SingleSignCount) > 99) {
        alert("单个场次最多可报名次数不能大于99");
        return false;
    }
    if (parseInt(SingleSignCount) > SignLimitCount) {
        alert("单个场次最多可报名次数不能大于用户最多可报名次数");
        return false;
    }
}
```

```csharp
// 后端逻辑 - MarketService.cs

// 修改前：
article = $"每位用户最多可报名{(promotion.SignLimitCount.HasValue? promotion.SignLimitCount.Value:99)}人次";

// 修改后：
article = $"每位用户最多可报名{(promotion.SignLimitCount.HasValue? promotion.SignLimitCount.Value:999)}人次";

// 单场次默认值逻辑修改前：
article += $",每位用户单个场次最多可报名{(promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 99)}人次";

// 修改后：
var signLimitCount = promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 999;
var singleCount = Math.Min(signLimitCount, 99);
article += $",每位用户单个场次最多可报名{singleCount}人次";
```

---

## 版本说明

- `[Unreleased]`: 已开发完成但尚未发布的修改
- `[版本号]`: 已发布的版本及其修改内容

## 修改类型说明

- `Added`: 新增功能
- `Changed`: 功能变更
- `Deprecated`: 即将废弃的功能
- `Removed`: 已删除的功能
- `Fixed`: 问题修复
- `Security`: 安全相关修复
