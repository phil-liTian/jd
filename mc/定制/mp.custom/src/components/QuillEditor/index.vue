<template>
  <div class="in-editor-panel">
    <quill-editor
        :id="id"
        ref="quillEditor"
        v-model="content"
        :options="editorOption"
        @focus="onFocus($event)"
        @change="onChange($event)"
    ></quill-editor>

    <input
        type="file"
        accept="image/gif,image/jpeg,image/jpg,image/png,image/svg"
        hidden
        ref="fileBtn"
        @change="handleChange"
    />
  </div>
</template>

<script>
/**
 * 图片上传组件vue-quill-editor配置
 * @author zhuhongda
 * @date 2019年7月5日
 * 官方文档：https://quilljs.com
 * 组件参考：https://yq.aliyun.com/articles/646350
 * 图片上传参考：
 * 1.https://segmentfault.com/a/1190000012992461
 * 2.https://blog.csdn.net/mcqq123321/article/details/84637452
 * 3.https://linux.ctolib.com/NextBoy-quill-image-extend-module.html
 * 中文汉化参考：
 * https://www.jianshu.com/p/21dab85b7fa8
 * https://blog.csdn.net/maggie_live/article/details/88695477
 * 配置参考：
 * https://blog.csdn.net/div_ma/article/details/79536634
 * https://www.cnblogs.com/LChenglong/p/11119268.html
 */

import "quill/dist/quill.core.css";
import "quill/dist/quill.snow.css";
import "quill/dist/quill.bubble.css";
import {quillEditor, Quill} from "vue-quill-editor/src/index";
import {formatImgUrl, uploadSuccess} from "@/utils";
import Cropper from "@/components/Upload/components/cropper/";
import ImageUploader from 'quill-image-uploader'

// 引入Qill插件
Quill.register('modules/imageUploader', ImageUploader)
// import { eeSourceBtn } from '@/components/QuillEditor/eeSourceBtn.js';
// Quill.register('modules/eeSourceBtn', eeSourceBtn);

var fontSize = [
  "12px",
  "14px",
  "16px",
  "18px",
  "20px",
  "24px",
  "28px",
  "32px",
  "36px",
  "40px"
  // "48px",
  // "64px"
];

var fontSizeStyle = Quill.import("formats/size");
fontSizeStyle.whitelist = fontSize;

const titleConfig = {
  "ql-bold": "加粗",
  "ql-color": "颜色",
  "ql-font": "字体",
  "ql-code": "插入代码",
  "ql-italic": "斜体",
  "ql-link": "添加链接",
  "ql-background": "背景颜色",
  "ql-size": "字体大小",
  "ql-strike": "删除线",
  "ql-script": "上标/下标",
  "ql-underline": "下划线",
  "ql-blockquote": "引用",
  "ql-header": "标题",
  "ql-indent": "缩进",
  "ql-list": "列表",
  "ql-align": "文本对齐",
  "ql-direction": "文本方向",
  "ql-code-block": "代码块",
  "ql-formula": "公式",
  "ql-image": "图片",
  "ql-video": "视频",
  "ql-clean": "清除字体样式"
};
// toolbar工具栏的工具选项（默认展示全部）
const toolOptions = [
  ["bold", "italic", "underline", "strike"],
  ["blockquote", "code-block"],
  [{header: 1}, {header: 2}],
  [{list: "ordered"}, {list: "bullet"}],
  [{script: "sub"}, {script: "super"}],
  [{indent: "-1"}, {indent: "+1"}],
  [{direction: "rtl"}],
  [{size: ["small", false, "large", "huge"]}],
  [{header: [1, 2, 3, 4, 5, 6, false]}],
  [{color: []}, {background: []}],
  [{font: []}],
  [{align: []}],
  ["clean"],
  ["link", "image", "video"]
];

