<template>
  <el-card  >
    <h3>商品分类</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item :label="isParent ? '名称' : '二级分类名称'" prop="name">
            <el-input v-model="searchForm.name" :placeholder="isParent ? '请输入名称' : '请输入二级分类名称'" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="描述" prop="description">
            <el-input v-model="searchForm.description" placeholder="请输入描述" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="status">
            <el-select v-model="searchForm.status" placeholder="请选择" clearable>
              <el-option label="正常" :value="1" />
              <el-option label="冻结" :value="0" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="canAdd && !isPCLParentCategory" type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <!-- Tab切换：商场分类、猫酷公共库分类、集团公共库分类 -->
      <el-form-item v-if="showTabs" label-width="0">
        <el-tabs v-model="activeTab" class="category-tabs" @tab-change="handleTabChange">
          <el-tab-pane label="商场分类" :name="1" />
          <el-tab-pane v-if="mallConfig?.IsUsePCL" label="猫酷公共库分类" :name="2" />
          <el-tab-pane v-if="mallConfig?.IsUseGroup" label="集团公共库分类" :name="3" />
        </el-tabs>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" border stripe @sort-change="handleSortChange">
          <el-table-column prop="Name" label="名称" min-width="150" align="center" />
          <!-- <template v-slot="scope">
              <el-button link :type=" !isPCL && scope.row.LinkedID>0? 'primary' : 'default'">{{ !isPCL && scope.row.LinkedID>0? "猫库公共商品库": scope.row.Nmae }}</el-button>
            </template>
