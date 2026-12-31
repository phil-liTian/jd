const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    IsGrayTheme: {
      type: String,
    },
  },
  data: {
    swiperImgUrls: [],
    curTit: '',
    curSubtit: '',
    swiperIndex: 0,
    acticityImg: '',
    activityList: [],
  },
  lifetimes: {
    attached () {
      this._getHomeModule()
    },
    ready () {},
  },
  pageLifetimes: {},
  methods: {
    _getHomeModule () {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '首页活动',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: res => {
          const list = res.d.data
          const activityInfo = list.filter(ele => ele.moduleId === 'module1')
          const actList = list.filter(ele => ele.moduleId === 'module2')
          const acticityImg = common.formatImgUrl(activityInfo[0].elementList[0].property.module1ele0.value)
          this.setData({
            acticityImg,
          })
          if (actList && actList.length > 0) {
            const elelist = actList[0].elementList
            for (const item of elelist) {
              item.img = common.formatImgUrl(item.property.module2ele0.value, 624, 800, 1, 100, 'png')
              item.title = item.property.module2ele1.value
              item.subTit = item.property.module2ele2.value
            }
            const curTit = elelist[0].property.module2ele1.value
            const curSubtit = elelist[0].property.module2ele2.value
            this.setData({
              activityList: elelist,
              curTit,
              curSubtit,
            })
          }
        },
      })
    },
    swiperChange (e) {
      const index = e.detail.current
      const { activityList } = this.data
      const curTit = activityList[index].title
      const curSubtit = activityList[index].subTit
      this.setData({
        curTit,
        curSubtit,
        swiperIndex: e.detail.current,
      })
    },
    // 跳转页面
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
