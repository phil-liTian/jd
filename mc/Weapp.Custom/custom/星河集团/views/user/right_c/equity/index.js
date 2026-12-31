// views/user/right_c/equity/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js');
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData:{
      MemberPrivilegeList: [],
    },
    equitylist: [],  //其它权益
    privilegeUrl:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,//会员权益页
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    this.getMemberRaidersCard()
    this.getData()
  },

  //其它板块权益读取后台配置
  getData () {
    var postData = {
      MallID: getApp().globalData.mallId,
      configNo: 'MemberRights',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: (res) => {
        if (res?.d) {
          let result = res.d.data
          if(!common.isNullOrEmpty(result)){
            let list = result.filter((item)=>{
              //筛选出所有在用的配置
              return item.show==true
            })

            list.map((item)=>{
              item.elementList.map((sitem)=>{
                sitem.picture = common.formatImgUrl(sitem.property.picture.value, 80, 80, 1, 100, '_raw')
                sitem.url = sitem.linkConfig.url
              })
              if(item.elementList.length%2===1){
                item.eleclass='odditem'
              }
            })
            
            this.setData({
              equitylist:list,
            })
            console.log('equitylist',list)
          }
        }
      }
    })
  },

  //获取会员等级
  getMemberRaidersCard() {
    let self = this
    common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2', { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          let result = res.d.data
          self.getUserPrivilege(result.MemberCardConfigId)
        }
      }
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
        if (res.m == 1) {
          let privilegeData = self.data.privilegeData
          //已开卡才有权益数据
          if (res.d.bizCode == 1) {
            let result = res.d.data;
            if (result.length > 0) {
              result.map(item => {
                item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                item.MemberId = MemberCardConfigID
              })
              privilegeData.MemberPrivilegeList = result.slice(0,4)
            } else {
              privilegeData.MemberPrivilegeList = null
            }
          }
          self.setData({
            privilegeData,
          })
        }
      }
    })
  },

  //跳转权益详情
  goPriviDetail(e) {
    let id = e.currentTarget.dataset.index
    let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
    let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
    common.goRoutePage(prividetailUrl);
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom() {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage() {

  }
}))