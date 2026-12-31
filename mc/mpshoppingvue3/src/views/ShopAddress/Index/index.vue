<template>

  <!-- 搜索表单 -->
  <el-card>
    <h3>商户地址管理</h3>
    <el-divider />
    <el-form :model="searchForm">
      <el-form-item>
        <el-col>
          <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
          <el-button v-if="store.getters.groupId > 0" type="primary" :icon="Plus" @click="handleEdit">
            新增
          </el-button>
          <el-button v-else type="primary" :icon="Plus" @click="handleEdit">
            新增
          </el-button>
          <el-button :icon="Refresh" type="primary" @click="handleRefresh">刷新</el-button>
        </el-col>
      </el-form-item>
      <el-form-item>
        <el-table :data="tableData" border v-loading="loading">
          <el-table-column prop="ID" label="序号" width="80" align="center" />
          <el-table-column prop="Contact" label="联系人" min-width="180" />
          <el-table-column prop="Mobile" label="手机号" min-width="120" />
          <el-table-column prop="Phone" label="座机号" min-width="150" />
          <el-table-column label="地址" min-width="250">
            <template #default="{ row }">
              {{ row.Province }}{{ row.City }}{{ row.District }}{{ row.Town }}{{ row.Address }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button size="small" plain type="primary" :icon="Edit" @click="handleEdit(row)">
                  编辑
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item>
        <!-- 分页 -->
        <el-pagination v-model:current-page="searchForm.pageIndex" v-model:page-size="searchForm.pageSize"
          :total="total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handleCurrentChange" class="mt-4" />
      </el-form-item>
    </el-form>

  </el-card>

</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Refresh, RefreshLeft, Edit, Plus } from '@element-plus/icons-vue'
import { ShopAddressGetListAPI, ShopAddressDeleteAPI } from '../api'
import type { SearchForm, ShopAddress } from '../etypes'
import store from '@/store'

defineOptions({
  name: 'ShopAddressList'
})

const router = useRouter()
const route = useRoute()

const loading = ref(false)
const tableData = ref<ShopAddress[]>([])
const total = ref(0)

const searchForm = reactive<SearchForm>({
  mallID: store.getters.mallId,
  shopID: store.getters.shopId,
  groupID: store.getters.groupId,
  pageIndex: 1,
  pageSize: 10
})

// 获取列表数据
const fetchData = async () => {
  loading.value = true
  try {
    const res: any = await ShopAddressGetListAPI(searchForm)
    if (res.Code === 1) {
      tableData.value = res.Data?.ShopAddressList || []
      total.value = res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  searchForm.pageIndex = 1
  fetchData()
}

// 重置
const handleReset = () => {
  searchForm.mallID = store.getters.mallId
  searchForm.shopID = store.getters.shopId
  searchForm.groupID = store.getters.groupId
  searchForm.pageIndex = 1
  fetchData()
}

// 刷新
const handleRefresh = () => {
  fetchData()
}



// 编辑
const handleEdit = (row?: ShopAddress) => {
  if (store.getters.groupId > 0) {
    router.push(
      {
        name: 'ShopAddress-Edit',
        query: {
          groupID: row?.GroupID,
          id: row?.ID,
          mallID: row?.MallID || store.getters.mallId,
          shopId: store.getters.shopId
        }
      })
    // `/shop-address/edit/${row.ID}?groupId=${row.GroupID}`)
  } else {
    router.push({
      name: 'ShopAddress-Edit',
      query: {
        shopID: row?.ShopID || store.getters.shopId,
        id: row?.ID,
        mallID: row?.MallID || store.getters.mallId
      }
    })
    // router.push(`/shop-address/edit/${row.id}?shopId=${row.ShopID}`)
  }
}

// 分页大小变化
const handleSizeChange = (val: number) => {
  searchForm.pageSize = val
  searchForm.pageIndex = 1
  fetchData()
}

// 当前页变化
const handleCurrentChange = (val: number) => {
  searchForm.pageIndex = val
  fetchData()
}

onMounted(() => {
  // 从路由参数获取 shopId 和 groupId
  const { shopId, groupId } = route.query
  if (shopId) {
    searchForm.shopID = Number(shopId)
  }
  if (groupId) {
    searchForm.groupID = Number(groupId)
  }
  fetchData()
})
</script>

<style scoped>
.mb-4 {
  margin-bottom: 1rem;
}

.mt-4 {
  margin-top: 1rem;
}

.search-form :deep(.el-form-item) {
  margin-bottom: 0;
}
</style>