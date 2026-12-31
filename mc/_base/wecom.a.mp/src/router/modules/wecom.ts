import Layout from '@/layout/index.vue'
import { RouteRecordRaw } from 'vue-router'
import qyPermisstion from '@/utils/permission_config'

// 互通账号额度管理
const accountRoute = [
  {
    path: 'account/index',
    name: 'AccoutIndex',
    component: () => import('@/views/account/index.vue'),
    meta: {
      title: '账号管理',
      appId: '4',
      permission: [qyPermisstion.AccountConfigList],
    },
  },
  {
    path: 'account/config',
    name: 'AccoutConfig',
    component: () => import('@/views/account/config.vue'),
    meta: {
      title: '账号配置',
      activeMenu: 'AccoutIndex',
      appId: '4',
      permission: [qyPermisstion.AccountConfigSave],
    },
  },
  {
    path: 'account/rechargeRecord',
    name: 'AccountRechargeRecord',
    component: () => import('@/views/account/rechargeRecord.vue'),
    meta: {
      title: '充值记录',
      activeMenu: 'AccoutIndex',
      appId: '4',
      permission: [qyPermisstion.AccountConfigOperateList],
    },
  },
]

// 集团层企微菜单
const organizational = [
  {
    path: 'organization/list',
    name: 'OrganizationList',
    component: () => import('@/views/organization/list.vue'),
    meta: {
      title: '组织关联关系配置',
      appId: '15',
      permission: [qyPermisstion.DepartmentList],
    },
  },
  {
    path: 'organization/authorize',
    name: 'OrganizationAuthorize',
    component: () => import('@/views/organization/authorize.vue'),
    meta: {
      title: '授权管理',
      appId: '15',
      permission: [qyPermisstion.EnterManage],
    },
  },
  {
    path: 'organization/tag/list',
    name: 'OrganizationTagList',
    component: () => import('@/views/organization/tag/list.vue'),
    meta: {
      title: '集团标签',
      appId: '15',
      permission: [qyPermisstion.CorpCustomerTagManage],
    },
  },
]

