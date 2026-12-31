<template>
  <div class="sumary-box">
    <div class="sumary-topitem">
      <slot></slot>
    </div>
  </div>
</template>

<script lang="ts" setup></script>

<style lang="scss" scoped>
.sumary-box {
  padding-top: 20px;
  flex: 1;

  .sumary-topitem {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-around;
  }
}
</style>
