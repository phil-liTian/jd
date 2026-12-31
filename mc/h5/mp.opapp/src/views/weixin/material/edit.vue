<template>
  <el-form v-model="form" ref="ruleFormRef" :rules="rules" label-width="160px">
    <el-form-item label="标题" prop="title">
      <el-input v-model="form.title" style="width: 300px" />
    </el-form-item>
    <el-form-item label="图片" prop="sourceUrl">
      <el-upload
        class="upload-demo"
        action="#"
        :limit="1"
        :before-upload="hanldeBeforeContractFiles"
        :http-request="handleSuccessContractFiles"
        :show-file-list="false"
      >
        <div>
          <img class="up_img" :src="form.fullPath" alt="" style="width: 300px" />
        </div>
        <el-button type="primary" size="default">上传</el-button>
        <template #tip>
          <div class="row_list">
            <div class="row_list_tip">请上传大小在 2M 以内的图片。仅支持png/jpg/jpeg/gif格式</div>
          </div>
        </template>
      </el-upload>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute } from 'vue-router'
import type, { ElMessageBox, ElLoading } from 'element-plus'
import { Edit, Delete } from '@element-plus/icons-vue'
import { uploadSuccess } from '@/utils/img'

const route = useRoute()
const mallId = route.query.mallID
import noImage from '@/assets/images/noimage.jpg'

const form: any = ref({ mallId: mallId, fullPath: noImage })
const ruleFormRef = ref('')
const rules = {
  name: [{ required: true, message: '请输入标题', trigger: 'blur' }],
  sourceUrl: [{ required: true, message: '请上传图片', trigger: 'blur' }],
}
const getNewForm = () => {
  return form.value
}
defineExpose({ getNewForm })

const hanldeBeforeContractFiles = () => {}
async function handleSuccessContractFiles(obj: any) {
  try {
    let res = await uploadSuccess(obj, { size: 2 })
    console.log(res)
    form.value.sourceUrl = res.path
    form.value.fullPath = res.fullPath || noImage
  } catch (err) {
    ElMessageBox.alert(err)
  }
  return false
}
</script>
