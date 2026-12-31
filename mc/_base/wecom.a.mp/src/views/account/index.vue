<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="集团：" prop="groupId">
                <el-select v-model="searchForm.groupId" class="wd-320" style="max-width: 100%" clearable filterable placeholder="请选择集团">
                  <el-option v-for="(item, index) in optionsGroup" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目：" prop="mallId">
                <el-select v-model="searchForm.mallId" class="wd-320" style="max-width: 100%" clearable filterable placeholder="请选择项目">
                  <el-option v-for="(item, index) in optionsMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button v-if="checkPermission(qyPermisstion.AccountConfigSave)" type="primary" style="margin-right: 15px" @click="gotoAddWx">新增企业微信</el-button>
        <el-button v-if="checkPermission(qyPermisstion.AccountConfigOperateList)" type="primary" @click="gotoOrderRecord">订单记录</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe>
          <el-table-column label="ID" width="100" prop="id"></el-table-column>
          <el-table-column label="企微版本" width="180">
            <template v-slot="scope">
              <span v-if="scope.row.type === 1">集团版</span>
              <span v-if="scope.row.type === 2">单项目版</span>
            </template>
          </el-table-column>
          <el-table-column label="集团名称" width="180" prop="groupName"></el-table-column>
          <el-table-column label="项目名称" width="250">
            <template v-slot="scope">
              <el-tooltip class="item" effect="dark" placement="bottom">
                <template #content
                  ><div style="width: 300px">{{ scope.row.mallNameGroup }}</div></template
                >
                <div class="ellipsis">{{ scope.row.mallNameGroup }}</div>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="品牌名称" width="180" prop="brandName"></el-table-column>
          <el-table-column label="已使用基础账号数" width="180" prop="usedBaseAccount"></el-table-column>
          <el-table-column label="剩余基础账号数" width="180" prop="remainderBaseAccount"></el-table-column>
          <el-table-column label="已使用互通账号数" width="180" prop="usedExternalAccount"></el-table-column>
          <el-table-column label="剩余互通账号数" width="140" prop="remainderExternalAccount"></el-table-column>
          <el-table-column label="最近修改" min-width="320">
            <template v-slot="scope"> {{ scope.row.updator }} &nbsp; {{ scope.row.updateTime }} </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.AccountConfigChange)">
                <el-button link type="primary" size="small" @click="handleRecharge(scope)">充值</el-button>
              </template>
              <template v-if="checkPermission(qyPermisstion.AccountConfigSave)">
                <el-button link type="primary" size="small" @click="handleEdit(scope)">编辑</el-button>
                <el-button link type="primary" size="small" @click="handleSecret(scope.row.id)">秘钥管理</el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>

    <el-dialog title="购买企微账号" v-model="showRechargeModel" width="60%">
      <el-form ref="form1DateRef" :model="form" label-width="80px">
        <el-form-item label-width="0" prop="mallAccounts">
          <div style="max-height: 60vh; overflow-y: auto">
            <el-table :data="form.mallAccounts" ref="multipleTable">
              <el-table-column label="序号" type="index" width="100" align="center"></el-table-column>
              <el-table-column label="mallid" width="180" prop="mallId" align="center"></el-table-column>
              <el-table-column label="项目名" width="180" prop="mallName" align="center"></el-table-column>
              <el-table-column label="互通账号数" width="120" prop="remainderExternalAccount" align="center"></el-table-column>
              <el-table-column label="需充值的互通账号数" min-width="200" align="center">
                <template v-slot="scope">
                  <el-form-item style="margin-bottom: 0" label="" :prop="'mallAccounts.' + scope.$index + '.externalAccount'" :rules="[{ required: !scope.row.externalAccount, message: '请输入充值数', trigger: ['blur', 'change'] }]">
                    <el-input-number style="width: 100%" :min="0" v-model="scope.row.externalAccount" clearable placeholder="请输入充值数" />
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="基础账号数" width="120" prop="remainderBaseAccount" align="center"></el-table-column>
              <el-table-column label="需充值的基础账号数" min-width="200" align="center">
                <template v-slot="scope">
                  <el-form-item style="margin-bottom: 0" label="" :prop="'mallAccounts.' + scope.$index + '.baseAccount'" :rules="[{ required: !scope.row.baseAccount, message: '请输入充值数', trigger: ['blur', 'change'] }]">
                    <el-input-number style="width: 100%" :min="0" v-model="scope.row.baseAccount" clearable placeholder="请输入充值数" />
                  </el-form-item>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </el-form-item>
        <el-form-item label="充值时间" prop="months" :rules="[{ required: true, message: '请选择充值时间', trigger: 'change' }]">
          <el-select v-model="form.months" clearable placeholder="请选择充值时间">
            <el-option v-for="item in monthsData" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showRechargeModel = false">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="saveform1Data(form1DateRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 秘钥管理 -->
    <secret-modal v-model="showSecret" :configId="configId"></secret-modal>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import SecretModal from '@/components/SecretModal/index.vue'
import { Search } from '@element-plus/icons-vue'
import { getConfigList, configAdd, getGroupBriListApi } from '@/api/wecom/account'
import { getMallListApi } from '@/api/wecom/base'

const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const optionsMall: any = reactive([])
const optionsGroup: any = reactive([])
const editId = ref(0)
const configId = ref(0)
const isSubmit = ref(false)
const showSecret = ref(false)

let searchForm = reactive({
  mallId: '',
  groupId: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: true,
})

let monthsData = reactive([
  {
    label: "一个月（31天）",
    value: 1,
  },
  {
    label: "一年（365天）",
    value: 12,
  },
])

let form = reactive({
  mallAccounts: [],
  months: '',
})

// 购买企微账号数据
let showRechargeModel = ref(false)
const form1DateRef = ref<FormInstance>()

let saveform1Data = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  const mallAccounts = form.mallAccounts.map((item: any) => {
    return {
      mallId: item.mallId,
      baseAccount: item.baseAccount,
      externalAccount: item.externalAccount,
    }
  })
  const res: any = await configAdd({
    id: editId.value,
    mallAccounts,
    months: form.months,
  })
  if (res.bizCode === 1 && res.data) {
    showRechargeModel.value = false
    getData()
  }

  isSubmit.value = false
}

