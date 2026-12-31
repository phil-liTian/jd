<template>
  <div class="home lz-pane">
    欢迎使用本系统
  </div>
  <div v-show="false">
    <!-- <Editor
      api-key="1f8973l7k2l1qoihc02d0jqkh67zpjrb0n8jmoycehmb74lt"
      :init="editorInit"
      v-model="infoContent" /> -->
    <QuillEditor v-model="infoContent" />
  </div>
</template>
<script>
import { createStorage } from '@/api/storage';

export default {
  data() {
    return {
      // 先加载js配置
      infoContent: '',
      editorInit: {
        language: 'zh_CN',
        convert_urls: false,
        height: '400px',
        plugins: ['advlist', 'autolink', 'lists', 'link', 'image', 'charmap', 'preview', 'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen', 'insertdatetime', 'media', 'table', 'help', 'wordcount'],
        toolbar: 'undo redo | blocks | bold italic backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | removeformat | help',
        file_picker_callback: (callback, value, meta) => {
          let filetype = '.pdf, .txt, .zip, .rar, .7z, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .mp3, .mp4';
          let materialType = '';
          switch (meta.filetype) {
            case 'image':
              filetype = '.jpg, .jpeg, .png, .gif';
              materialType = '1';
              break;
            case 'media':
              filetype = '.mp3, .mp4';
              break;
            case 'file':
            default:
          }
          const input = document.createElement('input');
          input.setAttribute('type', 'file');
          input.setAttribute('accept', filetype);
          input.click();
          input.onchange = function () {
            const file = this.files[0];
            if (file.type === 'video/mp4' || file.type.indexOf('video') !== -1) {
              materialType = '3';
            } else if (file.type === 'audio/mpeg' || file.type === 'audio/mp3' || file.type.indexOf('audio') !== -1) {
              materialType = '2';
            }
            if (materialType === '1') {
              // 图片上传
              const fileData = new FormData();
              fileData.append('file', file);
              createStorage(fileData).then((res) => {
                if (res.data.errno === 0) {
                  // 成功则将返回的url传入callback回调函数中
                  // callback 接受两个参数， url 和 图片名称
                  // 注意图片名称必须要传
                  callback(res.data.data.url, { title: res.data.data.name });
                }
              });
            } else {
              // 音频、视频上传
              const fileData = new FormData();
              fileData.append('file', file);
              fileData.append('materialType', materialType);
              createStorage(fileData).then((res) => {
                if (res.data.errno === 0) {
                  callback(res.data.data.url, { title: res.data.data.name });
                }
              });
            }
          };
        },
      },
    };
  },
};
console.log('welcome');
</script>
<style scoped lang="scss">
</style>
