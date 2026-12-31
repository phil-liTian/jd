<template>
  <el-card>
    <h3>满减/满折活动</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称" prop="Name">
            <el-input v-model="searchForm.Name" placeholder="请输入活动名称" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动状态" prop="IsOnline">
            <el-select v-model="searchForm.IsOnline" placeholder="请选择活动状态" clearable>
              <el-option label="全部" value=""></el-option>
              <el-option label="上线" value="true"></el-option>
              <el-option label="下线" value="false"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" :icon="Download" @click="handleExport">导出Excel</el-button>
        <el-button v-if="checkPermissionFn('SeckillEdit')" type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      </el-form-item>
      <el-tabs v-model="moneyOffType" @tab-change="handleTabChange">
        <el-tab-pane label="满额立减" :name="1"></el-tab-pane>
        <el-tab-pane label="满件立减" :name="2"></el-tab-pane>
      </el-tabs>
      <el-form-item label-width="0">
        <el-table :data="flatRows" v-loading="loading" border style="width: 100%"
          :span-method="spanMethod">
          <el-table-column label="活动名称" min-width="200">
            <template #default="{ row }">
              <span v-if="row._rowIndex === 0">{{ row.Name }}</span>
            </template>
          </el-table-column>
          <el-table-column label="活动有效期" min-width="200">
            <template #default="{ row }">
              <span v-if="row._rowIndex === 0">{{ formatDate(row.BeginTime) }} ~ {{ formatDate(row.EndTime) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="剩余预算/活动总预算（元）" min-width="200">
            <template #default="{ row }">
              <span v-if="row._rowIndex === 0">
                {{ row.OpenBudget ? `${(row.RemainBudget / 100).toFixed(2)} / ${(row.TotalBudget / 100).toFixed(2)}` : '---' }}
              </span>
            </template>
          </el-table-column>
          <!-- 参与商户：每个 discount 独占一行，各自显示 -->
          <el-table-column label="参与商户" min-width="300">
            <template #default="{ row }">
              {{ getShopNames(row._discount) }}
              <el-link
                v-if="row._discount && row._discount.JoinType !== 1 && row._discount.Items && row._discount.Items.length >= 30"
                type="primary"
                @click="handleViewMore(row._discount)"
              >[更多]</el-link>
            </template>
          </el-table-column>
          <!-- 优惠规则：每个 discount 独占一行，各自显示 -->
          <el-table-column label="优惠规则" min-width="300">
            <template #default="{ row }">
              {{ getDiscountRules(row._discount, row.MoneyOffType) }}
            </template>
          </el-table-column>
          <el-table-column label="当前状态" min-width="100">
            <template #default="{ row }">
              <template v-if="row._rowIndex === 0">
                <el-tag :type="row.IsOnline ? 'success' : 'info'">
                  {{ row.IsOnline ? '已上线' : '已下线' }}
                </el-tag>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200">
            <template #default="{ row }">
              <el-space wrap style="padding: 10px">
                <el-button v-if="row.IsOnline" plain size="small" :icon="View" type="primary" @click="handleView(row)">查看</el-button>
                <el-button v-if="row.IsOnline" plain size="small" icon="Bottom" type="warning" @click="handleOffline(row)">下线</el-button>
                <el-button v-if="!row.IsOnline && checkPermissionFn('SeckillEdit')" plain size="small" :icon="Edit" type="primary" @click="handleEdit(row)">编辑</el-button>
                <el-button v-if="!row.IsOnline && checkPermissionFn('SeckillEdit')" plain size="small" icon="Top" type="success" @click="handleOnline(row)">上线</el-button>
                <el-button v-if="!row.IsOnline && checkPermissionFn('SeckillEdit')" plain size="small" type="danger" :icon="Delete" @click="handleDelete(row)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination
          v-model:current-page="searchForm.PageIndex"
          v-model:page-size="searchForm.PageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handlePageChange"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <el-dialog v-model="shopDialogVisible" title="参与商户" width="700px">
    <div style="max-height: 400px; overflow-y: auto;">
      <div v-if="currentShopItems.length > 0">
        <div v-for="(name, index) in currentShopItems" :key="index" style="padding: 8px; border-bottom: 1px solid #eee;">
          {{ name }}
        </div>
      </div>
      <div v-else>暂无商户数据</div>
    </div>
    <template #footer>
      <el-button @click="shopDialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import dayjs from 'dayjs';
import { useRouter } from 'vue-router';
import { Search, Refresh, RefreshLeft, Edit, Download, Delete, View, Plus } from '@element-plus/icons-vue';
import {
  MoneyOffListViewAPI, MoneyOffDoDeleteAPI, MoneyOffDoOnlineAPI, MoneyOffDoOfflineAPI, MoneyOffExportAPI
} from './api';
import type { MoneyOff, MoneyOffDiscount, SearchParams, DeleteParams, OnlineParams } from './etypes';
import store from '@/store';
import checkPermission from '@/utils/permission';

defineOptions({ name: 'MoneyOffIndex' });

const router = useRouter();
const formRef = ref();
const moneyOffType = ref<number>(1);
const loading = ref<boolean>(false);
const tableData = ref<MoneyOff[]>([]);
const total = ref<number>(0);
const shopDialogVisible = ref<boolean>(false);
const currentShopItems = ref<string[]>([]);

const searchForm = reactive<SearchParams>({
  Name: '',
  IsOnline: '',
  PageIndex: 1,
  PageSize: 10,
  MoneyOffType: 1,
  mallId: store.getters.mallId
});

// 将 tableData 展开为多行：每条 MoneyOffDiscountList 条目一行
// 同一活动的多行通过 _rowIndex/_rowCount 做 rowspan
const flatRows = computed(() => {
  const rows: any[] = []
  tableData.value.forEach((item) => {
    const discounts = item.MoneyOffDiscountList || []
    const count = discounts.length || 1
    discounts.forEach((discount, i) => {
      rows.push({
        ...item,
        _discount: discount,
        _rowIndex: i,
        _rowCount: count,
      })
    })
    if (discounts.length === 0) {
      rows.push({ ...item, _discount: {}, _rowIndex: 0, _rowCount: 1 })
    }
  })
  return rows
})

// rowspan：活动名称(0)、有效期(1)、预算(2)、状态(5)、操作(6) 合并同一活动的多行
// 参与商户(3)、优惠规则(4) 每行独立
const spanMethod = ({ columnIndex, row }: { columnIndex: number; row: any }) => {
  if ([0, 1, 2, 5, 6].includes(columnIndex)) {
    if (row._rowIndex === 0) {
      return { rowspan: row._rowCount, colspan: 1 }
    } else {
      return { rowspan: 0, colspan: 0 }
    }
  }
  return { rowspan: 1, colspan: 1 }
}

const checkPermissionFn = (permission: string) => checkPermission(permission);

const formatDate = (time: string) => time ? dayjs(time).format('YYYY-MM-DD HH:mm:ss') : '';

// 参与商户展示
// JoinType: AllShop=1 → "全部"；PartShop=2 → 显示商户名；ApplyProduct=3 → 显示商品所属商户
const getShopNames = (discount: any): string => {
  if (!discount) return ''
  // JoinType=1 全部商户
  if (discount.JoinType === 1) return '全部'
  if (!discount.Items || discount.Items.length === 0) return ''
  const names: string[] = []
  const seen = new Set<string>()
  for (const item of discount.Items) {
    const name = item.ShopName || ''
    if (name && !seen.has(name)) { seen.add(name); names.push(name) }
  }
  if (names.length < 30) return names.join('；')
  return names.slice(0, 30).join('；') + ' ...'
}

// 优惠规则展示（对应原始 ListView.cshtml 的 sb 逻辑）
// DiscountRuleType: DiscountAmount=1(阶梯，无前缀), DiscountRate=2(循环，前缀"每")
// DiscountType: DiscountAmount=1(减元), DiscountRate=2(打折，Discount*10折)
const getDiscountRules = (discount: any, moneyOffType: number): string => {
  if (!discount || !discount.DiscountRuleList || discount.DiscountRuleList.length === 0) return ''
  let sb = ''
  if (discount.DiscountRuleType === 2) sb += '每'
  for (const rule of discount.DiscountRuleList) {
    sb += '满'
    if (moneyOffType === 1) {
      sb += `${rule.SatisfyAmount}元`
    } else {
      sb += `${Math.floor(rule.SatisfyAmount)}件`
    }
    if (rule.DiscountType === 1) {
      sb += `减${rule.Discount}元`
    } else {
      sb += `打${rule.Discount * 10}折`
    }
    if (discount.DiscountRuleType === 2 && rule.LimitAmount) {
      sb += `（每单最多优惠${rule.LimitAmount}元）`
    }
    sb += '；'
  }
  return sb
}

const handleTabChange = () => { searchForm.PageIndex = 1; searchForm.MoneyOffType = moneyOffType.value; getList(); };
const handleSearch = () => { searchForm.PageIndex = 1; getList(); };
const handleReset = () => { formRef.value.resetFields(); searchForm.PageIndex = 1; getList(); };
const handleRefresh = () => { getList(); };

const handleExport = async () => {
  const res = await MoneyOffExportAPI({ ...searchForm, PageIndex: 1, PageSize: 1 }) as any;
  handlerExportCommon(res);
};

const handleAdd = () => { router.push({ name: 'MoneyOff-Edit', query: { id: 0, mallID: store.getters.mallId } }); };
const handleView = (row: MoneyOff) => { router.push({ name: 'MoneyOff-Edit', query: { id: row.ID, readOnly: 'true', mallID: store.getters.mallId } }); };
const handleEdit = (row: MoneyOff) => { router.push({ name: 'MoneyOff-Edit', query: { id: row.ID, mallID: store.getters.mallId } }); };

const handleOnline = async (row: MoneyOff) => {
  await ElMessageBox.confirm('确定上线？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' });
  const res: any = await MoneyOffDoOnlineAPI({ ID: row.ID, mallId: store.getters.mallId } as OnlineParams);
  if (res?.Code === 1) { ElMessage.success('上线成功'); getList(); } else { ElMessage.error(res?.Message || '上线失败'); }
};

const handleOffline = async (row: MoneyOff) => {
  await ElMessageBox.confirm('确定下线？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' });
  const res: any = await MoneyOffDoOfflineAPI({ ID: row.ID, mallId: store.getters.mallId } as OnlineParams);
  if (res?.Code === 1) { ElMessage.success('下线成功'); getList(); } else { ElMessage.error(res?.Message || '下线失败'); }
};

