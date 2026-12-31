<template>
  <el-date-picker
    v-model="datebeginend"
    @change="datetimeChange"
    type="datetimerange"
    range-separator="至"
    start-placeholder="开始日期"
    end-placeholder="结束日期"
    :style="`width:${width}px`"
    :disabled="disabled"
    format="YYYY-MM-DD HH:mm:ss"
    value-format="YYYY-MM-DD HH:mm:ss"
  >
  </el-date-picker>
</template>

<!-- <script setup lang="ts">
const props = defineProps({
    modelValue: String
})

</script> -->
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
      if (this.modelValue[this.beginKey]) {
        this.datebeginend = [this.modelValue[this.beginKey], this.modelValue[this.endKey]];
      } else {
        this.datebeginend = [];
      }
      return [this.modelValue[this.beginKey], this.modelValue[this.endKey]];
    }
  },
  watch: {
    datebeginendv2(newval, oldval) {},
    deep: true,
    immediate: true
  },
  props: {
    modelValue: {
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
    disabled:{
      type: Boolean,
      default: false
    },
    cType:{
      type:String,
      default:"datetimerange"
    },
    cFormat:{
      type: String,
      default: "yyyy-MM-dd HH:mm:ss"
    }
  },
  methods: {
    datetimeChange(val) {
      if (val) {
        this.modelValue[this.beginKey] = val[0];
        this.modelValue[this.endKey] = val[1];
      } else {
        this.modelValue[this.beginKey] = null;
        this.modelValue[this.endKey] = null;
      }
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