const handleRecharge = (scope: any) => {
  editId.value = scope.row.id
  form.mallAccounts = scope.row.accountDetails.map((item: any) => {
    return {
      mallId: item.mallId,
      mallName: item.mallName,
      remainderBaseAccount: item.remainderBaseAccount,
      remainderExternalAccount: item.remainderExternalAccount,
      baseAccount: 0,
      externalAccount: 0,
    }
  })
  form.months = ''
  showRechargeModel.value = true
}

// 编辑
const handleEdit = (scope: any) => {
  use_Router.push({
    path: '/a/wecom/account/config',
    query: {
      id: scope.row.id,
    },
  })
}
const getData = async () => {
  const res: any = await getConfigList({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      const result = res.data.data || []
      result.forEach((item: any) => {
        item.mallNameGroup = item.accountDetails
          .map((item: any) => item.mallName)
          .filter((item: any) => item != '')
          .join('；')
      })
      Object.assign(tableData, {
        data: result,
        totalCount: res.data.totalCount,
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        title: `[${item.id}]${item.name}`,
      }
    })
    Object.assign(optionsMall, data)
  }
}

// 获取集团数据
const getGroupData = async () => {
  const res: any = await getGroupBriListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsGroup, data)
  }
}

const handleSecret = (id: any) => {
  showSecret.value = true
  configId.value = id
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const gotoAddWx = () => {
  use_Router.push({
    path: '/a/wecom/account/config',
  })
}

const gotoOrderRecord = () => {
  use_Router.push({
    path: '/a/wecom/account/rechargeRecord',
  })
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

onMounted(() => {
  getGroupData()
  getMallData()
  getData()
})
</script>

<style lang="scss" scoped></style>
