// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {},

  data: {
    iconList: [],
  },
  ready () {
    this.getMallCard()
  },
  methods: {
    getMallCard: function () {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            let cardLevel = res.m == 1 && res.d ? res.d.CardLevel : null
            self.getUserRight(cardLevel)
          },
          errorCallback: function (res) {
            self.getUserRight()
          },
        }
      )
    },

    getUserRight (cardLevel) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`,
        {
          MallID: getApp().globalData.mallId,
          templateName: '会员进度&权益模块配置',
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
              let levelList = res.d.data.find(f => f.name == '会员等级卡片&图标')?.elementList
              levelList?.forEach(ele => {
                ele.property.levelicon.value = common.formatImgUrl(ele.property.levelicon.value, 40, 40, 0, 80, '_raw')
              })
              let iconList = res.d.data.find(f => f.name == '会员等级权益')?.elementList
              iconList?.forEach(ele => {
                ele.property.icon.value = common.formatImgUrl(ele.property.icon.value, 200, 200, 0, 80, '_raw')
                if (cardLevel) {
                  // 等级限制
                  let level = ele.property.levelid.value.split(',')[0]
                  if (Number(cardLevel) < Number(level)) {
                    ele.icon = levelList.find(f => f.property.levelid.value == level)?.property.levelicon.value
                  }
                }
              })
              this.setData({
                iconList,
              })
            }
          },
          errorCallback: res => {},
        }
      )
    },
    openUrl (e) {
      let item = e.currentTarget.dataset.item
      if (!item.icon && item.linkConfig?.url) {
        common.goRoutePage(item.linkConfig.url)
      }
    },
  },
})
