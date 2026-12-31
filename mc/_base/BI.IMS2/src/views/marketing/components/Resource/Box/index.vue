<template>
  <div class="o-box">
    <div class="o-title">
      <span class="o-name">
        <Icon :id="props.icon" size="20"></Icon>
        &nbsp;{{ props.title }}&nbsp;
        <slot name="icon"></slot>
      </span>
      <Icon v-if="!readonly && showDeleteButton" size="16" id="icon-delete" style="cursor: pointer" @click="handleDelete"></Icon>
    </div>
    <div class="o-body">
      <slot></slot>
    </div>
  </div>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'

const emit = defineEmits<{
  (e: 'delete', data: any): void
}>()

interface Props {
  title: string
  icon: string
  showDeleteButton?: boolean
}

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const props = withDefaults(defineProps<Props>(), {
  title: '',
  icon: '',
  showDeleteButton: true,
})

const handleDelete = () => {
  emit('delete')
}
</script>

<style lang="scss" scoped>
.o-box {
  border: 1px solid rgba(204, 204, 204, 1);
  .o-title {
    padding: 0 10px;
    height: 34px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    background: #fff;
    border-bottom: 1px solid rgba(204, 204, 204, 1);
    .o-name {
      display: flex;
      align-items: center;
      font-size: 14px;
      color: #333333;
      font-weight: 500;
    }
  }
  .o-body {
    padding: 10px;
    background: #f2f2f2;
  }
}
</style>

<style lang="scss" scoped>
:deep(.coupon-groups) {
  .coupon-item {
    background: #ffffff;
    border: 1px solid rgba(204, 204, 204, 1);
    & + .coupon-item {
      margin-top: 10px;
    }
    .title {
      min-height: 34px;
      padding: 0 10px;
      display: flex;
      align-items: center;
      justify-content: space-between;
      border-bottom: 1px solid rgba(204, 204, 204, 1);
      .name {
        font-size: 12px;
        color: #333333;
        flex: 1;
        min-width: 0;
        word-break: break-all;
        padding: 5px 0;
      }
      .icon-copy {
        margin-right: 5px;
      }
      .move-btn {
        cursor: pointer;
      }
    }
    .content {
      padding: 10px;
      font-size: 12px;
      color: #333333;
      word-break: break-all;
      .content-item {
        & + .content-item {
          margin-top: 5px;
        }
      }
    }
  }
}
</style>
