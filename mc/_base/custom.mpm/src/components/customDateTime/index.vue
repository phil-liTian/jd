<template>
  <el-date-picker
    v-model="datebeginend"
    @change="datetimeChange"
    type="datetimerange"
    range-separator="至"
    start-placeholder="开始日期"
    end-placeholder="结束日期"
    :style="`width:${width}px`"
    :default-time="['00:00:00', '23:59:59']"
  >
  </el-date-picker>
</template>

<script>
export default {
  name: "custom-datetime",
  data() {
    return {
      datebeginend: null
    };
  },
  props: {
    value: {
      type: Object,
      default: null
    },
    beginKey: {
      type: String,
      default: null
    },
    endKey: {
      type: String,
      default: null
    },
    width: {
      type: Number,
      default: () => {
        return 400;
      }
    }
  },
  methods: {
    datetimeChange(val) {
      if (val) {
        this.value[this.beginKey] = val[0];
        this.value[this.endKey] = val[1];
      }
    },
    setVal(val) {
      this.datebeginend = val;
    }
  }
};
</script>
<style scoped  >
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: 370px;
}
</style>>
