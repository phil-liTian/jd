const common = require('../../../utils/common.js')
Component({
  properties: {},
  data: {
    actiName: '',
    activityImg: '',
    slidesList: '',
  },
  lifetimes: {
    attached() {
      this._getModules()
    },
    ready() {},
  },
  pageLifetimes: {},
  methods: {
    _getModules() {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '写字楼页轮播模板',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: res => {
          console.log('页面配置', res)
          const list = res.d.data

          const activityDesc = list.filter(ele => ele.moduleId === 'module4') //滑一滑标题图片

          const slide1 = list.filter(ele => ele.moduleId === 'module1') //划一划
          const slide2 = list.filter(ele => ele.moduleId === 'module2') //划一划
          const slide3 = list.filter(ele => ele.moduleId === 'module3') //划一划
          let slidesList = []
          let actiName = ''
          if (slide1[0].show) {
            slidesList = slide1[0].elementList
            actiName = slide1[0].name
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module1ele0.value, 700, 400, 1, 100, '_raw')
              item.title = item.property.module1ele1.value
              item.subtitle = item.property.module1ele2.value
              item.linkUrl = item.linkConfig?.url
            }
          } else if (slide2[0].show) {
            slidesList = slide2[0].elementList
            actiName = slide2[0].name
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module2ele0.value, 500, 500, 1, 100, '_raw')
              item.title = item.property.module2ele1.value
              item.subtitle = item.property.module2ele2.value
              item.linkUrl = item.linkConfig?.url
            }
          } else if (slide3[0].show) {
            slidesList = slide3[0].elementList
            actiName = slide3[0].name
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module3ele0.value, 428, 320, 1, 100, '_raw')
              item.title = item.property.module3ele1.value
              item.subtitle = item.property.module3ele2.value
              item.linkUrl = item.linkConfig?.url
            }
          }
          if (activityDesc.length > 0) {
            const activityTit = activityDesc[0].elementList[0]
            const activityImg = common.formatImgUrl(activityTit.property.module4ele0.value)
            this.setData({
              activityImg,
            })
          }
          this.setData({
            actiName,
            slidesList,
          })
        },
      })
    },
    // 跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
