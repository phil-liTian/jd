// components/mc-countdown/mc-countdown.js
var common = require("../../../../utils/common.js");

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
    result:{}
  },
  ready(){
		this._getRecommend()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage (e) {
        const {url} = e.currentTarget.dataset
        common.goRoutePage(url)
    },
    _getRecommend () {
		const params = {
			MallID: getApp().globalData.mallId,
			ModuleID:10,
			SubModuleID:101,
      AppId: getApp().globalData.appId,
		}
		common.invokeAPI(`${getApp().globalData.domain}api/content/Recommend/GetRecommend?_type=3`,params,{
			successCallback:res => {
				console.log('推荐位',res)
				const result = res?.d;
        if (result) {
          result.Photo = common.formatImgUrl(result.Photo,750,200,1, 100, '_raw')
          this.setData({
            result
          })
        }
				
			}
		})
	},
  },
  
})
