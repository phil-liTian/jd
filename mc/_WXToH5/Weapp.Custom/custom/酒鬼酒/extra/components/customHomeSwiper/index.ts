// @ts-ignore
import common from '../../../utils/common.js'
import { getFocusPhotos, getHomePageConfig } from '../../../extra/apis/common'

function dateDiff(date: Date | string) {
  const now: number = Date.now()
  const lastDate: Date = typeof date === 'string' ? new Date(date?.replace('-', '/')) : date
  const lastDateTime: number = lastDate.getTime()
  const diff = now - lastDateTime
  let residue = diff
  const secondTime = 1000
  const minutesTime = 60 * secondTime
  const hoursTime = 60 * minutesTime
  const dayTime = 24 * hoursTime
  const yearTime = 365 * dayTime
  const year = Math.floor(diff / yearTime)
  residue = residue - yearTime * year
  const day = Math.floor(residue / dayTime)
  residue = residue - dayTime * day
  const hours = Math.floor(residue / hoursTime)
  residue = residue - hours * hoursTime
  const minutes = Math.floor(residue / minutesTime)
  residue = residue - minutes * minutesTime
  const seconds = Math.floor(residue / secondTime)
  return `${year > 0 ? `${year}年` : ''}${day > 0 ? `${day}天` : ''}${hours > 0 ? `${hours}小时` : ''}${minutes > 0 ? `${minutes}分` : ''}${
    seconds > 0 ? `${Math.floor(seconds)}秒` : ''
  }`
}

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    imageOptions: {
      // folder: 'jpg',
    },
    timer: 0,
    EarliestDateOrigin: null,
    showCurrent: 0,
    list: [],
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    url: {},
  },
  ready() {
    this.getList()
    this.getHomePageConfig()
    const { mallId, domain } = getApp().globalData
    this.setData({
      'url.bodegaUrl': `${domain}a/custom/${mallId}/shopping/bodega/index`,
      'url.custommade': `${domain}a/custom/${mallId}/shopping/custommade`,
      'url.weixinService': `${domain}a/home/${mallId}/Feedback/List`,
      'url.descUrl': `${domain}a/custom/${mallId}/home-desc`,
    })
  },
  pageLifetimes: {
    show() {
      /* 恢复倒计时 */
      if (this.data.EarliestDateOrigin) {
        this.setTimer()
      }
    },
    hide() {
      /* 暂停倒计时 */
      clearInterval(this.data.timer)
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getHomePageConfig() {
      getHomePageConfig().then(res => {
        if (!res.d) {
          return
        }
        const { ServiceMobile, EarliestDate } = res.d
        getApp().globalData.serviceMobile = ServiceMobile
        this.setData({
          serviceMobile: ServiceMobile,
          EarliestDateOrigin: EarliestDate,
          earliestDate: dateDiff(EarliestDate || new Date()),
        })
        this.setTimer()
      })
    },
    setTimer() {
      const { EarliestDateOrigin, timer } = this.data
      timer && clearInterval(timer)
      // @ts-ignore
      this.data.timer = setInterval(() => {
        this.setData({
          earliestDate: dateDiff(EarliestDateOrigin || new Date()),
        })
      }, 1000)
    },
    //跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    getList() {
      getFocusPhotos({
        Code: 'JGJHOMESWIPER',
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          list: res.d,
        })
      })
    },
    changeHandler(e) {
      const { current } = e.detail
      this.setData({
        showCurrent: current,
      })
    },
    callService() {
      wx.makePhoneCall({
        phoneNumber: getApp().globalData.serviceMobile,
      })
    },
    customerServer() {
      let url = 'https://ywj.soboten.com/chat/h5/v2/index.html?sysnum=2cba617812d346d0b80c118c28d0ca51&channelid=3'
      common.goRoutePage(url)
    },
  },
})
