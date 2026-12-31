<template>
  <div class="page-main home-view">
    <div class="page-content">
      <pageTitle />
      
      <div class="modules-section">
        <div v-for="module in filteredModules" :key="module.title" class="module-block">
          <h2 class="module-title">{{ module.title }}</h2>
          <el-row :gutter="24" class="features-row">
            <el-col
              :xs="24"
              :sm="12"
              :md="8"
              :lg="6"
              :xl="4"
              v-for="feature in module.features"
              :key="feature.name"
              class="feature-col"
            >
              <div class="feature-card" @click="navigateTo(feature.route)">
                <div class="card-content">
                  <span class="feature-name">{{ feature.name }}</span>
                  <span class="feature-arrow">
                    <i class="iconfont icon-arrow-right"></i>
                  </span>
                </div>
                <div class="card-hover-mask"></div>
              </div>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

const modules = [
  {
    title: '标注平台',
    features: [
      {
        name: '识别数据集',
        route: { name: 'datasetReceiptList' },
        permission: 'MC_RECEIPT_LIST'
      },
      {
        name: '检测数据集',
        route: { name: 'datasetDetectList' },
        permission: 'MC_DETECT_LIST'
      },
      {
        name: '商品明细数据集',
        route: { name: 'datasetGoodsList' },
        permission: 'MC_GOODS_LIST'
      },
      {
        name: '模型管理',
        route: { name: 'modelList' },
        permission: 'MC_DETECT_MODEL'
      }
    ]
  },
  {
    title: '配置中心',
    features: [
      {
        name: '第三方授权配置',
        route: { name: 'contractList' },
        permission: 'Mc_MallConfigList'
      },
      {
        name: '票据黑名单',
        route: { name: 'blacklistList' },
        permission: 'MC_RECEIPT_BLACKLIST_QUERY'
      },
      {
        name: 'Apollo配置',
        route: { name: 'apolloList' },
        permission: 'UPDATE_APOLLO_CONFIG'
      }
    ]
  },
   {
    title: '票据识别',
    features: [
      {
        name: '在线票据识别',
        route: { name: 'receiptRecognitionList' },
        permission: 'MC_ONLINE_IDENTIFY'
      },
      {
        name: '离线票据识别',
        route: { name: 'offlineRecognize' },
        permission: 'MC_OFFLINE_IDENTIFY_FORM'
      },
      {
        name: '标注识别单',
        route: { name: 'markorderDiscernList' },
        permission: 'MC_MARK_DISCERN_ORDER_LIST'
      },
    ]
  },
]

const filteredModules = computed(() => {
  return modules
    .map(module => ({
      ...module,
      features: module.features.filter(feature => globalStore.checkPermission(feature.permission))
    }))
    .filter(module => module.features.length > 0)
})

const navigateTo = (route: any) => {
  router.push(route)
}
</script>

<style lang="scss" scoped>
.modules-section {
  margin-top: 50px;
}

.module-block {
  .module-title {
    font-size: 22px;
    font-weight: 600;
    color: #303133;
    border-bottom: 2px solid #409eff;
    display: inline-block;
  }

  .features-row {
    margin-top: 20px;
  }
}

.feature-col {
  margin-bottom: 24px;
}

.feature-card {
  position: relative;
  background: #ffffff;
  border-radius: 12px;
  height: 140px;
  cursor: pointer;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05), 0 2px 4px -1px rgba(0, 0, 0, 0.03);
  overflow: hidden;
  border: 1px solid rgba(0, 0, 0, 0.02);
  display: flex;
  align-items: center;
  justify-content: center;

  // 悬停效果
  &:hover {
    transform: translateY(-4px);
    box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
    border-color: rgba(64, 158, 255, 0.2); 

    .feature-name {
      color: #409eff;
    }
    
  }

  .card-content {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    z-index: 2;
    padding: 0 20px;
    text-align: center;
  }

  .feature-name {
    font-size: 18px;
    font-weight: 500;
    color: #303133;
    letter-spacing: 0.5px;
    transition: color 0.3s ease;
  }
}
</style>
