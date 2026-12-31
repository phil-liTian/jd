<template>
  <div id="app">
    <router-view />
  </div>
</template>

<script>
export default {
  name: 'App',
}
</script>
<style>
/* 隐藏弹层头部“年”字样 */
.month-day-only .el-date-picker__header-label:nth-of-type(1){
  display: none;
}
.month-day-only .el-date-picker__header-label:nth-of-type(2) {
  margin-left: 0;
}

/* .month-day-only .el-date-picker__next-btn:nth-of-type(1){
  display: none;
} */

.month-day-only .el-picker-panel__icon-btn:nth-of-type(1){
  display: none;
}
.month-day-only .el-picker-panel__icon-btn:nth-of-type(3){
  display: none;
}
</style>