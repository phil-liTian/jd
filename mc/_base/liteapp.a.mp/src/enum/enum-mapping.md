# Views 枚举对应关系文档

## 概述
本文档记录了 Views 目录中各个视图文件使用的枚举类型及其对应关系，以及前端如何获取和使用枚举数据。

---

## 枚举使用映射表

### 按视图文件分类

| 视图文件路径 | 使用的枚举类型 | 用途说明 |
|-------------|--------------|---------|
| WxLiteApp/List.njk | ReleaseState, VersionType, ReleaseType | 微信小程序列表筛选 |
| AliLiteApp/List.njk | ReleaseState, VersionType, ReleaseType | 支付宝小程序列表筛选 |
| YunshanfuLiteApp/List.njk | VersionType, ReleaseType | 云闪付小程序列表筛选 |
| Template/List.njk | MiniAppType | 模板列表中小程序类型显示 |

### 按枚举类型分类

#### ReleaseState（发布状态）
| 使用视图 | 用途 |
|---------|------|
| WxLiteApp/List.njk | 当前状态筛选下拉 |
| AliLiteApp/List.njk | 当前状态筛选下拉 |

#### VersionType（版本类型）
| 使用视图 | 用途 |
|---------|------|
| WxLiteApp/List.njk | 是否标准筛选下拉 |
| AliLiteApp/List.njk | 是否标准筛选下拉 |
| YunshanfuLiteApp/List.njk | 是否标准筛选下拉 |

#### ReleaseType（发布类型）
| 使用视图 | 用途 |
|---------|------|
| WxLiteApp/List.njk | 是否正式版筛选下拉 |
| AliLiteApp/List.njk | 是否正式版筛选下拉 |
| YunshanfuLiteApp/List.njk | 是否正式版筛选下拉 |

#### MiniAppType（小程序类型）
| 使用视图 | 用途 |
|---------|------|
| Template/List.njk | 小程序类型筛选下拉 |

---

## 枚举详细定义

### 1. ReleaseState（发布状态）

**命名空间**: `Mallcoo.LiteApp.Enum`

**前端文件**: `src/enum/ReleaseState.ts`

**用途**: 描述小程序版本的发布状态

**枚举值**:

| 枚举值 | 数值 | 描述 |
|--------|------|------|
| none | 0 | 默认 |
| NotSubmitExp | 1 | 未提交代码 |
| SubmitExpSuccess | 2 | 代码提交成功 |
| SubmitAudit | 3 | 提交渠道审核中 |
| AuditSuccess | 4 | 渠道审核通过 |
| Release | 5 | 已发布 |
| Revert | 6 | 已回滚 |
| BuildSubmitSuccess | 7 | 构建提交审核中 |
| BuildSuccess | 8 | 构建成功 |
| SubmitExping | 9 | 提交体验版本中 |
| Offline | 10 | 未上线 |
| Online | 11 | 已上线 |

**使用场景**:
- 微信小程序列表筛选
- 支付宝小程序列表筛选

---

### 2. VersionType（版本类型）

**命名空间**: `Mallcoo.LiteApp.Enum`

**前端文件**: `src/enum/VersionType.ts`

**用途**: 区分小程序版本类型（定制版/标准版）

**枚举值**:

| 枚举值 | 数值 | 描述 |
|--------|------|------|
| None | 0 | - |
| Custom | 1 | 定制 |
| Standard | 2 | 标准 |

**使用场景**:
- 微信小程序列表筛选
- 支付宝小程序列表筛选
- 云闪付小程序列表筛选

---

### 3. ReleaseType（发布类型）

**命名空间**: `Mallcoo.LiteApp.Enum`

**前端文件**: `src/enum/ReleaseType.ts`

**用途**: 区分小程序发布类型（正式版/测试版）

**枚举值**:

| 枚举值 | 数值 | 描述 |
|--------|------|------|
| None | 0 | - |
| Product | 1 | 正式 |
| Test | 2 | 测试 |

**使用场景**:
- 微信小程序列表筛选
- 支付宝小程序列表筛选
- 云闪付小程序列表筛选

---

### 4. MiniAppType（小程序类型）

**命名空间**: `Mallcoo.LiteApp.Enum`

**前端文件**: `src/enum/MiniAppType.ts`

**用途**: 区分不同平台的小程序类型

**枚举值**:

| 枚举值 | 数值 | 描述 |
|--------|------|------|
| All | 0 | 全部 |
| WeChat | 1 | 微信小程序 |
| Alipay | 2 | 支付宝小程序 |
| Yunshanfu | 3 | 云闪付小程序 |

**使用场景**:
- 模板列表中小程序类型显示
- 小程序平台筛选

---

## 前端枚举使用方式

### 方式一：直接导入枚举文件（推荐）

```javascript
import { ReleaseState, ReleaseStateOptions, getReleaseStateDescription } from '@/enum/ReleaseState';
import { VersionType, VersionTypeOptions, getVersionTypeDescription } from '@/enum/VersionType';
import { ReleaseType, ReleaseTypeOptions, getReleaseTypeDescription } from '@/enum/ReleaseType';
import { MiniAppType, MiniAppTypeOptions, getMiniAppTypeDescription } from '@/enum/MiniAppType';

// 使用枚举值
if (state === ReleaseState.Release) {
  console.log('已发布');
}

// 获取枚举描述
const desc = getReleaseStateDescription(ReleaseState.Release); // "已发布"

// 使用选项列表（用于下拉选择）
ReleaseStateOptions.forEach(option => {
  console.log(option.value, option.label, option.name);
  // 输出: 1, "未提交代码", "NotSubmitExp"
  // 输出: 2, "代码提交成功", "SubmitExpSuccess"
  // ...
});
```

