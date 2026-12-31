<template>
  <el-dialog v-model="visible" title="配置会员权限(仅限以下会员等级可购买)" width="500px" :close-on-click-modal="false" @close="handleClose">
    <div v-loading="loading">
      <el-checkbox v-model="selectAll" @change="handleSelectAllChange">全选</el-checkbox>
      <el-divider />
      <div class="card-level-list">
        <el-checkbox-group v-model="selectedMallLevels">
          <div v-if="mallCardLevels.length > 0" class="level-group">
            <el-checkbox v-for="item in mallCardLevels" :key="'mall_' + item.ID" :value="item.ID" class="level-item">
              {{ item.Title }}
            </el-checkbox>
          </div>
        </el-checkbox-group>
        <el-checkbox-group v-model="selectedVipLevels">
          <div v-if="vipCardLevels.length > 0" class="level-group">
            <el-checkbox v-for="item in vipCardLevels" :key="'vip_' + item.ID" :value="item.ID" class="level-item">
              {{ item.CardLevelName }}（{{ vipCardLevelName }}）
            </el-checkbox>
          </div>
        </el-checkbox-group>
        <div v-if="mallCardLevels.length === 0 && vipCardLevels.length === 0 && !loading" class="no-data">
          暂无可选会员权限
        </div>
      </div>
    </div>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="submitting">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { getCardLevelAPI, getVipRightsAPI, saveVipRightsAPI } from '../api'

const visible = ref(false)
const loading = ref(false)
const submitting = ref(false)
const mallId = ref(0)
const productIds = ref<number[]>([])
const mallCardLevels = ref<any[]>([])
const vipCardLevels = ref<any[]>([])
const vipCardLevelName = ref('')
const selectedMallLevels = ref<number[]>([])
const selectedVipLevels = ref<number[]>([])

const selectAll = computed({
  get: () => {
    const totalCount = mallCardLevels.value.length + vipCardLevels.value.length
    return totalCount > 0 && (selectedMallLevels.value.length + selectedVipLevels.value.length) === totalCount
  },
  set: () => {}
})

const handleSelectAllChange = (val: boolean) => {
  if (val) {
    selectedMallLevels.value = mallCardLevels.value.map(item => item.ID)
    selectedVipLevels.value = vipCardLevels.value.map(item => item.ID)
  } else {
    selectedMallLevels.value = []
    selectedVipLevels.value = []
  }
}

const open = async (ids: number[], mall: number) => {
  productIds.value = ids
  mallId.value = mall
  visible.value = true
  await loadData()
}

const loadData = async () => {
  loading.value = true
  try {
    // 1. 调用 mallconfig/GetCardLevel 获取会员等级列表
    const cardRes: any = await getCardLevelAPI(mallId.value)
    if (cardRes?.Code === 1 && cardRes.Data) {
      mallCardLevels.value = cardRes.Data.MallCardLevelList || []
      const memberCardConfig = cardRes.Data.MemberCardConfig
      vipCardLevels.value = memberCardConfig?.CardLevelList || []
      vipCardLevelName.value = memberCardConfig?.Name || ''
    } else {
      mallCardLevels.value = []
      vipCardLevels.value = []
      vipCardLevelName.value = ''
    }

    // 2. 如果是单个商品，获取已设置的会员权限（与 cshtml 逻辑一致：批量时不获取已选状态）
    selectedMallLevels.value = []
    selectedVipLevels.value = []
    if (productIds.value.length === 1) {
      const authRes: any = await getVipRightsAPI({ MallID: mallId.value, ProductIDs: productIds.value[0].toString() })
      if (authRes?.Code === 1 && authRes.Data) {
        const productAuth = authRes.Data
        if (productAuth.MallCardLevels) {
          selectedMallLevels.value = productAuth.MallCardLevels.split(',').filter((s: string) => s).map(Number)
        }
        if (productAuth.VIPCardLevels) {
          selectedVipLevels.value = productAuth.VIPCardLevels.split(',').filter((s: string) => s).map(Number)
        }
      }
    }
  } catch (error) {
    ElMessage.error('获取会员等级失败')
  } finally {
    loading.value = false
  }
}

const handleConfirm = async () => {
  submitting.value = true
  try {
    const params = {
      MallID: mallId.value,
      ProductIDs: productIds.value,
      MallCardLevels: selectedMallLevels.value.join(','),
      VIPCardLevels: selectedVipLevels.value.join(',')
    }
    const res: any = await saveVipRightsAPI(params)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    submitting.value = false
  }
}

const handleClose = () => {
  visible.value = false
  selectedMallLevels.value = []
  selectedVipLevels.value = []
  mallCardLevels.value = []
  vipCardLevels.value = []
}

const emit = defineEmits(['success'])

defineExpose({ open })
</script>

<style scoped lang="scss">
.card-level-list {
  max-height: 400px;
  overflow-y: auto;
}
.level-group {
  margin-bottom: 16px;
}
.level-item {
  display: block;
  margin-left: 15px;
  margin-bottom: 10px;
}
.no-data {
  text-align: center;
  color: #999;
  padding: 20px 0;
}
</style>