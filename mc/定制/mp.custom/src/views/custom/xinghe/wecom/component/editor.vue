<template>
  <div class="editor-container" :class="{ 'editor-container--disabled': disabled }">
    <!-- <div class="editor-header">
      <div class="editor-menu-ul">
        <div
          class="editor-menu-li editor-menu-li--color"
          :class="{ 'editor-menu-li--expanded': showColorPicker }"
        >
          <span class="editor-menu-name editor-menu-name--color">A</span>
          <div v-if="showColorPicker" class="editor-color-picker-options">
            <div
              v-for="color in colors"
              :key="color.value"
              :style="{ backgroundColor: color.value }"
              class="color-picker-item"
              @click="pickerColor(color.label)"
            ></div>
          </div>
        </div>
      </div>
    </div> -->
    <div class="editor-body">
      <div class="editor-placeholder" v-if="innerValue === ''">{{ placeholder }}</div>
      <div class="editor-count" v-if="innerValue">当前输入{{ innerValue.length }}字符</div>

      <div
        :contenteditable="disabled ? false : true"
        ref="editor"
        class="editor"
        @input="handleInput"
        @click="handleInput"
        @scroll="handleScroll"
      ></div>

      <div v-if="showColorPicker" class="editor-color-picker-options" :style="colorPickerStyle">
        <div
          v-for="color in colors"
          :key="color.value"
          :style="{ backgroundColor: color.value }"
          class="color-picker-item"
          @click="pickerColor(color.label)"
        ></div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    disabled: {
      type: Boolean,
      default: false
    },
    value: {
      type: String,
      default: ""
    },
    placeholder: {
      type: String,
      default: ""
    }
  },
  data() {
    return {
      showColorPicker: false,
      colors: [
        { label: "highlight", value: "#ffa369" },
        { label: "normal", value: "#000000" },
        { label: "gray", value: "#959595" }
      ],
      colorClickHandler: null,
      isFirstTime: true,
      innerValue: "",
      targetElement: null,
      colorPickerPosition: {
        left: 0,
        top: 0
      }
    };
  },
  watch: {
    value: {
      immediate: true,
      handler(value) {
        if (value !== undefined && this.isFirstTime) {
          this.$nextTick(() => {
            this.setEditorContent(value);
          });
          this.isFirstTime = false;
        }
      }
    }
  },
  computed: {
    colorPickerStyle() {
      return {
        top: `${this.colorPickerPosition.top}px`,
        left: `${this.colorPickerPosition.left}px`
      };
    }
  },
  mounted() {
    if (this.disabled) return;

    this.colorClickHandler = event => {
      const el = document.querySelector(".editor-menu-name--color");
      const el2 = document.querySelector(".color-picker-options");
      const isClickInsideModal = el?.contains(event.target);
      const isClickInsideModal2 = el2?.contains(event.target);
      if (!isClickInsideModal && !isClickInsideModal2 && !this.targetElement) {
        this.showColorPicker = false;
      }
    };

    const _this = this;

    this.editKeyDownHandle = function(e) {
      if (e.key === "Enter") {
        e.preventDefault();
        var selection = window.getSelection(); // 获取当前选区
        if (!selection.rangeCount) return; // 如果没有选区，则不执行
        var range = selection.getRangeAt(0);
        var br = document.createElement("br"); // 创建一个新的 br 元素
        range.insertNode(br); // 插入 br 元素
        range.setStartAfter(br); // 更新选区，将光标移动到 br 之后
        range.setEndAfter(br); // 设置结束点以确保选区是空的
        selection.removeAllRanges(); // 移除所有旧的选区并添加新的选区
        selection.addRange(range);
        this.focus();
        _this.handleInput();
      } else if (e.key === "Backspace" || e.key === "Delete") {
        // 获取可编辑区域的第一个子节点
        var firstChild = this.firstChild;

        // 检查是否是一个br标签且光标位于其前面
        // 注意：直接检查光标位置很复杂，但我们可以通过一些技巧来近似
        // 这里我们假设如果第一个子节点是br且没有其他内容在光标前，那么可以认为光标在第一位
        // 使用window.getSelection()来获取当前的选择
        var selection = window.getSelection();
        var range = selection.getRangeAt(0);
        // 检查range的startContainer是否是父元素的文本节点，并且range的startOffset是否为0
        // 这表明光标位于父元素的开始位置
        if (
          firstChild &&
          firstChild.nodeType === Node.ELEMENT_NODE &&
          firstChild.tagName.toLowerCase() === "br" &&
          range.startContainer === this &&
          range.startOffset === 0 &&
          // 额外检查以确保没有其他内容在光标前（可选，但在这个简单示例中可能不是必需的）
          this.textContent.trim() !== ""
        ) {
          // 删除第一个br标签
          firstChild.remove();
          // 阻止默认行为（可选，取决于你是否还想让浏览器执行其他操作，如撤销等）
          event.preventDefault();
        }

        _this.handleInput(true);
      }
    };

    this.editClickHandle = event => {
      if (
        Array.from(event.target?.classList || "").includes("editor-js-color-picker") &&
        event.target.className !== "editor"
      ) {
        this.targetElement = event.target;
        this.showColorPicker = true;

        const rect = event.target.getBoundingClientRect();

        this.colorPickerPosition = {
          top: event.layerY - event.offsetY - 2,
          left: event.layerX - event.offsetX + rect.width + 5
        };
      } else {
        this.targetElement = null;
      }

      if (Array.from(event.target?.classList || "").includes("el-input__icon")) {
        event.target.parentNode.remove();
        _this.handleInput();
      }
    };

    document.addEventListener("click", this.colorClickHandler);
    document.querySelector(".editor").addEventListener("keydown", this.editKeyDownHandle);
    document.querySelector(".editor").addEventListener("click", this.editClickHandle);
  },
  beforeDestroy() {
    this.colorClickHandler && document.removeEventListener("click", this.colorClickHandler);
    this.editKeyDownHandle &&
      document.querySelector(".editor")?.removeEventListener("keydown", this.editKeyDownHandle);
    this.editClickHandle &&
      document.querySelector(".editor")?.removeEventListener("click", this.editClickHandle);
  },

  methods: {
    replaceOutsideDivs(input) {
      // 正则表达式匹配不在<div>标签内的{{xxxx}}
      // 注意：这个正则表达式是简化的，可能不适用于所有复杂情况
      // 它假设{{xxxx}}不在<div>的开始或结束标签内，并且不考虑嵌套或自闭合的<div>
      const regex = /(?!<div[^>]*>)({{[^}]*}})(?!<\/div>)/g;
      return input.replace(regex, match => {
        // 替换不在<div>内的{{xxxx}}
        return `<div contenteditable="false" class="editor-js-color-picker">${match}<i class="el-input__icon el-range__close-icon el-icon-circle-close"></i></div>`;
      });
    },
    replaceDivsWithAttributes(input) {
      // 使用一个正则表达式来匹配<div>标签，但注意它不会尝试解析或处理标签内的HTML
      // 这个正则表达式假设<div>标签直接包含文本或<br>标签，没有其他嵌套的HTML
      const regex = /<div\s+class="([^"]*)">([\s\S]*?)<\/div>/g;
      return input.replace(regex, (match, p1, p2) => {
        // p1 是类名，p2 是<div>标签内的内容（可能包含<br>）
        const classes = p1.split(/\s+/);
        let newClasses = classes
          .map(c => {
            if (["highlight", "gray", "normal"].includes(c)) {
              return `${c} editor-js-color-picker`;
            }
            return c;
          })
          .join(" ");

        // 直接返回新的<div>标签，其中保留了原始内容（包括<br>标签）
        return `<div contenteditable="false" class="${newClasses}">${p2}<i class="el-input__icon el-range__close-icon el-icon-circle-close"></i></div>`;
      });
    },
    handleScroll() {
      this.targetElement = null;
      this.showColorPicker = false;
    },
    pickerColor(className) {
      this.showColorPicker = !this.showColorPicker;
      if (this.targetElement) {
        this.targetElement.className = "";
        this.targetElement.classList.add(className);
        this.targetElement.classList.add("editor-js-color-picker");
        this.targetElement = null;
        this.handleInput();
      }
    },
    isRangeInside(range, container) {
      const commonAncestor = range.commonAncestorContainer;
      return container.contains(commonAncestor);
    },
    getEditorContent() {
      const editorContent = this.$refs.editor.innerHTML;
      return editorContent;
    },
    setEditData(divHtml) {
      const editor = this.$refs.editor;
      const selection = window.getSelection(); // 获取当前选区
      if (!selection.rangeCount) return; // 如果没有选区，则不执行
      const range = selection.getRangeAt(0);
      if (range && this.isRangeInside(range, editor)) {
        range.deleteContents();
        const node = document.createElement("div");
        node.setAttribute("contenteditable", false);
        node.className = "editor-js-color-picker";
        node.innerHTML = `${divHtml}<i class="el-input__icon el-range__close-icon el-icon-circle-close"></i>`;
        const frag = document.createDocumentFragment();
        frag.appendChild(node);
        range.insertNode(frag);
        range.setStartAfter(node); // 更新选区，将光标移动到 br 之后
        range.setEndAfter(node); // 设置结束点以确保选区是空的
        selection.removeAllRanges();
        selection.addRange(range);
        editor.focus();
        this.handleInput();
      }
    },
    setEditorContent(value) {
      this.innerValue = value;
      value = this.replaceOutsideDivs(value);
      value = this.replaceDivsWithAttributes(value);
      this.$refs.editor.innerHTML = value;
    },
    handleInput(clearData = false) {
      const originalNode = document.querySelector(".editor");

      if (clearData) {
        if (originalNode.innerHTML === "<br>") {
          originalNode.innerHTML = "";
        }
      }

      const clonedNode = originalNode.cloneNode(true);

      // 创建一个文档片段来存储临时的 DOM 操作
      const fragment = document.createDocumentFragment();

      for (let i = 0; i < clonedNode.childNodes.length; i++) {
        const child = clonedNode.childNodes[i];
        if (child.tagName === "DIV") {
          const classLists = Array.from(child.classList || []);
          child.removeAttribute("contenteditable");
          // 如果有多个类，只保留第一个类
          if (classLists.length > 1) {
            child.className = classLists[0];
            fragment.appendChild(child.cloneNode(true));
          } else {
            // 将新的 div 添加到文档片段中
            fragment.appendChild(child.childNodes[0].cloneNode(true));
          }
        } else {
          // 如果不是 div，则直接添加到文档片段中（这里实际上没有变化，但保持一致性）
          fragment.appendChild(child.cloneNode(true));
        }
      }

      // 现在，fragment 包含所有修改后的节点，我们可以替换 clonedNode 的内容
      clonedNode.innerHTML = ""; // 清空 clonedNode
      clonedNode.appendChild(fragment); // 添加修改后的内容
      const result = clonedNode.innerHTML.replace(
        new RegExp(
          `<i class="el-input__icon el-range__close-icon el-icon-circle-close"></i>`,
          "ig"
        ),
        ""
      );

      this.$emit("change", {
        content: result
      });

      this.innerValue = result;
    }
  }
};
</script>

