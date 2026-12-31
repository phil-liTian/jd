# JD RichText 富文本组件

## 组件概述

`jd-richText` 是基于 jQuery xhEditor 1.1.14 封装的 Vue3 富文本编辑器组件，为京东业务场景提供可视化 XHTML 编辑能力。组件自带 jQuery 依赖与兼容 shim、自带 xhEditor 静态资源树（skins/emots/plugins/上传页等），通过自写 Vite 插件在 dev 与 build 阶段统一暴露静态资源；上传相关域名统一从 `.env` 读取，按环境区分。

> 本组件由 `src/mc-richtext/index.vue` 原型重构而来：原组件假设宿主已全局注入 `window.$`，且上传 URL 用相对路径（在 `/a/base/` 客户端路由下会错位）。本组件修正了这些问题，改为自带依赖、editorRoot 绝对路径、env 注入域名。

## 功能特性

- **自带依赖**：内置 jQuery 4 + `$.browser`/`$.nodeName` 兼容 shim，宿主无需预装 jQuery。
- **自带资源**：270+ xhEditor 静态文件（皮肤、表情、上传页）打包于 `source/`，Vite 插件统一服务。
- **环境隔离**：图片/视频上传域名、CDN 域名统一从 `.env` 读取，dev/preview/prod 自动切换。
- **Vue3 风格**：Composition API + `<script setup lang="ts">`，`v-model` 双向绑定，`ref` 暴露方法。
- **粘贴净化**：默认 `cleanPaste:2` 清理所有 HTML，且粘贴时过滤 `<img>`（沿用原原型）。
- **图片/视频上传**：通过 iframe 模态上传页（`upload.html`/`upload2.html`），域名由 env 透传。

## 组件结构

```
jd-richText/
├── jd-richText.vue        # 主组件（Vue3 SFC）
├── useXhEditor.ts          # 组合式：加载 jQuery+xheditor、初始化/取值/销毁
├── jquery-compat.ts        # $.browser / $.nodeName 兼容 shim
├── env.ts                  # 集中读取 import.meta.env 域名变量
├── readme.md               # 本文档
└── source/                 # xhEditor 静态资源树（含改造后的 upload.html/upload2.html）
```

根目录还有 `vite.jd-richText-static.ts` —— Vite 插件，负责把 `source/` 在 dev/build 暴露到 `BASE_URL + 'jd-richText/source/'`。

## 使用方法

### 基础用法

```vue
<template>
  <jd-richText v-model="html" :height="400" />
</template>

<script setup lang="ts">
import { ref } from 'vue';
import JdRichText from '@/components/jd-business/jd-richText/jd-richText.vue';

const html = ref('<p>初始内容</p>');
</script>
```

### 通过 ref 调用方法

```vue
<template>
  <jd-richText ref="editorRef" v-model="html" />
  <el-button @click="handleGet">获取内容</el-button>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import JdRichText from '@/components/jd-business/jd-richText/jd-richText.vue';

const editorRef = ref<InstanceType<typeof JdRichText>>();
const html = ref('');

const handleGet = () => {
  console.log('当前 HTML：', editorRef.value?.getHtml());
};
</script>
```

### 联邦远程引入（模块联邦）

本组件已在 `vite.config.ts` federation `exposes` 注册为 `./JDRichText`，宿主应用可通过模块联邦远程加载：

```ts
// 宿主应用
const JdRichText = defineAsyncComponent(() => import('crm-base/JDRichText'));
```

## API 文档

### Props

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `modelValue` | `string` | `''` | v-model 绑定的 HTML 内容 |
| `tools` | `string` | `'skin1'` | 工具栏布局（`full`/`simple`/`mini`/`mfull`/`skin1`） |
| `skin` | `string` | `'default'` | 皮肤（`default`/`nostyle`/`o2007blue`/`o2007silver`/`vista`）。注意：`tools` 是按钮布局，`skin` 是皮肤，二者不同 |
| `height` | `number` | `300` | 编辑器高度（px） |
| `rows` | `number` | `20` | textarea 行数（占位，初始化后由 xheditor 接管） |
| `placeholder` | `string` | `''` | 占位提示文本 |
| `cleanPaste` | `number` | `2` | 粘贴模式：0 不清理 / 1 仅清理 Word / 2 清理所有 HTML |
| `uploadImgUrl` | `string` | — | 自定义图片上传页 URL（带 `!` 前缀表示 iframe 模态） |
| `uploadVideoUrl` | `string` | — | 自定义视频上传页 URL |
| `upImgExt` | `string` | `'jpg,jpeg,gif,png'` | 允许上传的图片扩展名 |

### Events

| 事件名 | 回调参数 | 说明 |
|--------|----------|------|
| `update:modelValue` | `(value: string)` | 编辑器内容变化（失焦时同步） |
| `ready` | `(editor: any)` | xheditor 实例初始化完成 |

