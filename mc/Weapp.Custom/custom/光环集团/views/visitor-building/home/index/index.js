import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import { getNJGHHomePageConfig } from '../../../../extra/apis/customv3'

// 静态资源 URL
const ASSETS = {
  // 背景图
  bgImage: 'https://i1.mallcoo.cn/sp_mall/84d20122-8eea-4420-9de8-f14d9fabccc2.jpg',
  // 顶部主视觉标题
  titleImage: 'https://i1.mallcoo.cn/sp_mall/89d20a38-029c-4d5b-8707-e5be146b5940.png',
  // 建筑插画
  buildingImage: 'https://i1.mallcoo.cn/sp_mall/84d90dcb-57a9-451c-a691-b32973d0aa7a.png',
  // 中部导航线条
  lineBase: 'https://i1.mallcoo.cn/sp_mall/83d10fb7-3625-40e0-916c-ab082f42ff2a.png',
  lineSmallLeft: 'https://i1.mallcoo.cn/sp_mall/81da08e1-a115-4138-8444-d4146546c580.png',
  lineSmallRight: 'https://i1.mallcoo.cn/sp_mall/84dc0baa-54fd-4359-983a-b333c37dba41.png',
  lineTop: 'https://i1.mallcoo.cn/sp_mall/80de05a6-73fb-4c79-934a-a72d33f7b38f.png',
  // 导航项 label 背景图（接口未返回，使用本地兜底）
  labelBg: 'https://i1.mallcoo.cn/sp_mall/84cbo219-1c53-4c4b-aac1-bb788f6be2a2.png',
}

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    bgImage: ASSETS.bgImage,
    titleImage: ASSETS.titleImage,
    buildingImage: ASSETS.buildingImage,
    lineBase: ASSETS.lineBase,
    lineSmallLeft: ASSETS.lineSmallLeft,
    lineSmallRight: ASSETS.lineSmallRight,
    lineTop: ASSETS.lineTop,
    navItems: [],
    activeIndex: 0,
  },

  onLoad () {
    this.loadHomePageConfig()
  },

  /**
   * 加载首页配置，对接 /NJGH/GetHomePageConfig
   * 返回 data 为 JSON 字符串，需 JSON.parse 解析
   * navButtons 每项含 name/icon/url，icon 为相对路径需拼接前缀
   */
  loadHomePageConfig () {
    getNJGHHomePageConfig({})
      .then(res => {
        // 接口返回完整结构 {m,e,d:{bizCode,msg,data:"...JSON字符串..."}}，业务数据在 res.d.data
        const raw = res && res.d && res.d.data
        let parsed
        try {
          parsed = typeof raw === 'string' ? JSON.parse(raw) : raw
        } catch (e) {
          console.error('[home] JSON.parse error', e)
          return
        }
        const navButtons = parsed && Array.isArray(parsed.navButtons) ? parsed.navButtons : []
        const navItems = navButtons.map(btn => ({
          icon: common.formatImgUrl(btn.icon, 160, 88, 0, 100, '_raw'),
          labelBg: ASSETS.labelBg,
          name: btn.name || '',
          url: btn.url || '',
        }))
        this.setData({ navItems })
      })
      .catch(err => {
        console.error('[home] loadHomePageConfig error', err)
      })
  },

  /**
   * 导航点击：切换选中态并跳转
   * 使用 common.goRoutePage 处理 H5 URL 跳转
   */
  onNavTap (e) {
    const { index, url, routeType } = e.currentTarget.dataset
    this.setData({ activeIndex: index })
    if (!url) return
    common.goRoutePage(url, routeType || 'navigateTo')
  },
}))