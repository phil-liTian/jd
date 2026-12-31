const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 满赠ID
    id: '',
    // 满赠基础信息
    baseInfo: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    const id = options.ibrID
    this.setData({
      id
    })
    this.getBaseInfo()
  },

  // 查询基础信息
  getBaseInfo() {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/IncentiveInfo/GetIncentiveBaseInfoByID?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          res.d.JoinMallList = res.d.JoinMallList?.map((item, index) => {
            item.isExpand = index === 0
            return item
          }) || []
          that.setData({
            baseInfo: res.d
          })
        }
      }
    })
  },

  // 参与商户面板toggle
  handleShopToggle(e) {
    const { index } = e.currentTarget.dataset
    this.setData({
      [`baseInfo.JoinMallList[${index}].isExpand`]: !this.data.baseInfo.JoinMallList[index].isExpand
    })
  },
}))