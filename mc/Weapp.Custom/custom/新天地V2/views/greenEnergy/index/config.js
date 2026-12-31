export const topTagList = [
  {
    label: '我的绿心',
    icon: 'https://i1.mallcoo.cn/sp_mall/7b77j4b5-0285-4fb5-aede-6351e3c0083d.png',
    valueKey: 'UsableIntegral',
    urlKey: 'valueDetail',
  },
  {
    label: '荣誉证书',
    icon: 'https://i1.mallcoo.cn/sp_mall/707dj885-7e8e-40f3-acfc-53c18a1de2ea.png',
    valueKey: 'CertificateNum',
    urlKey: 'myCertificate',
  },
  {
    label: '我的卡券',
    icon: 'https://i1.mallcoo.cn/sp_mall/7876j87b-3e7d-4467-8f48-86cd4f94e319.png',
    valueKey: 'couponCount',
    urlKey: 'coupon',
  },
]

export function setUrl() {
  const { domain, mallId } = getApp().globalData
  return {
    // 首页
    index: `${domain}a/custom/${mallId}/greenEnergy/index`,
    // 我的证书
    myCertificate: `${domain}a/custom/${mallId}/greenEnergy/myCertificate`,
    // 商户列表
    shoppingList: `${domain}a/custom/${mallId}/greenEnergy/shoppingList`,
    // 商户详情
    shoppingDetail: `${domain}a/custom/${mallId}/greenEnergy/shoppingDetail?id=`,
    // 捐赠列表
    donationList: `${domain}a/custom/${mallId}/greenEnergy/donationList`,
    // 捐赠详情
    donationDetail: `${domain}a/custom/${mallId}/greenEnergy/donationDetail?id=`,
    // 个人中心
    user: `${domain}a/custom/${mallId}/greenEnergy/user`,
    // 攻略
    strategy: `${domain}a/custom/${mallId}/greenEnergy/strategy`,
    // 积分换绿心
    jifenExchangeGreenEnergy: `${domain}a/custom/${mallId}/greenEnergy/jifenExchangeGreenEnergy`,
    // 排行
    rank: `${domain}a/custom/${mallId}/greenEnergy/rank`,
    // 绿心明细
    valueDetail: `${domain}a/custom/${mallId}/greenEnergy/valueDetail`,
    // 礼品
    coupon: `${domain}a/coupon/${mallId}`,
    activityRecord: `${domain}a/hui/${mallId}/activity/greenEnergySignUpRecord?categoryId=`,
  }
}

export const greenValuePosition = [
  {
    width: 113,
    height: 113,
    bottom: 50,
    left: 330,
  },
  {
    width: 85,
    height: 85,
    bottom: 170,
    left: 204,
  },
  {
    width: 85,
    height: 85,
    bottom: 160,
    left: 487,
  },
  {
    width: 85,
    height: 85,
    bottom: 80,
    left: 70,
  },
  {
    width: 85,
    height: 85,
    bottom: 35,
    left: 590,
  },

  {
    width: 85,
    height: 85,
    bottom: 75,
    left: 648,
  },
]
// 积分类型(1：消费绿心，2：iTiandi积分兑换，3:公益捐赠)
export const integralTypeList = ['', '消费绿心', 'iTiandi积分兑换', '公益捐赠']
