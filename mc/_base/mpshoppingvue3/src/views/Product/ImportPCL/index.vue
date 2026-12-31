<template>
  <el-card  >
    <!-- 查询表单 -->
    <el-form ref="searchFormRef" :inline="true" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="关键词：">
            <el-input v-model="searchForm.Keyword" placeholder="商品编码、商品名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="所属渠道：">
            <el-select v-model="searchForm.ChannelID" placeholder="请选择所属渠道" clearable>
              <el-option label="全部" :value="0" />
              <el-option v-for="item in channelOptions" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <!-- 数据表格 -->
    <div v-loading="loading">
      <el-table :data="tableData" border stripe style="width: 100%">
        <el-table-column label="图片" align="center" width="120">
          <template #default="{ row }">
            <el-image :src="formatImgUrl(row.Photo)" fit="contain" style="width: 80px; height: 80px" />
          </template>
        </el-table-column>
        <el-table-column prop="Code" label="商品编码" align="center" width="180" />
        <el-table-column prop="Name" label="商品名称" align="center" min-width="200" show-overflow-tooltip />
        <el-table-column prop="ChannelName" label="所属渠道" align="center" width="150" />
        <el-table-column prop="Price" label="价格" align="center" width="120">
          <template #default="{ row }">
            ¥{{ formatPrice(row.Price) }}
          </template>
        </el-table-column>
        <el-table-column prop="Points" label="积分" align="center" width="100" />
        <el-table-column prop="CreateTime" label="创建时间" align="center" width="180">
          <template #default="{ row }">
            {{ formatTime(row.CreateTime) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" align="center" width="100" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link @click="handleSelect(row)">选择</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <el-pagination v-model:current-page="pagination.PageIndex" v-model:page-size="pagination.PageSize"
        :total="pagination.TotalCount" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange" @current-change="handlePageChange" />
    </div>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { useRoute, useRouter } from 'vue-router'
import dayjs from 'dayjs'
import store from '@/store'
import * as API from './api'
import type { PCLProductSearchForm, PCLProductItem } from './etypes'
import { formatImgUrl } from '@/utils/img'

const route = useRoute()
const router = useRouter()

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

// 查询表单
const searchForm = reactive<PCLProductSearchForm>({
  Keyword: '',
  ChannelID: 0,
  MallID: mallId.value,
  ShopID: shopId.value,
  PageIndex: 1,
  PageSize: 10,
})

// 列表数据
const loading = ref(false)
const tableData = ref<PCLProductItem[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})

// 渠道选项
const channelOptions = ref<any[]>([])

// 格式化价格
const formatPrice = (price: number) => {
  return price.toFixed(2)
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 加载渠道列表
const loadChannelList = () => {
  // 从 store 或 API 获取渠道列表
  // 这里假设从 store 中获取
  channelOptions.value = store.getters.productChannels || []
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: mallId.value,
      ShopID: shopId.value,
      GroupId: groupId.value,
    }

    const res: any = await API.getPCLProductListAPI(params)

    if (res.Code === 1) {
      tableData.value = res.Data?.Products || []
      pagination.TotalCount = res.Data?.ProductCount || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  pagination.PageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  searchForm.Keyword = ''
  searchForm.ChannelID = 0
  handleSearch()
}

// 选择商品
const handleSelect = (row: PCLProductItem) => {
  router.push({
    name: 'ShopProduct-Add',
    query: {
      IsImport: 1,
      id: row.ID,
      shopID: shopId.value,
      mallId: mallId.value,
      
    },
  })
}

// 分页变化
const handleSizeChange = (size: number) => {
  pagination.PageSize = size
  getList()
}

const handlePageChange = (page: number) => {
  pagination.PageIndex = page
  getList()
}

onMounted(() => {
  loadChannelList()
  getList()
})
</script>

<style scoped lang="scss">
.el-pagination {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
</style>