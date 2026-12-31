const common = require('../../utils/common.js')

Component({
  properties: {
    parkId: {
      type: [Number, String],
      value: 0,
      observer(val) {
        if (+val && +val !== -1) {
          if (this.data.pid !== +val) {
            // 如果当前传入的pid与上次的不相同，则把上一次的接口请求值清空
            this.resetData()
          }
          this.data.pid = +val
          this.getConfig()
        } else {
          this.resetData()
        }
      },
    },
    customStyle: {
      type: Object,
      value: {},
      observer(val) {
        this.setData({
          boxStyle: this.formatStyleObject(val),
        })
      },
    },
  },
  data: {
    boxStyle: '',
    pid: '',
    title: '',
    pic: '',
    adinfoItemList: null,
  },
  methods: {
    resetData() {
      this.setData({
        title: '',
        pic: '',
        pid: '',
        adinfoItemList: null,
      })
    },
    handleClickBubble() {
      if (this.data.adinfoItemList) {
        const adinfoItem1 = this.data.adinfoItemList.find(item => item.jumpType == 1) // 第三方小程序
        if (adinfoItem1) {
          const { appId, path, extraData } = adinfoItem1
          if (appId && path) {
            const url = `${getApp().globalData.domain}a/liteapp/${getApp().globalData.mallId}/navigateToMiniProgram?appId=${appId}&path=${encodeURIComponent(
              path
            )}&params=${extraData}`
            common.goRoutePage(url)
          } else if (path) {
            common.goRoutePage(path)
          }
        }
      }
    },
    formatStyleObject(obj) {
      if (!obj) return ''
      return Object.entries(obj)
        .map(([key, value]) => `${key.replace(/([A-Z])/g, '-$1').toLowerCase()}: ${value}`)
        .join(';')
    },
    getConfig() {
      common.invokeAPI(
        `${getApp().globalData.domain}api/advert/adInfo/getByMallIDAndParkID`,
        {
          mallID: getApp().globalData.mallId,
          parkID: this.data.pid,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res.d?.bizCode === 1 && res.d.data) {
              const result = res.d.data
              if (result.bizStatus == 1) {
                this.setData({
                  title: result.title,
                  pic: common.formatImgUrl(result.pic, 136, 136, 1, 100, '_raw'),
                  adinfoItemList: result.adinfoItemList,
                })
                return
              }
            }
            this.resetData()
          },
          errorCallback: res => {
            this.resetData()
          },
        }
      )
    },
  },
})
