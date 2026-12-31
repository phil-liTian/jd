import common from '../../../utils/common.js'
Component({
  data: {
    imagesList: [],
    current: 0,
    indicatorDots: false,
    vertical: false,
    autoplay: false,
    interval: 2000,
    duration: 500,
    height: 0,
  },
  attached () {
    this.getModule()
    this.setMenuBottom()
  },
  methods: {
    // 底部有menu时，设置页面距底部的距离
    setMenuBottom: function () {
      wx.createSelectorQuery().select('.fixed_b_menu').boundingClientRect((rect) => {
        if (rect !== null) {
          // console.log(rect.height, '高度')
          this.setData({
            height: `${rect.height + getApp().globalData.statusBarHeight + 44}px`,
          })
        }
      }).exec()
    },
    getModule () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '长沙IFS-活动全屏滚动图',
      }
      let imagesList = []
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          if (data.length > 0) {
            data.forEach((v, i) => {
              if (v.moduleId === 'module1' && v.show) {
                v.elementList.forEach(item => {
                  imagesList.push({
                    gotoPageUrl: item.linkConfig ? item.linkConfig.url : '',
                    imgUrl: `${getApp().globalData.domain_dynamicImagePath}sp_mall/${item.property.imgUrl.value.slice(8).replace(/\//g, '')}`,
                    id: `id${i}`,
                  })
                })
              }
              this.setData({
                imagesList,
              })
            })
          }
        },
      })
    },
    // 二级页面跳转优惠
    gotoPage (e) {
      const pageUrl = e.currentTarget.dataset.url
      common.goRoutePage(pageUrl)
    },
    // 上一页
    preBindTap (e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        current: index - 1,
      })
    },
    // 下一页
    nextBindTap (e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        current: index + 1,
      })
    },
  },
})
