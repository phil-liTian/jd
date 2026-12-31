<template>
  <div class="import-pcl">
    <el-table v-loading="loading" :data="tableData" border stripe>
      <el-table-column label="图片" width="100">
        <template #default="{ row }">
          <el-image :src="row.photo" fit="cover" style="width: 80px; height: 80px" />
        </template>
      </el-table-column>
      <el-table-column prop="code" label="商品编码" width="260" />
      <el-table-column prop="name" label="商品名称" min-width="260" />
      <el-table-column label="所属渠道" width="150">
        <template #default="{ row }">
          {{ row.channelName || '异常数据' }}
        </template>
      </el-table-column>
      <el-table-column label="价格" width="120">
        <template #default="{ row }">
          {{ row.price }}
        </template>
      </el-table-column>
      <el-table-column label="积分" width="100">
        <template #default="{ row }">
          {{ row.point }}
        </template>
      </el-table-column>
      <el-table-column label="创建时间" width="180">
        <template #default="{ row }">
          {{ row.createTime }}
        </template>
      </el-table-column>
      <el-table-column label="操作" width="100" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
          <el-button type="primary" plain size="small" @click="handleSelect(row)">
            选择
          </el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <el-pagination
      v-model:current-page="queryParams.pageIndex"
      v-model:page-size="queryParams.pageSize"
      :total="total"
      :page-sizes="[10, 20, 50, 100]"
      layout="total, sizes, prev, pager, next"
      @size-change="loadList"
      @current-change="loadList"
      style="margin-top: 20px; display: flex; justify-content: flex-end;"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import { ProductGetImportListAPI } from './api'
import store from '@/store'

const router = useRouter()

// 查询参数
const queryParams = reactive({
  shopId: store.getters.mallId,
  pageIndex: 1,
  pageSize: 10
})

// 数据状态
const loading = ref(false)
const tableData = ref([])
const total = ref(0)

// 获取列表数据
const loadList = async () => {
  loading.value = true
  try {
    const res: any = await ProductGetImportListAPI(queryParams)
    if (res.Code === 1) {
      tableData.value = res.Data?.list || []
      total.value = res.Data?.totalCount || 0
    } else {
      ElMessage.error(res.Message || '获取导入商品列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取导入商品列表失败')
  } finally {
    loading.value = false
  }
}

// 选择商品
const handleSelect = (row: any) => {
  router.push({
    name: 'Product-ShopProductEdit',
    query: {
      IsImport: 1,
      id: row.id,
      shopID: store.getters.mallId
    }
  })
}

// 初始化
onMounted(() => {
  loadList()
})
</script>

<style scoped lang="scss">
.import-pcl {
  padding: 20px;
}
</style>