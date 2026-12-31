<template>
  <el-form-item :prop="'conditions.' + index + '.operator'">
    <el-select class="auto-width" v-model="showrow.operator" placeholder="请选择">
      <el-option
        v-for="ope in operators"
        :key="ope.code"
        :label="ope.name"
        :value="ope.code"
      ></el-option>
    </el-select>
    <slot name="operate"></slot>
  </el-form-item>
</template>

<script>
export default {
  name: "BoolFilter",
  props: {
    operators: {
      type: Array,
      default: function() {
        return [];
      }
    },
    value: {
      type: Object,
      default: function() {
        return {};
      }
    },
    index: {
      type: Number,
      default: 0
    },
    disabled: {
      type: Boolean,
      default: false
    }
  },
  computed: {
    showrow: {
      get() {
        return this.value;
      },
      set(value) {
        this.$emit("update:value", value);
      }
    }
  }
};
</script>
