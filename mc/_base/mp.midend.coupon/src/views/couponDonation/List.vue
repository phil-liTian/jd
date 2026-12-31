<template>
  <div class="coupon-donation-list">
    <el-card shadow="never">
      <h3>券转赠记录</h3>
      <el-divider />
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
              <el-input v-model="query.cvrNo" placeholder="请输入券模板编号" clearable />
            </el-form-item>
            <el-form-item label="券名称">
              <el-input v-model="query.cviName" placeholder="请输入券名称" clearable />
            </el-form-item>
            <el-form-item label="券码">
              <el-input v-model="query.vCode" placeholder="请输入券码" clearable />
            </el-form-item>
            <el-form-item label="赠与人手机号">
              <el-input v-model="query.bestowMobile" placeholder="请输入赠与人手机号" clearable />
            </el-form-item>
            <el-form-item label="受赠人手机号">
              <el-input v-model="query.acceptMobile" placeholder="请输入受赠人手机号" clearable />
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
            <el-form-item label="转赠状态">
              <el-select
                v-model="query.donationState"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in DONATION_STATE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="发放方">
              <el-input v-model="query.sendNodeName" placeholder="请输入发放方" clearable />
            </el-form-item>
            <el-form-item label="券发放方类型">
              <el-select
                v-model="query.sendNodeType"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in SEND_NODE_TYPE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="发放业务">
              <el-input v-model="query.sendBusiness" placeholder="请输入发放业务" clearable />
            </el-form-item>
            <el-form-item label="发券时间" class="date-range-item">
              <el-date-picker
                v-model="issueTimeRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                class="date-range"
              />
            </el-form-item>
            <el-form-item label="赠与发起时间" class="date-range-item">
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
          </template>

          <template v-else>
            <div class="filter-section">
              <div class="filter-section-title">券基础信息</div>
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
              <el-form-item label="券模板编号">
                <el-input v-model="query.cvrNo" placeholder="请输入券模板编号" clearable />
              </el-form-item>
              <el-form-item label="券名称">
                <el-input v-model="query.cviName" placeholder="请输入券名称" clearable />
              </el-form-item>
              <el-form-item label="券码">
                <el-input v-model="query.vCode" placeholder="请输入券码" clearable />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">发券信息</div>
              <el-form-item label="发券时间" class="date-range-item">
                <el-date-picker
                  v-model="issueTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="券发放方类型">
                <el-select
                  v-model="query.sendNodeType"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in SEND_NODE_TYPE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="发放方">
                <el-input v-model="query.sendNodeName" placeholder="请输入发放方" clearable />
              </el-form-item>
              <el-form-item label="发放业务">
                <el-input v-model="query.sendBusiness" placeholder="请输入发放业务" clearable />
              </el-form-item>
              <el-form-item label="一级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID1"
                  placeholder="请输入发放业务一级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="二级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID2"
                  placeholder="请输入发放业务二级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="三级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID3"
                  placeholder="请输入发放业务三级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="四级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID4"
                  placeholder="请输入发放业务四级渠道ID"
                  clearable
                />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">转赠信息</div>
              <el-form-item label="赠与人手机号">
                <el-input v-model="query.bestowMobile" placeholder="请输入赠与人手机号" clearable />
              </el-form-item>
              <el-form-item label="赠与人UID">
                <el-input
                  v-model="query.bestowUserIDInput"
                  placeholder="请输入赠与人UID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="赠与发起时间" class="date-range-item">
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
              <el-form-item label="受赠人手机号">
                <el-input v-model="query.acceptMobile" placeholder="请输入受赠人手机号" clearable />
              </el-form-item>
              <el-form-item label="受赠人UID">
                <el-input
                  v-model="query.acceptUserIDInput"
                  placeholder="请输入受赠人UID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="受赠领取时间" class="date-range-item">
                <el-date-picker
                  v-model="acceptTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="转赠状态">
                <el-select
                  v-model="query.donationState"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in DONATION_STATE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
            </div>
          </template>

          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
          </div>
        </el-form>
      </div>

      <el-divider />
      <div class="action-bar">
        <el-button
          v-if="checkPermission('mpv_CV_DonationList_Export')"
          type="primary"
          :loading="exporting"
          @click="handleExport"
        >
          <el-icon class="el-icon--left"><Download /></el-icon>
          导出当前结果
        </el-button>
      </div>

      <div class="table-summary">
        共 <span class="table-summary-total">{{ total }}</span> 条转赠记录
      </div>

      <el-table
        v-loading="loading"
        :data="tableData"
        border
        stripe
        :header-cell-style="getHeaderCellStyle"
      >
        <el-table-column label="券基础信息" align="center">
          <el-table-column label="券类型" width="100" align="center" fixed="left">
            <template #default="{ row }">
              {{ row.typeDesc || VOUCHER_TYPE_MAP[row.type] || '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="cvrNo" label="券模板编号" width="180" show-overflow-tooltip />
          <el-table-column prop="cviName" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column prop="vCode" label="券码" width="180" show-overflow-tooltip />
        </el-table-column>

        <el-table-column label="发券信息" align="center">
          <el-table-column label="发券时间" width="170" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatDateTime(row.issueTime) }}
            </template>
          </el-table-column>
          <el-table-column label="券发放方类型" width="120" align="center">
            <template #default="{ row }">
              {{ row.sendNodeTypeDesc || SEND_NODE_TYPE_MAP[row.sendNodeType] || '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="sendNodeName" label="发放方" width="140" show-overflow-tooltip />
          <el-table-column
            prop="sendBusinessDesc"
            label="发放业务"
            width="120"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdPartyChannelID1"
            label="发放业务一级渠道ID"
            width="180"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdPartyChannelID2"
            label="发放业务二级渠道ID"
            width="180"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdPartyChannelID3"
            label="发放业务三级渠道ID"
            width="180"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdPartyChannelID4"
            label="发放业务四级渠道ID"
            width="180"
            show-overflow-tooltip
          />
        </el-table-column>

        <el-table-column label="转赠信息" align="center">
          <el-table-column
            prop="bestowMobile"
            label="赠与人手机号"
            width="130"
            show-overflow-tooltip
          />
          <el-table-column label="赠与人UID" width="110" align="right">
            <template #default="{ row }">
              {{ row.bestowUserID || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="赠与发起时间" width="170" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatDateTime(row.createTime) }}
            </template>
          </el-table-column>
          <el-table-column
            prop="acceptMobile"
            label="受赠人手机号"
            width="130"
            show-overflow-tooltip
          />
          <el-table-column label="受赠人UID" width="110" align="right">
            <template #default="{ row }">
              {{ row.acceptUserID || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="受赠领取时间" width="170" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatAcceptTime(row.acceptTime) }}
            </template>
          </el-table-column>
          <el-table-column label="转赠状态" width="100" align="center" fixed="right">
            <template #default="{ row }">
              <el-tag :type="DONATION_STATE_MAP[row.donationState]?.type || undefined">
                {{ row.donationStateDesc || DONATION_STATE_MAP[row.donationState]?.label || '-' }}
              </el-tag>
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
  import { handleExportResult } from 'remoteApp/JDUtils';
  import { checkPermission } from '@/utils/permission';
  import type { CouponDonationListItem, CouponDonationListParams } from './types';
  import {
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
    SEND_NODE_TYPE_MAP,
    SEND_NODE_TYPE_OPTIONS,
    DONATION_STATE_MAP,
    DONATION_STATE_OPTIONS,
    GROUP_HEADER_COLORS,
    SUB_HEADER_STYLE,
  } from './constants';

  defineOptions({ name: 'CouponDonationList' });

  definePage({
    name: 'CouponDonationList',
    meta: { title: '券转赠记录', permission: ['mpv_CV_DonationList'] },
  });

  const route = useRoute();

  const loading = ref(false);
  const exporting = ref(false);
  const total = ref(0);
  const tableData = ref<CouponDonationListItem[]>([]);
  const advanced = ref(false);

  const issueTimeRange = ref<[string, string] | null>(null);
  const createTimeRange = ref<[string, string] | null>(null);
  const acceptTimeRange = ref<[string, string] | null>(null);

  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    cvrNo: '',
    cviName: '',
    vCode: '',
    type: undefined as number | undefined,
    bestowMobile: '',
    bestowUserIDInput: '',
    acceptMobile: '',
    acceptUserIDInput: '',
    donationState: undefined as number | undefined,
    sendNodeType: undefined as number | undefined,
    sendNodeName: '',
    sendBusiness: '',
    thirdPartyChannelID1: '',
    thirdPartyChannelID2: '',
    thirdPartyChannelID3: '',
    thirdPartyChannelID4: '',
  });

  const downloadUrl = computed(
    () => `${envconfig.local}/Export/ExportExcelList?mallID=${route.query.mallID ?? ''}&groupID=6`
  );

  function formatDateTime(value?: string): string {
    if (!value) return '-';
    if (value.startsWith('0001-01-01')) return '-';
    return value;
  }

  function formatAcceptTime(value?: string): string {
    if (!value || value.startsWith('0001-01-01')) return '-';
    return value;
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

  function buildParams(): CouponDonationListParams {
    return {
      pageIndex: query.pageIndex,
      pageSize: query.pageSize,
      cvrNo: query.cvrNo || undefined,
      cviName: query.cviName || undefined,
      vCode: query.vCode || undefined,
      type: query.type,
      bestowMobile: query.bestowMobile || undefined,
      bestowUserID: query.bestowUserIDInput ? Number(query.bestowUserIDInput) : undefined,
      acceptMobile: query.acceptMobile || undefined,
      acceptUserID: query.acceptUserIDInput ? Number(query.acceptUserIDInput) : undefined,
      donationState: query.donationState,
      issueTimeBegin: issueTimeRange.value?.[0],
      issueTimeEnd: issueTimeRange.value?.[1],
      sendNodeType: query.sendNodeType,
      sendNodeName: query.sendNodeName || undefined,
      sendBusiness: query.sendBusiness || undefined,
      thirdPartyChannelID1: query.thirdPartyChannelID1 || undefined,
      thirdPartyChannelID2: query.thirdPartyChannelID2 || undefined,
      thirdPartyChannelID3: query.thirdPartyChannelID3 || undefined,
      thirdPartyChannelID4: query.thirdPartyChannelID4 || undefined,
      createTimeBegin: createTimeRange.value?.[0],
      createTimeEnd: createTimeRange.value?.[1],
      acceptTimeBegin: acceptTimeRange.value?.[0],
      acceptTimeEnd: acceptTimeRange.value?.[1],
    };
  }

  async function fetchList() {
    loading.value = true;
    try {
      const res = await listCouponDonations(buildParams());
      tableData.value = res.list;
      total.value = res.total;
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券转赠记录失败');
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
      cvrNo: '',
      cviName: '',
      vCode: '',
      type: undefined,
      bestowMobile: '',
      bestowUserIDInput: '',
      acceptMobile: '',
      acceptUserIDInput: '',
      donationState: undefined,
      sendNodeType: undefined,
      sendNodeName: '',
      sendBusiness: '',
      thirdPartyChannelID1: '',
      thirdPartyChannelID2: '',
      thirdPartyChannelID3: '',
      thirdPartyChannelID4: '',
    });
    issueTimeRange.value = null;
    createTimeRange.value = null;
    acceptTimeRange.value = null;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  async function handleExport() {
    exporting.value = true;
    try {
      const res = await exportCouponDonations(buildParams());
      await handleExportResult(res, { downloadUrl: downloadUrl.value });
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '导出失败，请重试');
    } finally {
      exporting.value = false;
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .coupon-donation-list {
    padding: 16px;

    .action-bar {
      margin-bottom: 16px;
    }

    .table-summary {
      margin-bottom: 12px;
      font-size: 14px;
      color: var(--el-text-color-secondary);

      .table-summary-total {
        font-weight: 600;
        color: var(--el-text-color-primary);
      }
    }

    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }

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
        .filter-select {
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
  }
</style>
