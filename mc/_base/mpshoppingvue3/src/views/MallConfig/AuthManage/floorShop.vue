<template>
  <el-dialog v-model="dialogVisible" title="选择商铺" width="800px" :before-close="handleClose">
    <div v-loading="loading">
      <div class="fast-bar">
        <el-checkbox
          :model-value="isAllChecked"
          :indeterminate="isAllIndeterminate"
          @change="(val: any) => handleCheckAll(!!val)"
        >全部商户</el-checkbox>
        <el-select
          v-model="selectedShopIds"
          multiple
          collapse-tags
          collapse-tags-tooltip
          filterable
          clearable
          placeholder="请输入搜索商户关键字"
          class="wd-300 mg-l-20"
          @change="handleSelectChange"
        >
          <el-option-group v-for="floor in floorShopList" :key="floor.ID" :label="floor.Name">
            <el-option
              v-for="shop in floor.ShopList"
              :key="shop.ShopID"
              :label="shop.Name"
              :value="shop.ShopID"
            />
          </el-option-group>
        </el-select>
      </div>
      <div class="floor-shop-container">
        <div v-for="floor in floorShopList" :key="floor.ID" class="floor-item">
          <div class="floor-header">
            <el-checkbox
              :model-value="isFloorAllChecked(floor)"
              :indeterminate="isFloorIndeterminate(floor)"
              @change="(val: any) => handleFloorCheckAll(floor, !!val)"
            >
              {{ floor.Name }}
            </el-checkbox>
          </div>
          <el-checkbox-group v-model="selectedShopIds" class="shop-list">
            <el-checkbox-button
              v-for="shop in floor.ShopList"
              :key="shop.ShopID"
              :value="shop.ShopID"
            >
              {{ shop.Name }}
            </el-checkbox-button>
          </el-checkbox-group>
        </div>
        <el-empty v-if="!loading && floorShopList.length === 0" description="暂无数据" />
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { getMallShopList } from './api'
import type { FloorShopListItem } from './etypes'
import store from '@/store'
import { ElMessage } from 'element-plus'

const emit = defineEmits<{
  (e: 'confirm', shopIds: number[]): void
}>()

const dialogVisible = ref(false)
const loading = ref(false)
const floorShopList = ref<FloorShopListItem[]>([])
const selectedShopIds = ref<number[]>([])

/** 所有商铺ID */
const allShopIds = computed(() => {
  return floorShopList.value.flatMap((floor) => floor.ShopList.map((shop) => shop.ShopID))
})

/** 是否全部选中 */
const isAllChecked = computed(() => {
  return allShopIds.value.length > 0 && allShopIds.value.every((id) => selectedShopIds.value.includes(id))
})

/** 是否半选 */
const isAllIndeterminate = computed(() => {
  const checkedCount = allShopIds.value.filter((id) => selectedShopIds.value.includes(id)).length
  return checkedCount > 0 && checkedCount < allShopIds.value.length
})

/** 全选/取消全选 */
const handleCheckAll = (val: boolean) => {
  selectedShopIds.value = val ? [...allShopIds.value] : []
}

/** 下拉搜索选择变化 */
const handleSelectChange = () => {
  // selectedShopIds 已双向绑定，无需额外处理
}

/** 判断楼层是否全选 */
const isFloorAllChecked = (floor: FloorShopListItem) => {
  if (!floor.ShopList || floor.ShopList.length === 0) return false
  return floor.ShopList.every((shop) => selectedShopIds.value.includes(shop.ShopID))
}

/** 判断楼层是否半选 */
const isFloorIndeterminate = (floor: FloorShopListItem) => {
  if (!floor.ShopList || floor.ShopList.length === 0) return false
  const checkedCount = floor.ShopList.filter((shop) => selectedShopIds.value.includes(shop.ShopID)).length
  return checkedCount > 0 && checkedCount < floor.ShopList.length
}

/** 楼层全选/取消全选 */
const handleFloorCheckAll = (floor: FloorShopListItem, val: boolean) => {
  const shopIds = floor.ShopList.map((shop) => shop.ShopID)
  if (val) {
    // 全选：添加该楼层所有未选中的商铺
    const newIds = shopIds.filter((id) => !selectedShopIds.value.includes(id))
    selectedShopIds.value = [...selectedShopIds.value, ...newIds]
  } else {
    // 取消全选：移除该楼层所有商铺
    selectedShopIds.value = selectedShopIds.value.filter((id) => !shopIds.includes(id))
  }
}

/** 加载楼层商铺数据 */
const loadData = async () => {
  loading.value = true
  try {
    const res = await getMallShopList(store.getters.mallId)
    if (res?.Code === 1) {
      floorShopList.value = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取楼层商铺数据失败')
    }
  } catch (error) {
    ElMessage.error('获取楼层商铺数据失败')
  } finally {
    loading.value = false
  }
}

/** 打开弹框 */
const open = (checkedIds?: number[]) => {
  selectedShopIds.value = checkedIds ? [...checkedIds] : []
  dialogVisible.value = true
  loadData()
}

/** 关闭弹框 */
const handleClose = () => {
  dialogVisible.value = false
}

/** 确认选择 */
const handleConfirm = () => {
  emit('confirm', selectedShopIds.value)
  dialogVisible.value = false
}

defineExpose({ open })
</script>

<style scoped lang="scss">
.fast-bar {
  display: flex;
  align-items: center;
  margin-bottom: 16px;
}

.wd-300 {
  width: 300px;
}

.mg-l-20 {
  margin-left: 20px;
}

.floor-shop-container {
  max-height: 500px;
  overflow-y: auto;
}

.floor-item {
  margin-bottom: 16px;

  .floor-header {
    margin-bottom: 8px;
    font-weight: bold;
  }

  .shop-list {
    .el-checkbox-button {
      margin: 4px;

      :deep(.el-checkbox-button__inner) {
        width: 120px;
        padding: 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        border: var(--el-border);
        border-radius: var(--el-border-radius-base);
      }
    }
  }
}
</style>