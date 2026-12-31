<template>
  <el-dialog v-model="visible" title="导入渠道商品" width="80%" :close-on-click-modal="false" @close="handleClose">
    <el-tabs v-model="activeTab" @tab-change="handleTabChange">
      <el-tab-pane v-if="authRMIS" label="昂捷" name="RMIS" />
      <el-tab-pane v-if="authFulu" label="福禄" name="Fulu" />
    </el-tabs>

    <!-- 搜索表单 -->
    <el-form :inline="true" :model="searchForm" class="search-form">
      <el-form-item label="商品名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入商品名称" clearable />
      </el-form-item>
      <el-form-item label="商品SKU编码：">
        <el-input v-model="searchForm.SkuCode" placeholder="请输入SKU编码" clearable />
      </el-form-item>
      <el-form-item v-if="activeTab === 'Fulu'" label="商品类型：">
        <el-select v-model="searchForm.ProductType" placeholder="请选择" clearable>
          <el-option label="全部" value="" />
          <el-option label="卡密" value="卡密" />
          <el-option label="直充" value="直充" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" icon="Search" @click="handleSearch">搜索</el-button>
      </el-form-item>
    </el-form>

    <!-- 商品列表 -->
    <el-table :data="tableData" border stripe v-loading="loading" @selection-change="handleSelectionChange">
      <el-table-column type="selection" width="55" :selectable="(row: any) => !row.isImported" />
     <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <span v-if="row.isImported" style="color: #20B2AA; font-size: 12px;">已导入</span>
        </template>
      </el-table-column>
        <el-table-column label="图片" width="100">
        <template #default="{ row }">
          <el-image :src="formatImgUrl(row.c_picture,80,80)" :preview-src-list="[row.c_picture || defaultImage]" fit="cover"
            style="width: 60px; height: 60px;" />
        </template>
      </el-table-column>
      <el-table-column prop="c_depth" label="商品编码" width="120" />
      <el-table-column prop="c_gcode" label="商品SKU编码" width="120" />
      <el-table-column prop="c_barcode" label="条码" width="120" />
      <el-table-column prop="c_name" label="商品名称" min-width="300" show-overflow-tooltip />
      <el-table-column prop="c_brand" label="品牌" width="120" />
      <el-table-column prop="c_price" label="零售价" width="100" />
      <el-table-column prop="c_type" label="商品类型" width="100" />
      
    </el-table>

    <!-- 分页 -->
    <el-pagination v-model:current-page="searchForm.PageIndex" v-model:page-size="searchForm.PageSize"
      :total="totalCount" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
      @size-change="loadData" @current-change="loadData" style="margin-top: 16px; justify-content: flex-end" />

    <!-- 关联商品分类 -->
    <el-dialog v-model="categoryVisible" title="关联商品分类" width="900px" append-to-body>
      <div class="category-dialog">
        <!-- 顶部：全部分类 + 搜索 -->
        <div class="category-header">
          <el-checkbox v-model="selectAll" :indeterminate="isIndeterminate" @change="handleSelectAll">
            全部分类
          </el-checkbox>
          <el-input
            v-model="categorySearch"
            placeholder="搜索选择二级分类"
            clearable
            style="width: 260px"
            @input="handleCategorySearch"
          >
            <template #suffix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>
        </div>
        <!-- 分类列表 -->
        <div class="category-list">
          <template v-for="parent in filteredParentCategories" :key="parent.ID">
            <div class="parent-row">
              <el-checkbox
                v-model="parentChecked[parent.ID]"
                :indeterminate="parentIndeterminate[parent.ID]"
                @change="(val: boolean) => handleParentCheck(val, parent.ID)"
              >
                {{ parent.Name }}
              </el-checkbox>
            </div>
            <div class="children-row">
              <el-checkbox
                v-for="child in getChildrenOf(parent.ID)"
                :key="child.ID"
                v-model="childChecked[child.ID]"
                class="child-tag"
                @change="() => updateParentState(parent.ID)"
              >
                {{ child.Name }}
              </el-checkbox>
            </div>
          </template>
        </div>
      </div>
      <template #footer>
        <el-button @click="categoryVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmCategory">确定</el-button>
      </template>
    </el-dialog>

    <template #footer>
      <el-form>
        <el-form-item label="商户：">
          <el-row :gutter="24">
            <el-col :span="16"> <el-select v-model="shopId" placeholder="请选择商户" filterable>
                <el-option v-for="item in shopList" :key="item.ID" :label="item.Name" :value="item.ID" />
              </el-select></el-col>
            <el-col :span="8">
              <el-button type="primary" @click="selectCategory">关联商品分类,已选择 {{ selectedCategories.length }}
                个分类</el-button>
            </el-col>
          </el-row>
        </el-form-item>
      </el-form>
      <el-button type="danger" @click="handleImport">导入</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { get3tpProductsAPI, import3tpProductAPI, getCategoryTreeAPI } from '../api'