</el-table-column> -->
          <el-table-column :label="isParent ? '二级分类名称' : '所属一级分类'" min-width="150" align="center">
            <template #default="{ row }">
              <span>{{ getRelatedNames(row) }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="isParent ? '推荐位' : '图片'" min-width="120" align="center">
            <template #default="{ row }">
              <el-image v-if="row.Picture" :src="row.Picture"  fit="cover"
                style="width: 80px; height: 80px;margin:8px 0" />
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="Description" label="描述" min-width="150" align="center" show-overflow-tooltip />
          <el-table-column prop="Rank" label="排序" min-width="100" align="center" sortable="custom" />
          <el-table-column prop="Status" label="状态" min-width="100" align="center" sortable="custom">
            <template #default="{ row }">
              <el-tag :type="row.Status === 1 ? 'success' : 'danger'">
                {{ row.Status === 1 ? '正常' : '冻结' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="300" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin: 8px 0;">
                <el-button  v-if="canEdit && row.LinkedID === 0" type="primary" plain size="small" icon="Edit"
                  @click="handleEdit(row)">编辑</el-button>
                <el-dropdown v-if="canDelete" trigger="click">
                  <el-button   :type="row.Status === 1?'success':'danger'" size="small" plain>
                    {{ row.Status === 1 ? '正常' : '冻结' }}
                    <el-icon>
                      <ArrowDown />
                    </el-icon>
                  </el-button>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <el-dropdown-item @click="handleStatusChange(row, 1)">正常</el-dropdown-item>
                      <el-dropdown-item @click="handleStatusChange(row, 0)">冻结</el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
                <el-button  v-if="isParent" type="primary" plain size="small"
                  @click="handleGoSubCategory(row)">二级分类</el-button>
                <el-button  v-if="groupId === 0" type="primary" plain size="small" icon="CopyDocument"
                  @click="handleCopyLink(row)">复制链接</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="pageNationObj.pageIndex" v-model:limit="pageNationObj.pageSize"
          :total="pageNationObj.total" @pagination="handlePagination" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import clipboard3 from 'vue-clipboard3'
import * as API from './api'
import type { CategoryItem, CategoryDomain } from './etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
const router = useRouter()
const route = useRoute()
const formRef = ref()
const { toClipboard } = clipboard3()

const loading = ref(false)
const tableData = ref<CategoryItem[]>([])
const parentCategories = ref<CategoryItem[]>([])
const childCategories = ref<CategoryItem[]>([])

// 从路由参数获取
const cType = computed(() => Number(route.query.ctype) || 1)
const parentId = computed(() => Number(route.query.parentid) || 0)
const isParent = computed(() => cType.value === 1)
const mallId = computed(() => store.getters.mallId)
const groupId = computed(() => store.getters.groupId || 0)
const mallConfig = computed(() => store.getters.mallConfig)
const isPCL = computed(() => route.query.ispcl === '1')
const productSource = computed(() => (isPCL.value ? 4 : 1)) // 4: PublicProduct, 1: SelfCreated

// Tab显示逻辑
const showTabs = computed(() => {
  return isParent.value && (mallConfig.value?.IsUsePCL || mallConfig.value?.IsUseGroup)
})
const activeTab = ref(1) // 1: 商场分类, 2: 猫酷公共库分类, 3: 集团公共库分类

const searchForm = reactive({
  name: '',
  description: '',
  status: undefined as number | undefined,
  type: 1, // 1: 商场分类, 2: 猫酷公共库分类, 3: 集团公共库分类
})

const pageNationObj = reactive({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
})

const sortList = ref<Array<{ sortField: string; sortType: string; sortCount: number }>>([])

// 权限判断
const canAdd = computed(() => {
  if (groupId.value > 0) {
    return checkPermission('GroupProduct')
  } else if (isPCL.value) {
    return checkPermission('PCL_CustomerCategoryEdit')
  } else {
    return checkPermission('CustomerCategoryEdit')
  }
})

const canEdit = computed(() => {
  if (groupId.value > 0) {
    return checkPermission('GroupProduct')
  } else if (isPCL.value) {
    return checkPermission('PCL_CustomerCategoryEdit')
  } else {
    return checkPermission('CustomerCategoryEdit')
  }
})

const canDelete = computed(() => {
  if (groupId.value > 0) {
    return checkPermission('GroupProduct')
  } else if (isPCL.value) {
    return checkPermission('PCL_CustomerCategoryEdit')
  } else {
    return checkPermission('CustomerCategoryDelete')
  }
})

const canCopyLink = computed(() => true)

// 是否为公共商品库的父分类
const isPCLParentCategory = ref(false)

// 获取图片URL
const getPictureUrl = (picture: string) => {
  const img = formatImgUrl(picture, 80, 80)
  return img
}

// 获取关联名称
const getRelatedNames = (row: CategoryItem) => {
  if (isParent.value) {
    // 一级分类显示二级分类名称
    const children = childCategories.value.filter((c) => c.ParentID === row.ID)
    return children.map((c) => c.Name).join(';') || '-'
  } else {
    // 二级分类显示所属一级分类名称
    const parent = parentCategories.value.find((p) => p.ID === row.ParentID)
    return parent?.Name || '-'
  }
}

// 获取分类列表
const fetchData = async () => {
  loading.value = true
  try {
    const params: any = {
      Name: searchForm.name,
      Description: searchForm.description,
      Status: searchForm.status,
      IsParent: isParent.value,
      ParentID: parentId.value,
      MallID: mallId.value,
      GroupID: groupId.value,
      ProductSource: productSource.value,
      Type: searchForm.type,
      PageIndex: pageNationObj.pageIndex,
      PageSize: pageNationObj.pageSize,
      Sort:sortList.value,
    }

    // 添加排序参数，格式为 Sort[0][sortField], Sort[0][sortType], Sort[0][sortCount]
    sortList.value.forEach((sort, index) => {
      params[`Sort[${index}][sortField]`] = sort.sortField
      params[`Sort[${index}][sortType]`] = sort.sortType
      params[`Sort[${index}][sortCount]`] = sort.sortCount
    })

    let res: any
    if (groupId.value > 0) {
      // 集团层
      res = await API.CustomerCategorySearchListGroupAPI(params)
    } else if (isPCL.value) {
      // 公共商品库
      res = await API.CustomerCategorySearchListPCLAPI(params)
    } else {
      // 商场层
      res = await API.CustomerCategorySearchListAPI(params)
    }

    if (res.Code === 1 && res.Data) {
      const domain: CategoryDomain = res.Data
      domain.CustomerCategorys?.forEach((c) => {
        c.Picture = isNullOrEmpty(c.Picture) ? "" : getPictureUrl(c.Picture)
      })
      tableData.value = domain.CustomerCategorys || []
      parentCategories.value = domain.ParentCustomerCategorys || []
      childCategories.value = domain.ChildCustomerCategorys || []
      pageNationObj.total = domain.CustomerCategoryCount || 0
    } else {
      ElMessage.error(res.Message || '获取分类列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类列表失败')
  } finally {
    loading.value = false
  }
}

// 检查父分类是否为公共商品库的分类
const checkParentCategory = async () => {
  if (!parentId.value) {
    isPCLParentCategory.value = false
    return
  }

  try {
    let res: any
    if (groupId.value > 0) {
      res = await API.CustomerCategoryGetGroupAPI(parentId.value, groupId.value)
    } else if (isPCL.value) {
      res = await API.CustomerCategoryGetPCLAPI(parentId.value)
    } else {
      res = await API.CustomerCategoryGetAPI(parentId.value, mallId.value)
    }

    if (res.Code === 1 && res.Data && res.Data.LinkedID > 0) {
      isPCLParentCategory.value = true
    } else {
      isPCLParentCategory.value = false
    }
  } catch (error) {
    isPCLParentCategory.value = false
  }
}

const handleSearch = () => {
  pageNationObj.pageIndex = 1
  fetchData()
}

const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.name = ''
  searchForm.description = ''
  searchForm.status = undefined
  pageNationObj.pageIndex = 1
  fetchData()
}

const handleRefresh = () => {
  fetchData()
}

const handleTabChange = (tab: string | number) => {
  searchForm.type = Number(tab)
  sortList.value = [{sortField:'',sortType:'',sortCount:0}]
  pageNationObj.pageIndex = 1
  fetchData()
}

const handleAdd = () => {
  // let editUrl = `/CustomerCategory/Update?ctype=${cType.value}&parentid=${parentId.value}`
  // if (groupId.value > 0) {
  //   editUrl = `/CustomerCategory/UpdateGroup?ctype=${cType.value}&parentid=${parentId.value}&mgroupId=${groupId.value}`
  // } else if (isPCL.value) {
  //   editUrl = `/CustomerCategory/Update?ctype=${cType.value}&parentid=${parentId.value}&ispcl=1`
  // }
  router.push({
    name: 'CustomerCategory-Update',
    query: {
      ctype: cType.value,
      parentid: parentId.value,
      groupId: groupId.value,
      mallId: mallId.value,
      ispcl: isPCL.value ? 1 : '',
      cType: cType.value,
    }
  })

}

const handleEdit = (row: CategoryItem) => {
  router.push({ name: 'CustomerCategory-Update', query: 
    {
      id: row.ID,
      ctype: cType.value,
      mgroupId: row.GroupID,
      mallId:row.MallID,
      type: activeTab.value,
      ispcl: isPCL.value ? 1 : '',
    }
   })
}

const handleStatusChange = async (row: CategoryItem, status: number) => {
  const msgKey = status === 1 ? '启用' : '冻结'
  try {
    await ElMessageBox.confirm(`确认${msgKey}该商品分类吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    let res: any
    if (groupId.value > 0) {
      res = await API.CustomerCategoryStatusChangeGroupAPI(row.ID, status, groupId.value)
    } else if (isPCL.value) {
      res = await API.CustomerCategoryStatusChangePCLAPI(row.ID, status)
    } else {
      res = await API.CustomerCategoryStatusChangeAPI(row.ID, status, mallId.value)
    }

    if (res.Code === 1) {
      ElMessage.success(`${msgKey}成功`)
      fetchData()
    } else {
      ElMessage.error(res.Message || `${msgKey}失败`)
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || `${msgKey}失败`)
    }
  }
}

const handleGoSubCategory = (row: CategoryItem) => {
  let subUrl = `CustomerCategory-SubIndex`
  let query: any = {
    ctype: 2,
    parentID: row.ID,
    mallID: mallId.value,
  }
  if (row.GroupID > 0) {
    subUrl = `CustomerCategory-SubIndex`
    query = {
      ctype: 2,
      parentID: row.ID,
      mgroupId: row.GroupID,
    }
  } else if (isPCL.value) {
    subUrl = `CustomerCategory-SubIndex`
    query = {
      ctype: 2,
      parentID: row.ID,
      ispcl: isPCL.value ? 1:'',
      mallID: mallId.value,
    }
  }
  router.replace({ name: subUrl, query })
}

const handleCopyLink = async (row: CategoryItem) => {
  const domain = config.mdomain
  let link = ''
  if (isParent.value) {
    link = `${domain}/v/shopping/productlist?parentID=${row.ID}&parentName=${row.Name}&mid=${mallId.value}`
  } else {
    link = `${domain}/v/shopping/productlist?cateID=${row.ID}&mid=${mallId.value}`
  }

  try {
    await toClipboard(link)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}

const handleSortChange = ({ prop, order }: { prop: string; order: string | null }) => {
  if (!prop) return

  // 将字段名转换为小写（后端期望的格式）
  const sortField = prop.toLowerCase()

  const existingSort = sortList.value.find((s) => s.sortField === sortField)
  if (existingSort) {
    if (order === 'ascending') {
      existingSort.sortType = 'asc'
      existingSort.sortCount = 2
    } else if (order === 'descending') {
      existingSort.sortType = 'desc'
      existingSort.sortCount = 1
    } else {
      existingSort.sortType = ''
      existingSort.sortCount = 0
    }
  } else {
    sortList.value.push({
      sortField: sortField,
      sortType: order === 'ascending' ? 'asc' : order === 'descending' ? 'desc' : '',
      sortCount: order === 'ascending' ? 2 : order === 'descending' ? 1 : 0,
    })
  }

  // 过滤掉无效的排序项
  sortList.value = sortList.value.filter((s) => s.sortType)

  pageNationObj.pageIndex = 1
  fetchData()
}

const handlePagination = (e: { page: number; limit: number }) => {
  pageNationObj.pageIndex = e.page
  pageNationObj.pageSize = e.limit
  fetchData()
}

onMounted(() => {
  checkParentCategory()
  fetchData()
})
</script>

<style scoped lang="scss">
.category-tabs {
  margin-bottom: 15px;
}
</style>