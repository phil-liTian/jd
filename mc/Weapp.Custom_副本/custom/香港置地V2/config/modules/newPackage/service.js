/**
 * 香港置地V2 服务路由：服务首页与各服务功能页统一注册。
 * path 为各 subpackage 内的相对路径，保留原有规则、埋点及鉴权配置。
 */
module.exports = [
  // 通行管理（会员码）：作为 service 的子路径，必须排在服务首页规则之前
  {
    rule: '/a\\/custom\\/\\d*\\/service\\/passManage\\/index(?:\\?|$)',
    path: '/service/passManage/index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15 },
  },
  // 在线管家：作为 service 的子路径，必须排在服务首页规则之前
  {
    rule: '/a\\/custom\\/\\d*\\/service\\/butler(?:\\?|$)',
    path: '/service/butler/index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15 },
  },
  // 服务首页
  {
    rule: '/a\\/custom\\/\\d*\\/service(?:\\?|$)',
    path: '/service/index/index',
    subpackage: 'newPackage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 15,
      mrk: '', // 埋点工具当前不可用，待人工回填
    },
  },
  {
    // 四类服务共用新页面，保留标准版 service/detail 的 id 查询入口。
    rule: '/a\\/content\\/\\d*\\/service\\/customDetail',
    path: '/service/customDetail/index',
    subpackage: 'views/content',
    isNew: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 公寓／办公可用设施列表，具体类型由后续页面参数区分。
    rule: '/a\\/content\\/\\d*\\/facility\\/list',
    path: '/facility/list/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 可用设施详情
    rule: '/a\\/content\\/\\d*\\/facility\\/detail',
    path: '/facility/detail/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 办公租赁入口
    rule: '/a\\/content\\/\\d*\\/officeLeasing\\/index',
    path: '/officeLeasing/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 公寓账单查询；查看权限由后端账单接口校验。
    rule: '/a\\/content\\/\\d*\\/billing\\/index',
    path: '/billing/index',
    subpackage: 'views/content',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15 },
  },
  {
    // 班车服务
    rule: '/a\\/content\\/\\d*\\/shuttle\\/index',
    path: '/shuttle/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 电器说明公寓入口
    rule: '/a\\/content\\/\\d*\\/appliance\\/index',
    path: '/appliance/index/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 电器说明列表
    rule: '/a\\/content\\/\\d*\\/appliance\\/list',
    path: '/appliance/list/index',
    subpackage: 'views/content',
    isNew: true,
    meta: { businessSrc: 15 },
  },
  {
    // 报事报修身份校验及缺省页
    rule: '/a\\/content\\/\\d*\\/repair\\/index',
    path: '/repair/index',
    subpackage: 'views/content',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15 },
  },
]
