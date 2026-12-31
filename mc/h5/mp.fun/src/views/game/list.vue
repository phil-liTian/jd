<template>
  <div class="app-container">
    <!-- 容器 -->
    <div class="pg-box">
      <div>游戏</div>
      <el-button type="primary" @click="fn">切换商场 10008</el-button>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {}
  },
  methods: {
    fn() {
      this.$router.push({ name: 'MallDemoList1', query: { mallID: '10008' } })
    },
  },
}
</script>

<style></style>
