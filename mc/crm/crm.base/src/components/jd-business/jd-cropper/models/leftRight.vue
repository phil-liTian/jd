<template>
  <div class="cropper" v-if="options">
    <div class="cropper-l">
      <div class="showbox">
        <div v-if="showimg" class="img-box">
          <div class="del-hover" v-if="options.isShowDelBtn">
            <div class="del-btn" @click="handleDelete">
              <el-icon :size="20" color="#fff">
                <delete />
              </el-icon>
            </div>
            <div class="mask"></div>
          </div>
          <img :src="showimg" alt="" />
        </div>
        <div v-else class="upload-box">
          <div class="upload-icon">
            <el-icon :size="20" color="#939399"><plus /></el-icon>
          </div>
          <original :options="options" :disabled="disabled" class="cropperbox" @submit="submit" />
        </div>
      </div>
    </div>
    <div class="cropper-r" v-show="options.content">
      <span>{{ options.content }}</span>
    </div>
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-07-28
 *
 * leftRight 模式：左侧缩略图 + 右侧文案，默认样式。
 */
import { reactive, onMounted, toRefs } from 'vue';
import original from './original.vue';
import { Plus, Delete } from '@element-plus/icons-vue';

defineOptions({ name: 'JdCropperLeftRight' });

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
.cropper {
  display: flex;
  .cropper-l {
    flex-shrink: 0;
    width: 100px;
    height: 100px;
    position: relative;
    .showbox {
      position: absolute;
      z-index: 2;
      width: 100%;
      height: 100%;
      .img-box {
        width: 100%;
        height: 100%;
        display: flex;
        align-items: center;
        justify-content: center;
        position: relative;
        border-radius: 5px;
        border: 1px solid #c0ccda;
        overflow: hidden;
        img {
          max-width: 100%;
          max-height: 100%;
          padding: 4px;
        }
        .del-hover {
          width: 100%;
          height: 100%;
          position: absolute;
          opacity: 0;
          .del-btn {
            width: 100%;
            height: 100%;
            position: absolute;
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            align-items: center;
            z-index: 100;
          }
          .mask {
            width: 100%;
            height: 100%;
            background-color: #000;
            opacity: 0.3;
          }
        }
      }
      .img-box:hover {
        .del-hover {
          opacity: 1;
          transition: opacity 0.8s;
        }
      }
      .upload-box {
        width: 100%;
        height: 100%;
        background-color: #fafafa;
        border: 1px dashed #ccc;
        border-radius: 5px;
        display: flex;
        align-items: center;
        justify-content: center;
      }
      .upload-box:hover {
        border: 1px dashed #409eff;
      }
    }
    .cropperbox {
      position: absolute;
      width: 100%;
      height: 100%;
      opacity: 0;
    }
  }
  .upload-icon {
    width: 100%;
    height: 100%;
    display: flex;
    pointer-events: none;
    flex-wrap: wrap;
    align-content: center;
    justify-content: center;
  }
  .cropper-r {
    color: #909399;
    font-size: 12px;
    line-height: 18px;
    padding: 10px;
    width: 180px;
    background-color: #f4f4f5;
    border-radius: 5px;
    margin-left: 10px;
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    align-content: center;
  }
}
</style>
