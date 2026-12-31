// @ts-ignore
import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      observer: 'dataChange',
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    list: [],
  },
  /**
   * 组件的方法列表
   */
  methods: {
    //跳转页面
    gotoPage(e) {
      const { url, name } = e.currentTarget.dataset
      if (name === '邀请好友') {
        this.triggerEvent('inviteHandler')
        return
      }
      common.goRoutePage(url)
    },
    dataChange() {
      var postData = {
        MallID: getApp().globalData.mallId,
        templateName: '成都光环-个人中心菜单',
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: function(res) {
          if (res?.d?.data?.length) {
            const result = res.d.data
            const newArr = []
            result.forEach((item, index) => {
              item.tit = item.name
              item.elementList.forEach((items, indexs) => {
                const moduleid = `${item.moduleId}ele0`
                items.icon = common.formatImgUrl(items.property[moduleid]?.value, 60, 60, 0, 100, '_raw')
                items.url = items.linkConfig?.url
              })
              if (item.show) {
                newArr.push(item)
              }
            })

            const data1 = result.filter((item)=>{
              return item.name=='交易管理' || item.name=='会员服务'|| item.name=='社交活动' || item.name=='更多服务'
            })
            
            const yezhuodata = result.filter((item)=>{
              return item.name=='业主专属'
            })
            
            const data3 = result.filter((item)=>{
              return item.name=='隐私政策'
            })
            const yezhupic1 = yezhuodata[0].elementList[0].property.module4ele0.value
            const yezhupic2 = common.formatImgUrl(yezhupic1, 680, 152, 0, 100, '_raw')
            const yezhuurl = yezhuodata[0].elementList[0].linkConfig.url
            console.log('data3',data3)
            that.setData({
              list: newArr,
              data1,
              data3,
              yezhupic2,
              yezhuurl,
            })
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res?.d?.msg || '为配置模板，请联系开发人员',
            })
          }
        },
        errorCallback: function(res) {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res?.d?.msg || '为配置模板，请联系开发人员',
          })
        },
      })
    },
  },
})
