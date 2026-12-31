<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="商品名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入商品名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="商品编码：">
        <el-input v-model="searchForm.Code" placeholder="请输入商品编码" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="上架" :value="1" />
          <el-option label="下架" :value="3" />
        </el-select>
      </el-form-item>

      <el-form-item label="分类：">
        <el-select v-model="searchForm.CategoryID" placeholder="请选择分类" clearable filterable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option v-for="item in categoryList" :key="item.id" :label="item.label" :value="item.id" />
        </el-select>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <el-table v-else :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="Name" label="商品名称" min-width="150" align="center" />
        <el-table-column prop="Code" label="商品编码" width="120" align="center" />
        <el-table-column prop="CategoryName" label="分类" width="120" align="center" />
        <el-table-column prop="Price" label="售价" width="100" align="center" />
        <el-table-column prop="CostPrice" label="成本价" width="100" align="center" />
        <el-table-column prop="Status" label="状态" width="100" align="center">
          <template #default="{ row }">
            <el-tag v-if="row.Status === 1" type="success">上架</el-tag>
            <el-tag v-else-if="row.Status === 3" type="warning">下架</el-tag>
            <el-tag v-else type="info">未知</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" align="center">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link :icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
              <el-button type="danger" link :icon="Delete" size="small" @click="handleDelete(row)">删除</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Plus, Refresh, Edit, Delete } from '@element-plus/icons-vue'
import { getProductListAPI, getProductTypeCategoryAPI } from '../api'
import type { ProductSearch, ProductModel } from '../etypes'
import store from '@/store'

const router = useRouter()
const formRef = ref()

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)

const searchForm = reactive({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  Code: '',
  Status: null as number | null,
  CategoryID: null as number | null,
  ChannelID: null as number | null,
})

const tableData = ref<ProductModel[]>([])
const loading = ref(false)
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

// 品类列表（平铺）
interface CategoryOption {
  id: number
  label: string
  level: number
}
const categoryList = ref<CategoryOption[]>([])

// 递归平铺品类树
const flattenTree = (nodes: any[], level = 0): CategoryOption[] => {
  const result: CategoryOption[] = []
  for (const node of nodes) {
    result.push({
      id: node.PositionTypeBasicID ?? node.id,
      label: (level > 0 ? '　'.repeat(level) : '') + (node.Name ?? node.text),
      level,
    })
    if (node.Children && node.Children.length > 0) {
      result.push(...flattenTree(node.Children, level + 1))
    }
  }
  return result
}

// 加载商品品类（参考 ProductType/Index.cshtml 中 MyProductType 接口逻辑）
const loadCategoryList = async () => {
  try {
    const res: any = await getProductTypeCategoryAPI({
      mallId: mallId.value,
      productTypeId: 0,
    })
    if (res.Code === 1) {
      categoryList.value = flattenTree(res.Data || [])
    }
  } catch (error) {
    console.error('获取品类失败:', error)
  }
}

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.Name = ''
  searchForm.Code = ''
  searchForm.Status = null
  searchForm.CategoryID = null
  searchForm.ChannelID = null
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  router.push({
    name: 'ShopProduct-Add',
    query: { pgtype: 'add', shopId: shopId.value, mallId: mallId.value },
  })
}

const handleEdit = (row: ProductModel) => {
  router.push({
    name: 'ShopProduct-Add',
    query: { pgtype: 'edit', shopId: shopId.value, mallId: mallId.value, id: row.ID },
  })
}

const handleDelete = (row: ProductModel) => {
  ElMessageBox.confirm('确定要删除此商品吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      ElMessage.success('删除成功')
      loadTableData()
    })
    .catch(() => { })
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      PageIndex: pagination.page,
      PageSize: pagination.limit,
      ShopID: shopId.value,
      MallID: mallId.value,
    }
    const result: any = await getProductListAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data?.Products || []
      pagination.total = result.Data?.Count || 0
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
      pagination.total = 0
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
    pagination.total = 0
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadCategoryList()
  loadTableData()
})
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>