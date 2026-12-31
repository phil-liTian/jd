<template>
  <el-select
    v-model="selectedValue"
    placeholder="请选择项目"
    clearable
    filterable
    :filter-method="filterMethod"
    :loading="loading"
    :disabled="disabled"
    @change="handleChange"
    @clear="handleClear"
    @visible-change="handleVisibleChange"
  >
    <el-option
      v-for="item in projectOptions"
      :key="item.value"
      :label="'['+item.value+'] '+item.label"
      :value="item.value"
    />
  </el-select>
</template>

<script>
import { getmallList } from '@/api/common'

export default {
  name: 'SelectProject',
  props: {
    value: {
      type: [String, Number],
      default: ''
    },
    disabled: {
      type: Boolean,
      default: false
    },
    autoLoad: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      selectedValue: this.value,
      projectOptions: [],
      allProjectOptions: [],
      loading: false
    }
  },
  watch: {
    value: {
      handler(newVal) {
        this.selectedValue = newVal
      },
      immediate: true
    },
    selectedValue(newVal) {
      this.$emit('input', newVal)
      this.$emit('change', newVal)
    }
  },
  created() {
    if (this.autoLoad) {
      this.loadProjectOptions()
    }
  },
  methods: {
    /**
     * 加载项目选项
     */
    async loadProjectOptions() {
      this.loading = true
      try {
        const response = await getmallList({})
        const data = response.d?.data || response.data || []
        
        this.allProjectOptions = data.map(item => ({
          label: item.mallName || item.name,
          value: item.mallId || item.id
        }))
        this.projectOptions = this.allProjectOptions
      } catch (error) {
        console.error('加载项目列表失败', error)
        this.$message.error('加载项目列表失败')
        this.projectOptions = []
        this.allProjectOptions = []
      } finally {
        this.loading = false
      }
    },

    /**
     * 处理选择变化
     */
    handleChange(value) {
      const selectedItem = this.projectOptions.find(item => item.value === value)
      this.$emit('change-complete', {
        value,
        label: selectedItem ? selectedItem.label : ''
      })
    },

    /**
     * 处理清空
     */
    handleClear() {
      // 清空时重置显示所有选项
      this.projectOptions = this.allProjectOptions
      this.$emit('clear')
    },

    /**
     * 自定义过滤方法 - 支持通过label或value模糊搜索
     * @param {string} query - 搜索关键词
     */
    filterMethod(query) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', query)
      if (query !== '') {
        this.projectOptions = this.allProjectOptions.filter(item => {
          const label = String(item.label).toLowerCase()
          const value = String(item.value).toLowerCase()
          const keyword = query.toLowerCase()
          return label.indexOf(keyword) > -1 || value.indexOf(keyword) > -1
        })
      } else {
        // 当搜索关键词为空时，重置显示所有选项
        this.projectOptions = this.allProjectOptions
      }
    },

    /**
     * 处理下拉列表显示/隐藏
     * @param {boolean} visible - 是否显示
     */
    handleVisibleChange(visible) {
      if (visible) {
        // 当下拉列表展开时，重置筛选条件显示所有选项
        this.projectOptions = this.allProjectOptions
      }
    },

    /**
     * 刷新项目列表
     */
    refresh() {
      this.loadProjectOptions()
    }
  }
}
</script>

<style lang="scss" scoped>
/* 可以在这里添加自定义样式 */
.el-select{
  width: 100%;
}
</style>