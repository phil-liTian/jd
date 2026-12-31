<template>
  <div class="coupon-verify-page">
    <!-- 券码校验区（UE 顶部操作，独立于列表接口）-->
    <el-card class="check-card" shadow="never">
      <div class="check-row">
        <span class="check-label">券码校验</span>
        <el-input
          v-model="checkCode"
          class="check-input"
          placeholder="请输入券码"
          clearable
          @keyup.enter="handleCheck"
        />
        <el-button type="primary" :loading="checking" @click="handleCheck">校验</el-button>
        <span class="check-tip">示例可用券码: 123</span>
        <el-tag
          v-if="checkResult"
          :type="checkResult.valid ? 'success' : 'danger'"
          class="check-res"
        >
          {{ checkResult.message }}
        </el-tag>
      </div>

      <div v-if="checkDetail" class="check-detail">
        <el-descriptions title="券信息" :column="2" border>
          <el-descriptions-item label="券模板编号">{{
            checkDetail.ruleNo || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="券码来源">{{
            checkDetail.codeSource || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="三方名">{{
            checkDetail.tprName || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="券类型">{{
            checkDetail.typeName || VOUCHER_TYPE_MAP[checkDetail.type] || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="券名称">{{ checkDetail.name || '-' }}</el-descriptions-item>
          <el-descriptions-item label="券码">{{ checkDetail.VCode || '-' }}</el-descriptions-item>
          <el-descriptions-item label="券状态">{{
            COUPON_STATE_MAP[checkDetail.state]?.label ?? '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="券说明信息" :span="2">{{
            checkDetail.desc || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="券码有效期" :span="2">
            {{ checkDetail.enableTime || '-' }} 藏{{ checkDetail.overdueTime || '-' }}
          </el-descriptions-item>
          <el-descriptions-item label="可用时段" :span="2">{{
            checkDetail.usePartTime || '-'
          }}</el-descriptions-item>
        </el-descriptions>

        <el-descriptions title="用户信息" :column="3" border>
          <el-descriptions-item label="用户昵称">{{
            checkDetail.nickName || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="用户手机号">{{
            checkDetail.mobile || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="UID">{{ checkDetail.userID || '-' }}</el-descriptions-item>
        </el-descriptions>

        <el-descriptions title="核销信息" :column="2" border>
          <el-descriptions-item label="券使用状态">{{
            USE_STATE_MAP[checkDetail.useState]?.label ?? '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="同模板用户剩余可用张数">
            {{ checkDetail.availableCount }} 藏
          </el-descriptions-item>
          <el-descriptions-item label="核销数量">
            <el-input-number
              v-model="writeOffCount"
              :min="1"
              :max="maxWriteOffCount"
              :disabled="maxWriteOffCount < 1"
            />
          </el-descriptions-item>
          <el-descriptions-item label="券核销主体">
            <el-select
              v-model="writeOffNodeId"
              placeholder="请选择核销主体"
              class="filter-org-picker"
            >
              <el-option
                v-for="node in checkDetail.nodeList"
                :key="node.nodeId"
                :label="node.nodeName"
                :value="node.nodeId"
              />
            </el-select>
          </el-descriptions-item>
          <el-descriptions-item label="券核销方类型">{{
            CREATE_NODE_TYPE_MAP[writeOffNodeType] ?? '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="核销业务">{{
            checkDetail.useSourceName || '-'
          }}</el-descriptions-item>
          <el-descriptions-item label="核销人账号">{{
            checkDetail.operatorAccount || '-'
          }}</el-descriptions-item>
        </el-descriptions>

        <div class="check-actions">
          <el-button
            v-if="checkPermission('mpv_CV_CardVoucherVerification')"
            type="primary"
            :loading="writeOffLoading"
            @click="handleWriteOff"
            >核销</el-button
          >
        </div>
      </div>
    </el-card>

    <el-card class="record-card" shadow="never">
      <div class="search-panel">
        <div class="search-panel-header">
          <span class="search-panel-title">
            <el-icon><Filter /></el-icon>筛选条件
          </span>
          <div class="search-panel-header-actions">
            <el-button link type="primary" @click="advanced = !advanced">
              {{ advanced ? '收起高级筛选' : '展开高级筛选' }}
              <el-icon class="el-icon--right">
                <ArrowDown v-if="!advanced" /><ArrowUp v-else />
              </el-icon>
            </el-button>
          </div>
        </div>

        <el-form class="search-bar" :model="query" label-width="110px" inline>
          <template v-if="!advanced">
            <el-form-item label="券模板编号">
              <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
            </el-form-item>
            <el-form-item label="券名称">
              <el-input v-model="query.name" placeholder="请输入券名称" clearable />
            </el-form-item>
            <el-form-item label="券码">
              <el-input v-model="query.vcode" placeholder="请输入券码" clearable />
            </el-form-item>
            <el-form-item label="用户昵称">
              <el-input v-model="query.nickName" placeholder="请输入用户昵称" clearable />
            </el-form-item>
            <el-form-item label="手机号">
              <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
            </el-form-item>
            <el-form-item label="UID">
              <el-input v-model="query.userIDInput" placeholder="请输入UID" clearable />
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
            <el-form-item label="券状态">
              <el-select v-model="query.state" placeholder="全部" clearable class="filter-select">
                <el-option
                  v-for="opt in COUPON_STATE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券使用状态">
              <el-select
                v-model="query.useState"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in USE_STATE_OPTIONS"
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
                <el-option
                  v-for="opt in CODE_SOURCE_OPTIONS"
                  :key="String(opt.value)"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券模板创建方">
              <jd-project-selector
                v-model="query.createNodeId"
                v-model:visible="createNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择创建方"
                @cancel="createNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券核销方">
              <jd-project-selector
                v-model="query.useNodeId"
                v-model:visible="useNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择核销方"
                @cancel="useNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="核销业务">
              <el-select
                v-model="query.useChannelID1"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in VERIFY_BIZ_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="核销时间" class="date-range-item">
              <el-date-picker
                v-model="operatorTimeRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                class="date-range"
              />
            </el-form-item>
            <el-form-item label="核销人账号">
              <el-input v-model="query.operatorName" placeholder="请输入核销人账号" clearable />
            </el-form-item>
          </template>

          <template v-else>
            <div class="filter-section">
              <div class="filter-section-title">券基础信息</div>
              <el-form-item label="券模板编号">
                <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
              </el-form-item>
              <el-form-item label="券码来源">
                <el-select
                  v-model="query.isThirdVCode"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in CODE_SOURCE_OPTIONS"
                    :key="String(opt.value)"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券模板创建方">
                <jd-project-selector
                  v-model="query.createNodeId"
                  v-model:visible="createNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择创建方"
                  @cancel="createNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="三方名">
                <el-input v-model="query.thirdPartyName" placeholder="请输入三方名" clearable />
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
              <el-form-item label="券名称">
                <el-input v-model="query.name" placeholder="请输入券名称" clearable />
              </el-form-item>
              <el-form-item label="券码">
                <el-input v-model="query.vcode" placeholder="请输入券码" clearable />
              </el-form-item>
              <el-form-item label="券状态">
                <el-select v-model="query.state" placeholder="全部" clearable class="filter-select">
                  <el-option
                    v-for="opt in COUPON_STATE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券码生效时间" class="date-range-item">
                <el-date-picker
                  v-model="enableTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="券码失效时间" class="date-range-item">
                <el-date-picker
                  v-model="overdueTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">归属用户信息</div>
              <el-form-item label="用户昵称">
                <el-input v-model="query.nickName" placeholder="请输入用户昵称" clearable />
              </el-form-item>
              <el-form-item label="手机号">
                <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
              </el-form-item>
              <el-form-item label="UID">
                <el-input v-model="query.userIDInput" placeholder="请输入UID" clearable />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">核销信息</div>
              <el-form-item label="券使用状态">
                <el-select
                  v-model="query.useState"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in USE_STATE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券核销方类型">
                <el-select
                  v-model="query.useNodeType"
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
              <el-form-item label="券核销方">
                <jd-project-selector
                  v-model="query.useNodeId"
                  v-model:visible="useNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择核销方"
                  @cancel="useNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="核销业务">
                <el-select
                  v-model="query.useChannelID1"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in VERIFY_BIZ_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="核销时间" class="date-range-item">
                <el-date-picker
                  v-model="operatorTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="核销人账号">
                <el-input v-model="query.operatorName" placeholder="请输入核销人账号" clearable />
              </el-form-item>
            </div>
          </template>

          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
          </div>
        </el-form>
      </div>

      <!-- <div class="table-summary">
        藏<span class="table-summary-total">{{ total }}</span> 条核销记录
      </div> -->

      <!-- 操作按钮区-->
      <el-divider />
      <div class="action-bar">
        <el-button
          v-if="checkPermission('mpv_CV_CardVoucherVerificationRecordExport')"
          type="primary"
          @click="handleExport"
        >
          <el-icon class="el-icon--left"><Download /></el-icon>
          导出当前结果
        </el-button>
      </div>

      <el-table
        v-loading="loading"
        :data="tableData"
        border
        stripe
        :header-cell-style="getHeaderCellStyle"
      >
        <el-table-column label="券基础信息" align="center">
          <el-table-column
            prop="ruleNo"
            label="券模板编号"
            width="200"
            fixed="left"
            show-overflow-tooltip
          />
          <el-table-column label="券码来源" width="90" align="center">
            <template #default="{ row }">
              {{ row.isThirdVCode ? '三方券' : '内部券' }}
            </template>
          </el-table-column>
          <el-table-column label="券模板创建方" width="140" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.createNodeName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="三方名" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券类型" width="90" align="center">
            <template #default="{ row }">
              {{ VOUCHER_TYPE_MAP[row.type] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="name" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column prop="vcode" label="券码" width="180" show-overflow-tooltip />
          <el-table-column label="券状态" width="90" align="center">
            <template #default="{ row }">
              <el-tag :type="COUPON_STATE_MAP[row.state]?.type || undefined">
                {{ COUPON_STATE_MAP[row.state]?.label ?? '-' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="券码有效期" min-width="200" align="center">
            <template #default="{ row }">
              <span v-if="row.enableTime || row.overdueTime">
                {{ row.enableTime || '-' }} 藏{{ row.overdueTime || '-' }}
              </span>
              <span v-else>-</span>
            </template>
          </el-table-column>
        </el-table-column>

        <el-table-column label="归属用户信息" align="center">
          <el-table-column label="用户昵称" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.nickName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="手机号" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.mobile || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="UID" width="110" align="right">
            <template #default="{ row }">
              {{ row.userID || '-' }}
            </template>
          </el-table-column>
        </el-table-column>

        <el-table-column label="核销信息" align="center">
          <el-table-column label="券使用状态" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="USE_STATE_MAP[row.useState]?.type || undefined">
                {{ USE_STATE_MAP[row.useState]?.label ?? '-' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="券核销方类型" width="120" align="center">
            <template #default="{ row }">
              {{ CREATE_NODE_TYPE_MAP[row.useNodeType] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券核销主体" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useNodeName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatVerifyBiz(row as CouponVerifyListItem) }}
            </template>
          </el-table-column>
          <el-table-column label="核销时间" width="170" align="center">
            <template #default="{ row }">
              {{ row.operatorTime || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销人账号" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.operatorName || '-' }}
            </template>
          </el-table-column>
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
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import { ArrowDown, ArrowUp, Download, Filter } from '@element-plus/icons-vue';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import { checkPermission } from '@/utils/permission';
  import type {
    CouponVerifyCheckResult,
    CouponVerifyPrecheckDetail,
    CouponVerifyListItem,
    CouponVerifyListParams,
  } from './types';
  import {
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
    COUPON_STATE_MAP,
    COUPON_STATE_OPTIONS,
    USE_STATE_MAP,
    USE_STATE_OPTIONS,
    CODE_SOURCE_OPTIONS,
    CREATE_NODE_TYPE_MAP,
    CREATE_NODE_TYPE_OPTIONS,
    VERIFY_BIZ_OPTIONS,
    VERIFY_BIZ_MAP,
    GROUP_HEADER_COLORS,
    SUB_HEADER_STYLE,
  } from './constants';

  defineOptions({ name: 'CouponVerifyList' });

  definePage({
    name: 'CouponVerifyList',
    meta: { title: '券核销列表', permission: ['mpv_CV_CardVoucherVerificationPage'] },
  });

  const checkCode = ref('');
  const checking = ref(false);
  const checkResult = ref<CouponVerifyCheckResult | null>(null);
  const checkDetail = ref<CouponVerifyPrecheckDetail | null>(null);
  const writeOffNodeId = ref(0);
  const writeOffCount = ref(1);
  const writeOffLoading = ref(false);

  const writeOffNode = computed(
    () => checkDetail.value?.nodeList.find(item => item.nodeId === writeOffNodeId.value) ?? null
  );
  const writeOffNodeType = computed(() => writeOffNode.value?.nodeType ?? 0);
  const maxWriteOffCount = computed(() => {
    if (!checkDetail.value) return 1;
    const available = checkDetail.value.availableCount || 0;
    const related = checkDetail.value.relatedVCodes?.length || 1;
    return Math.max(1, Math.min(200, available || related, related));
  });

  async function handleCheck() {
    if (!checkCode.value) {
      ElMessage.warning('请输入券码');
      return;
    }
    checking.value = true;
    try {
      const result = await checkCouponCodeV2(checkCode.value);
      checkResult.value = { valid: result.valid, message: result.message };
      checkDetail.value = result.valid ? (result.detail ?? null) : null;
      if (checkDetail.value?.nodeList?.length) {
        writeOffNodeId.value = checkDetail.value.nodeList[0]!.nodeId;
      } else {
        writeOffNodeId.value = 0;
      }
      writeOffCount.value = 1;
    } catch {
      ElMessage.error('券码校验失败');
    } finally {
      checking.value = false;
    }
  }

  async function handleWriteOff() {
    if (!checkDetail.value) {
      ElMessage.warning('请先完成券码校验');
      return;
    }
    if (!writeOffNode.value) {
      ElMessage.warning('请选择核销主体');
      return;
    }
    if (writeOffCount.value < 1 || writeOffCount.value > maxWriteOffCount.value) {
      ElMessage.warning('核销数量不合法');
      return;
    }
    const sourceVCodes =
      checkDetail.value.relatedVCodes?.length > 0
        ? checkDetail.value.relatedVCodes
        : [checkDetail.value.VCode];
    const vCodeList = sourceVCodes.slice(0, writeOffCount.value);
    writeOffLoading.value = true;
    try {
      await writeOffCouponV2({
        NodeID: writeOffNode.value.nodeId,
        NodeType: writeOffNode.value.nodeType,
        NodeName: writeOffNode.value.nodeName,
        VCodeList: vCodeList,
      });
      ElMessage.success('核销成功');
      checkCode.value = '';
      checkResult.value = null;
      checkDetail.value = null;
      writeOffNodeId.value = 0;
      writeOffCount.value = 1;
      await fetchList();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '核销失败');
    } finally {
      writeOffLoading.value = false;
    }
  }

  const loading = ref(false);
  const total = ref(0);
  const advanced = ref(false);
  const tableData = ref<CouponVerifyListItem[]>([]);

  const enableTimeRange = ref<[string, string] | null>(null);
  const overdueTimeRange = ref<[string, string] | null>(null);
  const operatorTimeRange = ref<[string, string] | null>(null);

  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    ruleNo: '',
    name: '',
    vcode: '',
    nickName: '',
    mobile: '',
    userIDInput: '',
    type: undefined as number | undefined,
    state: undefined as number | undefined,
    useState: undefined as number | undefined,
    isThirdVCode: undefined as boolean | undefined,
    createNodeId: 0 as number,
    useNodeId: 0 as number,
    useNodeType: undefined as number | undefined,
    thirdPartyName: '',
    useChannelID1: '',
    operatorName: '',
  });
  const createNodeSelectorVisible = ref(false);
  const useNodeSelectorVisible = ref(false);

  function formatVerifyBiz(row: CouponVerifyListItem): string {
    if (row.useSource) return VERIFY_BIZ_MAP[row.useSource] ?? String(row.useSource);
    if (row.useChannels?.length) return row.useChannels.join('、');
    return '-';
  }

  function getHeaderCellStyle({ column }: { column: { label?: string } }) {
    const groupStyle = column.label ? GROUP_HEADER_COLORS[column.label] : undefined;
    if (groupStyle) {
      return {
        background: groupStyle.background,
        color: groupStyle.color,
        textAlign: 'center' as const,
        fontWeight: 600,
        whiteSpace: 'nowrap' as const,
      };
    }
    return {
      background: SUB_HEADER_STYLE.background,
      color: SUB_HEADER_STYLE.color,
      whiteSpace: 'nowrap' as const,
    };
  }

  function buildParams(): CouponVerifyListParams {
    return {
      pageIndex: query.pageIndex,
      pageSize: query.pageSize,
      ruleNo: query.ruleNo || undefined,
      name: query.name || undefined,
      vcode: query.vcode || undefined,
      nickName: query.nickName || undefined,
      mobile: query.mobile || undefined,
      userID: query.userIDInput ? Number(query.userIDInput) : undefined,
      type: query.type,
      state: query.state,
      useState: query.useState,
      isThirdVCode: query.isThirdVCode,
      createNodeId: query.createNodeId || undefined,
      useNodeId: query.useNodeId || undefined,
      useNodeType: query.useNodeType,
      thirdPartyName: query.thirdPartyName || undefined,
      useChannelID1: query.useChannelID1 || undefined,
      operatorName: query.operatorName || undefined,
      enableTimeBegin: enableTimeRange.value?.[0],
      enableTimeEnd: enableTimeRange.value?.[1],
      overdueTimeBegin: overdueTimeRange.value?.[0],
      overdueTimeEnd: overdueTimeRange.value?.[1],
      operatorTimeBegin: operatorTimeRange.value?.[0],
      operatorTimeEnd: operatorTimeRange.value?.[1],
    };
  }

  async function fetchList() {
    loading.value = true;
    try {
      const res = await listCouponVerifies(buildParams());
      tableData.value = res.list;
      total.value = res.total;
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券核销记录失败');
    } finally {
      loading.value = false;
    }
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
      vcode: '',
      nickName: '',
      mobile: '',
      userIDInput: '',
      type: undefined,
      state: undefined,
      useState: undefined,
      isThirdVCode: undefined,
      createNodeId: 0,
      useNodeId: 0,
      useNodeType: undefined,
      thirdPartyName: '',
      useChannelID1: '',
      operatorName: '',
    });
    enableTimeRange.value = null;
    overdueTimeRange.value = null;
    operatorTimeRange.value = null;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  async function handleExport() {
    try {
      await exportCouponVerifies(buildParams());
      ElMessage.success('导出任务已提交');
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '导出失败');
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .action-bar {
    margin-bottom: 16px;
  }
  .coupon-verify-page {
    padding: 16px;

    .check-card {
      margin-bottom: 16px;

      .check-row {
        display: flex;
        align-items: center;
        gap: 12px;

        .check-label {
          font-weight: 600;
        }

        .check-input {
          width: 320px;
        }

        .check-tip {
          color: #909399;
          font-size: 12px;
        }
      }

      .check-detail {
        margin-top: 16px;
        display: flex;
        flex-direction: column;
        gap: 12px;
      }

      .check-actions {
        display: flex;
        justify-content: flex-end;
      }
    }

    .record-card {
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

          .search-panel-header-actions {
            display: inline-flex;
            align-items: center;
            gap: 8px;
          }
        }

        .filter-section {
          width: 100%;
          margin-bottom: 12px;
          padding: 12px 12px 4px;
          border: 1px solid var(--el-border-color-lighter);
          border-radius: 8px;
          background: var(--el-fill-color-blank);

          .filter-section-title {
            width: 100%;
            margin-bottom: 12px;
            font-size: 13px;
            font-weight: 600;
            color: var(--el-text-color-primary);
          }
        }

        .search-bar {
          --filter-label-width: 110px;
          --filter-ctrl-width: 180px;
          --filter-item-gap: 32px;
          --filter-item-width: calc(var(--filter-label-width) + var(--filter-ctrl-width));

          :deep(.el-form-item) {
            margin-right: var(--filter-item-gap);
            vertical-align: top;
          }

          :deep(.el-input),
          .filter-select,
          .filter-org-picker {
            width: var(--filter-ctrl-width);
          }

          .date-range-item {
            width: calc(var(--filter-item-width) * 2 + var(--filter-item-gap));

            :deep(.el-form-item__content) {
              width: calc(
                var(--filter-ctrl-width) + var(--filter-item-gap) + var(--filter-item-width)
              );
            }

            .date-range {
              width: 100%;
            }
          }

          .search-actions {
            width: 100%;
            padding-left: var(--filter-label-width);
            margin-top: 4px;
            display: flex;
            align-items: center;
            gap: 8px;
          }
        }
      }

      .table-summary {
        margin: 12px 0;
        font-size: 13px;
        color: var(--el-text-color-secondary);

        .table-summary-total {
          margin: 0 4px;
          font-weight: 600;
          color: var(--el-text-color-primary);
        }
      }

      :deep(.el-table) {
        .el-table__header th.el-table__cell .cell {
          white-space: nowrap;
          word-break: keep-all;
        }
      }

      .table-pagination {
        display: flex;
        justify-content: flex-end;
        margin-top: 16px;
      }
    }
  }
</style>
