<!--* 选券 iframe 页面
 * @description 供其他项目通过 iframe 加载，选择券模板后通过 postMessage 回传父页面
 *   URL 入参：
 *     - isMutible=true  多选；否则单选
 *     - types=1,2,3,5   限定券类型（下拉仅展示、列表仅查询这些类型）
 *     - mgroupID/mallID 租户上下文（pickTenantQuery 拾取）-->
<template>
  <el-dialog
    v-model="visible"
    title="选择券"
    width="1100px"
    top="5vh"
    :show-close="false"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    destroy-on-close
    class="coupon-iframe-dialog"
  >
    <!-- 筛选区 -->
    <div class="search-panel">
      <div class="search-panel-header">
        <span class="search-panel-title">
          <el-icon><Filter /></el-icon>筛选条件
        </span>
        <el-button link type="primary" @click="advanced = !advanced">
          {{ advanced ? '收起高级筛选' : '展开高级筛选' }}
          <el-icon class="el-icon--right"><ArrowDown v-if="!advanced" /><ArrowUp v-else /></el-icon>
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
        <el-form-item label="券模板状态">
          <el-select v-model="query.ruleStatus" placeholder="全部" clearable class="filter-select">
            <el-option
              v-for="opt in RULE_STATUS_OPTIONS"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="是否存在草稿">
          <el-select v-model="query.hasDraft" placeholder="全部" clearable class="filter-select">
            <el-option label="是" :value="true" />
            <el-option label="否" :value="false" />
          </el-select>
        </el-form-item>
        <el-form-item label="券审批状态">
          <el-select v-model="query.auditStatus" placeholder="全部" clearable class="filter-select">
            <el-option
              v-for="opt in AUDIT_STATUS_OPTIONS"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="券码来源">
          <el-select
            v-model="query.isThirdVCode"
            placeholder="全部"
            clearable
            class="filter-select"
          >
            <el-option label="内部券" :value="false" />
            <el-option label="三方券" :value="true" />
          </el-select>
        </el-form-item>

        <template v-if="advanced">
          <el-form-item label="转赠功能状态">
            <el-select
              v-model="query.isDonation"
              placeholder="全部"
              clearable
              class="filter-select"
            >
              <el-option label="允许转赠" :value="true" />
              <el-option label="不可转赠" :value="false" />
            </el-select>
          </el-form-item>
          <el-form-item label="创建主体类型">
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
          <el-form-item label="创建主体">
            <jd-project-selector
              v-model="query.createNodeID"
              v-model:visible="createNodeSelectorVisible"
              selector-type="project"
              select-mode="single"
              show-trigger
              :trigger-width="180"
              placeholder="请选择创建主体"
              @cancel="createNodeSelectorVisible = false"
            />
          </el-form-item>
          <el-form-item label="券可发放方">
            <jd-project-selector
              v-model="query.orgSendNodeID"
              v-model:visible="orgSendNodeSelectorVisible"
              selector-type="project"
              select-mode="single"
              show-trigger
              :trigger-width="180"
              placeholder="请选择发放方"
              @cancel="orgSendNodeSelectorVisible = false"
            />
          </el-form-item>
          <el-form-item label="券可核销方">
            <jd-project-selector
              v-model="query.orgVerifyNodeID"
              v-model:visible="orgVerifyNodeSelectorVisible"
              selector-type="project"
              select-mode="single"
              show-trigger
              :trigger-width="180"
              placeholder="请选择核销方"
              @cancel="orgVerifyNodeSelectorVisible = false"
            />
          </el-form-item>
          <el-form-item label="三方名称">
            <el-input v-model="query.tprName" placeholder="请输入三方名称" clearable />
          </el-form-item>
          <el-form-item label="创建时间" class="date-range-item">
            <el-date-picker
              v-model="createTimeRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              class="date-range"
            />
          </el-form-item>
          <el-form-item label="最后修改时间" class="date-range-item">
            <el-date-picker
              v-model="updateTimeRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              class="date-range"
            />
          </el-form-item>
        </template>

        <div class="search-actions">
          <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
          <el-button @click="handleReset">重置</el-button>
        </div>
      </el-form>
    </div>

    <el-divider />

    <!-- 表格 -->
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
        v-if="isMutible"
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
            @change="selectSingle(row as VoucherListItem)"
            @click.stop
          >
            <span></span>
          </el-radio>
        </template>
      </el-table-column>
      <el-table-column prop="ruleNo" label="券模板编号" width="200" fixed="left" />
      <el-table-column label="券类型" width="90" align="center">
        <template #default="{ row }">
          {{ VOUCHER_TYPE_MAP[row.type as VoucherType] ?? '-' }}
        </template>
      </el-table-column>
      <el-table-column prop="name" label="券名称" min-width="140" show-overflow-tooltip />
      <el-table-column label="券模板状态" width="110" align="center">
        <template #default="{ row }">
          <el-tag :type="RULE_STATUS_MAP[row.ruleStatus]?.type || undefined">
            {{ RULE_STATUS_MAP[row.ruleStatus]?.label ?? '-' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="是否存在草稿" width="110" align="center">
        <template #default="{ row }">
          <el-tag :type="row.hasDraft ? 'primary' : 'info'">{{
            row.hasDraft ? '是' : '否'
          }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="券审批状态" width="120" align="center">
        <template #default="{ row }">
          <el-tag
            v-if="row.auditStatus"
            :type="AUDIT_STATUS_MAP[row.auditStatus]?.type || undefined"
          >
            {{ AUDIT_STATUS_MAP[row.auditStatus]?.label ?? '-' }}
          </el-tag>
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column label="模板有效期" min-width="200" align="center">
        <template #default="{ row }">
          <span v-if="row.validStartTime || row.validEndTime">
            {{ row.validStartTime ?? '' }} ~ {{ row.validEndTime ?? '' }}
          </span>
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column label="券码来源" width="90" align="center">
        <template #default="{ row }">
          {{ row.isThirdVCode ? '三方券' : '内部券' }}
        </template>
      </el-table-column>
      <el-table-column label="三方名称" width="120" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.tprName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="优惠内容" width="120" show-overflow-tooltip>
        <template #default="{ row }">
          {{ getBenefitText(row as VoucherListItem) }}
        </template>
      </el-table-column>
      <el-table-column label="抵扣条件" width="140" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.deductible ? `消费满{row.deductible}元可用` : '-' }}
        </template>
      </el-table-column>
      <el-table-column label="单张成本（元）" width="90" align="right">
        <template #default="{ row }">
          {{ row.singleCosts != null ? row.singleCosts : '-' }}
        </template>
      </el-table-column>
      <el-table-column label="单张补贴（元）" width="90" align="right">
        <template #default="{ row }">
          {{ row.subsidy != null ? row.subsidy : '-' }}
        </template>
      </el-table-column>
      <el-table-column label="券码有效期" min-width="200" align="center">
        <template #default="{ row }">
          {{ row.indateDesc || '-' }}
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
      <el-table-column label="创建主体" width="120" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.createNodeName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="可发放方" width="140" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.orgSendList?.map((o: CardVoucherRuleOrgDTO) => o.nodeName).join('/') || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="券可核销方" width="140" show-overflow-tooltip>
        <template #default="{ row }">
          {{ row.orgVerifyList?.map((o: CardVoucherRuleOrgDTO) => o.nodeName).join('/') || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="转赠功能" width="90" align="center">
        <template #default="{ row }">
          {{ row.isDonation ? '允许转赠' : '不可转赠' }}
        </template>
      </el-table-column>
      <el-table-column prop="createTime" label="创建时间" width="160" align="center" />
      <el-table-column prop="updateTime" label="最后修改时间" width="160" align="center" />
      <el-table-column prop="updateName" label="修改人" width="100" />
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
          <el-button type="primary" @click="handleConfirm">确定</el-button>
        </div>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ArrowDown, ArrowUp, Filter } from '@element-plus/icons-vue';
  import type { TableInstance } from 'element-plus';
  import type { CardVoucherRuleOrgDTO, VoucherListItem } from '@/types/couponTemplate';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import {
    AUDIT_STATUS_MAP,
    AUDIT_STATUS_OPTIONS,
    CREATE_NODE_TYPE_OPTIONS,
    RULE_STATUS_MAP,
    RULE_STATUS_OPTIONS,
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
  } from '../couponTemplate/constants';
  import type { VoucherType } from '../couponTemplate/types';
  import type { VoucherListParams } from '@/types/couponTemplate';

  defineOptions({ name: 'CouponIframe' });

  definePage({
    name: 'CouponIframe',
    meta: { title: '选择券', layout: false },
  });

  const route = useRoute();

  // ── URL 入参 ──────────────────────────────────
  /** isMutible=true 时多选，否则单选（沿用传入拼写） */
  const isMutible = computed(() => String(route.query.isMutible).toLowerCase() === 'true');
  /** 限定券类型集合；为空表示不限制*/
  const allowedTypesSet = computed(() => {
    const raw = route.query.types;
    const csv = Array.isArray(raw) ? raw.join(',') : (raw ?? '');
    const set = new Set<number>();
    csv
      .split(',')
      .map(s => s.trim())
      .filter(Boolean)
      .forEach(s => {
        const n = Number(s);
        if (Number.isInteger(n)) set.add(n);
      });
    return set.size ? set : undefined;
  });
  /** 允许查询的券类型 CSV（透传后端，后端支持多类型逗号分隔） */
  const allowedTypesCsv = computed(() => {
    const set = allowedTypesSet.value;
    return set ? Array.from(set).join(',') : undefined;
  });
  /** 券类型下拉选项：限定类型时仅展示这些 */
  const voucherTypeOptions = computed(() => {
    const set = allowedTypesSet.value;
    if (!set) return VOUCHER_TYPE_OPTIONS;
    return VOUCHER_TYPE_OPTIONS.filter(opt => set.has(opt.value));
  });

  // ── 弹窗 / 查询状态──────────────────────────────
  const visible = ref(true);
  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<VoucherListItem[]>([]);
  const advanced = ref(false);
  const tableRef = ref<TableInstance>();

  /** 日期范围（创建时间/最后修改时间）独立维护，提交时拆分 */
  const createTimeRange = ref<[string, string] | null>(null);
  const updateTimeRange = ref<[string, string] | null>(null);

  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    ruleNo: '',
    name: '',
    type: undefined as number | undefined,
    ruleStatus: undefined as number | undefined,
    hasDraft: undefined as boolean | undefined,
    auditStatus: undefined as number | undefined,
    isThirdVCode: undefined as boolean | undefined,
    isDonation: undefined as boolean | undefined,
    tprName: '',
    isStock: true, // 默认只看可用库存；链接传入isStock 时以链接值为准
    createNodeType: undefined as number | undefined,
    createNodeID: 0 as number,
    orgSendNodeID: 0 as number,
    orgVerifyNodeID: 0 as number,
  });
  const createNodeSelectorVisible = ref(false);
  const orgSendNodeSelectorVisible = ref(false);
  const orgVerifyNodeSelectorVisible = ref(false);

  // ── 项URL 链接初始化搜索条件──────────────────
  /** 项query 参数的字符串值（数组取首项） */
  function pickStr(key: string): string {
    const raw = route.query[key];
    if (raw == null) return '';
    return Array.isArray(raw) ? String(raw[0] ?? '') : String(raw);
  }
  /** 取 query 参数的数值（空/非数返回 undefined） */
  function pickNum(key: string): number | undefined {
    const s = pickStr(key).trim();
    if (!s) return undefined;
    const n = Number(s);
    return Number.isNaN(n) ? undefined : n;
  }
  /** 项query 参数的布尔值（'true'→true / 'false'→false / 其余 undefined） */
  function pickBool(key: string): boolean | undefined {
    const t = pickStr(key).trim().toLowerCase();
    if (t === 'true') return true;
    if (t === 'false') return false;
    return undefined;
  }

  /** 用链接传入的搜索条件覆盖默认 query */
  function initQueryFromRoute() {
    query.ruleNo = pickStr('ruleNo');
    query.name = pickStr('name');
    query.tprName = pickStr('tprName');
    query.type = pickNum('type');
    query.ruleStatus = pickNum('ruleStatus');
    query.auditStatus = pickNum('auditStatus');
    query.createNodeType = pickNum('createNodeType');
    query.createNodeID = pickNum('createNodeID') ?? 0;
    query.orgSendNodeID = pickNum('orgSendNodeID') ?? 0;
    query.orgVerifyNodeID = pickNum('orgVerifyNodeID') ?? 0;
    query.hasDraft = pickBool('hasDraft');
    query.isThirdVCode = pickBool('isThirdVCode');
    query.isDonation = pickBool('isDonation');
    // isStock：链接传入则用链接值，否则默认只看可用库存
    query.isStock = pickBool('isStock') ?? true;
    // 类型须落在限定集合内
    const set = allowedTypesSet.value;
    if (set && query.type !== undefined && !set.has(query.type)) {
      query.type = undefined;
    }
  }

  // ── 选择状态──────────────────────────────────
  /** 跨页已选缓存（id 项完整行） */
  const selectedMap = ref<Map<number, VoucherListItem>>(new Map());
  const singleSelectedId = ref<number | null>(null);
  /** 程序化回显勾选时忽略 selection-change，避免清掉跨页已选*/
  const syncingSelection = ref(false);

  const selectedCount = computed(() => {
    if (isMutible.value) return selectedMap.value.size;
    return singleSelectedId.value != null ? 1 : 0;
  });

  async function fetchList() {
    loading.value = true;
    try {
      // 多类型：用户选了某类型则按该类型查；否则按URL 限定类型 CSV 项
      const typeParam = query.type ? String(query.type) : allowedTypesCsv.value;
      const res = await listVouchers({
        pageIndex: query.pageIndex,
        pageSize: query.pageSize,
        ruleNo: query.ruleNo || undefined,
        name: query.name || undefined,
        type: typeParam as unknown as number | undefined,
        ruleStatus: query.ruleStatus,
        hasDraft: query.hasDraft,
        auditStatus: query.auditStatus,
        isThirdVCode: query.isThirdVCode,
        isDonation: query.isDonation,
        tprName: query.tprName || undefined,
        isStock: query.isStock,
        createNodeType: query.createNodeType,
        createNodeID: query.createNodeID || undefined,
        orgSendNodeID: query.orgSendNodeID || undefined,
        orgVerifyNodeID: query.orgVerifyNodeID || undefined,
        createTimeBegin: createTimeRange.value?.[0],
        createTimeEnd: createTimeRange.value?.[1],
        updateTimeBegin: updateTimeRange.value?.[0],
        updateTimeEnd: updateTimeRange.value?.[1],
      } as VoucherListParams);
      tableData.value = res.list;
      total.value = res.total;
      // 用本页真实行补全已选缓存
      res.list.forEach(row => {
        if (row.id != null && selectedMap.value.has(row.id)) {
          selectedMap.value.set(row.id, row);
        }
      });
      await nextTick();
      syncTableSelection();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券模板列表失败');
    } finally {
      loading.value = false;
    }
  }

  function syncTableSelection() {
    if (!isMutible.value || !tableRef.value) return;
    syncingSelection.value = true;
    tableRef.value.clearSelection();
    tableData.value.forEach(row => {
      if (row.id != null && selectedMap.value.has(row.id)) {
        tableRef.value?.toggleRowSelection(row, true);
      }
    });
    nextTick(() => {
      syncingSelection.value = false;
    });
  }

  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }

  function handleReset() {
    Object.assign(query, {
      pageIndex: 1,
      pageSize: 20,
      ruleNo: '',
      name: '',
      type: undefined,
      ruleStatus: undefined,
      hasDraft: undefined,
      auditStatus: undefined,
      isThirdVCode: undefined,
      isDonation: undefined,
      tprName: '',
      // 重置仍默认只看可用库存（符合"仅支持查看可用库存要求）
      isStock: true,
      createNodeType: undefined,
      createNodeID: 0,
      orgSendNodeID: 0,
      orgVerifyNodeID: 0,
    });
    createTimeRange.value = null;
    updateTimeRange.value = null;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  // ── 选择交互 ──────────────────────────────────
  function handleSelectionChange(rows: VoucherListItem[]) {
    if (!isMutible.value || syncingSelection.value) return;
    const pageIds = new Set(tableData.value.map(r => r.id));
    // 先清掉本页旧选
    pageIds.forEach(id => {
      if (id != null) selectedMap.value.delete(id);
    });
    // 写入本页新选
    rows.forEach(row => {
      if (row.id != null) selectedMap.value.set(row.id, row);
    });
  }

  function selectSingle(row: VoucherListItem) {
    if (row.id == null) return;
    singleSelectedId.value = row.id;
    selectedMap.value = new Map([[row.id, row]]);
  }

  function handleRowClick(row: VoucherListItem) {
    if (isMutible.value) {
      tableRef.value?.toggleRowSelection(row);
      return;
    }
    selectSingle(row);
  }

  // ── 优惠内容展示 ──────────────────────────────
  function getBenefitText(row: VoucherListItem): string {
    switch (row.type) {
      case 1: // 代金券
        return row.reduceMoney != null ? `项{row.reduceMoney}元` : '-';
      case 2: // 折扣券
        return row.discountAmount != null ? `${row.discountAmount}折` : '-';
      case 3: // 兑换券
        return row.exchangeInfo || '-';
      case 4: // 优惠券
        return row.youHuiInfo || '-';
      case 5: // 停车券
        if (row.insteadMoney != null && row.insteadMoney > 0) return `项{row.insteadMoney}元`;
        if (row.insteadTime != null && row.insteadTime > 0) return `项{row.insteadTime}分钟`;
        return '-';
      case 7: // 入场券
        return row.exchangeInfo || '-';
      default:
        return '-';
    }
  }

  // ── 父页面通信 ──────────────────────────────────
  function postToParent(operationType: 'confirm' | 'cancel', pdata: unknown) {
    window.parent.postMessage(
      {
        type: 'midend-couponmessage',
        operationType,
        fromSource: JSON.stringify(pdata),
      },
      '*'
    );
  }

  function getSelectedRows(): VoucherListItem[] {
    if (isMutible.value) return Array.from(selectedMap.value.values());
    if (singleSelectedId.value == null) return [];
    const row =
      selectedMap.value.get(singleSelectedId.value) ??
      tableData.value.find(r => r.id === singleSelectedId.value);
    return row ? [row] : [];
  }

  function handleConfirm() {
    const rows = getSelectedRows();
    if (!rows.length) {
      ElMessage.warning('请至少选择一张券');
      return;
    }
    // 多选返回数组，单选返回单个对象
    const pdata = isMutible.value ? rows : rows[0];
    postToParent('confirm', pdata);
  }

  function handleCancel() {
    postToParent('cancel', '');
  }

  // 确保券类型筛选值始终落在限定范围内
  watch(
    () => allowedTypesSet.value,
    () => {
      const set = allowedTypesSet.value;
      if (set && query.type !== undefined && !set.has(query.type)) {
        query.type = undefined;
      }
    },
    { immediate: true }
  );

  // 先用链接入参初始化搜索条件，再拉首屏数据
  onMounted(() => {
    initQueryFromRoute();
    fetchList();
  });
</script>

<style scoped lang="less">
  .search-panel {
    .search-panel-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 16px;

      .search-panel-title {
        display: inline-flex;
        align-items: center;
        gap: 6px;
        font-size: 14px;
        font-weight: 500;
        color: var(--el-text-color-primary);
      }
    }

    .search-bar {
      :deep(.el-input),
      .filter-select,
      .filter-org-picker {
        width: 180px;
      }

      .date-range {
        width: 320px;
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

  // 隐藏单选radio 项label 文本占位，仅保留圆点
  .el-radio {
    :deep(.el-radio__label) {
      display: none;
    }
  }
</style>
