import { markRaw } from 'vue'
import type { MenuItem } from '../../components/jd-menu/types/menu'
import { OfficeBuilding, Setting, DataBoard, Connection, Histogram, Management } from '@element-plus/icons-vue'

/**
 * 默认菜单配置数据
 * 
 * 这是一个示例配置，实际项目中应该根据具体业务需求进行配置
 * 不同的项目站点可以提供不同的菜单配置数据
 */
export const createDefaultMenuConfig = (): { menuItems: MenuItem[] } => ({
  menuItems: [
    // 租户管理页面菜单
    {
      index: 'tenant',
      title: '租户管理',
      icon: markRaw(OfficeBuilding),
      permission: 'tenant:manage',
      children: [
        {
          index: '/home/tenantManagement',
          title: '租户列表',
          permission: 'tenant:manage'
        }
      ]
    },
    // 应用管理页面菜单
    {
      index: '/home/applicationManagement',
      title: '应用管理',
      icon: markRaw(Setting),
      permission: 'application:manage'
    },
    // 具体应用详情页面菜单
    {
      index: 'databridge',
      title: '数据桥接',
      icon: markRaw(Histogram),
      permission: 'datasource:manage',
      children: [
        {
          index: '/datasource/list',
          title: '数据源列表',
          permission: 'datasource:manage'
        },
        {
          index: '/apiManagement/list',
          title: '数据接口管理',
          permission: 'api:manage'
        }
      ]
    },
    {
      index: '/home/module-detail/domain',
      title: '领域管理',
      icon: markRaw(Connection),
      permission: 'domain:manage'
    },
    {
      index: 'applicationList',
      title: '模型管理',
      icon: markRaw(Setting),
      permission: 'model:manage',
      children: [
        {
          index: '/model/application/list',
          title: '应用列表',
          permission: 'model:manage'
        },
        {
          index: '/model/business/list',
          title: '业务领域列表',
          permission: 'model:manage'
        },
        {
          index: '/model/dbForm/list',
          title: '数据表单列表',
          permission: 'model:manage'
        },
        {
          index: '/model/enumeration/list',
          title: '枚举列表',
          permission: 'model:manage'
        },
        {
          index: '/model/eventForm/list',
          title: '事件模型列表',
          permission: 'model:manage'
        },
        {
          index: '/model/tenant/list',
          title: '租户列表',
          permission: 'model:manage'
        }
      ]
    },
    {
      index: 'flowList',
      title: '流程管理',
      icon: markRaw(Management),
      permission: 'flow:manage',
      children: [
        {
          index: '/flow/flow/list',
          title: '流程列表',
          permission: 'flow:manage'
        }
      ]
    },
    {
      index: '/home/module-detail/trigger',
      title: '触发管理',
      icon: markRaw(DataBoard),
      permission: 'trigger:manage'
    }
  ]
})

/**
 * 导出默认菜单配置实例
 */
export const defaultMenuConfig = createDefaultMenuConfig()