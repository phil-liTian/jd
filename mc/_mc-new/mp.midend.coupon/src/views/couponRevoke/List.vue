<template>
  <div class="coupon-revoke-page">
    <el-card class="main-card" shadow="never">
      <div class="page-title">券撤销核销</div>

      <div class="search-panel">
        <div class="search-row">
          <span class="search-label"><span class="required">*</span>券码</span>
          <el-input
            v-model="couponCode"
            class="search-input"
            placeholder="请输入券码"
            clearable
            @keyup.enter="handleSearch"
          />
          <el-button type="primary" :loading="searching" @click="handleSearch">搜索</el-button>
        </div>
        <div class="search-tip">示例可用券码：123</div>
      </div>

      <template v-if="matchedDetail">
        <el-card class="section-card" shadow="never">
          <div class="section-title">券信息</div>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="券名称">{{
              matchedDetail.Name || '-'
            }}</el-descriptions-item>
          </el-descriptions>
        </el-card>

        <el-card class="section-card" shadow="never">
          <div class="section-title">核销信息</div>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="券核销方类型">{{
              matchedDetail.UseNodeTypeName || '-'
            }}</el-descriptions-item>
            <el-descriptions-item label="券核销主体">{{
              matchedDetail.UseNodeName || '-'
            }}</el-descriptions-item>
            <el-descriptions-item label="核销业务">{{
              matchedDetail.UseSourceName || '-'
            }}</el-descriptions-item>
            <el-descriptions-item label="核销时间">{{
              matchedDetail.OperatorTimeDesc || '-'
            }}</el-descriptions-item>
            <el-descriptions-item label="用户昵称">{{
              matchedDetail.NickName || '-'
            }}</el-descriptions-item>
            <el-descriptions-item label="用户手机号">{{
              matchedDetail.Mobile || '-'
            }}</el-descriptions-item>
          </el-descriptions>
        </el-card>

        <el-card class="section-card" shadow="never">
          <div class="section-title">撤销原因</div>
          <div class="reason-list">
            <el-checkbox-group v-model="selectedReasons" class="reason-group">
              <el-checkbox
                v-for="opt in REVOKE_REASON_OPTIONS"
                :key="opt.value"
                :value="opt.value"
                class="reason-item"
              >
                {{ opt.label }}
              </el-checkbox>
            </el-checkbox-group>
            <el-input
              v-model="otherReason"
              class="other-reason-input"
              placeholder="请输入其他撤销原因"
              :disabled="!selectedReasons.includes(1)"
            />
          </div>

          <div class="submit-row">
            <el-button
              v-if="checkPermission('mpv_CV_CancelWriteOff')"
              type="primary"
              :loading="submitting"
              :disabled="!canSubmit"
              @click="handleSubmit"
            >
              退券
            </el-button>
            <span v-if="submitNotice" class="submit-notice">{{ submitNotice }}</span>
          </div>
        </el-card>
      </template>
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import { REVOKE_REASON_OPTIONS } from './constants';
  import type { CouponRevokeCancelType, CouponRevokeCheckDetail } from './types';
  import { checkPermission } from '@/utils/permission';

  defineOptions({ name: 'CouponRevokeList' });
  definePage({
    name: 'CouponRevokeList',
    meta: { title: '券撤销核销', permission: ['mpv_CV_CancelWriteOffPage'] },
  });

  const couponCode = ref('');
  const searching = ref(false);
  const searched = ref(false);
  const matchedDetail = ref<CouponRevokeCheckDetail | null>(null);
  const selectedReasons = ref<CouponRevokeCancelType[]>([]);
  const otherReason = ref('');
  const submitting = ref(false);
  const submitNotice = ref('');

  const canSubmit = computed(() => {
    if (!matchedDetail.value || selectedReasons.value.length === 0) return false;
    if (selectedReasons.value.includes(1) && !otherReason.value.trim()) return false;
    return true;
  });

  async function handleSearch() {
    const code = couponCode.value.replace(/\s+/g, '').trim();
    if (!code) {
      ElMessage.warning('请输入券码');
      return;
    }
    searching.value = true;
    searched.value = true;
    submitNotice.value = '';
    selectedReasons.value = [];
    otherReason.value = '';
    try {
      const result = await checkCouponRevokeV2(code);
      matchedDetail.value = result.valid ? (result.detail ?? null) : null;
    } catch (error: unknown) {
      matchedDetail.value = null;
      ElMessage.error(error instanceof Error ? error.message : '搜索失败');
    } finally {
      searching.value = false;
    }
  }

  async function handleSubmit() {
    if (!canSubmit.value || !matchedDetail.value) return;
    submitting.value = true;
    try {
      await resetCouponRevokeV2({
        VCode: matchedDetail.value.VCode,
        UserID: matchedDetail.value.UserID,
        CancelTypeList: selectedReasons.value,
        CancelDesc: selectedReasons.value.includes(1) ? otherReason.value.trim() : undefined,
      });
      submitNotice.value = '';
      matchedDetail.value = null;
      selectedReasons.value = [];
      otherReason.value = '';
      ElMessage.success('撤销核销成功');
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '退券失败');
    } finally {
      submitting.value = false;
    }
  }
</script>

<style scoped lang="less">
  .coupon-revoke-page {
    padding: 16px;

    .main-card {
      .page-title {
        margin-bottom: 20px;
        font-size: 20px;
        font-weight: 600;
      }

      .search-panel {
        padding: 16px;
        border: 1px solid var(--el-border-color-lighter);
        border-radius: 8px;
        background: var(--el-fill-color-blank);

        .search-row {
          display: flex;
          align-items: center;
          gap: 12px;

          .search-label {
            width: 80px;
            font-weight: 500;

            .required {
              margin-right: 4px;
              color: var(--el-color-danger);
            }
          }

          .search-input {
            width: 360px;
          }
        }

        .search-tip {
          margin-top: 8px;
          margin-left: 92px;
          color: var(--el-text-color-secondary);
          font-size: 12px;
        }
      }

      .section-card {
        margin-top: 16px;

        .section-title {
          margin-bottom: 12px;
          font-size: 15px;
          font-weight: 600;
        }
      }

      .reason-list {
        display: flex;
        flex-direction: column;
        gap: 12px;

        .reason-group {
          display: flex;
          flex-direction: column;
          gap: 8px;
          align-items: flex-start;
        }

        .reason-item {
          display: flex;
          height: auto;
          margin-right: 0;
          white-space: normal;
        }

        .other-reason-input {
          max-width: 420px;
          margin-left: 24px;
        }
      }

      .submit-row {
        display: flex;
        align-items: center;
        gap: 12px;
        margin-top: 20px;

        .submit-notice {
          color: var(--el-color-success);
          font-size: 13px;
        }
      }
    }
  }
</style>