import type { Shop } from '../etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
// 默认图片

const props = defineProps<{
  shopList: Shop[]
}>()

const visible = ref(false)
const loading = ref(false)
const activeTab = ref('RMIS')
const authRMIS = ref(false)
const authFulu = ref(false)
const shopId = ref(0)
const tableData = ref<any[]>([])
const totalCount = ref(0)
const selectedProducts = ref<any[]>([])
const selectedCategories = ref<any[]>([])
const categoryVisible = ref(false)
// 分类原始数据
const parentCategories = ref<any[]>([])
const childCategories = ref<any[]>([])
// 搜索
const categorySearch = ref('')
const filteredChildIDs = ref<Set<number>>(new Set())
// checkbox 状态
const parentChecked = ref<Record<number, boolean>>({})
const parentIndeterminate = ref<Record<number, boolean>>({})
const childChecked = ref<Record<number, boolean>>({})
const selectAll = ref(false)
const isIndeterminate = ref(false)

// 根据搜索过滤一级分类（只显示有匹配二级分类的父分类，或搜索为空时显示全部）
const filteredParentCategories = computed(() => {
  if (!categorySearch.value) return parentCategories.value
  return parentCategories.value.filter(p =>
    filteredChildIDs.value.size > 0 && childCategories.value.some(c => c.ParentID === p.ID && filteredChildIDs.value.has(c.ID))
  )
})

const getChildrenOf = (parentId: number) => {
  if (!categorySearch.value) return childCategories.value.filter(c => c.ParentID === parentId)
  return childCategories.value.filter(c => c.ParentID === parentId && filteredChildIDs.value.has(c.ID))
}

const handleCategorySearch = (val: string) => {
  if (!val) {
    filteredChildIDs.value = new Set()
    return
  }
  const matched = childCategories.value.filter(c => c.Name.includes(val)).map(c => c.ID)
  filteredChildIDs.value = new Set(matched)
}

const updateParentState = (parentId: number) => {
  const children = getChildrenOf(parentId)
  if (children.length === 0) {
    parentChecked.value[parentId] = false
    parentIndeterminate.value[parentId] = false
    return
  }
  const checkedCount = children.filter(c => childChecked.value[c.ID]).length
  parentChecked.value[parentId] = checkedCount === children.length
  parentIndeterminate.value[parentId] = checkedCount > 0 && checkedCount < children.length
  updateSelectAllState()
}

const updateSelectAllState = () => {
  const allChildren = childCategories.value
  const checkedCount = allChildren.filter(c => childChecked.value[c.ID]).length
  selectAll.value = checkedCount === allChildren.length && allChildren.length > 0
  isIndeterminate.value = checkedCount > 0 && checkedCount < allChildren.length
}

const handleParentCheck = (val: boolean, parentId: number) => {
  const children = getChildrenOf(parentId)
  children.forEach(c => { childChecked.value[c.ID] = val })
  parentIndeterminate.value[parentId] = false
  updateSelectAllState()
}

const handleSelectAll = (val: boolean) => {
  // 全选/取消全选所有子分类
  childCategories.value.forEach(c => { childChecked.value[c.ID] = val as boolean })
  parentCategories.value.forEach(p => {
    parentChecked.value[p.ID] = val as boolean
    parentIndeterminate.value[p.ID] = false
  })
  isIndeterminate.value = false
}

const searchForm = ref({
  Name: '',
  SkuCode: '',
  ProductType: '',
  PageIndex: 1,
  PageSize: 20,
  mallID: store.getters.mallId,
  shopID: store.getters.shopId,
})

const open = (type: string) => {
  if (type === 'RMIS') {
    authRMIS.value = true
    activeTab.value = 'RMIS'
  } else {
    authFulu.value = true
    activeTab.value = 'Fulu'
  }
  if (props.shopList.length > 0) {
    shopId.value = props.shopList[0].ID
  }
  visible.value = true
  loadData()
}

