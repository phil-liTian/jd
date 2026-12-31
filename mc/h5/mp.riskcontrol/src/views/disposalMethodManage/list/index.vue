<template>
  <div class="page-container">
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
      <div class="dis_flex_center">
        <el-popover placement="bottom-end" trigger="hover" popper-class="risk-popover">
          <div class="risk-table-container">
            <risk-detail-pop showSuggest></risk-detail-pop>
          </div>
          <template #reference>
            <el-icon><Warning /></el-icon>
          </template>
        </el-popover>
      </div>
    </div>

    <div class="page-body">
      <div class="tabs-container">
        <div class="tabs-header">
          <div
            v-for="tab in tabs"
            :key="tab.value"
            :class="['tab-item', { active: activeTab === tab.value }]"
            @click="handleTabChange(tab.value)"
          >
            {{ tab.label }}
          </div>
        </div>
        <div class="tabs-content">
          <div class="iframe-container" v-if="checkHasAuth(activeTab)" v-loading="iframeLoading">
            <iframe
              :src="getIframeUrl(activeTab)"
              frameborder="0"
              border="0"
              style="width: 100%; height: calc(100vh - 230px); overflow-y: auto"
              class="iframe-content"
              @load="handleIframeLoad"
            ></iframe>
          </div>
          <template v-else><el-empty description="暂无权限" /></template>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
  import { ref, reactive, onMounted, getCurrentInstance } from 'vue';
  import { useRoute } from 'vue-router';
  import { Warning } from '@element-plus/icons-vue';
  import config from '@/utils/config';

  defineOptions({
    name: 'DisposalMethodManageList',
  });

  const route = useRoute();

  const { proxy } = getCurrentInstance() as any;
  const mallID = ref(route.query.mallID);

  // Tab 配置
  const tabs = reactive([
    {
      label: '会员',
      value: 'MEMBER',
      url: `${config.LOCAL}/a/commpage/risk?mallID=${mallID.value}&riskType=member`,
      hasAuth: true,
    },
    {
      label: '停车场',
      value: 'PARK',
      url: `${config.LOCAL}/a/commpage/risk?mallID=${mallID.value}&riskType=park`,
      hasAuth: true,
    },
    {
      label: 'AI票据',
      value: 'AI_TICKET',
      url: `${config.LOCAL}/a/commpage/risk?mallID=${mallID.value}&riskType=ai_ticket`,
      hasAuth: proxy.checkPermission([
        {
          appId: '5',
          permissions: [proxy.qyPermisstion.MallRiskControlConfigDetail],
        },
      ]),
    },
  ]);

  const activeTab = ref(route.query.businessType || 'MEMBER');
  const iframeLoading = ref(false);

  // Tab 切换处理
  const handleTabChange = (value: string) => {
    activeTab.value = value;
    // 切换tab时显示loading
    if (checkHasAuth(value)) {
      iframeLoading.value = true;
    }
  };

  // iframe加载完成处理
  const handleIframeLoad = () => {
    iframeLoading.value = false;
  };

  // 获取 iframe URL（此处需根据实际配置返回对应URL）
  const getIframeUrl = (tabValue: string): string => {
    const tab = tabs.find(item => item.value === tabValue);
    return tab?.url;
  };

  const checkHasAuth = (tabValue: string): string => {
    const tab = tabs.find(item => item.value === tabValue);
    return tab?.hasAuth;
  };

  onMounted(() => {
    // 初始加载时显示loading
    iframeLoading.value = true;
  });
</script>

<style lang="scss" scoped>
  .tabs-container {
    display: flex;
    flex-direction: column;
    height: 100%;
  }

  .tabs-header {
    display: flex;
    border-bottom: 1px solid #e8e8e8;
    background: #fff;
  }

  .tab-item {
    padding: 16px 24px;
    cursor: pointer;
    font-size: 14px;
    color: #666;
    transition: all 0.3s;
    position: relative;

    &:hover {
      color: #1890ff;
    }

    &.active {
      color: #1890ff;
      font-weight: 500;

      &::after {
        content: '';
        position: absolute;
        bottom: -1px;
        left: 0;
        right: 0;
        height: 2px;
        background: #1890ff;
      }
    }
  }

  .tabs-content {
    flex: 1;
    overflow: hidden;
    background: #fff;
  }

  .iframe-container {
    width: 100%;
    height: 100%;
    position: relative;
  }

  .iframe-content {
    width: 100%;
    height: 100%;
    border: none;
  }
</style>
