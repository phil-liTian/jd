<template>
  <div>
    <el-popover placement="right" width="560" trigger="click" popper-class="popover_400">
      <el-checkbox v-model="checkedall" :indeterminate="isIndeterminate" @change="selectedAll(checkedall)">全选</el-checkbox>
      <div style="margin: 8px 0;"></div>
      <el-checkbox-group v-model="stateCodes" @change="handleNodeClick">
        <el-checkbox v-for="item in data" :label="item.code" :key="item.code">{{ item.name }}</el-checkbox>
      </el-checkbox-group>
      <span slot="reference">
        共{{ count }}个
        <i class="el-icon-caret-bottom icon" />
      </span>
    </el-popover>
  </div>
</template>
<script>
export default {
  props: {
    codes: {
      type: Array,
      default: function() {
        return []
      },
    },
    data: {
      type: Array,
      default: function() {
        return []
      },
    },
  },
  data() {
    return {
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      count: 0,
      checkedall: false,
      isIndeterminate: false,
      stateCodes: [],
      allCodes: [],
    }
  },
  created() {
    this.stateCodes.push(...this.codes)
    this.allCodes = this.data.map(x => x.code)
    this.updateState()
  },
  methods: {
    selectedAll(checkedall) {
      this.checkedall = checkedall
      this.stateCodes = checkedall ? [...this.allCodes] : []
      this.updateState()
      this.$emit('updateCodes', this.stateCodes)
    },

    handleNodeClick(value) {
      this.updateState()
      this.$emit('updateCodes', this.stateCodes)
    },
    updateState() {
      this.checkedall = this.allCodes.every(x => this.stateCodes.includes(x))
      this.isIndeterminate = this.stateCodes.length > 0 && !this.checkedall
      this.count = this.stateCodes.length
    },
  },
}
</script>
<style scoped lang="scss">
.icon {
  cursor: pointer;
}
.el-checkbox {
  width: 260px;
  margin-right: 0px;
}
</style>
