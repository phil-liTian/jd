<template>
  <QuillEditor
    :style="{width: '100%', height: height, 'border-radius': '0 0 4px 4px'}"
    ref="quillEditor"
    :content="props.modelValue"
    @update:content="handleUpdateContent"
    contentType="html"
    :options="editorOptions"
    v-bind="attrs"
  />
</template>

<script setup lang="ts">
import { QuillEditor } from '@vueup/vue-quill';
import '@vueup/vue-quill/dist/vue-quill.snow.css';
import { createStorage } from '@/api/storage';

interface Props {
  modelValue: string;
  height: string
}
const PropData = withDefaults(defineProps<Props>(), {
  modelValue: '',
  height: '300px'
});
const props = ref(PropData);
const attrs = useAttrs();
const emit = defineEmits(['update:modelValue']);
const handleUpdateContent = (value: string) => {
  emit('update:modelValue', value);
}
// 详细介绍富文本初始化
const quillEditor = ref<any>(null);
const imageHandler = async () => {
  const input = document.createElement('input');
  input.setAttribute('type', 'file');
  input.setAttribute('accept', 'image/*');
  input.setAttribute('multiple', 'true');
  input.click();

  input.onchange = async () => {
    const files = input.files || [];
    if (files.length) {
      const quill = quillEditor.value.getQuill();
      const range = quill.getSelection(true);
      quill.setSelection(range.index + 1);

      for (let i = 0; i < files.length; i++) {
        const file = files[i];
        if ((file.size / 1024) > 2048) {
          ElMessage({
            type: 'error',
            message: '上传失败，单张图片不可大于2M，请重新上传',
          });
          return;
        };
        const formData = new FormData();
        formData.append('file', file);

        createStorage(formData)
          .then((res) => {
            quill.insertEmbed(range.index + i, 'image', res.data.data.url);
          })
          .catch(() => {
            ElMessage({
              type: 'error',
              message: '上传失败，请重新上传',
            });
          });
      }
    }
  };
};
onMounted(() => {
  const quill = quillEditor.value.getQuill();
    quill.root.addEventListener(
      'paste',
      (evt:any) => {
        if (
          evt.clipboardData &&
          evt.clipboardData.files &&
          evt.clipboardData.files.length
        ) {
          evt.preventDefault();
          [].forEach.call(evt.clipboardData.files, async (file: any) => {
            if (!file.type.match(/^image\/(gif|jpe?g|a?png|bmp)/i)) {
              return false
            }
            const range = quill.getSelection(true);
            const formData = new FormData()
            formData.append('file', file) //后台上传接口的参数名
            // 实现上传
            try {
              await createStorage(formData).then((response) => {
                const imgSrc = response.data.data.url; // 假设服务器返回的图片 URL 在 response.data.url
                quill.insertEmbed(range.index, 'image', imgSrc);
                quill.setSelection(range.index+1)
              }).catch(() => {
                ElMessage({
                  type: 'error',
                  message: '上传失败，请重新上传',
                });
              })
            } catch (error) {
              console.error('图片上传失败', error);
            }
          })
        }
      }
    )
})

const editorOptions = {
  theme: 'snow',
  modules: {
    toolbar: {
      container: [
        ['bold', 'italic', 'underline', 'strike'],
        ['blockquote', 'code-block'],
        ['image', 'video', 'formula'],

        [{ 'header': 1 }, { 'header': 2 }],
        [{ 'list': 'ordered'}, { 'list': 'bullet' }, { 'list': 'check' }],
        [{ 'script': 'sub'}, { 'script': 'super' }],
        [{ 'indent': '-1'}, { 'indent': '+1' }],
        [{ 'direction': 'rtl' }],

        [{ 'size': ['small', false, 'large', 'huge'] }],
        [{ 'header': [1, 2, 3, 4, 5, 6, false] }],

        [{ 'color': [] }, { 'background': [] }],
        [{ 'font': [] }],
        [{ 'align': [] }],

        ['clean']
      ],
      handlers: {
        image: imageHandler
      }
    },
  }
};
</script>

<style lang="scss" scoped></style>
