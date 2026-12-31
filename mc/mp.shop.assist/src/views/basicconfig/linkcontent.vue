<template>
  <el-dialog
    title="链接内容"
    v-model="showModel"
    width="600px"
    :before-close="cleseHandle">
      <el-form :model="formData" ref="formref" :rules="rules" label-width="80px" :inline="false">
        <el-form-item label="链接文本" prop="text" v-if="formData.type !== 'image'">
          <el-input v-model="formData.text"></el-input>
        </el-form-item>
        <div style="height: 24px;"></div>
        <el-form-item label="打开内容" class="is-required">
          <System
            ref="editSysAd"
            :isPianYi="true"
            :sysOption="sysOption"
            :isSelect="false"
            :sysFuncId="formData.sysFunctionResId || ''"
            :sysRes="sysRes"
            :mallID="mallID"
            v-if="showModel"
            tip="请选择跳转地址"
          ></System>
        </el-form-item>
      </el-form>
    <template #footer>
    <span>
      <el-button @click="cleseHandle">取消</el-button>
      <el-button type="primary" @click="onSubmit">确定</el-button>
    </span>
    </template>
  </el-dialog>
</template>
  
<script lang='ts' setup>
import { reactive, ref } from 'vue'
import { useRoute } from 'vue-router'
import { getSysfunctionResListApi } from '@/api/system'

const emits = defineEmits(['getContent'])

const route = useRoute()
const formref = ref('')
const formData: any = reactive({
  text: '',
  sysFunctionResId: '',
  src: '',
  type: '',
  children: ''
})
const rules = {
  text: [
    { required: true, message: '请输入链接文本', trigger: 'blur' }
  ]
}
const showModel = ref(false)
const mallID = route.query.mallID

const sysOption: any = reactive([
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
  { value: 3, text: '小程序跳转', show: true },
])
const sysRes = ref(null)
const editSysAd = ref('')
const getSysData = async (sysFunctionResId: any) => {
  if(!sysFunctionResId) return
  const res1: any = await getSysfunctionResListApi({ resIDList: [sysFunctionResId] })
  if(res1?.length) {
    sysRes.value = res1[0]
  }
}
const editSysValidate = async (type: any) => {
  const formEL: any = type
  return new Promise((resolve) => {
    formEL?.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}
const onSubmit = () => {
  formref.value.validate(async (val: boolean) => {
    if(val) {
      const d: any = await editSysValidate(editSysAd.value)
      if(d) {
        const sys_res: any = await updateSysfunctionResApi({
          updateList: [
            {
              MallID: mallID,
              ...d,
            },
          ],
        })
        if (sys_res) {
          let [sysFuncId] = sys_res
          emits('getContent', {...formData, sysFunctionResId: sysFuncId})
          cleseHandle()
        }
      }
    }
  })
  
}
const cleseHandle = () => {
  showModel.value = false
  sysRes.value = null
  Object.assign(formData, {
    text: '',
    sysFunctionResId: '',
    src: '',
    type: '',
    children: ''
  })
}
const isShowText = ref(true)
const openHandle = ({type, value, src, children}: any) => {
  showModel.value = true
  formData.type = type
  formData.children = children
  if(type !== 'image') {
    formData.text = value
  }else {
    isShowText.value = false
  }
  let sysFunctionResId = ''
  if(src) {
    let s = src.split('sysFuncId=')
    if(s[1]) sysFunctionResId = s[1]
  }
  if(sysFunctionResId) {
    formData.sysFunctionResId = sysFunctionResId
    getSysData(sysFunctionResId)
  }
}
defineExpose({
  openHandle
})
</script>
  
<style lang='scss' scoped></style>
  