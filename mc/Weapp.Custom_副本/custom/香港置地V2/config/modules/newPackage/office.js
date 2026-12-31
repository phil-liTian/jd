// 办公项目简介与楼栋列表、详情：C-09 至 C-12
module.exports = [
  {
    // 办公服务与空间（设施详情独立页，纵向卡片列表）
    rule: '/a\\/custom\\/\\d*\\/office\\/facilityDetail(?:\\?|$)',
    path: '/office/FacilityDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/office\\/facilityList(?:\\?|$)',
    path: '/office/FacilityList/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/office\\/officeBuildingDetail(?:\\?|$)',
    path: '/office/BuildingDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/office\\/officeBuildingList(?:\\?|$)',
    path: '/office/BuildingList/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/office\\/index(?:\\?|$)',
    path: '/office/index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
]
