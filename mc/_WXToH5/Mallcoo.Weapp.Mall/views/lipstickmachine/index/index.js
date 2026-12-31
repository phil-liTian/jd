const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: { 
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "我的中奖",
    isShowModal: true,
    ab: false,
    typeStatus: false,
    domain: getApp().globalData.domain,
    userInfo: {},
    formObj: {
      PrizeType: '',
      BonusSort: '',
      CountSort: '',
      PageSize: 10,
      PageIndex: 1
    },
    dataList: [],
    isAll: false,
    winningListUrl: getApp().globalData.domain + 'a/lipstickmachine/' + getApp().globalData.mallId + '/winninglist/index?LotteryType=2',
    ruleStatus: false,
    ruleText: '',
    jifen: '积分',
    isLogin: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    this.setData({
      jifen: getApp().globalData.jifen,
      isLogin: common.isLogin()
    })
  },
  _click() {
    this.setData({
      ab: !this.data.ab
    })
  },
  showRule() {
    this.setData({
      ruleStatus: !this.data.ruleStatus
    })
  },
  showType() {
    this.setData({
      typeStatus: !this.data.typeStatus
    })
  },
  getPersonInfo() {
    if(!common.isLogin()) {
      return
    }
    let that = this
    let postData = {
      MallId: getApp().globalData.mallId
    }
    common.invokeAPI(
      this.domain + 'api/user/user/GetUserAndMallCard',
      postData, 
      {
        successCallback(res) {
          if(res.d) {
            var userInfo = res.d
            if (common.isNullOrEmpty(userInfo.Avatar)) {
              userInfo.Avatar =
                'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else if (userInfo.Avatar.indexOf('http') < 0) {
              userInfo.Avatar =
                'https://i1.mallcoo.cn/' +
                userInfo.Avatar.replace(/\//g, '').replace(
                  /sp_mall/g,
                  'sp_mall/'
                )
            }
            that.setData({
              userInfo: userInfo
            })
          }
        },
        errorCallback(res) {

        }
      })
  },
  //获取商场的全局配置
  getConfig() {
    var that = this
    let postData = {
      MallId: getApp().globalData.mallId
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Lipstic/GetLSConfig', postData, {
      successCallback(res) {
        if(res.d) {
          that.setData({
            ruleText: res.d.RuleDesc
          })   
          that.data.shareObj = res.d.WeixinRelay
        }     
      },
      errorCallback(res) {
        
      }
    })
  },
  getList() {
    let that = this
    that.data.loading = true
    wx.showLoading({
      title: '加载中',
    })
    let postData = {
      MallId: getApp().globalData.mallId,
      ...this.data.formObj
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Lipstic/GetList', postData, {
      successCallback(res) {
        wx.stopPullDownRefresh()
        that.data.loading = false
        let arr = []
        if(res.d.DataList.length < 10) {
          that.setData({
            isAll: true
          })
        }
        if(res.d && that.data.formObj.PageIndex != 1){
          that.setData({
            dataList:[ ...that.data.dataList, ...that.handleData(res.d.DataList)]
          })
        }else {
          that.setData({
            dataList:[ ...that.handleData(res.d.DataList)]
          })
        }
        wx.hideLoading()
      },
      errorCallback(res) {
        that.data.loading = false
        wx.hideLoading()
      }
    })
  },
  handleData(data) {
    if(data.length > 0) {
      data = data.map(item => {
        item.Photo = common.formatImgUrl(item.Photo)
        return item
      })
    }

    return data
  },
  startGame({ currentTarget:{ dataset: { index } } }) {
    let obj = this.data.dataList[index];
    var url = this.domain + 'a/lipstickmachine/'+ getApp().globalData.mallId +'/webview/index?ID='+ obj.ID + '&points=' + this.data.userInfo.Bonus
    // var url = 'http://test.m-t.mallcoo.cn:8088/?id=' + obj.ID
    //跳h5
    common.goRoutePage(url)
  },
  gameStart({ currentTarget:{ dataset: { index } } }) {
    this.setData({
      [`dataList[${index}].IsStart`]: false
    })
  },
  //选择不同的分类
  changeSelect({ currentTarget:{ dataset: { select } } }) {
    this.setData({
      ['formObj.PrizeType']: parseInt(select) ? select : ''
    })
    this.data.dataList = []
    this.setData({
      dataList: []
    })
    this.showType()
    this.data.formObj.PageIndex = 1
    this.getList()
  },
  //
  changePeople() {
    this.data.formObj.CountSort = !this.data.formObj.CountSort || this.data.formObj.CountSort == 2 ? 1 : 2
    this.data.dataList = []
    this.setData({
      dataList: []
    })
    this.data.formObj.PageIndex = 1
    this.data.formObj.BonusSort = ''
    this.getList()
  },
  changePoint() {
    this.data.formObj.BonusSort = !this.data.formObj.BonusSort || this.data.formObj.BonusSort == 2 ? 1 : 2
    this.data.dataList = []
    this.setData({
      dataList: []
    })
    this.data.formObj.CountSort = ''
    this.data.formObj.PageIndex = 1
    this.getList()
  },

  cancelCallBack() {},

  confirmCallBack() {},

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    // this.getList()
    this.getConfig()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    this.getPersonInfo()
    var that = this
    this.setData({
      formObj: {
        PrizeType: '',
        BonusSort: '',
        CountSort: '',
        PageSize: 10,
        PageIndex: 1
      },
      dataList: []
    }, function() {
      that.getList()
    })
    
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    this.setData({
      dataList: []
    })
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {
    this.setData({
      formObj: {
        PrizeType: '',
        BonusSort: '',
        CountSort: '',
        PageSize: 10,
        PageIndex: 1
      },
      dataList: []
    })
    this.getList()
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {
    if(!this.data.loading && !this.data.isAll){
      this.data.formObj.PageIndex++
      this.getList()
    }
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    let str = getApp().globalData.domain + 'a/lipstickmachine/' + getApp().globalData.mallId + '/index/index'
    
    return {
      title: this.data.shareObj.Title,
      imageUrl: this.data.shareObj.Photo ? common.formatImgUrl(this.data.shareObj.Photo) : '',
      path: common.getShareUrl(str)
    }
  },}))
