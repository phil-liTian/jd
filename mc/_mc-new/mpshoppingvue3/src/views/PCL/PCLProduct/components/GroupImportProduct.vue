<template>
  <el-dialog v-model="showProxy" title="导入项目商品" width="80%">
    <el-form :model="importForm" label-width="100px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称：">
            <el-input v-model="importForm.Name" placeholder="请输入商品名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品编码：">
            <el-input v-model="importForm.Code" placeholder="请输入商品编码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label=" ">
            <el-button type="primary" icon="Search" @click="handleSearch">查询</el-button>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item label="集团商品渠道：">
        <el-select v-model="importForm.ChannelID" placeholder="请选择集团商品渠道" style="width: 100%">
          <el-option v-for="channel in channelList" :key="channel.ID" :label="channel.Name" :value="channel.ID" />
        </el-select>
      </el-form-item>
    </el-form>

    <el-divider />

    <div class="import-header">
      <el-button type="primary" @click="handleSelectCategory">关联商品分类,已选择{{ selectedCategories.length }}个分类</el-button>
    </div>

    <el-table :data="productList" border style="width: 100%" v-loading="tableLoading" @selection-change="handleSelectionChange">
      <el-table-column type="selection" width="55" :selectable="handleSelectable" />
      <el-table-column prop="Photo" label="图片" width="100" align="center">
        <template #default="{ row }">
          <el-image v-if="row.Photo" :src="formatImgUrl(row.Photo, 60, 60)" style="width: 60px; height: 60px;" fit="cover" />
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" width="150" />
      <el-table-column prop="ProductName" label="商品名称" min-width="200" show-overflow-tooltip />
      <el-table-column prop="ShopName" label="商户名称" width="150" />
      <el-table-column prop="PropertyValueNames" label="规格名称" width="120" show-overflow-tooltip />
      <el-table-column prop="StoreCount" label="库存" width="100" align="center" />
      <el-table-column prop="SalePrice" label="价格" width="100" align="center" />
      <el-table-column prop="OnSaleStatusDesc" label="上架状态" width="100" align="center" />
      <el-table-column prop="Category1Name" label="一级分类" width="120" />
      <el-table-column prop="Category2Name" label="二级分类" width="120" />
    </el-table>

    <div class="pagination-container">
      <pagination
        v-model:page="pageInfo.pageIndex"
        v-model:limit="pageInfo.pageSize"
        :total="pageInfo.totalCount"
        @pagination="handlePagination"
      />
    </div>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleImport" :loading="importing">导入</el-button>
    </template>
  </el-dialog>

  <!-- 商品分类选择弹窗 -->
  <el-dialog v-model="categoryDialogVisible" title="选择商品分类" width="60%">
    <el-tree
      ref="categoryTreeRef"
      :data="categoryTreeData"
      node-key="ID"
      :props="{ children: 'Children', label: 'Name' }"
      show-checkbox
      :default-checked-keys="selectedCategoryIds"
    />
    <template #footer>
      <el-button @click="categoryDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirmCategory">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'
import Pagination from '@/components/Pagination/index.vue'
import {
  getGroupMallProductAPI,
  groupImportMallProductAPI,
  getChannelListAPI,
  getCustomerCategoryAPI
} from '../api'
import type { GroupImportProduct, CustomerCategory } from '../etypes'
import checkPermission from '@/utils/permission'

interface Props {
  show: boolean
  groupID: number
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'show', emit)

// 导入表单
const importForm = reactive({
  GroupID: 0,
  mallId: store.getters.mallId,
  ChannelID: 0,
  Name: '',
  Code: ''
})

// 商品列表
const productList = ref<GroupImportProduct[]>([])
const selectedProducts = ref<GroupImportProduct[]>([])
const tableLoading = ref(false)
const importing = ref(false)

// 分页信息
const pageInfo = reactive({
  pageIndex: 1,
  pageSize: 20,
  totalCount: 0
})

// 渠道列表
const channelList = ref<any[]>([])

// 商品分类
const categoryDialogVisible = ref(false)
const categoryTreeRef = ref()
const categoryTreeData = ref<CustomerCategory[]>([])
const selectedCategories = ref<CustomerCategory[]>([])
const selectedCategoryIds = ref<number[]>([])

// 获取渠道列表
const getChannelList = async () => {
  try {
    const result = await getChannelListAPI(store.getters.mallId) as any
    if (result?.Code === 1) {
      const channels = result.Data?.ProductChannels || []
      // 只显示第三方渠道
      channelList.value = channels.filter((c: any) => 
        c.SourceType !== 0 && c.SourceType !== 1
      )
      if (channelList.value.length > 0) {
        importForm.ChannelID = channelList.value[0].ID
      }
    }
  } catch (error) {
    console.error('获取渠道列表失败:', error)
  }
}

