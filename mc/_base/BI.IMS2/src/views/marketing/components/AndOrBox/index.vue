<template>
  <div class="filter-wrapper">
    <div class="filter-container" :class="{ 'has-root': props.showRoot }">
      <div class="filter-root" v-if="props.showRoot">
        <div class="filter-line" :style="{ top: props.margin + 'px', bottom: props.margin + 'px' }"></div>
        <div class="filter-toggle-wrapper">
          <el-dropdown v-if="props.filter" @command="handleToggle" trigger="click" :disabled="props.disabled">
            <span class="filter-toggle-button" :class="{ 'is-disabled': props.disabled }">
              {{ props.value === 0 ? '且' : '或' }}<el-icon><ArrowDown /></el-icon>
            </span>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item
                  v-for="(item, index) in filterOptions"
                  :command="item.value"
                  :class="{ 'is-selected': props.value === item.value }"
                  :key="index"
                  >{{ item.label }}</el-dropdown-item
                >
              </el-dropdown-menu>
            </template>
          </el-dropdown>
          <span v-else class="filter-toggle-button is-disabled">
            {{ props.value === 0 ? '且' : '或' }}
          </span>
        </div>
      </div>
      <div class="filter-slot">
        <slot name="content"></slot>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
const emit = defineEmits<{
  (e: 'change', data: any): void
}>()

interface Props {
  value: number
  filter?: boolean
  showRoot: boolean
  disabled?: boolean
  readonly?: false
  margin?: string | number
}

const props = withDefaults(defineProps<Props>(), {
  value: 0,
  showRoot: false,
  filter: true,
  disabled: false,
  readonly: false,
  margin: 0,
})

const filterOptions = reactive([
  {
    label: '且',
    value: 0,
  },
  {
    label: '或',
    value: 1,
  },
])

const handleToggle = (e: number) => {
  emit('change', e)
}
</script>

<style lang="scss" scoped>
:deep(.el-dropdown-menu__item) {
  &.is-selected {
    color: var(--el-dropdown-menuItem-hover-color);
  }
}
.filter-container {
  position: relative;
  &.has-root {
    padding-left: 34px;
  }
  .filter-root {
    position: absolute;
    top: 0;
    left: 16px;
    width: 32px;
    height: 100%;
    display: flex;
    align-items: center;
    justify-content: center;
    .filter-line {
      position: absolute;
      left: 0;
      top: 0;
      bottom: 0;
      width: 18px;
      border-width: 1px 0 1px 1px;
      border-color: var(--el-border-color);
      border-style: solid;
      border-top-left-radius: var(--el-border-radius-base);
      border-bottom-left-radius: var(--el-border-radius-base);
    }
    .filter-toggle-wrapper {
      position: relative;
      margin-left: -32px;
      z-index: 2;
      &::before,
      &::after {
        content: '';
        position: absolute;
        left: 0;
        right: 0;
        height: 4px;
        background: #fff;
      }
      &::before {
        top: -4px;
      }
      &::after {
        bottom: -4px;
      }
      .filter-toggle-button {
        display: inline-block;
        width: 32px;
        height: 32px;
        line-height: 32px;
        text-align: center;
        font-size: 14px;
        border: 1px solid #d9d9d9;
        background-color: #fff;
        color: #333333;
        border-radius: var(--el-border-radius-base);
        user-select: none;
        cursor: pointer;
        .el-icon {
          font-size: 8px;
        }
        &.is-disabled {
          border: 1px solid rgba(#d9d9d9, 0.6);
          background-color: var(--el-fill-color-light);
          box-shadow: 0 0 0 1px var(--el-select-disabled-border) inset;
          color: var(--el-text-color-placeholder);
          cursor: inherit;
        }
      }
    }
  }
}
</style>
