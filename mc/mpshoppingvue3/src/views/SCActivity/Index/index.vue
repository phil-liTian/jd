<template>
  <el-card class="cardStyle">
    <h3>补差</h3>
    <el-divider />
    <el-alert
      v-if="!isOpenRebate"
      title="合单分账配置未开启，新增和编辑补差活动功能已禁用，请先在商户板块配置中开启分账功能"
      type="warning"
      show-icon
      :closable="false"
      style="margin-bottom: 16px"
    />
    <el-form ref="formRef" :model="formData" label-width="140px">
      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="补差活动有效期" prop="activityDateRange">
            <el-date-picker
              v-model="activityDateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD"
              clearable
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="SCOnlineStatus">
            <el-select v-model="formData.SCOnlineStatus" placeholder="全部" clearable>
              <el-option label="全部" value="" />
              <el-option label="已上线" value="1" />
              <el-option label="已下线" value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="checkPermission('SCActivityEdit')" type="primary" icon="Plus" :disabled="!isOpenRebate" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-tabs v-model="activeTab" @tab-change="handleTabChange">
          <el-tab-pane label="优惠券" name="1" />
          <el-tab-pane label="满减满折" name="3" />
          <el-tab-pane label="秒杀" name="2" />
          <el-tab-pane label="拼团" name="4" />
          <el-tab-pane label="勋章" name="5" />
          <el-tab-pane label="积分抵现" name="6" />
          <el-tab-pane label="会员权益" name="7" />
        </el-tabs>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%" v-loading="tableData.listLoading">
          <!-- 优惠券列 (RefType=1) -->
          <template v-if="activeTab === '1'">
            <el-table-column prop="SCDiscountCouponModel.CouponName" label="券名称" width="240" />
            <el-table-column prop="SCDiscountCouponModel.CouponCode" label="券编号" width="200" />
            <el-table-column label="券类型" width="180">
              <template #default="{ row }">
                {{ getCouponTypeName(row.SCDiscountCouponModel?.CouponType) }}
              </template>
            </el-table-column>
          </template>
          <!-- 满减满折列 (RefType=3) -->
          <template v-if="activeTab === '3'">
            <el-table-column prop="SCMoneyOffModel.Name" label="满减满折活动名称" width="240" />
            <el-table-column label="满减满折活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCMoneyOffModel?.BeginTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCMoneyOffModel?.EndTime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 秒杀列 (RefType=2) -->
          <template v-if="activeTab === '2'">
            <el-table-column prop="SCSecKillModel.Name" label="秒杀活动名称" width="200" />
            <el-table-column label="秒杀活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCSecKillModel?.BeginTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCSecKillModel?.EndTime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 拼团列 (RefType=4) -->
          <template v-if="activeTab === '4'">
            <el-table-column prop="SCGroupModel.Name" label="拼团活动名称" width="240" />
            <el-table-column label="拼团活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCGroupModel?.STime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCGroupModel?.ETime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 勋章列 (RefType=5) -->
          <template v-if="activeTab === '5'">
            <el-table-column prop="SCMedalModel.Name" label="活动名称" width="240" />
            <el-table-column label="活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCMedalModel?.BeginTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCMedalModel?.EndTime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 积分抵现列 (RefType=6) -->
          <template v-if="activeTab === '6'">
            <el-table-column prop="SCPointsCashModel.Name" label="积分抵现活动名称" width="240" />
            <el-table-column label="积分抵现活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCPointsCashModel?.StartTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCPointsCashModel?.EndTime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 会员权益列 (RefType=7) -->
          <template v-if="activeTab === '7'">
            <el-table-column prop="SCMedalModel.Name" label="活动名称" width="240" />
            <el-table-column label="活动有效期" width="340">
              <template #default="{ row }">
                {{ dayjs(row.SCMedalModel?.BeginTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.SCMedalModel?.EndTime).format('YYYY-MM-DD HH:mm:ss') }}
              </template>
            </el-table-column>
          </template>
          <!-- 公共列 -->
          <el-table-column label="补差活动有效期" width="340">
            <template #default="{ row }">
              {{ dayjs(row.ActivityStartTime).format('YYYY-MM-DD HH:mm:ss') }} 至 {{ dayjs(row.ActivityEndTime).format('YYYY-MM-DD HH:mm:ss') }}
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100">
            <template #default="{ row }">
              {{ row.IsOnline ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="260" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin: 12px 0;">
                <el-button v-if="row.IsOnline" plain size="small" type="primary" icon="View" @click="handleDetail(row.ID)">
                  查看
                </el-button>
                <el-button v-if="checkPermission('SCActivityEdit') && row.IsOnline" plain size="small" type="warning" icon="Bottom" @click="handleOffline(row.ID)">
                  下线
                </el-button>
                <el-button v-if="checkPermission('SCActivityEdit') && !row.IsOnline" plain size="small" type="primary" icon="Edit" @click="handleEdit(row.ID)">
                  编辑
                </el-button>
                <el-button v-if="checkPermission('SCActivityEdit') && !row.IsOnline" plain size="small" type="success" icon="Top" @click="handleOnline(row.ID)">
                  上线
                </el-button>
                <el-button v-if="checkPermission('SCActivityEdit') && !row.IsOnline" plain size="small" type="danger" icon="Delete" @click="handleDelete(row.ID)">
                  删除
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
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import type { FormInstance } from 'element-plus'
import {
  SCActivityGetListAPI,
  SCActivityExportAPI,
  SCActivityOnlineAPI,
  SCActivityOfflineAPI,
  SCActivityDeleteAPI,
} from '../api'
import type { SCActivityItem } from '../etypes'

const router = useRouter()
const formRef = ref<FormInstance>()

// 合单分账配置是否开启
const isOpenRebate = computed(() => {
  const mallConfig = store.getters.mallConfig
  if (!mallConfig) return true // 未加载时默认允许
  return mallConfig.IsOpenRebate !== false
})

const formData = reactive({
  MallID: store.getters.mallId,
  SCOnlineStatus: '',
  RefTypeTable: 1,
  PageIndex: 1,
  PageSize: 10,
})

const activityDateRange = ref<[string, string] | null>(null)
const activeTab = ref('1')

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: false,
})

