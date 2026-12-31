<template>
  <div class="banner-manager-test">
    <div class="test-header">
      <h1>轮播图管理组件测试</h1>
      <el-button type="primary" @click="goBack">返回</el-button>
    </div>

    <el-row :gutter="20">
      <!-- 左侧：轮播图管理 -->
      <el-col :span="12">
        <el-card>
          <div slot="header">
            <span>轮播图管理</span>
            <el-tag style="float: right" type="info">轮播图数量: {{ bannerList.length }}</el-tag>
          </div>
          <custom-banner-manager 
            v-model="bannerList"
            :recommended-size="{ width: 750, height: 1020 }"
            @change="handleBannerChange"
          />
        </el-card>
      </el-col>

      <!-- 右侧：轮播图预览 -->
      <el-col :span="12">
        <el-card>
          <div slot="header">
            <span>轮播图预览</span>
            <el-button 
              style="float: right; padding: 3px 0" 
              type="text"
              @click="refreshPreview"
            >
              刷新预览
            </el-button>
          </div>
          <div class="preview-container">
            <custom-banner 
              v-if="bannerList.length > 0"
              v-model="bannerList"
              :carousel-height="300"
              :interval="3000"
              show-info
              @banner-click="handleBannerClick"
            />
            <div v-else class="empty-preview">
              <i class="el-icon-picture-outline" style="font-size: 48px; color: #909399;"></i>
              <p>暂无轮播图数据</p>
              <p style="font-size: 12px; color: #909399;">请在左侧添加轮播图</p>
            </div>
          </div>
        </el-card>

        <!-- 数据展示 -->
        <el-card style="margin-top: 20px;">
          <div slot="header">
            <span>轮播图数据</span>
            <el-button 
              style="float: right; padding: 3px 0" 
              type="text"
              @click="copyData"
            >
              复制数据
            </el-button>
          </div>
          <el-input
            type="textarea"
            :value="JSON.stringify(bannerList, null, 2)"
            :rows="10"
            readonly
            placeholder="轮播图数据将在这里显示"
          />
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script>
import customBannerManager from '@/components/customBannerManager/index.vue'
import customBanner from '@/components/customBanner/index.vue'

export default {
  name: 'banner-manager-test',
  components: {
    customBannerManager,
    customBanner
  },
  data() {
    return {
      bannerList: [
        {
          Title: '测试轮播图1',
          Photo: 'https://img1.baidu.com/it/u=123456789,987654321&fm=253&fmt=auto&app=138&f=JPEG?w=750&h=1020',
          SystemDesc: '跳转到测试页面1',
          Url: 'https://example.com/test1',
          SystemId: 'test001'
        },
        {
          Title: '测试轮播图2',
          Photo: 'https://img2.baidu.com/it/u=234567890,876543210&fm=253&fmt=auto&app=138&f=JPEG?w=750&h=1020',
          SystemDesc: '跳转到测试页面2',
          Url: 'https://example.com/test2',
          SystemId: 'test002'
        }
      ]
    }
  },
  methods: {
    goBack() {
      this.$router.back()
    },
    
    handleBannerChange(newBannerList) {
      console.log('轮播图数据变更:', newBannerList)
      this.$message.success('轮播图数据已更新')
    },
    
    handleBannerClick(item) {
      console.log('点击了轮播图:', item)
      this.$message.info(`点击了: ${item.Title}`)
    },
    
    refreshPreview() {
      this.$message.success('预览已刷新')
    },
    
    copyData() {
      const dataStr = JSON.stringify(this.bannerList, null, 2)
      navigator.clipboard.writeText(dataStr).then(() => {
        this.$message.success('数据已复制到剪贴板')
      }).catch(() => {
        this.$message.error('复制失败，请手动复制')
      })
    }
  }
}
</script>

<style lang="scss" scoped>
.banner-manager-test {
  padding: 20px;
  
  .test-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
    
    h1 {
      margin: 0;
      font-size: 24px;
      color: #303133;
    }
  }
  
  .preview-container {
    min-height: 300px;
    background-color: #f5f7fa;
    border-radius: 4px;
    padding: 10px;
    
    .empty-preview {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      height: 280px;
      text-align: center;
      
      p {
        margin: 10px 0 0 0;
        color: #606266;
      }
    }
  }
}
</style>