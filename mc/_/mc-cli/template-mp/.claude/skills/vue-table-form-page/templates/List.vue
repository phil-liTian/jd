<template>
  <el-card>
    <!-- 券码校验区 -->
    <h3>券码校验</h3>
    <el-divider />
    <div class="check-row">
      <el-input
        v-model="checkCode"
        class="check-input"
        placeholder="请输入券码"
        clearable
        @keyup.enter="handleCheck"
      />
      <el-button type="primary" :loading="checking" @click="handleCheck">校验</el-button>
      <span class="check-tip">示例可用券码: 123</span>
      <el-tag v-if="checkResult" :type="checkResult.valid ? 'success' : 'danger'" class="check-res">
        {{ checkResult.message }}
      </el-tag>
    </div>

    <!-- 核销记录区 -->
    <h3>核销记录</h3>
    <el-divider />

    <!-- 筛选条件 -->
    <el-form ref="formRef" :model="query" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="券模板编号" prop="templateNo">
            <el-input v-model="query.templateNo" placeholder="请输入券模板编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券名称" prop="couponName">
            <el-input v-model="query.couponName" placeholder="请输入券名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券码" prop="couponCode">
            <el-input v-model="query.couponCode" placeholder="请输入券码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券类型" prop="couponType">
            <el-select v-model="query.couponType" placeholder="请选择券类型" clearable>
              <el-option
                v-for="opt in COUPON_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 高级筛选 -->
      <template v-if="advanced">
        <el-row :gutter="20">
          <el-col :span="6">
            <el-form-item label="券状态" prop="couponStatus">
              <el-select v-model="query.couponStatus" placeholder="请选择券状态" clearable>
                <el-option
                  v-for="opt in COUPON_STATUS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="券使用状态" prop="useStatus">
              <el-select v-model="query.useStatus" placeholder="请选择使用状态" clearable>
                <el-option
                  v-for="opt in USE_STATUS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="券码来源" prop="codeSource">
              <el-select v-model="query.codeSource" placeholder="请选择券码来源" clearable>
                <el-option
                  v-for="opt in CODE_SOURCE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="核销业务" prop="verifyBusiness">
              <el-select v-model="query.verifyBusiness" placeholder="请选择核销业务" clearable>
                <el-option
                  v-for="opt in VERIFY_BUSINESS_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="6">
            <el-form-item label="用户昵称" prop="userNickname">
              <el-input v-model="query.userNickname" placeholder="请输入用户昵称" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="UID" prop="uid">
              <el-input v-model="query.uid" placeholder="请输入 UID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="核销人账号" prop="verifyAccount">
              <el-input v-model="query.verifyAccount" placeholder="请输入核销人账号" clearable />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="8">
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
          </el-col>
        </el-row>
      </template>

      <!-- 查询/重置按钮 -->
      <el-form-item>
        <el-button round plain type="primary" icon="Search" :loading="loading" @click="handleSearch"
          >查询</el-button
        >
        <el-button round plain type="primary" icon="RefreshLeft" @click="handleReset"
          >重置</el-button
        >
        <el-button link type="primary" @click="advanced = !advanced">
          {{ advanced ? '收起' : '高级筛选' }}
          <el-icon class="el-icon--right"><ArrowDown v-if="!advanced" /><ArrowUp v-else /></el-icon>
        </el-button>
      </el-form-item>
    </el-form>

    <!-- 操作按钮区 -->
    <el-divider />
    <div class="action-bar">
      <el-button plain type="primary" icon="Download" @click="handleExport">导出当前结果</el-button>
    </div>

    <!-- 分组表头表格 -->
    <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
      <el-table-column type="index" label="序号" width="60" align="center" fixed="left" />

      <el-table-column label="券基础信息" align="center">
        <el-table-column prop="templateNo" label="券模板编号" min-width="160" />
        <el-table-column label="券码来源" width="90" align="center">
          <template #default="{ row }">
            {{ CODE_SOURCE_MAP[(row as CouponVerifyItem).codeSource] }}
          </template>
        </el-table-column>
        <el-table-column prop="templateCreator" label="券模板创建方" width="120" />
        <el-table-column prop="thirdPartyName" label="三方名" width="100">
          <template #default="{ row }">
            {{ (row as CouponVerifyItem).thirdPartyName || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="券类型" width="90" align="center">
          <template #default="{ row }">
            {{ COUPON_TYPE_MAP[(row as CouponVerifyItem).couponType] }}
          </template>
        </el-table-column>
        <el-table-column prop="couponName" label="券名称" min-width="140" show-overflow-tooltip />
        <el-table-column label="券码" min-width="180">
          <template #default="{ row }">
            <el-link type="primary" @click="handleView(row as CouponVerifyItem)">
              {{ (row as CouponVerifyItem).couponCode }}
            </el-link>
          </template>
        </el-table-column>
        <el-table-column label="券状态" width="90" align="center">
          <template #default="{ row }">
            <el-tag :type="COUPON_STATUS_MAP[(row as CouponVerifyItem).couponStatus].tagType">
              {{ COUPON_STATUS_MAP[(row as CouponVerifyItem).couponStatus].label }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="券码有效期" width="190" align="center">
          <template #default="{ row }">
            {{ (row as CouponVerifyItem).validStart }} ~ {{ (row as CouponVerifyItem).validEnd }}
          </template>
        </el-table-column>
      </el-table-column>

      <el-table-column label="归属用户信息" align="center">
        <el-table-column prop="userNickname" label="用户昵称" width="110" />
        <el-table-column prop="mobile" label="手机号" width="130" />
        <el-table-column label="UID" width="100">
          <template #default="{ row }">
            <el-link type="primary">{{ (row as CouponVerifyItem).uid }}</el-link>
          </template>
        </el-table-column>
      </el-table-column>

      <el-table-column label="核销信息" align="center">
        <el-table-column label="券使用状态" width="100" align="center">
          <template #default="{ row }">
            <el-tag :type="USE_STATUS_MAP[(row as CouponVerifyItem).useStatus].tagType">
              {{ USE_STATUS_MAP[(row as CouponVerifyItem).useStatus].label }}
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
</template>

<script setup lang="ts">
  import { onMounted, reactive, ref } from 'vue';
  import { ArrowDown, ArrowUp } from '@element-plus/icons-vue';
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
  const formRef = ref();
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
    formRef.value?.resetFields();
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
  .check-row {
    display: flex;
    align-items: center;
    gap: 12px;

    .check-input {
      width: 320px;
    }

    .check-tip {
      color: #909399;
      font-size: 12px;
    }
  }

  .action-bar {
    margin-bottom: 16px;
  }

  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }
</style>
