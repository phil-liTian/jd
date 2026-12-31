<!--
 单选图片组件
 使用示例：
<pic-select v-model="popup.logoUrl" />
-->
<template>
  <div>

    <el-upload
      v-loading="ifLoading"
      action=""
      :http-request="handleUpload"
      :show-file-list="false"
      :headers="headers"
      :on-success="uploadPicUrl"
      :before-upload="beforePicUpload"
      class="pic-select-uploader"
      :disabled="disabled"
      :accept="props.acceptFileTypes">
      <div class="pic-select-uploader-body" :style="getPicHeightStyle">
        <img
          v-if="picUrl"
          :src="picUrl"
          class="pic-select-img"
          alt=""
          :loading="ifLoading"
        >
        <el-icon v-else class="el-icon-plus pic-select-uploader-icon" :style="getPicHeightStyle">
          <Plus v-if="!disabled" />
        </el-icon>
      </div>
    </el-upload>
    <div style="font-size: 12px;">
      {{ props.picFormatTip }}
    </div>
  </div>

</template>

<script setup lang="ts">
import { createStorage, uploadPath } from '@/api/storage';
import { getToken } from '@/utils/auth';
import { ElMessage } from 'element-plus';

interface Props {
  modelValue: string;
  picFormatTip?: string;
  maxFileSize?: number; // 单位MB
  acceptFileTypes?: string; // 文件类型，格式如.jpg,.jpeg,.png
  picWidth?: number;
  picHeight?: number;
  disabled?: boolean;
  picType?: number; // 1是尺寸不大于 2:长/宽= 1 是正方形就行
}

const selectData = withDefaults(defineProps<Props>(), {
  modelValue: '',
  picFormatTip: 'jpg/jpeg/png格式，不超过1M',
  maxFileSize: 1,
  acceptFileTypes: '.jpg,.jpeg,.png',
  picWidth: 150, // 0表示不限制高度
  picHeight: 150, // 0表示不限制高度
  disabled: false, // 是否禁用操作
  picType: 0, // 1不大于
});
const props = ref(selectData);

const ifLoading = ref(false);

const emit = defineEmits(['update:modelValue', 'change']);

const headers = ref({
  'X-Litemall-Admin-Token': getToken(),
});

const picUrl = computed(
  () => props.value.modelValue,
);

const getPicHeightStyle = computed(() => {
  if (props.value.picWidth === props.value.picHeight) {
    return ''; // 默认宽高相同
  }
  if (props.value.picWidth && props.value.picHeight) {
    const ratio = props.value.picHeight / props.value.picWidth;
    return `height: ${150 * ratio}px`;
  }
  return '';
});

/**
 *  已使用 :http-request  :on-success不再生效
 */
const uploadPicUrl = (response: any) => {
  emit('update:modelValue', response.data.data.url);
  emit('change');
};

// 自定义上传
const handleUpload = (file: any) => {
  ifLoading.value = true;
  const fileData = new FormData();
  fileData.append('file', file);
  createStorage(file)
    .then((res) => {
      emit('update:modelValue', res.data.data.url);
      emit('change');
      ElMessage.success('上传成功');
    })
    .catch(() => {
      ElMessage.error('上传失败');
    })
    .finally(() => {
      ifLoading.value = false;
    });
};

const beforePicUpload = (file: any) => {
  const isLtM = file.size / 1024 / 1024 < props.value.maxFileSize;
  if (props.value.acceptFileTypes) {
    const fileTypes = props.value.acceptFileTypes.replaceAll('.', '');
    const fileTypeList = fileTypes.split(',')
      .map((item: any) => `image/${item}`);
    const isAcceptFile = fileTypeList.includes(file.type);
    if (!isAcceptFile) {
      ElMessage.error(`请上传${fileTypes}格式图片!`);
      return false;
    }
  }
  if (props.value.maxFileSize > 0 && !isLtM) {
    ElMessage.error(`图片大小不能超过 ${props.value.maxFileSize}MB!`);
    return false;
  }
  let isSize = null;
  const img = new Image();
  const width = props.value.picWidth;
  const height = props.value.picHeight;
  if (props.value.picType === 1) {
    isSize = new Promise<void>((resolve, reject) => {
      const _URL = window.URL || window.webkitURL;
      img.onload = () => {
        const valid = (width ? img.width <= width : true) && (height ? img.height <= height : true);
        valid ? resolve() : reject();
      };
      img.src = _URL.createObjectURL(file);
    }).then(
      () => file,
      () => {
        const widthTip = width ? `宽需要不大于${width}px，` : '';
        const heightTip = width ? `高需要不大于${height}px` : '';
        ElMessage.error(`上传图片尺寸不符合标准，${widthTip}${heightTip}。当前上传图片的宽高分别为：${img.width}px和${
          img.height}px`);
        return Promise.reject();
      },
    );
  } else if (props.value.picType === 2) {
    // 判断传的是不是正方形
    isSize = new Promise<void>((resolve, reject) => {
      const _URL = window.URL || window.webkitURL;
      img.onload = () => {
        const valid = img.width / img.height === 1;
        valid ? resolve() : reject();
      };
      img.src = _URL.createObjectURL(file);
    }).then(
      () => file,
      () => {
        ElMessage.error('上传图片尺寸不符合标准,宽高比例需为1：1');
        return Promise.reject();
      },
    );
  } else {
    isSize = new Promise<void>((resolve, reject) => {
      const _URL = window.URL || window.webkitURL;
      img.onload = () => {
        const valid = (width ? img.width === width : true) && (height ? img.height === height : true);
        valid ? resolve() : reject();
      };
      img.src = _URL.createObjectURL(file);
    }).then(
      () => file,
      () => {
        const widthTip = width ? `宽需要为${width}px,` : '';
        const heightTip = width ? `高需要为${height}px` : '';
        ElMessage.error(`上传图片尺寸不符合标准，${widthTip}${heightTip}。当前上传图片的宽高分别为：${img.width}px和${
          img.height}px`);
        return Promise.reject();
      },
    );
  }
  return isSize;
};
</script>

<style scoped>

:deep(.el-upload) {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

:deep(.el-upload:hover) {
  border: 1px dashed #20a0ff;
}

:deep(.el-loading-spinner) {
  width: 150px;
}

.pic-select-uploader .el-upload {
  width: 150px;
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.pic-select-uploader-body {
  display: flex;
  align-items: center;
  width: 150px;
  height: 150px;
}

.pic-select-uploader .el-upload:hover {
  border-color: #20a0ff;
}

.pic-select-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 150px;
  height: 150px;
  line-height: 120px;
  text-align: center;
}

.pic-select-img {
  width: 150px;
  display: block;
}
</style>
