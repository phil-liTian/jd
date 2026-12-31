<template>
  <div class="jd-cropper">
    <!-- 样式一 默认类型 -->
    <originalTemp
      v-if="cropperOpts.uploadType === 'original'"
      ref="originalRef"
      :options="cropperOpts"
      :disabled="disabled"
      @submit="submit"
      @cancel="cancel"
    />

    <!-- 样式二 左右类型 -->
    <leftRightTemp
      v-if="!cropperOpts.uploadType || cropperOpts.uploadType === 'leftRight'"
      ref="leftRightRef"
      :options="cropperOpts"
      :disabled="disabled"
      @submit="submit"
    />

    <!-- 样式三 上下类型 -->
    <topBottomTemp
      v-if="cropperOpts.uploadType === 'topBottom'"
      ref="topBottomRef"
      :options="cropperOpts"
      :disabled="disabled"
      @submit="submit"
    />
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-28
 *
 * jd-cropper 图片裁剪组件，由 src/mc_cropper_v3 重构为 Vue3 风格。
 * 上传域名统一从 .env 读取（VITE_APP_UPLOAD_URL），缺省回退默认域名，详见 env.ts。
 *
 * 使用：
 * 1. options:{
 *    uploadType: 组件类型 可选 'original' / 'leftRight'(默认) / 'topBottom'
 *    initImgUrl: 初始图片地址 可选 String
 *    imgTypesLimit: 图片格式限制 可选 String eg:'.png,.jpg,.jpeg,.gif,.bmp'
 *    imgFolder: 图片上传文件夹 可选 默认 'sp_mall'
 *    uploadUrl: 自定义上传地址 可选 String（缺省走 env）
 *    maxSize: 图片大小上限 可选 单位 MB 默认 '2'
 *    outputType: 图片生成类型 可选 默认 'jpeg'
 *    isShowDelBtn: 是否显示删除按钮 可选 默认 true
 *    autoCrop: 是否默认生成截图框 可选 Boolean 默认 true
 *    fixed: 是否开启截图框宽高固定比例 可选 Boolean 默认 true
 *    fixedNumber: 截图框的宽高比例 可选 Array 默认 [1,1]
 *    fixedBox: 固定截图框大小 可选 Boolean 默认 false
 *    full: 是否输出原图比例的截图 可选 Boolean 默认 true
 *    canMoveBox: 截图框能否拖动 可选 Boolean 默认 true
 *    centerBox: 截图框是否被限制在图片里面 可选 Boolean 默认 true
 *    autoCropWidth: 可选 Number 默认 100
 *    autoCropHeight: 可选 Number 默认 100
 *    enlarge: 图片根据截图框输出比例倍数 可选 Number 默认 1 (0 ~ max，建议不要太大)
 *    content: 文案内容 可选 String
 *    imageFile: 初始图片 File 对象 可选（original 模式下挂载后自动触发上传）
 * }
 * 2. disabled: 是否禁用
 */
import { computed, onMounted, ref } from 'vue';
import originalTemp from './models/original.vue';
import leftRightTemp from './models/leftRight.vue';
import topBottomTemp from './models/topBottom.vue';

defineOptions({ name: 'JdCropper' });

const props = withDefaults(
  defineProps<{
    /** 裁剪配置 */
    options?: Record<string, any>;
    /** 是否禁用 */
    disabled?: boolean;
  }>(),
  {
    options: () => ({}),
    disabled: false,
  }
);

const emit = defineEmits<{
  (e: 'submit', res: any): void;
  (e: 'cancel', v: string): void;
}>();

const cropperOpts = computed<Record<string, any>>(
  () =>
    Object.assign(
      {
        uploadType: 'original',
        isShowDelBtn: true,
        maxSize: '2',
      },
      props.options
    ) || {}
);

const originalRef = ref<any>(null);
const leftRightRef = ref<any>(null);
const topBottomRef = ref<any>(null);

const submit = (item: any) => {
  emit('submit', item);
};

const cancel = () => {
  emit('cancel', '');
};

const showImg = (item: any) => {
  if (cropperOpts.value.uploadType === 'leftRight') {
    leftRightRef.value?.handleShowImg(item);
  } else if (cropperOpts.value.uploadType === 'topBottom') {
    topBottomRef.value?.handleShowImg(item);
  }
};

onMounted(() => {
  const imageFile = cropperOpts.value.imageFile;
  if (imageFile) {
    originalRef.value?.uploadImg(imageFile);
  }
});

defineExpose({
  showImg,
});
</script>

<style lang="scss" scoped>
.jd-cropper {
  width: 100%;
  height: 100%;
}
</style>
