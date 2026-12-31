<template>
  <el-card >
    <h3>精选分类列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="名称" prop="Name">
            <el-input v-model="searchForm.Name" placeholder="输入名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="所属一级分类" prop="ParentID">
            <el-select v-model="searchForm.ParentID" placeholder="请选择" clearable filterable>
              <el-option label="请选择" :value="undefined" />
              <el-option v-for="item in parentCategoryList" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" :icon="Refresh" @click="getList">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%" row-key="ID">
          <el-table-column label="NO." width="60" align="center">
            <template #default="{ $index }">
              {{ $index + 1 }}
            </template>
          </el-table-column>
          <el-table-column label="图片" width="80" align="center">
            <template #default="{ row }">
              <el-image v-if="row.Picture" :src="formatImgUrl(row.Picture)"
                :preview-src-list="[formatImgUrl(row.Picture)]" fit="cover" style="width: 50px; height: 50px;"
                preview-teleported />
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="ID" label="分类编号" width="100" align="center" />
          <el-table-column prop="Name" label="分类名称" min-width="150">
            <template #default="{ row }">
              {{ row.Name }}
              <div v-if="row.LinkedID > 0" class="link-tag">
                <el-tag v-if="row.GroupID > 0" type="primary" size="small">(集团公共商品库)</el-tag>
                <el-tag v-else type="primary" size="small">(猫酷公共商品库)</el-tag>
              </div>
            </template>
          </el-table-column>
          <el-table-column label="所属一级分类" min-width="120" align="center">
            <template #default="{ row }">
              {{ getParentCategoryName(row.ParentID) }}
            </template>
          </el-table-column>
          <el-table-column label="移动" width="260" align="center">
            <template #default="{ row, $index }">
              <el-button plain size="small" :disabled="$index === 0" @click="handleShiftTop(row, $index)">置顶</el-button>
              <el-button plain size="small" :disabled="$index === 0" @click="handleShiftUp(row, $index)">上移</el-button>
              <el-button plain size="small" :disabled="$index === tableData.length - 1"
                @click="handleShiftDown(row, $index)">下移</el-button>
              <el-button plain size="small" :disabled="$index === tableData.length - 1"
                @click="handleShiftBottom(row, $index)">置底</el-button>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="180" align="center" fixed="right">
            <template #default="{ row, $index }">
              <el-space wrap style="margin:12px 0;">
                <el-button plain size="small" type="danger" :icon="Delete"
                  @click="handleDelete(row, $index)">删除</el-button>
                <el-button plain size="small" type="primary" :icon="CopyDocument"
                  @click="handleCopyLink(row)">复制链接</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0" v-if="!ispcl">
        <tabelPagination v-model:page="pagination.pageIndex" v-model:limit="pagination.pageSize"
          :total="pagination.total" @pagination="handlePagination" />
      </el-form-item>
    </el-form>

    <!-- 新增弹窗 -->
    <el-dialog v-model="dialogVisible" title="新增分类" width="60%" :close-on-click-modal="false">
      <el-form :model="dialogForm" label-width="120px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="一级分类名称">
              <el-select v-model="dialogForm.ParentID" placeholder="请选择" filterable clearable>
                <el-option label="请选择" :value="undefined" />
                <el-option v-for="item in parentCategoryList" :key="item.ID" :label="item.Name" :value="item.ID" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="二级分类名称">
              <el-input v-model="dialogForm.Name" placeholder="请输入二级分类名称" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="4">
            <el-button type="primary" :icon="Search" @click="getCategoryList">查询</el-button>
          </el-col>
        </el-row>
      </el-form>
      <div class="category-content">
        <el-table v-loading="categoryLoading" :data="categoryTableData" border stripe height="400">
          <el-table-column label="NO." width="60" align="center">
            <template #default="{ $index }">
              {{ $index + 1 }}
            </template>
          </el-table-column>
          <el-table-column label="图片" width="80" align="center">
            <template #default="{ row }">
              <el-image v-if="row.Picture" :src="formatImgUrl(row.Picture)"
                :preview-src-list="[formatImgUrl(row.Picture)]" fit="cover" style="width: 50px; height: 50px;"
                preview-teleported />
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="ID" label="分类编号" width="100" align="center" />
          <el-table-column prop="Name" label="分类名称" min-width="150" />
          <el-table-column label="所属一级分类" min-width="120" align="center">
            <template #default="{ row }">
              {{ getParentCategoryName(row.ParentID) }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button plain size="small" @click="handleCategorySelect(row)">选择</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
                <el-button plain size="small" @click="handleCategorySelect(row)">选择</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
                <el-button plain size="small" @click="handleCategorySelect(row)">选择</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
                <el-button plain size="small" @click="handleCategorySelect(row)">选择</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Delete, Plus, Refresh, CopyDocument } from '@element-plus/icons-vue'
