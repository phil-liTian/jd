<template>

  <div class="lz-pane data-import">
    <el-upload
      style="width: 400px"
      ref="upload"
      :data="{}"
      :limit="1"
      :on-exceed="handleExceed"
      action="/admin/importData/importServiceArea"
      :on-success="handleSuccess"
      :before-upload="beforeAvatarUpload"
      :on-change="changeFile"
      :on-progress="fileProgress"
      accept=".xls,.xlsx"
      :file-list="fileList"
      :auto-upload="true"
    >
      <template #trigger>
        <el-button
          type="primary"
          :loading="addLoading"
          v-permission="['POST /admin/importData/importServiceArea']">选取Excel文件
        </el-button>
      </template>
    </el-upload>

  </div>
</template>

<script setup lang="ts">
import { ElMessage, genFileId } from 'element-plus';
import type { UploadInstance, UploadProps, UploadRawFile, UploadFile } from 'element-plus';

const upload = ref<UploadInstance>();
const addLoading = ref(false);
const fileList = ref<any>([]);

const handleExceed: UploadProps['onExceed'] = (files) => {
  upload.value!.clearFiles();
  const file = files[0] as UploadRawFile;
  file.uid = genFileId();
  upload.value!.handleStart(file);
};

const handleSuccess = (response: any) => {
  console.log(response);
  addLoading.value = true;
  if (response.errno === 0) {
    addLoading.value = false;
    ElMessage.success('数据导入成功');
  } else {
    upload.value!.clearFiles();
    addLoading.value = false;
    ElMessage.error('数据导入失败');
  }
};

const beforeAvatarUpload: UploadProps['beforeUpload'] = (rawFile) => {
  const excelType = [
    'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    'application/vnd.ms-excel',
  ];

  if (!excelType.includes(rawFile.type)) {
    ElMessage.error('只能上传xls/xlsx格式的文件！');
    return false;
  }
  return true;
};

const changeFile = (file: UploadFile) => {
  fileList.value.push(file);
};
const fileProgress = () => {
  addLoading.value = true;
};

</script>

<style scoped lang="scss">

</style>