export default {
  components: {
    Cropper,
    quillEditor
  },
  props: {
    id: {
      type: String,
      default: "quillEditorID"
    },
    //输入框默认内容
    value: {
      type: String,
      default: ""
    },
    //输入框模式
    toolbarMode: {
      type: [Number,String],
      default: 3
    },
    //输入框默认模式
    placeholder: {
      type: String,
      default: "请输入内容"
    },
    //编辑框默认高度
    height: {
      type: Number,
      default: 400 //170
    },
    //是否禁用编辑器
    disabled: {
      type: Boolean,
      default: false
    },
    //上传图片大小限制5M
    maxSize: {
      type: Number,
      default: 5
    }
  },
  data() {
    return {
      isFirst: "",
      content: "",
      selectIndex: "",
      toolbars: [
        [
          ["bold", "italic", "underline", "strike"],
          ["blockquote", "code-block"],
          [{header: 1}, {header: 2}],
          [{list: "ordered"}, {list: "bullet"}],
          [{script: "sub"}, {script: "super"}],
          [{indent: "-1"}, {indent: "+1"}],
          [{direction: "rtl"}],
          [{size: ["small", false, "large", "huge"]}],
          [{header: [1, 2, 3, 4, 5, 6, false]}],
          [{color: []}, {background: []}],
          [{font: []}],
          [{align: []}],
          ["clean"],
          ["link", "image", "video"]
        ],
        [["image", "video", "clean"]],
        [["image", "video", "clean", "code"]],
        [
          ["bold", "italic", "underline", "strike"],
          ["blockquote", "code-block"],
          [{header: 1}, {header: 2}],
          [{list: "ordered"}, {list: "bullet"}],
          [{script: "sub"}, {script: "super"}],
          [{indent: "-1"}, {indent: "+1"}],
          [{direction: "rtl"}],
          [{size: fontSize}],
          [{header: [1, 2, 3, 4, 5, 6, false]}],
          [{font: []}],
          [{color: []}, {background: []}],
          [{align: []}],
          ["clean"],
          ["link", "image", "video"]
        ],
        [
          ["bold", "italic", "underline"],
          ["blockquote", "code-block"],
          [{list: "ordered"}, {list: "bullet"}],
          [{header: [1, 2, 3, 4, 5, 6, false]}],
          [{color: []}, {background: []}],
          [{align: []}],
          ["link", "image", "video"]
        ],
        [
          ["bold", "italic", "underline"],
          ["blockquote", "code-block"],
          [{list: "ordered"}, {list: "bullet"}],
          [{color: []}, {background: []}],
          ["insert"]
        ],
        [["bold", "italic", "underline", "strike"]],
        [["bold",{color: []}]]
      ],
      editorOption: {
        theme: "snow",
        modules: {
          imageUploader: {
            upload: async (file) => {
              try {
                const result = await uploadSuccess({file}, {})
                if (!result.err) {
                  return result.prev
                }
                this.$message.error("上传图片失败，请重新上传！");
              } catch (e) {
                this.$message.error("上传图片失败，请重新上传！");
                console.log(e)
              }
              return false
            },
          },
          toolbar: {
            handlers: {
              image: state => {
                if (state) {
                  this.$refs.fileBtn.click();
                }
              }
            }
          },
          // eeSourceBtn:{}
        },
        placeholder: this.placeholder
      }
    };
  },
  computed: {
    editor() {
      return this.$refs.quillEditor ? this.$refs.quillEditor.quill : null;
    }
  },
  watch: {
    value: {
      handler(newVal) {
        this.$nextTick(() => {
          this._listenerImage();
        });

        if (newVal === this.content) {
          return false;
        }

        this.content = newVal;
        this.$nextTick(() => { 
           //this.$refs.purposeEditor.quill.enable(true);
           //this.$refs.quillEditor.quill.enable(true);
        })
        
      },
      immediate: true
    },
    content() {
      this._listenerImage();
    }
  },
  created() {
    this.content = this.value;
    // 指定工具栏
    this.editorOption.modules.toolbar.container = this.toolbars[this.toolbarMode];
    if (this.disabled) {
      this.editorOption.theme = "bubble";
    }
  },
  mounted() {
    this._initEditor();
  },
  methods: {
    _initEditor() {
      if (!this.$refs.quillEditor || !this.$refs.quillEditor.quill) {
        setTimeout(() => {
          this._initEditor();
        }, 100);
        return;
      }
      this.$refs.quillEditor.quill.enable(false);
      // 设置编辑器高度
      if (this.editor) {
        this.editor.container.style.height = `${this.height}px`;
      }
      if (this.disabled) {
        this.editor.enable(false);
      }
      this.addQuillTitle();
      setTimeout(() => {
        if (this.$refs.quillEditor && this.$refs.quillEditor.quill) {
          this.$refs.quillEditor.quill.enable(true);
        }
      }, 1000);
      const el = document.querySelector(`#${this.id}`);
      if (el) {
        el.addEventListener("paste", this.paste);
      }
    },
    paste(e) {
      // let text = e.clipboardData.getData("text");
      // this.editor.insertText(this.selectIndex, "", text);
      // this.editor.setSelection(this.selectIndex);
    },
    // 显示宽度修改框
    _showWidthBox(event) {
      // 获取当前图片对象
      let currentImg = event.target;

      // 弹出宽度输入框
      this.$prompt("请输入宽度", "提示", {
        inputValue: currentImg.width,
        confirmButtonText: "确定",
        cancelButtonText: "取消"
      })
          .then(({value}) => {
            // 赋值新宽度
            currentImg.width = value;
          })
          .catch(() => {
          });
    },
    // 监听图片点击
    _listenerImage() {
      // 获取DOM对象
      let editor = document.getElementsByClassName("ql-editor")[0];
      if (!editor) {
        return;
      }
      let img = editor.getElementsByTagName("img");

      // 非空验证
      if (img.length === 0) {
        return;
      }

      for (let i = 0; i < img.length; i++) {
        let currentImg = img[i];

        // 绑定且防止重复绑定
        currentImg.removeEventListener("dblclick", this._showWidthBox, false);
        currentImg.addEventListener("dblclick", this._showWidthBox, false);
      }
    },
    onFocus(e) {
      if (!this.editor) return;
      let selection = this.editor.getSelection();
      this.selectIndex = selection ? selection.index : 0;
    },
    onChange({editor, html, text}) {
      // 告知父组件内容发生变化
      this.$emit('input', html || '')

    },
    addQuillTitle() {
      const oToolBar = document.querySelector(".ql-toolbar");
      if (!oToolBar) return;
      const aButton = oToolBar.querySelectorAll("button"),
          aSelect = oToolBar.querySelectorAll("select");
      aButton.forEach(function (item) {
        if (item.className === "ql-script") {
          item.value === "sub" ? (item.title = "下标") : (item.title = "上标");
        } else if (item.className === "ql-indent") {
          item.value === "+1" ? (item.title = "向右缩进") : (item.title = "向左缩进");
        } else {
          item.title = titleConfig[item.classList[0]];
        }
      });
      aSelect.forEach(function (item) {
        item.parentNode.title = titleConfig[item.classList[0]];
      });
    },
    handleChange(e) {
      const files = Array.prototype.slice.call(e.target.files);
      if (files.length == 0) return;
      let file = files[0];
      this.uploadImg({file: file});
    },
    //上传格式校验
    beforeUpload(file) {
      const isImage = file.type.includes("image");
      const isLtXM = file.size / (1024 * 1024) < this.maxSize;
      let type,
          target,
          isImgsuffix = true;
      if (isImage) {
        type = file.type.split("/")[1];
        target = type.toUpperCase();
        if (target != "JPEG" && target != "JPG" && target != "PNG" && target != "GIF") {
          isImgsuffix = false;
        }
      }
      if (!isImage || !isImgsuffix) {
        this.$message.error("上传图片类型必须为图片！");
        return false;
      }
      if (!isLtXM) {
        this.$message.error(`上传图片大小不能超过 ${this.maxSize}M!`);
        return false;
      }
      return true;
    },
    async uploadImg(data) {
      let result = await uploadSuccess(data);
      if (!result.err) {
        let imgUrl = result.prev;
        let selection = this.editor.getSelection();
        //获取quill的光标，插入图片
        this.editor.insertEmbed(selection != null ? selection.index : 0, "image", imgUrl);
        //插入完成后，光标往后移动一位
        this.editor.setSelection(selection.index + 1);
      } else {
        this.$message.error("上传图片失败，请重新上传！");
      }
    }
  },
  updated() {
    if (this.$refs.vueCropper) {
      this.$refs.vueCropper.Update();
    }
  },
  destroyed() {
    const id = `#${this.id}`;
    if (document.querySelector(id)) {
      document.querySelector(id).removeEventListener("paste", this.paste);
    }
  }
};
</script>

