<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-if="!isUploading">
          <el-form-item label="分类名称：" prop="Name" style="width: 700px; margin-bottom: 0px" :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]">
            <el-input v-model="dataForm.Name"></el-input>
          </el-form-item>
          <el-form-item prop="NoShowInList">
            <el-checkbox v-model="dataForm.NoShowInList">不在礼品分类列表中展示</el-checkbox>
          </el-form-item>
          <el-form-item label="图片：" prop="Photo" v-if="hasPhoto" >
            <custom-upload :height="150" :width="150" :showStyWidth="150" :showStyHeight="150"    fieldKey="Photo"
                      v-model="dataForm"
            tipwidth="150px" takeCare="建议图片尺寸：150*150；图片格式支持：PNG、JPG；最大支持4M"></custom-upload>
          </el-form-item>
          <el-form-item label="排序权重：" prop="Sort" style="width: 700px">
            <el-input-number v-model="dataForm.Sort" :min="0" />
          </el-form-item>
          <el-form-item label="分类描述：" prop="Desc" style="width: 700px">
            <el-input v-model="dataForm.Desc" :rows="6" type="textarea" />
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="saveGift(formDataRef)">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, reactive, ref } from 'vue'
import store from '@/store'
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { getCategory, updateCategory } from '@/api/category'
import { getConfig } from '@/api/gift'
import customUpload from '@/components/customUpload/index.vue'
import config from '@/utils/config'
const hasPhoto=ref(false)
const formDataRef = ref<FormInstance>()
const components = {
  customUpload,
}
const route = useRoute()
const use_Router = useRouter()
let mallId: number = store.getters.mallId
const activeName = ref(1)
const isUploading = ref(true)
let dataForm = ref({
  ID: 0,
  MallID: mallId,
  Name: '',
  NoShowInList: false,
  Photo: '',
  Sort: undefined,
  Desc: '',
})

//图片变更
let photoChange = (val: any) => {
  dataForm.value.Photo = val
}

let saveGift = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      isUploading.value = true
      let res: any = await updateCategory({ ...dataForm.value })
      if (res.m == 1) {
        use_Router.back()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isUploading.value = false
      }
    }else{
      console.log('error submit!', fields)
    }
  })
}
onMounted(async () => {
  let res: any = await getConfig({ MallID: mallId })
  if (res.m == 1) {

    let configData=res.d
    hasPhoto.value=configData.IsGiftTypeHavePhoto
  }
  let categoryID = route.query.categoryID || 0
  if (categoryID) {
    let res: any = await getCategory({ MallID: mallId, ID: categoryID })
    if (res.m == 1) dataForm.value = res.d
  }
  isUploading.value = false
})
</script>
