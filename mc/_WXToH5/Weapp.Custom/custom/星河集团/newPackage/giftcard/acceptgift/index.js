
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({
  data: {
    isshow:false,
    isnoright:false,//无权限领取弹框
    shareData:{}, //分享数据
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.data.cardNo = options?.cardNo
    this.data.sendno = options?.sendno
    this.setData({
      cardNo:this.data.cardNo,
      sendno:this.data.sendno,
    })
  },

  // 查询购物卡详情
  GettransDetail () {
    let postData = {
      MallID: getApp().globalData.mallId,
      recordNo: this.data.sendno,
    }
    
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/xinghe/GetPresentRecordByNo`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let result = res.d.data

          console.log('打开人的手机号',common.getCookie(siteCommon.Cookie_Mobile))
          //如果是分享本人打开则跳去储值卡首页
          let sendmobile = common.getCookie(siteCommon.Cookie_Mobile)
          if (sendmobile == result.mobile) {
            this.setData({
              ismine:true,
            })
          }

          //如果打开人的手机号不是对应的接受者的手机号则提示无权限领取
          if(sendmobile!=result.recMobile && !this.data.ismine){
            this.setData({
              isnoright:true,
            })
          }

          //status 0 转赠中；1转赠成功；2转赠人取消转赠；3转赠失败；4超时
          if(result.status==0){
            let t1 = new Date(result.createTime).getTime()
            let t2 = result.transferValidity*60*60*1000
            // 转赠时间+时效
            let t3 = t1+t2
            let t4 = new Date(t3)
            let t5 = common.judgeDate(common.dateFormat(result.transferEndTime, "yyyy/MM/dd HH:mm:ss"))
            let t6 = common.formatTime(t4).substr(11,8)
            let t7 = `${t5} ${t6} 前领取有效`
            let t8 = `${t5} ${t6} 超时`
            result.lasttime = this.data.ismine?t8:t7
            result.lastsec = this.data.ismine?'如好友超时未接收，系统将自动退回该提货卡':'如您超时未接收，系统将自动退回该提货卡'
          }else if(result.status==2){
            let t = common.dateFormat(result.updateTime, "yyyy.MM.dd HH:mm:ss")
            result.lasttime = this.data.ismine?`已于 ${t} 撤回转赠`:`好友已于 ${t} 撤回转赠`
            result.lastsec = '撤回的转赠，系统将自动退回该提货卡'
          }else if(result.status==4){
            let t = common.dateFormat(result.updateTime, "yyyy.MM.dd HH:mm:ss")
            result.lasttime = `已于 ${t} 超时`
            result.lastsec =  this.data.ismine?'超时未接收，系统将自动退回该提货卡':'如您超时未接收，系统将自动退回该提货卡'
          }

          let shareData = this.data.shareData
          shareData.img = common.formatImgUrl(result.cardDetailImage, 670, 375, 1, 100, '_raw')
          this.setData({
            detaildata: result,
            shareData
          })
        }else{{
          common.showToast(res.d.msg)
          // 回到我的卡包页
          let cardurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`
          common.goRoutePage(cardurl)
        }}
      },
    })
  },

  // 查询我的购物卡信息
  GetMyStoredCard () {
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyStoredCard`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let result = res.d.data
          let shareData = this.data.shareData
          shareData.path = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/acceptgift?cardNo=${this.data.cardNo}&sendno=${this.data.sendno}`
          this.setData({
            cuserdata: result,
          })
        }
      },
    })
  },

  //拒绝
  confirmtap(e){
    let idx = e.currentTarget.dataset.type
    if(this.data.cuserdata.activate){
      //如果用户已经开通了储值卡
      this.setData({
        isshow:true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardNo,
        type:idx,//1接受 2拒绝
      }
      
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ReceiveCard`, postData, {
        successCallback: res => {
          if(res.d.bizCode==1){
            if(idx==1){
              this.setData({
                isaccept:true,
              })
            }else{
              this.setData({
                isaccept:false,
              })
            }
          }else{
            common.showToast(res.d.msg)
          }
        }
      })
    }else{
      common.showToast('请先开通储值卡哦')
      setTimeout(()=>{
          //如果用户未开通储值卡
        let cardurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`
        common.goRoutePage(cardurl)
      },800)
    }
  },

  //赠送人取消转赠
  cancelsend(){
    this.setData({
      istransfer2:true,
    })
  },

  //关闭取消转赠弹框
  closepal2: function () {
    this.setData({
      istransfer2: false,
    })
  },

  // 我知道了
  closepal (){
    this.setData({
      isshow: false,
    })
    // 回到我的卡包页
    let cardurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`
    common.goRoutePage(cardurl)
  },

  //关闭权限弹框
  closepalpop(){
    this.setData({
      isnoright: false,
    })
    // 回到我的卡包页
    let cardurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`
    common.goRoutePage(cardurl)
  },

  onShareAppMessage() {
    let shareData = this.data.shareData

    return {
      title: '您的好友送您一张提货卡',
      path: common.getShareUrl(shareData.path),
      imageUrl: shareData.imageUrl,
    }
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
    this.GettransDetail()
    this.GetMyStoredCard()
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

}))

