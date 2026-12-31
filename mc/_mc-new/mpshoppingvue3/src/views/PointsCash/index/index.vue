<template>
  <el-card class="cardStyle">
    <h3>积分抵现</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称" prop="name">
            <el-input v-model="formData.name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动状态" prop="OnlineStatus">
            <el-select v-model="formData.OnlineStatus" placeholder="请选择活动状态" clearable filterable>
              <el-option label="全部" value="0" />
              <el-option label="上线" value="1" />
              <el-option label="下线" value="2" />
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
        <el-button v-if="checkPermission('PointsCashEdit')" type="primary" icon="Plus" @click="handleAdd">
          新增
        </el-button>
        <el-button type="primary" icon="Setting" @click="showCardLevelConfig">兑换比例配置</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button v-if="checkPermission('PointsCashEdit')" type="primary" icon="Download" @click="handleExport">
          导出Excel
        </el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%" v-loading="tableData.listLoading">
          <el-table-column prop="Name" label="活动名称" width="150" />
          <el-table-column label="活动有效期" width="300">
            <template #default="{ row }">
              {{ row.StartTime }}~{{ row.EndTime }}
            </template>
          </el-table-column>
          <el-table-column label="剩余预算/活动总预算（元）" width="220">
            <template #default="{ row }">
              <span v-if="row.OpenBudget">{{ row.RemainBudget / 100 }}/{{ row.TotalBudget / 100 }}</span>
              <span v-else>---</span>
            </template>
          </el-table-column>
          <el-table-column label="参与商户" width="200">
            <template #default="{ row }">
              <span v-if="row.JoinType === 1">全部商户</span>
              <span v-if="row.JoinType === 2">
                <span v-for="shop in row.ShopList" :key="shop">{{ shop }};</span>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="RuleDesc" label="优惠规则" width="500">
            <template #header>
              <el-tooltip content="优惠规则说明" placement="top">
                <span>优惠规则</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100">
            <template #default="{ row }">
              {{ row.IsOnline ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin: 12px 0;">
                <el-button v-if="checkPermission('PointsCashEdit') && !row.IsOnline" plain size="small" type="primary"
                  @click="handleEdit(row.ID)" icon="Edit">
                  编辑
                </el-button>
                <el-button v-if="row.IsOnline" plain size="small" type="primary" @click="handleView(row.ID)" icon="View">
                  查看
                </el-button>
                <el-button v-if="checkPermission('PointsCashEdit') && !row.IsOnline" plain size="small" type="success"
                  @click="handleOnline(row.ID)" icon="Top">
                  上线
                </el-button>
                <el-button v-if="checkPermission('PointsCashEdit') && row.IsOnline" plain size="small" type="warning"
                  @click="handleOffline(row.ID)" icon="Bottom">
                  下线
                </el-button>
                <el-button v-if="checkPermission('PointsCashEdit')" plain size="small" type="danger"
                  @click="handleDelete(row.ID)" icon="Delete">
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

  <!-- 兑换比例配置弹窗 -->
  <el-dialog v-model="configDialogVisible" title="会员积分兑换比例" width="800px">
    <template #title>
      <span>会员积分兑换比例</span>
      <span style="font-size: 14px; color: red">（不配置则统一按默认积分抵现比例计算）</span>
    </template>
    <el-form :model="rateForm" label-width="350px">
      <el-form-item label="默认比例" required>
        <div style="display: flex; align-items: center; gap: 10px">
          <el-input-number v-model="rateForm.ratePoints" :min="0" :precision="0"
            :value-on-clear="null" placeholder="请输入"
            style="width:140px" />
          <span>积分抵现</span>
          <el-input-number v-model="rateForm.rateMoney"
            :min="0" :precision="2" :value-on-clear="null" placeholder="请输入" style="width:140px" />
          <span>元</span>
        </div>
      </el-form-item>
      <el-form-item v-for="(item, index) in cardLevelList" :key="index" :label="item.name">
        <div style="display: flex; align-items: center; gap: 10px">
          <el-input-number v-model="item.ratePoints"
            :min="0" :precision="0" :value-on-clear="null" placeholder="请输入" />
          <span>积分抵现</span>
          <el-input-number v-model="item.rateMoney"
            :min="0" :precision="2" :value-on-clear="null" placeholder="请输入" />
          <span>元</span>
        </div>
      </el-form-item>
      <el-form-item v-for="(item, index) in preCardLevelList" :key="`pre-${index}`"
        :label="`${item.name}（${plusCardName}）`">
        <div style="display: flex; align-items: center; gap: 10px">
          <el-input-number v-model="item.ratePoints"
            :min="0" :precision="0" :value-on-clear="null" placeholder="请输入" />
          <span>积分抵现</span>
          <el-input-number v-model="item.rateMoney"
            :min="0" :precision="2" :value-on-clear="null" placeholder="请输入" />
          <span>元</span>
        </div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="configDialogVisible = false">取消</el-button>
      <el-button v-if="checkPermission('PointsCashEdit')" type="primary" @click="saveConfig">
        确认
      </el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import store from '@/store'
import checkPermission from '@/utils/permission'
import type { FormInstance } from 'element-plus'
import { useRouter } from 'vue-router'
import {
  getPointsCashList,
  onlinePointsCash,
  offlinePointsCash,
  delPointsCash,
  exportPointsCash,
  getMallCardLevel,
  getConfig,
  saveConfig as saveConfigAPI,
} from './api'
import type { PointsCashListItem, CardLevelListItem, RateForm, MallCardLevelModel } from './etypes'

const router = useRouter()
const formRef = ref<FormInstance>()
const configDialogVisible = ref(false)

const formData = reactive({
  mallId: store.getters.mallId,
  name: '',
  OnlineStatus: '0',
  pageIndex: 1,
  pageSize: 10,
})

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: false,
})

