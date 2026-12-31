const customRoute = [
  {
    // 车辆绑定页
    rule: '/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage',
    path: '/BindCar/BindCarManageV2_c',
    subpackage: 'views/park',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 5,
    },
  },
]

module.exports = customRoute
