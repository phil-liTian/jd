<template>
  <div class="customer-category-chosen-list-container">
    <el-card>
      <template #header>
        <div class="card-header">
          <span>分类列表</span>
          <div class="header-actions">
            <el-button v-if="canEdit" type="primary" :icon="Plus" @click="handleAdd">
              新增
            </el-button>
            <el-button :icon="Refresh" @click="handleRefresh">
              刷新
            </el-button>
          </div>
        </div>
      </template>

      <el-table v-loading="loading" :data="flattenTableData" border stripe style="width: 100%">
        <el-table-column label="NO." type="index" width="60" align="center" />

        <el-table-column label="图片" width="100" align="center">
          <template #default="{ row }">
            <el-image :src="getImageUrl(row.Photo)" :preview-src-list="[getImageUrl(row.Photo)]" fit="cover"
              style="width: 50px; height: 50px" />
          </template>
        </el-table-column>

        <el-table-column label="分类编号" prop="CustomerCategoryID" width="140" align="center" />

        <el-table-column label="分类名称" prop="Name" min-width="200" />

        <el-table-column label="所属一级分类" min-width="200">
          <template #default="{ row }">
            {{ getParentCategoryName(row) }}
          </template>
        </el-table-column>

        <el-table-column label="移动" width="240" align="center">
          <template #default="{ row, $index }">
            <el-button link :disabled="$index === 0" @click="handleShiftTop(row)">
              置顶
            </el-button>
            <el-button link :disabled="$index === 0" @click="handleShiftUp(row)">
              上移
            </el-button>
            <el-button link :disabled="$index === flattenTableData.length - 1" @click="handleShiftDown(row)">
              下移
            </el-button>
            <el-button link :disabled="$index === flattenTableData.length - 1" @click="handleShiftBottom(row)">
              置底
            </el-button>
          </template>
        </el-table-column>

        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="danger" plain size="small" :icon="Delete" @click="handleDelete(row)">
                删除
              </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-if="!loading && flattenTableData.length === 0" description="暂无数据" />

      <div v-if="canEdit" class="form-actions">
        <el-button type="primary" @click="handleSave">
          保存
        </el-button>
      </div>
    </el-card>

    <!-- 新增对话框 -->
    <el-dialog v-model="addDialogVisible" title="新增分类" width="60%" :close-on-click-modal="false">
      <el-table v-loading="addDialogLoading" :data="availableCategories" border stripe max-height="500">
        <el-table-column label="NO." type="index" width="60" align="center" />

        <el-table-column label="图片" width="80" align="center">
          <template #default="{ row }">
            <el-image :src="getImageUrl(row.Picture)" :preview-src-list="[getImageUrl(row.Picture)]" fit="cover"
              style="width: 50px; height: 50px" />
          </template>
        </el-table-column>

        <el-table-column label="分类编号" prop="ID" width="120" align="center" />

        <el-table-column label="分类名称" prop="Name" min-width="150" />

        <el-table-column label="所属一级分类" prop="Description" min-width="150" />

        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" :icon="Check" @click="handleSelectCategory(row)">
                选择
              </el-button>
            </el-space>
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" :icon="Check" @click="handleSelectCategory(row)">
                选择
              </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Refresh, Plus, Delete, Check } from '@element-plus/icons-vue'
import * as API from './api'
import type { ChosenCategoryItem, CategoryItem, SortAction } from './etypes'
import store from '@/store'

const loading = ref(false)
const addDialogVisible = ref(false)
const addDialogLoading = ref(false)
const tableData = ref<ChosenCategoryItem[]>([])
const availableCategories = ref<CategoryItem[]>([])
const parentCategories = ref<CategoryItem[]>([])

const canEdit = computed(() => {
  return true // 可以根据权限控制
})

const defaultImageSrc = computed(() => {
  return store.getters.mallConfig?.DynamicImagePath + 'mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_50x50_3_0_0.jpg' || ''
})

const flattenTableData = computed(() => {
  const result: ChosenCategoryItem[] = []
  tableData.value.forEach(item => {
    if (item.ChosenCategoryItemList && item.ChosenCategoryItemList.length > 0) {
      item.ChosenCategoryItemList.forEach((subItem, index) => {
        result.push({
          ...subItem,
          index: index + 1
        })
      })
    }
  })
  return result
})

const getImageUrl = (picture: string) => {
  if (!picture) {
    return defaultImageSrc.value
  }
  return picture
}

const getParentCategoryName = (row: ChosenCategoryItem) => {
  const parent = parentCategories.value.find(p => p.ID === row.CustomerCategoryID)
  return parent ? parent.Name : '-'
}

const getList = async () => {
  loading.value = true
  try {
    const params = {
      mallID: store.getters.mallId,
      groupID: store.getters.groupId
    }
    const res: any = await API.GetListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data?.CustomerCategoryChosenList || []
      parentCategories.value = res.Data?.ParentCustomerCategorys || []
    } else {
      ElMessage.error(res.Message || '获取分类列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类列表失败')
  } finally {
    loading.value = false
  }
}

const getAvailableCategories = async () => {
  addDialogLoading.value = true
  try {
    const params = {
      mallID: store.getters.mallId,
      groupID: store.getters.groupId
    }
    const res: any = await API.GetParentListAPI(params)
    if (res.Code === 1) {
      availableCategories.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取可选分类失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取可选分类失败')
  } finally {
    addDialogLoading.value = false
  }
}

const handleRefresh = () => {
  getList()
}

const handleAdd = () => {
  addDialogVisible.value = true
  getAvailableCategories()
}

const handleSelectCategory = (row: CategoryItem) => {
  if (!tableData.value[0]) {
    tableData.value[0] = {
      CustomerCategoryID: 0,
      Name: '',
      Photo: '',
      Rank: 0,
      ChosenCategoryItemList: []
    }
  }

  const newItem: ChosenCategoryItem = {
    CustomerCategoryID: row.ID,
    Name: row.Name,
    Photo: row.Picture,
    Rank: 0
  }

  tableData.value[0].ChosenCategoryItemList.push(newItem)
  addDialogVisible.value = false
  ElMessage.success('添加成功')
}

const handleShiftSort = async (row: ChosenCategoryItem, action: SortAction) => {
  try {
    const params = {
      id: row.ID || row.CustomerCategoryID,
      action: action
    }
    const res: any = await API.ShiftSortAPI(params)
    if (res.Code === 1) {
      ElMessage.success('排序成功')
      getList()
    } else {
      ElMessage.error(res.Message || '排序失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '排序失败')
  }
}

const handleShiftTop = (row: ChosenCategoryItem) => {
  handleShiftSort(row, 1)
}

const handleShiftUp = (row: ChosenCategoryItem) => {
  handleShiftSort(row, 2)
}

const handleShiftDown = (row: ChosenCategoryItem) => {
  handleShiftSort(row, 3)
}

const handleShiftBottom = (row: ChosenCategoryItem) => {
  handleShiftSort(row, 4)
}

const handleDelete = async (row: ChosenCategoryItem) => {
  try {
    await ElMessageBox.confirm('确定要删除该分类吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const params = {
      id: row.ID || row.CustomerCategoryID
    }
    const res: any = await API.DeleteAPI(params)
    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

const handleSave = async () => {
  try {
    const params = {
      mallID: store.getters.mallId,
      groupID: store.getters.groupId,
      CustomerCategoryChosenList: tableData.value
    }
    const res: any = await API.SaveAPI(params)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      getList()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped>
.customer-category-chosen-list-container {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.form-actions {
  margin-top: 20px;
  text-align: center;
  padding: 20px 0;
}
</style>