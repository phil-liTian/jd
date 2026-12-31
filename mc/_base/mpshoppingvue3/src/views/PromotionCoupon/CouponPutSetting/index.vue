<template>
  <el-card>
      <h3>电商发券配置</h3>
    <el-divider />
    <el-form :model="queryForm" inline>
      <el-form-item label="券名称">
        <el-input v-model="queryForm.CouponName" placeholder="请输入券名称" clearable style="width: 200px" />
      </el-form-item>
      <el-form-item label="券编号">
        <el-input v-model="queryForm.CouponCode" placeholder="请输入券编号" clearable style="width: 200px" />
      </el-form-item>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
      <el-table-column prop="CouponName" label="券名称" min-width="150" show-overflow-tooltip />
      <el-table-column prop="CouponCode" label="券编号" min-width="130" />
      <el-table-column prop="ExpDateStr" label="券有效期" min-width="180" show-overflow-tooltip />
      <el-table-column prop="Quantity" label="券可用库存" min-width="110" align="center" />

      <!-- 投放总量：已投放展示值+编辑图标，未投放显示输入框 -->
      <el-table-column label="投放总量" min-width="130" align="center">
        <template #default="{ row }">
          <template v-if="row.ReceiveStatus === 2">
            {{ row.ReceiveTotal }}
            <el-button link type="primary" :icon="Edit" size="small" @click="handleOpenUpdateModal(row, 0)" />
          </template>
          <el-input-number v-else v-model="row._total" :min="0" :controls="false" size="small" style="width: 90px" />
        </template>
      </el-table-column>

      <el-table-column prop="Surplus" label="剩余量" min-width="90" align="center" />

      <!-- 人均领取上限：已投放展示值+编辑图标，未投放显示输入框 -->
      <el-table-column label="人均领取上限" min-width="130" align="center">
        <template #default="{ row }">
          <template v-if="row.ReceiveStatus === 2">
            {{ getLimit(row, 1) }}
            <el-button link type="primary" :icon="Edit" size="small" @click="handleOpenUpdateModal(row, 1)" />
          </template>
          <el-input-number v-else v-model="row._perGetLimit" :min="0" :controls="false" size="small" style="width: 90px" />
        </template>
      </el-table-column>

      <!-- 人均每日领取上限：已投放展示值+编辑图标，未投放显示输入框 -->
      <el-table-column label="人均每日领取上限" min-width="150" align="center">
        <template #default="{ row }">
          <template v-if="row.ReceiveStatus === 2">
            {{ getLimit(row, 2) }}
            <el-button link type="primary" :icon="Edit" size="small" @click="handleOpenUpdateModal(row, 2)" />
          </template>
          <el-input-number v-else v-model="row._dailyPerGetLimit" :min="0" :controls="false" size="small" style="width: 90px" />
        </template>
      </el-table-column>

      <el-table-column label="状态" min-width="100" align="center">
        <template #default="{ row }">
          <el-tag :type="row.ReceiveStatus === 2 ? 'success' : 'info'">
            {{ row.ReceiveStatus === 2 ? '已投放' : '未投放' }}
          </el-tag>
        </template>
      </el-table-column>

      <!-- 操作列：已投放只有"取消投放"，未投放只有"确定投放" -->
      <el-table-column label="操作" fixed="right" width="120" align="center">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button v-if="row.ReceiveStatus === 2"  plain type="danger" size="small" @click="handleCancelReceive(row)">取消投放</el-button>
            <el-button v-else plain icon="" type="primary" size="small" @click="handleConfirmReceive(row)">确定投放</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <div style="margin-top: 16px; display: flex; justify-content: flex-end">
      <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
        :total="pagination.totalCount" :page-sizes="[10, 20, 50]" layout="total, sizes, prev, pager, next, jumper"
        @size-change="fetchData" @current-change="fetchData" />
    </div>
  </el-card>

  <!-- 更新投放量/上限弹窗 -->
  <el-dialog v-model="updateModalVisible" :title="updateModalTitle" width="500px" :close-on-click-modal="false">
    <el-table :data="[currentRow]" border style="margin-bottom: 16px">
      <el-table-column prop="CouponName" label="券名称" />
      <el-table-column prop="CouponCode" label="券编号" />
      <el-table-column prop="Quantity" label="券可用库存" />
      <el-table-column label="已投放">
        <template #default>{{ currentRow?.ReceiveTotal }}</template>
      </el-table-column>
    </el-table>

    <template v-if="updateModalType === 0">
      <el-radio-group v-model="updateForm.updateType" style="margin-bottom: 12px">
        <el-radio :label="1">新增</el-radio>
        <el-radio :label="-1">减少</el-radio>
      </el-radio-group>
      <br />
      <el-input-number v-model="updateForm.quantity" :min="0" :controls="false" placeholder="请输入数量"
        style="width: 200px" />
    </template>
    <template v-else>
      <div style="margin-bottom: 12px">
        当前{{ updateModalType === 1 ? '人均领取上限' : '人均每日领取上限' }}：
        <strong style="color: #409eff">{{ updateModalType === 1 ? getLimit(currentRow, 1) : getLimit(currentRow, 2) }}</strong>
      </div>
      <el-input-number v-model="updateForm.quantity" :min="0" :controls="false" placeholder="请输入修改数量"
        style="width: 200px" />
    </template>

    <template #footer>
      <el-button @click="updateModalVisible = false">取消</el-button>
      <el-button type="primary" :loading="submitting" @click="handleUpdateConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Edit } from '@element-plus/icons-vue'
