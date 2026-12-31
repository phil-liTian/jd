<template>
  <div class="panel change-timeline">
    <div class="panel__head">
      <span class="panel__title">变更时间线（近 50 条）</span>
      <el-tag v-if="loading" type="info" size="small" effect="plain">加载中</el-tag>
    </div>
    <div v-loading="loading" class="panel__body timeline-body">
      <el-scrollbar height="100%">
        <div class="timeline">
          <div v-for="(item, i) in (data?.items ?? [])" :key="i" class="tl-item">
            <div class="tl-dot" :class="dotClass(item.changeType)" />
            <div class="tl-content">
              <div class="tl-line1">
                <el-tag :type="changeTagType(item.changeType)" effect="light" size="small">{{ item.changeTypeDesc || changeTypeMap[item.changeType] }}</el-tag>
                <span class="tl-entity">{{ item.entityTypeDesc || entityTypeMap[item.entityType] }}</span>
                <span class="tl-name">{{ item.entityName || item.entityId }}</span>
              </div>
              <div class="tl-line2">
                <span class="tl-op">{{ item.operator || '-' }}</span>
                <span class="tl-time">{{ item.createTime || '' }}</span>
              </div>
            </div>
          </div>
          <el-empty v-if="!(data?.items?.length)" description="暂无变更" :image-size="60" />
        </div>
      </el-scrollbar>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue';
import { dashboardChangeTimeline } from '@/apis/model/dashboard';
import type { ChangeTimelineVo } from '@/apis/model/dashboard';
import { entityTypeMap, changeTypeMap } from '@/apis/model/types';

defineOptions({ name: 'DashboardChangeTimeline' });

const props = defineProps<{ refreshKey: number }>();

const loading = ref(false);
const data = ref<ChangeTimelineVo | null>(null);

const changeTagType = (t: number): 'success' | 'warning' | 'danger' | 'info' => {
  if (t === 1) return 'success';
  if (t === 5) return 'danger';
  if (t === 3 || t === 6) return 'info';
  return 'warning';
};

const dotClass = (t: number) => {
  if (t === 1) return 'tl-dot--create';
  if (t === 5) return 'tl-dot--delete';
  if (t === 3) return 'tl-dot--online';
  return 'tl-dot--default';
};

const fetch = async () => {
  loading.value = true;
  try {
    data.value = await dashboardChangeTimeline();
  } finally {
    loading.value = false;
  }
};

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); });
</script>

<style scoped lang="scss">
.change-timeline {
  display: flex;
  flex-direction: column;
}
.timeline-body {
  flex: 1;
  min-height: 0;
}
.timeline {
  position: relative;
  padding-left: 4px;
}
.tl-item {
  position: relative;
  display: flex;
  gap: 8px;
  padding: 4px 6px 10px 14px;
  border-radius: 6px;
  transition: background 0.15s ease;
  &:hover {
    background: #f4f6fa;
  }
  &::before {
    content: '';
    position: absolute;
    left: 3px;
    top: 12px;
    bottom: 0;
    width: 1px;
    background: linear-gradient(180deg, #dcdfe6, #ebeef5);
  }
  &:last-child::before {
    display: none;
  }
}
.tl-dot {
  position: absolute;
  left: 0;
  top: 8px;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  border: 1.5px solid #fff;
  z-index: 1;
  transition: box-shadow 0.2s ease;
  &--create { background: #67c23a; box-shadow: 0 0 0 2px rgba(103, 194, 58, 0.15); }
  &--delete { background: #f56c6c; box-shadow: 0 0 0 2px rgba(245, 108, 108, 0.15); }
  &--online { background: #409eff; box-shadow: 0 0 0 2px rgba(64, 158, 255, 0.15); }
  &--default { background: #e6a23c; box-shadow: 0 0 0 2px rgba(230, 162, 60, 0.15); }
}
.tl-content {
  flex: 1;
  min-width: 0;
}
.tl-line1 {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 12px;
  flex-wrap: wrap;
}
.tl-entity {
  color: #606266;
}
.tl-name {
  color: #1f2a44;
  font-weight: 600;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.tl-line2 {
  display: flex;
  justify-content: space-between;
  margin-top: 3px;
  font-size: 11px;
  color: #909399;
}
.tl-time {
  font-variant-numeric: tabular-nums;
}
</style>
