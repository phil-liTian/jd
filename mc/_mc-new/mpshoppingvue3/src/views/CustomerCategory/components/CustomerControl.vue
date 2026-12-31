<template>
  <el-dialog v-model="dialogVisible" title="选择商品分类" width="80%" :close-on-click-modal="false" custom-class="category-control-dialog" @close="handleClose">
    <div class="search-bar">
      <div class="select-all">
        <el-checkbox v-model="selectAll" @change="handleSelectAll">全部分类</el-checkbox>
      </div>
      <div class="search-input-wrap">
        <el-input v-model="searchKey" placeholder="搜索选择二级分类" clearable @input="handleSearch" />
      </div>
    </div>

    <div class="category-list" v-loading="loading">
      <div v-for="parent in filteredParentCategories" :key="parent.ID" class="category-group">
        <div class="category-title">
          <el-checkbox :model-value="isParentAllSelected(parent.ID)" @change="(val) => handleSelectParentCategory(parent.ID, val)">
            {{ parent.Name }}
          </el-checkbox>
        </div>
        <div class="category-items">
          <el-tag
            v-for="category in getChildrenByParent(parent.ID)"
            :key="category.ID"
            :type="isCategorySelected(category.ID) ? 'primary' : 'info'"
            :effect="isCategorySelected(category.ID) ? 'dark' : 'plain'"
            class="category-tag"
            @click="toggleCategorySelection(category.ID)"
          >
            {{ category.Name }}
          </el-tag>
        </div>
      </div>

      <div v-if="searchResults.length > 0 && searchKey" class="search-results">
        <div v-for="category in searchResults" :key="category.ID" class="search-result-item">
          <span class="category-name">{{ category.Name }}</span>
          <el-checkbox :model-value="isCategorySelected(category.ID)" @change="toggleCategorySelection(category.ID)" />
        </div>
      </div>

      <el-empty v-if="!loading && !hasData" description="暂无数据" />
    </div>

    <template #footer>
      <div class="selected-info">已选择 {{ selectedCategories.length }} 个分类</div>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :disabled="!allowConfirm"> 确定 </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import * as API from '../api'
import type { CategoryControlData, CategoryItem } from '../etypes'
import store from '@/store'

interface Props {
  modelValue: boolean
  selectedIds?: number[]
  isOnlyShow?: boolean
}

interface Emits {
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm', ids: number[]): void
}

const props = withDefaults(defineProps<Props>(), {
  selectedIds: () => [],
  isOnlyShow: false,
})

const emit = defineEmits<Emits>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val),
})

const loading = ref(false)
const searchKey = ref('')
const selectAll = ref(false)
const categoryData = ref<CategoryControlData>({
  data: [],
  data2: [],
})
const selectedCategories = ref<number[]>([...props.selectedIds])
const lastSelectedData = ref<number[]>([...props.selectedIds])
const searchResults = ref<CategoryItem[]>([])

const filteredParentCategories = computed(() => {
  if (searchKey.value) {
    const parentIds = new Set(searchResults.value.map((item) => item.ParentID))
    return categoryData.value.data2.filter((item) => parentIds.has(item.ID))
  }
  return categoryData.value.data2
})

const hasData = computed(() => {
  if (searchKey.value) {
    return searchResults.value.length > 0
  }
  return categoryData.value.data.length > 0 || categoryData.value.data2.length > 0
})

const allowConfirm = computed(() => {
  return !props.isOnlyShow
})

