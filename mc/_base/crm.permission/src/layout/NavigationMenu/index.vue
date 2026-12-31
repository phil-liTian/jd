<script setup lang="ts">
import { ref, computed, watch, onMounted, markRaw } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { OfficeBuilding, Setting, Connection, DataBoard, Histogram, Management,User,Rank,Wallet,Present,Key} from '@element-plus/icons-vue'
import checkPermission from '@u/checkPermission'
import type { Component } from 'vue'

defineOptions({
  name: 'NavigationMenu'
})

// 菜单项类型定义
interface MenuItem {
  index: string
  title: string
  icon?: Component
  permission?: string
  roles?: string[]
  children?: MenuItem[]
  meta?: any
}

interface FirstLevelConfig {
  customs: MenuItem[]
  permission: MenuItem[]
}

// Props
interface Props {
  collapsed?: boolean
  menuType?: 'tenant' | 'application' | 'module'
  selectedCategory?: string
}

const props = withDefaults(defineProps<Props>(), {
  collapsed: false,
  menuType: 'tenant',
  selectedCategory: ''
})

// Emits
const emit = defineEmits<{
  toggleSidebar: []
  menuSelect: [index: string]
}>()

const router = useRouter()
const route = useRoute()

// 菜单状态
const activeMenu = ref('/home/tenant/list')
const defaultOpeneds = ref<string[]>([])

// 完整的菜单配置（包含权限信息）
const moduleConfigs: MenuItem[] = [
  {
    index: 'domainManagement',
    title: '领域管理',
    icon: markRaw(Connection),
    permission: 'model:manage',
    meta: {
      base: '/a/model',
      query: { tenantId: 32 }
    },
    children: [
      {
        index: '/model/business/list',
        title: '业务领域列表',
        permission: 'model:manage',
        meta: {
          fullPath: '/a/model/model/business/list',
          query: { tenantId: 32 }
        }
      },
      {
        index: '/home/application/list',
        title: '应用管理',
        permission: 'model:application',
        meta: {
          fullPath: '/a/model/home/application/list',
          query: { tenantId: 32 }
        }
      }
    ]
  },
  {
    index: 'databridge',
    title: '数据桥接',
    icon: markRaw(Histogram),
    permission: 'datasource:manage',
    meta: {
      base: '/a/model',
      query: { tenantId: 32 }
    },
    children: [
      {
        index: '/datasource/list',
        title: '数据源列表',
        permission: 'datasource:manage',
        meta: {
          fullPath: '/a/model/datasource/list',
          query: { tenantId: 32 }
        }
      },
      {
        index: '/apiManagement/list',
        title: '数据接口管理',
        permission: 'api:manage',
        meta: {
          fullPath: '/a/model/apiManagement/list',
          query: { tenantId: 32 }
        }
      }
    ]
  },
  {
    index: 'applicationList',
    title: '模型管理',
    icon: markRaw(Setting),
    permission: 'model:manage',
    meta: {
      base: '/a/model',
      query: { tenantId: 32 }
    },
    children: [
      {
        index: '/model/dbForm/list',
        title: '数据表单列表',
        permission: 'model:manage',
        meta: {
          fullPath: '/a/model/model/dbForm/list',
          query: { tenantId: 32 }
        }
      },
      {
        index: '/model/enumeration/list',
        title: '枚举列表',
        permission: 'model:manage',
        meta: {
          fullPath: '/a/model/model/enumeration/list',
          query: { tenantId: 32 }
        }
      },
      {
        index: '/model/eventForm/list',
        title: '事件模型列表',
        permission: 'model:manage',
        meta: {
          fullPath: '/a/model/model/eventForm/list',
          query: { tenantId: 32 }
        }
      }
    ]
  },
  {
    index: 'flowList',
    title: '流程管理',
    icon: markRaw(Management),
    permission: 'flow:manage',
    meta: {
      base: '/a/model',
      query: { tenantId: 32 }
    },
    children: [
      {
        index: '/flow/flow/list',
        title: '流程列表',
        permission: 'flow:manage',
        meta: {
          fullPath: '/a/model/flow/flow/list',
          query: { tenantId: 32 }
        }
      }
    ]
  },
  {
    index: '/home/module-detail/trigger',
    title: '触发管理',
    icon: DataBoard,
    permission: 'trigger:manage',
    meta: {
      base: '/a/model',
      query: { tenantId: 32 }
    },
    children: [
      {
        index: '/trigger/list',
        title: '触发管理列表',
        permission: 'trigger:manage',
        meta: {
          fullPath: '/a/model/trigger/list',
          query: { tenantId: 32 }
        }
      }
    ]
  }
]

