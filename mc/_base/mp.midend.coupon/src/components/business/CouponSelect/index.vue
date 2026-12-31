<template>
  <el-dialog
    :model-value="visible"
    :title="title"
    width="1100px"
    destroy-on-close
    append-to-body
    class="coupon-select-dialog"
    @update:model-value="handleVisibleChange"
    @closed="handleClosed"
  >
    <div v-if="createVoucherButtons.length" class="create-voucher-actions">
      <el-button
        v-for="item in createVoucherButtons"
        :key="item.value"
        type="primary"
        plain
        @click="handleCreateVoucherTemplate(item.value)"
      >
        + 新增{{ item.label }}
      </el-button>
    </div>

    <el-form class="search-bar" :model="query" label-width="110px" inline>
      <el-form-item label="券模板编号">
        <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
      </el-form-item>
      <el-form-item label="券名称">
        <el-input v-model="query.name" placeholder="请输入券名称" clearable />
      </el-form-item>
      <el-form-item label="券类型">
        <el-select v-model="query.type" placeholder="全部" clearable class="filter-select">
          <el-option
            v-for="opt in voucherTypeOptions"
            :key="opt.value"
            :label="opt.label"
            :value="opt.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="券创建方类型">
        <el-select
          v-model="query.createNodeType"
          placeholder="全部"
          clearable
          class="filter-select"
        >
          <el-option
            v-for="opt in CREATE_NODE_TYPE_OPTIONS"
            :key="opt.value"
            :label="opt.label"
            :value="opt.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="券创建方">
        <jd-project-selector
          v-model="query.createNodeId"
          v-model:visible="createNodeSelectorVisible"
          selector-type="project"
          select-mode="single"
          show-trigger
          :trigger-width="180"
          placeholder="请选择券创建方"
          @cancel="createNodeSelectorVisible = false"
        />
      </el-form-item>
      <el-form-item label="券可核销方">
        <jd-project-selector
          v-model="query.orgVerifyNodeId"
          v-model:visible="orgVerifyNodeSelectorVisible"
          selector-type="project"
          select-mode="single"
          show-trigger
          :trigger-width="180"
          placeholder="请选择券可核销方"
          @cancel="orgVerifyNodeSelectorVisible = false"
        />
      </el-form-item>
      <div class="search-actions">
        <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
        <el-button @click="handleReset">重置</el-button>
      </div>
    </el-form>

    <el-table
      ref="tableRef"
      v-loading="loading"
      :data="tableData"
      border
      stripe
      row-key="id"
      max-height="420"
      :header-cell-style="{ background: '#f5f7fa' }"
      @selection-change="handleSelectionChange"
      @row-click="handleRowClick"
    >
      <el-table-column
        v-if="multiple"
        type="selection"
        width="55"
        align="center"
        :reserve-selection="true"
      />
      <el-table-column v-else label="选择" width="55" align="center">
        <template #default="{ row }">
          <el-radio
            :model-value="singleSelectedId ?? undefined"
            :value="row.id"
            @change="selectSingle(row as CouponSelectItem)"
            @click.stop
          />
        </template>
      </el-table-column>
      <el-table-column label="券类型" width="90" align="center">
        <template #default="{ row }">
          {{ VOUCHER_TYPE_MAP[row.type] ?? '-' }}
        </template>
      </el-table-column>
      <el-table-column prop="ruleNo" label="券模板编号" width="180" show-overflow-tooltip />
      <el-table-column prop="name" label="券名称" min-width="140" show-overflow-tooltip />
      <el-table-column label="券创建方类型" width="120" align="center">
        <template #default="{ row }">
          {{ CREATE_NODE_TYPE_MAP[row.createNodeType] ?? '-' }}
        </template>
      </el-table-column>
      <el-table-column label="券创建方" width="140" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.createNodeName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="券码有效期" min-width="180" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.indateDesc || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="券可核销方" width="110" align="center">
        <template #default="{ row }">
          <el-button
            v-if="row.orgVerifyList?.length"
            link
            type="primary"
            @click.stop="showOrgDetail(row as CouponSelectItem)"
          >
            查看
          </el-button>
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column label="总库存" width="90" align="right">
        <template #default="{ row }">
          {{ row.storeCount ?? '-' }}
        </template>
      </el-table-column>
      <el-table-column label="可用库存" width="90" align="right">
        <template #default="{ row }">
          {{ row.storeOverCount ?? '-' }}
        </template>
      </el-table-column>
      <el-table-column label="最后修改" width="170" align="center">
        <template #default="{ row }">
          {{ row.updateTime || '-' }}
        </template>
      </el-table-column>
    </el-table>

    <div class="table-pagination">
      <el-pagination
        v-model:current-page="query.pageIndex"
        v-model:page-size="query.pageSize"
        prev-text="上一页"
        next-text="下一页"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="prev, pager, next, sizes"
        :background="true"
        @size-change="handleSizeChange"
        @current-change="fetchList"
      />
    </div>

    <template #footer>
      <div class="dialog-footer">
        <span class="selected-tip">已选{{ selectedCount }} 项</span>
        <div>
          <el-button @click="handleCancel">取消</el-button>
          <el-button type="primary" @click="handleConfirm">保存选择</el-button>
        </div>
      </div>
    </template>

    <el-dialog v-model="orgDialogVisible" :title="orgDialogTitle" width="420px" append-to-body>
      <ul class="org-list">
        <li v-for="org in orgDialogList" :key="org.nodeId">
          <span>{{ org.nodeName }}</span>
          <el-tag size="small">{{ CREATE_NODE_TYPE_MAP[org.nodeType] ?? '-' }}</el-tag>
        </li>
      </ul>
    </el-dialog>
  </el-dialog>
