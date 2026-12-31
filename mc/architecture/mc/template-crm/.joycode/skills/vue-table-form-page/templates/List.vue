<template>
  <div class="coupon-verify-page">
    <!-- 券码校验区 -->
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
    </el-card>

    <!-- 核销记录区 -->
    <el-card class="record-card" shadow="never">
      <div class="record-header">
        <span class="record-title">核销记录</span>
        <el-button plain @click="handleExport">
          <el-icon><Download /></el-icon>
          导出当前结果
        </el-button>
      </div>

      <!-- 筛选条件 -->
      <div class="search-bar-wrapper">
        <!-- 高级筛选切换按钮，固定在搜索区域右上角 -->
        <el-button link type="primary" class="advanced-toggle" @click="advanced = !advanced">
          {{ advanced ? '收起' : '高级筛选' }}
          <el-icon class="el-icon--right"><ArrowDown v-if="!advanced" /><ArrowUp v-else /></el-icon>
        </el-button>

        <el-form class="search-bar" :model="query" inline label-width="180px">
          <el-form-item label="券模板编号">
            <el-input v-model="query.templateNo" placeholder="请输入券模板编号" clearable />
          </el-form-item>
          <el-form-item label="券名称">
            <el-input v-model="query.couponName" placeholder="请输入券名称" clearable />
          </el-form-item>
          <el-form-item label="券码">
            <el-input v-model="query.couponCode" placeholder="请输入券码" clearable />
          </el-form-item>
          <el-form-item label="券类型">
            <el-select
              v-model="query.couponType"
              placeholder="请选择券类型"
              clearable
              class="w-full"
            >
              <el-option
                v-for="opt in COUPON_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>

          <!-- 高级筛选 -->
          <template v-if="advanced">
            <el-form-item label="券状态">
              <el-select
                v-model="query.couponStatus"
                placeholder="请选择券状态"
                clearable
                class="w-full"
              >
                <el-option
                  v-for="opt in COUPON_STATUS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券使用状态">
              <el-select
                v-model="query.useStatus"
                placeholder="请选择使用状态"
                clearable
                class="w-full"
              >
                <el-option
                  v-for="opt in USE_STATUS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券码来源">
              <el-select
                v-model="query.codeSource"
                placeholder="请选择券码来源"
                clearable
                class="w-full"
              >
                <el-option
                  v-for="opt in CODE_SOURCE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="核销业务">
              <el-select
                v-model="query.verifyBusiness"
                placeholder="请选择核销业务"
                clearable
                class="w-full"
              >
                <el-option
                  v-for="opt in VERIFY_BUSINESS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="用户昵称">
              <el-input v-model="query.userNickname" placeholder="请输入用户昵称" clearable />
            </el-form-item>
            <el-form-item label="手机号">
              <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
            </el-form-item>
            <el-form-item label="UID">
              <el-input v-model="query.uid" placeholder="请输入 UID" clearable />
            </el-form-item>
            <el-form-item label="核销人账号">
              <el-input v-model="query.verifyAccount" placeholder="请输入核销人账号" clearable />
            </el-form-item>
            <el-form-item label="核销时间">
              <el-date-picker
                v-model="dateRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="YYYY-MM-DD"
              />
            </el-form-item>
          </template>

          <!-- 查询/重置按钮单独另起一行 -->
          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
          </div>
        </el-form>
      </div>

      <!-- 分组表头表格 -->
      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column type="index" label="序号" width="60" align="center" fixed="left" />

        <el-table-column label="券基础信息" align="center">
          <el-table-column prop="templateNo" label="券模板编号" min-width="160" />
          <el-table-column label="券码来源" width="90" align="center">
            <template #default="{ row }: { row: CouponVerifyItem }">
              {{ CODE_SOURCE_MAP[row.codeSource] }}
            </template>
          </el-table-column>
          <el-table-column prop="templateCreator" label="券模板创建方" width="120" />
          <el-table-column prop="thirdPartyName" label="三方名" width="100">
            <template #default="{ row }: { row: CouponVerifyItem }">
              {{ row.thirdPartyName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券类型" width="90" align="center">
            <template #default="{ row }: { row: CouponVerifyItem }">
              {{ COUPON_TYPE_MAP[row.couponType] }}
            </template>
          </el-table-column>
          <el-table-column prop="couponName" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column label="券码" min-width="180">
            <template #default="{ row }: { row: CouponVerifyItem }">
              <el-link type="primary" :underline="false" @click="handleView(row)">
                {{ row.couponCode }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column label="券状态" width="90" align="center">
            <template #default="{ row }: { row: CouponVerifyItem }">
              <el-tag :type="COUPON_STATUS_MAP[row.couponStatus].tagType">
                {{ COUPON_STATUS_MAP[row.couponStatus].label }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="券码有效期" width="190" align="center">
            <template #default="{ row }: { row: CouponVerifyItem }">
              {{ row.validStart }} ~ {{ row.validEnd }}
            </template>
          </el-table-column>
        </el-table-column>

        <el-table-column label="归属用户信息" align="center">
          <el-table-column prop="userNickname" label="用户昵称" width="110" />
          <el-table-column prop="mobile" label="手机号" width="130" />
          <el-table-column label="UID" width="100">
            <template #default="{ row }: { row: CouponVerifyItem }">
              <el-link type="primary" :underline="false">{{ row.uid }}</el-link>
            </template>
          </el-table-column>
        </el-table-column>

        <el-table-column label="核销信息" align="center">
          <el-table-column label="券使用状态" width="100" align="center">
            <template #default="{ row }: { row: CouponVerifyItem }">
              <el-tag :type="USE_STATUS_MAP[row.useStatus].tagType">
                {{ USE_STATUS_MAP[row.useStatus].label }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="verifierType" label="券核销方类型" width="120" />
          <el-table-column prop="verifierSubject" label="券核销主体" width="130" />
          <el-table-column prop="verifyBusiness" label="核销业务" width="130" />
          <el-table-column prop="verifyTime" label="核销时间" width="170" align="center" />
          <el-table-column prop="verifyAccount" label="核销人账号" width="120" />
        </el-table-column>
      </el-table>

      <!-- 分页器 -->
      <div class="table-pagination">
        <el-pagination
          v-model:current-page="query.page"
          v-model:page-size="query.pageSize"
          prev-text="上一页"
          next-text="下一页"
          :total="total"
          :page-sizes="[20, 50, 100]"
          layout="prev, pager, next, sizes"
          :background="DEFAULT_PAGINATION.background"
          @size-change="handleSizeChange"
          @current-change="fetchList"
        >
        </el-pagination>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import { onMounted, reactive, ref } from 'vue';
  import { ArrowDown, ArrowUp, Download } from '@element-plus/icons-vue';
  import { ElMessage } from 'element-plus';
  import { DEFAULT_PAGINATION } from '@/utils/constant/pagination';
  import { checkCouponCode, fetchVerifyList } from '@a/coupon-verify';
  import {
    CODE_SOURCE_MAP,
    CODE_SOURCE_OPTIONS,
    COUPON_STATUS_MAP,
    COUPON_STATUS_OPTIONS,
    COUPON_TYPE_MAP,
    COUPON_TYPE_OPTIONS,
    USE_STATUS_MAP,
    USE_STATUS_OPTIONS,
    VERIFY_BUSINESS_OPTIONS,
  } from './constants';
  import type { CouponVerifyCheckResult, CouponVerifyItem, CouponVerifyQuery } from './types';

  defineOptions({
    name: 'CouponVerifyList',
  });

  definePage({
    name: 'CouponVerifyList',
    meta: {
      title: '券核销列表',
    },
  });

  // 券码校验
  const checkCode = ref('');
  const checking = ref(false);
  const checkResult = ref<CouponVerifyCheckResult | null>(null);

  async function handleCheck() {
    if (!checkCode.value) {
      ElMessage.warning('请输入券码');
      return;
    }
    checking.value = true;
    try {
      checkResult.value = await checkCouponCode(checkCode.value);
    } catch {
      ElMessage.error('券码校验失败');
    } finally {
      checking.value = false;
    }
  }

  // 列表查询
  const loading = ref(false);
  const total = ref(0);
  const advanced = ref(false);
  const tableData = ref<CouponVerifyItem[]>([]);
  const dateRange = ref<[string, string] | null>(null);

  const query = reactive<CouponVerifyQuery>({
    templateNo: '',
    couponName: '',
    couponCode: '',
    userNickname: '',
    mobile: '',
    uid: '',
    couponType: '',
    couponStatus: '',
    useStatus: '',
    codeSource: '',
    verifyBusiness: '',
    verifyAccount: '',
    page: DEFAULT_PAGINATION.page,
    pageSize: 20,
  });

  async function fetchList() {
    loading.value = true;
    try {
      query.verifyTimeStart = dateRange.value?.[0] ?? '';
      query.verifyTimeEnd = dateRange.value?.[1] ?? '';
      const res = await fetchVerifyList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询券核销记录失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleReset() {
    query.templateNo = '';
    query.couponName = '';
    query.couponCode = '';
    query.userNickname = '';
    query.mobile = '';
    query.uid = '';
    query.couponType = '';
    query.couponStatus = '';
    query.useStatus = '';
    query.codeSource = '';
    query.verifyBusiness = '';
    query.verifyAccount = '';
    dateRange.value = null;
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleSizeChange() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleExport() {
    ElMessage.success('已导出当前结果');
  }

  function handleView(row: CouponVerifyItem) {
    ElMessage.info(`查看券码：${row.couponCode}`);
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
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
    }

    .record-card {
      .record-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 16px;

        .record-title {
          font-size: 16px;
          font-weight: 600;
        }
      }

      .search-bar-wrapper {
        position: relative;
        margin-bottom: 8px;

        .advanced-toggle {
          position: absolute;
          top: 0;
          right: 0;
          z-index: 1;
        }

        .search-bar {
          // 右侧留出高级筛选按钮的空间
          padding-right: 100px;

          // 统一所有输入控件宽度
          :deep(.el-input),
          :deep(.el-select),
          .w-full {
            width: 180px;
          }

          // 日期范围选择器保持更宽
          :deep(.el-date-editor--daterange) {
            width: 280px;
          }

          .search-actions {
            width: 100%;
            padding-left: 110px;
            margin-top: 4px;
          }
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
