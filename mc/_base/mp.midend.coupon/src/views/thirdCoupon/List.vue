<template>
  <el-card>
    <h3>第三方券列表</h3>
    <el-divider />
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
          <el-form-item label="三方券模板编号" prop="thirdRuleNo">
            <el-input v-model="query.thirdRuleNo" placeholder="请输入三方券模板编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券类型" prop="couponType">
            <el-select v-model="query.couponType" placeholder="请选择券类型" clearable>
              <el-option
                v-for="opt in CouponTypeOptions"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="使用状态" prop="useStatus">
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
          <el-form-item label="状态" prop="status">
            <el-select v-model="query.status" placeholder="请选择状态" clearable>
              <el-option
                v-for="opt in STATUS_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="三方名称" prop="thirdPartyName">
            <el-input v-model="query.thirdPartyName" placeholder="请输入三方名称" clearable />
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
          v-if="checkPermission('mpv_CV_ThirdPartyVCodeExport')"
          type="primary"
          :icon="Download"
          :loading="exporting"
          @click="handleExport"
        >
          导出数据
        </el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
          <!-- <el-table-column type="index" label="序号" width="60" align="center" fixed="left" /> -->
          <el-table-column label="券类型" width="100" align="center">
            <template #default="{ row }">
              {{ couponTypeLabel(row.couponType) }}
            </template>
          </el-table-column>
          <el-table-column prop="templateNo" label="券模板编号" min-width="160" />
          <el-table-column prop="couponName" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column label="券码（验证码）" min-width="160">
            <template #default="{ row }">
              <el-link type="primary" @click="handleView(row as ThirdPartyCouponItem)">
                {{ row.couponCode }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column label="使用状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag v-if="row.useStatus" :type="USE_STATUS_TAG[row.useStatus]">
                {{ USE_STATUS_LABEL[row.useStatus] }}
              </el-tag>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="90" align="center">
            <template #default="{ row }">
              <el-tag v-if="row.status" :type="STATUS_TAG[row.status]">
                {{ STATUS_LABEL[row.status] }}
              </el-tag>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column
            prop="thirdPartyName"
            label="三方名"
            min-width="120"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdRuleNo"
            label="三方券模板编号"
            min-width="160"
            show-overflow-tooltip
          />
          <el-table-column
            prop="thirdBusinessParam"
            label="三方券业务参数"
            min-width="180"
            show-overflow-tooltip
          />
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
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
        />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
  // 以下仍需显式引入，无法被自动引入覆盖：
  //  - Search/RefreshLeft/Download：图标以 :icon="X" 用于模板，ElementPlusResolver 仅解析 <ElIconX> 组件标签，不解析裸图标名
  //  - FormInstance：类型，自动引入只注入值、不注入类型
  //  - config：envconfig 为 default 导出，自动引入按文件名别名为 `envconfig` 而非 `config`（如改用 envconfig 亦可省去）
  //  其余（ref/computed/onMounted/useRoute/ElMessage/DEFAULT_PAGINATION/fetchThirdPartyCouponList/exportThirdPartyCoupon）
  //  均由自动引入注入（vue/router/element-plus/src/apis/src/utils），模板内引用由 vueTemplate 兜底
  import { Search, RefreshLeft, Download } from '@element-plus/icons-vue';
  import type { FormInstance } from 'element-plus';
  import { CouponTypeOptions, CouponTypeLabel } from 'remoteApp/JDEnums';
  import { handleExportResult } from 'remoteApp/JDUtils';
  import { checkPermission } from '@/utils/permission';
  import {
    STATUS_OPTIONS,
    STATUS_LABEL,
    STATUS_TAG,
    USE_STATUS_OPTIONS,
    USE_STATUS_LABEL,
    USE_STATUS_TAG,
  } from './constants';
  import type { ThirdPartyCouponItem, ThirdPartyCouponQuery } from './types';

  /** 券类型标签（不在枚举集合内时回退 -） */
  function couponTypeLabel(type?: number): string {
    return type ? ((CouponTypeLabel as Record<number, string>)[type] ?? '-') : '-';
  }

  defineOptions({
    name: 'ThirdPartyCouponList',
  });

  definePage({
    name: 'ThirdPartyCouponList',
    meta: {
      title: '第三方券列表',
      permission: ['mpv_CV_ThirdPartyVCodeList'],
    },
  });

  const route = useRoute();

  const formRef = ref<FormInstance>();
  const loading = ref(false);
  const exporting = ref(false);
  const total = ref(0);
  const tableData = ref<ThirdPartyCouponItem[]>([]);

  const query = reactive<ThirdPartyCouponQuery>({
    templateNo: '',
    couponName: '',
    couponCode: '',
    thirdRuleNo: '',
    thirdPartyName: '',
    couponType: undefined,
    useStatus: undefined,
    status: undefined,
    page: DEFAULT_PAGINATION.page,
    pageSize: 20,
  });

  async function fetchList() {
    loading.value = true;
    try {
      const res = await fetchThirdPartyCouponList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询第三方券列表失败');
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
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleSizeChange() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleView(row: ThirdPartyCouponItem) {
    ElMessage.info(`查看券码：${row.couponCode}`);
  }

  // 下载中心地址：任务生成成功后跳转
  const downloadUrl = computed(
    () => `${envconfig.local}/Export/ExportExcelList?mallID=${route.query.mallID ?? ''}&groupID=6`
  );

  async function handleExport() {
    exporting.value = true;
    try {
      const res = await exportThirdPartyCoupon(query);
      await handleExportResult(res, { downloadUrl: downloadUrl.value });
    } catch {
      ElMessage.error('导出失败，请重试！');
    } finally {
      exporting.value = false;
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }
</style>