// 券类型映射
const getCouponTypeName = (type: number) => {
  const map: Record<number, string> = {
    1: '代金券', 2: '折扣券', 3: '兑换券', 4: '优惠券', 5: '停车券', 7: '入场券',
  }
  return map[type] || ''
}

// 获取列表
const getList = async () => {
  tableData.value.listLoading = true
  try {
    const params: any = {
      MallID: store.getters.mallId,
      SCOnlineStatus: formData.SCOnlineStatus,
      RefTypeTable: Number(activeTab.value),
      RefType: Number(activeTab.value),
      PageIndex: tableData.value.pageIndex,
      PageSize: tableData.value.pageSize,
      ActivityStartDate: '',
      ActivityEndDate: '',
    }
    if (activityDateRange.value && activityDateRange.value.length === 2) {
      params.ActivityStartDate = activityDateRange.value[0]
      params.ActivityEndDate = activityDateRange.value[1]
    }
    if (params.SCOnlineStatus === '1') {
      params.IsOnline = true
    } else if (params.SCOnlineStatus === '2') {
      params.IsOnline = false
    }

    const res: any = await SCActivityGetListAPI(params)
    if (res?.Code === 1) {
      tableData.value.data = res.Data || []
      tableData.value.totalCount = res.Count || 0
    } else {
      ElMessage.error(res?.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 查询
const handleSearch = () => {
  tableData.value.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formData.SCOnlineStatus = ''
  activityDateRange.value = null
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 标签切换
const handleTabChange = () => {
  tableData.value.pageIndex = 1
  getList()
}

// 新增
const handleAdd = () => {
  router.push({
    name: 'SCActivity-Edit',
    query: { mallID: store.getters.mallId },
  })
}

// 编辑
const handleEdit = (id: number) => {
  router.push({
    name: 'SCActivity-Edit',
    query: { id, mallID: store.getters.mallId },
  })
}

// 查看
const handleDetail = (id: number) => {
  router.push({
    name: 'SCActivity-Edit',
    query: { id, mallID: store.getters.mallId, readOnly: 'true' },
  })
}

// 上线
const handleOnline = async (id: number) => {
  try {
    await ElMessageBox.confirm('确定需上线补差活动？', '提示', { type: 'warning' })
    tableData.value.listLoading = true
    const res: any = await SCActivityOnlineAPI({ MallID: store.getters.mallId, ID: id })
    if (res?.Code === 1) {
      ElMessage.success('上线成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '上线失败')
    }
  } catch (error) {
    if (error !== 'cancel') ElMessage.error('操作失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 下线
const handleOffline = async (id: number) => {
  try {
    await ElMessageBox.confirm('确定需下线补差活动？下线后商户将无法享受补差优惠', '提示', { type: 'warning' })
    tableData.value.listLoading = true
    const res: any = await SCActivityOfflineAPI({ MallID: store.getters.mallId, ID: id })
    if (res?.Code === 1) {
      ElMessage.success('下线成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '下线失败')
    }
  } catch (error) {
    if (error !== 'cancel') ElMessage.error('操作失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 删除
const handleDelete = async (id: number) => {
  try {
    await ElMessageBox.confirm('确定需删除补差活动？删除后商户将无法享受补差优惠', '提示', { type: 'warning' })
    tableData.value.listLoading = true
    const res: any = await SCActivityDeleteAPI({ MallID: store.getters.mallId, ID: id })
    if (res?.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') ElMessage.error('操作失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 导出
const handleExport = async () => {
    tableData.value.listLoading = true
    const params: any = {
      MallID: store.getters.mallId,
      SCOnlineStatus: formData.SCOnlineStatus,
      RefTypeTable: Number(activeTab.value),
      RefType: Number(activeTab.value),
      PageIndex: 1,
      PageSize: 1,
      ActivityStartDate: '',
      ActivityEndDate: '',
    }
    if (activityDateRange.value && activityDateRange.value.length === 2) {
      params.ActivityStartDate = activityDateRange.value[0]
      params.ActivityEndDate = activityDateRange.value[1]
    }
    if (params.SCOnlineStatus === '1') {
      params.IsOnline = true
    } else if (params.SCOnlineStatus === '2') {
      params.IsOnline = false
    }
  const res: any = await SCActivityExportAPI(params)
    if (res?.Code === 1)
  handlerExportCommon(res)

}

// 分页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}

onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss"></style>