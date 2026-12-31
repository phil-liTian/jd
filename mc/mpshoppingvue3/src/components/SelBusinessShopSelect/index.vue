<template>
  <el-dialog v-model="dialogVisible" title="选择商户" width="1200px" :close-on-click-modal="false" @close="handleClose">
    <!-- 搜索栏 -->
    <div class="shop-search">
      <el-input v-model="searchKeyword" placeholder="搜索选择商户" clearable :prefix-icon="Search" style="width: 350px" />
    </div>

    <!-- 商户列表 -->
    <div class="shop-list-container">
      <template v-for="group in filteredGroups" :key="group.typeId">
        <div class="shop-group">
          <div class="group-header">
            <el-checkbox
              :model-value="isGroupAllSelected(group)"
              :indeterminate="isGroupIndeterminate(group)"
              @change="(val: boolean) => handleGroupCheck(group, val)"
            >
              {{ group.typeName }}
            </el-checkbox>
          </div>
          <div class="shop-grid">
            <div
              v-for="shop in group.shops"
              :key="shop.ID"
              class="shop-item"
              :class="{ 'is-selected': selectedIds.has(shop.ID) }"
              @click="handleShopClick(shop)"
            >
              {{ shop.Name }}
            </div>
          </div>
        </div>
      </template>
      <el-empty v-if="filteredGroups.length === 0" description="暂无商户数据" />
    </div>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import request from '@/utils/request'
import config from '@/utils/config'

// 类型定义
export interface ShopItem {
  ID: number
  Name: string
  Logo: string | null
  HasPasswordForVerify: boolean
  TypeID: number
}

export interface BusinessType {
  ID: number
  Name: string
}

interface ShopGroup {
  typeId: number
  typeName: string
  shops: ShopItem[]
}

// API
const getShopItems = (mallId: number) => {
  return request({
    url: `${config.shopItems}SelBusiness/GetShopItem`,
    params: { mallId },
    withCredentials: true,
    method:'post',
  })
}

const emit = defineEmits<{
  confirm: [shops: ShopItem[]]
}>()

const dialogVisible = ref(false)
const searchKeyword = ref('')
const allShops = ref<ShopItem[]>([])
const businessTypes = ref<BusinessType[]>([])
const selectedIds = ref<Set<number>>(new Set())
// 需要排除（不展示）的商户 ID 列表
const excludeIdSet = ref<Set<number>>(new Set())

// 按业态分组（排除 excludeIdSet 中的商户）
const shopGroups = computed<ShopGroup[]>(() => {
  const typeMap = new Map<number, ShopGroup>()
  const typeIds = new Set(businessTypes.value.map(bt => bt.ID))

  const visibleShops = allShops.value.filter(s => !excludeIdSet.value.has(s.ID))

  const noTypeShops = visibleShops.filter(s => !typeIds.has(s.TypeID))
  if (noTypeShops.length > 0) {
    typeMap.set(0, { typeId: 0, typeName: '全部商户', shops: noTypeShops })
  }

  for (const bt of businessTypes.value) {
    const shops = visibleShops.filter(s => s.TypeID === bt.ID)
    if (shops.length > 0) {
      typeMap.set(bt.ID, { typeId: bt.ID, typeName: bt.Name, shops })
    }
  }

  return Array.from(typeMap.values())
})

// 搜索过滤
const filteredGroups = computed<ShopGroup[]>(() => {
  if (!searchKeyword.value.trim()) return shopGroups.value
  const keyword = searchKeyword.value.trim().toLowerCase()
  return shopGroups.value
    .map(group => ({
      ...group,
      shops: group.shops.filter(s => s.Name.toLowerCase().includes(keyword))
    }))
    .filter(group => group.shops.length > 0)
})

// 分组是否全选
const isGroupAllSelected = (group: ShopGroup) => {
  return group.shops.length > 0 && group.shops.every(s => selectedIds.value.has(s.ID))
}

// 分组是否半选
const isGroupIndeterminate = (group: ShopGroup) => {
  const selected = group.shops.filter(s => selectedIds.value.has(s.ID))
  return selected.length > 0 && selected.length < group.shops.length
}

// 分组全选/取消
const handleGroupCheck = (group: ShopGroup, checked: boolean) => {
  const newSet = new Set(selectedIds.value)
  for (const shop of group.shops) {
    if (checked) {
      newSet.add(shop.ID)
    } else {
      newSet.delete(shop.ID)
    }
  }
  selectedIds.value = newSet
}

// 单个商户点击
const handleShopClick = (shop: ShopItem) => {
  const newSet = new Set(selectedIds.value)
  if (newSet.has(shop.ID)) {
    newSet.delete(shop.ID)
  } else {
    newSet.add(shop.ID)
  }
  selectedIds.value = newSet
}

// 打开弹窗
const open = async (mallId: number, preSelectedIds?: number[], excludeIds?: number[]) => {
  searchKeyword.value = ''
  selectedIds.value = new Set(preSelectedIds || [])
  excludeIdSet.value = new Set(excludeIds || [])

  const res = await getShopItems(mallId) as any
  if (res?.data || res?.d) {
    allShops.value =res?.d ?res.d.data: res?.data  || []
    businessTypes.value =res?.d ?res.d.data2: res.data2 || []
  } else {
    allShops.value = []
    businessTypes.value = []
  }

  dialogVisible.value = true
}

// 确定
const handleConfirm = () => {
  if (selectedIds.value.size === 0) {
    ElMessage.warning('请选择商户')
    return
  }
  const selected = allShops.value.filter(s => selectedIds.value.has(s.ID))
  emit('confirm', selected)
  dialogVisible.value = false
}

// 关闭
const handleClose = () => {
  dialogVisible.value = false
}

defineExpose({ open })
</script>

<style scoped lang="scss">
.shop-search {
  display: flex;
  justify-content: center;
  margin-bottom: 16px;
}

.shop-list-container {
  max-height: 500px;
  overflow-y: auto;
  border: 1px solid #ebeef5;
  padding: 12px;
}

.shop-group {
  margin-bottom: 16px;

  &:last-child {
    margin-bottom: 0;
  }
}

.group-header {
  margin-bottom: 8px;
  font-weight: bold;
}

.shop-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.shop-item {
  padding: 6px 12px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
  max-width: 140px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  transition: all 0.2s;

  &:hover {
    border-color: #409eff;
    color: #409eff;
  }

  &.is-selected {
    border-color: #409eff;
    background-color: #ecf5ff;
    color: #409eff;
  }
}
</style>