const otherMenus: MenuItem[] = [
  {
    index: '/a/clyconfig',
    title: '客户管理',
    icon: markRaw(User),
    meta: {
      base: '/a/clyconfig'
    },
    children: [
      {
        index: '/plan/customer/list',
        title: '客户方案',
        meta: {
          fullPath: '/a/clyconfig/plan/customer/list'
        }
      },
      {
        index: '/plan/loyalty/list',
        title: '忠诚度计划',
        meta: {
          fullPath: '/a/clyconfig/plan/loyalty/list'
        }
      }
    ]
  }
]

// 一级菜单(FirstLevelMenu)数据
const firstLevelMenus: FirstLevelConfig = {
  customs: [
    {
      index: 'customerManagement',
      title: '客户管理',
      icon: markRaw(User),
      permission: 'system:operation',
      meta: {
        base: '/a/clyconfig'
      },
      children: [
        {
          index: '/operation/customer/list',
          title: '客户列表及360视图',
          meta: {
            fullPath: '/a/clyconfig/operation/customer/list'
          }
        }
      ]
    },
    {
      index: 'levelManagement',
      title: '层级管理',
      icon: markRaw(Rank),
      permission: 'system:operation',
      meta: {
        base: '/a/clyconfig'
      },
      children: [
        {
          index: '/operation/level/setting',
          title: '层级体系设置',
          meta: {
            fullPath: '/a/clyconfig/operation/level/setting'
          }
        },
        {
          index: '/operation/level/rule/list',
          title: '层级规则管理',
          meta: {
            fullPath: '/a/clyconfig/operation/level/rule/list'
          }
        },
        {
          index: '/operation/level/customlist',
          title: '层级账户列表',
          meta: {
            fullPath: '/a/clyconfig/operation/level/customlist'
          }
        },
        {
          index: '/operation/level/changelist',
          title: '层级变更记录',
          meta: {
            fullPath: '/a/clyconfig/operation/level/changelist'
          }
        },
        {
          index: '/operation/level/retentionprogress',
          title: '保级/降级进度查询',
          meta: {
            fullPath: '/a/clyconfig/operation/level/retentionprogress'
          }
        }
      ]
    },
    {
      index: 'accountManagement',
      title: '账户管理',
      icon: markRaw(Wallet),
      permission: 'system:operation',
      meta: {
        base: '/a/clyconfig'
      },
      children: [
        {
          index: '/operation/account/value/list',
          title: '值账户管理',
          meta: {
            fullPath: '/a/clyconfig/operation/account/value/list'
          }
        },
        {
          index: '/operation/account/rule/list',
          title: '账户规则管理',
          meta: {
            fullPath: '/a/clyconfig/operation/account/rule/list'
          }
        },
        {
          index: '/operation/account/acustom/list',
          title: '值账户列表',
          meta: {
            fullPath: '/a/clyconfig/operation/account/acustom/list'
          }
        },
        {
          index: '/operation/account/change/list',
          title: '值账户变更明细',
          meta: {
            fullPath: '/a/clyconfig/operation/account/change/list'
          }
        }
      ]
    },
    {
      index: 'equityManagement',
      title: '权益资源中心',
      icon: markRaw(Present),
      permission: 'system:operation',
      meta: {
        base: '/a/clyconfig'
      },
      children: [
        {
          index: '/operation/equity/list',
          title: '权益中心',
          meta: {
            fullPath: '/a/clyconfig/operation/equity/list'
          }
        }
      ]
    },
    {
      index: 'verificationTools',
      title: '验证工具',
      icon: markRaw(Key),
      permission: 'system:operation',
      meta: {
        base: '/a/clyconfig'
      },
      children: [
        {
          index: 'airchina-poc-tool',
          title: '国航POC验证工具',
          meta: {
            externalLink: 'https://paascrm.mallcoo.cn/api/clyops/testTools.html'
          }
        }
      ]
    }
  ],
  // icon: markRaw(OfficeBuilding),
  permission: [
    {
      index: "/a/pmsn1",
      title: "账号管理",
      icon: markRaw(OfficeBuilding),
      meta: {
        base: "/a/pmsn"
      },
      children: [
        {
          index: "/account/info",
          title: "账号信息",
          meta: {
            fullPath: "/a/pmsn/account/info",
            routeName: "accountInfo"
          }
        },
        {
          index: "/loginlog/selflist",
          title: "登录日志",
          meta: {
            fullPath: "/a/pmsn/loginlog/selflist",
            routeName: "loginLogSelfList"
          }
        }
      ]
    },
    {
      index: "/a/pmsn",
      title: "权限管理",
      icon: markRaw(OfficeBuilding),
      meta: {
        base: "/a/pmsn"
      },
      children: [
        {
          index: "/account/list",
          title: "用户管理",
          meta: {
            fullPath: "/a/pmsn/account/list",
            routeName: "accountList"
          }
        },
        {
          index: "/role",
          title: "角色管理",
          meta: {
            fullPath: "/a/permission/role",
            routeName: "roleList"
          }
        },
        {
          index: "/permission/list",
          title: "功能点管理",
          meta: {
            fullPath: "/a/pmsn/permission/list",
            routeName: "permissionList"
          }
        },
      ]
    },
    {
      index: "/a/pmsn3",
      title: "菜单管理",
      icon: markRaw(OfficeBuilding),
      meta: {
        base: "/a/pmsn"
      },
      children: [
        {
          index: "/menu/sysapp",
          title: "系统层级",
          meta: {
            fullPath: "/a/pmsn/menu/sysapp",
            routeName: "sysapp"
          }
        },
        {
          index: "/menu/sysmenu",
          title: "系统菜单",
          meta: {
            fullPath: "/a/pmsn/menu/sysmenu",
            routeName: "sysmenu"
          }
        },
        {
          index: "/syspermission/list",
          title: "系统权限",
          meta: {
            fullPath: "/a/pmsn/syspermission/list",
            routeName: "syspermissionList"
          }
        }
      ]
    },
    {
      index: "/a/pmsn2",
      title: "登录管理",
      icon: markRaw(OfficeBuilding),
      meta: {
        base: "/a/pmsn"
      },
      children: [
        {
          index: "/authconfig/list",
          title: "登录设置",
          meta: {
            fullPath: "/a/pmsn/authconfig/list",
            routeName: "authConfigList"
          }
        },
        {
          index: "/loginlog/list",
          title: "登录审计",
          meta: {
            fullPath: "/a/pmsn/loginlog/list",
            routeName: "loginLogList"
          }
        }
      ]
    },
    {
      index: "/a/permission",
      title: "组织架构",
      icon: markRaw(OfficeBuilding),
      meta: {
        base: "/a/permission"
      },
      children: [
        {
          index: "/organization",
          title: "组织架构",
          meta: {
            fullPath: "/a/permission/organization"
          }
        },
        {
          index: "/organization/group",
          title: "项目组",
          meta: {
            fullPath: "/organization/group"
          }
        }
      ]
    },
  ]
}

