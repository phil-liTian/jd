<template>
  <view class="w-picker-view">
    <picker-view class="d-picker-view" :indicator-style="itemHeight" :value="pickVal" @change="handleChange">
      <picker-view-column>
        <view v-for="(item, index) in normalizedOptions" :key="index" class="w-picker-item" :style="pickerItemStyle">
          {{ item[labelKey] }}
        </view>
      </picker-view-column>
    </picker-view>
  </view>
</template>

<script>
  /**
   * SelectorPicker 选择器组件
   *
   * 用于单列选择的 picker 组件，支持自定义字段映射和两种选择模式。
   *
   * @example
   * <selector-picker
   *   :options="[{ label: '选项1', value: 1 }, { label: '选项2', value: 2 }]"
   *   :value="1"
   *   default-type="value"
   *   :default-props="{ label: 'label', value: 'value' }"
   *   @change="handleChange"
   * />
   *
   * @emit change - 选择变化时触发，返回 { result, value, obj }
   */
  export default {
    name: 'SelectorPicker',

    props: {
      // picker-view 的指示器样式
      itemHeight: {
        type: String,
        default: 'height: 50px;',
      },
      // 选项数据源，支持数组或对象
      options: {
        type: [Array, Object],
        default: () => [],
      },
      // 当前选中的值，可以是 label 或 value，取决于 defaultType
      value: {
        type: [String, Array, Number],
        default: '',
      },
      // 默认值类型：'label' 表示 value 传入的是 label，'value' 表示传入的是 value
      defaultType: {
        type: String,
        default: 'label',
      },
      // 字段映射配置
      defaultProps: {
        type: Object,
        default: () => ({
          label: 'label',
          value: 'value',
        }),
      },
      // 是否显示选择器
      visible: {
        type: Boolean,
        default: false,
      },
    },

    data() {
      return {
        // 当前选中的索引
        pickVal: [0],
        // picker-item 的样式
        pickerItemStyle: 'height: 100rpx; line-height: 100rpx',
      }
    },

    computed: {
      // label 字段的键名
      labelKey() {
        return this.defaultProps?.label || 'label'
      },

      // value 字段的键名
      valueKey() {
        return this.defaultProps?.value || 'value'
      },

      // 标准化后的选项数组，确保始终返回数组格式
      normalizedOptions() {
        if (Array.isArray(this.options)) {
          return this.options
        }
        return []
      },

      // 是否基于 value 进行选择（defaultType === valueKey）
      isValueBasedSelection() {
        return this.defaultType === this.valueKey
      },
    },

    watch: {
      // 监听 value 变化，重新初始化选择器
      value: {
        handler() {
          this.initPicker()
        },
        immediate: true,
      },
      // 监听 options 变化，重新初始化选择器
      options: {
        handler() {
          this.initPicker()
        },
        immediate: true,
      },
      // 监听 visible 变化，显示时重新初始化选择器
      visible: {
        handler(newVal) {
          if (newVal) {
            this.initPicker()
          }
        },
        immediate: true,
      },
    },

    methods: {
      /**
       * 初始化选择器
       * 根据 value 查找对应的选项索引，并触发 change 事件
       */
      initPicker() {
        // 数据为空时不处理
        if (!this.normalizedOptions.length) {
          return
        }

        const selectedIndex = this.findSelectedIndex()
        this.pickVal = [selectedIndex]
        this.emitChangeFromInit(selectedIndex)
      },

      /**
       * 根据 value 查找选项索引
       * @returns {number} 找到的索引，未找到返回 0
       */
      findSelectedIndex() {
        // 无值时默认选中第一项
        if (!this.value) {
          return 0
        }

        // 根据 defaultType 决定用哪个字段进行匹配
        const searchKey = this.isValueBasedSelection ? this.valueKey : this.labelKey
        const index = this.normalizedOptions.findIndex((item) => item[searchKey] === this.value)

        // 未找到时默认选中第一项
        return index >= 0 ? index : 0
      },

      /**
       * 初始化时触发 change 事件
       * 根据 defaultType 返回不同的数据格式
       * @param {number} index - 选中的索引
       */
      emitChangeFromInit(index) {
        const options = this.normalizedOptions
        const selectedItem = options[index] || options[0]
        const firstItem = options[0]

        if (!selectedItem) {
          return
        }

        if (this.isValueBasedSelection) {
          // 当 defaultType 为 value 时：
          // - result: 选中项的 label
          // - value: 原始传入的 value，或第一项的 label（兜底）
          this.$emit('change', {
            result: selectedItem[this.labelKey],
            value: this.value || firstItem[this.labelKey],
            obj: selectedItem,
          })
        } else {
          // 当 defaultType 为 label 时：
          // - result: 原始传入的 label，或第一项的 label（兜底）
          // - value: 选中项的 value
          this.$emit('change', {
            result: this.value || firstItem[this.labelKey],
            value: selectedItem[this.valueKey],
            obj: selectedItem,
          })
        }
      },

      /**
       * 处理用户滚动选择事件
       * @param {Object} e - picker-view 的 change 事件对象
       */
      handleChange(e) {
        const newIndex = e.detail.value[0]

        // 边界检查：索引无效时忽略
        if (newIndex == null || newIndex >= this.normalizedOptions.length) {
          return
        }

        this.pickVal = [newIndex]
        this.emitChangeFromPicker(newIndex)
      },

      /**
       * 用户手动选择时触发 change 事件
       * 始终返回标准的 label 和 value
       * @param {number} index - 选中的索引
       */
      emitChangeFromPicker(index) {
        const options = this.normalizedOptions
        const selectedItem = options[index]

        if (!selectedItem) {
          return
        }

        this.$emit('change', {
          result: selectedItem[this.labelKey],
          value: selectedItem[this.valueKey],
          obj: selectedItem,
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-picker.scss';
</style>
