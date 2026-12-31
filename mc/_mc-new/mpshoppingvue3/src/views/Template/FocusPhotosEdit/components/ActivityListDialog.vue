<template>
  <el-dialog v-model="visible" title="优惠活动绑定" width="800px" destroy-on-close>
    <el-form :inline="true" :model="searchForm" class="demo-form-inline">
      <el-form-item label="活动类型">
        <el-select v-model="searchForm.type" placeholder="请选择" style="width: 150px">
          <el-option v-for="item in activityTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="关键词">
        <el-input v-model="searchForm.keyword" placeholder="请输入关键词" style="width: 200px" clearable />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" icon="Search" @click="handleSearch">搜索</el-button>
      </el-form-item>
    </el-form>

    <el-table :data="tableData" stripe style="width: 100%" v-loading="loading">
      <el-table-column prop="Code" label="商品编号" width="120" align="center" />
      <el-table-column prop="Name" label="商品名称" min-width="150" align="center" />
      <el-table-column prop="MarketPrice" label="市场价" width="100" align="center" />
      <el-table-column prop="Price" label="商城价" width="100" align="center" />
      <el-table-column label="操作" width="100" align="center">
        <template #default="scope">
          <el-space wrap style="margin:12px 0;">
            <el-button type="primary" plain size="small" @click="handleChoose(scope.row)">选择</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-wrapper">
      <pagination v-model:page="pageIndex" v-model:limit="pageSize" :total="totalCount"
        @pagination="handlePagination" />
    </div>

    <template #footer>
      <el-button @click="visible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { getProductListAPI } from '../api'
import { activityTypeOptions, type Product, type Photo } from '../etypes'
import store from '@/store';
const props = defineProps<{
  modelValue: boolean
  mallId: number
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'choose', activity: {
    id: number;
    title: string;
    pic: string;
    url: string;
    startTime: string;
    endTime: string;
    content: string;
  }): void
}>()

const visible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val),
})

const searchForm = ref({
  type: 1,
  keyword: '',
})

const tableData = ref<Product[]>([])
const photoMap = ref<Map<number, string>>(new Map())
const loading = ref(false)
const pageIndex = ref(1)
const pageSize = ref(10)
const totalCount = ref(0)

// 搜索商品列表
const fetchProductList = async () => {
  loading.value = true
  try {
    const res: any = await getProductListAPI({
      mallID: store.getters.mallId,
      shopID: 0,
      keyword: searchForm.value.keyword,
      pt: searchForm.value.type,
      ifPagging: true,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
    })
    if (res?.Code === 1) {
      tableData.value = res.Data?.Products || []
      totalCount.value = res.Data?.ProductCount || 0
      // 构建图片映射
      if (res.Data?.PhotoUrls) {
        res.Data.PhotoUrls.forEach((photo: Photo) => {
          photoMap.value.set(photo.RID, photo.Url)
        })
      }
    }
  } catch (error) {
    console.error('获取商品列表失败:', error)
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  pageIndex.value = 1
  fetchProductList()
}

const handlePagination = (e: { page: number; limit: number }) => {
  pageIndex.value = e.page
  pageSize.value = e.limit
  fetchProductList()
}

const handleChoose = (row: Product) => {
  const pic = photoMap.value.get(row.ID) || ''
  emit('choose', {
    id: row.ID,
    title: row.Name,
    pic: pic,
    url: row.Url || '',
    startTime: row.StartTime || '',
    endTime: row.EndTime || '',
    content: row.Content || '',
  })
  visible.value = false
}

// 监听弹窗打开
const handleOpen = () => {
  pageIndex.value = 1
  fetchProductList()
}

defineExpose({
  handleOpen,
})
</script>

<style scoped lang="scss">
.pagination-wrapper {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}
</style>