<template>
  <div class="jd-richText">
    <textarea
      ref="textareaRef"
      class="jd-richText-textarea"
      :rows="rows"
      :placeholder="placeholder"
    ></textarea>
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-24
 */
import { ref, watch, onMounted, nextTick } from 'vue';
import { useXhEditor } from './useXhEditor';

defineOptions({ name: 'JdRichText' });

const props = withDefaults(
  defineProps<{
    /** v-model 绑定的 HTML 内容 */
    modelValue?: string;
    /** 工具栏布局，默认 skin1 */
    tools?: string;
    /** 皮肤，默认 default */
    skin?: string;
    /** 编辑器高度（px），默认 300 */
    height?: number;
    /** textarea 行数（占位，编辑器初始化后由 xheditor 接管） */
    rows?: number;
    /** 占位提示文本 */
    placeholder?: string;
    /** 粘贴模式：0/1/2，默认 2（清理所有 HTML） */
    cleanPaste?: number;
    /** 自定义图片上传页 URL（带 `!` 前缀表示 iframe 模态） */
    uploadImgUrl?: string;
    /** 自定义视频上传页 URL */
    uploadVideoUrl?: string;
    /** 允许上传的图片扩展名 */
    upImgExt?: string;
  }>(),
  {
    modelValue: '',
    tools: 'skin1',
    skin: 'default',
    height: 300,
    rows: 20,
    placeholder: '',
    cleanPaste: 2,
  },
);

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void;
  (e: 'ready', editor: any): void;
}>();

const textareaRef = ref<HTMLTextAreaElement | null>(null);
const { editor, init, getHtml, setHtml, destroy } = useXhEditor();

/** 内部同步锁，避免 v-model 回写触发 watch 循环 */
let syncing = false;

const syncToParent = () => {
  if (syncing) return;
  syncing = true;
  emit('update:modelValue', getHtml());
  syncing = false;
};

onMounted(() => {
  nextTick(async () => {
    if (!textareaRef.value) {
      console.warn('[jd-richText] textareaRef 为空，跳过初始化');
      return;
    }
    try {
      await init(textareaRef.value, {
        tools: props.tools,
        skin: props.skin,
        height: props.height,
        cleanPaste: props.cleanPaste,
        upImgUrl: props.uploadImgUrl,
        upMediaUrl: props.uploadVideoUrl,
        upImgExt: props.upImgExt,
      });
      // 初始值回填
      if (props.modelValue) {
        setHtml(props.modelValue);
      }
      emit('ready', editor.value);
    } catch (e) {
      console.error('[jd-richText] 编辑器初始化失败：', e);
    }

    // 监听编辑器内容变化（失焦/源码切换时同步）
    // xheditor 无统一 change 事件，这里在 textarea 上监听 input/blur 作为兜底
    const ta = textareaRef.value;
    if (ta) {
      ta.addEventListener('blur', syncToParent);
    }
  });
});

// 外部 modelValue 变化时同步到编辑器
watch(
  () => props.modelValue,
  (val) => {
    if (syncing) return;
    if (val == null) return;
    if (val !== getHtml()) {
      setHtml(val);
    }
  },
);

defineExpose({
  /** 获取编辑器 HTML 源码 */
  getHtml,
  /** 设置编辑器 HTML 源码 */
  setHtml,
  /** 获取底层 xheditor 实例 */
  getEditor: () => editor.value,
  /** 销毁编辑器 */
  destroy,
});
</script>

<style scoped lang="scss">
.jd-richText {
  width: 100%;

  .jd-richText-textarea {
    width: 100%;
    box-sizing: border-box;
  }

  // === xhEditor 注入的 DOM 不带本组件 scoped 属性，用 :deep() 重塑外观 ===
  // 保留 xheeditor 原有的 float 工具栏布局（table-cell BFC 包含浮动，已验证可用），
  // 仅对视觉外壳做扁平化、Element-Plus 调性的现代化改造。
  :deep(.xhe_default) {
    display: block;
    font-size: 14px;
    line-height: 1.5;
    border: 1px solid #dcdfe6;
    border-radius: 6px;
    overflow: hidden;
    background: #fff;

    // 布局表格
    table.xheLayout {
      width: 100% !important;
      height: 100% !important;
      border: 0;
      background: transparent;
    }

    // 工具栏行：覆盖 inline height:1px，给足高度容纳按钮
    td.xheTool {
      height: auto !important;
      padding: 6px 8px !important;
      border: 0;
      border-bottom: 1px solid #ebeef5;
      background: #fafbfc;
    }

    // 分组标记（不可见，保持兄弟节点结构）
    .xheGStart,
    .xheGEnd {
      display: none;
    }

    // 分隔符：扁平竖线
    span.xheSeparator {
      width: 1px !important;
      height: 18px !important;
      margin: 4px 6px !important;
      background: #dcdfe6 !important;
    }

    // 工具栏按钮：扁平、圆角、过渡、hover 高亮
    a.xheButton {
      margin: 1px !important;
      padding: 0;
      border: 1px solid transparent !important;
      border-radius: 4px;
      background: transparent;
      opacity: 1 !important;
      filter: none;
      transition: background-color 0.15s, border-color 0.15s;

      > span {
        margin: 4px !important;
      }

      // 隐藏「关于 xhEditor」广告按钮
      &[cmd='About'] {
        display: none !important;
      }

      &:hover {
        background: #ecf5ff;
        border-color: #c6e2ff !important;
      }

      &.xheActive {
        background: #d9ecff;
        border-color: #b3d8ff !important;
      }
    }

    // 编辑区 iframe
    .xheIframeArea {
      height: 100% !important;
      background: #fff;
    }
    iframe {
      border: 0;
      background: #fff;
    }
  }
}
</style>

<!-- 全局（非 scoped）：xheeditor 的上传/媒体模态 .xheModal 被 append 到 body，
     不在组件 scoped 范围内，需全局规则。
     模态 iframe 默认 inline，导致 width:100%/height:100% 被忽略、压成 0 尺寸，
     upload.html 不可见。强制 block 让尺寸生效。 -->
<style>
.xheModal iframe {
  display: block !important;
  width: 100% !important;
  height: 100% !important;
  border: 0;
  background: #fff;
}
</style>
