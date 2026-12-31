<template>
  <div>
    <el-date-picker v-if="useTime" :value-format="cFormat" v-model="datebeginend" @change="datetimeChange" :type="cType"
      range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" :style="`width:100%`" :disabled="disabled"
      :default-time="['00:00:00', '23:59:59']">
    </el-date-picker>

    <el-date-picker v-else v-model="datebeginend" value-format="yyyy-MM-dd" @change="datetimeChange" type="daterange"
      range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" :style="`width:100%`"
      :disabled="disabled">
    </el-date-picker>
  </div>
</template>

<script>
export default {
  name: "custom-datetime",
  data() {
    return {
      datebeginend: null
    };
  },
  computed: {
    datebeginendv2() {
      //console.log(this.value);
      if (this.value[this.beginKey]) {
        this.datebeginend = [this.value[this.beginKey], this.value[this.endKey]];
      } else {
        this.datebeginend = [];
      }
      //console.log(this.datebeginend);
      //console.log([this.value[this.beginKey], this.value[this.endKey]]);
      return [this.value[this.beginKey], this.value[this.endKey]];
    }
  },
  watch: {
    datebeginendv2(newval, oldval) { },
    deep: true,
    immediate: true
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
    },
    disabled: {
      type: Boolean,
      default: false
    },
    cType: {
      type: String,
      default: "datetimerange"
    },
    cFormat: {
      type: String,
      default: "yyyy-MM-dd HH:mm:ss"
    },
    useTime: {
      type: Boolean,
      default: true
    }
  },
  methods: {
    datetimeChange(val) {
      //console.log(val);
      if (val) {
        if (Array.isArray(val)) {
          if (!this.useTime) {
            this.value[this.beginKey] = val[0] + " 00:00:00";
            this.value[this.endKey] = val[1] + " 23:59:59";
          } else {
            this.value[this.beginKey] = val[0];
            this.value[this.endKey] = val[1];
          }
        } else {
          this.value[this.beginKey] = val;
          this.value[this.endKey] = val;
        }
      } else {
        this.value[this.beginKey] = null;
        this.value[this.endKey] = null;
      }
      this.$emit('blur')
    },
    setVal(val) {
      this.datebeginend = val;
    }
  }
};
</script>
<style scoped lang="scss">
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: auto !important;
}

::v-deep.el-date-editor {
  .el-range-input {
    font-size: 13px;
  }

  .el-range-separator {
    font-size: 13px !important;
    width: 4%;
  }
}
</style>