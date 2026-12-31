<template>
  <el-card  >
    <h3>秒杀列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称" prop="name">
            <el-input v-model="formData.name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动时间" prop="activityDate">
            <el-date-picker v-model="formData.activityDate" type="date" placeholder="开始时间" format="YYYY-MM-DD"
              value-format="YYYY-MM-DD" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button v-if="hasEditPermission" type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button v-if="hasEditPermission" type="primary" icon="Setting" @click="handleSetting">配置</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <!-- 标签页 -->
        <el-tabs v-model="activeTab" @tab-change="handleTabChange">
          <el-tab-pane label="普通秒杀" name="2" />
          <el-tab-pane label="限时秒杀" name="1" />
          <el-tab-pane v-if="seckillSetting?.OpenShopSetting" label="商户普通秒杀" name="3" />
        </el-tabs>

        <!-- 数据表格 -->
        <el-table v-loading="loading" :data="tableData.data" border stripe style="width: 100%; margin-top: 10px">
          <el-table-column label="活动有效期" min-width="350">
            <template #default="{ row }">
              <template v-if="row.ActivityType === 1">
                {{ formatDate(row.ActivityDate) }} {{ getPeriodText(row.Period) }}
              </template>
              <template v-else-if="row.ActivityType === 2">
                {{ formatDateTime(row.BeginTime) }} 至 {{ formatDateTime(row.EndTime) }}
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="Name" label="活动名称" min-width="150" />
          <el-table-column v-if="formData.classify === 2" prop="ShopName" label="所属商户" width="120" />
          <el-table-column prop="Rank" label="排序权重" width="100">
            <template #default="{ row }">
              <el-link type="primary" @click="handleUpdateRank(row)">{{ row.Rank }}</el-link>
            </template>
          </el-table-column>
          <el-table-column label="订单实付秒杀金额（元）" width="160">
            <template #default="{ row }">
              <el-tooltip :content="'秒杀活动带来的总付款金额(包含退款)'" placement="top">
                <span>{{ row.TotalSeckillPrice?.toFixed(2) || '0.00' }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="付款订单数" width="120">
            <template #default="{ row }">
              <el-tooltip :content="'参加秒杀成功付款的订单数量'" placement="top">
                <span>{{ row.PayedOrderCount || 0 }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="120">
            <template #default="{ row }">
              <template v-if="formData.classify === 2">
                <!-- 商户秒杀 -->
                <el-tag v-if="row.IsOnline" type="success">已上线</el-tag>
                <el-tag v-else-if="row.AuditStatus === 1" type="warning">上线待审核</el-tag>
                <el-tag v-else-if="row.AuditStatus === 3" type="danger">审核驳回</el-tag>
                <el-tag v-else type="info">已下线</el-tag>
              </template>
              <template v-else>
                <!-- 商场秒杀 -->
                <el-tag :type="row.IsOnline ? 'success' : 'info'">
                  {{ row.IsOnline ? '已上线' : '已下线' }}
                </el-tag>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="320" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="padding: 10px">
                <!-- 商场秒杀操作 -->
                <template v-if="formData.classify === 1">
                  <template v-if="row.IsOnline">
                    <el-button type="primary" plain size="small" :icon="View" @click="handleView(row)">查看</el-button>
                    <el-button v-if="hasEditPermission" type="warning" plain size="small" icon="Bottom"
                      @click="handleOffline(row)">下线</el-button>
                  </template>
                  <template v-else>
                    <el-button v-if="hasEditPermission" type="primary" plain size="small" :icon="Edit"
                      @click="handleEdit(row)">编辑</el-button>
                    <el-button v-if="hasEditPermission" type="success" plain size="small" icon="Top"
                      @click="handleOnline(row)">上线</el-button>
                    <el-button v-if="hasEditPermission" type="danger" plain size="small" :icon="Delete"
                      @click="handleDelete(row)">删除</el-button>
                  </template>
                </template>
                <!-- 商户秒杀操作 -->
                <template v-else>
                  <template v-if="row.AuditStatus === 1">
                    <!-- 上线待审核 -->
                    <el-button plain size="small" type="success" icon="CircleCheck" @click="handleApprove(row)">审核通过</el-button>
                    <el-button plain size="small" type="danger" icon="CircleClose" @click="handleRejectShow(row)">审核驳回</el-button>
                  </template>
                  <template v-if="row.AuditStatus === 99">
                    <!-- 审核驳回(Reject=99) -->
                    <el-button plain type="primary" size="small" @click="handleRejectShow(row)">驳回理由</el-button>
                  </template>
                  <!-- 商户秒杀只有查看，没有编辑 -->
                  <el-button plain size="small" type="primary" :icon="View" @click="handleView(row)">查看</el-button>
                </template>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="tableData.pageIndex" v-model:page-size="tableData.pageSize"
          :total="tableData.totalCount" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handleCurrentChange"
          style="margin-top: 20px; justify-content: flex-end" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 修改排序权重对话框 -->
  <RankDialog v-model:visible="rankDialogVisible" :rank="currentRank" :id="currentId" @confirm="handleRankConfirm" />

  <!-- 配置对话框 -->
  <SettingDialog v-model:visible="settingDialogVisible" :setting="settingForm" :seckill-list-link="seckillListLink"
    :has-shop-seckill-permission="hasShopSeckillPermission" @confirm="handleSettingConfirm" />

  <!-- 驳回对话框 -->
  <RejectDialog v-model:visible="rejectDialogVisible" :id="currentId" :existing-reason="currentRejectReason" @confirm="handleRejectConfirm" />
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  Search, RefreshLeft, Refresh, Plus, Setting, Download,
  View, Edit, Delete
} from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import RankDialog from './components/RankDialog.vue'
import SettingDialog from './components/SettingDialog.vue'
import RejectDialog from './components/RejectDialog.vue'
import * as Api from './api'
import type { Seckill, SeckillSetting, SearchForm, Pagination } from './etypes'

defineOptions({
  name: 'SeckillList'
})

const router = useRouter()

// 权限检查
const hasEditPermission = computed(() => checkPermission('SeckillEdit'))
const hasShopSeckillPermission = computed(() => checkPermission('ShopSeckill'))

// 表单引用
const formRef = ref()

// 搜索表单
const formData = ref<SearchForm>({
  name: '',
  activityDate: '',
  activityType: 2,
  classify: 1,// 1 商场 2 商户
  pageIndex: 1,
  pageSize: 10,
  mallID: store.getters.mallId
})

// 表格数据
const loading = ref(false)
const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true
})