import clipboard3 from 'vue-clipboard3'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'
import * as API from './api'
import type { CustomerCategorySearchParams, CustomerCategory, ParentCategoryItem } from './etypes'
import tabelPagination from '@/components/Pagination/index.vue'
const formRef = ref()
const { toClipboard } = clipboard3()
const route = useRoute()
const ispcl = ref(route.query.ispcl === '1')
// 商品来源：4-公共商品库，1-自建 5:集团公共 9：第三方导入
const productSource = ref(ispcl.value ? 4 : 1)

// 查询表单
const searchForm = reactive<CustomerCategorySearchParams>({
  Name: '',
  ParentID: undefined,
  ProductSource: productSource.value,
  MallID: store.getters.mallId,
  IsParent: false,
  IsChosen: true,
  PageIndex: 1,
  PageSize: 10,
  Status: 1,
})

// 列表数据
const loading = ref(false)
const tableData = ref<CustomerCategory[]>([])
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

// 一级分类列表
const parentCategoryList = ref<ParentCategoryItem[]>([])

// 弹窗
const dialogVisible = ref(false)
const dialogForm = reactive({
  ParentID: undefined as number | undefined,
  Name: ''
})
const categoryLoading = ref(false)
const categoryTableData = ref<CustomerCategory[]>([])

// 获取父分类名称
const getParentCategoryName = (parentId: number) => {
  const parent = parentCategoryList.value.find(item => item.ID === parentId)
  return parent ? parent.Name : '-'
}

