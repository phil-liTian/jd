<template>
  <transition name="fade">
    <div class="loading-box">
      <span class="loading-area"></span>
      <p class="loading-text">查询中...</p>
    </div>
  </transition>
</template>
<script>
export default {
  name: "LoadingArea",
};
</script>
<style  lang="scss">
@keyframes rotating {
  0% {
    transform: rotate(0deg);
  }

  to {
    transform: rotate(1turn);
  }
}
.loading-box {
  position: absolute;
  top: 150px;
  left: 50%;
  z-index: 30;
  margin-left: -30px;
  text-align: center;

  .loading-area {
    display: inline-block;
    width: 62px;
    height: 35px;
    background: url(../../assets/loading.png) center center no-repeat;
    background-size: 31px 31px;
    color: #3a8ee6;
    animation: rotating 2s linear infinite;
  }
  .loading-text {
    font-size: 14px;
    color: #909399;
  }
}
</style>