// 权限过滤函数
const filterMenuByPermission = (menuItems: MenuItem[]): MenuItem[] => {
  return menuItems.filter((item) => {
    // 如果没有设置权限要求，默认显示
    if (!item.permission && !item.roles) {
      return true
    }

    // 检查权限
    let hasPermissionFlag = true
    if (item.permission) {
      hasPermissionFlag = checkPermission(item.permission)
    }

    // 检查角色
    let hasRole = true
    if (item.roles && item.roles.length > 0) {
      // TODO: 实现角色检查逻辑
      hasRole = true
    }

    // 如果当前菜单项有权限，检查子菜单
    if (hasPermissionFlag && hasRole && item.children) {
      const filteredChildren = filterMenuByPermission(item.children)
      // 如果子菜单全部被过滤掉，则隐藏父菜单
      if (filteredChildren.length === 0) {
        return false
      }
      // 更新子菜单
      item.children = filteredChildren
    }

    return hasPermissionFlag && hasRole
  })
}

// 根据当前路由和权限计算显示的菜单
const currentMenuItems = computed(() => {
  const baseMenus = moduleConfigs

  // 根据权限过滤菜单
  return filterMenuByPermission([...baseMenus])
})

// 获取默认激活的菜单项（用户有权限访问的第一个菜单）
const getDefaultActiveMenu = (): string => {
  const findFirstAccessibleMenu = (items: MenuItem[]): string | null => {
    for (const item of items) {
      if (item.children && item.children.length > 0) {
        const childResult = findFirstAccessibleMenu(item.children)
        if (childResult) return childResult
      } else {
        // 检查是否有访问权限
        if (!item.permission) {
          return item.index
        }
      }
    }
    return null
  }

  return findFirstAccessibleMenu(currentMenuItems.value) || '/home/tenant/list'
}

