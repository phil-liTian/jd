// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {},

  data: {
    rightList: [],
  },
  ready() {
    this.getNobleUserRight()
  },
  methods: {
    getNobleUserRight() {
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`,
        {
          MallID: getApp().globalData.mallId,
          templateName: '会员进度&权益模块配置',
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
              let rightList = res.d.data.find(f => f.name == '尊贵会员权益')?.elementList
              rightList?.forEach(ele => {
                ele.property.equity.value = common.formatImgUrl(ele.property.equity.value, 400, 400, 0, 80, '_raw')
              })
              this.setData({
                rightList,
              })
            }
          },
          errorCallback: res => {},
        },
      )
    },
    openUrl(e) {
      let item = e.currentTarget.dataset.item
      if (item.linkConfig?.url) {
        common.goRoutePage(item.linkConfig.url)
      }
    },
  },
})
