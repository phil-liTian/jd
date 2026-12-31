// views/user/right/privilege/detail/detail.js
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData: {
      //权益列表数据
      MemberPrivilegeList: [],
      //当前权益副标题
      curRightName: '',
      //当前权益索引
      curRight: '',
      //当前权益详情字段
      Content: '',
    },

    //用户信息
    userData: {},
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let { id, MemberCardConfigID } = options
    let userData = this.data.userData
    userData.ID = id
    userData.MemberCardConfigID = MemberCardConfigID
    this.setData({
      userData
    })

    this.getUserPrivilege(MemberCardConfigID)
  },

  //权益swiper
  swiperChange(e) {
    let self = this;
    let curidx = e.detail.current;
    let privilegeData = self.data.privilegeData
    let userData = self.data.userData

    privilegeData.curRight = curidx
    privilegeData.curRightName = privilegeData.MemberPrivilegeList[curidx].SubTitle
    privilegeData.Content = privilegeData.MemberPrivilegeList[curidx].Content
    privilegeData.PrivilegeType = privilegeData.MemberPrivilegeList[curidx].PrivilegeType
    privilegeData.LinkUrl = privilegeData.MemberPrivilegeList[curidx].ThirdPrivilegeUrl
    // 同步更新当前权益ID，确保分享时携带正确的id
    userData.ID = privilegeData.MemberPrivilegeList[curidx].ID

    self.setData({
      privilegeData,
      userData
    })
  },

  //获取会员权益列表
  getUserPrivilege(MemberCardConfigID) {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      MemberCardConfigID: MemberCardConfigID,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getAvailablePrivileges', postData, {
      successCallback: function (res) {
        if (res.m == 1 && res.d.bizCode == 1) {
          let result = res.d.data;
          let privilegeData = self.data.privilegeData
          let userData = self.data.userData

          result.map(item => {
            item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
          })
          //自动跳转至相应的权益
          let idx = result.findIndex(item => {
            return item.ID == userData.ID
          })
          privilegeData.curRightName = result[idx].SubTitle
          privilegeData.curRight = idx
          privilegeData.Content = result[idx].Content
          privilegeData.LinkUrl = result[idx].ThirdPrivilegeUrl
          privilegeData.PrivilegeType = result[idx].PrivilegeType
          privilegeData.MemberPrivilegeList = result
          self.setData({
            privilegeData
          })
        }
      }
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    let shareUrl = this.shareUrl
    return {
      title: '权益详情',
      path: shareUrl,
    }
  },
}))