// 菜单点击处理
const handleMenuSelect = (index: string, keyPath: string[], list: MenuItem[]) => {
  if (keyPath && keyPath[0]) {
    const item: MenuItem | undefined = list.find((f: MenuItem) => f.index === keyPath[0])
    if (item) {
      const { meta } = item
      // 优先判断子菜单是否为外部链接
      const child: MenuItem | undefined = item.children?.find((c: MenuItem) => c.index === index)
      if (child && child.meta && child.meta.externalLink) {
        window.open(child.meta.externalLink, '_blank')
        return
      }
      if (location.pathname.startsWith(meta.base) || index === "/role") {
        activeMenu.value = index
        emit('menuSelect', index)

        router.push({
          path: index,
          query: meta.query
        })
      } else {
        let q: string = ''
        if (meta.query) {
          q =
            '?' +
            Object.keys(meta.query)
              .map((m) => `${m}=${meta.query[m]}`)
              .join('&')
        }
        window.location.href = `${import.meta.env.VITE_API_BASE_URL}${meta.base}${index}${q}`
      }
    }
  }
}

// 更新需要展开的父菜单
const updateDefaultOpeneds = (targetMenu: string) => {
  const openeds: string[] = []

  // 遍历当前菜单配置，找到包含目标菜单的父菜单
  currentMenuItems.value.forEach((item: MenuItem) => {
    if (item.children) {
      const hasActiveChild = item.children.some((child: MenuItem) => child.index === targetMenu)
      if (hasActiveChild) {
        openeds.push(item.index)
      }
    }
  })

  defaultOpeneds.value = openeds
}

const setActiveMenu = () => {
  const newPath = route.path
  // 路径映射处理
  let targetMenu: string
  if (newPath === '/apiManagement/add' || newPath === '/apiManagement/list') {
    targetMenu = '/apiManagement/list'
  } else if (newPath === '/home/tenant/list') {
    targetMenu = '/home/tenant/list'
  } else if (newPath === '/home/application/list') {
    targetMenu = '/home/application/list'
  } else if (newPath === '/model/business/list') {
    targetMenu = '/model/business/list'
  } else {
    targetMenu = (route.meta?.activeMenu as string) || newPath
  }
  // 客户路径映射
  if (targetMenu.startsWith('/plan/customer/edit')) {
    targetMenu = '/plan/customer/list'
  } else if (targetMenu.startsWith('/plan/loyalty/edit')) {
    // 如果是编辑页，将侧边栏高亮菜单强制指向忠诚度列表页
    targetMenu = '/plan/loyalty/list'
  } else if (targetMenu.startsWith('/operation/level/edit')) {
    // 如果是编辑页，将侧边栏高亮菜单强制指向等级设置页
    targetMenu = '/operation/level/setting'
  } else if (targetMenu.startsWith('/operation/equity/rulemanage')) {
    // 如果是规则管理页，将侧边栏高亮菜单强制指向权益列表页
    targetMenu = '/operation/equity/list'
  } else if (targetMenu.startsWith('/operation/account/value/edit') || targetMenu.startsWith('/operation/account/value/add')) {
    // 无论是编辑还是新增，都将侧边栏高亮菜单指向账户价值列表页
    targetMenu = '/operation/account/value/list'
  } else if (targetMenu.startsWith('/operation/account/rule/edit') || targetMenu.startsWith('/operation/account/rule/add')) {
    // 无论是编辑还是新增，都将侧边栏高亮菜单指向账户规则列表页
    targetMenu = '/operation/account/rule/list'
  } else if (targetMenu.startsWith('/operation/level/rule/edit') || targetMenu.startsWith('/operation/level/rule/add')) {
    // 无论是编辑还是新增，都将侧边栏高亮菜单指向等级规则列表页
    targetMenu = '/operation/level/rule/list'
  }

  activeMenu.value = targetMenu

  // 检查是否需要展开父菜单
  updateDefaultOpeneds(targetMenu)
}

const firstLevelItems: any = ref({} as FirstLevelConfig)
// 监听一级菜单选择变化，更新默认展开的菜单
watch(
  () => props.selectedCategory,
  (newCategory) => {
    console.log(newCategory)
    // 当切换一级菜单时，对子菜单做权限过滤
    const rawItems = firstLevelMenus[newCategory] || []
    firstLevelItems.value = Array.isArray(rawItems) ? filterMenuByPermission([...rawItems]) : rawItems
  }
)

const titleHeadMap: any = {
  config: 'MetaCRM',
  customs: 'Customer Plan',
  permission: 'Permission'
}

// 组件挂载时初始化
onMounted(() => {
  setActiveMenu()
})