<style lang="scss" scoped>
.editor-container {
  &--disabled {
    .editor-header,
    .editor {
      background-color: #f5f7fa;
      border-color: #e4e7ed;
      opacity: 0.6;
      overflow: auto;
    }
    color: #c0c4cc;
    cursor: not-allowed;
  }
}
.editor-header {
  width: 600px;
  border: 1px solid #ccc;
  border-bottom: 0;
  padding: 8px;
  .editor-menu-ul {
    line-height: 1;
    .editor-menu-li {
      position: relative;
      display: inline-block;
      vertical-align: top;
      margin-right: 10px;
      .editor-menu-name {
        position: relative;
        font-size: 18px;
        font-weight: 500;
        width: 18px;
        height: 18px;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        vertical-align: text-top;
        cursor: pointer;
        border: 1px solid transparent;
        &:hover {
          color: #06c;
        }
      }
      &.editor-menu-li--expanded {
        .editor-menu-name {
          border-color: #ccc;
          color: #ccc;
          z-index: 2;
        }
      }
      &--color {
        .editor-menu-name {
          font-size: 14px;
          &::after {
            content: "";
            position: absolute;
            left: 50%;
            transform: translateX(-50%);
            bottom: 0;
            width: 80%;
            height: 2px;
            background: #ccc;
          }
        }
      }
    }
  }
}
.editor-body {
  position: relative;
  width: fit-content;
  .editor-placeholder {
    position: absolute;
    top: 12px;
    left: 12px;
    color: #c2c2c2;
    font-size: 13px;
    line-height: 21px;
  }

  .editor-count {
    position: absolute;
    bottom: 12px;
    right: 12px;
    color: #c2c2c2;
    font-size: 13px;
    line-height: 21px;
  }

  .editor-color-picker-options {
    position: absolute;
    z-index: 2;
    left: 0;
    top: 100%;
    background: #fff;
    width: 152px;
    border: 1px solid #ccc;
    box-shadow: rgba(0, 0, 0, 0.2) 0 2px 8px;
    padding: 3px 5px;
    overflow: hidden;
    margin-top: 3px;
    .color-picker-item {
      border: 1px solid transparent;
      float: left;
      height: 16px;
      margin: 2px;
      padding: 0px;
      width: 16px;
      cursor: pointer;
      &:hover {
        border-color: #000;
      }
    }
  }
  .editor {
    position: relative;
    height: 415px;
    width: 600px;
    padding: 12px;
    border: 1px solid #ccc;
    font-size: 13px;
    color: #000;
    line-height: 21px;
    overflow-y: scroll;
    ::v-deep div.editor-js-color-picker {
      display: inline-block;
      border-radius: 4px;
      background-color: #f4f4f5;
      border-color: #e9e9eb;
      color: #000;
      border-width: 1px;
      border-style: solid;
      border-radius: 4px;
      cursor: pointer;
      padding: 0 4px;
      margin: 0 4px;
      width: fit-content;
      .el-input__icon {
        line-height: 21px;
        color: #999;
        &:hover {
          color: #409eff;
        }
      }
      &.highlight {
        font-size: 13px;
        color: #ffa369;
      }
      &.gray {
        font-size: 13px;
        color: #959595;
      }
      &.normal {
        font-size: 13px;
        color: #000;
      }
    }
  }
}
</style>
