<!-- 单文件上传， -->
<template>
  <div>
    <el-upload
      ref="uploadRef"
      action="#"
      v-bind="$attrs"
      :on-success="handleSuccess"
      :on-error="handleError"
      :on-remove="handleRemove"
      :on-exceed="handleExceed"
      :on-change="handleChange"
      :limit="1"
      accept=".xls,.xlsx"
      :auto-upload="false">
      <template #trigger>
        <el-button size="small" type="primary">{{ btnText }}</el-button>
      </template>
      <template #tip>
        <div v-if="tip" class="el-upload__tip">
          {{ tip }}
        </div>
      </template>
      <el-link
        v-if="templateUrl"
        type="primary"
        size="small"
        :href="templateUrl"
        class="link">下载模板
      </el-link>
    </el-upload>
  </div>
</template>

<script setup lang="ts">
import { UploadFile, UploadFiles, UploadProps, UploadRawFile, genFileId } from 'element-plus';

const props = defineProps({
  modelValue: {
    type: Object,
    default: null,
  },
  limit: { // tag的数量
    type: Number,
    default: 5,
  },
  // 模板文件url
  templateUrl: {
    type: String,
    default: '',
  },
  // 提示文字
  tip: {
    type: String,
    default: '',
  },
  // 导入按钮文字
  btnText: {
    type: String,
    default: '选取文件',
  },
});

const uploadRef = ref();

const emit = defineEmits(['update:modelValue', 'change']);
const excelFile = ref<any>();
watch(
  () => props.modelValue,
  (val) => {
    excelFile.value = val as any;
  },
  { deep: true, immediate: true },
);

// 上传excel成功, 手动触发不回调
const handleSuccess = () => {
  // console.log('handleSuccess');
};
// 上传excel失败
const handleError = (error: Error) => {
  // console.log('handleError', error);
  uploadRef.value!.clearFiles();
};
// 上传excel移除
const handleRemove = () => {
  excelFile.value = null;
  emit('update:modelValue', excelFile.value);
};
// 文件状态改变时的钩子，添加文件、上传成功和上传失败时都会被调用
const handleChange = (uploadFile: UploadFile, uploadFiles: UploadFiles) => {
  // console.log('handleChange', uploadFile, uploadFiles);
  excelFile.value = uploadFiles.length ? uploadFiles[0].raw : null;
  emit('update:modelValue', excelFile.value);
  emit('change');
};

// 覆盖之前文件
const handleExceed: UploadProps['onExceed'] = (files) => {
  uploadRef.value!.clearFiles();
  const file = files[0] as UploadRawFile;
  file.uid = genFileId();
  uploadRef.value!.handleStart(file);
};
</script>

<style lang="scss" scoped>
.link {
  margin-left: $gap;
}
</style>
