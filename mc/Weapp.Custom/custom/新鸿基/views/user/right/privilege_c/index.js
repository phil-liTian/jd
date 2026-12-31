// views/user/right/privilege/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    innerHeight: getApp().globalData.windowHeight-360,
    privilegeList: [],
    rightdata: {
      CardTitle: '',
      CardLevel: '',
      RightsList: [],
    },
    StatementInterest:'',
    swiperIndex: '', //当前卡等级
  },

  //一进入页面先去拿当前用户等级cardlevel，再去跟拿到的数据匹配筛选出当前卡样的索引值，swiperindex=index，同时获取当前列表数据
  //滑动图片时，获取当前列表数据。
  //swiper
  swiperChange(e) {
    // debugger
    let self = this;
    let index = e.detail.current;
    let swiperIndex = self.data.swiperIndex
    swiperIndex = e.detail.current
    self.setData({
      swiperIndex: e.detail.current,
    })

    self.getRights(swiperIndex) 
  },

  //获取当前用户的卡等级
  getCardLevel() {
    var self = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let data = res.d
          let CardLevel = self.data.rightdata.CardLevel
          let privilegeList=self.data.privilegeList

          //如果等级是绿卡1时则直接跳到绿卡2上
          if (data.CardLevel == 2){
            data.CardLevel = 3
          }
          
          CardLevel = data.CardLevel
          let newidx = privilegeList.findIndex((item) => {
            return item.CardLevel == CardLevel
          })
          
          //当前会员权益列表里没有当前等级的数据，则默认跳去返回列表的第一个
          if (newidx==-1){
            newidx=0
            CardLevel=privilegeList[0].CardLevel
          }else{
            newidx=newidx
            CardLevel=CardLevel
          }
          self.setData({
            CardLevel: CardLevel,
            swiperIndex: newidx  
          })
          self.getRights(newidx)
        }
      }
    })
  },
  //获取会员权益底部文字
  Getrightword:function(){
    var _this=this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "XHJ_MallConfig"
    }
    common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
        successCallback: function (res) {
            var ConfigValue = JSON.parse(res.d.ConfigValue);
            _this.setData({
              StatementInterest:ConfigValue.StatementInterest,
            })
        },
        errorCallback: function (res) {
        }
    });
  },
  
  //获取会员权益列表
  rightlist(){
    var self = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/xhj/GetMemberRightsByUID', postData, {
      successCallback(res) {
        if (res.d) {
          let result = res.d
          
          if (res != null && res.d != null) {
            //swiper图片
            result.map((item) => {
              if (!common.isNullOrEmpty(item.CardPhoto)) {
                item.CardPhoto = common.formatImgUrl(item.CardPhoto, 622, 368, 0, 100, '_raw');
              } else {
                item.CardPhoto = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 622, 368, 0, 100, '_raw')
              }
            })
          }
          self.setData({
            privilegeList: result
          })
        }
      }
    })
  },
  //赛选对应的会员权益列表
  getRights(level) {
    var self = this
    let rightdata = self.data.rightdata
    let privilegeList = self.data.privilegeList
    //筛选出当前等级的数据
    let newdata = privilegeList[level]
    rightdata.CardTitle = newdata.CardTitle
    rightdata.CardLevel = newdata.CardLevel
    let newList = newdata.RightsList
    if (!common.isNullOrEmpty(newList)) {
      newList.map((item) => {
        if (!common.isNullOrEmpty(item.Image)) {
          item.Image = common.formatImgUrl(item.Image, 90, 90, 0, 100, '_raw');
        } else {
          item.Image = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 90, 90, 0, 100, '_raw')
        }
      })
    }
    rightdata.RightsList = newList

    self.setData({
      rightdata: rightdata
    })
  },

  //跳转查看商户页
  gotoShop() {
    let self = this
    let CardLevel=self.data.rightdata.CardLevel
    let CardTitle=self.data.rightdata.CardTitle
    // CardTitle 为中文卡名(如"钻石卡")，需 encode 后放入 URL，落地页需 decode 还原
    let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJ/shopPrivilege?cardlevel=${CardLevel}&cardtitle=${encodeURIComponent(CardTitle || '')}`;//商户权益url
    common.goRoutePage(url)
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {                                                                                                                                                                                                                                                                                               
    var self = this
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    self.rightlist(); 
    self.getCardLevel();
    self.Getrightword();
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


}))