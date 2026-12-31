<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <span class="text-btn act" @click="goBack"><i class="el-icon-back"></i>返回列表</span>
      </div>
      <div class="mg-con-box">
        <category-config />
      </div>
    </div>
  </div>
</template>

<script>
import CategoryConfig from './categoryConfig.vue'

export default {
  name: 'XTDServiceCategory',
  components: { CategoryConfig },
  methods: {
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/service/index', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
</style>
