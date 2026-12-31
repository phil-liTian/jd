<template>
  <div class="CustomvagueInput">
    <el-input :disabled="disabled" v-model="inputval" @input="vagueInputkeyup" :placeholder="placeholder"></el-input>
    <ul class="Options" v-if="shopOption && Options.length">
      <li
        v-for="item in Options"
        :key="item[OptionValue]"
        @click="OptionClick(item)"
        class="Option"
      >
        {{ item[OptionKey] }}
      </li>
    </ul>
  </div>
</template>

<script>
export default {
  name: "CustomvagueInput",
  data() {
    return {
      inputval: null,
      shopOption: false
    };
  },
  props: {
    value: {
      default: null
    },
    placeholder: {
      type: String,
      default: null
    },
    Options: {
      type: Array,
      default: []
    },
    OptionKey: {
      type: String,
      default: "Key"
    },
    OptionValue: {
      type: String,
      default: "Value"
    },
    disabled:{
      type:Boolean,
      default:false
    }
  },
  computed: {},
  watch: {
    value() {
      this.inputval = this.value;
    }
  },
  created() {
    this.inputval = this.value;
  },
  methods: {
    OptionClick(item) {
      this.$emit("SelctItem", item);
      this.shopOption = false;
    },
    vagueInputkeyup() {
      this.$emit("keyup", this.inputval);
      this.shopOption = true;
    }
  },
  mounted: function () {}
};
</script>
<style lang="scss" scoped >
.CustomvagueInput {
  .Options {
    .Option:hover {
      border-color: blue;
      border: 1px outset;
    }
  }
}
</style>>