const fetchCategoryData = async () => {
  loading.value = true
  try {
    const res: any = await API.CustomerCategoryCustomerControlGetItemAPI({
      mallId: store.getters.mallId,
      groupId: store.getters.groupId,
    })

    if (res.Code === 1) {
      categoryData.value = res.Data || { data: [], data2: [] }
    } else {
      ElMessage.error(res.Message || '获取分类数据失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类数据失败')
  } finally {
    loading.value = false
  }
}

const getChildrenByParent = (parentId: number): CategoryItem[] => {
  if (searchKey.value) {
    return searchResults.value.filter((item) => item.ParentID === parentId)
  }
  return categoryData.value.data.filter((item) => item.ParentID === parentId)
}

const isCategorySelected = (categoryId: number): boolean => {
  return selectedCategories.value.includes(categoryId)
}

const isParentAllSelected = (parentId: number): boolean => {
  const children = getChildrenByParent(parentId)
  return children.length > 0 && children.every((child) => isCategorySelected(child.ID))
}

const toggleCategorySelection = (categoryId: number) => {
  const index = selectedCategories.value.indexOf(categoryId)
  if (index === -1) {
    selectedCategories.value.push(categoryId)
  } else {
    selectedCategories.value.splice(index, 1)
  }
  updateSelectAllStatus()
}

const handleSelectParentCategory = (parentId: number, selected: boolean) => {
  const children = getChildrenByParent(parentId)
  children.forEach((child) => {
    const index = selectedCategories.value.indexOf(child.ID)
    if (selected && index === -1) {
      selectedCategories.value.push(child.ID)
    } else if (!selected && index !== -1) {
      selectedCategories.value.splice(index, 1)
    }
  })
  updateSelectAllStatus()
}

const handleSelectAll = (selected: boolean) => {
  const allChildren = categoryData.value.data
  allChildren.forEach((child) => {
    const index = selectedCategories.value.indexOf(child.ID)
    if (selected && index === -1) {
      selectedCategories.value.push(child.ID)
    } else if (!selected && index !== -1) {
      selectedCategories.value.splice(index, 1)
    }
  })
  updateSelectAllStatus()
}

const updateSelectAllStatus = () => {
  const allSelected = categoryData.value.data.every((child) => isCategorySelected(child.ID))
  selectAll.value = allSelected

  // 更新父分类选中状态
  const parents = categoryData.value.data2
  parents.forEach((parent) => {
    const children = getChildrenByParent(parent.ID)
    if (children.length > 0) {
      const allChildrenSelected = children.every((child) => isCategorySelected(child.ID))
      // 更新 UI 状态
    }
  })
}

const handleSearch = () => {
  const key = searchKey.value.trim().toLowerCase()

  if (!key) {
    searchResults.value = []
    return
  }

  searchResults.value = categoryData.value.data.filter((category) => category.Name && category.Name.toLowerCase().includes(key)).slice(0, 10)
}

const handleClose = () => {
  // 重置为上次选择的数据
  searchKey.value = ''
  searchResults.value = []
  selectedCategories.value = [...lastSelectedData.value]
  emit('update:modelValue', false)
}

const handleConfirm = () => {
  lastSelectedData.value = [...selectedCategories.value]
  emit('confirm', selectedCategories.value)
  emit('update:modelValue', false)
}

// 监听 modelValue 变化，打开时加载数据
watch(
  () => props.modelValue,
  (newVal) => {
    if (newVal) {
      fetchCategoryData()
      selectedCategories.value = [...props.selectedIds]
      lastSelectedData.value = [...props.selectedIds]
    }
  }
)

onMounted(() => {
  if (props.modelValue) {
    fetchCategoryData()
  }
})
</script>

<style scoped>
.category-control-dialog {
  --el-dialog-width: 80%;
}

.search-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20px;
  background-color: #f5f5f5;
}

.select-all {
  flex-shrink: 0;
}

.search-input-wrap {
  flex: 1;
  margin-left: 20px;
  max-width: 400px;
}

.category-list {
  max-height: calc(100vh - 400px);
  overflow-y: auto;
  padding: 20px;
}

.category-group {
  margin-bottom: 30px;
}

.category-title {
  padding: 10px 0;
  border-bottom: 1px solid #e4e7ed;
  margin-bottom: 15px;
}

.category-items {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  padding: 10px 0;
}

.category-tag {
  cursor: pointer;
  transition: all 0.3s;
  width: 120px;
  height: 32px;
  line-height: 30px;
  padding: 0 10px;
  text-align: center;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.category-tag:hover {
  transform: translateY(-2px);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.search-results {
  background-color: #fff;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  padding: 10px;
  max-height: 400px;
  overflow-y: auto;
}

.search-result-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 12px;
  border-bottom: 1px solid #f0f0f0;
  cursor: pointer;
}

.search-result-item:hover {
  background-color: #f5f7fa;
}

.search-result-item .category-name {
  font-size: 14px;
  color: #606266;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  gap: 12px;
}

.selected-info {
  margin-right: auto;
  font-size: 14px;
  color: #606266;
}

.selected-info em {
  color: #409eff;
  font-style: normal;
  margin: 0 4px;
}
</style>
