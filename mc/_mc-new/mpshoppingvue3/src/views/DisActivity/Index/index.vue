<template>
  <el-card>
    <h3>分销活动</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="分销活动名称" prop="Name">
            <el-input v-model="formData.Name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动有效期" prop="StartTime">
            <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm"
              @change="handleDateChange" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="当前状态" prop="LineStatus">
            <el-select v-model="formData.LineStatus" placeholder="请选择状态">
              <el-option label="全部" :value="-1" />
              <el-option label="已上线" :value="1" />
              <el-option label="已下线" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="checkPermission('DistributionActivityEdit')" type="primary" icon="Plus" @click="handleAdd">
          新增
        </el-button>
        <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
        <el-button type="primary" icon="User" @click="handleToDistributer">
          分销员
        </el-button>
        <el-button type="primary" icon="Document" @click="handleToDisOrder">
          分销订单明细
        </el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
        <el-button type="primary" icon="Setting" @click="handleSetting">配置</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%">
          <el-table-column prop="ID" label="分销活动ID" width="120" />
          <el-table-column prop="Name" label="分销活动名称" width="180" />
          <el-table-column prop="DisActivityType" label="分销活动类型" width="120">
            <template #default="scope">
              {{ getDisActivityTypeName(scope.row.DisActivityType) }}
            </template>
          </el-table-column>
          <el-table-column prop="STime" label="活动有效期" width="340">
            <template #default="scope">
              {{ scope.row.STime }} 至 {{ scope.row.ETime }}
            </template>
          </el-table-column>
          <el-table-column prop="ItemsCount" label="活动商品数" width="100" />
          <el-table-column prop="DistributersCount" label="分销员总数" width="100" />
          <el-table-column prop="DisOrderCount" label="参与用户数" width="100" />
          <el-table-column prop="DisOrderCount" label="参与订单数" width="120">
            <template #default="scope">
              <el-link v-if="scope.row.DisOrderCount > 0" type="primary" @click="handleToDisOrderDetail(scope.row.ID)">
                {{ scope.row.DisOrderCount }}
              </el-link>
              <span v-else>0</span>
            </template>
          </el-table-column>
          <el-table-column prop="IsOnLine" label="状态" width="100">
            <template #default="scope">
              {{ scope.row.IsOnLine ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="scope">
              <el-space wrap style="padding: 10px">
                <el-button v-if="scope.row.IsOnLine" icon="View" plain type="primary" size="small"
                  @click="handleView(scope.row.ID)">
                  查看
                </el-button>
                <el-button v-if="scope.row.IsOnLine && checkPermission('DistributionActivityEdit')" icon="Edit" plain
                  type="primary" size="small" @click="handleOffline(scope.row.ID)">
                  下线
                </el-button>
                <el-button v-if="!scope.row.IsOnLine && checkPermission('DistributionActivityEdit')" icon="Edit" plain
                  type="primary" size="small" @click="handleEdit(scope.row.ID)">
                  编辑
                </el-button>
                <el-button v-if="!scope.row.IsOnLine && checkPermission('DistributionActivityEdit')" icon="CircleCheck"
                  plain type="primary" size="small" @click="handleOnline(scope.row.ID)">
                  上线
                </el-button>
                <el-button v-if="!scope.row.IsOnLine && checkPermission('DistributionActivityEdit')" icon="Delete" plain
                  type="danger" size="small" @click="handleDelete(scope.row.ID)">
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

  <!-- 配置弹窗 -->
  <el-dialog v-model="settingDialogVisible" title="分销配置" width="40%" :close-on-click-modal="false">
    <el-form :model="configForm" label-width="180px">
      <el-form-item label="分销员与客户绑定时长">
        <el-radio-group v-model="configForm.BindingType">
          <el-radio :value="1">永久绑定</el-radio>
        </el-radio-group>
        <el-text type="info" style="margin-left: 20px; font-size: 12px">
          （分销员A分享入口给客户（非分销员），客户点开后即可永久绑定，客户购买了商品算分销员A得佣金，且不会被其他分销员抢走）
        </el-text>
      </el-form-item>
      <el-form-item>
        <el-radio-group v-model="configForm.BindingType">
          <el-radio :value="2">不绑定</el-radio>
        </el-radio-group>
        <el-text type="info" style="margin-left: 20px; font-size: 12px">
          （分销员A分享入口给客户（非分销员），客户点开不绑定，但是最终从分销员C入口购买商品，算分销员C的佣金）
        </el-text>
      </el-form-item>
      <el-form-item label="分销员自购得佣金">
        <el-radio-group v-model="configForm.SelfBuyingBrokerage">
          <el-radio :value="true">支持</el-radio>
          <el-radio :value="false">不支持</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="settingDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveConfig">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import {
  getDisConfigAPI,
  getDisListAPI,
  deleteDisActivityAPI,
  onlineDisActivityAPI,
  offlineDisActivityAPI,
  exportDisActivityAPI,
  editDisConfigAPI,
} from './api'
import { DisActivityType, DistributionBindingType } from './etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import dayjs from 'dayjs'

const route = useRoute()
const router = useRouter()
const formRef = ref()
const formData = ref({
  MallID: store.getters.mallId,
  Name: '',
  StartTime: '',
  EndTime: '',
  LineStatus: -1,
  PageIndex: 1,
  PageSize: 10,
})

const dateRange = ref<[string, string] | null>(null)

const configForm = ref({
  ID: 0,
  MallID: store.getters.mallId,
  BindingType: DistributionBindingType.NoBinding,
  SelfBuyingBrokerage: false,
})

let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

let settingDialogVisible = ref(false)
let handling = ref(false)

const getDisActivityTypeName = (type: number) => {
  switch (type) {
    case DisActivityType.MallOrShop:
      return '商家端分销'
    case DisActivityType.Client:
      return '用户端分销'
    default:
      return ''
  }
}

const handleDateChange = (dates: [string, string] | null) => {
  if (dates) {
    formData.value.StartTime = dates[0]
    formData.value.EndTime = dates[1]
  } else {
    formData.value.StartTime = ''
    formData.value.EndTime = ''
  }
}

const handleSearch = () => {
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  dateRange.value = null
  formData.value.StartTime = ''
  formData.value.EndTime = ''
  handleSearch()
}

const doPagination = (e: any) => {
  formData.value.PageIndex = e.page
  formData.value.PageSize = e.limit
  getList()
}

const getList = async () => {
  try {
    const res: any = await getDisListAPI(formData.value)
    if (res?.Code === 1) {
      tableData.value.data = res.Data || []
      tableData.value.totalCount = res?.Data2 || 0
      tableData.value.listLoading = false
    } else {
      ElMessage.error(res?.Message || '查询失败')
    }
  } catch (error) {
    ElMessage.error('查询失败')
  }
}

const handleAdd = () => {
  router.push({
    name: 'DisActivity-Edit',
    query: { mallID: store.getters.mallId },
  })
}

const handleEdit = (id: number) => {
  router.push({
    name: 'DisActivity-Edit',
    query: { mallID: store.getters.mallId, id },
  })
}

const handleView = (id: number) => {
  router.push({
    name: 'DisActivity-Edit',
    query: { mallID: store.getters.mallId, id, readOnly: true },
  })
}

const handleDelete = (id: number) => {
  ElMessageBox.confirm('确定删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      try {
        const res: any = await deleteDisActivityAPI({
          mallId: formData.value.MallID,
          ID: id,
        })
        if (res?.Code === 1) {
          ElMessage.success('删除成功')
          getList()
        } else {
          ElMessage.error(res?.Message || '删除失败')
        }
      } catch (error) {
        ElMessage.error('删除失败')
      }
    })
    .catch(() => { })
}

