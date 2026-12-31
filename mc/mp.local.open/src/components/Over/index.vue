<template>
  <div class="game-over">
    <i class="el-icon-success"></i>
    <p>{{ text }}</p>
  </div>
</template>
<script>
export default {
  props: {
    text: {
      type: String,
      default: "完成"
    }
  },
  data() {
    return {};
  }
};
</script>
<style lang="scss" scoped>
.game-over {
  text-align: center;
  font-size: 28px;
  .el-icon-success {
    color: #67c23a;
    font-size: 40px;
  }
}
</style>
