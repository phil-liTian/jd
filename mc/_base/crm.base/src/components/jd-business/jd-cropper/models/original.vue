<template>
  <div class="cropper">
    <div class="show-img" v-show="inputVisible">
      <input
        class="uploads-input"
        :key="showimg"
        type="file"
        ref="uploadInput"
        :disabled="disabled"
        :accept="imgTypesLimit"
        @change="uploadImg($event)"
      />
    </div>
    <el-dialog
      v-model="dialogVisible"
      @closed="clearInputValue"
      append-to-body
      title="裁剪"
      width="820px"
      custom-class="jd-cropper-dialog"
    >
      <Cropper v-if="dialogVisible" :key="cropperkey" :propopt="opts" @reupload="reupload" @cancel="cancel" @submit="submit" />
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-28
 *
 * original 模式：原始上传按钮 + 裁剪弹窗，负责选图/校验/上传。
 *   props.options  透传配置（uploadUrl、imgFolder、maxSize、imgTypesLimit 等）
 *   props.disabled  是否禁用
 *   @submit 上传完成返回上传响应对象
 *   @cancel 取消
 */
import { reactive, ref, toRefs } from 'vue';
import Cropper from '../components/Cropper.vue';
import { uploadBase64 } from '../env';

defineOptions({ name: 'JdCropperOriginal' });

const props = defineProps<{
  options: Record<string, any>;
  disabled?: boolean;
}>();

const emit = defineEmits<{
  (e: 'submit', res: any): void;
  (e: 'cancel', v: string): void;
}>();

const uploadInput = ref<HTMLInputElement | null>(null);

const opts = reactive<{
  img: string;
  outputType: string;
  [key: string]: any;
}>({
  img: '',
  outputType: 'png',
});

const state = reactive({
  inputVisible: true,
  dialogVisible: false,
  cropperkey: 0,
  showimg: '',
  imgTypesLimit: props.options.imgTypesLimit || '.png,.jpg,.jpeg,.gif,.bmp',
});

const { inputVisible, dialogVisible, cropperkey, showimg, imgTypesLimit } = toRefs(state);

const uploadImg = (e: any) => {
  let file: File;
  if (!e.target) {
    state.inputVisible = false;
    file = e;
  } else {
    file = e.target.files[0];
    const valuetype = e.target.value.split('.').pop();
    opts.outputType = valuetype;
    if (valuetype && !state.imgTypesLimit.includes(valuetype.toLowerCase())) {
      const str = state.imgTypesLimit.toString();
      alert(`图片类型必须是${str}中的一种`);
      return false;
    }
    const size = props.options.maxSize;
    if (size && file.size > Number(size) * 1024 * 1024) {
      alert('图片不能大于' + size + 'MB');
      return false;
    }
  }
  const reader = new FileReader();
  reader.onload = (e: any) => {
    let data: string;
    if (typeof e.target.result === 'object') {
      // 把 ArrayBuffer 转化为 blob，如果是 base64 不需要
      data = window.URL.createObjectURL(new Blob([e.target.result]));
    } else {
      data = e.target.result;
    }
    opts.img = data;
    Object.assign(opts, props.options);
    state.cropperkey++;
    state.dialogVisible = true;
  };
  // 转化为 base64
  reader.readAsDataURL(file);
};

const submit = async (item: string) => {
  try {
    const res: any = await uploadBase64(item, props.options.imgFolder || 'sp_mall', props.options.uploadUrl);
    if (res) {
      emit('submit', res);
    } else {
      emit('submit', '');
    }
  } catch (e) {
    emit('submit', '');
  }
  state.dialogVisible = false;
};

const reupload = (item: any) => {
  uploadImg(item);
};

const cancel = () => {
  state.dialogVisible = false;
  emit('cancel', '');
};

// 关闭对话框后清除 input file 的值
const clearInputValue = () => {
  if (uploadInput.value) {
    uploadInput.value.value = '';
  }
  emit('cancel', '');
};

defineExpose({
  uploadImg,
});
</script>

<style lang="scss">
.el-dialog.jd-cropper-dialog {
  background: #fff;
  height: 100%;
  max-height: 530px;

  .el-dialog__body {
    position: relative;
    height: calc(100% - 54px);
    padding: 0 20px 15px;
  }

  .el-dialog__footer {
    display: none;
  }
}
</style>

<style lang="scss" scoped>
.cropper {
  width: 100%;
  height: 100%;

  .show-img {
    width: 100%;
    height: 100%;
    position: relative;
    border: 1px solid #ccc;

    .img-box {
      width: 100%;
      height: 100%;
      background: #dedede;

      img {
        width: 100%;
        height: 100%;
      }
    }

    .uploads-input {
      position: absolute;
      width: 100%;
      height: 100%;
      top: 0;
      left: 0;
      z-index: 2;
      opacity: 0;

      &:disabled {
        &:hover {
          cursor: not-allowed;
        }
      }
    }
  }
}
</style>