const loadData = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm.value,
      Type: activeTab.value,
    }
    const res: any = await get3tpProductsAPI(params)
    if (res?.Code === 1) {
      tableData.value = res.Data?.ReturnObject || []
      totalCount.value = res.Data?.RowsCount || 0
    } else {
      ElMessage.error(res?.Message || '获取商品列表失败')
    }
  } catch (error) {
    ElMessage.error('获取商品列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  searchForm.value.PageIndex = 1
  loadData()
}

const handleTabChange = () => {
  searchForm.value.PageIndex = 1
  loadData()
}

const handleSelectionChange = (selection: any[]) => {
  selectedProducts.value = selection
}

const selectCategory = async () => {
  const res: any = await getCategoryTreeAPI({mallId:searchForm.value.mallID,IsOnlyCurrent:true,Status:1,pageSize:1000,IsParent:true,})
  if (res?.Code === 1) {
    const data = res.Data || {}
    parentCategories.value = data.CustomerCategorys || []
    childCategories.value = data.ChildCustomerCategorys || []
    // 初始化 checkbox 状态
    const checkedChildIDs = new Set(selectedCategories.value.map((c: any) => c.ID))
    parentCategories.value.forEach(p => {
      parentChecked.value[p.ID] = false
      parentIndeterminate.value[p.ID] = false
    })
    childCategories.value.forEach(c => {
      childChecked.value[c.ID] = checkedChildIDs.has(c.ID)
    })
    // 更新父级状态
    parentCategories.value.forEach(p => updateParentState(p.ID))
    categorySearch.value = ''
    filteredChildIDs.value = new Set()
    categoryVisible.value = true
  }
}

const confirmCategory = () => {
  selectedCategories.value = childCategories.value.filter(c => childChecked.value[c.ID])
  categoryVisible.value = false
}

const handleImport = async () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请选择要导入的商品')
    return
  }
  if (!shopId.value) {
    ElMessage.warning('请选择商户')
    return
  }
  if (selectedCategories.value.length === 0) {
    ElMessage.warning('请先关联商品分类')
    return
  }
  await ElMessageBox.confirm(
    `确定导入已勾选的 ${selectedProducts.value.length} 款渠道商品？`,
    '提示',
    { type: 'warning' }
  )
  try {
    const params = {
      MallID: searchForm.value.mallID,
      ShopID: shopId.value,
      ProductCategoryMapList: selectedCategories.value.map((c: any) => c.ID),
      isAllImport: false,
      skuIDList: selectedProducts.value.map((p: any) => String(p.c_gcode || p.SkuID || p.ID)),
      importSkuCount: selectedProducts.value.length,
      ProductSource3TP: activeTab.value === 'RMIS' ? 4 : 10,
    }
    const res: any = await import3tpProductAPI(params)
    if (res?.Code === 1) {
      ElMessage.success('导入成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '导入失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') ElMessage.error('导入失败')
  }
}

const handleClose = () => {
  visible.value = false
  tableData.value = []
  selectedProducts.value = []
  selectedCategories.value = []
  parentCategories.value = []
  childCategories.value = []
  parentChecked.value = {}
  parentIndeterminate.value = {}
  childChecked.value = {}
  selectAll.value = false
  isIndeterminate.value = false
  categorySearch.value = ''
  searchForm.value = { Name: '', SkuCode: '', ProductType: '', PageIndex: 1, PageSize: 10, mallID: store.getters.mallId, shopID: store.getters.shopId }
}

const emit = defineEmits(['success'])

defineExpose({ open })
</script>

<style scoped lang="scss">
.search-form {
  margin-bottom: 16px;
}

.category-dialog {
  .category-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 8px 12px;
    background: #f5f5f5;
    border-bottom: 1px solid #e8e8e8;
    margin-bottom: 8px;
  }

  .category-list {
    max-height: 500px;
    overflow-y: auto;
    padding: 0 12px;
  }

  .parent-row {
    padding: 8px 0 4px;
    font-weight: 500;
  }

  .children-row {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    padding-bottom: 12px;
    border-bottom: 1px solid #f0f0f0;
    margin-bottom: 4px;
  }

  .child-tag {
    border: 1px solid #d9d9d9;
    border-radius: 4px;
    padding: 4px 12px;
    min-width: 80px;
    text-align: center;
    background: #fff;

    :deep(.el-checkbox__label) {
      font-size: 13px;
    }
  }
}
</style>