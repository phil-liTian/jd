<template>
  <el-card>
    <h3>下载中心</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="任务类型">
            <el-select v-model="formData.DownLoadType" placeholder="全部" filterable clearable>
              <el-option v-for="item in downLoadTypeOptions" :key="item.value" :label="item.label"
                :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导出时间">
            <el-date-picker v-model="dateRange" type="daterange" range-separator="-" start-placeholder="开始时间"
              end-placeholder="结束时间" format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 100%"
              @change="handleDateRangeChange" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导出状态">
            <el-select v-model="formData.DownLoadStatus" placeholder="全部" filterable clearable>
              <el-option v-for="item in downLoadStatusOptions" :key="item.value" :label="item.label"
                :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain :icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
          <el-table-column prop="DownLoadType" label="导出任务类型" align="center" min-width="140">
            <template #default="{ row }">
              {{ getDownLoadTypeText(row.DownLoadType) }}
            </template>
          </el-table-column>
          <el-table-column prop="DownLoadStatus" label="导出状态" align="center" min-width="110">
            <template #default="{ row }">
              {{ getDownLoadStatusText(row.DownLoadStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="耗时/秒" align="center" min-width="110">
            <template #default="{ row }">
              {{ getCostTime(row) }}
            </template>
          </el-table-column>
          <el-table-column prop="MallName" label="商场名称" align="center" min-width="180" />
          <el-table-column prop="ShopName" label="商户名称" align="center" min-width="150" />
          <el-table-column prop="Desc" label="描述" align="center" min-width="400" />
          <el-table-column prop="UID" label="导出人ID" align="center" width="100" />
          <el-table-column prop="UName" label="导出人姓名" align="center" width="120" />
          <el-table-column prop="ExportInTime" label="导出时间" align="center" min-width="160">
            <template #default="{ row }">
              <span v-if="row.DownLoadStatus === 3">{{ formatTime(row.ExportInTime) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" align="center" width="100" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button v-if="canDownload(row)" plain size="small" type="primary" :icon="Download"
                  @click="handleDownload(row)"> 下载 </el-button>
                <span v-else>--</span>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="currentPage" v-model:page-size="pageSize" :total="total"
          :page-sizes="[20, 50, 100]" layout="total, sizes, prev, pager, next, jumper" @size-change="getDownLoadList"
          @current-change="getDownLoadList" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import axios from 'axios'
import { ElMessage } from 'element-plus'
import { Search, Refresh, RefreshLeft, Download } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { DownLoadCenterListViewAPI, DownLoadCenterDownLoadFileAPI } from './api'
import type { DownLoadModel, SearchForm, PaginationParams } from './etypes'
import store from '@/store'

const route = useRoute()
defineOptions({ name: 'DownLoadCenterIndex' })

const ispcl = ref(route.query.ispcl === '1')
const formRef = ref()
const loading = ref(false)
const tableData = ref<DownLoadModel[]>([])
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(20)
const dateRange = ref<string[]>([])

const formData = reactive<SearchForm>({
  DownLoadType: 0,
  CreateTimeBegin: '',
  CreateTimeEnd: '',
  DownLoadStatus: 0,
  MallID: store.getters.mallId,
  ShopID: ispcl.value ? 7777777 : store.getters.shopId || '',
  GroupID: store.getters.groupId,
})

const handleDateRangeChange = (value: string[]) => {
  if (value && value.length === 2) {
    formData.CreateTimeBegin = value[0]
    formData.CreateTimeEnd = value[1]
  } else {
    formData.CreateTimeBegin = ''
    formData.CreateTimeEnd = ''
  }
}

const downLoadTypeOptions = [
  { label: '全部', value: 0 },
  { label: '订单列表', value: 1 },
  { label: '对账单', value: 2 },
  { label: '退单列表', value: 3 },
  { label: '集团订单列表', value: 4 },
  { label: '集团退单列表', value: 5 },
  { label: '商户列表', value: 6 },
  { label: '拼团订单导出', value: 7 },
  { label: '提货券列表', value: 10 },
  { label: '分销订单导出', value: 21 },
  { label: '分销员导出', value: 22 },
  { label: '分销用户导出', value: 23 },
  { label: '订单统计导出', value: 30 },
  { label: '流水单导出', value: 31 },
  { label: '商品列表', value: 40 },
  { label: '订单交易趋势导出', value: 50 },
  { label: '营销活动[优惠券]', value: 60 },
  { label: '营销活动[秒杀]', value: 70 },
  { label: '营销活动[满减]', value: 80 },
  { label: '营销活动[补差]', value: 90 },
  { label: '营销活动[团购]', value: 100 },
  { label: '营销活动[分销]', value: 110 },
  { label: '营销活动[勋章]', value: 120 },
  { label: '营销活动[会员权益]', value: 121 },
  { label: '营销活动[积分抵现]', value: 130 },
  { label: '店铺管理权限', value: 140 },
  { label: '邀请好友开卡记录', value: 150 },
  { label: '定制单', value: 160 },
  { label: '寄存单', value: 161 },
  { label: '定制单发货', value: 162 },
  { label: '批量下单', value: 163 },
  { label: '批量下单导入记录', value: 165 },
  { label: '三五好友酒局记录', value: 220 },
  { label: '敬酒送祝福记录', value: 221 },
  { label: '品鉴会酒局申请记录', value: 222 },
  { label: '品鉴会活动', value: 223 },
  { label: '品鉴会申请表', value: 224 },
  { label: '送酒拉新活动', value: 225 },
  { label: '西瓜券导出', value: 300 },
  { label: '抖音券明细导出', value: 310 },
]

const downLoadStatusOptions = [
  { label: '全部', value: 0 },
  { label: '排队中', value: 1 },
  { label: '导出中', value: 2 },
  { label: '导出成功', value: 3 },
  { label: '导出失败', value: 4 },
  { label: '已失效', value: 5 },
]

const getDownLoadList = async () => {
  loading.value = true
  try {
    const params: PaginationParams & SearchForm = {
      PageIndex: currentPage.value,
      PageSize: pageSize.value,
      ...formData,
    }
    const res: any = await DownLoadCenterListViewAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data.DownLoads || []
      total.value = res.Data.Count
    } else {
      ElMessage.error(res.Message || '获取下载列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取下载列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  currentPage.value = 1
  getDownLoadList()
}

const handleReset = () => {
  Object.assign(formData, {
    DownLoadType: 0,
    CreateTimeBegin: '',
    CreateTimeEnd: '',
    DownLoadStatus: 0,
    MallID: store.getters.mallId,
    ShopID: undefined,
    GroupID: store.getters.groupId,
  })
  currentPage.value = 1
  getDownLoadList()
}

const handleRefresh = () => {
  getDownLoadList()
}

const handleDownload = async (row: DownLoadModel) => {
  if (row.DownLoadStatus !== 3) return

  const daysDiff = dayjs().diff(dayjs(row.ExportEndTime), 'day')
  if (daysDiff > 7) {
    ElMessage.warning('抱歉，超出文件下载时效（7天）')
    return
  }
  // const res: any = await DownLoadCenterDownLoadFileAPI({ id: row.ID })
  window.open(`${config.local}/api/shopping/DownLoad/GetDownLoad?id=${row.ID}`)
}

const getDownLoadTypeText = (type: number): string => {
  return downLoadTypeOptions.find((opt) => opt.value === type)?.label || ''
}

const getDownLoadStatusText = (status: number): string => {
  return downLoadStatusOptions.find((opt) => opt.value === status)?.label || ''
}

const getCostTime = (row: DownLoadModel): string => {
  if ([3, 4].includes(row.DownLoadStatus)) {
    if (row.ExportEndTime && row.ExportInTime) {
      row.CostTime = dayjs(row.ExportEndTime).diff(dayjs(row.ExportInTime), 'second')
    }
    return `${row.CostTime} 秒`
  }
  return ''
}

const formatTime = (time: string): string => {
  return time ? dayjs(time).format('YYYY-MM-DD HH:mm:ss') : ''
}

const canDownload = (row: DownLoadModel): boolean => {
  if (row.DownLoadStatus !== 3) return false
  const daysDiff = dayjs().diff(dayjs(row.ExportEndTime), 'day')
  return daysDiff > 7 || !isNullOrEmpty(row.DownloadUrl)
}

onMounted(() => {
  getDownLoadList()
})
</script>

<style scoped lang="scss">
.download-center-container {
  padding: 20px;

  .search-card {
    margin-bottom: 20px;

    .button-row {
      display: flex;
      justify-content: center;
      gap: 10px;
      margin-top: 10px;
    }
  }

  .table-card {
    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;

      .button-group {
        display: flex;
        gap: 10px;
      }
    }
  }

  .date-separator {
    margin: 0 10px;
    color: #606266;
  }
}
</style>
