<template>
  <div>
    <!-- 图片上传组件辅助-->
    <el-upload
      class="avatar-uploader"
      :class="refN1"
      action="#"
      name="img"
      :headers="header"
      :show-file-list="false"
      :http-request="
        obj => {
          return handleAvatarSuccess(obj, refN1)
        }
      "
      :on-error="uploadError"
      :before-upload="beforeUpload"
      style="height:0"
    >
    </el-upload>

    <quill-editor
      class="editor"
      v-model="content"
      :ref="refN1"
      :options="editorOption"
      @blur="onEditorBlur($event)"
      @focus="onEditorFocus($event)"
      @change="onEditorChange($event)"
    >
    </quill-editor>
  </div>
</template>
<script>
import { uploadSuccess } from '@/utils'
// 工具栏配置
const toolbarOptions = [
  ['bold',"italic", 'underline', "strike"], // 加粗 斜体 下划线 删除线
  // [{ header: 1 }, { header: 2 }], // 1、2 级标题
  [{ list: 'ordered' }, { list: 'bullet' }], // 有序、无序列表
  [{ indent: '-1' }, { indent: '+1' }], // 缩进
  //[{ size: ['small', ,'large', 'huge']}], // 字体大小
   [{'size': ['12px', '14px', '16px' ,'18px', '20px', '24px', '32px', '48px']}],
  // [{ header: [1, 2, 3, 4, 5, 6, false] }], // 标题
  [{ color: [] }, { background: [] }], // 字体颜色、字体背景颜色
  [{ align: [] }], // 对齐方式
  ['clean'], // 清除文本格式
  ['link', 'image'], // 链接、图片、视频
]


import { UpLoad } from '@/api/upload'

import {Quill, quillEditor } from 'vue-quill-editor'
import 'quill/dist/quill.core.css'
import 'quill/dist/quill.snow.css'
import 'quill/dist/quill.bubble.css'

let fontSizeStyle = Quill.import('attributors/style/size');
fontSizeStyle.whitelist = ['12px', '14px', '16px' ,'18px', '20px', '24px', '32px', '48px'];
Quill.register(fontSizeStyle, true);

export default {
  props: {
    /*编辑器的内容*/
    value: {
      type: String,
    },
    /*图片大小*/
    maxSize: {
      type: Number,
      default: 4000, //kb
    },
  },

  components: {
    quillEditor,
  },
  watch: {
    value(v1, v2) {
      if (v1 !== v2) {
        this.content = v1
      }
    },
  },
  data() {
    let _this = this
    const refN1 = 'ref_' + parseInt(Math.random() * 100)
    return {
      refN1,
      content: this.value,
      quillUpdateImg: false, // 根据图片上传状态来确定是否显示loading动画，刚开始是false,不显示
      editorOption: {
        placeholder: '',
        theme: 'snow', // or 'bubble'
        placeholder: '您想说点什么？',
        modules: {
          toolbar: {
            container: toolbarOptions,
            // container: "#toolbar",
            handlers: {
              image: function(value) {
                if (value) {
                  // 触发input框选择图片文件
                  // document.querySelector('.avatar-uploader input').click();
                  document.querySelector(`.${refN1} input`).click()
                } else {
                  this.quill.format('image', false)
                }
              },
              // link: function(value) {
              //   if (value) {
              //     var href = prompt('请输入url');
              //     this.quill.format("link", href);
              //   } else {
              //     this.quill.format("link", false);
              //   }
              // },
            },
          },
        },
      },
      header: {
        // token: sessionStorage.token
      }, // 有的图片服务器要求请求头需要有token
    }
  },

  methods: {
    onEditorBlur() {
      //失去焦点事件
    },
    onEditorFocus() {
      //获得焦点事件
    },
    onEditorChange() {
      //内容改变事件
      this.$emit('input', this.content)
    },

    // 富文本图片上传前
    beforeUpload() {
      // 显示loading动画
      this.quillUpdateImg = true
    },
    async handleAvatarSuccess(obj, refN1) {
      let res = await uploadSuccess(obj)
      // res为图片服务器返回的数据
      // 获取富文本组件实例
      let quill = this.$refs[refN1].quill

      // 如果上传成功
      if (res) {
        // 获取光标所在位置
        let length = quill.getSelection().index
        // 插入图片  res.url为服务器返回的图片地址
        quill.insertEmbed(length, 'image', res.prev)
        // 调整光标到最后
        quill.setSelection(length + 1)
      } else {
        this.$message.error('图片插入失败')
      }
      // loading动画消失
      this.quillUpdateImg = false
      return false
    },

    // 富文本图片上传失败
    uploadError() {
      // loading动画消失
      this.quillUpdateImg = false
      this.$message.error('图片插入失败')
    },
  },
}
</script>

