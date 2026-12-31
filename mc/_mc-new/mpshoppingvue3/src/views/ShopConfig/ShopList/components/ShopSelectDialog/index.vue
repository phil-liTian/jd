<template>
  <el-dialog v-model="dialogVisible" title="选择商户" width="1200px" :close-on-click-modal="false" @close="handleClose">
    <div class="shop-select-wrapper" v-loading="loading">
      <!-- 左侧：分类 + 商户标签 -->
      <div class="left-panel">
        <div class="select-all">
          <el-checkbox v-model="isAllSelected" :indeterminate="isIndeterminate" @change="handleSelectAll">
            全部商户
          </el-checkbox>
        </div>
        <div class="category-list">
          <div v-for="category in categoryList" :key="category.id" class="category-item">
            <div class="category-header">
              <el-checkbox
                v-model="category.checked"
                :indeterminate="category.indeterminate"
                @change="(val: boolean) => handleCategoryCheck(category, val)"
              >
                {{ category.name || 'null' }}
              </el-checkbox>
            </div>
            <div class="shop-tags">
              <span
                v-for="shop in category.shops"
                :key="shop.id"
                class="shop-tag"
                :class="{ selected: selectedShopMap[shop.id] }"
                @click="toggleShopSelect(shop)"
              >
                {{ shop.name }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- 右侧：搜索弹出层 -->
      <div class="right-panel">
        <el-input
          v-model="searchKeyword"
          placeholder="搜索商户"
          clearable
          :suffix-icon="Search"
          @input="handleSearchInput"
        />
        <div class="search-list">
          <div
            v-for="shop in filteredSearchList"
            :key="shop.id"
            class="search-item"
            @click="toggleShopSelect(shop)"
          >
            <span class="search-item-name">{{ shop.name }}</span>
            <el-checkbox :model-value="!!selectedShopMap[shop.id]" @click.stop @change="toggleShopSelect(shop)" />
          </div>
        </div>
      </div>
    </div>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :disabled="selectedShops.length === 0">确认入驻</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, nextTick } from 'vue'
import { Search } from '@element-plus/icons-vue'
import * as API from '../../../api'
import store from '@/store'
interface ShopItem {
  id: number
  name: string
  categoryId?: number | string
}

interface CategoryItem {
  id: number | string
  name: string
  shops: ShopItem[]
  checked: boolean
  indeterminate: boolean
}

interface Props {
  excludeShopIds?: number[]
}

const props = withDefaults(defineProps<Props>(), {
  excludeShopIds: () => [],
})

const emit = defineEmits<{
  (e: 'selectShop', shops: ShopItem[]): void
}>()

const dialogVisible = ref(false)
const loading = ref(false)
const searchKeyword = ref('')
const allShops = ref<ShopItem[]>([])
const categoryList = ref<CategoryItem[]>([])
const selectedShopMap = reactive<Record<number, boolean>>({})

// 已选商户列表
const selectedShops = computed(() => {
  return allShops.value.filter((shop) => selectedShopMap[shop.id])
})

// 搜索过滤
const filteredSearchList = computed(() => {
  if (!searchKeyword.value) return allShops.value
  const keyword = searchKeyword.value.toLowerCase()
  return allShops.value.filter((shop) => shop.name.toLowerCase().includes(keyword))
})

// 全选状态
const isAllSelected = computed({
  get: () => allShops.value.length > 0 && allShops.value.every((shop) => selectedShopMap[shop.id]),
  set: () => {},
})
const isIndeterminate = computed(() => {
  const selectedCount = allShops.value.filter((shop) => selectedShopMap[shop.id]).length
  return selectedCount > 0 && selectedCount < allShops.value.length
})

// 打开弹窗
const handleOpen = (isEdit = false) => {
  dialogVisible.value = true
  resetSelection()
  fetchData()
}

// 获取数据
const fetchData = async () => {
  loading.value = true
  try {
    const res: any = await API.GetSelBusinessIndexAPI({mallId: store.getters.mallId})
    if (res.code === 0 || res.Code === 1) {
      const data = res.data || res.Data || {}
      parseData(data)
    }
  } catch (error) {
    console.error('获取商户数据失败:', error)
  } finally {
    loading.value = false
  }
}

