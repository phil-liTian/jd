<template>
  <fragment>
    <el-form-item :prop="'conditions.' + index + '.operator'">
      <el-select
        class="auto-width"
        v-model="showrow.operator"
        placeholder="请选择"
        @change="handleChange"
      >
        <el-option
          v-for="ope in operators"
          :key="ope.code"
          :label="ope.name"
          :value="ope.code"
        ></el-option>
      </el-select>
    </el-form-item>

    <el-form-item>
      <el-input
        style="width: 88px"
        v-model.trim="showrow.values[0]"
        v-input.int
        @blur="handleBlur1"
        clearable
      ></el-input>
      <template v-if="['inrange'].includes(showrow.operator)">
        &nbsp;~&nbsp;
        <el-input
          style="width: 88px"
          v-model.trim="showrow.values[1]"
          v-input.int
          @blur="handleBlur2"
          clearable
        ></el-input>
      </template>
      <slot name="operate"></slot>
    </el-form-item>
  </fragment>
</template>

<script>
import { Fragment } from "vue-fragment";

export default {
  name: "DoubleFilter",
  components: {
    Fragment
  },
  props: {
    inBI: {
      type: Boolean,
      default: false
    },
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
  },
  methods: {
    handleChange(e) {
      if (e === "inrange") {
        this.showrow.values = ["", ""];
      } else {
        this.showrow.values = [];
      }
    },
    handleBlur1() {
      if (this.showrow.values.length > 1 && this.showrow.values[1] !== "") {
        if (+this.showrow.values[0] > +this.showrow.values[1]) {
          this.showrow.values[0] = "";
        }
      }
    },
    handleBlur2() {
      if (this.showrow.values.length > 1) {
        if (+this.showrow.values[1] < +this.showrow.values[0] && this.showrow.values[0] !== "") {
          this.showrow.values[1] = "";
        }
      }
    }
  }
};
</script>