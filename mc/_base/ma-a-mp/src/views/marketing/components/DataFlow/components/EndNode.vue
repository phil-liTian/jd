<template>
  <div class="end-node">
    <div class="end-node-inner">
      <span class="iconfont icon-end"></span>
    </div>
    <div class="end-node-text">结束</div>
  </div>
</template>

<script setup lang="ts"></script>

<style lang="scss" scoped>
.end-node {
  width: 40px;
  .end-node-inner {
    width: 40px;
    height: 40px;
    background: #fff;
    border: 1px solid rgba(217, 224, 237, 1);
    border-radius: 8px;
    text-align: center;
    .iconfont {
      font-size: 24px;
      color: #7389a7;
    }
  }
  .end-node-text {
    font-size: 12px;
    color: #7389a7;
    text-align: center;
    margin-top: 5px;
  }
}
</style>
