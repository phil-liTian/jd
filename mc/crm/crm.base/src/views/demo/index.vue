<template>
  <div class="demo-shell">
    <el-container class="demo-layout">
      <el-aside width="240px" class="demo-sider">
        <div class="sider-header">
          <div class="brand">
            <div class="brand-logo">CRM</div>
            <div class="brand-text">
              <div class="brand-title">组件演示</div>
              <div class="brand-sub">Base Components</div>
            </div>
          </div>
        </div>
        <div class="sider-body">
          <el-menu
            :default-active="activeKey"
            class="demo-menu"
            @select="handleSelect"
          >
            <el-menu-item-group
              v-for="g in menuGroups"
              :key="g.title"
              :title="g.title"
            >
              <el-menu-item
                v-for="item in g.items"
                :key="item.key"
                :index="item.path"
              >
                <el-icon class="menu-icon"><component :is="item.icon" /></el-icon>
                <span>{{ item.label }}</span>
              </el-menu-item>
            </el-menu-item-group>
          </el-menu>
        </div>
      </el-aside>

      <el-main class="demo-content">
        <router-view />
      </el-main>
    </el-container>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import {
  HomeFilled,
  Menu as MenuIcon,
  FolderOpened,
  Connection,
  Collection,
  Box,
  Picture,
  Edit,
  Document,
  Share,
} from '@element-plus/icons-vue';

const route = useRoute();
const router = useRouter();

const menuGroups = [
  {
    title: '开始',
    items: [
      { key: 'welcome', label: 'Welcome 欢迎', path: '/demo', icon: HomeFilled },
      { key: 'architecture', label: '架构图 Architecture', path: '/demo/architecture', icon: Share },
    ],
  },
  {
    title: '基础组件',
    items: [
      { key: 'menu', label: 'JDMenu 导航菜单', path: '/demo/menu', icon: MenuIcon },
    ],
  },
  {
    title: '工具',
    items: [
      { key: 'http', label: 'JDHttp 请求库', path: '/demo/http', icon: Connection },
      { key: 'enum', label: 'JDEnums 业务枚举', path: '/demo/enum', icon: Collection },
      { key: 'utils', label: 'JDUtils 工具方法', path: '/demo/utils', icon: Box },
    ],
  },
  {
    title: '业务组件',
    items: [
      { key: 'organization', label: 'JDProjectSelector 组织架构', path: '/demo/organization', icon: FolderOpened },
      { key: 'cropper', label: 'JDCropper 图片裁剪', path: '/demo/cropper', icon: Picture },
      { key: 'richtext', label: 'JDRichText 富文本', path: '/demo/richtext', icon: Edit },
      { key: 'pagination', label: 'JDPagination 分页', path: '/demo/pagination', icon: Document },
    ],
  },
];

const activeKey = computed(() => route.path);

const handleSelect = (index: string) => {
  if (index !== route.path) {
    router.push(index);
  }
};
</script>

<style scoped lang="less">
.demo-shell {
  height: 100vh;
  overflow: hidden;
  background: #f0f2f5;
}

.demo-layout {
  height: 100%;
}

:deep(.el-aside) {
  background: #fff;
  border-right: 1px solid #e8e8e8;
  overflow: hidden;
  display: flex;
  flex-direction: column;
}

:deep(.el-main) {
  padding: 0;
  background: #fff;
  overflow-y: scroll;
  scrollbar-gutter: stable;
}

.sider-header {
  padding: 18px 20px;
  border-bottom: 1px solid #f0f0f0;
  background: linear-gradient(135deg, #409eff 0%, #337ecc 100%);
  color: #fff;

  .brand {
    display: flex;
    align-items: center;
    gap: 12px;
  }

  .brand-logo {
    width: 36px;
    height: 36px;
    background: rgba(255, 255, 255, 0.2);
    backdrop-filter: blur(4px);
    border-radius: 8px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: 700;
    font-size: 12px;
    letter-spacing: 0.5px;
    color: #fff;
    border: 1px solid rgba(255, 255, 255, 0.25);
  }

  .brand-text {
    .brand-title {
      font-size: 15px;
      font-weight: 600;
      line-height: 1.2;
      color: #fff;
    }

    .brand-sub {
      font-size: 11px;
      color: rgba(255, 255, 255, 0.7);
      margin-top: 2px;
      letter-spacing: 0.5px;
    }
  }
}

.sider-body {
  flex: 1;
  overflow-y: auto;
  padding: 8px 0;

  &::-webkit-scrollbar {
    width: 4px;
  }

  &::-webkit-scrollbar-thumb {
    background: #d0d0d0;
    border-radius: 2px;
  }

  &::-webkit-scrollbar-track {
    background: transparent;
  }
}

:deep(.demo-menu) {
  border-right: 0;
  background: transparent;

  .el-menu-item-group__title {
    font-size: 11px;
    color: #8c8c8c;
    font-weight: 600;
    letter-spacing: 1px;
    text-transform: uppercase;
    padding: 12px 20px 6px;
    line-height: 1;
  }

  .el-menu-item {
    height: 40px;
    line-height: 40px;
    font-size: 13px;
    color: #595959;
    border-radius: 0;
    margin: 1px 8px;
    padding-left: 12px !important;
    transition: all 0.2s;
    display: flex;
    align-items: center;

    .menu-icon {
      margin-right: 10px;
      font-size: 14px;
      color: #bfbfbf;
      transition: color 0.2s;
    }

    &:hover {
      background: #f5f7fa;
      color: #303133;

      .menu-icon {
        color: #409eff;
      }
    }

    &.is-active {
      background: linear-gradient(90deg, #ecf5ff 0%, #f5f7fa 100%);
      color: #409eff;
      font-weight: 500;
      position: relative;

      &::before {
        content: '';
        position: absolute;
        left: 0;
        top: 0;
        bottom: 0;
        width: 3px;
        background: #409eff;
        border-radius: 0 2px 2px 0;
      }

      .menu-icon {
        color: #409eff;
      }
    }
  }
}
</style>
