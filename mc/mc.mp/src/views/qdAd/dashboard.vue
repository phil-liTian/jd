<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <Dashboard :mode="mode" :project-id="projectId" />
    </div>

  </div>
</template>

<script>
import Dashboard from './components/Dashboard.vue'

export default {
  name: 'QdAdDashboardPage',
  components: {
    Dashboard
  },
  computed: {
    mode() {
      // 根据路由参数判断模式
      // 如果有 projectId 参数，则为项目层模式
      return 'project'
    },
    projectId() {
      // 获取路由中的 projectId 参数
      return this.$route.params.projectId || null
    }
  }
}
</script>

<style lang="scss" scoped>
.app-container {
}
</style>