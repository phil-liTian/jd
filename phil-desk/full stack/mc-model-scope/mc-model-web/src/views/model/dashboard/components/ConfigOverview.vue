<template>
  <div class="panel config-overview">
    <div class="panel__head">
      <span class="panel__title">配置概览</span>
      <el-tag v-if="loading" type="info" size="small" effect="plain">加载中</el-tag>
    </div>
    <div v-loading="loading" class="panel__body">
      <div class="stat-grid">
        <div class="stat-card stat-card--field">
          <div class="stat-card__label">业务字段</div>
          <div class="stat-card__value">{{ data?.fieldTotal ?? '-' }}</div>
        </div>
        <div class="stat-card stat-card--capability">
          <div class="stat-card__label">能力域</div>
          <div class="stat-card__value">{{ data?.capabilityTotal ?? '-' }}<span class="stat-card__sub">在线 {{ data?.capabilityOnline ?? 0 }}</span></div>
        </div>
        <div class="stat-card stat-card--route">
          <div class="stat-card__label">路由模板</div>
          <div class="stat-card__value">{{ data?.routeTotal ?? '-' }}<span class="stat-card__sub">在线 {{ data?.routeOnline ?? 0 }}</span></div>
          <div v-if="(data?.routeEmptyFields ?? 0) > 0" class="stat-card__warn">空字段路由 {{ data?.routeEmptyFields }}</div>
        </div>
        <div class="stat-card stat-card--plan">
          <div class="stat-card__label">方案编排</div>
          <div class="stat-card__value">{{ (data?.planFormalOnline ?? 0) + (data?.planFormalDraft ?? 0) + (data?.planFormalOffline ?? 0) }}<span class="stat-card__sub">在线 {{ data?.planFormalOnline ?? 0 }}</span></div>
        </div>
        <div class="stat-card stat-card--default">
          <div class="stat-card__label">默认方案</div>
          <div class="stat-card__value-sm">{{ data?.defaultPlanName || '未设置' }}</div>
          <div class="stat-card__extra">ID {{ data?.defaultPlanId ?? '-' }}</div>
        </div>
        <div class="stat-card stat-card--sub">
          <div class="stat-card__label">生效订阅</div>
          <div class="stat-card__value">{{ data?.subscriptionActive ?? '-' }}</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue';
import { dashboardConfigOverview } from '@/apis/model/dashboard';
import type { ConfigOverviewVo } from '@/apis/model/dashboard';

defineOptions({ name: 'DashboardConfigOverview' });

const props = defineProps<{ refreshKey: number }>();

const loading = ref(false);
const data = ref<ConfigOverviewVo | null>(null);

const fetch = async () => {
  loading.value = true;
  try {
    data.value = await dashboardConfigOverview();
  } finally {
    loading.value = false;
  }
};

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); });
</script>

<style scoped lang="scss">
.config-overview {
  display: flex;
  flex-direction: column;
}
.stat-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  grid-template-rows: repeat(2, 1fr);
  gap: 10px;
  flex: 1;
  min-height: 0;
}
.stat-card {
  position: relative;
  display: flex;
  flex-direction: column;
  justify-content: center;
  padding: 10px 12px 10px 14px;
  border-radius: 8px;
  background: #f7f9fc;
  border: 1px solid #eaeef5;
  min-width: 0;
  overflow: hidden;
  transition: border-color 0.2s ease, background 0.2s ease, transform 0.15s ease;
  &::before {
    content: '';
    position: absolute;
    left: 0;
    top: 8px;
    bottom: 8px;
    width: 3px;
    border-radius: 0 2px 2px 0;
    background: var(--card-accent, #c0c4cc);
    opacity: 0.7;
  }
  &:hover {
    border-color: var(--card-accent, #c0c4cc);
    background: #fff;
    transform: translateY(-1px);
  }
  &--capability { --card-accent: #409eff; }
  &--plan { --card-accent: #67c23a; }
  &--default { --card-accent: #909399; }
  &--route { --card-accent: #e6a23c; }
  &--field { --card-accent: #1e40af; }
  &--sub { --card-accent: #13c2c2; }
  &__label {
    font-size: 12px;
    color: #909399;
    margin-bottom: 4px;
  }
  &__value {
    font-size: 24px;
    font-weight: 700;
    color: #1f2a44;
    line-height: 1.2;
    font-variant-numeric: tabular-nums;
    letter-spacing: -0.3px;
  }
  &__value-sm {
    font-size: 15px;
    font-weight: 600;
    color: #1f2a44;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  &__sub {
    font-size: 12px;
    font-weight: 400;
    color: #909399;
    margin-left: 6px;
  }
  &__extra {
    font-size: 12px;
    color: #909399;
    margin-top: 2px;
  }
  &__warn {
    display: inline-flex;
    align-items: center;
    gap: 3px;
    font-size: 11px;
    color: #e6a23c;
    margin-top: 3px;
    &::before {
      content: '!';
      display: inline-flex;
      width: 12px;
      height: 12px;
      border-radius: 50%;
      background: #e6a23c;
      color: #fff;
      font-size: 9px;
      line-height: 12px;
      text-align: center;
      font-weight: 700;
    }
  }
}

@media (prefers-reduced-motion: reduce) {
  .stat-card { transition: none; }
}
</style>
