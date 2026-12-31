<template>
  <div class="component-upload-image">
    <el-upload
      ref="imageUploadRef"
      multiple
      :action="uploadImgUrl"
      list-type="picture-card"
      :on-success="handleUploadSuccess"
      :before-upload="handleBeforeUpload"
      :limit="limit"
      :on-error="handleUploadError"
      :on-exceed="handleExceed"
      :before-remove="handleDelete"
      :show-file-list="true"
      :headers="headers"
      :file-list="fileList"
      :on-preview="handlePictureCardPreview"
      :class="{ hide: fileList.length >= limit }"
    >
      <el-icon class="avatar-uploader-icon"><plus /></el-icon>
    </el-upload>
    <!-- 上传提示 -->
    <div v-if="showTip" class="el-upload__tip">
      请上传
      <template v-if="fileSize">
        大小不超过 <b style="color: #f56c6c">{{ fileSize }}MB</b>
      </template>
      <template v-if="fileType">
        格式为 <b style="color: #f56c6c">{{ fileType.join('/') }}</b>
      </template>
      的文件
    </div>

    <el-dialog v-model="dialogVisible" title="预览" width="800px" append-to-body>
      <img :src="dialogImageUrl" style="display: block; max-width: 100%; margin: 0 auto" alt="" />
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { getToken } from '@/utils/auth';
import { ElMessage } from 'element-plus';
import { uploadPath } from '@/api/storage';
import { ref, computed, watch } from 'vue';

const props = defineProps({
  modelValue: [String, Object, Array],
  // 图片数量限制
  limit: {
    type: Number,
    default: 5,
  },
  // 大小限制(MB)
  fileSize: {
    type: Number,
    default: 1,
  },
  // 文件类型, 例如['png', 'jpg', 'jpeg']
  fileType: {
    type: Array,
    default: () => ['png', 'jpg', 'jpeg'],
  },
  // 是否显示提示
  isShowTip: {
    type: Boolean,
    default: true,
  },
  // 固定比例长
  proportionW: {
    type: Number,
    default: 0,
  },
  // 固定比例宽
  proportionH: {
    type: Number,
    default: 0,
  },
});

const emit = defineEmits(['update:modelValue']);
const number = ref(0);
const uploadList = ref<any[]>([]);
const dialogImageUrl = ref('');
const dialogVisible = ref(false);
const uploadImgUrl = ref(`${uploadPath}`); // 上传的图片服务器地址
const headers = ref({ 'X-Litemall-Admin-Token': getToken() });
const fileList = ref<any[]>([]);
const showTip = computed(() => props.isShowTip && (props.fileType || props.fileSize));
const imageUploadRef = ref();

watch(
  () => props.modelValue,
  (val) => {
    if (val) {
      // 首先将值转为数组
      const list: any[] = Array.isArray(val) ? val : (props.modelValue as any).split(',');
      // 然后将数组转为对象数组
      fileList.value = list.map((item) => {
        if (typeof item === 'string') {
          item = { name: item, url: item };
        }
        return item;
      });
    } else {
      fileList.value = [];
      return [];
    }
  },
  { deep: true, immediate: true },
);

// 上传前loading加载
function handleBeforeUpload(file: any) {
  let isImg = false;
  if (props.fileType.length) {
    let fileExtension = '';
    if (file.name.lastIndexOf('.') > -1) {
      fileExtension = file.name.slice(file.name.lastIndexOf('.') + 1);
    }
    isImg = props.fileType.some((type: any) => {
      if (file.type.indexOf(type) > -1) return true;
      if (fileExtension && fileExtension.indexOf(type) > -1) return true;
      return false;
    });
  } else {
    isImg = file.type.indexOf('image') > -1;
  }
  if (!isImg) {
    ElMessage.error(`文件格式不正确, 请上传${props.fileType.join('/')}图片格式文件!`);
    return false;
  }
  if (props.fileSize) {
    const isLt = file.size / 1024 / 1024 < props.fileSize;
    if (!isLt) {
      ElMessage.error(`上传图片大小不能超过 ${props.fileSize} MB!`);
      return false;
    }
  }
  let isSize = null;
  if (props.proportionW !== 0 && props.proportionH !== 0) {
    const img = new Image();
    isSize = new Promise<void>((resolve, reject) => {
      const _URL = window.URL || window.webkitURL;
      img.onload = () => {
        (img.width / img.height === props.proportionW / props.proportionH) ? resolve() : reject();
      };
      img.src = _URL.createObjectURL(file);
    }).then(
      () => file,
      () => {
        ElMessage.error(`上传图片尺寸不符合标准，宽高比例需为：${props.proportionW}:${props.proportionH}`);
        return Promise.reject();
      },
    );
  }
  // ElLoading.loading('正在上传图片，请稍候...');
  number.value += 1;
  return isSize;
}

// 文件个数超出
function handleExceed() {
  ElMessage.error(`上传文件数量不能超过 ${props.limit} 个!`);
}

// 对象转成指定字符串分隔
function listToString(list: any, separator?: any) {
//   console.log('listToString', list);
  let strs = '';
  separator = separator || ',';
  for (const i in list) {
    if (undefined !== list[i].url && list[i].url.indexOf('blob:') !== 0) {
      strs += list[i].url + separator;
    }
  }
  return strs !== '' ? strs.substr(0, strs.length - 1) : '';
}

// 上传结束处理
function uploadedSuccessfully() {
  if (number.value > 0 && uploadList.value.length === number.value) {
    fileList.value = fileList.value.filter((f) => f.url !== undefined).concat(uploadList.value);
    uploadList.value = [];
    number.value = 0;
    emit('update:modelValue', listToString(fileList.value));
  }
}

// 上传失败
function handleUploadError() {
  ElMessage.error('上传图片失败');
}

// 预览
function handlePictureCardPreview(file: any) {
  dialogImageUrl.value = file.url;
  dialogVisible.value = true;
}

// 上传成功回调
function handleUploadSuccess(res: any, file: any) {
  if (res.errno === 0) {
    uploadList.value.push({ name: res.data.name, url: res.data.url });
    uploadedSuccessfully();
  } else {
    number.value -= 1;
    ElMessage.error(res.msg || res.errmsg);
    imageUploadRef.value?.handleRemove(file);
    uploadedSuccessfully();
  }
}

// 删除图片
function handleDelete(file: any) {
  const findex = fileList.value.map((f) => f.name).indexOf(file.name);
  if (findex > -1 && uploadList.value.length === number.value) {
    fileList.value.splice(findex, 1);
    emit('update:modelValue', listToString(fileList.value));
    return false;
  }
}
</script>

<style scoped lang="scss">
// .el-upload--picture-card 控制加号部分
:deep(.hide .el-upload--picture-card) {
    display: none;
}
:deep(.el-upload){
  background: white;
}
</style>