// 标签页
const activeTab = ref('2')

// 秒杀配置
const seckillSetting = ref<SeckillSetting | null>(null)
const seckillListLink = ref('')

// 排序权重对话框
const rankDialogVisible = ref(false)
const currentRank = ref(0)
const currentId = ref(0)
const currentShopId = ref(0)

// 配置对话框
const settingDialogVisible = ref(false)
const settingForm = ref<SeckillSetting>({
  id: 0,
  isDisplayIndex: false,
  openShopSetting: false,
  openAudit: false,
  openMallAudit: false
})

// 驳回对话框
const rejectDialogVisible = ref(false)
const currentRejectReason = ref('')

// 查询数据
const getList = async () => {
  loading.value = true
  tableData.value.listLoading = true
  try {
    const params: any = {
      ...formData.value,
      activityType: Number(activeTab.value) === 3 ? 2 : Number(activeTab.value),
      classify: Number(activeTab.value) === 3 ? 2 : 1,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize
    }

    const res: any = await Api.SeckillGetListAPI(params)
    if (res.Code === 1) {
      tableData.value.data = res.Data || []
      tableData.value.totalCount = res.Data2 || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
    tableData.value.listLoading = false
  }
}

// 获取秒杀配置
const fetchSeckillSetting = async () => {
  try {
    const res: any = await Api.SeckillGetSeckillSettingAPI({ mallID: store.getters.mallId })
    if (res.Code === 1) {
      seckillSetting.value = res.Data
      settingForm.value = {
        id: res.Data.ID,
        isDisplayIndex: res.Data.IsDisplayIndex,
        openShopSetting: res.Data.OpenShopSetting,
        openAudit: res.Data.OpenAudit,
        openMallAudit: res.Data.OpenMallAudit ?? false
      }
    }
  } catch (error) {
    //console.error('获取秒杀配置失败', error)
  }
}

// 搜索
const handleSearch = () => {
  tableData.value.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  tableData.value.pageIndex = 1
  getList()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 标签页切换
const handleTabChange = () => {
  tableData.value.pageIndex = 1
  formData.value.classify = 1
  if(activeTab.value === '3') {
    // formData.value.activityType === '2'
    formData.value.classify = 2
  }
  getList()
}

// 新增
const handleAdd = () => {
  router.push({
    name:'Seckill-Edit',
    query: {
      mallId: store.getters.mallId,
      id: ''
    }
  })
}

// 编辑
const handleEdit = (row: Seckill) => {
  router.push({name:`Seckill-Edit`,
    query: {
      mallId: store.getters.mallId,
      id: row.ID,
      shopId: row.ShopID || 0
    }
  })
}

// 查看
const handleView = (row: Seckill) => {
  router.push(
    {
      name:'Seckill-Edit',
      query: {
        mallId: store.getters.mallId,
        id: row.ID,
        shopId: row.ShopID || 0,
        readOnly: 'true'
    }
  })
}

// 删除
const handleDelete = (row: Seckill) => {
  const confirmMessage = (row.PayedOrderCount || 0) > 0 ? '该活动存在订单，确定删除？' : '确定要删除该活动吗？'
  ElMessageBox.confirm(confirmMessage, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await Api.SeckillDeleteAPI({
        mallId: store.getters.mallId,
        id: row.ID
      })
      if (res.Code === 1) {
        ElMessage.success('删除成功')
        getList()
      } else {
        ElMessage.error(res.Message || '删除失败')
      }
    } catch (error) {
      ElMessage.error('删除失败')
    }
  }).catch(() => { })
}

