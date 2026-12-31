import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
  },
  /**
   * 组件的初始数据
   */
  data: {
    tablist: [],
    curtab: 0,
  },
  ready () {
    this.getwaterdata()
  },
  created(){
  },
  /**
   * 组件的方法列表
   */
  methods: {

    // 获取tab切换瀑布流数据
    getwaterdata () {
      var postData = {
        MallID: getApp().globalData.mallId,
        configNo: '212',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: (res) => {
          if (res?.d) {
            let result = res?.d.data

            //限时优惠列表
            let list = result.filter((item) => {
              return item.name == '限时优惠'
            })

            let pbList = list[0].elementList.reverse()
            pbList.forEach((item)=>{
              item.txt1 = item.property.module1ele0.value
              item.txt2 = item.property.module1ele1.value
              item.url = item.property.module1ele3.value
              item.p = common.formatImgUrl(item.property.module1ele2.value, 356, 356, 3, 100, '_raw')
            })
            this.setData({
              pbList,
            })
          }

        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //跳转
    linktap(e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    }
  },
})