// 解析数据，构建分类和商户
const parseData = (data: any) => {
  const categories: CategoryItem[] = []
  const shops: ShopItem[] = []

  // 根据接口返回数据结构解析
  // 假设数据结构为：{ Categories: [{ ID, Name, Shops: [{ ID, Name }] }] }
  // 或者扁平结构：{ ShopList: [{ ID, Name, CategoryID, CategoryName }] }
  if (data.Categories || data.categories) {
    const catList = data.Categories || data.categories || []
    catList.forEach((cat: any) => {
      const catShops: ShopItem[] = (cat.Shops || cat.shops || cat.Children || cat.children || [])
        .filter((s: any) => !props.excludeShopIds.includes(s.ID || s.id))
        .map((s: any) => ({
          id: s.ID || s.id,
          name: s.Name || s.name || s.ShopName || s.shopName,
          categoryId: cat.ID || cat.id,
        }))
      shops.push(...catShops)
      categories.push({
        id: cat.ID || cat.id,
        name: cat.Name || cat.name || cat.CategoryName || cat.categoryName,
        shops: catShops,
        checked: false,
        indeterminate: false,
      })
    })
  } else if (data.ShopList || data.shopList || data.list) {
    const shopList = data.ShopList || data.shopList || data.list || []
    const categoryMap = new Map<string, CategoryItem>()

    shopList
      .filter((s: any) => !props.excludeShopIds.includes(s.ID || s.id))
      .forEach((s: any) => {
        const catId = s.CategoryID || s.categoryId || s.CatID || 'default'
        const catName = s.CategoryName || s.categoryName || s.CatName || '未分类'
        const shop: ShopItem = {
          id: s.ID || s.id,
          name: s.Name || s.name || s.ShopName || s.shopName,
          categoryId: catId,
        }
        shops.push(shop)

        if (!categoryMap.has(String(catId))) {
          categoryMap.set(String(catId), {
            id: catId,
            name: catName,
            shops: [],
            checked: false,
            indeterminate: false,
          })
        }
        categoryMap.get(String(catId))!.shops.push(shop)
      })

    categories.push(...categoryMap.values())
  }

  allShops.value = shops
  categoryList.value = categories
}

// 切换商户选中
const toggleShopSelect = (shop: ShopItem) => {
  selectedShopMap[shop.id] = !selectedShopMap[shop.id]
  updateCategoryState()
}

// 分类全选/取消
const handleCategoryCheck = (category: CategoryItem, val: boolean) => {
  category.shops.forEach((shop) => {
    selectedShopMap[shop.id] = val
  })
  updateCategoryState()
}

// 全部选择/取消
const handleSelectAll = (val: boolean | string | number) => {
  const checked = !!val
  allShops.value.forEach((shop) => {
    selectedShopMap[shop.id] = checked
  })
  updateCategoryState()
}

// 更新分类的选中状态
const updateCategoryState = () => {
  categoryList.value.forEach((cat) => {
    const selectedCount = cat.shops.filter((s) => selectedShopMap[s.id]).length
    cat.checked = cat.shops.length > 0 && selectedCount === cat.shops.length
    cat.indeterminate = selectedCount > 0 && selectedCount < cat.shops.length
  })
}

const handleSearchInput = () => {
  // 实时搜索，computed 自动响应
}

// 重置选中
const resetSelection = () => {
  Object.keys(selectedShopMap).forEach((key) => {
    delete selectedShopMap[Number(key)]
  })
  searchKeyword.value = ''
}

// 确认
const handleConfirm = () => {
  emit('selectShop', selectedShops.value)
  dialogVisible.value = false
}

// 关闭
const handleClose = () => {
  dialogVisible.value = false
}

defineExpose({
  handleOpen,
})
</script>

<style scoped lang="scss">
.shop-select-wrapper {
  display: flex;
  height: 500px;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  overflow: hidden;
}

.left-panel {
  flex: 1;
  overflow-y: auto;
  border-right: 1px solid #e4e7ed;
  padding: 12px;

  .select-all {
    padding: 8px 0;
    border-bottom: 1px solid #ebeef5;
    margin-bottom: 8px;
    font-weight: bold;
  }

  .category-list {
    .category-item {
      margin-bottom: 12px;

      .category-header {
        padding: 6px 0;
        font-size: 14px;
      }

      .shop-tags {
        display: flex;
        flex-wrap: wrap;
        gap: 8px;
        padding: 4px 0 4px 24px;

        .shop-tag {
          display: inline-block;
          padding: 4px 12px;
          border: 1px solid #dcdfe6;
          border-radius: 4px;
          font-size: 12px;
          cursor: pointer;
          user-select: none;
          transition: all 0.2s;
          white-space: nowrap;

          &:hover {
            border-color: #409eff;
            color: #409eff;
          }

          &.selected {
            background-color: #409eff;
            color: #fff;
            border-color: #409eff;
          }
        }
      }
    }
  }
}

.right-panel {
  width: 360px;
  display: flex;
  flex-direction: column;
  padding: 12px;

  .search-list {
    flex: 1;
    overflow-y: auto;
    margin-top: 8px;

    .search-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 8px 12px;
      cursor: pointer;
      border-bottom: 1px solid #f0f0f0;

      &:hover {
        background-color: #f5f7fa;
      }

      .search-item-name {
        font-size: 14px;
      }
    }
  }
}
</style>