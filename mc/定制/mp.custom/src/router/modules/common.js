import Layout from "@/layout";
const common = [
  {
    path: "/a/custom/common",
    component: Layout,
    redirect: "/a/custom/common/batchopencard",
    children: [
      {
        path: "BatchOpenCard",
        component: () => import("@/views/custom/common/batchopencard.vue"),
        name: "BatchOpenCard",
        meta: { title: "批量开卡", icon: "BatchOpenCard", affix: true, mall: true }
      },
      {
        path: "TagManageList",
        component: () => import("@/views/custom/common/tagmanagelist.vue"),
        name: "BatchOpenCard",
        meta: { title: "会员标签管理", icon: "TagManageList", affix: true, mall: true }
      }
      ,
      {
        path: "TagEdit",
        component: () => import("@/views/custom/common/tagedit.vue"),
        name: "TagEdit",
        meta: { title: "会员标签管理", icon: "TagEdit", affix: true, mall: true ,activeMenu: "TagManageList" }
      }
      ,
      {
        path: "QRCodeSetting",
        component: () => import("@/views/custom/common/qrcodesetting.vue"),
        name: "QRCodeSetting",
        meta: { title: "无感积分授权地址配置", icon: "QRCodeSetting", affix: true, mall: true }
      },
      {
        path: "templatepage/templatelist",
        component: () => import("@/views/custom/common/templatepage/templatelist.vue"),
        name: "templatelist",
        meta: { title: "定制页面配置列表", icon: "QRCodeSetting", affix: true, mall: true }
      },
      {
        path: "templatepage/templatemodule",
        component: () => import("@/views/custom/common/templatepage/templatemodule.vue"),
        name: "templatemodule",
        meta: { title: "编辑定制页面配置", icon: "QRCodeSetting", affix: true, mall: true }
      },
      {
        path: "templatepage/TemplateDemographic",
        component: () => import("@/views/custom/common/templatepage/TemplateDemographic.vue"),
        name: "TemplateDemographic",
        meta: { title: "定制页面流量统计", icon: "QRCodeSetting", affix: true, mall: false }
      },
      {
        path: "templatepage/CustomGraphic",
        component: () => import("@/views/custom/common/templatepage/CustomGraphic.vue"),
        name: "CustomGraphic",
        meta: { title: "定制流量统计", icon: "QRCodeSetting", affix: true, mall: false }
      }

      
      ,
      {
        path: "mqevent",
        component: () => import("@/views/custom/common/mqevent.vue"),
        name: "mqevent",
        meta: { title: "MQ事件订阅管理", icon: "mqevent", affix: true }
      }
      ,
      {
        path: "trdchannel",
        component: () => import("@/views/custom/common/trdchannel/trdchannelist.vue"),
        name: "trdchannel",
        meta: { title: "3rd渠道接口配置", icon: "trdchannel", affix: true }
      }
      ,
      {
        path: "Edittrdchannel",
        component: () => import("@/views/custom/common/trdchannel/Edittrdchannel.vue"),
        name: "Edittrdchannel",
        meta: { title: "编辑3rd渠道接口配置", icon: "Edittrdchannel", affix: true }
      },
      // 配置管理路由
      {
        path: "ConfigEdit/:key?",
        component: () => import("@/views/custom/common/configList/ConfigEdit.vue"),
        name: "ConfigEdit",
        meta: { title: "配置管理", icon: "ConfigEdit", affix: true, mall: true, activeMenu: "ConfigList" },
        hidden: true
      },
      // 配置详情页路由
      {
        path: "ConfigDetail/:key",
        component: () => import("@/views/custom/common/configList/ConfigDetail.vue"),
        name: "ConfigDetail",
        meta: { title: "配置详情", icon: "ConfigDetail", affix: true, mall: true, activeMenu: "ConfigList" },
        hidden: true
      },
        {
        path: "ConfigEdit2/:key?",
        component: () => import("@/views/custom/common/configList2/ConfigEdit.vue"),
        name: "ConfigEdit2",
        meta: { title: "配置管理", icon: "ConfigEdit2", affix: true, mall: true, activeMenu: "ConfigList2" },
        hidden: true
      },
      {
        path: "ConfigDetail2/:key",
        component: () => import("@/views/custom/common/configList2/ConfigDetail.vue"),
        name: "ConfigDetail2",
        meta: { title: "配置详情", icon: "ConfigDetail", affix: true, mall: true, activeMenu: "ConfigList2" },
        hidden: true
      },
       {
        path: "ConfigList2/index",
        component: () => import("@/views/custom/common/configList2/index.vue"),
        name: "ConfigIndex",
        meta: { title: "配置列表", icon: "ConfigList2", mall: true }
      },
    ]
  }
];
export default common;
