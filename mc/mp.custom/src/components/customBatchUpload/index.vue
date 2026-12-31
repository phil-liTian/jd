<template>
  <div class="upload-wrapper">
    <!-- 1. 拖拽区域 -->
    <vuedraggable
      :list="list"
      @change="onChange"
      class="el-upload-list el-upload-list--picture-card el-upload-custom-list"
    >
      <li
        v-for="(element, index) in list"
        :key="element"
        class="el-upload-list__item is-success"
        :style="{
          width: (showStyWidth || width) + 'px',
          height: (showStyHeight || height) + 'px'
        }"
      >
        <img
          class="el-upload-list__item-thumbnail"
          :src="formatImgUrlUtils(element, width, height)"
          alt=""
        />
        <span class="el-upload-list__item-actions" style="cursor: pointer;">
          <span @click="handlePictureCardPreview(element)">
            <i class="el-icon-zoom-in"></i>
          </span>
          <span @click="handleRemove(index)">
            <i class="el-icon-delete"></i>
          </span>
        </span>
      </li>
    </vuedraggable>

    <!-- 2. 固定在底部的上传组件 -->
    <div
      class="my-cropper"
      :style="{
        width: (showStyWidth || width) + 'px',
        height: (showStyHeight || height) + 'px'
      }"
    >
      <mcCropper :options="localOptions" @submit="submit" />
    </div>

    <!-- 3. 预览弹窗 -->
    <el-dialog :visible.sync="dialogVisible" title="图片">
      <img
        :src="formatImgUrlUtils(dialogUrl, width, height)"
        alt="Preview Image"
        style="width: 100%;"
      />
    </el-dialog>
  </div>
</template>

<script>
import { mcCropper } from "mc_cropper_v2";
import { formatImgUrl } from "@/utils";
import vuedraggable from "vuedraggable";
export default {
  components: {
    vuedraggable,
    mcCropper
  },
  props: {
    value: {
      type: Object,
      default: null
    },
    fieldKey: {
      //图片地址
      type: String,
      default: ""
    },
    width: {
      //实际宽
      type: Number,
      default: null
    },
    height: {
      //实际高
      type: Number,
      default: null
    },
    showStyWidth: {
      //展示宽
      type: Number,
      default: null
    },
    showStyHeight: {
      //展示高
      type: Number,
      default: null
    },
    options: {
      type: Object,
      default() {
        return {};
      }
    },
    noLimit: {
      // 不限制图片尺寸/比例
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      isShow: false,
      dialogVisible: false,
      dialogUrl: "",
      list: []
    };
  },
  methods: {
    formatImgUrlUtils(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getItemKey(item) {
      console.log(item, item);
    },
    submit(data) {
      this.isShow = false;
      this.list.push("sp_mall/" + data.filePath);
      const obj = { ...this.value };
      obj[this.fieldKey] = this.list;
      this.$emit("input", obj);
      this.isShow = true;
    },
    handlePictureCardPreview(path) {
      this.dialogUrl = path;
      this.dialogVisible = true;
    },
    handleRemove(index) {
      this.list.splice(index, 1);
      const obj = { ...this.value };
      obj[this.fieldKey] = this.list;
      this.$emit("input", obj);
    },
    onChange(evt) {
      const obj = { ...this.value };
      obj[this.fieldKey] = this.list;
      this.$emit("input", obj);
    }
  },
  computed: {
    localOptions() {
      if (this.noLimit) {
        // 不限制尺寸/比例：不固定裁剪比例，放开图片大小限制
        return {
          fixed: false,
          fixedBox: false,
          maxSize: 20,
          ...this.options
        };
      }
      return {
        autoCropHeight: this.height,
        autoCropWidth: this.width,
        fixedNumber: [1, this.height / this.width],
        ...this.options
      };
    },
    localSrc() {
      const { value, fKey } = this;
      const src = value[fKey];
      return src ? formatImgUrl(src) : "";
    }
  },
  mounted: function() {
    if (this.value && this.fieldKey) {
      this.list = this.value[this.fieldKey] || [];
    }
    if (!this.noLimit) {
      this.options.fixedNumber = [this.width, this.height];
      this.options.autoCropWidth = this.width;
      this.options.autoCropHeight = this.height;
    }
    this.isShow = true;
  },
  watch: {
    value: {
      handler(val) {
        if (val && this.fieldKey) {
          this.list = val[this.fieldKey] || [];
        }
      },
      immediate: true
    }
  }
};
// import { ref } from 'vue'
// import { ElMessage } from 'element-plus'
// import { formatImgUrl, uploadSuccess } from '@/utils'
// import config from '@/utils/config'
// import { mcCropper } from "mc_cropper_v2";
// let options = ref({
//   uploadType: 'original',
//   uploadUrl: `${config.uploadUrl}/UpLoad/UpLoadBase64`,
//   fixed: true,
//   maxSize: 4,
//   fixedNumber: [5, 4],
//   autoCropWidth: 500,
//   autoCropHeight: 400,
//   fixedBox: false,
//   canMoveBox: true,
//   canMove: false,
//   centerBox: true,
// })
// const props = defineProps({
//   modelValue: {
//     type: Object,
//     default: null,
//   },
//   fieldKey: {
//     //图片地址
//     type: String,
//     default: '',
//   },
//   width: {
//     //实际宽
//     type: Number,
//     default: null,
//   },
//   height: {
//     //实际高
//     type: Number,
//     default: null,
//   },
//   showStyWidth: {
//     //展示宽
//     type: Number,
//     default: null,
//   },
//   showStyHeight: {
//     //展示高
//     type: Number,
//     default: null,
//   },
// })
// const isShow = ref(false)
// const imageUrl = ref('')
// let list = ref([])
// let dialogVisible = ref(false)
// let dialogUrl = ref('')
// const emit = defineEmits(['update:modelValue'])
// const formatImgUrlUtils = (path: any, width: any, height: any) => {
//   return formatImgUrl(path, width, height)
// }
// const handlePictureCardPreview = (path: any) => {
//   dialogUrl.value = path
//   dialogVisible.value = true
// }
// const submit = (data: any) => {
//   isShow.value = false
//   list.value.push('sp_mall/' + data.filePath)
//   props.modelValue[props.fieldKey] = list.value
//   emit('update:modelValue', props.modelValue)
//   isShow.value = true
// }
// const handleRemove = (index: number) => {
//   list.value.splice(index, 1)
//   props.modelValue[props.fieldKey] = list.value
//   emit('update:modelValue', props.modelValue)
// }
// const getItemKey = (item: any) => {
//   console.log(item, item)
// }

// onMounted(() => {
//   if (props.modelValue && props.fieldKey) {
//     list.value = props.modelValue[props.fieldKey] || []
//   }
//   Object.assign(options.value, {
//     fixedNumber: [props.width, props.height],
//     autoCropWidth: props.width,
//     autoCropHeight: props.height,
//   })
//   isShow.value = true
// })
</script>
<style scoped>
.label-tip {
  line-height: 30px;
  margin-top: 5px;
}
.label-danger {
  background-color: #dfba49;
  color: #ffffff;
  font-size: 12px;
  padding: 3px 6px 3px 6px;
}
.my-cropper {
  display: inline-block;
}
.my-cropper /deep/.mccropper {
  width: 100%;
  height: 100%;
}
.my-cropper /deep/.cropper {
  width: 100%;
  height: 100%;
  border-radius: 5px;
}
.my-cropper /deep/.cropper-l {
  width: 100%;
  height: 100%;
}
</style>