</template>

<script setup lang="ts">
  import { computed, nextTick, reactive, ref, watch } from 'vue';
  import { ElMessage, type TableInstance } from 'element-plus';
  import { useRoute, useRouter } from 'vue-router';
  import { listSelectableCoupons } from '@/apis/couponSelect';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import type { CardVoucherRuleOrgDTO } from '@/types/couponTemplate';
  import type { CouponSelectItem, CouponSelectListParams } from '@/types/couponSelect';
  import { pickTenantQuery } from '@/utils/routeQuery';
  import {
    CREATE_NODE_TYPE_MAP,
    CREATE_NODE_TYPE_OPTIONS,
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
  } from './constants';

  defineOptions({ name: 'CouponSelect' });

  const props = withDefaults(
    defineProps<{
      /** 弹窗显隐 */
      visible: boolean;
      /** 是否多选，默认 true */
      multiple?: boolean;
      /** 弹窗标题 */
      title?: string;
      /** 回显已选券模板 ID */
      selectedIds?: number[];
      /** 限定可查询券类型（数组或逗号分隔字符串） */
      voucherTypes?: Array<number | string> | string;
      /** 限定适用业务（数组或逗号分隔字符串） */
      applyChannels?: Array<number | string> | string;
    }>(),
    {
      multiple: true,
      title: '选择券',
      selectedIds: () => [],
      voucherTypes: undefined,
      applyChannels: undefined,
    }
  );

  const emit = defineEmits<{
    'update:visible': [value: boolean];
    /** 确认：始终返回行数据数组（单选长度 0/1） */
    confirm: [rows: CouponSelectItem[]];
    cancel: [];
  }>();

  const loading = ref(false);
  const router = useRouter();
  const route = useRoute();
  const total = ref(0);
  const tableData = ref<CouponSelectItem[]>([]);
  const tableRef = ref<TableInstance>();
  /** 程序化回显勾选时忽略 selection-change，避免清掉跨页已选*/
  const syncingSelection = ref(false);

  /** 跨页已选缓存（id 项完整行） */
  const selectedMap = ref<Map<number, CouponSelectItem>>(new Map());
  const singleSelectedId = ref<number | null>(null);

  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    ruleNo: '',
    name: '',
    type: undefined as number | undefined,
    createNodeType: undefined as number | undefined,
    createNodeId: 0 as number,
    orgVerifyNodeId: 0 as number,
  });
  const createNodeSelectorVisible = ref(false);
  const orgVerifyNodeSelectorVisible = ref(false);

  const allowedVoucherTypeSet = computed(() => {
    const values = parseNumberList(props.voucherTypes);
    if (!values.length) return undefined;
    return new Set(values);
  });
  const voucherTypeOptions = computed(() => {
    if (!allowedVoucherTypeSet.value) return VOUCHER_TYPE_OPTIONS;
    return VOUCHER_TYPE_OPTIONS.filter(opt => allowedVoucherTypeSet.value?.has(opt.value));
  });
  const createVoucherButtons = computed(() => {
    const values = parseNumberList(props.voucherTypes);
    if (!values.length) return VOUCHER_TYPE_OPTIONS;
    const allowed = new Set(values);
    return VOUCHER_TYPE_OPTIONS.filter(opt => allowed.has(opt.value));
  });

  const selectedCount = computed(() => {
    if (props.multiple) return selectedMap.value.size;
    return singleSelectedId.value != null ? 1 : 0;
  });

  watch(
    () => props.visible,
    async open => {
      if (!open) return;
      ensureTypeInAllowedSet();
      initSelectionFromProps();
      query.pageIndex = 1;
      await fetchList();
      await nextTick();
      syncTableSelection();
    }
  );
  watch(
    allowedVoucherTypeSet,
    () => {
      ensureTypeInAllowedSet();
    },
    { immediate: true }
  );

  function initSelectionFromProps() {
    selectedMap.value = new Map();
    singleSelectedId.value = null;
    if (!props.selectedIds?.length) return;

    if (props.multiple) {
      // 仅有 id 时先占位，列表加载后用行数据补全
      props.selectedIds.forEach(id => {
        selectedMap.value.set(id, {
          id,
          type: 0,
          ruleNo: '',
          name: '',
          createNodeType: 0,
          createNodeId: 0,
          createNodeName: '',
          indateDesc: '',
          orgVerifyList: [],
          storeCount: 0,
          storeOverCount: 0,
          updateTime: '',
        });
      });
    } else {
      singleSelectedId.value = props.selectedIds[0] ?? null;
    }
  }

  function syncTableSelection() {
    if (!props.multiple || !tableRef.value) return;
    syncingSelection.value = true;
    tableRef.value.clearSelection();
    tableData.value.forEach(row => {
      if (selectedMap.value.has(row.id)) {
        tableRef.value?.toggleRowSelection(row, true);
      }
    });
    nextTick(() => {
      syncingSelection.value = false;
    });
  }

  function buildParams(): CouponSelectListParams {
    const typeFilter =
      query.type !== undefined ? String(query.type) : normalizeCsv(props.voucherTypes);
    return {
      pageIndex: query.pageIndex,
      pageSize: query.pageSize,
      ruleNo: query.ruleNo || undefined,
      name: query.name || undefined,
      type: typeFilter,
      applyChannel: normalizeCsv(props.applyChannels),
      createNodeType: query.createNodeType,
      createNodeId: query.createNodeId || undefined,
      orgVerifyNodeId: query.orgVerifyNodeId || undefined,
    };
  }

  function normalizeCsv(value?: Array<number | string> | string): string | undefined {
    if (value === undefined || value === null) return undefined;
    if (Array.isArray(value)) {
      const csv = value
        .map(String)
        .map(item => item.trim())
        .filter(Boolean)
        .join(',');
      return csv || undefined;
    }
    const csv = value
      .split(',')
      .map(item => item.trim())
      .filter(Boolean)
      .join(',');
    return csv || undefined;
  }

  function parseNumberList(value?: Array<number | string> | string): number[] {
    if (value === undefined || value === null) return [];
    const source = Array.isArray(value) ? value.map(String) : value.split(',');
    return source
      .map(item => item.trim())
      .filter(Boolean)
      .map(item => Number(item))
      .filter(item => Number.isInteger(item));
  }

  function ensureTypeInAllowedSet() {
    if (!allowedVoucherTypeSet.value) return;
    if (query.type !== undefined && !allowedVoucherTypeSet.value.has(query.type)) {
      query.type = undefined;
    }
  }

  async function fetchList() {
    loading.value = true;
    try {
      const res = await listSelectableCoupons(buildParams());
      tableData.value = res.list;
      total.value = res.total;
      // 用本页真实行补全已选缓存
      res.list.forEach(row => {
        if (selectedMap.value.has(row.id)) {
          selectedMap.value.set(row.id, row);
        }
      });
      await nextTick();
      syncTableSelection();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询可选券列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }

  function handleCreateVoucherTemplate(type: number) {
    const target = router.resolve({
      path: '/couponTemplate/Create',
      query: { ...pickTenantQuery(route.query), type: String(type) },
    });
    window.open(target.href, '_blank');
  }

  function handleReset() {
    Object.assign(query, {
      pageIndex: 1,
      pageSize: 20,
      ruleNo: '',
      name: '',
      type: undefined,
      createNodeType: undefined,
      createNodeId: 0,
      orgVerifyNodeId: 0,
    });
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  function handleSelectionChange(rows: CouponSelectItem[]) {
    if (!props.multiple || syncingSelection.value) return;
    const pageIds = new Set(tableData.value.map(r => r.id));
    // 先清掉本页旧选
    pageIds.forEach(id => selectedMap.value.delete(id));
    // 写入本页新选
    rows.forEach(row => selectedMap.value.set(row.id, row));
  }

  function selectSingle(row: CouponSelectItem) {
    singleSelectedId.value = row.id;
    selectedMap.value = new Map([[row.id, row]]);
  }

  function handleRowClick(row: CouponSelectItem) {
    if (props.multiple) {
      tableRef.value?.toggleRowSelection(row);
      return;
    }
    selectSingle(row);
  }

  // ── 可核销方弹窗──────────────────────────────
  const orgDialogVisible = ref(false);
  const orgDialogTitle = ref('');
  const orgDialogList = ref<CardVoucherRuleOrgDTO[]>([]);

  function showOrgDetail(row: CouponSelectItem) {
    orgDialogTitle.value = `券可核销方- ${row.name}`;
    orgDialogList.value = row.orgVerifyList ?? [];
    orgDialogVisible.value = true;
  }

  function handleVisibleChange(val: boolean) {
    emit('update:visible', val);
  }

  function handleCancel() {
    emit('update:visible', false);
    emit('cancel');
  }

  function handleConfirm() {
    let rows: CouponSelectItem[];
    if (props.multiple) {
      rows = Array.from(selectedMap.value.values());
    } else if (singleSelectedId.value != null) {
      const row =
        selectedMap.value.get(singleSelectedId.value) ||
        tableData.value.find(r => r.id === singleSelectedId.value);
      rows = row ? [row] : [];
    } else {
      rows = [];
    }

    if (!rows.length) {
      ElMessage.warning('请至少选择一张券');
      return;
    }

    emit('confirm', rows);
    emit('update:visible', false);
  }

  function handleClosed() {
    tableData.value = [];
  }
</script>

<style scoped lang="less">
  .search-bar {
    margin-bottom: 12px;

    :deep(.el-input),
    .filter-select,
    .filter-org-picker {
      width: 180px;
    }

    .search-actions {
      width: 100%;
      padding-left: 110px;
      margin-top: 4px;
      display: flex;
      align-items: center;
      gap: 8px;
    }
  }

  .create-voucher-actions {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-bottom: 12px;
  }

  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }

  .dialog-footer {
    display: flex;
    align-items: center;
    justify-content: space-between;
    width: 100%;

    .selected-tip {
      font-size: 13px;
      color: var(--el-text-color-secondary);
    }
  }

  .org-list {
    margin: 0;
    padding-left: 0;
    list-style: none;

    li {
      display: flex;
      align-items: center;
      gap: 8px;
      line-height: 2;
    }
  }
</style>