// 社群管理
const communityRoute = [
  {
    path: 'community/code/list',
    name: 'CommunityCodeList',
    component: () => import('@/views/community/code/list.vue'),
    meta: {
      title: '客户拉新',
      permission: [qyPermisstion.ContactQrCodeList, qyPermisstion.CorpGroupQrCodeList],
    },
  },
  {
    path: 'community/code/customerContact/detail',
    name: 'CustomerContactCodeDetail',
    component: () => import('@/views/community/code/customerContact/detail.vue'),
    meta: {
      title: '客户联系人二维码规则配置',
      activeMenu: 'CommunityCodeList',
      permission: [qyPermisstion.AddQrCodeConfig, qyPermisstion.UpdateQrCodeConfig],
    },
  },
  {
    path: 'community/code/customerBase/detail',
    name: 'CustomerBaseCodeDetail',
    component: () => import('@/views/community/code/customerBase/detail.vue'),
    meta: {
      title: '群二维码规则配置',
      activeMenu: 'CommunityCodeList',
      permission: [qyPermisstion.AddGroupQrCodeConfig, qyPermisstion.UpdateGroupQrCodeConfig],
    },
  },
  {
    path: 'community/code/customerAssistant/detail',
    name: 'CustomerAssistantCodeDetail',
    component: () => import('@/views/community/code/customerAssistant/detail.vue'),
    meta: {
      title: '获客助手',
      activeMenu: 'CommunityCodeList',
      permission: [qyPermisstion.CustomerAcquisitionEdit],
    },
  },
  {
    path: 'community/welcome/list',
    name: 'CommunityWelcomeList',
    component: () => import('@/views/community/welcome/list.vue'),
    meta: {
      title: '欢迎语管理',
      permission: [qyPermisstion.WelcomeConfig],
    },
  },
  {
    path: 'community/welcome/customerContact/detail',
    name: 'CommunityWelcomeDetail',
    component: () => import('@/views/community/welcome/customerContact/detail.vue'),
    meta: {
      title: '欢迎语配置',
      activeMenu: 'CommunityWelcomeList',
    },
  },
  {
    path: 'community/welcome/customerContact/classify',
    name: 'CommunityWelcomeClassify',
    component: () => import('@/views/community/welcome/customerContact/classify.vue'),
    meta: {
      title: '新客欢迎语分类',
      activeMenu: 'CommunityWelcomeList',
    },
  },
  {
    path: 'community/tag/list',
    name: 'CustomerTagList',
    component: () => import('@/views/community/tag/list.vue'),
    meta: {
      title: '标签管理',
      permission: [qyPermisstion.CorpCustomerTagManage],
    },
  },
  {
    path: 'community/tag/autoTag/list',
    name: 'CustomerTagAutoTagList',
    component: () => import('@/views/community/tag/autoTag/list.vue'),
    meta: {
      title: '自动打标签',
      activeMenu: 'CustomerTagList',
    },
  },
  {
    path: 'community/tag/autoTag/detail',
    name: 'CustomerTagAutoTagDetail',
    component: () => import('@/views/community/tag/autoTag/detail.vue'),
    meta: {
      title: '自动打标签',
      activeMenu: 'CustomerTagList',
    },
  },
  {
    path: 'community/tag/batchTag/list',
    name: 'CustomerTagBatchTagList',
    component: () => import('@/views/community/tag/batchTag/list.vue'),
    meta: {
      title: '批量打标签',
      activeMenu: 'CustomerTagList',
    },
  },
  {
    path: 'community/tag/batchTag/detail',
    name: 'CustomerTagBatchTagDetail',
    component: () => import('@/views/community/tag/batchTag/detail.vue'),
    meta: {
      title: '批量打标签',
      activeMenu: 'CustomerTagList',
    },
  },
  {
    path: 'community/customerBase/list',
    name: 'CustomerBaseList',
    component: () => import('@/views/community/customerBase/list.vue'),
    meta: {
      title: '客户群管理',
      permission: [qyPermisstion.CorpGroupList],
    },
  },
  {
    path: 'community/customer/list',
    name: 'CustomeList',
    component: () => import('@/views/community/customer/list.vue'),
    meta: {
      title: '客户管理',
      permission: [qyPermisstion.CorpCustomerList],
    },
  },
  {
    path: 'community/customer/churnList',
    name: 'CustomeChurnList',
    component: () => import('@/views/community/customer/churnList.vue'),
    meta: {
      title: '流失客户',
      permission: [qyPermisstion.CorpCustomerList],
      activeMenu: 'CustomeList',
    },
  },
]
//运营管理
const operationsManagementRoute = [
  {
    path: 'operationsManagement/activityCalendar',
    name: 'operationsManagementCanlendar',
    component: () => import('@/views/operationsManagement/activityCalendar.vue'),
    meta: {
      title: '活动日历',
      permission: [qyPermisstion.ActivityList],
    },
  },
  {
    path: 'operationsManagement/activityManage',
    name: 'operationsManagementManage',
    component: () => import('@/views/operationsManagement/activityManage.vue'),
    meta: {
      title: '活动管理',
      permission: [qyPermisstion.ActivityList],
    },
  },
  {
    path: 'operationsManagement/activeConfigBase',
    name: 'OMActiveConfigBase',
    component: () => import('@/views/operationsManagement/activeConfigBase.vue'),
    meta: {
      title: '活动配置',
      activeMenu: 'operationsManagementManage',
      permission: [qyPermisstion.ActivityEdit],
    },
  },
  {
    path: 'operationsManagement/taskManage',
    name: 'operationsManagementTask',
    component: () => import('@/views/operationsManagement/taskManage.vue'),
    meta: {
      title: '任务管理',
      permission: [qyPermisstion.JobList],
    },
  },
  {
    path: 'operationsManagement/taskConfigBase',
    name: 'OMtaskConfigBase',
    component: () => import('@/views/operationsManagement/taskConfigBase.vue'),
    meta: {
      title: '任务配置',
      activeMenu: 'operationsManagementTask',
      permission: [qyPermisstion.JobEdit],
    },
  },
  {
    path: 'operationsManagement/marketingProps',
    name: 'operationsManagementMarketingProps',
    component: () => import('@/views/operationsManagement/marketingProps.vue'),
    meta: {
      title: '营销道具',
      permission: [qyPermisstion.MarketingList],
    },
  },
]

// 基础配置
const baseConfigRoute = [
  {
    path: 'baseConfig/account/list',
    name: 'BaseConfigAccountList',
    component: () => import('@/views/baseConfig/account/list.vue'),
    meta: {
      title: '企微账号管理',
      permission: [qyPermisstion.UserList],
    },
  },
  {
    path: 'baseConfig/customerContact/list',
    name: 'BaseConfigContactList',
    component: () => import('@/views/baseConfig/customerContact/list.vue'),
    meta: {
      title: '客户联系人管理',
      permission: [qyPermisstion.ContactList],
    },
  },
  {
    path: 'baseConfig/stream/list',
    name: 'BaseConfigStreamList',
    component: () => import('@/views/baseConfig/stream/list.vue'),
    meta: {
      title: '上下游管理',
      permission: [qyPermisstion.CorpChainList],
    },
  },
  {
    path: 'baseConfig/authorize/index',
    name: 'BaseConfigAuthorizeIndex',
    component: () => import('@/views/baseConfig/authorize/index.vue'),
    meta: {
      title: '应用授权',
      permission: [qyPermisstion.EnterManage],
    },
  },
  {
    path: 'baseConfig/toolbar/index',
    name: 'BaseConfigToobarIndex',
    component: () => import('@/views/baseConfig/toolbar/index.vue'),
    meta: {
      title: '聊天工具栏',
      permission: [qyPermisstion.MsgAuditEditConfig],
    },
  },
]

