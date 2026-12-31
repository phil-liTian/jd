import common from '../../../utils/common.js'
import { getFocusPhotos, getHomePageConfig } from '../../../extra/apis/common'
const api = require('../../../utils/config/api.js')
function dateDiff(date) {
  const now = Date.now()
  const lastDate = typeof date === 'string' ? new Date(date === null || date === void 0 ? void 0 : date.replace('-', '/')) : date
  const lastDateTime = lastDate.getTime()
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
  properties: {
    from: {
      type: String,
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    qwId: '',
    imageOptions: {
      // folder: 'jpg',
    },
    timer: 0,
    EarliestDateOrigin: null,
    showCurrent: 0,
    list: [],
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    url: {},
    testParam: JSON.stringify({
      code: 'none',
      mallId: getApp().globalData.mallId,
      from: 'miniApp',
    }),
    customerFields: {
      '06190f0274b24e65991ca64a759c1dfd': '游客', // 用户姓名
      d743402b950f4edd82f110f58f26c638: '', // 手机号码
      f0f61c501de34f0289cea65915efa1f2: '', // 会员卡级
      '3fcc647c847542feac968b0b8689b816': '', // 会员卡号
      abb26b12a8ac4536a694432ef877f004: '', // 酒币总数
      a403c1b79eed448f8383f378bdb82a67: '', // 用户属性
      '26601f53ef194712aff5db5ff3ffcdab': '', // 上级手机号
      '75365f5438104f4c92eae7d6deec7c0f': '', // 上级姓名
      '90b1919bb35449dcb50c7bfb8030a33f': '', // 上级昵称
      '9a24d1cec8394e1a98a7ff492fc8cc06': '', // 订单佣金
    },
    name: '游客',
    Avatar: getApp().globalData.defaultImgUrl,
    userTypeObj: ['', '注册用户', '分销员', '经销商', '平台用户'],
    applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`,
    showDistributorMark: true, // 是否展示分享官 没有用户身份时候以及用户为普通用户/分享官/员工属性的时候展示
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
    this.init()
    if (common.isLogin()) {
      this.getUserBasic()
    }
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
    handleDisBtn() {
      if (common.isLogin()) {
        common.goRoutePage(this.data.applyURL)
      } else {
        common.goAuthPage()
      }
    },
    getUserBasic() {
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              if (res.d.data.type === 2 || (res.d.data.type === 7 && res.d.data.secType === 2)) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index`,
                })
              }
              if (res.d.data.type === 7 && res.d.data.secType !== 2) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/staffapply/index`,
                })
              }
              // 不是分享官以及员工以及普通用户的时候隐藏
              if (!(res.d.data.type === 2 || res.d.data.type === 7 || res.d.data.type === 1)) {
                this.setData({
                  showDistributorMark: false,
                })
              }
            }
          },
        },
      )
    },
    init() {
      this.modal = this.selectComponent('#showImage')
      // Promise.all([this.getCode(), this.getUserInfo()])
      //   .then(() => {
      //     this.loginReady = true
      //     if (this.data.from === 'qwLink') {
      //       this.gotoZC()
      //     }
      //   })
      //   .catch(() => {
      //     if (this.data.from === 'qwLink' && !common.isLogin()) {
      //       common.goAuthPage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}?from=qwLink`)
      //     } else if (this.data.from === 'qwLink' && common.isLogin()) {
      //       this.gotoZC()
      //     }
      //     this.loginReady = true
      //   })
    },
    showairLine() {
      this.modal.showModal({
        isShowWxQR: true,
      })
    },
    getQwStatus() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      return new Promise(resolve => {
        common.invokeAPI(
          `${api.ApiRootUrl_Shopping}Custom/CheckCorpCustomer`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: res => {
              if (res.m === 1) {
                resolve({ status: true })
              } else {
                resolve({ status: false, id: res.d })
              }
            },
            errorCallback: err => {
              if (err.m === 9461) {
                resolve({ status: false, id: err.d })
              }
            },
          },
        )
      })
    },
    getCode() {
      return new Promise(resolve => {
        if (common.isLogin()) {
          common.invokeAPI(
            `${api.ApiRootUrl_Shopping}UserInfo/GetUserNo?_mid=${getApp().globalData.mallId}`,
            {},
            {
              successCallback: res => {
                if (res.m === 1 && res.d) {
                  this.code = res.d.CustomNo
                  this.setData({
                    testParam: JSON.stringify({
                      code: res.d.CustomNo,
                      mallId: getApp().globalData.mallId,
                      from: 'miniApp',
                    }),
                  })
                } else {
                  common.showToast(res?.e || '请求错误')
                }
                resolve(1)
              },
              errorCallback: err => {
                common.showToast(err?.e || '请求错误')
                resolve(2)
              },
            },
          )
        } else {
          this.setData({
            testParam: JSON.stringify({
              code: 'none',
              mallId: getApp().globalData.mallId,
              from: 'miniApp',
            }),
          })
          resolve()
        }
      })
    },
    getUserInfo: function() {
      return new Promise((resolve, rej) => {
        // eslint-disable-next-line @typescript-eslint/no-this-alias
        let self = this
        var url = `${getApp().globalData.domain}api/distribution/user/getUserForCus`
        var data = {
          projectId: getApp().globalData.mallId,
        }
        if (!common.isLogin()) {
          self.setData({
            Avatar: getApp().globalData.defaultImgUrl,
            name: '游客',
          })
          rej()
          return
        } else {
          common.invokeAPI(url, data, {
            successCallback: function(res) {
              if (res !== null && res.d !== null) {
                // self.setData({
                //   Avatar: common.formatImgUrl(res.d.Avatar) || getApp().globalData.defaultImgUrl,
                //   name: res.d.NickName,
                // })
                let d = res.d.data
                self.setData({
                  customerFields: {
                    '06190f0274b24e65991ca64a759c1dfd': d.name, // 用户姓名
                    d743402b950f4edd82f110f58f26c638: d.mobile, // 手机号码
                    f0f61c501de34f0289cea65915efa1f2: d.cardTitle || '', // 会员卡级
                    '3fcc647c847542feac968b0b8689b816': d.cardNo || '', // 会员卡号
                    abb26b12a8ac4536a694432ef877f004: d.bonus, // 酒币总数
                    a403c1b79eed448f8383f378bdb82a67: self.data.userTypeObj[d.type || 1], // 用户属性
                    '26601f53ef194712aff5db5ff3ffcdab': d.parentMobile || '', // 上级手机号
                    '75365f5438104f4c92eae7d6deec7c0f': d.parentName || '', // 上级姓名
                    '90b1919bb35449dcb50c7bfb8030a33f': d.parentNickName || '', // 上级昵称
                    '9a24d1cec8394e1a98a7ff492fc8cc06': d.totalAmount || '', // 订单佣金
                  },
                  Avatar: common.formatImgUrl(d.avatar) || getApp().globalData.defaultImgUrl,
                  name: d.nickName || '默认昵称',
                })
                resolve()
              } else {
                rej()
              }
            },
          })
        }
      })
    },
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
      this.data.timer = setInterval(() => {
        this.setData({
          earliestDate: dateDiff(EarliestDateOrigin || new Date()),
        })
      }, 1000)
    },
    // 跳转页面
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
    // 生成随机数
    productMathNum() {
      let str = ''
      for (let i = 0; i < 8; i++) {
        str += Math.round(Math.random() * 1000)
      }
      return str
    },
    gotoZC() {
      let url = 'https://ywj.soboten.com/chat/pc/v2/index.html?sysnum=2cba617812d346d0b80c118c28d0ca51&channelid=3'
      url = `${url}&params=${this.data.testParam}&customerFields=${JSON.stringify(this.data.customerFields)}&uname=${this.data.name}&face=${
        this.data.Avatar
      }&time=${Date.now()}&reload=true&partnerid=${
        this.data.customerFields['d743402b950f4edd82f110f58f26c638'] ? this.data.customerFields['d743402b950f4edd82f110f58f26c638'] : this.productMathNum()
      }`
      url = url.replace(/%/g, '%25')
      // let url = `https://m.mallcoo.cn/a/custom/${getApp().globalData.mallId}/shopping/aiservice/index`
      common.goRoutePage(url)
    },
    customerServerAi() {
      // let url = 'https://aigckfdemo.mallcoo.co/'
      // common.goRoutePage(url)
      let url = `https://m.mallcoo.cn/a/custom/${getApp().globalData.mallId}/shopping/aiservice/index`
      common.goRoutePage(url)
    },
    async customerServer() {
      // if (!this.loginReady) {
      //   common.showToast('信息获取中...')
      //   return
      // }
      let d = await this.getQwStatus()
      // if (d.status && false) {
      //   this.gotoZC()
      // } else {
      //   this.setData({
      //     qwId: d.id,
      //   })
      //   this.showairLine()
      // }
      this.setData({
        qwId: d.id,
      })
      this.showairLine()
    },
  },
})
