---
name: mf-richtext-integration
description: >
  接入模块联邦(MF)远端富文本编辑器组件(jd-richText)的标准指南。
  当用户需要在当前项目中接入/使用基于 xhEditor 封装的富文本编辑能力
  （内容编辑、图片/视频上传、HTML 取值赋值）时使用此 skill。
  当用户提到接入富文本、接入 jd-richText、MF 富文本组件、远程编辑器、
  remoteApp/JDRichText 时应激活此 skill。
---

# MF 富文本编辑器接入指南

- 适用范围：通过模块联邦消费 `crm.base` 基座 `./JDRichText` 导出的 `jd-richText` 组件
- 触发场景：当用户需要在当前项目中接入富文本编辑（含图片/视频上传）功能时
- 前置依赖：`vite.config.ts` 已配置 `remotes.remoteApp`

## 1. 接入流程

按以下步骤完成富文本组件的接入：

### 步骤 1：声明模块类型（`src/types/remoteApp.d.ts`）

在类型声明文件中追加 `remoteApp/JDRichText` 模块声明（如已存在则跳过）：

```ts
declare module 'remoteApp/JDRichText' {
  import { DefineComponent } from 'vue';

  const component: DefineComponent<{
    /** v-model 绑定的 HTML 内容 */
    modelValue?: string;
    /** 工具栏布局：full / simple / mini / mfull / skin1（默认 skin1） */
    tools?: string;
    /** 皮肤：default / nostyle / o2007blue / o2007silver / vista（默认 default） */
    skin?: string;
    /** 编辑器高度 px（默认 300） */
    height?: number;
    /** textarea 行数，占位值（默认 20） */
    rows?: number;
    /** 占位提示文本 */
    placeholder?: string;
    /** 粘贴模式：0 不清理 / 1 仅清理 Word / 2 清理所有 HTML（默认 2） */
    cleanPaste?: number;
    /** 自定义图片上传页 URL（带 `!` 前缀表示 iframe 模态） */
    uploadImgUrl?: string;
    /** 自定义视频上传页 URL */
    uploadVideoUrl?: string;
    /** 允许上传的图片扩展名（默认 'jpg,jpeg,gif,png'） */
    upImgExt?: string;
  }> & {
    /** 获取编辑器 HTML 源码 */
    getHtml: () => string;
    /** 设置编辑器 HTML 源码 */
    setHtml: (html: string) => void;
    /** 获取底层 xheditor 实例 */
    getEditor: () => any;
    /** 销毁编辑器 */
    destroy: () => void;
  };

  export default component;
}
```

**命名约定**：模块名与基座 `vite.config.ts` 中 `exposes['./JDRichText']` 严格一致，导入路径固定为 `remoteApp/JDRichText`。

### 步骤 2：在视图/业务文件中引用

#### 异步引用（推荐，按需加载、避免首屏加载 xhEditor 资源树）

```ts
const JdRichText = defineAsyncComponent(() => import('remoteApp/JDRichText'));
```

#### 同步引用（仅当编辑器在首屏关键路径时使用）

```ts
import JdRichText from 'remoteApp/JDRichText';
```

### 步骤 3：典型用法

#### 场景 A：基础双向绑定

```vue
<template>
  <jd-rich-text v-model="html" :height="400" placeholder="请输入内容" />
  <el-button @click="submit">提交</el-button>
</template>

<script setup lang="ts">
  import { ref } from 'vue';
  import { defineAsyncComponent } from 'vue';

  const JdRichText = defineAsyncComponent(() => import('remoteApp/JDRichText'));
  const html = ref('<p>初始内容</p>');

  const submit = () => {
    console.log('提交的 HTML：', html.value);
  };
</script>
```

#### 场景 B：通过 ref 调用暴露方法

```vue
<template>
  <jd-rich-text ref="editorRef" v-model="html" />
  <el-button @click="handleGet">获取内容</el-button>
  <el-button @click="handleSet">回填内容</el-button>
</template>

<script setup lang="ts">
  import { ref, defineAsyncComponent } from 'vue';

  const JdRichText = defineAsyncComponent(() => import('remoteApp/JDRichText'));
  const editorRef = ref<InstanceType<typeof JdRichText>>();
  const html = ref('');

  const handleGet = () => {
    console.log('当前 HTML：', editorRef.value?.getHtml());
  };
  const handleSet = () => {
    editorRef.value?.setHtml('<p>从外部回填</p>');
  };
</script>
```

#### 场景 C：监听编辑器就绪、自定义上传配置

```vue
<template>
  <jd-rich-text
    v-model="html"
    tools="full"
    skin="o2007blue"
    :clean-paste="1"
    :upload-img-url="customImgUpload"
    @ready="handleReady"
  />
</template>

<script setup lang="ts">
  import { ref, defineAsyncComponent } from 'vue';

  const JdRichText = defineAsyncComponent(() => import('remoteApp/JDRichText'));
  const html = ref('');
  // `!` 前缀表示走 iframe 模态上传页
  const customImgUpload = '!/my/upload.html';

  const handleReady = (editor: any) => {
    console.log('xheditor 实例已就绪：', editor);
  };
</script>
```

