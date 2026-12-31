// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    
  },
  options: {
    styleIsolation: 'apply-shared'
  },
  /**
   * 组件的初始数据
   */
  data: {
    userInfo: {},
    userCard: false,
    obj: {
      
    },
    // url: 
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //获取数据
    getUserInfo() {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        Query: common.getCookie('_mobile')
      };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/YouFang/QueryMemberGrowthInfo', postData, {
        successCallback: function (res) {
          if(res.d){
            var data = res.d
            // if(data.current_growth >= 170) {
            //   data.process = '100%'
            // }else {
            //   data.process = ((data.current_growth/170)*682) + 'rpx'
            // }
            // data.current_growth = 0
            if(data.current_growth < 20) {
              data.color = '#CACEB8'
            }else if(data.current_growth < 50) {
              data.color = '#D3A658'
            }else if(data.current_growth < 100) {
              data.color = '#A35F2A'
            }else if(data.current_growth < 170) {
              data.color = '#7F2222'
            }else {
              data.color = '#515F60'
            }
            data.process = ((data.current_growth*3 - 13.5) > 650 ? 650 : data.current_growth*3 - 13.5)  +'rpx'
            // }
            that.setData({
              obj: data
            })
          }
        },
        errorCallback: function (res) { }
      },1);
    },
    seeMore() {
      var url = getApp().globalData.domain + 'a/user/'+ getApp().globalData.mallId +'/Right/Privilege';
      common.goRoutePage(url)
    },
  },
  ready() {
    this.getUserInfo()
  }
})
