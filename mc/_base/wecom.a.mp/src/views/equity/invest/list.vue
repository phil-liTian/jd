<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="投放任务名称：" prop="jobName">
                <el-input class="wd-320" v-model.trim="searchForm.jobName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="权益类型：" prop="equityType">
                <el-select v-model="searchForm.equityType" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsEquityType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="投放对象类型：" prop="investmentIdentityType">
                <el-select
                  v-model="searchForm.investmentIdentityType"
                  class="wd-320"
                  style="max-width: 100%"
                  placeholder="请选择"
                  clearable
                  @change="handleInvestmentIdentityTypeChange"
                >
                  <el-option v-for="(item, index) in optionsInvestmentIdentityType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8" v-if="searchForm.investmentIdentityType === 1">
              <el-form-item label="投放对象：" prop="corpUserIds">
                <el-select v-model="searchForm.corpUserIds" class="wd-320" style="max-width: 100%" clearable multiple filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsUser" :key="item.qywxUserId" :value="item.qywxUserId" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="searchForm.investmentIdentityType === 2">
              <el-form-item label="投放对象：" prop="chatIds">
                <el-select v-model="searchForm.chatIds" class="wd-320" style="max-width: 100%" clearable multiple filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsGroup" :key="item.id" :value="item.id" :label="item.name"></el-option>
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
        <el-button v-if="checkPermission(qyPermisstion.EquityInvestmentJobEdit)" plain type="primary" @click="handleEdit('')">新增投放</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe>
          <el-table-column label="编号" width="140" prop="id"></el-table-column>
          <el-table-column label="投放任务名称" width="180" prop="name"> </el-table-column>
          <el-table-column label="权益类型" width="180" prop="">
            <template v-slot="scope">{{ getEquityType(scope.row.equityType) }}</template>
          </el-table-column>
          <el-table-column label="投放对象类型" min-width="180" prop="">
            <template v-slot="scope">{{ getInvestmentIdentityType(scope.row.investmentIdentityType) }}</template>
          </el-table-column>
          <el-table-column label="投放对象" min-width="180" prop="investmentIdentity"> </el-table-column>
          <el-table-column label="权益投放量" min-width="150" prop="investmentNum"> </el-table-column>
          <el-table-column label="权益剩余数量" min-width="150" prop="inventory"> </el-table-column>
          <el-table-column label="权益投放时间" min-width="300" prop="">
            <template v-slot="scope">{{ scope.row.investmentStartTime + ' - ' + scope.row.investmentEndTime }}</template>
          </el-table-column>
          <el-table-column label="创建人" min-width="180" prop="creator"> </el-table-column>
          <el-table-column label="任务状态" min-width="180" prop="">
            <template v-slot="scope">
              {{ getStatus(scope.row.status) }}
            </template>
          </el-table-column>
          <el-table-column label="创建时间" min-width="180" prop="createTime"> </el-table-column>
          <el-table-column fixed="right" label="操作" width="150">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.EquityInvestmentJobEdit)">
                <el-button link type="primary" size="small" @click="handleEdit(scope.row.id)">编辑</el-button>
                <el-button v-if="scope.row.status === 2" link type="primary" size="small" @click="handleStop(scope.row.id)">停止投放</el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import Pagination from '@/components/Pagination/index.vue'
import { getConcatDownListApi, getCorpGroupDownListApi } from '@/api/wecom/community'
import { getEquityInvestmentListApi, stopEquityInvestmentApi } from '@/api/wecom/equity'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)

const optionsGroup: any = reactive([])
const optionsUser: any = reactive([])

const optionsEquityType: any = reactive([
  {
    id: 1,
    name: '券',
  },
  {
    id: 2,
    name: '积分',
  },
  {
    id: 3,
    name: '游戏机会',
  },
])

const optionsInvestmentIdentityType: any = reactive([
  {
    id: 1,
    name: '客户联系人',
  },
  {
    id: 2,
    name: '群',
  },
])

const optionsStatus: any = reactive([
  {
    id: 1,
    name: '未开始 ',
  },
  {
    id: 2,
    name: '进行中',
  },
  {
    id: 3,
    name: '已停止',
  },
  {
    id: 4,
    name: '已结束',
  },
])

const searchForm = reactive({
  mallId: mallID.value,
  jobName: '',
  equityType: '',
  investmentIdentityType: '',
  chatIds: [],
  corpUserIds: [],
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const handleInvestmentIdentityTypeChange = (value: any) => {
  if (value === 1) {
    searchForm.chatIds = []
  } else if (value === 2) {
    searchForm.corpUserIds = []
  }
}

const getData = async () => {
  const res: any = await getEquityInvestmentListApi({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    Object.assign(tableData, {
      data: res.data?.data || [],
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        qywxUserId: item.qywxUserId,
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取客户群下拉列表
const getCorpGroupDownListData = async () => {
  const res: any = await getCorpGroupDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.chatId || '',
        name: item.name,
      }
    })
    Object.assign(optionsGroup, result)
  }
}

const handleStop = async (id: any) => {
  ElMessageBox.alert('是否确认停止投放？', '提示', {
    confirmButtonText: '确定',
    beforeClose: async (action, instance, done) => {
      if (action === 'confirm') {
        instance.confirmButtonLoading = true
        const res: any = await stopEquityInvestmentApi({
          id,
        })
        if (res?.bizCode === 1) {
          ElMessage.success('操作成功')
          submitForm()
          done()
        }
        setTimeout(() => {
          instance.confirmButtonLoading = false
        }, 300)
      } else {
        done()
      }
    },
  }).then((action) => {})
}

const handleEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/equity/invest/detail',
    query: {
      mallID: mallID.value,
      ...obj,
    },
  })
}

const getEquityType = (id: any) => {
  return optionsEquityType.find((item: any) => item.id == id)?.name
}

const getInvestmentIdentityType = (id: any) => {
  return optionsInvestmentIdentityType.find((item: any) => item.id == id)?.name
}

const getStatus = (id: any) => {
  return optionsStatus.find((item: any) => item.id == id)?.name
}

onMounted(() => {
  getData()
  getConcatDownListData()
  getCorpGroupDownListData()
})
</script>

<style></style>
