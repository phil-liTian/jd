import Layout from "@/layout";
const custom = [
  {
    path: "/a/msg2/customgroup",
    component: Layout,
    children: [
      {
        path: "list",
        name: 'CustomgroupList',
        component: () => import("@/views/custom/list"),
        meta: { title: "客户群发", mall: true, menuidentify: '/a/wecom/', activeMenu: 'CustomgroupList', pushName: 'CustomgroupConfigs' }
      },{
        path: "configs",
        name: 'CustomgroupConfigs',
        component: () => import("@/views/custom/configs"),
        meta: { title: "客户群发配置", mall: true, activeMenu: 'CustomgroupList', menuidentify: '/a/wecom/' }
      },{
        path: "grouplist",
        name: 'CustomgroupGroupList',
        component: () => import("@/views/custom/list"),
        meta: { title: "客户群群发", mall: true, menuidentify: '/a/wecom/', activeMenu: 'CustomgroupGroupList', pushName: 'CustomgroupConfigsGroup' }
      },{
        path: "groupconfigs",
        name: 'CustomgroupConfigsGroup',
        component: () => import("@/views/custom/configsGroup"),
        meta: { title: "客户群群发配置", mall: true, activeMenu: 'CustomgroupGroupList', menuidentify: '/a/wecom/' }
      },{
        path: "momentlist",
        name: 'CustomgroupMomentList',
        component: () => import("@/views/custom/list"),
        meta: { title: "朋友圈群发", mall: true, menuidentify: '/a/wecom/', activeMenu: 'CustomgroupMomentList', pushName: 'CustomgroupConfigsMoment' }
      },{
        path: "momentconfigs",
        name: 'CustomgroupConfigsMoment',
        component: () => import("@/views/custom/configsMoment"),
        meta: { title: "朋友圈群发配置", mall: true, activeMenu: 'CustomgroupMomentList', menuidentify: '/a/wecom/' }
      }
    ]
  }
];
export default custom;