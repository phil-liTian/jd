<template>
  <el-dialog v-model="dialogVisible" title="选择商品" width="90%" :before-close="handleClose" :close-on-click-modal="false">
    <div class="search-bar">
      <el-input v-model="searchForm.productName" placeholder="商品名称" clearable style="width: 200px; margin-right: 10px" />
      <el-input v-model="searchForm.productCode" placeholder="商品编码" clearable style="width: 200px; margin-right: 10px" />
      <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
      <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
    </div>
    
    <el-table
      ref="tableRef"
      :data="tableData"
      border
      v-loading="loading"
      @selection-change="handleSelectionChange"
      max-height="500"
    >
      <el-table-column type="selection" width="55" :selectable="checkSelectable" />
      <el-table-column label="商品图片" width="80" align="center">
        <template #default="{ row }">
          <el-image
            v-if="row.PhotoFullUrl"
            :src="formatImgUrl(row.PhotoFullUrl)"
            style="width: 50px; height: 50px"
            fit="cover"
          />
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" width="120" align="center" />
      <el-table-column prop="ProductName" label="商品名称" min-width="200" align="center" />
      <el-table-column prop="ShopName" label="商户名" width="150" align="center" />
      <el-table-column prop="PropertyValueNames" label="规格名称" width="120" align="center" />
      <el-table-column prop="StoreCount" label="库存" width="80" align="center" />
      <el-table-column prop="SumPrice" label="销售价(元)" width="100" align="center" />
    </el-table>
    
    <el-pagination
      v-model:current-page="searchForm.PageIndex"
      v-model:page-size="searchForm.PageSize"
      :page-sizes="[10, 20, 50]"
      :total="total"
      layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSizeChange"
      @current-change="handlePageChange"
      style="margin-top: 20px"
    />
    
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue';
import { ElMessage } from 'element-plus';
import { Search, RefreshLeft } from '@element-plus/icons-vue';
import axios from 'axios';


interface Props {
  mallId: number;
  selectedProducts?: any[];
  joinedShops?: number[];
}

const props = withDefaults(defineProps<Props>(), {
  selectedProducts: () => [],
  joinedShops: () => []
});

const emit = defineEmits(['confirm']);

const dialogVisible = ref(false);
const loading = ref(false);
const tableData = ref<any[]>([]);
const total = ref(0);
const tableRef = ref();
const currentSelection = ref<any[]>([]);

const searchForm = reactive({
  productName: '',
  productCode: '',
  PageIndex: 1,
  PageSize: 10,
  MallID: props.mallId
});

const formatImgUrl = (url: string) => {
  return window.formatImgUrl ? window.formatImgUrl(url) : url;
};

const checkSelectable = (row: any): boolean => {
  // 如果商品已在其他组中被选择，则禁用
  if (props.joinedShops.includes(row.ShopId)) {
    return false;
  }
  return true;
};

const handleSearch = () => {
  searchForm.PageIndex = 1;
  getList();
};

const handleReset = () => {
  searchForm.productName = '';
  searchForm.productCode = '';
  searchForm.PageIndex = 1;
  getList();
};

const handleSizeChange = (size: number) => {
  searchForm.PageSize = size;
  getList();
};

const handlePageChange = (page: number) => {
  searchForm.PageIndex = page;
  getList();
};

const handleSelectionChange = (selection: any[]) => {
  currentSelection.value = selection;
};

const getList = async () => {
  try {
    loading.value = true;
    const params = {
      MallID: searchForm.MallID,
      ProductName: searchForm.productName,
      ProductCode: searchForm.productCode,
      PageIndex: searchForm.PageIndex,
      PageSize: searchForm.PageSize
    };
    
    // 使用通用的商品列表接口，如果不存在需要创建
    const response = await axios.post('/api/shopping/Product/Search', params);
    if (response.data.Code === 1) {
      tableData.value = response.data.Data || [];
      total.value = response.data.Count || 0;
      
      // 选中已选择的商品
      setTimeout(() => {
        if (props.selectedProducts && props.selectedProducts.length > 0) {
          tableData.value.forEach(row => {
            const isSelected = props.selectedProducts.some(p => p.PropertyValueIds === row.PropertyValueIds);
            if (isSelected) {
              tableRef.value?.toggleRowSelection(row, true);
            }
          });
        }
      }, 100);
    } else {
      ElMessage.error(response.data.Message || '获取商品列表失败');
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取商品列表失败');
  } finally {
    loading.value = false;
  }
};

const handleSubmit = () => {
  if (currentSelection.value.length === 0) {
    ElMessage.warning('请至少选择一件商品');
    return;
  }
  emit('confirm', currentSelection.value);
  handleClose();
};

const handleClose = () => {
  dialogVisible.value = false;
};

const getSelectedProducts = () => {
  return currentSelection.value;
};

defineExpose({
  getSelectedProducts
});
</script>

<style scoped lang="scss">
.search-bar {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
}
</style>