<template>

  <!-- 顶部工具栏 -->
  <el-card class="toolbar-card">
    <template #header>
      <div class="card-header">
        <span class="card-title">精选分类列表</span>
        <div class="card-actions">
          <el-button :icon="Refresh" @click="getList">刷新</el-button>
        </div>
      </div>
    </template>
  </el-card>

  <!-- 数据表格 -->
  <el-card class="table-card">
    <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%" row-key="id">
      <el-table-column label="NO." width="80" align="center">
        <template #default="{ $index }">
          {{ $index + 1 }}
        </template>
      </el-table-column>
      <el-table-column label="图片" width="100" align="center">
        <template #default="{ row }">
          <el-image :src="getImageUrl(row.picture)" :preview-src-list="[getImageUrl(row.picture)]" fit="cover"
            style="width: 50px; height: 50px;" preview-teleported />
        </template>
      </el-table-column>
      <el-table-column prop="id" label="分类编号" width="140" align="center" />
      <el-table-column prop="name" label="分类名称" min-width="200">
        <template #default="{ row }">
          {{ row.name }}
          <div v-if="productSource === 2 && row.linkedId > 0" class="link-tag">
            <el-tag v-if="row.groupId > 0" type="info" size="small">(集团公共商品库)</el-tag>
            <el-tag v-else type="info" size="small">(猫酷公共商品库)</el-tag>
          </div>
        </template>
      </el-table-column>
      <el-table-column label="所属一级分类" min-width="150" align="center">
        <template #default="{ row }">
          {{ getCategoryNames(row) }}
        </template>
      </el-table-column>
      <el-table-column label="移动" width="280" align="center">
        <template #default="{ row }">
          <el-button plain size="small" :disabled="$index === 0" @click="handleShiftTop(row)">
            置顶
          </el-button>
          <el-button plain size="small" :disabled="$index === 0" @click="handleShiftUp(row)">
            上移
          </el-button>
          <el-button plain size="small" :disabled="$index === tableData.length - 1" @click="handleShiftDown(row)">
            下移
          </el-button>
          <el-button plain size="small" :disabled="$index === tableData.length - 1" @click="handleShiftBottom(row)">
            置底
          </el-button>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="200" align="center" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button plain size="small" type="danger" :icon="Delete" @click="handleDelete(row)">
              删除
            </el-button>
            <el-button plain size="small" :icon="CopyDocument" @click="handleCopyLink(row)">
              复制链接
            </el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>
  </el-card>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Refresh, Delete, CopyDocument } from '@element-plus/icons-vue'
import store from '@/store'
import * as API from './api'
import type { CategoryItem, SortAction, ShiftSortParams, DeleteParams } from './etypes'

// 默认图片
const defaultImageUrl = ref('https://via.placeholder.com/50')

// 列表数据
const loading = ref(false)
const tableData = ref<CategoryItem[]>([])

// 商品来源
const productSource = ref(2) // 2: 自建商品

// 获取图片URL
const getImageUrl = (picture: string) => {
  return picture || defaultImageUrl.value
}

// 获取分类名称
const getCategoryNames = (row: CategoryItem) => {
  // 这里需要根据 parentId 查找父分类名称
  // 暂时返回空字符串
  return ''
}

// 获取列表
const getList = async () => {
  loading.value = true
  try {
    const res: any = await API.GetListAPI({
      mallId: store.getters.mallId,
      isParent: false,
      isChosen: true,
      productSource: productSource.value
    })
    if (res.Code === 1) {
      tableData.value = res.Data.Data || []
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 排序操作
const handleShiftSort = async (row: CategoryItem, action: SortAction) => {
  try {
    const params: ShiftSortParams = {
      id: row.id,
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

// 置顶
const handleShiftTop = (row: CategoryItem) => {
  handleShiftSort(row, 1)
}

// 上移
const handleShiftUp = (row: CategoryItem) => {
  handleShiftSort(row, 2)
}

// 下移
const handleShiftDown = (row: CategoryItem) => {
  handleShiftSort(row, 3)
}

// 置底
const handleShiftBottom = (row: CategoryItem) => {
  handleShiftSort(row, 4)
}

// 删除
const handleDelete = (row: CategoryItem) => {
  ElMessageBox.confirm('确认删除该分类吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const params: DeleteParams = { id: row.id }
      const res: any = await API.DeleteAPI(params)
      if (res.Code === 1) {
        ElMessage.success('删除成功')
        getList()
      } else {
        ElMessage.error(res.Message || '删除失败')
      }
    } catch (error: any) {
      ElMessage.error(error.message || '删除失败')
    }
  })
}

// 复制链接
const handleCopyLink = (row: CategoryItem) => {
  const link = `${config.mdomain}/v/shopping/productlist?cateID=${row.id}&mid=${store.getters.mallId}`
  console.log(link)

  // 使用 Clipboard API
  if (navigator.clipboard) {
    navigator.clipboard.writeText(link).then(() => {
      ElMessage.success('复制成功')
    }).catch(() => {
      ElMessage.error('复制失败')
    })
  } else {
    // 降级方案
    const textArea = document.createElement('textarea')
    textArea.value = link
    document.body.appendChild(textArea)
    textArea.select()
    try {
      document.execCommand('copy')
      ElMessage.success('复制成功')
    } catch (err) {
      ElMessage.error('复制失败')
    }
    document.body.removeChild(textArea)
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.toolbar-card {
  margin-bottom: 20px;
}

.table-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-title {
  font-size: 16px;
  font-weight: bold;
}

.card-actions {
  display: flex;
  gap: 10px;
}

.link-tag {
  margin-top: 5px;
}
</style>