// 获取商品分类树
const getCategoryTree = async () => {
  try {
    const result = await getCustomerCategoryAPI({
      MallID: store.getters.mallId,
      PageIndex: 1,
      PageSize: 1000
    }) as any
    if (result?.Code === 1) {
      const categories = result.Data?.list || []
      // 构建树形结构
      categoryTreeData.value = buildCategoryTree(categories)
    }
  } catch (error) {
    console.error('获取商品分类失败:', error)
  }
}

// 构建分类树
const buildCategoryTree = (categories: any[]): CustomerCategory[] => {
  const map = new Map<number, CustomerCategory>()
  const roots: CustomerCategory[] = []

  // 先创建所有节点
  categories.forEach(item => {
    map.set(item.ID, {
      ID: item.ID,
      Name: item.Name,
      ParentID: item.ParentID,
      Level: item.Level,
      Children: []
    })
  })

  // 构建树形结构
  categories.forEach(item => {
    const node = map.get(item.ID)
    if (node) {
      if (item.ParentID === 0 || !map.has(item.ParentID)) {
        roots.push(node)
      } else {
        const parent = map.get(item.ParentID)
        if (parent) {
          if (!parent.Children) {
            parent.Children = []
          }
          parent.Children.push(node)
        }
      }
    }
  })

  return roots
}

// 获取商品列表
const getProductList = async () => {
  tableLoading.value = true
  try {
    importForm.GroupID = props.groupID
    const result = await getGroupMallProductAPI({
      groupID: props.groupID,
      mallId: importForm.mallId,
      Name: importForm.Name,
      Code: importForm.Code,
      pageIndex: pageInfo.pageIndex,
      pageSize: pageInfo.pageSize
    }) as any

    if (result?.Code === 1) {
      productList.value = result.Data || []
      pageInfo.totalCount = result.Count || 0
    }
  } catch (error) {
    console.error('获取商品列表失败:', error)
    ElMessage.error('获取商品列表失败')
  } finally {
    tableLoading.value = false
  }
}

// 查询
const handleSearch = () => {
  pageInfo.pageIndex = 1
  getProductList()
}

// 分页
const handlePagination = (e: any) => {
  pageInfo.pageIndex = e.page
  pageInfo.pageSize = e.limit
  getProductList()
}

// 选择变化
const handleSelectionChange = (selection: GroupImportProduct[]) => {
  selectedProducts.value = selection
}

// 判断是否可选
const handleSelectable = (row: GroupImportProduct) => {
  // 已加入商品组的不可选
  return row.GroupID === 0
}

// 选择商品分类
const handleSelectCategory = () => {
  categoryDialogVisible.value = true
}

// 确认选择分类
const handleConfirmCategory = () => {
  const checkedKeys = categoryTreeRef.value?.getCheckedKeys() || []
  const checkedNodes = categoryTreeRef.value?.getCheckedNodes() || []
  selectedCategoryIds.value = checkedKeys
  selectedCategories.value = checkedNodes
  categoryDialogVisible.value = false
}

// 导入
const handleImport = async () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请选择导入商品')
    return
  }

  if (selectedCategories.value.length === 0) {
    ElMessage.warning('请选择分类')
    return
  }

  if (!importForm.ChannelID) {
    ElMessage.warning('请选择集团商品渠道')
    return
  }

  importing.value = true
  try {
    const result = await groupImportMallProductAPI({
      GroupID: props.groupID,
      mallId: importForm.mallId,
      ChannelID: importForm.ChannelID,
      CategoryIdList: selectedCategories.value.map(c => c.ID),
      ProductIDList: selectedProducts.value.map(p => p.ProductID)
    }) as any

    if (result?.Code === 1) {
      ElMessage.success(result.Message || '导入成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(result?.Message || '导入失败')
    }
  } catch (error) {
    console.error('导入失败:', error)
    ElMessage.error('导入失败')
  } finally {
    importing.value = false
  }
}

// 关闭
const handleClose = () => {
  showProxy.value = false
  // 重置表单
  importForm.Name = ''
  importForm.Code = ''
  selectedProducts.value = []
  productList.value = []
  selectedCategories.value = []
  selectedCategoryIds.value = []
  pageInfo.pageIndex = 1
}

// 监听弹窗显示
watch(showProxy, (newVal) => {
  if (newVal) {
    importForm.GroupID = props.groupID
    getChannelList()
    getCategoryTree()
    getProductList()
  }
})
</script>

<style scoped lang="scss">
.import-header {
  margin-bottom: 15px;
}

.pagination-container {
  margin-top: 15px;
  display: flex;
  justify-content: flex-end;
}
</style>