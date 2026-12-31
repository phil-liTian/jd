const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    CardData:{},
    curidx:null,
  },

  //获取当前卡昵称
  getNickName() {
    common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetUserInfo', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: (res)=> {
        var data = res.d;
        let CardData = this.data.CardData;
        CardData.NickName = data.NickName;
        this.setData({
          CardData
        });
      },
      errorCallback: (res)=>{
      }
    })
  },

  //获取当前卡等级
  getMallCard() {
    common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetMallCard', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: (res)=>{
        var data = res.d;
        data.CardTitle = data.CardTitle;
        this.setData({
          CardData: data
        });
      },
      errorCallback: (res)=> {
      }
    })
  },

  //获取卡等级
  getCardList() {
    common.invokeAPI(getApp().globalData.domain + 'api/content/category/getList', {
      MallID: getApp().globalData.mallId,
      PID: 790,
    }, {
      successCallback: (res)=>{
        let result = res.d.l
        let list = []
        if (result.length > 0) {
          result.forEach((item)=>{
            list.push({name:item.t,id:item.ID})
          })
        }
        let curidx = result.findIndex((item)=>{
          return item.t==this.data.CardData.CardTitle
        })
        this.setData({
          cardlist:list,
          curidx,
        })
        this.getRightList(result[curidx].ID)
      },
      errorCallback: (res)=> {
      }
    })
  },

  //获取卡权益列表
  getRightList(num) {
    common.invokeAPI(getApp().globalData.domain + 'api/content/Article/GetList', {
      MallID: getApp().globalData.mallId,
      CID: 790,
      PS:100,
      SCID:num,
    }, {
      successCallback: (res)=>{
        let resultc = res.d.c
        let resultl = res.d.l
        if(resultl.length>0){
          resultl.forEach((item)=>{
            item.ps = common.formatImgUrl(item.ps, 88, 88, 4, 100, 'png');
            item.rightUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/CYDYC/RightDetail?id=${item.ID}&t=${item.t}`
          })
        }

        let iscur = this.data.iscur
        iscur = resultc.t==this.data.CardData.CardTitle?true:false
        this.setData({
          rightlist:resultl,
          iscur
        })
      },
      errorCallback: (res)=> {
      }
    })
  },

  //切换等级
  changeLevel(e) {
    let curidx = e.currentTarget.dataset.index
    let cardlist = this.data.cardlist
    this.setData({
      curidx,
    })
    this.getRightList(cardlist[curidx].id)
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getMallCard()
    this.getNickName()
    this.getCardList()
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