// 暴露方法给父组件
defineExpose({
  getDefaultActiveMenu,
  updateDefaultOpeneds
})
</script>

<template>
  <div class="navigation-menu">
    <!-- 侧边栏头部 -->
    <div class="sidebar-header">
      <div class="logo">
        <span v-if="!collapsed">{{ titleHeadMap[selectedCategory] }}</span>
      </div>
    </div>
    <template v-if="selectedCategory === 'config'">
      <div class="el-sub-menu__title is-focus-title"><span v-if="!collapsed">应用搭建</span></div>
      <!-- 菜单内容 -->
      <el-menu
        :default-active="activeMenu"
        :default-openeds="defaultOpeneds"
        :collapse="collapsed"
        :unique-opened="true"
        background-color="#fff"
        text-color="#303133"
        active-text-color="#409eff"
        @select="(index, keyPath) => handleMenuSelect(index, keyPath, moduleConfigs)"
      >
        <template v-for="item in currentMenuItems" :key="item.index">
          <!-- 有子菜单的情况 -->
          <el-sub-menu v-if="item.children && item.children.length > 0" :index="item.index">
            <template #title>
              <el-icon><component :is="item.icon" /></el-icon>
              <span>{{ item.title }}</span>
            </template>
            <el-menu-item v-for="child in item.children" :key="child.index" :index="child.index">
              {{ child.title }}
            </el-menu-item>
          </el-sub-menu>
          <!-- 没有子菜单的情况 -->
          <el-menu-item v-else :index="item.index">
            <el-icon><component :is="item.icon" /></el-icon>
            <template #title>{{ item.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>

      <div class="el-sub-menu__title is-focus-title"><span v-if="!collapsed">应用配置</span></div>
      <!-- 菜单内容 -->
      <el-menu
        :default-active="activeMenu"
        :default-openeds="defaultOpeneds"
        :collapse="collapsed"
        :unique-opened="true"
        background-color="#fff"
        text-color="#303133"
        active-text-color="#409eff"
        @select="(index, keyPath) => handleMenuSelect(index, keyPath, otherMenus)"
      >
        <template v-for="item in otherMenus" :key="item.index">
          <!-- 有子菜单的情况 -->
          <el-sub-menu v-if="item.children && item.children.length > 0" :index="item.index">
            <template #title>
              <el-icon><component :is="item.icon" /></el-icon>
              <span>{{ item.title }}</span>
            </template>
            <el-menu-item v-for="child in item.children" :key="child.index" :index="child.index">
              {{ child.title }}
            </el-menu-item>
          </el-sub-menu>
          <!-- 没有子菜单的情况 -->
          <el-menu-item v-else :index="item.index">
            <el-icon><component :is="item.icon" /></el-icon>
            <template #title>{{ item.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>
    </template>

    <template v-else>
      <!-- 菜单内容 -->
      <el-menu
        :default-active="activeMenu"
        :default-openeds="defaultOpeneds"
        :collapse="collapsed"
        :unique-opened="true"
        background-color="#fff"
        text-color="#303133"
        active-text-color="#409eff"
        @select="(index, keyPath) => handleMenuSelect(index, keyPath, firstLevelItems)"
      >
        <template v-for="item in firstLevelItems" :key="item.index">
          <!-- 有子菜单的情况 -->
          <el-sub-menu v-if="item.children && item.children.length > 0" :index="item.index">
            <template #title>
              <el-icon><component :is="item.icon" /></el-icon>
              <span>{{ item.title }}</span>
            </template>
            <el-menu-item v-for="child in item.children" :key="child.index" :index="child.index">
              {{ child.title }}
            </el-menu-item>
          </el-sub-menu>
          <!-- 没有子菜单的情况 -->
          <el-menu-item v-else :index="item.index">
            <el-icon><component :is="item.icon" /></el-icon>
            <template #title>{{ item.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>
    </template>
  </div>
</template>

<style scoped lang="less">
.navigation-menu {
  display: flex;
  flex-direction: column;
  height: 100%;
  background: #fff;
}

.sidebar-header {
  height: 64px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-bottom: 1px solid #e8e8e8;
  flex-shrink: 0;
}

.logo {
  font-size: 20px;
  font-weight: bold;
  color: #409eff;
}

.el-menu {
  flex: 1;
  border-right: none;
  overflow-y: auto;
}

.empty-menu {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.is-focus-title {
  background-color: rgb(236, 245, 255);
}

.el-menu {
  flex: none;
}
:deep(.el-sub-menu .el-menu-item) {
  padding-left: 50px !important;
}
</style>
