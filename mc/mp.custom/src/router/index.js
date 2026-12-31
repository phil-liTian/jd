import Vue from "vue";
import VueRouter from "vue-router";

const originalPush = VueRouter.prototype.push;
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err);
};

Vue.use(VueRouter);

import Layout from "@/layout";
import auth from "./modules/auth";
import custom from "./modules/custom";
import wuyue from "./modules/wuyue";
import jindi from "./modules/jindi";
import ifs from "./modules/ifs";
import ifc from "./modules/ifc";
import parkingreserve from "./modules/parkingreserve";
import common from "./modules/common";
import yidigang from './modules/yidigang'
import shjl from './modules/shjl'
import bfc from "./modules/bfc"
import xytgh from "./modules/xytgh"
import jywy from "./modules/jywy"
import nft from "./modules/nft"
import henglong from "./modules/henglong"
import xtd from "./modules/xtd"
import cydyc from "./modules/cydyc"
import hj from "./modules/hj"
import xidigang from "./modules/xidigang"
import sanlitun from "./modules/sanlitun"
import dlsdgc from "./modules/dlsdgc"

import heyue from "./modules/heyue"
import tianhuan from "./modules/tianhuan"
import jm from "./modules/jm"
import ws from "./modules/wushang"
import zsjt from "./modules/zsjt"
import renheng from "./modules/renheng"
import community from "./modules/community"
import jinguanghua from "./modules/jinguanghua"
import xadyc from "./modules/xadyc"
import xhj from "./modules/xhj"
import shangjia from "./modules/shangjia"
import taikoo from "./modules/taikoo"
import report from "./modules/report"
import jibao from "./modules/jibao"
import szSeaWorld from "./modules/szSeaWorld"
import bonusTransfer from "./modules/bonusTransfer"
import sklongstreet from "./modules/sklongstreet"
import cddyc from "./modules/cddyc"
import zhuoyue from "./modules/zhuoyue"
import points from "./modules/points"
import xgll from "./modules/xgll"
import coupon from "./modules/coupon"
import xinghe from "./modules/xinghe"
import xingheczk from "./modules/xingheCZK"
import xinghepoint from "./modules/xinghePoint"
import bi from "./modules/bi"
import dql from "./modules/dql"
import reward from "./modules/reward"
import huaxi from "./modules/huaxi"
import suning from "./modules/suning"
import gh from "./modules/gh"
import dfxtd from "./modules/dfxtd"
import metazx from "./modules/metazx"
import jiatinghui from "./modules/jiatinghui"
import shopPointConfig from "./modules/shopPointConfig"
import zhaoshang from "./modules/zhaoshang"
import jlcf from "./modules/jlcf"
import ifsReceipt from "./modules/ifsReceipt"
import sltTaikoo from "./modules/sltTaikoo"
import baoanhuaqiang from "./modules/baoanhuaqiang"
import zhonghuan from "./modules/zhonghuan"
import bandao from "./modules/bandao"
import yishidan from "./modules/yishidan"
import hangtiankej from "./modules/hangtiankej"
import zhgjt from "./modules/zhgjt"
import xinjiazhongxin from "./modules/xinjiazhongxin"
import ghPet from "./modules/gh-pet"
import njgh from "./modules/njgh"
import identityDisplay from "./modules/identityDisplay"
import sytgl from "./modules/sytgl"

export const constantRoutes = [
  ...auth,
  ...custom,
  ...wuyue,
  ...jindi,
  ...ifs,
  ...ifc,
  ...common,
  ...parkingreserve,
  ...yidigang,
  ...shjl,
  ...bfc,
  ...xytgh,
  ...jywy,
  ...nft,
  ...henglong,
  ...xtd,
  ...cydyc,
  ...sanlitun,
  ...dlsdgc,
  ...hj,
  ...xidigang,
  ...heyue,
  ...tianhuan,
  ...jm,
  ...ws,
  ...zsjt,
  ...renheng,
  ...community,
  ...jinguanghua,
  ...xadyc,
  ...xhj,
  ...shangjia,
  ...taikoo,
  ...report,
  ...jibao,
  ...szSeaWorld,
  ...bonusTransfer,
  ...sklongstreet,
  ...zhuoyue,
  ...cddyc,
  ...points,
  ...xgll,
  ...coupon,
  ...xinghe,
  ...xingheczk,
  ...xinghepoint,
  ...bi,
  ...dql,
  ...reward,
  ...huaxi,
  ...suning,
  ...gh,
  ...dfxtd,
  ...metazx,
  ...jiatinghui,
  ...shopPointConfig,
  ...zhaoshang,
  ...jlcf,
  ...ifsReceipt,
  ...sltTaikoo,
  ...baoanhuaqiang,
  ...zhonghuan,
  ...bandao,
  ...yishidan,
  ...hangtiankej,
  ...zhgjt,
  ...xinjiazhongxin,
  ...ghPet,
  ...njgh,
  ...identityDisplay,
  ...sytgl,
  {
    path: "/a/dashboard",
    redirect: "/a/dashboard/index",
    component: Layout,
    children: [
      {
        path: "index",
        component: () => import("@/views/home/index.vue"),
        name: "dashboard",
        meta: { title: "Dashboard", icon: "dashboard", affix: true, mall: true }
      },
      {
        path: "edit",
        component: () => import("@/views/home/edit.vue"),
        name: "edit",
        meta: { title: "Edit", icon: "edit", affix: true, mall: true }
      }
    ]
  },
  {
    path: "/a/custom/404",
    component: () => import("@/views/404")
  },
  {
    path: "/a/custom/laike",
    component: () => import("@/views/auth/laike"),
    meta: { title: "来客地图授权"}
  },
  {
    path: "/a/custom/jdsso",
    component: () => import("@/views/custom/jindi/ssopage.vue"),
  },
  { path: "*", redirect: "/a/custom/404", hidden: true }
];

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;