## 2. Props 速查

| 属性名           | 类型     | 默认值               | 说明                                                          |
| ---------------- | -------- | -------------------- | ------------------------------------------------------------- |
| `modelValue`     | `string` | `''`                 | v-model 绑定的 HTML 内容                                      |
| `tools`          | `string` | `'skin1'`            | 工具栏按钮布局（`full`/`simple`/`mini`/`mfull`/`skin1`）      |
| `skin`           | `string` | `'default'`          | 皮肤（`default`/`nostyle`/`o2007blue`/`o2007silver`/`vista`） |
| `height`         | `number` | `300`                | 编辑器高度（px）                                              |
| `rows`           | `number` | `20`                 | textarea 行数（占位，初始化后由 xheditor 接管）               |
| `placeholder`    | `string` | `''`                 | 占位提示文本                                                  |
| `cleanPaste`     | `number` | `2`                  | 粘贴模式：0 不清理 / 1 仅清理 Word / 2 清理所有 HTML          |
| `uploadImgUrl`   | `string` | 基座内置上传页       | 自定义图片上传页 URL（带 `!` 前缀表示 iframe 模态）           |
| `uploadVideoUrl` | `string` | 基座内置上传页       | 自定义视频上传页 URL                                          |
| `upImgExt`       | `string` | `'jpg,jpeg,gif,png'` | 允许上传的图片扩展名                                          |

## 3. Events 速查

| 事件名              | 回调参数          | 说明                         |
| ------------------- | ----------------- | ---------------------------- |
| `update:modelValue` | `(value: string)` | 编辑器内容变化（失焦时同步） |
| `ready`             | `(editor: any)`   | xheditor 实例初始化完成      |

## 4. 暴露方法速查（defineExpose / ref 调用）

| 方法名          | 返回值   | 说明                             |
| --------------- | -------- | -------------------------------- |
| `getHtml()`     | `string` | 获取编辑器 HTML 源码             |
| `setHtml(html)` | `void`   | 设置编辑器 HTML 源码             |
| `getEditor()`   | `any`    | 获取底层 xheditor 实例           |
| `destroy()`     | `void`   | 销毁编辑器（组件卸载时自动调用） |

## 5. 注意事项

1. **不要本地重复封装**：基座已通过 MF 暴露 `JDRichText`，消费端不应再自行 copy `jd-richText` 组件或重复封装 xhEditor，直接 `import('remoteApp/JDRichText')` 即可。
2. **类型声明必须同步**：`remoteApp.d.ts` 中的 Props/方法签名须与基座实际导出严格一致；基座升级组件（如新增 Prop）时消费端需同步声明。
3. **CSP 限制**：xhEditor 内部上传回调与 ajax 上传使用了 `eval`，宿主应用 Content-Security-Policy 的 `script-src` 须允许 `'unsafe-eval'`，否则上传流程会失败。
4. **上传域名由基座 env 注入**：图片/视频上传域名由基座 `.env` 读取并通过查询参数透传给上传页，消费端无需配置；仅在自定义 `uploadImgUrl`/`uploadVideoUrl` 时需自行保证上传端点契约（返回 `{err:'', msg:'<url>'}` 或 `{err:'', msg:{url:'<url>'}}`）。
5. **全局 jQuery 污染**：组件会把 jQuery 挂到 `window.$`/`window.jQuery`，若宿主已有 jQuery 会被覆盖（基座已确认接受，消费端需知悉）。
6. **加载时机**：编辑器自带 270+ xhEditor 静态资源树与 jQuery，体积较大，首屏非关键路径一律使用 `defineAsyncComponent` 异步加载。
7. **取值时机**：`update:modelValue` 在编辑器**失焦**时触发，提交前若需拿最新内容建议调用 `editorRef.value?.getHtml()` 而非仅依赖 `v-model`。
8. **多实例**：xhEditor 内部用自增 `xCount` 生成唯一 ID，支持同页多实例；组件卸载时自动销毁，无需手动 `destroy()`。

## 6. 完整接入检查清单

- [ ] `src/types/remoteApp.d.ts` 已声明 `remoteApp/JDRichText` 模块及 Props/方法签名
- [ ] 业务代码中通过 `defineAsyncComponent(() => import('remoteApp/JDRichText'))` 或 `import` 引用
- [ ] 未在本地重复 copy 或封装 jd-richText 组件
- [ ] 宿主 CSP `script-src` 允许 `'unsafe-eval'`（上传功能依赖）
- [ ] 取值场景确认了用 `getHtml()` 还是依赖 `v-model`
- [ ] TypeScript 编译无错误
- [ ] 开发环境可从远端正常加载并初始化编辑器
