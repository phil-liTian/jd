import commonBehavior from '../commonBehavior.js'
import { getAreaPage } from '../../apis/hbjt'
import { getCachedLocation } from '../../extraUtils/getLocation'
import { frontBaseUrl } from '../../apis/apiConfig'

Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
    },
  },
  data: {
    // 左卡：交投文旅轮播列表
    cultureList: [],
    // 当前轮播索引
    cultureIdx: 0,
    // 右卡：景区购票列表
    ticketList: [],
    // 景区列表页 URL
    scenicspotsListUrl: '',
    // 景区详情页 URL
    scenicspotsDetailUrl: '',
  },
  ready () {
    this.initUrls()
    this.getList()
  },
  methods: {
    initUrls () {
      const { domain, mallId } = getApp().globalData
      const listBase = `${domain}${frontBaseUrl}/routerPlanner/scenicspotsList?mallId=${mallId}`
      const detailBase = `${domain}a/custom/13022/scenicspotsDetail/index?mallId=${mallId}`
      this.setData({
        scenicspotsListUrl: `${listBase}&lat=&lng=`,
        scenicspotsDetailUrl: `${detailBase}&lat=&lng=&areaNo=`,
      })
      getCachedLocation().then(res => {
        const { latitude: lat, longitude: lng } = res
        this.setData({
          scenicspotsListUrl: `${listBase}&lat=${lat}&lng=${lng}`,
          scenicspotsDetailUrl: `${detailBase}&lat=${lat}&lng=${lng}&areaNo=`,
        })
      }).catch(() => {})
    },
    getList () {
      getAreaPage({
        pageIndex: 1,
        pageSize: 4,
        areaType: 3,
      }).then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const list = res.d.data.data || []
        // 左卡：文旅介绍轮播
        const cultureList = list.map(n => {
          const rawTags = n.scenicTags
          let scenicTags = []
          if (Array.isArray(rawTags)) {
            scenicTags = rawTags.filter(Boolean)
          } else if (rawTags && typeof rawTags === 'string') {
            scenicTags = rawTags.split(/[,，|、]/).map(s => s.trim()).filter(Boolean)
          }
          return {
            areaNo: n.areaNo || '',
            image: n.publicizePicture || n.mainPicture || '',
            title: n.serviceAreaName || '',
            subTitle: n.serviceAreaSimpleName || '',
            scenicTags,
          }
        })
        // 右卡：景区购票列表
        const ticketList = list.map(n => ({
          areaNo: n.areaNo || '',
          image: n.mainPicture || '',
          name: n.serviceAreaName || '',
          price: n.scenicStartingPrice || n.scenicTicketPrice || n.ticketPrice || n.minPrice || '',
          scenicTicketAppletPath: n.scenicTicketAppletPath || '',
          scenicTicketAppletAppid: n.scenicTicketAppletAppid || '',
        }))
        this.setData({ cultureList, ticketList: ticketList.slice(0,3 ) })
      })
    },
    onCultureChange (e) {
      this.setData({ cultureIdx: e.detail.current })
    },
    handleTicketBuy (e) {
      const { index } = e.currentTarget.dataset
      const { ticketList, scenicspotsDetailUrl } = this.data
      const item = ticketList[index]
      if (!item) {
        return
      }
      const { scenicTicketAppletPath: path, scenicTicketAppletAppid: appid, areaNo } = item
      // 有购票小程序信息，跳转小程序购票
      if (path && appid) {
        const { domain, mallId } = getApp().globalData
        const url = path.startsWith('https:')
          ? `/views/web/index?H=1&path=${path}`
          : `${domain}a/liteapp/${mallId}/navigateToMiniProgram?appId=${appid}&path=${path}?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`
        this.gotoPage({ currentTarget: { dataset: { url } } })
        return
      }
      // 无购票小程序信息，跳转景区详情
      this.gotoPage({ currentTarget: { dataset: { url: scenicspotsDetailUrl + areaNo } } })
    },
  },
})
