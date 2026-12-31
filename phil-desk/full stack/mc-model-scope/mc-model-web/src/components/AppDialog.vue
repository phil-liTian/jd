<template>
  <el-dialog
    v-model="localVisible"
    :width="dialogWidth"
    class="app-dialog"
    destroy-on-close
    align-center
    :close-on-click-modal="true"
    :aria-label="title || undefined"
    @open="emit('open')"
    @closed="emit('closed')"
  >
    <template #header>
      <slot name="header">
        <div class="app-dialog-header-inner">
          <div class="app-dialog-title-wrap">
            <div class="app-dialog-title">{{ title }}</div>
            <div v-if="subtitle" class="app-dialog-subtitle">{{ subtitle }}</div>
          </div>
          <slot name="extra" />
        </div>
      </slot>
    </template>

    <div class="app-dialog-body">
      <el-skeleton v-if="loading" :rows="skeletonRows" animated />
      <slot v-else />
    </div>

    <template v-if="footer" #footer>
      <div class="app-dialog-footer">
        <slot name="footer">
          <template v-if="mode === 'edit'">
            <el-button plain :disabled="submitLoading" @click="localVisible = false">取消</el-button>
            <el-button type="primary" :loading="submitLoading" @click="emit('confirm')">
              {{ confirmText }}
            </el-button>
          </template>
          <el-button v-else plain @click="localVisible = false">关闭</el-button>
        </slot>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { computed } from 'vue';

export type DialogSize = 'small' | 'default' | 'large' | string;

interface Props {
  visible: boolean;
  mode?: 'detail' | 'edit';
  title?: string;
  subtitle?: string;
  size?: DialogSize;
  submitLoading?: boolean;
  confirmText?: string;
  footer?: boolean;
  loading?: boolean;
  skeletonRows?: number;
}

const SIZE_MAP: Record<'small' | 'default' | 'large', string> = {
  small: '480px',
  default: '800px',
  large: '1200px',
};

const props = withDefaults(defineProps<Props>(), {
  mode: 'detail',
  title: '',
  subtitle: '',
  size: 'default',
  submitLoading: false,
  confirmText: '确定',
  footer: true,
  loading: false,
  skeletonRows: 5,
});

const emit = defineEmits<{
  (e: 'update:visible', val: boolean): void;
  (e: 'confirm'): void;
  (e: 'open'): void;
  (e: 'closed'): void;
}>();

const localVisible = computed({
  get: () => props.visible,
  set: (v) => emit('update:visible', v),
});

const dialogWidth = computed(() => {
  if (props.size in SIZE_MAP) return SIZE_MAP[props.size as 'small' | 'default' | 'large'];
  return props.size;
});
</script>

<style lang="scss" scoped>
.app-dialog-header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  width: 100%;
}

.app-dialog-title-wrap {
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 4px;
  min-width: 0;
}

.app-dialog-title {
  padding-left: 10px;
  border-left: 3px solid var(--el-color-primary);
  font-size: 16px;
  font-weight: 600;
  line-height: 1.4;
  color: #303133;
}

.app-dialog-subtitle {
  padding-left: 13px;
  font-size: 13px;
  line-height: 1.4;
  color: #909399;
}

.app-dialog-body {
  min-height: 0;
}

.app-dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}
</style>

<style lang="scss">
.app-dialog {
  .el-dialog__header {
    margin-right: 0;
    padding: 16px 20px;
    border-bottom: 1px solid var(--el-border-color-light);
  }

  .el-dialog__body {
    padding: 20px;
  }

  .el-dialog__footer {
    padding: 12px 20px;
    border-top: 1px solid var(--el-border-color-light);
  }
}
</style>
