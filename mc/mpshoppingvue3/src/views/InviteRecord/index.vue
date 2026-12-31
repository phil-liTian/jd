<template>
  <el-card  >
    <h3>邀请好友记录列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="邀请人手机号" prop="inviterMoblie">
            <el-input v-model="formData.inviterMoblie" placeholder="请输入邀请人手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="邀请人ID" prop="inviterID">
            <el-input v-model="formData.inviterID" placeholder="请输入邀请人ID" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="被邀请人手机号" prop="inviteeMoblie">
            <el-input v-model="formData.inviteeMoblie" placeholder="请输入被邀请人手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="被邀请人ID" prop="inviteeID">
            <el-input v-model="formData.inviteeID" placeholder="请输入被邀请人ID" clearable />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="default" icon="Download" @click="handleExport">导出Excel</el-button>
        <el-button type="default" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%">
          <el-table-column prop="UID" label="邀请人ID" width="120" />
          <el-table-column prop="Name" label="昵称" width="120" />
          <el-table-column prop="Moblie" label="手机号" width="130" />
          <el-table-column prop="InviteTime" label="成功邀请时间" width="180">
            <template #default="scope">
              {{ formatTime(scope.row.InviteTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="InviteeUID" label="被邀请人ID" width="120" />
          <el-table-column prop="Invitee" label="被邀请人昵称" width="120" />
          <el-table-column prop="InviteeMoblie" label="被邀请人手机号" width="130" />
          <el-table-column prop="OrderNum" label="被邀请人订单总数（笔）" width="180" />
          <el-table-column prop="TotalAmount" label="被邀请人订单实付总额（元）" width="200" />
          <el-table-column label="操作" width="120" fixed="right">
            <template #default="scope">
              <el-space wrap style="margin:12px 0;">
                <el-button icon="View" plain type="default" size="small" @click="handleViewDetail(scope.row)">
                  查看详情
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 详情弹框 -->
  <DetailDialog v-model:show="detailVisible" :detail-info="currentDetail" :mall-id="formData.mallId" />
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'
import { getInviteList, exportInviteRecord } from './api'
import type { InviteRecordItem } from './etypes'
import DetailDialog from './components/DetailDialog.vue'

const router = useRouter()
const formRef = ref()
const formData = ref({
  mallId: 0,
  inviterMoblie: '',
  inviterID: '',
  inviteeMoblie: '',
  inviteeID: '',
  pageIndex: 1,
  pageSize: 10,
})

let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

const detailVisible = ref(false)
const currentDetail = ref<InviteRecordItem | null>(null)
const handling = ref(false)

const store = useStore()

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 查询
const handleSearch = () => {
  tableData.value.pageIndex = 1
  formData.value.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 查看详情
const handleViewDetail = (row: InviteRecordItem) => {
  currentDetail.value = row
  detailVisible.value = true
}

// 导出
const handleExport = async () => {
  if (handling.value) return
  handling.value = true
  
    const res: any = await exportInviteRecord({
      ...formData.value,
      MallID: formData.value.mallId,
    })
    handlerExportCommon(res)
  
}

// 分页
const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList()
}

// 获取列表
const getList = async () => {
  tableData.value.listLoading = true
  try {
    const res: any = await getInviteList({
      ...formData.value,
      MallID: formData.value.mallId,
    })
    if (res?.Code === 1) {
      tableData.value.data = res.Data?.Data || []
      tableData.value.totalCount = res.Data?.Count || 0
    } else {
      ElMessage.error(res?.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    tableData.value.listLoading = false
  }
}

onMounted(() => {
  formData.value.mallId = store.getters.mallId
  getList()
})
</script>

<style scoped lang="scss"></style>