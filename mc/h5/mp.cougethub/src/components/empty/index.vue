<template>
  <transition name="fade">
    <div class="empty-box">
      <span class="empty-area"></span>
      <span class="empty-text">暂无数据</span>
    </div>
  </transition>
</template>
<script>
export default {
  name: "EmptyArea",
};
</script>
<style scoped lang="scss">
.empty-box {
  text-align: center;
  padding-top: 150px;
  .empty-area {
    display: block;
    width: 104px;
    height: 83px;
    margin: 0 auto;
    background: url(../../assets/empty.png) center center no-repeat;
    background-size: cover;
  }
  .empty-text {
    color: #909399;
  }
}
</style>