<template>
  <div class="singleDatatimebox" :class="{ isfocus: isfocus }">
    <el-date-picker
      v-model="datetime"
      type="date"
      size="small"
      :editable="false"
      :clearable="false"
      placeholder="选择日期"
      value-format="YYYY-MM-DD"
      @focus="focus"
      @blur="blur"
      @change="timechange"
    >
    </el-date-picker>
    <i :class="isfocus ? 'el-icon-arrow-up' : 'el-icon-arrow-down'"></i>
  </div>
</template>
<script>
export default {
  props: ['propDate'],
  data() {
    return {
      datatimevisible: false,
      datetime: '',
      isfocus: false,
    }
  },
  created() {
    this.init()
  },
  methods: {
    init() {
      const copy = JSON.parse(JSON.stringify(this.propDate))
      this.datetime = copy.start
    },
    timeClick() {
      this.datatimevisible = true
    },
    focus() {
      this.isfocus = true
    },
    blur() {
      this.isfocus = false
    },
    timechange(item) {
      const t = {
        start: item,
        mode: 'Absolute',
        end: item,
      }
      this.$emit('timechange', t)
    },
  },
}
</script>

<style lang="scss" scoped>
.singleDatatimebox {
  width: 100px;
  cursor: pointer;
  position: relative;

  :deep(.el-date-editor) {
    width: 100%;
    cursor: pointer;
    .el-input__inner {
      border: none !important;
      padding: 0;
    }
    .el-input__prefix,
    .el-input__suffix {
      display: none;
    }
  }
  .el-icon-arrow-down,
  .el-icon-arrow-up {
    position: absolute;
    right: 6px;
    top: 8px;
    pointer-events: none;
    cursor: pointer;
  }
}
</style>