const handleOnline = (id: number) => {
  ElMessageBox.confirm('确定上线？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      try {
        const res: any = await onlineDisActivityAPI({
          mallId: formData.value.MallID,
          ID: id,
        })
        if (res?.Code === 1) {
          ElMessage.success('上线成功')
          getList()
        } else {
          ElMessage.error(res?.Message || '上线失败')
        }
      } catch (error) {
        ElMessage.error('上线失败')
      }
    })
    .catch(() => { })
}

const handleOffline = (id: number) => {
  ElMessageBox.confirm('确定下线？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      try {
        const res: any = await offlineDisActivityAPI({
          mallId: formData.value.MallID,
          ID: id,
        })
        if (res?.Code === 1) {
          ElMessage.success('下线成功')
          getList()
        } else {
          ElMessage.error(res?.Message || '下线失败')
        }
      } catch (error) {
        ElMessage.error('下线失败')
      }
    })
    .catch(() => { })
}

const handleExport = async () => {
  if (handling.value) {
    ElMessage.warning('操作处理中，请稍等！')
    return
  }
  handling.value = true
  const res: any = await exportDisActivityAPI({
    ...formData.value,
    PageIndex: 1,
    PageSize: 1,
  })

  handlerExportCommon(res)

}

const handleToDistributer = () => {
  router.push({
    name: 'Distributer-Index',
    query: { mallID: store.getters.mallId },
  })
}

const handleToDisOrder = () => {
  router.push({
    name: 'DisOrder-Index',
    query: { mallID: store.getters.mallId },
  })
}

const handleToDisOrderDetail = (id: number) => {
  router.push({
    name: 'DisOrder-Index',
    query: { mallID: store.getters.mallId, id },
  })
}

const handleSetting = async () => {
  try {
    const res: any = await getDisConfigAPI({
      MallID: formData.value.MallID,
    })
    if (res?.Code === 1 && res.Data) {
      configForm.value.ID = res.Data.ID || 0
      configForm.value.BindingType = res.Data.BindingType || DistributionBindingType.NoBinding
      configForm.value.SelfBuyingBrokerage = res.Data.SelfBuyingBrokerage || false
    }
    settingDialogVisible.value = true
  } catch (error) {
    ElMessage.error('查询分销配置失败')
  }
}

const handleSaveConfig = async () => {
  try {
    const res: any = await editDisConfigAPI(configForm.value)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      settingDialogVisible.value = false
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss"></style>