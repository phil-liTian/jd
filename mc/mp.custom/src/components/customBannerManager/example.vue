<template>
  <div class="banner-manager-example">
    <h2>轮播图管理组件示例Test</h2>
    
    <!-- 示例1: 基础轮播图管理 -->
    <el-card class="example-card">
      <div slot="header">
        <span>基础轮播图管理</span>
      </div>
      <custom-banner-manager 
        v-model="bannerList1"
        :recommended-size="{ width: 750, height: 1020 }"
        @change="handleBannerChange"
      />
    </el-card>

    <!-- 示例2: 带加载状态的轮播图管理 -->
    <el-card class="example-card">
      <div slot="header">
        <span>带加载状态的轮播图管理</span>
        <el-button 
          style="float: right; padding: 3px 0" 
          type="text"
          @click="toggleLoading"
        >
          {{ loading ? '停止加载' : '模拟加载' }}
        </el-button>
      </div>
      <custom-banner-manager 
        v-model="bannerList2"
        :loading="loading"
        :recommended-size="{ width: 750, height: 350 }"
      />
    </el-card>

    <!-- 数据预览 -->
    <el-card class="example-card">
      <div slot="header">
        <span>当前轮播图数据</span>
      </div>
      <pre class="data-preview">{{ JSON.stringify(bannerList1, null, 2) }}</pre>
    </el-card>
  </div>
</template>

<script>
import customBannerManager from './index.vue'

export default {
  name: 'banner-manager-example',
  components: {
    customBannerManager
  },
  data() {
    return {
      loading: false,
      bannerList1: [
        {
          Title: '新品上市',
          Photo: 'https://example.com/banner1.jpg',
          SystemDesc: '跳转到新品详情页',
          Url: 'https://example.com/new-product',
          SystemId: 'sys001'
        },
        {
          Title: '限时优惠',
          Photo: 'https://example.com/banner2.jpg',
          SystemDesc: '跳转到优惠活动页',
          Url: 'https://example.com/promotion',
          SystemId: 'sys002'
        }
      ],
      bannerList2: []
    }
  },
  methods: {
    handleBannerChange(newBannerList) {
      console.log('轮播图数据变更:', newBannerList)
      this.$message.success('轮播图数据已更新')
    },
    
    toggleLoading() {
      this.loading = !this.loading
      if (this.loading) {
        setTimeout(() => {
          this.loading = false
        }, 3000)
      }
    }
  }
}
</script>

<style lang="scss" scoped>
.banner-manager-example {
  padding: 20px;
  
  .example-card {
    margin-bottom: 20px;
    
    &:last-child {
      margin-bottom: 0;
    }
  }
  
  .data-preview {
    background-color: #f5f7fa;
    padding: 15px;
    border-radius: 4px;
    font-size: 12px;
    line-height: 1.5;
    max-height: 300px;
    overflow-y: auto;
  }
}
</style>