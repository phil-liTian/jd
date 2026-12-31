# 富文本编辑器使用指南

> 本项目包含 **2 个富文本组件**，均基于 `vue-quill-editor`。新天地（xtd）模块统一使用 `QuillEditor`。

---

## 组件对比

| 属性 | QuillEditor | Editor（旧） |
|------|-------------|-------------|
| 路径 | `@/components/QuillEditor` | `@/components/Editor` |
| 图片上传 | ✅ 内置 `quill-image-uploader` 插件 | ✅ 手动 `el-upload` 辅助 |
| 高度控制 | ✅ `height` prop 直接设置 | ❌ 依赖外层容器 CSS |
| 工具栏模式 | ✅ 7 种预设 `toolbarMode` | ❌ 固定一套 |
| 禁用模式 | ✅ `disabled` prop | ❌ 无 |
| 双击图片改宽 | ✅ 支持 | ❌ 无 |
| 使用量 | 80+ 处（主力） | 3 处（逐步废弃） |
| 推荐使用 | ✅ 是 | ❌ 否 |

---

## QuillEditor 用法

### 基本示例

```vue
<template>
  <div class="editor-wrap">
    <QuillEditor v-model="content" :height="300" />
  </div>
</template>

<script>
import QuillEditor from '@/components/QuillEditor'

export default {
  components: { QuillEditor },
  data() {
    return {
      content: ''
    }
  }
}
</script>

<style scoped>
.editor-wrap {
  width: 600px;
}
</style>
```

### Props

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `value` / `v-model` | String | `""` | 编辑器内容（HTML） |
| `height` | Number | `400` | 编辑区域高度（px） |
| `toolbarMode` | Number/String | `3` | 工具栏模式，见下表 |
| `placeholder` | String | `"请输入内容"` | 占位提示 |
| `disabled` | Boolean | `false` | 是否禁用（切换为 bubble 主题） |
| `maxSize` | Number | `5` | 上传图片大小限制（MB） |
| `id` | String | `"quillEditorID"` | 编辑器 DOM ID，多实例时需区分 |

### toolbarMode 工具栏模式

| 模式 | 工具 | 适用场景 |
|------|------|----------|
| `0` | 全功能（加粗/斜体/列表/标题/颜色/字体/对齐/链接/图片/视频） | 通用富文本 |
| `1` | 图片/视频/清除 | 仅多媒体 |
| `2` | 图片/视频/清除/代码 | 多媒体+代码 |
| `3`（默认） | 全功能（自定义字号 12px~40px） | **推荐**，新天地模块默认 |
| `4` | 加粗/斜体/下划线/列表/标题/颜色/对齐/链接/图片/视频 | 精简版 |
| `5` | 加粗/斜体/下划线/列表/颜色/insert | 最精简 |
| `6` | 加粗/斜体/下划线/删除线 | 纯文本格式 |
| `7` | 加粗/颜色 | 极简 |

### 图片上传

- 点击工具栏图片按钮 → 触发隐藏 `<input type="file">` → 调用 `uploadSuccess` 上传
- 支持 GIF / JPEG / JPG / PNG / SVG
- 上传后自动插入到光标位置
- **双击图片**可弹窗修改宽度

---

## 注意事项

### 1. 外层容器只需设宽度，不需要设高度

QuillEditor 内部通过 `this.editor.container.style.height = '${this.height}px'` 直接设置高度，外层容器不需要固定高度：

```css
/* ✅ 正确 */
.editor-wrap {
  width: 600px;
}

/* ❌ 不需要 */
.editor-wrap {
  width: 600px;
  height: 300px;  /* 多余，QuillEditor 自己管高度 */
}
```

### 2. 多实例时必须传不同 `id`

```vue
<QuillEditor id="editor1" v-model="content1" />
<QuillEditor id="editor2" v-model="content2" />
```

### 3. 表单校验

QuillEditor 通过 `v-model` 同步内容，可直接配合 `el-form` 校验：

```vue
<el-form-item label="富文本内容：" prop="content"
  :rules="[{ required: true, message: '请填写富文本内容', trigger: 'blur' }]">
  <QuillEditor v-model="formData.content" :height="300" />
</el-form-item>
```

### 4. 禁止使用旧版 Editor 组件

新功能统一使用 `QuillEditor`。已有 `Editor` 引用逐步迁移：

```js
// ❌ 不要
import Editor from '@/components/Editor'

// ✅ 使用
import QuillEditor from '@/components/QuillEditor'
```

---

## 已迁移文件清单

| 文件 | 原组件 | 现组件 |
|------|--------|--------|
| `src/views/custom/xtd/service/index.vue` | Editor | QuillEditor |
| `src/views/custom/xtd/pointsExchange/ruleConfig.vue` | Editor | QuillEditor |
| `src/views/custom/gh/pet/agreement.vue` | Editor | 待迁移 |
