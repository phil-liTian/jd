<template>
  <div class="jd-cropper-main">
    <div class="cropper-content-box">
      <VueCropper
        ref="cropperRef"
        :img="option.img"
        :outputSize="option.size"
        :outputType="option.outputType"
        :can-move="option.canMove"
        :canMoveBox="option.canMoveBox"
        :original="option.original"
        :fixedBox="option.fixedBox"
        :fixed="option.fixed"
        :can-scale="option.canScale"
        :auto-crop="option.autoCrop"
        :auto-crop-width="option.autoCropWidth"
        :auto-crop-height="option.autoCropHeight"
        :fixedNumber="option.fixedNumber"
        :infoTrue="option.infoTrue"
        :enlarge="enlarge"
        :center-box="option.centerBox"
        :high="option.high"
        @realTime="debouncePreview"
      />
      <div class="cropper-preview">
        <h3>预览</h3>
        <div :style="previewStyle">
          <div :style="previews.div" class="previews">
            <img :src="previews.url" :style="previews.img" />
          </div>
        </div>
      </div>
    </div>
    <div class="dialog-footer">
      <div class="reupload">
        <el-button type="primary">重新上传</el-button>
        <input type="file" @change="reupload($event)" title="" />
      </div>
      <el-button @click="cancel">取 消</el-button>
      <el-button type="primary" @click="debounceSubmit">确 定</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-28
 *
 * 裁剪面板：
 *   :propopt   配置参数
 *   {
 *     img: *必填 选择图片
 *     fixedBox: 可选 裁剪框是否固定
 *     autoCropWidth: 可选 裁剪框宽度 默认 100，若图片真实宽度小于裁剪框宽度以真实尺寸为准
 *     autoCropHeight: 可选 裁剪框高度 默认 100
 *   }
 *   方法:
 *   @reupload  重新选择
 *   @cancel    取消
 *   @submit    确定
 */
import { reactive, ref, toRefs } from 'vue';
import { debounce } from 'lodash-es';
import 'vue-cropper/dist/index.css';
import { VueCropper } from 'vue-cropper';

defineOptions({ name: 'JdCropperPanel' });

const props = defineProps<{
  propopt?: Record<string, any>;
}>();

const emit = defineEmits<{
  (e: 'reupload', evt: Event): void;
  (e: 'cancel'): void;
  (e: 'submit', data: string): void;
}>();

const cropperRef = ref<any>(null);

const option = reactive({
  img: '',
  size: 1,
  full: false,
  fixedNumber: [1, 1],
  outputType: 'png',
  canMove: false,
  canScale: false,
  fixed: true,
  fixedBox: false,
  original: false,
  canMoveBox: true,
  autoCrop: true,
  autoCropWidth: 100,
  autoCropHeight: 100,
  centerBox: true,
  high: false,
  infoTrue: true,
  enlarge: 1,
  ...(props.propopt || {}),
});

const state = reactive<{
  previews: any;
  previewStyle: Record<string, any>;
  enlarge: number;
}>({
  previews: '',
  previewStyle: {},
  enlarge: 1,
});

const { previews, previewStyle, enlarge } = toRefs(state);

const realTime = (item: any) => {
  const cropper: any = cropperRef.value;
  cropper.cropW = cropper.cropW || 1;
  cropper.cropH = cropper.cropH || 1;
  state.enlarge = option.autoCropWidth / cropper.cropW;

  const scale = item.h / item.w < 1.95 ? 200 / item.w : 390 / item.h;
  state.previewStyle = {
    width: item.w + 'px',
    height: item.h + 'px',
    overflow: 'hidden',
    margin: '0',
    transform: 'scale(' + scale + ')',
    'transform-origin': 'left top',
  };
};

const debouncePreview = debounce((item: any) => {
  state.previews = item;
  realTime(item);
}, 20);

const reupload = (e: Event) => {
  emit('reupload', e);
};

const cancel = () => {
  emit('cancel');
};

const submit = () => {
  const cropper: any = cropperRef.value;
  cropper.startCrop();
  cropper.getCropData(
    (data: any) => {
      emit('submit', data);
    },
    {
      fillColor: 'rgba(0, 0, 0, 0)',
    }
  );
};

const debounceSubmit = debounce(() => {
  submit();
}, 500);

// 暴露给父组件
defineExpose({
  cropperRef,
  submit,
});
</script>

<style lang="scss" scoped>
.jd-cropper-main {
  height: 100%;
  position: relative;
  .cropper-content-box {
    height: calc(100% - 50px);
    display: flex;
    .vue-cropper {
      margin-right: 20px;
      width: 554px;
      height: 416px;
    }
    .cropper-preview {
      flex-shrink: 0;
      width: 50px;
      height: 200px;
      position: relative;
      h3 {
        font-weight: normal;
        font-size: 14px;
        margin: 0 0 10px;
      }
      .previews {
        position: relative;
        overflow: hidden;
        border: 1px solid #ccc;
      }
    }
  }
  .dialog-footer {
    width: 100%;
    position: absolute;
    bottom: 0;
    text-align: right;
    .reupload {
      float: left;
      width: 98px;
      height: 32px;
      position: relative;
      cursor: pointer;
      .el-button {
        position: absolute;
        left: 0;
        top: 0;
        z-index: 3;
        width: 100%;
        pointer-events: none;
      }
      input {
        display: block;
        opacity: 0;
        width: 100%;
        height: 100%;
        position: absolute;
        left: 0;
        top: 0;
        z-index: 2;
        cursor: pointer;
      }
    }
  }
}
</style>