// 上线
const handleOnline = (row: Seckill) => {
  ElMessageBox.confirm('确定上线？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await Api.SeckillOnlineAPI({
        mallId: store.getters.mallId,
        id: row.ID
      })
      if (res.Code === 1) {
        ElMessage.success('上线成功')
        getList()
      } else {
        ElMessage.error(res.Message || '上线失败')
      }
    } catch (error) {
      ElMessage.error('上线失败')
    }
  }).catch(() => { })
}

// 下线
const handleOffline = (row: Seckill) => {
  ElMessageBox.confirm('确定下线？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await Api.SeckillOfflineAPI({
        mallId: store.getters.mallId,
        id: row.ID
      })
      if (res.Code === 1) {
        ElMessage.success('下线成功')
        getList()
      } else {
        ElMessage.error(res.Message || '下线失败')
      }
    } catch (error) {
      ElMessage.error('下线失败')
    }
  }).catch(() => { })
}

// 审核通过
const handleApprove = (row: Seckill) => {
  ElMessageBox.confirm('确定审核通过？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await Api.SeckillAuditApproveAPI({
        mallId: store.getters.mallId,
        seckillId: row.ID,
        shopId: row.ShopID || 0
      })
      if (res.Code === 1) {
        ElMessage.success('操作成功')
        getList()
      } else {
        ElMessage.error(res.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
    }
  }).catch(() => { })
}

// 显示驳回对话框
const handleRejectShow = (row: any) => {
  currentId.value = row.ID
  currentShopId.value = row.ShopID || 0
  // AuditStatus=99(驳回)：查看模式，回填已有驳回理由；其他状态：新驳回，清空
  currentRejectReason.value = row.AuditStatus === 99 ? (row.RejectReason || '') : ''
  rejectDialogVisible.value = true
}

