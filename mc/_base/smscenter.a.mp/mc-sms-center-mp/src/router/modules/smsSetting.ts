import Layout from '@/layout/index.vue'
const smsSetting = [
  {
    path: '/a/smscenter',
    component: Layout,
    children: [
      {
        path: 'smsSetting/list',
        component: () => import('@/views/smsSetting/list.vue'),
        name: 'smsSettingManageList',
        meta: { title: '短信配置', affix: true, mall: true, },
      },
      {
        path: 'smsSetting/edit',
        component: () => import('@/views/smsSetting/edit.vue'),
        name: 'smsSettingManageEdit',
        meta: { title: '项目短信配置信息', affix: true, mall: true ,activeMenu: "smsSettingManageList"},
      },
      {
        path: 'smsSetting/shortcutEdit',
        component: () => import('@/views/smsSetting/shortcutEdit.vue'),
        name: 'smsSettingManageShortcutEdit',
        meta: { title: '快捷短信配置', affix: true, mall: true ,activeMenu: "smsSettingManageList"},
      },
    ],
  },
]

export default smsSetting