// 获取精选分类列表
const getList = async () => {
  loading.value = true
  try {
    const params: CustomerCategorySearchParams = {
      ...searchForm,
      MallID: store.getters.mallId,
      ProductSource: productSource.value,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize
    }
    let res: any = null
    if (ispcl.value) {
      params.PageSize = 10000
      res = await API.GetListPCLAPI(params)
    } else {
      res = await API.GetListAPI(params)
    }

    if (res.Code === 1) {
      tableData.value = res.Data?.CustomerCategorys || []
      pagination.total = res.Data?.CustomerCategoryCount || 0
      // 按 ChosenRank 排序
      tableData.value.sort((a, b) => (a.ChosenRank || 0) - (b.ChosenRank || 0))
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 分页
const handlePagination = (e: { page: number; limit: number }) => {
  pagination.pageIndex = e.page
  pagination.pageSize = e.limit
  getList()
}

// 获取一级分类列表
const getParentCategoryList = async () => {
  try {
    const params = {
      MallID: store.getters.mallId,
      ProductSource: productSource.value,
      IsParent: true,
      IsChosen: false,
      Status: 1,
      PageIndex: 1,
      PageSize: 10000
    }
    let res: any = null
    if (ispcl.value) {
      res = await API.GetParentListPCLAPI(params)
    } else {
      res = await API.GetParentListAPI(params)
    }
    if (res.Code === 1) {
      parentCategoryList.value = res.Data?.CustomerCategorys || []
    }
  } catch (error) {
    console.error('获取一级分类列表失败:', error)
  }
}

// 查询
const handleSearch = () => {
  pagination.pageIndex = 1
  getList()
}

// 新增
const handleAdd = () => {
  dialogForm.ParentID = undefined
  dialogForm.Name = ''
  dialogVisible.value = true
  getCategoryList()
}

// 获取弹窗分类列表
const getCategoryList = async () => {
  categoryLoading.value = true
  try {
    const params: any = {
      MallID: store.getters.mallId,
      ParentID: dialogForm.ParentID,
      ProductSource: productSource.value,
      IsParent: false,
      IsChosen: false,
      Status: 1,
      Name: dialogForm.Name || undefined,
      PageIndex: 1,
      PageSize: 10000
    }
    let res: any = null
    if (ispcl.value) {
      res = await API.GetListPCLAPI(params)
    } else {
      res = await API.GetListAPI(params)
    }
    if (res.Code === 1) {
      categoryTableData.value = res.Data?.CustomerCategorys || []
    }
  } catch (error) {
    console.error('获取分类列表失败:', error)
  } finally {
    categoryLoading.value = false
  }
}

// 选择分类 - 添加到精选
const handleCategorySelect = async (row: CustomerCategory) => {
  // 检查是否已添加
  const exists = tableData.value.find(item => item.ID === row.ID)
  if (exists) {
    ElMessage.warning('该项已经被添加,不能再次添加')
    return
  }

  try {
    const params = {
      MallID: store.getters.mallId,
      ProductSource: productSource.value,
      ID: row.ID,
      IsChosen: true,
      ChosenRank: tableData.value.length
    }
    let res: any = null
    if (ispcl.value) {
      res = await API.AddChosenPCLAPI(params)
    } else {
      res = await API.AddChosenAPI(params)
    }
    if (res.Code === 1) {
      ElMessage.success('添加成功')
      dialogVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '添加失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '添加失败')
  }
}

// 移动位置 - 更新排序
const updateCategorySort = async () => {
  const categoryList = tableData.value.map((item, index) => ({
    MallID: store.getters.mallId,
    ID: item.ID,
    IsChosen: true,
    ProductSource: productSource.value,
    ChosenRank: index
  }))

  try {
    let res: any = null
    if (ispcl.value) {
      res = await API.UpdateChosenPCLAPI(categoryList)
    } else {
      res = await API.UpdateChosenAPI(categoryList)
    }
    if (res.Code !== 1) {
      ElMessage.error(res.Message || '排序更新失败')
      getList() // 重新获取列表恢复状态
    }
  } catch (error: any) {
    ElMessage.error(error.message || '排序更新失败')
    getList()
  }
}

// 置顶
const handleShiftTop = (row: CustomerCategory, index: number) => {
  tableData.value.splice(index, 1)
  tableData.value.unshift(row)
  updateCategorySort()
}

// 上移
const handleShiftUp = (row: CustomerCategory, index: number) => {
  if (index > 0) {
    tableData.value.splice(index, 1)
    tableData.value.splice(index - 1, 0, row)
    updateCategorySort()
  }
}

// 下移
const handleShiftDown = (row: CustomerCategory, index: number) => {
  if (index < tableData.value.length - 1) {
    tableData.value.splice(index, 1)
    tableData.value.splice(index + 1, 0, row)
    updateCategorySort()
  }
}

// 置底
const handleShiftBottom = (row: CustomerCategory, index: number) => {
  tableData.value.splice(index, 1)
  tableData.value.push(row)
  updateCategorySort()
}

// 复制链接
const handleCopyLink = async (row: CustomerCategory) => {
  const mallId = store.getters.mallId
  const link = `${config.mdomain}/a/shopping/${mallId}/product/list?cateID=${row.ID}`
  try {
    await toClipboard(link)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}

// 删除 - 从精选中移除
const handleDelete = (row: CustomerCategory, index: number) => {
  ElMessageBox.confirm('确认要删除该条数据？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      // 通过设置 IsChosen 为 false 来移除
      const params = [{
        MallID: store.getters.mallId,
        ID: row.ID,
        IsChosen: false,
        ProductSource: productSource.value,
        ChosenRank: index
      }]
      let res: any = null
      if (ispcl.value) {
        res = await API.UpdateChosenPCLAPI(params)
      } else {
        res = await API.UpdateChosenAPI(params)
      }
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

onMounted(() => {
  getParentCategoryList()
  getList()
})
</script>

<style scoped lang="scss">
.category-content {
  margin-top: 20px;
  max-height: 500px;
  overflow-y: auto;
}

.link-tag {
  margin-top: 5px;
}
</style>