// 企微客服
const customerServiceRoute = [
  {
    path: 'customerService/mall/list',
    name: 'CustomerServiceMallList',
    component: () => import('@/views/customerService/mall/list.vue'),
    meta: {
      title: '项目客服',
      permission: [qyPermisstion.CorpKfList],
    },
  },
  {
    path: 'customerService/mall/detail',
    name: 'CustomerServiceMallDetail',
    component: () => import('@/views/customerService/mall/detail.vue'),
    meta: {
      title: '项目客服配置',
      activeMenu: 'CustomerServiceMallList',
      permission: [qyPermisstion.CorpKfEdit],
    },
  },
]

// 内容管理
const contentRoute = [
  {
    path: 'content/material/list',
    name: 'ContentMaterialList',
    component: () => import('@/views/content/material/list.vue'),
    meta: {
      title: '素材库管理',
      permission: [qyPermisstion.MaterialList],
    },
  },
  {
    path: 'content/knowledgeBase/list',
    name: 'ContentKnowledgeBaseList',
    component: () => import('@/views/content/knowledgeBase/list.vue'),
    meta: {
      title: '知识库管理',
      permission: [qyPermisstion.KnowledgeBaseList],
    },
  },
  {
    path: 'content/knowledgeBase/detail',
    name: 'ContentKnowledgeBaseDetail',
    component: () => import('@/views/content/knowledgeBase/detail.vue'),
    meta: {
      title: '知识库管理',
      activeMenu: 'ContentKnowledgeBaseList',
      permission: [qyPermisstion.KnowledgeBaseEdit],
    },
  },
  {
    path: 'content/scriptLibrary/list',
    name: 'ContentScriptLibraryList',
    component: () => import('@/views/content/scriptLibrary/list.vue'),
    meta: {
      title: '话术库管理',
      permission: [qyPermisstion.ScriptLibraryList],
    },
  },
  {
    path: 'content/scriptLibrary/detail',
    name: 'ContentScriptLibraryDetail',
    component: () => import('@/views/content/scriptLibrary/detail.vue'),
    meta: {
      title: '话术库管理',
      activeMenu: 'ContentScriptLibraryList',
      permission: [qyPermisstion.ScriptLibraryEdit],
    },
  },
]
// 首页看板
const signboard = [
  {
    path: 'signboard/index',
    name: 'signboardIndex',
    component: () => import('@/views/signboard/index.vue'),
    meta: {
      title: '首页看板',
    },
  },
]
//数据统计
const dataStatistics = [
  {
    path: 'dataStatistics/customers',
    name: 'dataStatisticsCustomers',
    component: () => import('@/views/dataStatistics/customers.vue'),
    meta: {
      title: '客户数据统计',
    },
  },
  {
    path: 'dataStatistics/qun',
    name: 'dataStatisticsQun',
    component: () => import('@/views/dataStatistics/qun.vue'),
    meta: {
      title: '客户群数据统计',
    },
  },
  {
    path: 'dataStatistics/contact',
    name: 'dataStatisticsContact',
    component: () => import('@/views/dataStatistics/contact.vue'),
    meta: {
      title: '客户联系人统计',
    },
  },
]
// 权益管理
const equityRoute = [
  {
    path: 'equity/invest/list',
    name: 'EquityInvestList',
    component: () => import('@/views/equity/invest/list.vue'),
    meta: {
      title: '权益投放',
      permission: [qyPermisstion.EquityInvestmentJobList],
    },
  },
  {
    path: 'equity/invest/detail',
    name: 'EquityInvestListDetail',
    component: () => import('@/views/equity/invest/detail.vue'),
    meta: {
      title: '权益投放',
      activeMenu: 'EquityInvestList',
      permission: [qyPermisstion.EquityInvestmentJobEdit],
    },
  },
]

// 会话存档
const msgAuditRoute = [
  {
    path: 'msgAudit/config',
    name: 'msgAuditConfig',
    component: () => import('@/views/msgAudit/config.vue'),
    meta: {
      title: '会话存档配置',
      activeMenu: 'BaseConfigAuthorizeIndex',
      permission: [qyPermisstion.MsgAuditEditConfig],
    },
  },
  {
    path: 'msgAudit/groupConfig',
    name: 'msgAuditGroupConfig',
    component: () => import('@/views/msgAudit/group_config.vue'),
    meta: {
      title: '会话存档配置',
      appId: '15', // 集团版
      activeMenu: 'OrganizationAuthorize',
      permission: [qyPermisstion.MsgAuditEditConfig],
    },
  },
  {
    path: 'msgAudit/list',
    name: 'msgAuditList',
    component: () => import('@/views/msgAudit/list.vue'),
    meta: {
      title: '会话记录',
      permission: [qyPermisstion.MsgAuditList],
    },
  },
]

const Wecom: Array<RouteRecordRaw> = [
  {
    path: '/a/wecom',
    component: Layout,
    meta: {
      title: '企微',
    },
    children: [
      ...accountRoute,
      ...operationsManagementRoute,
      ...baseConfigRoute,
      ...communityRoute,
      ...customerServiceRoute,
      ...contentRoute,
      ...organizational,
      ...signboard,
      ...dataStatistics,
      ...equityRoute,
      ...msgAuditRoute,
    ],
  },
]

export default Wecom
