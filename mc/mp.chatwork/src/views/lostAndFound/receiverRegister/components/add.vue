<template>
  <el-dialog
    v-model="show"
    :title="title + '认领登记'"
    width="500"
    destroy-on-close
    @close="onCancel"
  >
    <jt-form
      ref="formRef"
      v-model:value="dialogData"
      :action-col-options="{ span: 4 }"
      :col-props="{ span: 20}"
      :form-items="formItem"
      :form-config="{rules}"
      :show-action-button-group="false"
    >
      <template #slot-serviceAreaId>
        <el-select
          v-model="dialogData.serviceAreaId"
          :disabled="title === '编辑'"
          remote
          filterable
          placeholder="请选择服务区"
          :remote-method="remoteMethod"
        >
          <el-option
            v-for="item in serverOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </template>
      <template #slot-photos>
        <mc-upload
          :setting="uploadSetting" 
          @change="onChangeUpload"
        />
      </template>
    </jt-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button
          round
          @click="onCancel"
        >
          取消
        </el-button>
        <el-button
          type="primary"
          round
          :loading="loading"
          @click="onSubmit"
        >
          确定
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>

import { ref, watch, reactive, toRefs } from 'vue'
import type { FormInstance } from 'element-plus'
import type { FormType } from '../type'
import { addFormItems } from '../options'
import http from '@/api/lostProperty'
import {useRemoteMethod} from '@/hooks/web/useSelectService'
// eslint-disable-next-line no-duplicate-imports
defineOptions({
    name: 'AddDialog'
})
const formRef = ref<FormInstance>()
const show = defineModel<boolean>('show')
const emit = defineEmits<{
    (e: 'onSubmit'): void
}>()
const props = defineProps<{
    title: string,
    formData: FormType
}>()
const state = reactive({
    dialogData: {
      displayPicture:1
    },
    loading:false,
    serverOptions:[],
    fileList: [],
    classList:[],
    uploadSetting : {
        fileList: [],
        size: 3,
        accept: '',
        tip: '',
        fileType: 1,
        listType: 'picture-card',
        autoUpload: true,
        limit: 3,
        isSquare: false,
        showMain: false,
        showResetBtn: false,
}
})

const rules = reactive({
    serviceAreaId: { required: true, message: '请选择服务区', trigger: 'blur' },
    categoryId: { required: true, message: '请选择物品分类', trigger: 'blur' },
    time: { required: true, message: '请选择日期', trigger: 'blur' },
    address: { required: true, message: '请输入捡拾地点', trigger: 'blur' },
    desc: { required: true, message: '请输入物品描述', trigger: 'blur' }
})
const { dialogData,uploadSetting,serverOptions,loading,classList } = toRefs(state)

watch(() => show.value, (v) => {
    if (v) {
       if(props.title === '编辑'){
          console.log(props.formData)
          if(Array.isArray(props.formData.photos) && props.formData.photos.length>0){
            uploadSetting.value.fileList = props.formData?.photos.map(i => ({ url: i }))
          }
         // 补充服务区选项
         serverOptions.value = props.formData.serviceAreaId ? [{ label: props.formData.serviceAreaName, value: props.formData.serviceAreaId }] : []
       }
        dialogData.value = JSON.parse(JSON.stringify(props.formData))
    }
})

const onCancel = ()=>{
  uploadSetting.value.fileList = []
  show.value = false
}
const onChangeUpload = (list)=>{
  dialogData.value.photos = list.map(i => i.url)
}
// 远程搜索服务区
const remoteMethod = async (keyword)=>{
  serverOptions.value = await useRemoteMethod(keyword)
}
// 提交
const onSubmit = async ()=> {
  await formRef.value.submit()
  if(props.title !== '编辑'){
    const code = dialogData.value.serviceAreaId
    let item = serverOptions.value.find(i => i.value === code)
    // 补充服务区名称
    dialogData.value.serviceAreaName = item.label || ''
      //补充客服电话
    dialogData.value.customerServiceMobile = item.phone || ''
  }

  const categoryId = dialogData.value.categoryId // 补充物品分类名称
  dialogData.value.categoryName = classList.value.find(i => i.value === categoryId)?.label || ''
  loading.value = true
   if(props.title === '新增'){
      dialogData.value.id = 0
   }
   await http.requestPostAddRegistration(dialogData.value)
   loading.value = false
    emit('onSubmit')
    show.value = false
}

const getClassList = async () => {
  const {data} = await http.requestPostGetClassList({usePage:false,pageSize:999, pageIndex:1})
  return data.map(i => ({ label: i.name, value: String(i.id) }))
}
const formItem = ref([])
onMounted(async ()=>{
    const res = await getClassList()
    classList.value = res
    formItem.value = addFormItems(res)
})

</script>

<style lang="scss" scoped>
:deep(.el-upload--picture-card) {
    width: 80px;
    height: 80px;
}

.hide {
    :deep(.el-upload--picture-card) {
        display: none;
    }
}

:deep(.el-upload-list__item) {
    width: 80px;
    height: 80px;
}
.dialog-image{
  width: 600px;
  height: 600px;
}
</style>