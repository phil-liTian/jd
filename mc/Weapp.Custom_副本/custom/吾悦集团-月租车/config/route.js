/*
 * @Author: lqiao
 * @Date: 2022-01-20 11:09:29
 * @LastEditTime: 2022-03-04 17:22:45
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\config\route.js
 */

const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/index',
    subpackage: 'views/user',
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
  },
  //登录
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity_c/identity',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //切换商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/changeshop',
    path: '/changeshop/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //搜索切换商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/searchshop',
    path: '/searchshop/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //包月规则
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/monthlyRule',
    path: '/monthly-rule/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //车主车辆管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/carManage',
    path: '/car-manage/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //订单管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/orderManage',
    path: '/order-manage/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //订单详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/orderDetail',
    path: '/order-detail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //绑定车牌step1
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/bindLPStep1',
    path: '/bind-lp-step1/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //绑定车牌step2
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/bindLPStep2',
    path: '/bind-lp-step2/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 支付记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/paymentRecords',
    path: '/payment-records/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 支付结果
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/paymentResult',
    path: '/payment-result/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 申请记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/applicationRecords',
    path: '/application-records/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 申请开票
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/billingList',
    path: '/billing-list/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 开票记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/billingHistoryList',
    path: '/billing-history-list/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 申请包月
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/applicationMonthly',
    path: '/application-monthly/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 申请详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/applicationDetail',
    path: '/application-detail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 申请详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wyyzc\\/agreement',
    path: '/agreement/agreement',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
]
module.exports = customRoute
