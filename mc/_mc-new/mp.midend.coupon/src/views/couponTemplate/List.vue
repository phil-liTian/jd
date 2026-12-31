<template>
  <div class="coupon-template-list">
    <el-card shadow="never">
      <h3>券模板管理</h3>
      <el-divider />

      <!-- 筛选区 -->
      <div class="search-panel">
        <!-- 筛选条件标题行 -->
        <div class="search-panel-header">
          <span class="search-panel-title">
            <el-icon><Filter /></el-icon>筛选条件
          </span>
          <el-button link type="primary" @click="advanced = !advanced">
            {{ advanced ? '收起高级筛选' : '展开高级筛选' }}
            <el-icon class="el-icon--right"
              ><ArrowDown v-if="!advanced" /><ArrowUp v-else
            /></el-icon>
          </el-button>
        </div>

        <!-- 筛选字段-->
        <el-form class="search-bar" :model="query" label-width="110px" inline>
          <!-- 常驻 7 个字段-->
          <el-form-item label="券模板编号">
            <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
          </el-form-item>
          <el-form-item label="券名称">
            <el-input v-model="query.name" placeholder="请输入券名称" clearable />
          </el-form-item>
          <el-form-item label="券类型">
            <el-select v-model="query.type" placeholder="全部" clearable class="filter-select">
              <el-option
                v-for="opt in VOUCHER_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="券模板状态">
            <el-select
              v-model="query.ruleStatus"
              placeholder="全部"
              clearable
              class="filter-select"
            >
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
            <el-select
              v-model="query.auditStatus"
              placeholder="全部"
              clearable
              class="filter-select"
            >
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

          <!-- 展开后显示的字段 -->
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
                ref="createNodeSelectorRef"
                v-model="query.createNodeID"
                v-model:visible="createNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                :show-type-selector="false"
                show-trigger
                triggerWidth="180px"
                class="filter-org-picker"
                placeholder="请选择创建主体"
                @confirm="handleCreateNodeConfirm"
                @cancel="createNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券可发放方">
              <jd-project-selector
                ref="orgSendNodeSelectorRef"
                v-model="query.orgSendNodeID"
                v-model:visible="orgSendNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                :show-type-selector="false"
                show-trigger
                triggerWidth="180px"
                class="filter-org-picker"
                placeholder="请选择发放方"
                @confirm="handleOrgSendNodeConfirm"
                @cancel="orgSendNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券可核销方">
              <jd-project-selector
                ref="orgVerifyNodeSelectorRef"
                v-model="query.orgVerifyNodeID"
                v-model:visible="orgVerifyNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                :show-type-selector="false"
                show-trigger
                triggerWidth="180px"
                class="filter-org-picker"
                placeholder="请选择核销方"
                @confirm="handleOrgVerifyNodeConfirm"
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

          <!-- 操作按钮区-->
          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
            <el-button
              :type="query.isStock ? 'primary' : 'default'"
              :plain="query.isStock"
              @click="handleStockToggle"
              >只看有可用库存的券模板</el-button
            >
          </div>
        </el-form>
      </div>
      <!-- </el-card>

    <el-card shadow="never" class="table-card"> -->
      <!-- <div class="table-total">
        共 <span class="total-num">{{ total }}</span> 条数据
      </div> -->
      <!-- 操作按钮区-->
      <el-divider />
      <!-- 操作栏-->
      <div class="action-bar">
        <el-button
          v-if="checkPermission('mpv_CV_RuleEdit')"
          type="primary"
          :icon="Plus"
          @click="createDialogVisible = true"
          >新增券</el-button
        >
      </div>
      <!-- 表格 -->
      <el-table
        v-loading="loading"
        :data="tableData"
        border
        stripe
        :header-cell-style="{ background: '#f5f7fa' }"
      >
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
            <el-link
              v-if="
                row.ruleStatus !== RULE_STATUS.DELETED && checkPermission('mpv_CV_RuleAdjustStock')
              "
              type="primary"
              :underline="false"
              @click="handleStockDetail(row as VoucherListItem)"
              >{{ row.storeOverCount ?? '-' }}</el-link
            >
            <span v-else>{{ row.storeOverCount ?? '-' }}</span>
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

        <!-- 操作栏-->
        <el-table-column label="操作" fixed="right" width="200" align="center">
          <template #default="{ row }">
            <div class="action-buttons">
              <el-button
                v-for="action in getActions(row as VoucherListItem)"
                :key="action.key"
                link
                :type="action.danger ? 'danger' : 'primary'"
                @click="action.handler(row as VoucherListItem)"
                >{{ action.label }}</el-button
              >
            </div>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页器-->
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
    </el-card>

    <!-- 新增券弹框-->
    <el-dialog
      v-model="createDialogVisible"
      title="新增券"
      width="480px"
      @close="createType = undefined"
    >
      <div class="create-coupon-dialog">
        <p class="create-coupon-tip">选择你要创建的卡券类型</p>
        <div class="create-coupon-list">
          <label
            v-for="item in CREATE_TYPES"
            :key="item.value"
            class="create-coupon-item"
            :class="{ 'is-checked': createType === item.value }"
          >
            <el-radio v-model="createType" :value="item.value" />
            <div class="create-coupon-item-content">
              <div class="create-coupon-item-name">{{ VOUCHER_TYPE_MAP[item.value] }}</div>
              <div class="create-coupon-item-desc">{{ item.desc }}</div>
            </div>
          </label>
        </div>
      </div>
      <template #footer>
        <el-button @click="createDialogVisible = false">取消</el-button>
        <el-button type="primary" :disabled="!createType" @click="handleCreateConfirm"
          >确认</el-button
        >
      </template>
    </el-dialog>

    <!-- 组织详情弹窗 -->
    <el-dialog v-model="orgDialogVisible" :title="orgDialogTitle" width="400px">
      <ul class="org-list">
        <li v-for="name in orgDialogNames" :key="name">{{ name }}</li>
      </ul>
    </el-dialog>

    <!-- 库存调整弹窗 -->
    <el-dialog v-model="stockDialogVisible" title="更新库存" width="440px" @close="resetStockForm">
      <el-form label-width="100px">
        <el-form-item label="券编码">{{ stockDialogRow?.ruleNo }}</el-form-item>
        <el-form-item label="券名称">{{ stockDialogRow?.name }}</el-form-item>
        <el-form-item label="总库存">{{ stockDialogRow?.storeCount ?? '-' }}</el-form-item>
        <el-form-item label="可用库存">{{ stockDialogRow?.storeOverCount ?? '-' }}</el-form-item>
        <el-form-item label="调整方式">
          <el-radio-group v-model="stockForm.adjustType">
            <el-radio v-if="!stockDialogRow?.isThirdVCode" :value="1">新增</el-radio>
            <el-radio :value="2">减少</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="数量">
          <el-input-number
            v-model="stockForm.quantity"
            :min="1"
            :max="stockQuantityMax"
            :step="1"
            controls-position="right"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="stockDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="stockSubmitting" @click="handleAdjustStock"
          >确认</el-button
        >
      </template>
    </el-dialog>

    <!-- 导入第三方券码弹框-->
    <el-dialog
      v-model="importDialogVisible"
      title="导入第三方券码"
      width="480px"
      :close-on-click-modal="false"
    >
      <p style="color: #606266; line-height: 1.8; margin-bottom: 16px">
        券码最大长度为50位，支持数字与字母。注：使用字母可能导致扫码设备识别率降低
      </p>
      <div style="display: flex; gap: 12px">
        <el-upload
          :auto-upload="false"
          :show-file-list="false"
          accept=".xlsx,.xls,.csv"
          :on-change="handleImportFileChange"
        >
          <el-button type="primary" :loading="importSubmitting">点击上传文件</el-button>
        </el-upload>
        <el-button @click="handleDownloadTemplate">下载模板</el-button>
      </div>
    </el-dialog>

    <!-- 券码导出弹框 -->
    <el-dialog
      v-model="exportDialogVisible"
      title="券码导出"
      width="440px"
      @close="resetExportForm"
    >
      <el-form label-width="100px">
        <el-form-item label="券模板名称">{{ exportDialogRow?.name }}</el-form-item>
        <el-form-item label="当前可用库存">{{
          exportDialogRow?.storeOverCount ?? '-'
        }}</el-form-item>
        <el-form-item label="需导出数量">
          <el-input-number
            v-model="exportForm.exportCount"
            :min="1"
            :max="exportCountMax"
            :step="1"
            :controls="false"
            placeholder="请输入导出数量"
            style="width: 100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="exportDialogVisible = false">取消</el-button>
        <el-button
          type="primary"
          :disabled="!exportCountValid"
          :loading="exportSubmitting"
          @click="handleExportSubmit"
          >确认导出</el-button
        >
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { ArrowUp, Filter, Plus } from '@element-plus/icons-vue';
  import type { UploadFile } from 'element-plus';
  import type { CardVoucherRuleOrgDTO, VoucherListItem } from '@/types/couponTemplate';
  import { createCouponCodeExport } from '@/apis/couponTemplate';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import { pickTenantQuery } from '@/utils/routeQuery';
  import { checkPermission } from '@/utils/permission';
  import {
    AUDIT_STATUS,
    AUDIT_STATUS_MAP,
    AUDIT_STATUS_OPTIONS,
    CREATE_NODE_TYPE_OPTIONS,
    CREATE_TYPES,
    RULE_STATUS,
    RULE_STATUS_MAP,
    RULE_STATUS_OPTIONS,
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
  } from './constants';
  import type { VoucherType } from './types';

  defineOptions({ name: 'CouponTemplateList' });

  definePage({
    name: 'CouponTemplateList',
    meta: { title: '券模板列表', permission: ['mpv_CV_RuleList'] },
  });

  const route = useRoute();
  const router = useRouter();

  // ── 查询状态──────────────────────────────────
  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<VoucherListItem[]>([]);
  const advanced = ref(false);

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
    isStock: false,
    createNodeType: undefined as number | undefined,
    // 创建主体/发放方/核销方的 nodeId（jd-project-selector 单选返回 number）
    createNodeID: 0 as number,
    orgSendNodeID: 0 as number,
    orgVerifyNodeID: 0 as number,
  });
  const createNodeSelectorRef = ref();
  const orgSendNodeSelectorRef = ref();
  const orgVerifyNodeSelectorRef = ref();
  const createNodeSelectorVisible = ref(false);
  const orgSendNodeSelectorVisible = ref(false);
  const orgVerifyNodeSelectorVisible = ref(false);

  type SelectorItem = { code?: number; id?: number };
  function pickSelectorId(payload?: unknown, fallback?: unknown): number {
    const list = Array.isArray(payload)
      ? payload
      : payload && typeof payload === 'object'
        ? [payload]
        : Array.isArray(fallback)
          ? fallback
          : fallback && typeof fallback === 'object'
            ? [fallback]
            : [];
    const first = list[0] as SelectorItem | undefined;
    const id = first?.code ?? first?.id ?? (typeof payload === 'number' ? payload : 0);
    return Number(id) || 0;
  }
  function handleCreateNodeConfirm(selectedList?: unknown) {
    const id = pickSelectorId(selectedList, createNodeSelectorRef.value?.confirmedItems);
    if (id) query.createNodeID = id;
    createNodeSelectorVisible.value = false;
  }
  function handleOrgSendNodeConfirm(selectedList?: unknown) {
    const id = pickSelectorId(selectedList, orgSendNodeSelectorRef.value?.confirmedItems);
    if (id) query.orgSendNodeID = id;
    orgSendNodeSelectorVisible.value = false;
  }
  function handleOrgVerifyNodeConfirm(selectedList?: unknown) {
    const id = pickSelectorId(selectedList, orgVerifyNodeSelectorRef.value?.confirmedItems);
    if (id) query.orgVerifyNodeID = id;
    orgVerifyNodeSelectorVisible.value = false;
  }

  async function fetchList() {
    loading.value = true;
    try {
      const res = await listVouchers({
        pageIndex: query.pageIndex,
        pageSize: query.pageSize,
        ruleNo: query.ruleNo || undefined,
        name: query.name || undefined,
        type: query.type,
        ruleStatus: query.ruleStatus,
        hasDraft: query.hasDraft,
        auditStatus: query.auditStatus,
        isThirdVCode: query.isThirdVCode,
        isDonation: query.isDonation,
        tprName: query.tprName || undefined,
        isStock: query.isStock || undefined,
        createNodeType: query.createNodeType,
        createNodeID: query.createNodeID || undefined,
        orgSendNodeID: query.orgSendNodeID || undefined,
        orgVerifyNodeID: query.orgVerifyNodeID || undefined,
        createTimeBegin: createTimeRange.value?.[0],
        createTimeEnd: createTimeRange.value?.[1],
        updateTimeBegin: updateTimeRange.value?.[0],
        updateTimeEnd: updateTimeRange.value?.[1],
      });
      tableData.value = res.list;
      total.value = res.total;
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券模板列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }

  function handleReset() {
    query.pageIndex = 1;
    query.pageSize = 20;
    query.ruleNo = '';
    query.name = '';
    query.type = undefined;
    query.ruleStatus = undefined;
    query.hasDraft = undefined;
    query.auditStatus = undefined;
    query.isThirdVCode = undefined;
    query.isDonation = undefined;
    query.tprName = '';
    query.isStock = false;
    query.createNodeType = undefined;
    query.createNodeID = 0;
    query.orgSendNodeID = 0;
    query.orgVerifyNodeID = 0;
    fetchList();
  }

  function handleStockToggle() {
    query.isStock = !query.isStock;
    query.pageIndex = 1;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  // ── 操作按钮逻辑 ──────────────────────────────
  interface RowAction {
    key: string;
    label: string;
    danger?: boolean;
    /** 该操作所需权限点；缺省=不校验*/
    permission?: string;
    handler: (row: VoucherListItem) => void;
  }

  function getActions(row: VoucherListItem): RowAction[] {
    const { ruleStatus, auditStatus, hasDraft, isThirdVCode, showCouponCodeExportButton } = row;
    const isDeleted = ruleStatus === RULE_STATUS.DELETED;
    const isActive = ruleStatus === RULE_STATUS.ACTIVE;
    const isPending = ruleStatus === RULE_STATUS.PENDING;
    const isManualStop = ruleStatus === RULE_STATUS.MANUAL_STOP;
    const isInReview = auditStatus === AUDIT_STATUS.IN_REVIEW;
    const isPendingSubmit = auditStatus === AUDIT_STATUS.PENDING_SUBMIT;
    const isRejected = auditStatus === AUDIT_STATUS.REJECTED;

    const actions: RowAction[] = [];

    // 查看（始终）
    actions.push({
      key: 'view',
      label: '查看',
      permission: 'mpv_CV_RuleView',
      handler: handleView,
    });

    // 编辑
    if (!isDeleted && !isInReview) {
      actions.push({
        key: 'edit',
        label: '编辑',
        permission: 'mpv_CV_RuleEdit',
        handler: handleEdit,
      });
    }

    // 停用
    if (isActive) {
      actions.push({
        key: 'disable',
        label: '停用',
        permission: 'mpv_CV_RuleDisable',
        handler: handleDisable,
      });
    }

    // 启用
    if (isManualStop && !isInReview) {
      actions.push({
        key: 'enable',
        label: '启用',
        permission: 'mpv_CV_RuleEnable',
        handler: handleEnable,
      });
    }

    // 复制
    if (
      ([RULE_STATUS.ACTIVE, RULE_STATUS.MANUAL_STOP, RULE_STATUS.EXPIRE_STOP] as number[]).includes(
        ruleStatus
      )
    ) {
      actions.push({
        key: 'copy',
        label: '复制',
        permission: 'mpv_CV_RuleCopy',
        handler: handleCopy,
      });
    }

    // 券码导出
    if (showCouponCodeExportButton) {
      actions.push({
        key: 'exportCode',
        label: '券码导出',
        permission: 'mpv_CV_RuleVCodeExport',
        handler: handleExportCode,
      });
    }

    // 导入第三方券码
    if (isThirdVCode && !isDeleted) {
      actions.push({
        key: 'importThird',
        label: '导入第三方券码',
        permission: 'mpv_CV_RuleImportThirdVCode',
        handler: handleImportThird,
      });
    }

    // 提交审核：非删除 && (待提交审核 | 审核驳回)
    if (!isDeleted && (isPendingSubmit || isRejected)) {
      actions.push({
        key: 'submitAudit',
        label: '提交审核',
        permission: 'mpv_CV_RuleSubmitAudit',
        handler: handleSubmitAudit,
      });
    }

    // 撤销审核：非删除 && 审核中
    if (!isDeleted && isInReview) {
      actions.push({
        key: 'revokeAudit',
        label: '撤销审核',
        permission: 'mpv_CV_RuleRevokeAudit',
        handler: handleRevokeAudit,
      });
    }

    // 审核驳回：非删除 && 审核中
    if (!isDeleted && isInReview) {
      actions.push({
        key: 'rejectAudit',
        label: '审核驳回',
        permission: 'mpv_CV_RuleRejectAudit',
        handler: handleRejectAudit,
      });
    }

    // 审核通过：非删除 && 审核中
    if (!isDeleted && isInReview) {
      actions.push({
        key: 'approveAudit',
        label: '审核通过',
        permission: 'mpv_CV_RuleApproveAudit',
        handler: handleApproveAudit,
      });
    }

    // 删除草稿：非删除 && (待提交审核 | 审核驳回) && 有草稿
    if (!isDeleted && (isPendingSubmit || isRejected) && hasDraft) {
      actions.push({
        key: 'deleteDraft',
        label: '删除草稿',
        danger: true,
        permission: 'mpv_CV_RuleDeleteDraft',
        handler: handleDeleteDraft,
      });
    }

    // 删除券模板（待激活&& 非审核中）
    if (isPending && !isInReview) {
      actions.push({
        key: 'deleteTemplate',
        label: '删除券模板',
        danger: true,
        permission: 'mpv_CV_RuleDelete',
        handler: handleDeleteTemplate,
      });
    }

    return actions.filter(a => !a.permission || checkPermission(a.permission));
  }

  function handleView(row: VoucherListItem) {
    router.push({
      name: 'VoucherDetail',
      query: { ...pickTenantQuery(route.query), ruleNo: row.ruleNo, type: row.type },
    });
  }

  function handleEdit(row: VoucherListItem) {
    router.push({
      name: 'VoucherModify',
      query: { ...pickTenantQuery(route.query), ruleNo: row.ruleNo, type: row.type },
    });
  }

  function handleDisable(row: VoucherListItem) {
    ElMessageBox.confirm(`确认停用券模板「${row.name}」？`, '停用确认', { type: 'warning' })
      .then(async () => {
        await disableVoucher(row.ruleNo);
        ElMessage.success('停用成功');
        fetchList();
      })
      .catch(() => {});
  }

  function handleEnable(row: VoucherListItem) {
    enableVoucher(row.ruleNo)
      .then(() => {
        ElMessage.success('启用成功');
        fetchList();
      })
      .catch(() => {});
  }

  function handleCopy(row: VoucherListItem) {
    copyVoucher(row.ruleNo)
      .then(() => {
        ElMessage.success('复制成功');
        fetchList();
      })
      .catch(() => {});
  }

  function handleExportCode(row: VoucherListItem) {
    exportDialogRow.value = row;
    exportForm.exportCount = null;
    exportDialogVisible.value = true;
  }

  // ── 券码导出弹窗 ──────────────────────────────
  const exportDialogVisible = ref(false);
  const exportDialogRow = ref<VoucherListItem | null>(null);
  const exportSubmitting = ref(false);
  const exportForm = reactive({ exportCount: null as number | null });
  const exportCountMax = computed(() => {
    const over = exportDialogRow.value?.storeOverCount;
    // 单次导出上限 100 万，且不超过可用库存
    return typeof over === 'number' && over > 0 ? Math.min(over, 1_000_000) : 1_000_000;
  });
  const exportCountValid = computed(() => {
    const n = exportForm.exportCount;
    return n != null && n >= 1 && n <= exportCountMax.value;
  });

  function resetExportForm() {
    exportForm.exportCount = null;
  }

  async function handleExportSubmit() {
    const row = exportDialogRow.value;
    if (!row || !exportCountValid.value) return;
    exportSubmitting.value = true;
    try {
      await createCouponCodeExport({ ruleID: row.id ?? 0, exportCount: exportForm.exportCount! });
      ElMessage.success('导出任务已提交');
      exportDialogVisible.value = false;
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '创建券码导出任务失败');
    } finally {
      exportSubmitting.value = false;
    }
  }

  function handleRevokeAudit(row: VoucherListItem) {
    ElMessageBox.confirm(`确认撤销「${row.name}」的审核？`, '撤销审核', { type: 'warning' })
      .then(async () => {
        try {
          await revokeAudit(row.ruleNo);
          ElMessage.success('撤销审核成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '撤销审核失败');
        }
      })
      .catch(() => {});
  }

  function handleSubmitAudit(row: VoucherListItem) {
    ElMessageBox.confirm(`确认提交「${row.name}」的审核？`, '提交审核', { type: 'warning' })
      .then(async () => {
        try {
          await submitAudit(row.ruleNo);
          ElMessage.success('提交审核成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '提交审核失败');
        }
      })
      .catch(() => {});
  }

  function handleRejectAudit(row: VoucherListItem) {
    ElMessageBox.confirm(`确认驳回「${row.name}」的审核？`, '审核驳回', { type: 'warning' })
      .then(async () => {
        try {
          await rejectAudit(row.ruleNo);
          ElMessage.success('审核驳回成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '审核驳回失败');
        }
      })
      .catch(() => {});
  }

  function handleApproveAudit(row: VoucherListItem) {
    ElMessageBox.confirm(`确认通过「${row.name}」的审核？`, '审核通过', { type: 'warning' })
      .then(async () => {
        try {
          await approveAudit(row.ruleNo);
          ElMessage.success('审核通过成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '审核通过失败');
        }
      })
      .catch(() => {});
  }

  function handleDeleteTemplate(row: VoucherListItem) {
    ElMessageBox.confirm(`确认删除券模板「${row.name}」？此操作不可恢复。`, '删除确认', {
      type: 'error',
    })
      .then(async () => {
        try {
          await deleteVoucher(row.ruleNo);
          ElMessage.success('删除成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '删除失败');
        }
      })
      .catch(() => {});
  }

  function handleDeleteDraft(row: VoucherListItem) {
    ElMessageBox.confirm(`确认删除「${row.name}」的草稿？`, '删除草稿', { type: 'warning' })
      .then(async () => {
        try {
          await deleteDraft(row.ruleNo);
          ElMessage.success('删除草稿成功');
          fetchList();
        } catch (e: unknown) {
          ElMessage.error(e instanceof Error ? e.message : '删除草稿失败');
        }
      })
      .catch(() => {});
  }

  function handleStockDetail(row: VoucherListItem) {
    stockDialogRow.value = row;
    stockForm.adjustType = row.isThirdVCode ? 2 : 1;
    stockForm.quantity = 1;
    stockDialogVisible.value = true;
  }

  // ── 库存调整弹窗 ──────────────────────────────
  const stockDialogVisible = ref(false);
  const stockDialogRow = ref<VoucherListItem | null>(null);
  const stockSubmitting = ref(false);
  const stockForm = reactive({ adjustType: 1 as 1 | 2, quantity: 1 });
  const stockQuantityMax = computed(() => {
    if (stockForm.adjustType !== 2) return undefined;
    const over = stockDialogRow.value?.storeOverCount;
    if (typeof over === 'number' && over > 0) return over;
    return undefined;
  });

  function resetStockForm() {
    stockForm.adjustType = stockDialogRow.value?.isThirdVCode ? 2 : 1;
    stockForm.quantity = 1;
  }

  async function handleAdjustStock() {
    if (!stockDialogRow.value) return;
    const row = stockDialogRow.value;
    if (stockForm.quantity < 1) {
      ElMessage.warning('数量须为正整数');
      return;
    }
    if (
      typeof row.storeOverCount === 'number' &&
      stockForm.adjustType === 2 &&
      stockForm.quantity > row.storeOverCount
    ) {
      ElMessage.warning('减少数量不能超过可用库存');
      return;
    }
    stockSubmitting.value = true;
    try {
      if (row.isThirdVCode) {
        await lessenThirdVCodeStoreCount({
          ruleNo: row.ruleNo,
          count: stockForm.quantity,
        });
      } else {
        await adjustStock({
          ruleNo: row.ruleNo,
          quantity: stockForm.quantity,
          adjustType: stockForm.adjustType,
        });
      }
      ElMessage.success('库存调整成功');
      stockDialogVisible.value = false;
      fetchList();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '库存调整失败');
    } finally {
      stockSubmitting.value = false;
    }
  }

  // ── 导入第三方券码──────────────────────────────
  const importDialogVisible = ref(false);
  const importDialogRow = ref<VoucherListItem | null>(null);
  const importSubmitting = ref(false);

  function handleImportThird(row: VoucherListItem) {
    importDialogRow.value = row;
    importDialogVisible.value = true;
  }

  async function handleImportFileChange(uploadFile: UploadFile) {
    const row = importDialogRow.value;
    if (!row || !uploadFile.raw) return;
    importSubmitting.value = true;
    try {
      await importThirdVCode(row.id ?? 0, row.ruleNo, uploadFile.raw);
      ElMessage.success('导入成功');
      importDialogVisible.value = false;
      fetchList();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '导入失败');
    } finally {
      importSubmitting.value = false;
    }
  }

  function handleDownloadTemplate() {
    const link = document.createElement('a');
    link.href = envconfig.local + 'example.xlsx';
    link.download = 'example.xlsx';
    link.click();
  }

  // ── 优惠内容展示 ──────────────────────────────
  function getBenefitText(row: VoucherListItem): string {
    switch (row.type) {
      case 1: // 代金券
        return row.reduceMoney != null ? `减${row.reduceMoney}元` : '-';
      case 2: // 折扣券
        return row.discountAmount != null ? `${row.discountAmount}折` : '-';
      case 3: // 兑换券
        return row.exchangeInfo || '-';
      case 4: // 优惠券
        return row.youHuiInfo || '-';
      case 5: // 停车券
        if (row.insteadMoney != null && row.insteadMoney > 0) return `抵${row.insteadMoney}元`;
        if (row.insteadTime != null && row.insteadTime > 0) return `抵${row.insteadTime}分钟`;
        return '-';
      case 7: // 入场券
        return row.exchangeInfo || '-';
      default:
        return '-';
    }
  }

  // ── 组织详情弹窗 ──────────────────────────────
  const orgDialogVisible = ref(false);
  const orgDialogTitle = ref('');
  const orgDialogNames = ref<string[]>([]);

  // function showOrgDetail(type: string, names: string[]) {
  //   orgDialogTitle.value = `券可${type}详情`;
  //   orgDialogNames.value = names;
  //   orgDialogVisible.value = true;
  // }

  // ── 新增券弹框────────────────────────────────
  const createDialogVisible = ref(false);
  const createType = ref<number | undefined>(undefined);

  function handleCreateConfirm() {
    if (!createType.value) return;
    createDialogVisible.value = false;
    router.push({
      name: 'VoucherCreate',
      query: { ...pickTenantQuery(route.query), type: createType.value },
    });
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .coupon-template-list {
    padding: 16px;

    .action-bar {
      margin-bottom: 16px;
    }

    .action-buttons {
      display: flex;
      flex-wrap: wrap;
      justify-content: center;
      gap: 0 4px;
    }

    .search-panel {
      margin-bottom: 0;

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

    .table-card {
      margin-top: 12px;
    }

    .table-total {
      padding: 0 0 12px;
      font-size: 14px;
      color: var(--el-text-color-secondary);

      .total-num {
        font-weight: 600;
        color: var(--el-text-color-primary);
      }
    }

    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }
  }

  .org-list {
    margin: 0;
    padding-left: 20px;

    li {
      line-height: 2;
    }
  }

  :deep(.text-danger) {
    color: var(--el-color-danger);
  }

  .create-coupon-dialog {
    padding: 4px 0;

    .create-coupon-tip {
      margin: 0 0 16px;
      font-size: 14px;
      font-weight: 500;
      color: var(--el-text-color-primary);
    }

    .create-coupon-list {
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .create-coupon-item {
      display: flex;
      align-items: flex-start;
      gap: 10px;
      padding: 12px 14px;
      border: 1px solid var(--el-border-color);
      border-radius: 6px;
      cursor: pointer;
      transition: border-color 0.2s;

      &:hover {
        border-color: var(--el-color-primary-light-5);
      }

      &.is-checked {
        border-color: var(--el-color-primary);
        background-color: var(--el-color-primary-light-9);
      }

      .create-coupon-item-content {
        flex: 1;

        .create-coupon-item-name {
          font-size: 14px;
          font-weight: 600;
          color: var(--el-text-color-primary);
          line-height: 1.4;
        }

        .create-coupon-item-desc {
          margin-top: 4px;
          font-size: 12px;
          color: var(--el-text-color-secondary);
          line-height: 1.5;
        }
      }
    }
  }
</style>