### 暴露方法（defineExpose）

| 方法名 | 返回值 | 说明 |
|--------|--------|------|
| `getHtml()` | `string` | 获取编辑器 HTML 源码 |
| `setHtml(html)` | `void` | 设置编辑器 HTML 源码 |
| `getEditor()` | `any` | 获取底层 xheditor 实例 |
| `destroy()` | `void` | 销毁编辑器（组件卸载时自动调用） |

## 环境变量配置

`.env.development` / `.env.preview` / `.env.production` 中需配置以下变量（已默认添加）：

| 变量名 | 说明 | dev/preview | production |
|--------|------|-------------|------------|
| `VITE_APP_IMG_URL` | 图片展示/结果域名 | `https://i1-t.mallcoo.cn` | `https://i1.mallcoo.cn` |
| `VITE_APP_UPLOAD_URL` | 图片上传服务基址（带尾斜杠） | `https://upload3-t.mallcoo.cn/` | `https://upload3.mallcoo.cn/` |
| `VITE_APP_VIDEO_UPLOAD_URL` | 视频上传服务基址（带尾斜杠） | `https://upload3-t.mallcoo.cn/` | `https://upload3.mallcoo.cn/` |
| `VITE_APP_CDN_URL` | 上传 iframe 依赖的 CDN（app.js/uploadify） | `//i0.mallcoo.net` | `//i0.mallcoo.net` |

组件运行时通过查询参数（`upDomain`/`imgDomain`/`noneUrl`）把上述域名透传给 `upload.html`/`upload2.html`，上传页内 `getUrlParams` 读取并使用。域名唯一来源为 `.env`，不再有 parenthost 嗅探回退。

## 静态资源服务

`source/` 下的 270+ 文件由 `vite.jd-richText-static.ts` 插件服务：

- **dev**：`configureServer` 中间件直接从 src 目录读取，路径 `/a/base/jd-richText/source/...`
- **build**：`generateBundle` 把整树 emit 到产物 `dist/jd-richText/source/...`

`useXhEditor` 通过注入 `<script src>` 加载 `xheditor-1.1.14-zh-cn.js`（满足内核 editorRoot 自动探测），并在初始化时显式传 `editorRoot` 覆盖探测结果，最稳健。

## 注意事项与限制

1. **CSP 要求**：xhEditor 在 `showIframeModal`（上传回调）与 `startUpload`（ajax 上传）中使用了 `eval`，宿主应用的 Content-Security-Policy 的 `script-src` 须允许 `'unsafe-eval'`，否则上传流程会失败。

2. **上传 iframe 依赖外部 CDN**：`upload.html`/`upload2.html` 通过 `//i0.mallcoo.net` 加载 jQuery-uploadify/uploadifive 及 `app.js`（定义 `App.img_folder`/`App.getNewImage` 等）。该 CDN 暂未本地化，若不可达则上传不可用。如需隔离可扩展 `VITE_APP_CDN_URL` 模板化这些 `<script src>`（本次未做，vendoring uploadify 超出范围）。

3. **ajax 上传端点契约**：默认走 iframe 模态上传页（`!` 前缀）。若改用 ajax JSON 端点（去掉 `!`），端点须返回 `{err:'', msg:'<url>'}` 或 `{err:'', msg:{url:'<url>'}}`，否则 xhEditor 会报"上传接口发生错误"。

4. **`none.html` 跨域回调**：上传完成后，上传页通过 `window.name` + 重定向 `none.html` 把结果传回编辑器。本组件提供本地 0 字节 `source/none.html` 并通过 `noneUrl` 查询参数指定其路径，避免命中宿主 404。

5. **全局 jQuery 污染**：组件会把 jQuery 挂到 `window.$`/`window.jQuery`。若宿主已有自己的 jQuery，会被覆盖（本设计为满足 xhEditor IIFE 注入，已确认接受）。

6. **多实例**：xhEditor 内部用自增 `xCount` 生成唯一 ID，支持多实例。组件卸载时自动 `.xheditor(false)` 销毁。

## 更新日志

### v1.0.0 (2026-07-24)
- ✨ 由 `src/mc-richtext/index.vue` 原型重构为 Vue3 风格组件
- ✨ 内置 jQuery 4 + `$.browser`/`$.nodeName` 兼容 shim
- ✨ 自写 Vite 插件服务 270+ 静态资源（dev/build 一致）
- ✨ 上传域名统一抽取到 `.env`，按环境区分
- ✨ 修正原相对路径 bug，改用 editorRoot 绝对路径
- ✨ 提供 `none.html` 本地占位，消除对宿主 404 的依赖
- ✨ 联邦暴露为 `./JDRichText`
