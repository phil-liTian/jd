<template>
  <el-dialog v-model="showProxy" title="选择商户" width="900px" :close-on-click-modal="false">
    <div class="shop-select-container">
      <el-form :inline="true">
        <el-form-item label="商户名称：">
          <el-input v-model="searchForm.ShopName" placeholder="请输入商户名称" clearable style="width: 300px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch"> 查询 </el-button>
          <el-button :icon="RefreshLeft" @click="handleReset"> 重置 </el-button>
        </el-form-item>
      </el-form>

      <el-table :data="shopList" border stripe v-loading="loading" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" align="center" />
        <el-table-column prop="Name" label="商户名称" min-width="150" align="center" />
        <el-table-column prop="ContractNo" label="合同编号" width="150" align="center" />
        <el-table-column prop="Address" label="地址" min-width="200" align="center" show-overflow-tooltip />
      </el-table>

      <el-pagination
        v-model:current-page="pagination.pageIndex"
        v-model:page-size="pagination.pageSize"
        :page-sizes="[10, 20, 50]"
        :total="pagination.total"
        layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        style="margin-top: 20px; justify-content: center"
      />
    </div>

    <template #footer>
      <el-button type="primary" @click="handleConfirm" :disabled="selectedShopIds.length === 0"> 确认入驻 </el-button>
      <el-button @click="handleCancel"> 取消 </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import * as API from '../../api'

interface Props {
  visible: boolean
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', value: number[]): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)

const loading = ref(false)
const shopList = ref<any[]>([])
const selectedShopIds = ref<number[]>([])
const existingShopIds = ref<number[]>([])

const searchForm = reactive({
  ShopName: '',
  MallID: props.mallId,
})

const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

const getShopList = async () => {
  loading.value = true
  try {
    const res: any = await API.GetSelBusinessIndexAPI({
      mallId: props.mallId,
    })

    if (res.Code === 1) {
      shopList.value = (res.Data?.ShopShowListModelList || []).filter((shop: any) => {
        return !existingShopIds.value.includes(shop.ID)
      })
      pagination.total = res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取商户列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取商户列表失败')
  } finally {
    loading.value = false
  }
}

const getExistingShops = async () => {
  try {
    const res: any = await API.MallShopGetECShopsAPI(props.mallId)
    if (res.Code === 1 && res.model) {
      existingShopIds.value = res.model.map((shop: any) => shop.ShopID)
    }
  } catch (error) {
    console.error('获取已存在的商铺失败:', error)
  }
}

const handleSearch = () => {
  pagination.pageIndex = 1
  getShopList()
}

const handleReset = () => {
  searchForm.ShopName = ''
  pagination.pageIndex = 1
  getShopList()
}

const handleSelectionChange = (selection: any[]) => {
  selectedShopIds.value = selection.map((item) => item.ID)
}

const handleConfirm = () => {
  if (selectedShopIds.value.length === 0) {
    ElMessage.warning('请先选择商户')
    return
  }

  emit('confirm', selectedShopIds.value)
}

const handleCancel = () => {
  showProxy.value = false
}

const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  pagination.pageIndex = 1
  getShopList()
}

const handleCurrentChange = (page: number) => {
  pagination.pageIndex = page
  getShopList()
}

watch(
  () => props.visible,
  (val) => {
    if (val) {
      getExistingShops()
      getShopList()
    }
  }
)
</script>

<style scoped lang="scss">
.shop-select-container {
  padding: 0;
}
</style>
