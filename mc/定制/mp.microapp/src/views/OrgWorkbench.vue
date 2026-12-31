<template>
  <div class="workbench-page">
    <div class="workbench-header">
      <h1 class="header-title">工作台</h1>
    </div>
    <div class="workbench-content">
      <div class="platform-section">
        <h3 class="section-title">平台入口</h3>
        <div class="platform-grid">
          <div
            v-for="item in platforms"
            :key="item.name"
            class="platform-item"
            @click="handleClick(item)"
          >
            <div class="platform-icon" :style="{ background: item.bgColor }">
              <span class="icon-text">{{ item.icon }}</span>
            </div>
            <span class="platform-name">{{ item.name }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import config from '@/utils/config'

interface PlatformItem {
  name: string
  icon: string
  bgColor: string
  url: string
}

const origin = window.location.origin
const platforms: PlatformItem[] = [
  {
    name: '运营平台',
    icon: '运',
    bgColor: 'linear-gradient(135deg, #36a3f7 0%, #1e88e5 100%)',
    url: `${origin}/a/home/mall/mallmanage/malllist`,
  },
  {
    name: '云CRM',
    icon: '云',
    bgColor: 'linear-gradient(135deg, #36a3f7 0%, #1e88e5 100%)',
    url: `${config.userMp}/MallGroup/List?appID=16&groupID=1`,
  },
]

const handleClick = (item: PlatformItem) => {
  window.open(item.url, '_blank')
}
</script>

<style scoped lang="scss">
.workbench-page {
  min-height: 100vh;
  background: #f5f7fa;
}

.workbench-header {
  background: linear-gradient(90deg, #1890ff 0%, #36a3f7 100%);
  padding: 20px 30px;

  .header-title {
    color: #fff;
    font-size: 22px;
    font-weight: bold;
    margin: 0;
  }
}

.workbench-content {
  padding: 20px 30px;
}

.platform-section {
  background: #fff;
  border-radius: 4px;
  padding: 24px;
  border-left: 3px solid #1890ff;

  .section-title {
    font-size: 16px;
    color: #333;
    margin: 0 0 24px 0;
    font-weight: normal;
  }
}

.platform-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 30px;
}

.platform-item {
  display: flex;
  align-items: center;
  cursor: pointer;
  transition: opacity 0.3s;

  &:hover {
    opacity: 0.8;
  }

  .platform-icon {
    width: 56px;
    height: 56px;
    border-radius: 12px;
    display: flex;
    align-items: center;
    justify-content: center;
    margin-right: 12px;
    box-shadow: 0 2px 8px rgba(24, 144, 255, 0.3);

    .icon-text {
      color: #fff;
      font-size: 18px;
      font-weight: bold;
    }
  }

  .platform-name {
    font-size: 14px;
    color: #333;
  }
}
</style>
