const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    data: {
      activitys: [],
      actIndex: 0,
      moduleid: '',
      childList: [],
      childActs: [],
      actHeight: 0,
    },
    onLoad() {
      this._getParentModule()
    },
    onReady() {},
    _getParentModule() {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '邀约打卡-活动',
      }
      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          console.log('大活动', res)
          const ele = res.d?.data
          const elementList = ele[0].elementList
          for (const item of elementList) {
            item.imgUrl = common.formatImgUrl(item.property.module1ele0.value, 702, 702, 1, 100, 'png')
            item.time = item.property.module1ele2.value
            item.address = item.property.module1ele3.value
            item.desc = item.property.module1ele4.value
            item.name = item.property.module1ele1.value

            item.modulename = item.property.module1ele5.value
            item.url = item.linkConfig?.url
          }
          this.setData({
            activitys: elementList,
          })
          this._getchildModules()
        },
      })
    },
    _getchildModules() {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '邀约打卡-卡片',
      }
      const activitys = this.data.activitys
      const modulename = activitys[0].modulename
      console.log('modulename', modulename)

      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const childList = res.d?.data
          this.setData({
            childList,
          })

          this._handleData(modulename)
        },
      })
    },

    _handleData(modulename) {
      const childList = this.data.childList
      const childeleList = childList.filter(ele => ele.name === modulename)

      if (childeleList && childeleList.length > 0 && childeleList[0].show) {
        const childActs = childeleList[0].elementList
        const moduleid = childeleList[0].moduleId
        for (const item of childActs) {
          item.imgUrl = common.formatImgUrl(item.property[moduleid + 'ele0'].value, 428, 480, 1, 100, '_raw')
          item.title = item.property[moduleid + 'ele1'].value
          item.subtitle = item.property[moduleid + 'ele2'].value
        }
        this.setData({
          childActs,
        })
      } else {
        this.setData({
          childActs: [],
        })
      }

      this._getHeight()
    },
    _getHeight() {
      let query = wx.createSelectorQuery()
      query
        .select('.actInfo')
        .boundingClientRect(rect => {
          let height = rect.height * 2 + 351 * 2 + 80 + 'rpx'
          console.log('height', height)
          this.setData({ actHeight: height })
        })
        .exec()
    },
    changeSwip(e) {
      const current = e.detail.current
      const { activitys } = this.data
      const modulename = activitys[current].modulename
      console.log('modulename', modulename)
      this._handleData(modulename)
      this.setData({
        actIndex: current,
      })
    },
  }),
)
