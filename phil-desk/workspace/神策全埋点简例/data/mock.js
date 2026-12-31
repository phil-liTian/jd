const entries = [
  { id: 'recommend', name: '推荐好物', icon: '荐', color: '#e8efff', ink: '#506fe5' },
  { id: 'new', name: '新品上架', icon: '新', color: '#fff0e7', ink: '#d7833a' },
  { id: 'offer', name: '限时优惠', icon: '惠', color: '#f1eaff', ink: '#8961c1' },
  { id: 'popular', name: '人气精选', icon: '热', color: '#e6f4ef', ink: '#388c73' }
]

const product = {
  id: 'mock_cup_001',
  name: '随行咖啡杯',
  description: '轻巧随行，把日常装进一杯好心情',
  price: '39.00',
  summary: '350ml · 奶油白 · 演示商品'
}

const banners = [
  {
    id: 'banner_weekend',
    tag: 'WEEKEND',
    title: '周末咖啡计划',
    subtitle: '随行咖啡杯 8 折尝鲜',
    icon: '杯',
    color: '#e8eefe',
    ink: '#506fe5',
    targetId: 'recommend'
  },
  {
    id: 'banner_new',
    tag: 'NEW ARRIVAL',
    title: '新品轻巧上架',
    subtitle: '把日常装进一杯好心情',
    icon: '新',
    color: '#fff0e7',
    ink: '#d7833a',
    targetId: 'new'
  },
  {
    id: 'banner_offer',
    tag: 'LIMITED',
    title: '会员限时好价',
    subtitle: '精选好物 39 元带回家',
    icon: '惠',
    color: '#f1eaff',
    ink: '#8961c1',
    targetId: 'offer'
  }
]

const popup = {
  id: 'popup_newcomer',
  name: '新人专享礼',
  summary: '领取 10 元无门槛好物券',
  title: '新朋友，见面礼',
  description: '领取 10 元无门槛好物券，把喜欢的小物带回家。',
  coupon: '¥10',
  cta: '立即领取',
  claimedCta: '已领取'
}

const exposureZone = {
  id: 'exposure_zone',
  name: '曝光专区',
  title: '出现即上报',
  description: '滚动到此区域进入可视区时自动上报一次 $MPExposure，离开后再次进入会重新上报。',
  icon: '曝'
}

const demoSources = {
  carousel: { id: 'carousel', name: '精选轮播' }
}

const defaultRegions = [
  { id: 'kingkong', name: '发现好物', layout: 'grid', enabled: true, itemIds: entries.map(item => item.id) }
]

function getEntry(id) {
  return entries.find(item => item.id === id)
}

module.exports = { entries, product, banners, popup, exposureZone, demoSources, defaultRegions, getEntry }
