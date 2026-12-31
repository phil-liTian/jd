import common from '../../../utils/common.js'
Component({
  data: {
    serveList: [],
  },
  attached () {
    this.getModule()
  },
  methods: {
    getModule () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '长沙IFS-个人中心',
      }
      let serveList = []
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          if (data.length > 0) {
            data.forEach(v => {
              if (v.moduleId === 'module1' && v.show) {
                v.elementList.forEach(item => {
                  serveList.push({
                    serveName: item.property.serveName.value,
                    pageUrl: item.linkConfig ? item.linkConfig.url : '',
                    serveIcon: `${getApp().globalData.domain_dynamicImagePath}sp_mall/${item.property.serveIcon.value.slice(8).replace(/\//g, '')}`,
                  })
                })
              }
              this.setData({
                serveList,
              })
            })
          }
        },
      })
    },
    // 二级页面跳转
    gotoPage (e) {
      const pageUrl = e.currentTarget.dataset.url
      common.goRoutePage(pageUrl)
    },
  },
})
