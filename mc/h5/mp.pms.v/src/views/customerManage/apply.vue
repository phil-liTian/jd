<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="title-line">新增客户</div>
        <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
          <el-form-item label="客户名称" prop="name">
            <el-input v-model="formData.name" placeholder="请输入客户名称" style="width: 60%" clearable maxlength="25" show-word-limit></el-input>
          </el-form-item>
          <el-form-item label="使用环境" prop="customerEntType">
            <el-select v-model="formData.customerEntType" placeholder="请选择使用环境" style="width: 60%">
              <el-option :value="1" label="正式"></el-option>
              <el-option :value="2" label="测试"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="选择关联项目" prop="mallList">
            <el-cascader-v2 :options="mallListOptions" v-model="formData.mallList" clearable filterable :props="elcProps" width="60" placeholder="选择项目">
            </el-cascader-v2>
          </el-form-item>
          <el-form-item label="客户运营经理" prop="customManagerId">
            <el-select-v2
              v-model="formData.customManagerId"
              :options="cmsUserList"
              @change="managerChange"
              clearable
              filterable
              placeholder="请选择客户运营经理"
              style="width: 60%"
            />
          </el-form-item>
          <el-form-item label="选择关联账号" prop="userIdList">
            <el-select-v2
              v-model="formData.userIdList"
              :options="cmsRelationList"
              multiple
              clearable
              filterable
              :reserve-keyword="reserveKeyword"
              placeholder="请选择关联账号"
              style="width: 60%"
            />
          </el-form-item>
          <el-form-item label="">
            <el-button @click="router.go(-1)">取消</el-button>
            <el-button type="primary" @click="submitForm(ruleFormRef)" :loading="loadingSubmit">确定新增</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { CustomerCommit } from '@/api/customer'
import elCascaderV2 from '@/components/cascaderV2/index.vue'
import { getCmsUserList, getAllCmsUserList } from '@/api/service/index'
import { GetMallBriList } from '@/api/applys'
import { onMounted, ref, reactive, onActivated } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import checkPermission from '@/utils/permission'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const ruleFormRef = ref<FormInstance>()
const router = useRouter()
const route = useRoute()
let mallListOptions: any = ref([])
let cmsUserList = reactive([])
let cmsRelationList = reactive([])
let loadingSubmit = ref(false)
let reserveKeyword = ref(false)
const rules = reactive({
  name: [{ required: true, trigger: 'blur', message: '请输入客户名称' }],
  mallList: [{ required: true, trigger: 'blur', message: '请选择关联项目' }],
  customManagerId: [{ required: true, trigger: 'blur', message: '请选择客户运营经理' }],
  customerEntType: [{ required: true, trigger: 'blur', message: '请选择使用环境' }],
  userIdList: [{ required: true, trigger: 'blur', message: '请选择关联账号' }],
})
const mallTypeOptions = {
  1: '正式',
  2: '测试',
}
const elcProps = {
  multiple: true,
}
const formData: any = reactive({
  name: '',
  customerEntType: '',
  mallItems: [],
  mallList: [],
  customManagerId: '',
  customManagerName: '',
  userIdList: [],
})

const getMallBriList = async () => {
  let groupIdList: any = []
  const res: any = await GetMallBriList({ groupIdList })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    const groupIds = [...new Set(list.map((m) => m.groupID))]
    mallListOptions.value = groupIds.map((f: any) => {
      let obj: any = {}
      obj.value = f
      obj.groupID = f
      obj.children = list
        .filter((l) => l.groupID === f)
        .map((m) => {
          obj.groupName = m.groupName
          obj.label = `[${m.groupID}]${m.groupName}`
          m.value = m.id
          m.label = `[${m.id}]${m.name}-${mallTypeOptions[m.mallType]}`
          return m
        })
      return obj
    })
  }
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}

const getCmsRelationList = async () => {
  const res: any = await getAllCmsUserList({ allUser: 1 })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsRelationList.push({
        value: item.id + '',
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      submit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const managerChange = () => {
  let user = cmsUserList.find((f) => f.value == formData.customManagerId)
  formData.customManagerName = user.label
}

const submit = async () => {
  loadingSubmit.value = true
  formData.mallItems = []
  formData.mallList.forEach((ele) => {
    formData.mallItems.push({
      groupId: Number(ele[0]),
      mallId: Number(ele[1]),
      mallName: '',
    })
  })
  const res: any = await CustomerCommit(formData)
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    router.push({
      path: '/a/pms2/customerManage/manage',
    })
  } else {
    ElMessage.error(res.d.msg)
  }
  loadingSubmit.value = false
}

onMounted(() => {
  // 初始进入后加载数据
  getMallBriList()
  getCmsList()
  getCmsRelationList()
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.title-line {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  border-bottom: 1px solid #e4e7ed;
  font-weight: 600;
  margin: 0 0 20px 10px;
}

.order-form {
  .el-form-item {
    width: 1000px;
    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }
  }
}
</style>