const cardLevelList = ref<CardLevelListItem[]>([])
const preCardLevelList = ref<CardLevelListItem[]>([])
const plusCardName = ref('')
const rateForm = reactive<RateForm>({
  mallId: store.getters.mallId,
  rateMoney: null,
  ratePoints: null,
  cardRateList: [],
})

// 获取列表
const getList = async () => {
  tableData.value.listLoading = true
  try {
    const res: any = await getPointsCashList({
      ...formData,
      mallId: store.getters.mallId,
    })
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

// 获取卡等级
const getCardLevel = async () => {
  try {
    const res: any = await getMallCardLevel(store.getters.mallId)
    if (res?.Code === 1 && res.Data) {
      cardLevelList.value = res.Data.MallCardLevelList.map((item: any) => ({
          cardLevelId: item.ID,
          name: item.Title,
          ratePoints: null,
          rateMoney: null,
          isPlus: false,
        }))
        plusCardName.value = res.Data.MemberCardConfig.Name
        preCardLevelList.value = res.Data.MemberCardConfig.CardLevelList.map((item: any) => ({
          cardLevelId: item.ID,
          name: item.CardLevelName,
          ratePoints: null,
          rateMoney: null,
          isPlus: true,
        }))
    }
  } catch (error) {
    console.error('获取卡等级失败', error)
  }
}

// 获取配置
const getConfigData = async () => {
  try {
    const res: any = await getConfig({
      mallId: store.getters.mallId,
    })
    if (res?.Code === 1 && res.Data) {
      const data = res.Data
      // null 表示未配置（留空），0 也视为未配置
      rateForm.rateMoney = (data.RateMoney && data.RateMoney !== 0) ? data.RateMoney : null
      rateForm.ratePoints = (data.RatePoints && data.RatePoints !== 0) ? data.RatePoints : null
      rateForm.cardRateList = data.CardRateList || []

      // 将配置回填到卡等级列表
      rateForm.cardRateList.forEach((configItem: any) => {
        cardLevelList.value.forEach((levelItem) => {
          if (configItem.CardLevelID == levelItem.cardLevelId && configItem.IsPlus === levelItem.isPlus) {
            levelItem.ratePoints = (configItem.RatePoints && configItem.RatePoints !== 0) ? configItem.RatePoints : null
            levelItem.rateMoney = (configItem.RateMoney && configItem.RateMoney !== 0) ? configItem.RateMoney : null
          }
        })
        preCardLevelList.value.forEach((levelItem) => {
          if (configItem.CardLevelID == levelItem.cardLevelId && configItem.IsPlus === levelItem.isPlus) {
            levelItem.ratePoints = (configItem.RatePoints && configItem.RatePoints !== 0) ? configItem.RatePoints : null
            levelItem.rateMoney = (configItem.RateMoney && configItem.RateMoney !== 0) ? configItem.RateMoney : null
          }
        })
      })
        configDialogVisible.value = true

    }
  } catch (error) {
    console.error('获取配置失败', error)
  }
}

// 搜索
const handleSearch = () => {
  tableData.value.pageIndex = 1
  formData.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formData.name = ''
  formData.OnlineStatus = '0'
  handleSearch()
}

// 新增
const handleAdd = () => {
  router.push({
    name: 'PointsCash-Add',
    query: { mallId: store.getters.mallId },
  })
}

// 编辑
const handleEdit = (id: number) => {
  router.push({
    name: 'PointsCash-Edit',
    query: { mallId: store.getters.mallId, id },
  })
}

// 查看
const handleView = (id: number) => {
  router.push({
    name: 'PointsCash-Detail',
    query: { mallId: store.getters.mallId, id },
  })
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 上线
const handleOnline = async (id: number) => {
  try {
    tableData.value.listLoading = true
    const res: any = await onlinePointsCash({
      mallId: store.getters.mallId,
      id,
    })
    if (res?.Code === 1) {
      ElMessage.success('上线成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '上线失败')
    }
  } catch (error) {
    ElMessage.error('上线失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 下线
const handleOffline = async (id: number) => {
  try {
    tableData.value.listLoading = true
    const res: any = await offlinePointsCash({
      mallId: store.getters.mallId,
      id,
    })
    if (res?.Code === 1) {
      ElMessage.success('下线成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '下线失败')
    }
  } catch (error) {
    ElMessage.error('下线失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 删除
const handleDelete = async (id: number) => {
  try {
    await ElMessageBox.confirm('是否确认删除？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    tableData.value.listLoading = true
    const res: any = await delPointsCash({
      mallId: store.getters.mallId,
      id,
    })
    if (res?.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  } finally {
    tableData.value.listLoading = false
  }
}

// 导出
const handleExport = async () => {
  const res: any = await exportPointsCash({
    ...formData,
    mallId: store.getters.mallId,
  })
  handlerExportCommon(res)
}

// 显示配置弹窗
const showCardLevelConfig = async() => {
  await getConfigData()
}

// 保存配置
const saveConfig = async () => {
  // 验证配置完整性
  const tempList: any[] = []

  for (const item of cardLevelList.value) {
    if ((item.ratePoints === null && item.rateMoney !== null) || (item.ratePoints !== null && item.rateMoney === null)) {
      ElMessage.warning('积分兑换比例配置不完整')
      return
    }
    tempList.push({
      cardLevelId: item.cardLevelId,
      name: item.name,
      ratePoints: item.ratePoints,
      rateMoney: item.rateMoney,
      isPlus: false,
    })
  }

  for (const item of preCardLevelList.value) {
    if ((item.ratePoints === null && item.rateMoney !== null) || (item.ratePoints !== null && item.rateMoney === null)) {
      ElMessage.warning('积分兑换比例配置不完整')
      return
    }
    tempList.push({
      cardLevelId: item.cardLevelId,
      name: item.name,
      ratePoints: item.ratePoints,
      rateMoney: item.rateMoney,
      isPlus: true,
    })
  }

  rateForm.cardRateList = tempList

  try {
    // 将字段名映射为后端期望的 PascalCase
    const postData = {
      MallId: rateForm.mallId,
      RateMoney: rateForm.rateMoney ?? 0,
      RatePoints: rateForm.ratePoints ?? 0,
      CardRateList: tempList.map((item: any) => ({
        CardLevelID: String(item.cardLevelId),
        IsPlus: item.isPlus,
        RatePoints: item.ratePoints ?? 0,
        RateMoney: item.rateMoney ?? 0,
      })),
    }
    const res: any = await saveConfigAPI(postData)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      configDialogVisible.value = false
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 分页
const doPagination = (e: any) => {
  formData.pageIndex = e.page
  formData.pageSize = e.limit
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}

onMounted(() => {
  rateForm.mallId = store.getters.mallId
  getList()
  getCardLevel()
})
</script>

<style scoped lang="scss"></style>