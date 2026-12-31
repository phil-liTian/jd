// 项目层/微信公众号配置
import Layout from '@/layout/index.vue'
const weixinConfig = [
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'weixin/menu',
        name: 'menu',
        component: () => import('@/views/weixin/menu/index.vue'),
        meta: {
          title: '微信3x5菜单',
          mall: true,
          PermissionName: 'WeixinMenuList',
        },
      },
      {
        path: 'weixin/menu/edit',
        name: 'menuEdit',
        component: () => import('@/views/weixin/menu/edit.vue'),
        meta: {
          title: '微信3x5菜单编辑',
          mall: true,
          activeMenu: 'menu',
          PermissionName: 'WeixinMenuEdit',
        },
      },
      {
        path: 'weixin/defaultReply',
        name: 'defaultReply',
        component: () => import('@/views/weixin/defaultReply/index.vue'),
        meta: {
          title: '默认回复',
          mall: true,
          PermissionName: 'WeixinDefaultReply',
        },
      },
      {
        path: 'weixin/salutatory',
        name: 'salutatory',
        component: () => import('@/views/weixin/salutatory/index.vue'),
        meta: {
          title: '欢迎词',
          mall: true,
          PermissionName: 'WeixinSalutatorys',
        },
      },
      {
        path: 'weixin/keyword',
        name: 'keyword',
        component: () => import('@/views/weixin/keyword/index.vue'),
        meta: {
          title: '关键词回复',
          mall: true,
          PermissionName: 'WeixinKeywordsList',
        },
      },
      {
        path: 'weixin/keyword/edit',
        name: 'keywordEdit',
        component: () => import('@/views/weixin/keyword/edit.vue'),
        meta: {
          title: '关键词回复编辑',
          mall: true,
          activeMenu: 'keyword',
          PermissionName: 'WeixinKeywordsEdit',
        },
      },
      {
        path: 'weixin/material/all',
        name: 'materialAll',
        component: () => import('@/views/weixin/material/all.vue'),
        meta: {
          title: '微信素材管理',
          mall: true,
          PermissionName: 'WeixinTemplateList',
        },
      },
      {
        path: 'weixin/articleTemplate',
        name: 'articleTemplate',
        component: () => import('@/views/weixin/articleTemplate/index.vue'),
        meta: {
          title: '微信图文素材',
          mall: true,
          PermissionName: '--',
        },
      },
    ],
  },
]

export default weixinConfig
