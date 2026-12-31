<template>
  <!--基础信息-->
  <div class="msbox">
    <div class="mstit">
      <h4 v-if="!ismodified">{{ settingData.name }}</h4>
      <el-input v-model="settingData.name" class="wd-100" v-else></el-input>
      <div class="linkurls">
        <el-link type="primary" @click="modifyitem" v-if="!ismodified">修改</el-link>
        <el-link type="primary" @click="savesettab" v-else>确认</el-link>
        <el-link type="primary" @click="deleteitem(settingData.tabid)">删除</el-link>
      </div>
    </div>
    <el-form ref="formDataRef" :model="formData" label-width="100px" size="large">
      <div class="qabox">
        <div v-for="(item, index) in formData.arrayField" :key="index">
          <el-form-item :label="item.label1" :prop="`arrayField[${index}].question`" :rules="rules.value1">
            <el-input v-model="item.question" class="wd-515" :placeholder="item.question || '请输入问题'" maxlength="10" show-word-limit></el-input>
            <el-link type="primary" class="marl10" @click="deletebar(item.id)">删除</el-link>
          </el-form-item>
          <el-form-item :label="item.label2" :prop="`arrayField[${index}].answer`" :rules="rules.value2">
            <el-input type="textarea" class="wd-515" v-model="item.answer" :autosize="{ minRows: 4, maxRows: 8 }" :placeholder="item.answer || '请输入答案'" maxlength="500" show-word-limit></el-input>
          </el-form-item>
        </div>
      </div>
    </el-form>

    <!--保存-->
    <el-form-item label-width="100px">
      <el-button type="primary" plain @click="addnewbar()">新增问答</el-button>
    </el-form-item>
    <el-form-item label-width="200px">
      <el-button type="primary" style="margin-top: 20px" :disabled="isSubmit" @click="submitForm(formDataRef)">保存</el-button>
    </el-form-item>
  </div>
</template>
<script lang="ts" setup>
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
const route = useRoute()
const mallID = ref(route.query.mallID || '0')
interface Props {
  itemmdata: Object
}
const props = withDefaults(defineProps<Props>(), {
  itemmdata: {},
})

const rules = reactive({
  value1: [{ required: true, message: '请输入问题', trigger: 'blur' }],
  value2: [{ required: true, message: '请输入答案', trigger: 'blur' }],
})

const formDataRules = reactive<FormRules>([])

import type { FormInstance } from 'element-plus'
const formDataRef = ref<FormInstance>()
const formData = ref({
  arrayField: [
    {
      question: '',
      answer: '',
    },
  ],
})
const isdelete = ref(0)
const delearr = ref([])

const isSubmit = ref(false)
const emit = defineEmits<{
  (e: 'getlist'): void
}>()

const idata = ref({})
const idatacopy = ref({})
const ismodified = ref(false)

// 点击整体修改
const modifyitem = () => {
  ismodified.value = !ismodified.value
}

//处理初始数据
const handledata = (sdata) => {
  sdata.map((item, index) => {
    item.label1 = numhandle(index, 1)
    item.label2 = numhandle(index, 2)
  })
  idata.value = sdata
  formData.value.arrayField = sdata
  console.log('arrayField', formData.value.arrayField)
}

const numhandle = (num, sort) => {
  let arr = ['一', '二', '三', '四', '五', '六', '七', '八', '九', '十', '十一', '十二', '十三', '十四', '十五', '十六', '十七', '十八', '十九', '二十']
  if (sort == 1) {
    return '问题' + arr[num]
  } else {
    return '回复' + arr[num]
  }
}

// 保存新增tab
const savesettab = async () => {
  const res: any = await saveDirectoryApi({
    type: props.itemmdata.ntype,
    mallId: mallID.value,
    content: settingData.value.name,
    id: props.itemmdata.tabid,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '修改成功',
      type: 'success',
    })
    ismodified.value = false
    emit('getlist')
  }
}

const settingData = computed({
  get() {
    let a = props.itemmdata
    idata.value = a
    if (idata.value?.list?.length > 0) {
      handledata(idata.value.list)
    } else {
      let list = [
        {
          answer: '',
          directoryId: idata.value.tabid,
          mallId: mallID.value,
          question: '',
          type: 1,
        },
        {
          answer: '',
          directoryId: idata.value.tabid,
          mallId: mallID.value,
          question: '',
          type: 1,
        },
        {
          answer: '',
          directoryId: idata.value.tabid,
          mallId: mallID.value,
          question: '',
          type: 1,
        },
      ]
      handledata(list)
    }
    return a
  },
  set() {},
})

// 删除目录
const deleteitem = async (id) => {
  const res: any = await deleteDirectoryApi({
    id: id,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    emit('getlist', 1)
  }
}

//删除问题
const deletebar = async (id) => {
  idatacopy.value = JSON.parse(JSON.stringify(idata.value))
  let deleidx = idatacopy.value.findIndex((item) => {
    return item.id == id
  })
  delearr.value.push({ ...idatacopy.value[deleidx], op: 'delete' })
  console.log('delearr', delearr)
  idata.value.splice(deleidx,1)
  formData.value.arrayField = idata.value
  isdelete.value = 1
}

//新增问答
const addnewbar = () => {
  let lg = idata.value.length
  idata.value.push({
    answer: '',
    directoryId: props.itemmdata.tabid,
    mallId: mallID.value,
    question: '',
    type: 1,
    label1:numhandle(lg,1),
    label2:numhandle(lg,2),
  })
}

// 提交表单
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  if (isSubmit.value) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      isSubmit.value = true
      let sdata = idata.value.concat(...delearr.value)
      console.log('sdata',sdata)
      saveData({ knowledgeDTOList: sdata }, () => {
        isSubmit.value = false
      })
      setTimeout(() => {
        emit('getlist')
      },300)
    } else {
      isSubmit.value = false
      console.log('error submit!', fields)
    }
  })
}

const validateSubField = (rule, value, callback) => {
  // 这里可以自定义校验规则
  // 如果校验失败，调用 callback，并传递 false 给 callback
  // 如果校验成功，调用 callback，并传递 true 给 callback
  if (value.length > 0) {
    callback(true)
  } else {
    callback(false)
  }
}

const saveData = async (data: any, cb) => {
  const res: any = await ksaveApi(data)
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
  }
  cb && cb()
}
</script>
<style lang="scss" scoped>
.mstit {
  padding: 20px 0;
  display: flex;
  align-items: center;
  h4 {
    margin: 0;
  }
}

.wd-100 {
  width: 150px;
}

.disflex {
  display: flex;
  align-items: center;
}

.linkurls {
  display: flex;
  .el-link {
    margin-left: 20px;
  }
}

.marl10 {
  margin-left: 10px;
}
</style>

function computed(arg0: { get(): Object }) { throw new Error('Function not implemented.') }