<style lang="scss">
.ql-container.ql-snow {
  height: calc(100% - 49px);
}
</style>

<style lang="scss" scoped>
.editor {
  line-height: normal !important;
  height: 100%;
  min-height: 100px;
}

::v-deep .ql-snow .ql-tooltip[data-mode='link']::before {
  content: '请输入链接地址:';
}
::v-deep .ql-snow .ql-tooltip.ql-editing a.ql-action::after {
  border-right: 0px;
  content: '保存';
  padding-right: 0px;
}

::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item::before {
  content: '14px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='small']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='small']::before {
  content: '10px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='large']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='large']::before {
  content: '18px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='huge']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='huge']::before {
  content: '32px';
}

::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item::before {
  content: '文本';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='1']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='1']::before {
  content: '标题1';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='2']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='2']::before {
  content: '标题2';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='3']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='3']::before {
  content: '标题3';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='4']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='4']::before {
  content: '标题4';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='5']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='5']::before {
  content: '标题5';
}
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-label[data-value='6']::before,
::v-deep .ql-snow .ql-picker.ql-header .ql-picker-item[data-value='6']::before {
  content: '标题6';
}

::v-deep .ql-snow .ql-picker.ql-font .ql-picker-label::before,
::v-deep .ql-snow .ql-picker.ql-font .ql-picker-item::before {
  content: '标准字体';
}
::v-deep .ql-snow .ql-picker.ql-font .ql-picker-label[data-value='serif']::before,
::v-deep .ql-snow .ql-picker.ql-font .ql-picker-item[data-value='serif']::before {
  content: '衬线字体';
}
::v-deep .ql-snow .ql-picker.ql-font .ql-picker-label[data-value='monospace']::before,
::v-deep .ql-snow .ql-picker.ql-font .ql-picker-item[data-value='monospace']::before {
  content: '等宽字体';
}

.ql-editor .ql-size-12px {
  font-size: 12px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='12px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='12px']::before {
  content: '12px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='12px']::before {
  font-size: 12px;
}

.ql-editor .ql-size-14px {
  font-size: 14px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='14px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='14px']::before {
  content: '14px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='14px']::before {
  font-size: 14px;
}

.ql-editor .ql-size-16px {
  font-size: 16px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='16px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='16px']::before {
  content: '16px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='16px']::before {
  font-size: 16px;
}

.ql-editor .ql-size-18px {
  font-size: 18px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='18px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='18px']::before {
  content: '18px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='18px']::before {
  font-size: 18px;
}

.ql-editor .ql-size-20px {
  font-size: 20px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='20px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='20px']::before {
  content: '20px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='20px']::before {
  font-size: 20px;
}

.ql-editor .ql-size-22px {
  font-size: 22px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='22px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='22px']::before {
  content: '22px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='22px']::before {
  font-size: 22px;
}

.ql-editor .ql-size-24px {
  font-size: 24px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='24px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='24px']::before {
  content: '24px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='24px']::before {
  font-size: 24px;
}

.ql-editor .ql-size-32px {
  font-size: 32px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='32px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='32px']::before {
  content: '32px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='32px']::before {
  font-size: 32px;
}

.ql-editor .ql-size-48px {
  font-size: 48px;
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-label[data-value='48px']::before,
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='48px']::before {
  content: '48px';
}
::v-deep .ql-snow .ql-picker.ql-size .ql-picker-item[data-value='48px']::before {
  font-size: 48px;
}
</style>
