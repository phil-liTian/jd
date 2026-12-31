# Nunjucks withPublicPath 过滤器使用指南

## 简介

`withPublicPath` 是一个自定义的 Nunjucks 过滤器,用于在模板中自动为路径添加 `publicPath` 前缀,确保静态资源和页面跳转在不同部署环境下都能正确访问。

## 基本用法

### 语法

```nunjucks
{{ path | withPublicPath }}
```

### 参数

- `path` (string): 要处理的路径

### 返回值

- 添加了 `publicPath` 前缀的完整路径

## 使用示例

### 1. 页面跳转

```nunjucks
<!-- 基本跳转 -->
<a href="{{ 'page/list' | withPublicPath }}">列表页面</a>

<!-- 带参数的跳转 -->
<a href="{{ 'WxLiteApp/Add?miniAppId=123' | withPublicPath }}">新增小程序</a>
```

### 2. 静态资源引用

#### CSS 文件

```nunjucks
<link href="{{ 'assets/css/style.css' | withPublicPath }}" rel="stylesheet" type="text/css" />
```

#### JavaScript 文件

```nunjucks
<script src="{{ 'assets/js/app.js' | withPublicPath }}"></script>
```

#### 图片文件

```nunjucks
<img src="{{ 'assets/images/logo.png' | withPublicPath }}" alt="Logo" />
```

### 3. 组合使用

```nunjucks
<!-- 在循环中使用 -->
{% for item in items %}
  <img src="{{ item.image | withPublicPath }}" alt="{{ item.name }}">
  <a href="{{ item.url | withPublicPath }}">查看详情</a>
{% endfor %}
```

### 4. 与变量结合

```nunjucks
{% set basePath = 'assets' %}
<link href="{{ basePath + '/css/style.css' | withPublicPath }}" rel="stylesheet" />
```

## 路径处理规则

过滤器会根据路径类型进行智能处理:

### ✅ 会添加 publicPath 的路径

```nunjucks
{{ 'assets/css/style.css' | withPublicPath }}    <!-- 返回: /assets/css/style.css (如果 publicPath=/) -->
{{ 'page/list' | withPublicPath }}              <!-- 返回: /page/list (如果 publicPath=/) -->
{{ '/page/list' | withPublicPath }}             <!-- 返回: /page/list (如果 publicPath=/) -->
```

### ❌ 不会添加 publicPath 的路径

#### 完整 URL (http:// 或 https://)

```nunjucks
{{ 'https://cdn.example.com/file.js' | withPublicPath }}  <!-- 返回原路径 -->
{{ 'http://localhost:8080/api/data' | withPublicPath }}  <!-- 返回原路径 -->
```

#### 协议相对路径 (// 开头)

```nunjucks
{{ '//cdn.example.com/file.css' | withPublicPath }}  <!-- 返回原路径 -->
```

#### 空路径

```nunjucks
{{ '' | withPublicPath }}        <!-- 返回空字符串 -->
```

## 部署环境示例

### 开发环境 (publicPath=/)

```nunjucks
{{ 'assets/css/style.css' | withPublicPath }}
<!-- 渲染为: /assets/css/style.css -->
```

### 生产环境 (publicPath=/liteapp/)

```nunjucks
{{ 'assets/css/style.css' | withPublicPath }}
<!-- 渲染为: /liteapp/assets/css/style.css -->
```

### 子目录部署 (publicPath=/myapp/v1/)

```nunjucks
{{ 'assets/css/style.css' | withPublicPath }}
<!-- 渲染为: /myapp/v1/assets/css/style.css -->
```

## 常见问题

### Q1: 为什么有些路径没有添加 publicPath?

**A:** 过滤器会自动识别并跳过以下路径类型:
- 完整 URL (http:// 或 https:// 开头)
- 协议相对路径 (// 开头)
- 空路径

这是为了避免对外部链接和 CDN 资源的路径进行错误处理。

### Q2: 如何在模板中获取 publicPath 值?

**A:** 可以直接使用模板变量 `{{ publicPath }}`:

```nunjucks
<script>
  window.publicPath = '{{ publicPath }}';
</script>
```

### Q3: 过滤器和直接使用 {{ publicPath }} 有什么区别?

**A:** 两种方式都可以,推荐使用场景:
- **使用过滤器**: 适合动态路径、循环中的路径、需要处理的路径
- **直接使用变量**: 适合静态路径、明确知道路径格式的情况

```nunjucks
<!-- 推荐: 动态路径使用过滤器 -->
{% for file in cssFiles %}
  <link href="{{ file.path | withPublicPath }}" rel="stylesheet" />
{% endfor %}

<!-- 推荐: 静态路径直接使用变量 -->
<link href="{{ publicPath }}assets/css/main.css" rel="stylesheet" />
```

### Q4: 可以链式使用过滤器吗?

**A:** 可以,`withPublicPath` 可以与其他过滤器链式使用:

```nunjucks
{{ 'assets/css/style.css' | withPublicPath | upper }}
<!-- 如果其他过滤器处理字符串路径 -->
```

## 最佳实践

1. **静态资源路径**: 始终使用 `withPublicPath` 过滤器或 `{{ publicPath }}` 变量
2. **页面跳转**: 使用 `withPublicPath` 确保在不同部署环境下跳转正确
3. **外部链接**: 直接使用完整 URL,不需要经过过滤器
4. **CDN 资源**: 使用协议相对路径 (//) 或完整 URL
5. **哈希路由**: 直接使用 `#` 开头的路径,不需要过滤

## 与其他方式的对比

| 方式 | 使用场景 | 示例 |
|------|---------|------|
| `{{ publicPath }}path` | 静态路径,明确路径格式 | `{{ publicPath }}assets/css/style.css` |
| `{{ 'path' | withPublicPath }}` | 动态路径,循环中的路径 | `{{ item.path | withPublicPath }}` |
| `window.publicPath` | JavaScript 代码中 | `window.publicPath + 'assets/js/app.js'` |

## 实现原理

`withPublicPath` 过滤器在 [`vite.config.js`](../vite.config.js:121) 中实现:

```javascript
njkEnv.addFilter('withPublicPath', function(path) {
  const publicPath = this.lookup('publicPath') || '/';
  if (!path) return '';
  
  // 如果路径已经是完整URL,直接返回
  if (/^https?:\/\//.test(path) || /^\/\//.test(path)) {
    return path;
  }
  
  // 如果路径已经以 / 开头,拼接 publicPath
  if (path.startsWith('/')) {
    return publicPath === '/' ? path : publicPath.slice(0, -1) + path;
  }
  
  // 如果是相对路径,添加 publicPath
  return publicPath === '/' ? '/' + path : publicPath + path;
});
```

过滤器会自动处理路径格式,确保最终路径正确且不出现重复的斜杠。

## 相关文档

- [Vite 官方文档 - base 配置](https://vitejs.dev/config/shared-options.html#base)
- [Nunjucks 官方文档 - 自定义过滤器](https://mozilla.github.io/nunjucks/api.html#custom-filters)
- [项目配置文档](../config/README.md)
- [路径规范化工具](../src/utils/navigation.js)