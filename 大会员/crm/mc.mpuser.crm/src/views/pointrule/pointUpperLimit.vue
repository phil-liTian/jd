<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <pointUpperLimitPart v-bind:showCancel="showCancel"></pointUpperLimitPart>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import pointUpperLimitPart from "./pointUpperLimitPart";
export default {
  name: "pointUpperLimit",
  props: {
    showCancel:{
      type:Boolean,
      default:true,
    },
  },
  components: {
    pointUpperLimitPart
  },
  data() {
    return {};
  },
  created() {},
  mounted() {},
  methods: {}
};
</script>

<style lang="scss" scoped></style>