import store from '@/store'
import { getPutSettingList, couponReceive } from './api'

const mallId = computed(() => store.getters.mallId)
const userId = computed(() => store.getters.userInfo?.ID || 0)
const userName = computed(() => store.getters.userInfo?.Name || '')

const queryForm = reactive({ CouponName: '', CouponCode: '' })
const pagination = reactive({ pageIndex: 1, pageSize: 10, totalCount: 0 })
const tableData = ref<any[]>([])
const loading = ref(false)

const fetchData = async () => {
  loading.value = true
  try {
    const res: any = await getPutSettingList({
      mallID: mallId.value,
      CouponName: queryForm.CouponName || undefined,
      CouponCode: queryForm.CouponCode || undefined,
      pageIndex: pagination.pageIndex,
      pageSize: pagination.pageSize
    })
    if (res?.Code === 1) {
      tableData.value = (res.Data?.List || []).map((item: any) => ({
        ...item,
        _total: undefined,
        _perGetLimit: undefined,
        _dailyPerGetLimit: undefined
      }))
      pagination.totalCount = res.Data?.Count || 0
    } else {
      ElMessage.error(res?.Message || '获取数据失败')
    }
  } catch {
    ElMessage.error('获取数据失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => { pagination.pageIndex = 1; fetchData() }
const handleReset = () => {
  queryForm.CouponName = ''
  queryForm.CouponCode = ''
  handleSearch()
}

const getLimit = (row: any, type: number) => {
  if (!row?.ReceiveLimitList) return 0
  const found = row.ReceiveLimitList.find((r: any) => r.ReceiveLimitType === type)
  return found?.Quantity ?? 0
}

const buildUserParam = () => ({ UserId: userId.value, UserName: userName.value })

// 确定投放（未投放 → Type=1）
const handleConfirmReceive = async (row: any) => {
  const total = row._total
  const perGetLimit = row._perGetLimit
  const dailyPerGetLimit = row._dailyPerGetLimit

  if (!total || total <= 0) { ElMessage.warning('请输入正确的投放总量'); return }
  if (!perGetLimit || perGetLimit <= 0) { ElMessage.warning('请输入正确的人均领取上限'); return }
  if (!dailyPerGetLimit || dailyPerGetLimit <= 0) { ElMessage.warning('请输入正确的人均每日领取上限'); return }
  if (perGetLimit < dailyPerGetLimit) { ElMessage.warning('人均每日领取上限需小于人均领取上限'); return }
  if (row.Quantity < total) { ElMessage.warning('总投放量不能大于券可用库存'); return }
  if (row.Quantity < dailyPerGetLimit) { ElMessage.warning('人均每日领取上限不能大于券可用库存'); return }
  if (row.Quantity < perGetLimit) { ElMessage.warning('人均领取上限不能大于券可用库存'); return }

  try {
    await ElMessageBox.confirm('是否确认投放？', '提示', { type: 'warning' })
    const res: any = await couponReceive({
      Type: 1,
      MallId: row.MallID,
      DiccountCouponId: row.DiscountCouponID,
      CouponId: row.CouponID,
      Id: row.ID,
      Total: total,
      ReceiveLimitList: [
        { ReceiveLimitType: 1, Quantity: perGetLimit },
        { ReceiveLimitType: 2, Quantity: dailyPerGetLimit }
      ],
      ...buildUserParam()
    })
    if (res?.Code === 1 && res?.Data) {
      ElMessage.success('投放成功')
      fetchData()
    } else {
      ElMessage.error(res?.Message || '投放失败')
    }
  } catch (e: any) {
    if (e !== 'cancel') ElMessage.error('投放失败')
  }
}

// 取消投放（已投放 → Type=3）
const handleCancelReceive = async (row: any) => {
  try {
    await ElMessageBox.confirm('是否确认取消投放？', '提示', { type: 'warning' })
    const res: any = await couponReceive({
      Type: 3,
      MallId: row.MallID,
      DiccountCouponId: row.DiscountCouponID,
      CouponId: row.CouponID,
      Id: row.ID,
      Total: row.ReceiveTotal,
      ReceiveLimitList: row.ReceiveLimitList,
      ...buildUserParam()
    })
    if (res?.Code === 1 && res?.Data) {
      ElMessage.success('取消投放成功')
      fetchData()
    } else {
      ElMessage.error(res?.Message || '取消投放失败')
    }
  } catch (e: any) {
    if (e !== 'cancel') ElMessage.error('取消投放失败')
  }
}

// 更新弹窗（type=0投放量，type=1人均上限，type=2每日上限）
const updateModalVisible = ref(false)
const updateModalType = ref(0)
const currentRow = ref<any>(null)
const submitting = ref(false)
const updateForm = reactive({ quantity: undefined as number | undefined, updateType: 1 })

const updateModalTitle = computed(() => {
  if (updateModalType.value === 0) return '券投放量更新'
  if (updateModalType.value === 1) return '更新单人领取上限'
  return '更新每日发放上限'
})

const handleOpenUpdateModal = (row: any, type: number) => {
  currentRow.value = row
  updateModalType.value = type
  updateForm.quantity = undefined
  updateForm.updateType = 1
  updateModalVisible.value = true
}

// 更新确认（已投放 → Type=2）
const handleUpdateConfirm = async () => {
  const quantity = updateForm.quantity
  if (updateModalType.value === 0) {
    if (!quantity || quantity <= 0) { ElMessage.warning('请输入正整数'); return }
    if (updateForm.updateType > 0 && currentRow.value.Quantity < quantity) {
      ElMessage.warning('不能大于券可用库存'); return
    }
  } else {
    if (!quantity || quantity <= 0) { ElMessage.warning('请输入正整数'); return }
  }

  const row = currentRow.value
  const receiveLimitList: any[] = row.ReceiveLimitList ? [...row.ReceiveLimitList] : []

  if (updateModalType.value !== 0) {
    const idx = receiveLimitList.findIndex((r: any) => r.ReceiveLimitType === updateModalType.value)
    if (idx >= 0) receiveLimitList[idx] = { ...receiveLimitList[idx], Quantity: quantity }
    else receiveLimitList.push({ ReceiveLimitType: updateModalType.value, Quantity: quantity })
  }

  try {
    submitting.value = true
    const res: any = await couponReceive({
      Type: 2,
      MallId: row.MallID,
      DiccountCouponId: row.DiscountCouponID,
      CouponId: row.CouponID,
      Id: row.ID,
      Total: updateModalType.value === 0 ? (quantity! * updateForm.updateType) : 0,
      Surplus: row.Surplus,
      ReceiveLimitList: receiveLimitList,
      ...buildUserParam()
    })
    if (res?.Code === 1 && res?.Data) {
      ElMessage.success('更新成功')
      updateModalVisible.value = false
      fetchData()
    } else {
      ElMessage.error(res?.Message || '更新失败')
    }
  } catch {
    ElMessage.error('更新失败')
  } finally {
    submitting.value = false
  }
}

onMounted(() => { fetchData() })
</script>
