# mp-layout-menu

菜单布局组件

## 安装

```bash
pnpm install
```

## 开发

```bash
pnpm dev
```

## 使用方式

### 基础使用

```html
<mp-layout app-id="xxx"></mp-layout>
```

### Side-Menu 样式自定义（sysMenuType === 2）

支持通过 HTML 属性自定义二级菜单的侧边栏颜色配置：

| 属性名 | 说明 | 默认值 |
|--------|------|--------|
| `side-menu-bg-color` | 侧边菜单背景色 | `#4a90e2` |
| `side-menu-active-bg-color` | 高亮菜单项背景色 | `#fff` |
| `side-menu-text-color` | 默认菜单项字体颜色 | `#fff` |
| `side-menu-active-text-color` | 高亮菜单项字体颜色 | `#4a90e2` |

### 示例

```html
<mp-layout 
  app-id="xxx"
  side-menu-bg-color="#333333"
  side-menu-active-bg-color="#ffcc00"
  side-menu-text-color="#ffffff"
  side-menu-active-text-color="#333333"
></mp-layout>
```

支持任意有效的 CSS 颜色值（颜色名、十六进制、rgb、rgba 等）。

## 接入步骤

详细接入步骤请参考 [接入步骤.md](./接入步骤.md)