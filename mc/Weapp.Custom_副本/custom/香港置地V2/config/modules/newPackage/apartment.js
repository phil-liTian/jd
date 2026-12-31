// 香港置地V2 公寓 Apartment（新增自建分包 newPackage 页面）
// 要点：
// 1. isNew: true —— 标准 routeConfig 无此路由，需作为新增定制路由注入 routeConfig.custom
// 2. subpackage: 'newPackage' —— 文件位于 custom/香港置地V2/newPackage/，构建时自动新建 newPackage 分包并注册到 app.json
// 3. path 用分包内相对路径 /apartment/index，构建会自动拼成 /newPackage/apartment/index
// 4. 主页规则用 (?:\?|$) 锚定结尾，避免后续新增子页面（如 apartment/detail）被主页误匹配
const apartmentRoute = [
  {
    // 公寓服务与空间（设施详情独立页，纵向卡片列表），设施取 C-04 品牌详情
    rule: '/a\\/custom\\/\\d*\\/apartment\\/facilityDetail(?:\\?|$)',
    path: '/apartment/FacilityDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 公寓可用预约列表，设施取 C-04 品牌详情
    rule: '/a\\/custom\\/\\d*\\/apartment\\/facilityList(?:\\?|$)',
    path: '/apartment/FacilityList/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 公寓户型详情
    rule: '/a\\/custom\\/\\d*\\/apartment\\/roomDetail(?:\\?|$)',
    path: '/apartment/RoomDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 公寓品牌详情
    rule: '/a\\/custom\\/\\d*\\/apartment\\/brandDetail(?:\\?|$)',
    path: '/apartment/BrandDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 公寓子品牌列表
    rule: '/a\\/custom\\/\\d*\\/apartment\\/brandList(?:\\?|$)',
    path: '/apartment/BrandList/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 公寓首页
    rule: '/a\\/custom\\/\\d*\\/apartment\\/index(?:\\?|$)',
    path: '/apartment/Index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = apartmentRoute
