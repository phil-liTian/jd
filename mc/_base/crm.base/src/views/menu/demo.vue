<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JDMenu 组件演示页面
-->
<template>
  <div class="jd-menu-demo">
    <div class="demo-page-head">
      <h1>JDMenu 导航菜单</h1>
      <p>权限可配置的侧边导航菜单组件，支持折叠、手风琴模式、权限过滤</p>
    </div>

    <div class="demo-body">
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>基础示例</h3>
            <el-tag size="small" type="info">enable-route-watch=false · 仅展示不跳转</el-tag>
          </div>
          <div class="card-actions">
            <el-button size="small" @click="toggleCollapse">
              {{ isCollapsed ? '展开' : '折叠' }}
            </el-button>
          </div>
        </div>

        <div class="menu-stage" :class="{ 'menu-stage--collapsed': isCollapsed }">
          <NavigationMenu
            :menu-config="menuConfig"
            :auth-adapter="authAdapter"
            :router-adapter="routerAdapter"
            :collapsed="isCollapsed"
            :enable-permission-filter="true"
            :enable-route-watch="false"
            @menu-select="handleMenuSelect"
            @toggle="handleToggle"
          />
        </div>

        <div class="demo-result">
          <div class="result-label">最近选中：</div>
          <el-tag v-if="lastSelected" type="success">{{ lastSelected }}</el-tag>
          <span v-else class="result-empty">（点击菜单项查看 index）</span>
        </div>
      </div>

      <div class="demo-card">
        <div class="demo-card-head">
          <h3>主要属性</h3>
        </div>
        <ul class="prop-list">
          <li><code>menu-config</code><span>菜单数据：MenuConfig（menuItems / type / authAdapter / routerAdapter / defaultActive / accordion / width 等）</span></li>
          <li><code>auth-adapter</code><span>权限适配器：isLoggedIn / hasPermission / hasAnyRole</span></li>
          <li><code>router-adapter</code><span>路由适配器：push / replace / getCurrentPath（不传则用 vue-router）</span></li>
          <li><code>collapsed</code><span>折叠状态：boolean</span></li>
          <li><code>enable-permission-filter</code><span>启用权限过滤：boolean（默认 true）</span></li>
          <li><code>enable-route-watch</code><span>监听路由自动跳转默认菜单：boolean（默认 true，演示场景需关闭）</span></li>
        </ul>
      </div>

      <div class="demo-card">
        <div class="demo-card-head">
          <h3>主要事件</h3>
        </div>
        <ul class="prop-list">
          <li><code>menuSelect</code><span>点击菜单项时触发，参数为菜单 <code>index</code></span></li>
          <li><code>toggle</code><span>折叠状态变化时触发</span></li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, markRaw } from 'vue';
import {
  OfficeBuilding,
  Setting,
  DataBoard,
  Connection,
  Histogram,
  Management,
} from '@element-plus/icons-vue';
import NavigationMenu from '@/components/jd-menu/NavigationMenu.vue';
import type { MenuConfig } from '@/components/jd-menu/types/menu';

const authAdapter = {
  isLoggedIn: () => true,
  hasPermission: () => true,
  hasAnyRole: (roles: string[]) => {
    const userRoles = ['admin', 'user'];
    return roles.some((role) => userRoles.includes(role));
  },
};

const routerAdapter = {
  push: () => {},
  replace: () => {},
  getCurrentPath: () => window.location.pathname,
};

const menuConfig = ref<MenuConfig & Record<string, any>>({
  menuItems: [
    {
      index: 'tenant',
      title: '租户管理',
      icon: markRaw(OfficeBuilding),
      permission: 'tenant:manage',
      children: [
        { index: '/demo/tenant/list', title: '租户列表', permission: 'tenant:manage' },
      ],
    },
    {
      index: '/demo/application',
      title: '应用管理',
      icon: markRaw(Setting),
      permission: 'application:manage',
    },
    {
      index: 'databridge',
      title: '数据桥接',
      icon: markRaw(Histogram),
      permission: 'datasource:manage',
      children: [
        { index: '/demo/datasource/list', title: '数据源列表', permission: 'datasource:manage' },
        { index: '/demo/api/list', title: '数据接口管理', permission: 'api:manage' },
      ],
    },
    {
      index: '/demo/domain',
      title: '领域管理',
      icon: markRaw(Connection),
      permission: 'domain:manage',
    },
    {
      index: 'model',
      title: '模型管理',
      icon: markRaw(Management),
      permission: 'model:manage',
      children: [
        { index: '/demo/model/application', title: '应用列表', permission: 'model:manage' },
        { index: '/demo/model/business', title: '业务领域列表', permission: 'model:manage' },
        { index: '/demo/model/dbForm', title: '数据表单列表', permission: 'model:manage' },
      ],
    },
    {
      index: '/demo/trigger',
      title: '触发管理',
      icon: markRaw(DataBoard),
      permission: 'trigger:manage',
    },
  ],
  type: 'sidebar',
  authAdapter,
  routerAdapter,
  defaultActive: '/demo/tenant/list',
  accordion: true,
  width: 256,
  collapsedWidth: 64,
  collapsed: false,
});

const isCollapsed = ref(false);
const lastSelected = ref('');

const handleMenuSelect = (menuItem: { index?: string; title?: string } | string) => {
  const index = typeof menuItem === 'string' ? menuItem : menuItem.index;
  lastSelected.value = index ?? '';
};

const handleToggle = () => {
  toggleCollapse();
};

const toggleCollapse = () => {
  isCollapsed.value = !isCollapsed.value;
};
</script>

<style scoped lang="less">
.jd-menu-demo {
  padding: 24px 32px 48px;
  max-width: 1200px;
  margin: 0 auto;
}

.demo-page-head {
  padding-bottom: 20px;
  margin-bottom: 24px;
  border-bottom: 1px solid #f0f0f0;

  h1 {
    font-size: 22px;
    color: #1f1f1f;
    margin: 0 0 8px;
    font-weight: 600;
  }

  p {
    font-size: 13px;
    color: #8c8c8c;
    margin: 0;
  }
}

.demo-body {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.demo-card {
  background: #fafbfc;
  border: 1px solid #f0f0f0;
  border-radius: 8px;
  padding: 20px 24px;
}

.demo-card-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
  padding-bottom: 12px;
  border-bottom: 1px dashed #e8e8e8;

  .card-title-wrap {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  h3 {
    font-size: 15px;
    color: #1f1f1f;
    margin: 0;
    font-weight: 600;
  }
}

.menu-stage {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 6px;
  width: 256px;
  transition: width 0.3s;
  overflow: hidden;

  &--collapsed {
    width: 64px;
  }
}

.demo-result {
  margin-top: 16px;
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 13px;

  .result-label {
    color: #595959;
  }

  .result-empty {
    color: #bfbfbf;
  }
}

.prop-list {
  list-style: none;
  padding: 0;
  margin: 0;

  li {
    padding: 8px 0;
    border-bottom: 1px solid #f5f5f5;
    font-size: 13px;
    color: #595959;
    line-height: 1.6;

    &:last-child {
      border-bottom: 0;
    }

    code {
      display: inline-block;
      min-width: 180px;
      background: #ecf5ff;
      color: #409eff;
      padding: 2px 8px;
      border-radius: 3px;
      font-family: 'Monaco', monospace;
      font-size: 12px;
      margin-right: 12px;
    }
  }
}
</style>
