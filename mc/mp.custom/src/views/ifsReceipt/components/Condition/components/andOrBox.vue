<template>
  <div class="filter-wrapper">
    <div class="filter-container" :class="{ 'has-root': showRoot }">
      <div class="filter-root" v-if="showRoot">
        <div class="filter-line" :style="{ top: margin + 'px', bottom: margin + 'px' }"></div>
        <div class="filter-toggle-wrapper">
          <el-dropdown v-if="filter" @command="handleToggle" trigger="click" :disabled="disabled">
            <span class="filter-toggle-button" :class="{ 'is-disabled': disabled }">
              {{ value === 0 ? '且' : '或' }}<i class="el-icon-arrow-down"></i>
            </span>
            <el-dropdown-menu slot="dropdown">
              <el-dropdown-item
                v-for="(item, index) in filterOptions"
                :command="item.value"
                :class="{ 'is-selected': value === item.value }"
                :key="index"
                >{{ item.label }}</el-dropdown-item
              >
            </el-dropdown-menu>
          </el-dropdown>
          <span v-else class="filter-toggle-button is-disabled">
            {{ value === 0 ? '且' : '或' }}
          </span>
        </div>
      </div>
      <div class="filter-slot">
        <slot name="content"></slot>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'AndOrBox',
  props: {
    value: {
      type: Number,
      default: 0
    },
    filter: {
      type: Boolean,
      default: true
    },
    showRoot: {
      type: Boolean,
      default: false
    },
    disabled: {
      type: Boolean,
      default: false
    },
    readonly: {
      type: Boolean,
      default: false
    },
    margin: {
      type: [String, Number],
      default: 0
    }
  },
  data() {
    return {
      filterOptions: [
        {
          label: '且',
          value: 0
        },
        {
          label: '或',
          value: 1
        }
      ]
    }
  },
  methods: {
    handleToggle(e) {
      this.$emit('change', e)
    }
  }
}
</script>

<style lang="scss" scoped>
.el-dropdown-menu__item {
  &.is-selected {
    color: #409eff;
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
      border-color: #dcdfe6;
      border-style: solid;
      border-top-left-radius: 4px;
      border-bottom-left-radius: 4px;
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
        border-radius: 4px;
        user-select: none;
        cursor: pointer;
        i {
          font-size: 8px;
        }
        &.is-disabled {
          border: 1px solid rgba(217, 217, 217, 0.6);
          background-color: #f5f7fa;
          box-shadow: 0 0 0 1px #e4e7ed inset;
          color: #c0c4cc;
          cursor: not-allowed;
        }
      }
    }
  }
}
</style>