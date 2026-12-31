import common from '../../../../utils/common.js'
Component({
  properties: {
    message: {
      type: Object,
      default() {
        return {}
      },
      observer(newVal, oldVal) {
        if (newVal.content) {
          this.handleUIObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },
  data: {
    // 可以添加组件内部数据
    messageData: {
      ui: {
        commonData: {
          displayName: '消费助手',
        },
      },
    },
    faqs: [],
    logo: '',
    welcomeText: '您好',
  },
  ready() {
    let welcomeText = this.getGreeting('Asia/Shanghai')
    this.setData({
      welcomeText: welcomeText,
    })
  },
  methods: {
    getGreeting(timezone) {
      // 创建一个 Date 对象，使用给定的时区
      const now = new Date(new Date().toLocaleString('en-US', { timeZone: timezone }))
      // 获取当前小时
      const hour = now.getHours()
      // 根据时间返回适当的问候语
      if (hour >= 5 && hour < 12) {
        return '上午好'
      } else if (hour >= 12 && hour < 18) {
        return '下午好'
      } else if (hour >= 18 && hour < 22) {
        return '晚上好'
      } else {
        return '您好'
      }
    },
    changeFaq() {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistantstd/common/getFaqConfigList`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            this.setData({
              faqs: res.d.data,
            })
          } else {
            wx.showTost({
              title: res.m == 1 ? res.d.msg : '获取失败',
              icon: 'none',
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },
    ready() {},
    sendMessageEvent(e) {
      let { text, type } = e.currentTarget.dataset
      this.triggerEvent('sendMessageEvent', { value: text, type: type })
    },
    gotoAds(e) {
      let index = e.currentTarget.dataset.index
      let obj = this.data.messageData.ui.mcObj.ads[index]
      // if(obj.type == 3) {
      //   wx.navigateToMiniProgram({
      //     appId: obj.appId,
      //     path: obj.url,
      //     extraData: {

      //     },
      //     success(res) {
      //       // 打开成功
      //       console.log(res)
      //     }
      //   })
      // }else {
      //   common.goRoutePage(obj.url)
      // }
      common.goRoutePage(obj.url)
    },
    // 可以添加组件方法
    handleUIObj(data) {
      data.ui.content = data.ui.mcObj.desc
      let faqs = []
      if (data.ui.mcObj.ads && Array.isArray(data.ui.mcObj.ads)) {
        data.ui.mcObj.ads = data.ui.mcObj.ads.map(item => {
          item.logo = common.formatImgUrl(item.logo, null, null, null, null, 100, '_raw')
          return item
        })
      }
      if (data.ui.mcObj.faqs && Array.isArray(data.ui.mcObj.faqs)) {
        faqs = data.ui.mcObj.faqs
      }
      this.setData({
        messageData: data,
        logo: data?.ui?.commonData?.logo.includes('http')
          ? data?.ui?.commonData?.logo
          : common.formatImgUrl(data?.ui?.commonData?.logo, null, null, null, null, 100, '_raw'),
        faqs,
      })
    },
  },
})