<style lang="scss">
//新增字体大小
@each $size in (12px, 14px, 16px, 20px, 24px, 28px, 32px, 36px, 40px, 48px, 64px) {
  .ql-snow .ql-picker.ql-size .ql-picker-item[data-value="#{$size}"]::before {
    font-size: #{$size} !important;
  }
  .ql-snow .ql-picker.ql-size .ql-picker-label[data-value="#{$size}"]::before,
  .ql-snow .ql-picker.ql-size .ql-picker-item[data-value="#{$size}"]::before {
    content: "#{$size}" !important;
  }
  .ql-editor .ql-size-#{$size} {
    font-size: #{$size} !important;
  }
}

.editor {
  height: 800px;
  line-height: normal !important;
}

.quill-editor {
  line-height: normal;
}

.ql-disabled {
  border: 1px solid #eee;
}

.ql-snow .ql-tooltip[data-mode="link"]::before {
  content: "请输入链接地址:" !important;
}

.ql-snow .ql-tooltip.ql-editing a.ql-action::after {
  content: "保存" !important;
  padding-right: 0 !important;
  border-right: 0 !important;
}

.ql-snow .ql-tooltip[data-mode="video"]::before {
  content: "请输入视频地址:" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label::before,
.ql-snow .ql-picker.ql-size .ql-picker-item::before {
  content: "14px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="small"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="small"]::before {
  content: "10px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="large"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="large"]::before {
  content: "18px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="huge"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="huge"]::before {
  content: "32px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="10px"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="10px"]::before {
  content: "10px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="18px"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="18px"]::before {
  content: "18px" !important;
}

.ql-snow .ql-picker.ql-size .ql-picker-label[data-value="32px"]::before,
.ql-snow .ql-picker.ql-size .ql-picker-item[data-value="32px"]::before {
  content: "32px" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label::before,
.ql-snow .ql-picker.ql-header .ql-picker-item::before {
  content: "文本" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="1"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="1"]::before {
  content: "标题1" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="2"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="2"]::before {
  content: "标题2" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="3"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="3"]::before {
  content: "标题3" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="4"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="4"]::before {
  content: "标题4" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="5"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="5"]::before {
  content: "标题5" !important;
}

.ql-snow .ql-picker.ql-header .ql-picker-label[data-value="6"]::before,
.ql-snow .ql-picker.ql-header .ql-picker-item[data-value="6"]::before {
  content: "标题6" !important;
}

.ql-snow .ql-picker.ql-font .ql-picker-label::before,
.ql-snow .ql-picker.ql-font .ql-picker-item::before {
  content: "标准字体" !important;
}

.ql-snow .ql-picker.ql-font .ql-picker-label[data-value="serif"]::before,
.ql-snow .ql-picker.ql-font .ql-picker-item[data-value="serif"]::before {
  content: "衬线字体" !important;
}

.ql-snow .ql-picker.ql-font .ql-picker-label[data-value="monospace"]::before,
.ql-snow .ql-picker.ql-font .ql-picker-item[data-value="monospace"]::before {
  content: "等宽字体" !important;
}

.ql-snow .ql-tooltip a.ql-action::after {
  content: "编辑" !important;
}

.ql-snow .ql-tooltip a.ql-remove::before {
  content: "清除" !important;
}


</style>