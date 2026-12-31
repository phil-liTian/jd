import common from '../../../utils/common.js'
Component({
  data: {
    imagesList: [],
    toastMessage: {
      isShow: false,
      title: '温馨提示',
      message: '重庆IFS金卡级以上会员在儿童类店铺消费并积分，即可成为Mini Top成员，乐享专属权益和趣味活动！',
      taskTip1: '',
      taskName: '',
      linkUrl: '',
      medalID: null,
    },
  },
  attached () {
    this.getModule()
  },
  methods: {
    getModule () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '长沙IFS-首页top图片',
      }
      let imagesList = []
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          if (data.length > 0) {
            data.forEach(v => {
              if (v.moduleId === 'module1' && v.show) {
                v.elementList.forEach(item => {
                  imagesList.push({
                    gotoPageUrl: item.linkConfig ? item.linkConfig.url : '',
                    imgUrl: `${getApp().globalData.domain_dynamicImagePath}sp_mall/${item.property.imgUrl.value.slice(8).replace(/\//g, '')}`,
                  })
                })
              }
              if (v.moduleId === 'module2' && v.show) {
                this.setData({
                  ['toastMessage.taskName']: v.elementList[0].property.toastMessage.value,
                  ['toastMessage.linkUrl']: v.elementList[0].linkConfig ? v.elementList[0].linkConfig.url : '',
                })
              }
              if (v.moduleId === 'module3' && v.show) {
                this.setData({
                  medalID: +v.elementList[0].property.medalID.value,
                })
                this.getIsPetTag()
              }
              this.setData({
                imagesList,
              })
            })
          }
        },
      })
    },
    // 通过勋章判断-是否是MT会员
    getIsPetTag () {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      let flag = false
      common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getWinListByUserID`, data, {
        successCallback:  (res)  => {
          // console.log('res', res, this.data.missionID)
          if (res.d && res.d.length > 0) {
            res.d.forEach(item => {
              // console.log('999', item.medalID, this.data.medalID)
              if (item.medalID === this.data.medalID) {
                flag = true
              }
            })
          }
          this.setData({
            ['toastMessage.isShow']: !flag, // true会员  false非会员
          })
        },
        errorCallback (res) {
          console.log(res)
        },
      })
    },
    // 二级页面跳转优惠
    gotoPage (e) {
      const pageUrl = e.currentTarget.dataset.url
      common.goRoutePage(pageUrl)
    },
  },
})
