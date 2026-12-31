// views/user/right/shopPrivilege/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    innerHeight: getApp().globalData.windowHeight-340,
    tablist:[],
    curindex:0,
    shoplist:[],
    showlist:[],
    infodata:{
      CardLevel:'',
      CardTitle:'',
    }
  },

  //获取商户权益
  getShopRight(num) {
    var self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      CardLevel:self.data.infodata.CardLevel
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/xhj/GetShopListByCardLevel', postData, {
      successCallback(res) {
        if (res!=null && res.d!=null) {
          let result = res.d
          
          let tablist=self.data.tablist
          let shoplist=self.data.shoplist

          result.forEach((item)=>{
            tablist.push(item.CategoryTitle)
            shoplist.push(item.ShopList)
            item.ShopList.map((i)=>{
              if (!common.isNullOrEmpty(i.ShopIcon)) {
                i.ShopIcon = common.formatImgUrl(i.ShopIcon, 96, 96, 0, 100, '_raw');
              } else {
                i.ShopIcon = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 622, 368, 0, 100, '_raw')
              }
              i.url=`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${i.ShopID}`
            }) 
          })
          self.setData({
            tablist:tablist,
            shoplist:shoplist
          })
          self.changelist(0)
        }
      }
    })
  },

  changelist(curidx){
    let self=this
    let shoplist=self.data.shoplist
    let showlist=self.data.showlist
    showlist=shoplist[curidx]
    self.setData({
      showlist:showlist
    })
  },

  //切换tab
  changetab(e){
    let self = this;
    let curidx = e.currentTarget.dataset.index;
    self.setData({
      curindex:curidx,
    })
    self.changelist(curidx)
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self=this
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }

    let infodata=self.data.infodata
    infodata.CardLevel=options.cardlevel
    // cardtitle 上游已 encodeURIComponent，需 decode 还原中文卡名
    try {
      infodata.CardTitle = options.cardtitle ? decodeURIComponent(options.cardtitle) : ''
    } catch (e) {
      infodata.CardTitle = options.cardtitle || ''
    }
    self.setData({
      infodata:infodata
    })
    
    self.getShopRight();
    // ;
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
  onShareAppMessage: function () {

  }
}))