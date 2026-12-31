<template>
  <div class="cropper">
    <img v-if="showimg" :src="showimg" alt="" class="preview-image" />
    <div class="no-imgage" v-else>
      <div><span>no</span><span>image</span></div>
    </div>
    <div class="handle-btns">
      <div class="uploadbtn-layout">
        <div class="upload-icon" v-if="!disabled">
          <el-button type="primary" size="small">上传</el-button>
        </div>
        <original class="cropperbox" :options="options" :disabled="disabled" @submit="submit" />
      </div>
      <el-button v-if="!disabled && options.isShowDelBtn" type="success" size="small" @click="handleDelete">删除</el-button>
    </div>
    <div class="content" v-show="options.content">{{ options.content }}</div>
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-28
 *
 * topBottom 模式：上方预览图 + 下方操作按钮。
 */
import { reactive, onMounted, toRefs } from 'vue';
import original from './original.vue';

defineOptions({ name: 'JdCropperTopBottom' });

const props = defineProps<{
  options: Record<string, any>;
  disabled?: boolean;
}>();

const emit = defineEmits<{
  (e: 'submit', res: any): void;
}>();

const state = reactive<{ showimg: string }>({
  showimg: '',
});

const { showimg } = toRefs(state);

const submit = (item: any) => {
  state.showimg = item?.fullPath || '';
  emit('submit', item);
};

const handleDelete = () => {
  state.showimg = '';
  emit('submit', '');
};

const handleShowImg = (item: any) => {
  state.showimg = item;
};

onMounted(() => {
  const initImgUrl = props.options.initImgUrl;
  if (initImgUrl) {
    state.showimg = initImgUrl;
  }
});

defineExpose({
  handleShowImg,
});
</script>

<style lang="scss" scoped>
.preview-image {
  max-width: 300px;
  max-height: 500px;
  padding: 4px;
  border: 1px solid #c0ccda;
  border-radius: 5px;
}
.no-imgage {
  width: 300px;
  height: 150px;
  background-color: #fafafa;
  border: 1px dashed #ccc;
  border-radius: 5px;
  display: flex;
  justify-content: center;
  align-items: center;
  span {
    font-size: 30px;
    color: #909399;
    display: inline-block;
    padding: 5px;
  }
}
.handle-btns {
  margin: 10px 0;
}
.content {
  color: #909399;
  font-size: 12px;
  line-height: 18px;
  padding: 10px;
  max-width: 300px;
  background-color: #f4f4f5;
  border-radius: 5px;
}
.uploadbtn-layout {
  display: inline-block;
  position: relative;
  margin-right: 10px;
  .upload-icon {
    pointer-events: none;
  }
  .cropperbox {
    position: absolute;
    width: 100%;
    height: 100%;
    opacity: 0;
    left: 0;
    top: 0;
  }
}
</style>
