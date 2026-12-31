<template>
  <el-card>
    <h3>卡券投放情况</h3>
    <el-divider />
    <el-form ref="formRef" :model="query" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="商场券模板编号" prop="ruleNo">
            <el-select
              v-model="query.ruleNo"
              filterable
              remote
              clearable
              reserve-keyword
              placeholder="请输入商场券模板编号"
              :remote-method="searchByRuleNo"
              :loading="ruleNoLoading"
              @change="handleRuleNoChange"
              @clear="handleRuleClear"
            >
              <el-option
                v-for="opt in ruleNoOptions"
                :key="`no-${opt.id}-${opt.ruleNo}`"
                :label="formatRuleOptionLabel(opt.ruleNo, opt.name)"
                :value="opt.ruleNo"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券名称" prop="ruleName">
            <el-select
              v-model="query.ruleName"
              filterable
              remote
              clearable
              reserve-keyword
              placeholder="请输入券名称"
              :remote-method="searchByName"
              :loading="ruleNameLoading"
              @change="handleRuleNameChange"
              @clear="handleRuleClear"
            >
              <el-option
                v-for="opt in ruleNameOptions"
                :key="`name-${opt.id}-${opt.ruleNo}`"
                :label="formatRuleOptionLabel(opt.ruleNo, opt.name)"
                :value="opt.name"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券类型" prop="type">
            <el-select v-model="query.type" placeholder="请选择券类型" clearable>
              <el-option
                v-for="opt in VOUCHER_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="投放渠道" prop="putInChannelID">
            <el-select
              v-model="query.putInChannelID"
              placeholder="请选择投放渠道"
              clearable
              filterable
            >
              <el-option
                v-for="opt in channelOptions"
                :key="opt.channelEnumValue"
                :label="opt.name"
                :value="opt.channelEnumValue"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="一级渠道" prop="thirdPartyName">
            <el-input
              v-model="query.thirdPartyName"
              placeholder="请输入一级渠道"
              clearable
              maxlength="200"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button
          v-if="checkPermission('mpv_CV_PutInCouponManageExport')"
          type="primary"
          :icon="Download"
          :loading="exporting"
          @click="handleExport"
        >
          导出当前结果
        </el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
          <el-table-column prop="id" label="编号" width="80" align="center" fixed="left" />
          <el-table-column label="券渠道" width="100" align="center" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).platformTypeDesc || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="券属性" width="90" align="center">
            <template #default="{ row }">
              {{ (row as PutInCouponItem).couponAttribute || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="集团券模板编号" min-width="160" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).groupRuleNo || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="商场券模板编号" min-width="160" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).ruleNo || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="商户券模板编号" min-width="160" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).shopRuleNo || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="券类型" width="100" align="center">
            <template #default="{ row }">
              {{ (row as PutInCouponItem).cardVoucherTypeName || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column prop="ruleName" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column label="有效期" min-width="160" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).useSpanDsc || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="投放渠道" min-width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).putInChannelName || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="一级渠道ID" min-width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).thirdPartyID || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="一级渠道名称" min-width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).thirdPartyName || EMPTY_TEXT }}
            </template>
          </el-table-column>
          <el-table-column label="总库存" width="100" align="center">
            <template #default="{ row }">
              {{ (row as PutInCouponItem).storeCount }}
            </template>
          </el-table-column>
          <el-table-column label="可用库存" width="100" align="center">
            <template #default="{ row }">
              {{ (row as PutInCouponItem).storeOverCount }}
            </template>
          </el-table-column>
          <el-table-column label="最后修改" min-width="200" show-overflow-tooltip>
            <template #default="{ row }">
              {{ (row as PutInCouponItem).userModifiedDesc || EMPTY_TEXT }}
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination
          v-model:current-page="query.pageIndex"
          v-model:page-size="query.pageSize"
          prev-text="上一页"
          next-text="下一页"
          :total="total"
          :page-sizes="[20, 50, 100]"
          layout="prev, pager, next, sizes"
          :background="DEFAULT_PAGINATION.background"
          @size-change="handleSizeChange"
          @current-change="fetchList"
        />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
  import { Search, RefreshLeft, Download } from '@element-plus/icons-vue';
  import type { FormInstance } from 'element-plus';
  import { handleExportResult } from 'remoteApp/JDUtils';
  import { fetchPutInChannelList } from '@/apis/putInChannel';
  import {
    exportPutInCouponList,
    fetchPutInCouponList,
    fetchRuleAutoComplete,
  } from '@/apis/putInCoupon';
  import { checkPermission } from '@/utils/permission';
  import envconfig from '@/utils/envconfig';
  import { EMPTY_TEXT, VOUCHER_TYPE_OPTIONS, formatRuleOptionLabel } from './constants';
  import type { PutInCouponItem, PutInCouponQuery, RuleAutoCompleteItem } from './types';

  defineOptions({
    name: 'PutInCouponList',
  });

  definePage({
    name: 'PutInCouponList',
    meta: {
      title: '卡券投放情况',
      permission: ['mpv_CV_PutInCouponManageList'],
    },
  });

  const route = useRoute();
  const formRef = ref<FormInstance>();
  const loading = ref(false);
  const exporting = ref(false);
  const total = ref(0);
  const tableData = ref<PutInCouponItem[]>([]);

  const ruleNoLoading = ref(false);
  const ruleNameLoading = ref(false);
  const ruleNoOptions = ref<RuleAutoCompleteItem[]>([]);
  const ruleNameOptions = ref<RuleAutoCompleteItem[]>([]);
  const channelOptions = ref<{ channelEnumValue: number; name: string }[]>([]);

  const query = reactive<PutInCouponQuery>({
    ruleNo: '',
    ruleName: '',
    cardVoucherRuleID: '',
    type: '',
    putInChannelID: '',
    thirdPartyName: '',
    pageIndex: DEFAULT_PAGINATION.page,
    pageSize: 20,
  });

  const downloadUrl = computed(
    () => `${envconfig.local}/Export/ExportExcelList?mallID=${route.query.mallID ?? ''}&groupID=6`
  );

  async function fetchList() {
    loading.value = true;
    try {
      const res = await fetchPutInCouponList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询卡券投放情况失败');
    } finally {
      loading.value = false;
    }
  }

  async function loadChannels() {
    try {
      const res = await fetchPutInChannelList({
        pageIndex: 1,
        pageSize: 200,
        state: 3,
      });
      channelOptions.value = res.list.map(item => ({
        channelEnumValue: item.channelEnumValue,
        name: item.name,
      }));
    } catch {
      channelOptions.value = [];
    }
  }

  async function searchByRuleNo(keyword: string) {
    ruleNoLoading.value = true;
    try {
      ruleNoOptions.value = await fetchRuleAutoComplete({
        fieldName: 'ruleNo',
        fieldValue: keyword || '',
      });
    } catch {
      ruleNoOptions.value = [];
    } finally {
      ruleNoLoading.value = false;
    }
  }

  async function searchByName(keyword: string) {
    ruleNameLoading.value = true;
    try {
      ruleNameOptions.value = await fetchRuleAutoComplete({
        fieldName: 'name',
        fieldValue: keyword || '',
      });
    } catch {
      ruleNameOptions.value = [];
    } finally {
      ruleNameLoading.value = false;
    }
  }

  function syncRuleSelection(item: RuleAutoCompleteItem | undefined) {
    if (!item) {
      query.cardVoucherRuleID = '';
      return;
    }
    query.ruleNo = item.ruleNo;
    query.ruleName = item.name;
    query.cardVoucherRuleID = item.id > 0 ? item.id : '';
    if (!ruleNoOptions.value.some(o => o.ruleNo === item.ruleNo)) {
      ruleNoOptions.value = [item, ...ruleNoOptions.value];
    }
    if (!ruleNameOptions.value.some(o => o.ruleNo === item.ruleNo)) {
      ruleNameOptions.value = [item, ...ruleNameOptions.value];
    }
  }

  function handleRuleNoChange(ruleNo: string) {
    if (!ruleNo) {
      handleRuleClear();
      return;
    }
    const hit =
      ruleNoOptions.value.find(o => o.ruleNo === ruleNo) ||
      ruleNameOptions.value.find(o => o.ruleNo === ruleNo);
    syncRuleSelection(hit);
  }

  function handleRuleNameChange(name: string) {
    if (!name) {
      handleRuleClear();
      return;
    }
    const hit =
      ruleNameOptions.value.find(o => o.name === name) ||
      ruleNoOptions.value.find(o => o.name === name);
    syncRuleSelection(hit);
  }

  function handleRuleClear() {
    query.ruleNo = '';
    query.ruleName = '';
    query.cardVoucherRuleID = '';
  }

  function handleSearch() {
    query.pageIndex = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleReset() {
    formRef.value?.resetFields();
    query.cardVoucherRuleID = '';
    query.pageIndex = DEFAULT_PAGINATION.page;
    ruleNoOptions.value = [];
    ruleNameOptions.value = [];
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = DEFAULT_PAGINATION.page;
    fetchList();
  }

  async function handleExport() {
    exporting.value = true;
    try {
      const res = await exportPutInCouponList(query);
      await handleExportResult(res, { downloadUrl: downloadUrl.value });
    } catch {
      ElMessage.error('导出失败，请重试！');
    } finally {
      exporting.value = false;
    }
  }

  onMounted(() => {
    loadChannels();
    fetchList();
  });
</script>

<style scoped lang="less">
  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }
</style>