// 导出
const handleExport = async () => {
  const params: any = {
    ...formData.value,
    activityType: Number(activeTab.value) === 3 ? 2 : Number(activeTab.value),
    classify: Number(activeTab.value) === 3 ? 2 : 1,
    pageIndex: 1,
    pageSize: 1
  }
  const res: any = await Api.SeckillExportAPI(params)
  let tipsObj: { type: string; text: string } = { type: 'success', text: '' }
  if (res?.Code === 1)
  handlerExportCommon(res)

}

// 配置
const handleSetting = () => {
  settingDialogVisible.value = true
}

// 保存配置
const handleSettingConfirm = async (data: SeckillSetting) => {
  try {
    // 将 camelCase 转为后端期望的 PascalCase
    const postData = {
      ID: data.id,
      IsDisplayIndex: data.isDisplayIndex,
      OpenShopSetting: data.openShopSetting,
      OpenAudit: data.openAudit,
      OpenMallAudit: data.openMallAudit,
      MallID: store.getters.mallId
    }
    const res: any = await Api.SeckillSaveSeckillSettingAPI(postData as any)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      fetchSeckillSetting()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 显示修改排序权重对话框
const handleUpdateRank = (row: Seckill) => {
  currentId.value = row.ID
  currentRank.value = row.Rank
  rankDialogVisible.value = true
}

// 修改排序权重
const handleRankConfirm = async (data: { id: number; rank: number }) => {
  try {
    const res: any = await Api.SeckillUpdateRankAPI({
      mallId: store.getters.mallId,
      id: data.id,
      rank: data.rank
    })
    if (res.Code === 1) {
      ElMessage.success('修改成功')
      getList()
    } else {
      ElMessage.error(res.Message || '修改失败')
    }
  } catch (error) {
    ElMessage.error('修改失败')
  }
}

// 驳回
const handleRejectConfirm = async (data: { id: number; rejectReason: string }) => {
  try {
    const res: any = await Api.SeckillAuditRejectAPI({
      mallId: store.getters.mallId,
      seckillId: data.id,
      shopId: currentShopId.value,
      rejectReason: data.rejectReason
    })
    if (res.Code === 1) {
      ElMessage.success('驳回成功')
      getList()
    } else {
      ElMessage.error(res.Message || '驳回失败')
    }
  } catch (error) {
    ElMessage.error('驳回失败')
  }
}

// 分页
const handleSizeChange = (val: number) => {
  tableData.value.pageSize = val
  getList()
}

const handleCurrentChange = (val: number) => {
  tableData.value.pageIndex = val
  getList()
}

// 格式化时间
const formatDateTime = (date: string) => {
  return date ? dayjs(date).format('YYYY-MM-DD HH:mm:ss') : ''
}

const formatDate = (date: string) => {
  return date ? dayjs(date).format('YYYY-MM-DD') : ''
}



// 时段文本
const getPeriodText = (period: number) => {
  const map: Record<number, string> = {
    '-1': '请选择',
    '1': '00:00-02:00',
    '2': '02:00-04:00',
    '3': '04:00-06:00',
    '4': '06:00-08:00',
    '5': '08:00-10:00',
    '6': '10:00-12:00',
    '7': '12:00-14:00',
    '8': '14:00-16:00',
    '9': '16:00-18:00',
    '10': '18:00-20:00',
    '11': '20:00-22:00',
    '12': '22:00-24:00'
  }
  return map[period] || ''
}

// 初始化
onMounted(() => {
  fetchSeckillSetting()
   getList()
  // 获取秒杀列表链接地址
  seckillListLink.value = `${config.mdomain}/v/shopping/seckill/grouplist?mid=${store.getters.mallId}`
})
</script>

<style scoped lang="scss"></style>