const handleDelete = async (row: MoneyOff) => {
  // try {
    await ElMessageBox.confirm('确定删除？', '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' });
    const res: any = await MoneyOffDoDeleteAPI({ ID: row.ID, mallId: store.getters.mallId } as DeleteParams);
    if (res.Code === 1) { ElMessage.success('删除成功'); getList(); } else { ElMessage.error(res?.Message || '删除失败'); }
  // } catch (e: any) {
  //   if (e !== 'cancel') ElMessage.error(e?.message || '删除失败');
  // }
};

const handleViewMore = (discount: any) => {
  if (!discount.Items || discount.Items.length === 0) return
  const seen = new Set<string>()
  const names: string[] = []
  for (const item of discount.Items) {
    const name = item.ShopName || ''
    if (name && !seen.has(name)) { seen.add(name); names.push(name) }
  }
  currentShopItems.value = names
  shopDialogVisible.value = true
};

const handleSizeChange = (size: number) => { searchForm.PageSize = size; getList(); };
const handlePageChange = (page: number) => { searchForm.PageIndex = page; getList(); };

const getList = async () => {
  try {
    loading.value = true;
    searchForm.MoneyOffType = moneyOffType.value;
    const res = await MoneyOffListViewAPI(searchForm) as any;
    if (res.Code === 1) {
      tableData.value = res.Data || [];
      total.value = res.Data2 || 0;
    } else {
      ElMessage.error(res.Message || '获取列表失败');
    }
  } catch (e: any) {
    ElMessage.error(e?.message || '获取列表失败');
  } finally {
    loading.value = false;
  }
};

onMounted(() => { getList(); });
</script>

<style scoped lang="scss">
</style>