### 方式二：使用枚举选项填充下拉列表

```javascript
import { ReleaseStateOptions } from '@/enum/ReleaseState';

// 填充下拉列表
function fillSelectOptions(selectId, options) {
  const select = document.getElementById(selectId);
  // 添加"全部"选项
  const allOption = document.createElement('option');
  allOption.value = '0';
  allOption.textContent = '全部';
  select.appendChild(allOption);
  
  // 添加枚举选项
  options.forEach(opt => {
    const option = document.createElement('option');
    option.value = opt.value;
    option.textContent = opt.label;
    select.appendChild(option);
  });
}

// 使用
fillSelectOptions('sel_CurrentState', ReleaseStateOptions);
```

### 方式三：导入统一入口

```javascript
// 从统一入口导入所有枚举
import { 
  ReleaseState, ReleaseStateOptions, getReleaseStateDescription,
  VersionType, VersionTypeOptions, getVersionTypeDescription,
  ReleaseType, ReleaseTypeOptions, getReleaseTypeDescription,
  MiniAppType, MiniAppTypeOptions, getMiniAppTypeDescription
} from '@/enum';
```

---

## .NET 视图中的原始用法（参考）

### Razor 视图中使用枚举

```csharp
@using Mallcoo.LiteApp.Enum;

// 获取发布状态枚举
var releaseStates = System.Enum.GetValues(typeof(Mallcoo.LiteApp.Enum.ReleaseState));
foreach (Mallcoo.LiteApp.Enum.ReleaseState releaseState in releaseStates)
{
    if (releaseState == Mallcoo.LiteApp.Enum.ReleaseState.none) { continue; }
    <option value="@((int)releaseState)">@releaseState.GetDesc()</option>
}

// 获取版本类型枚举
var versionTypes = System.Enum.GetValues(typeof(Mallcoo.LiteApp.Enum.VersionType));
foreach (Mallcoo.LiteApp.Enum.VersionType versionType in versionTypes)
{
    if (versionType == Mallcoo.LiteApp.Enum.VersionType.None) { continue; }
    <option value="@((int)versionType)">@versionType.GetDesc()</option>
}

// 获取发布类型枚举
var releaseTypes = System.Enum.GetValues(typeof(Mallcoo.LiteApp.Enum.ReleaseType));
foreach (Mallcoo.LiteApp.Enum.ReleaseType releaseType in releaseTypes)
{
    if (releaseType == Mallcoo.LiteApp.Enum.ReleaseType.None) { continue; }
    <option value="@((int)releaseType)">@releaseType.GetDesc()</option>
}
```

---

## 枚举数据迁移说明

### 从 .NET 到前端的转换

| .NET 用法 | 前端替代方案 |
|----------|------------|
| `System.Enum.GetValues()` | `Object.values(Enum)` 或使用 `*Options` 数组 |
| `releaseState.GetDesc()` | `getReleaseStateDescription(state)` |
| `(int)releaseState` | 直接使用枚举值（TypeScript枚举既是数值也是名称） |
| `@using Mallcoo.LiteApp.Enum` | `import { EnumName } from '@/enum/EnumName'` |

### 前端枚举数据结构

```typescript
// 枚举定义
export enum ReleaseState {
  none = 0,
  NotSubmitExp = 1,
  // ...
}

// 描述映射
export const ReleaseStateDescriptions: Record<ReleaseState, string> = {
  [ReleaseState.none]: '默认',
  [ReleaseState.NotSubmitExp]: '未提交代码',
  // ...
};

// 获取描述函数
export function getReleaseStateDescription(state: ReleaseState): string;

// 选项数组（用于下拉列表，已过滤默认值）
export const ReleaseStateOptions: Array<{
  value: ReleaseState;
  label: string;
  name: string;
}>;
```

---

## 注意事项

1. **枚举命名大小写**: 
   - `ReleaseState.none` 使用小写
   - `VersionType.None` 和 `ReleaseType.None` 使用大写

2. **过滤默认值**: 
   - 在使用 `*Options` 数组时已自动过滤值为 0 的默认项
   - 如需包含默认值，请直接使用 `Object.values(Enum)`

3. **显示描述**: 
   - 使用 `get*Description()` 函数获取中文描述
   - 或使用 `*Options` 数组的 `label` 属性

4. **兼容性**: 
   - 不同小程序平台（微信、支付宝、云闪付）使用的枚举可能略有不同
   - 云闪付小程序不使用 `ReleaseState` 枚举

---

## 相关文件

| 文件路径 | 说明 |
|---------|------|
| `src/enum/index.ts` | 枚举统一导出入口 |
| `src/enum/ReleaseState.ts` | 发布状态枚举定义 |
| `src/enum/VersionType.ts` | 版本类型枚举定义 |
| `src/enum/ReleaseType.ts` | 发布类型枚举定义 |
| `src/enum/MiniAppType.ts` | 小程序类型枚举定义 |

---

## 更新记录

| 日期 | 版本 | 更新内容 |
|------|------|---------|
| 2026-03-28 | 1.0 | 初始版本，整理枚举映射关系 |
| 2026-04-02 | 2.0 | 完善文档：添加前端枚举使用方式、按视图和枚举类型分类的使用清单、枚举数据迁移说明 |