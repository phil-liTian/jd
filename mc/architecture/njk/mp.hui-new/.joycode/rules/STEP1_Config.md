## 建议手动处理，比AI快
目录: /Users/litian.phil/mc/architecture/njk/mp.hui-new/Mallcoo.Promotion/source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite下面

第一步创建config目录配置文件
appsettings.product.json -》product.json
appsettings.test.json -》development.json
保留一级key-value，主要是域名类的k-v
不要合并任何k-v
忽略字段有：Mongo相关、DetailedErrors、Logging、Tracing、EnvironmentType、Prometheus、以及嵌套结构


第二步复制资源
根目录创建public
*/**/wwwroot所有内容 搬到外部public下，此目录禁止修改任何东西，如果需要修改，请在njk文件中修改




# 前端分离项目初始化规范

## 一、项目背景

本项目为前端分离项目，将 `.NET` 配置文件转换为前端可用的 `JSON` 配置文件。

**核心原则：**
- 产出 `.njk` 模板文件，构建生成静态 HTML
- 页面动态数据通过运行时注入（非构建时注入）
- 仅保留域名类的 key-value 配置

---

## 二、配置文件转换规则

### 2.1 文件映射

| 源文件 | 目标文件 | 说明 |
|-------|---------|------|
| `appsettings.product.json` | `config/product.json` | 生产环境配置 |
| `appsettings.test.json` | `config/development.json` | 开发/测试环境配置 |

### 2.2 字段保留规则

**保留：**
- 一级 key-value 键值对
- 域名类配置（如 `SiteDomain`、`SiteDomain_Res` 等）

**删除：**
- Mongo 相关字段
- `DetailedErrors`
- `Logging`
- `Tracing`
- `EnvironmentType`
- `Prometheus`
- 嵌套结构对象

**禁止：**
- 不要合并任何 key-value

### 2.3 转换示例

**源文件 (appsettings.product.json):**
```json
{
  "SiteDomain": "//mp.mallcoo.cn/",
  "SiteDomain_Res": "https://res.mallcoo.net/",
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "Mongo": "mongodb://localhost:27017",
  "DetailedErrors": "true"
}
```

**目标文件 (config/product.json):**
```json
{
  "SiteDomain": "//mp.mallcoo.cn/",
  "SiteDomain_Res": "https://res.mallcoo.net/"
}
```

---

## 三、资源目录迁移规则

### 3.1 目录映射

| 源目录 | 目标目录 | 说明 |
|-------|---------|------|
| `*/**/wwwroot` | `public/` | 静态资源目录 |

### 3.2 迁移规则

1. 将所有 `wwwroot` 目录内容合并到根目录 `public/` 下
2. **禁止修改** `public/` 中的任何文件
3. 如需修改样式或脚本，请在 `.njk` 文件中覆盖或新增

---

## 四、禁止操作

| 禁止项 | 说明 |
|-------|------|
| 合并配置项 | 保持原有 key-value 独立性 |
| 修改 `public/` 文件 | 如需修改，在 `.njk` 文件中处理 |
| 保留非必要字段 | 严格按删除规则清理 |

---

## 五、输出要求

### 5.1 输出文件

1. `config/product.json` - 生产环境配置
2. `config/development.json` - 开发环境配置
3. `public/` - 静态资源目录


以下代码仅供开发调试使用，可忽略：

```javascript
// 动态加载 JS 脚本
window.Tools.CreateJs = function (src, callback, flag) {
    var _doc = document.getElementsByTagName('body')[0];
    var script = document.createElement('script');
    script.src = src;
    _doc.appendChild(script);
    script.onload = function () {
        callback();
    };
};

// vite 中 API 代理配置
const proxyConfig = [
  { pattern: /^\/DiscountCore\//, target: 'https://park.mp.mallcoo.cn' },
  { pattern: /^\/a\/floor\//, target: 'https://mp.mallcoo.cn' },
  { pattern: /^\/api\//, target: 'https://mp.mallcoo.cn' }
];
```
