const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({

    data: {
      isFirstIn: true, //是否首次进入
      ua_page: 'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData: {},
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        }, {
          msgkey: 204,
          template: null,
        }, {
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
    },

    onReady: function () {

    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();

      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true
      })
      clearInterval(this.data.setListInterval);
    },
    onHide: function () {
      clearInterval(this.data.setListInterval);
    },
    onLoad: function (options) {
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      let loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      var _this = this;
      this.loadPageData(function () {
        _this.data.pageJson.map((item, index) => {
          if (item.Name == '吾悦集团-小程序-首页定制') {
            _this.getMallWYHomeControl()
          } else if (item.Name == '吾悦集团-小程序-首页Tab组件') {
            _this.getMallTabHomeControl()
          }
        })
      })
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
    //获取mall活动列表
    getMallWYHomeControl: function () {
      var that = this
      let app=getApp()
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/CustomControl/WYHomeControl', postData, {
        successCallback(res) {
          if (res.d) {
            var resList = res.d
            var dateNow = Date.now()

            for (var i in resList) {
              var itemList = resList[i].Items

              if (resList[i].DataSource == 1) {
                resList[i].listUrl = app.globalData.domain + 'a/tuan/' + app.globalData.mallId + '/tuan/index'
              } else if (resList[i].DataSource == 2) {
                resList[i].listUrl = app.globalData.domain + 'a/gift/' + app.globalData.mallId
              } else if (resList[i].DataSource == 3) {
                resList[i].listUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/index?t=1&orderF=5&IsNew=true'
              } else if (resList[i].DataSource == 4) {
                resList[i].listUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/index?t=2&orderF=5&IsNew=true'
              }

              for (var j in itemList) {
                if (!common.isNullOrEmpty(itemList[j].Image)) {
                  if (resList[i].ShowType == 1) {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 306, 306, 1, 100, '_raw')
                  } else {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 120, 120, 1, 100, '_raw')
                  }
                }
                if (resList[i].DataSource != 2) {
                  //非积分换礼

                  if (!common.isNullOrEmpty(itemList[j].BeginTime) && !common.isNullOrEmpty(itemList[j].EndTime)) {
                    let sTime = itemList[j].BeginTime
                    let eTime = itemList[j].EndTime
                    sTime = sTime.replace(/-/g, '/')
                    eTime = eTime.replace(/-/g, '/')
                    let bTime = new Date(sTime)
                    bTime = bTime.getTime()
                    let endTime = new Date(eTime)
                    endTime = endTime.getTime()
                    if (dateNow > endTime) {
                      itemList[j].tagName = '已结束'
                      itemList[j].tagType = 2
                    } else if (dateNow < bTime) {
                      if (resList[i].DataSource == 1) {
                        //团购
                        itemList[j].tagName = '未开始'
                        itemList[j].tagType = 2
                      } else {
                        itemList[j].tagName = '即将开始'
                        itemList[j].tagType = 3
                      }
                    } else if (bTime < dateNow && dateNow < endTime) {
                      itemList[j].tagType = 1

                      if (resList[i].DataSource == 1) {
                        //团购
                        if (itemList[j].Type === 3) {
                          itemList[j].tagName = '秒杀'
                        }
                      } else {
                        itemList[j].tagName = '进行中'
                      }
                    }
                    let st = itemList[j].BeginTime.replace(/-/g, '.').split(' ')[0]
                    let et = itemList[j].EndTime.replace(/-/g, '.').split(' ')[0]
                    itemList[j].Timestring = st + '-' + et
                  }
                }
                if (resList[i].DataSource == 1) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/tuan/' + app.globalData.mallId + '/tuan/detail?tid=' + itemList[j].ID
                } else if (resList[i].DataSource == 2) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/gift/' + app.globalData.mallId + '/detail?gid=' + itemList[j].ID
                } else if (resList[i].DataSource == 3) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/activity/detailV2?id=' + itemList[j].ID
                } else if (resList[i].DataSource == 4) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/detail?id=' + itemList[j].ID
                }
              }
            }

            let pageJson = that.data.pageJson
            if (pageJson) {
              let dlist = pageJson.find(item => {
                return item && item.Name === '吾悦集团-小程序-首页定制'
              })
              if (dlist) {
                dlist.dataList = resList
                that.setData({ pageJson: pageJson })
              }
            }
          }
        },
        errorCallback(err) { },
      })
    },
    getMallTabHomeControl:function(){
      var that = this
      let app=getApp()
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/CustomControl/TabHomeControl', postData, {
        successCallback(res) {
  
          if (res.d) {
            var resList = res.d
            var dateNow = Date.now()
  
            for (var i in resList) {
              var itemList = resList[i].Items
  
              if (resList[i].DataSource == 1) {
                resList[i].listUrl = app.globalData.domain + 'a/tuan/' + app.globalData.mallId + '/tuan/index'
              } else if (resList[i].DataSource == 2) {
                resList[i].listUrl = app.globalData.domain + 'a/gift/' + app.globalData.mallId
              } else if (resList[i].DataSource == 3) {
                resList[i].listUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/index?t=1&orderF=5&IsNew=true'
              } else if (resList[i].DataSource == 4) {
                resList[i].listUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/index?t=2&orderF=5&IsNew=true'
              }
  
              for (var j in itemList) {
                if (!common.isNullOrEmpty(itemList[j].Image)) {
                  if (resList[i].ShowType == 2) {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 330, 330, 1, 100, '_raw')
                  } else {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 180, 180, 1, 100, '_raw')
                  }
                }
                if (resList[i].DataSource != 2) {
                  //非积分换礼
                  if (!common.isNullOrEmpty(itemList[j].BeginTime) && !common.isNullOrEmpty(itemList[j].EndTime)) {
                    let sTime = itemList[j].BeginTime
                    let eTime = itemList[j].EndTime
                    sTime = sTime.replace(/-/g, '/')
                    eTime = eTime.replace(/-/g, '/')
                    let bTime = new Date(sTime)
                    bTime = bTime.getTime()
                    let endTime = new Date(eTime)
                    endTime = endTime.getTime()
                    if (dateNow > endTime) {
                      itemList[j].tagName = '已结束'
                      itemList[j].tagType = 2
                    } else if (dateNow < bTime) {
                      if (resList[i].DataSource == 1) {
                        //团购
                        itemList[j].tagName = '未开始'
                        itemList[j].tagType = 2
                      } else {
                        itemList[j].tagName = '即将开始'
                        itemList[j].tagType = 3
                      }
                    } else if (bTime < dateNow && dateNow < endTime) {
                      itemList[j].tagType = 1
  
                      if (resList[i].DataSource == 1) {
                        //团购
                        if (itemList[j].Type === 3) {
                          itemList[j].tagName = '秒杀'
                        }
                      } else {
                        itemList[j].tagName = '进行中'
                      }
                    }
                    let st = itemList[j].BeginTime.replace(/-/g, '.').split(' ')[0]
                    let et = itemList[j].EndTime.replace(/-/g, '.').split(' ')[0]
                    itemList[j].Timestring = st + '-' + et
                  }
                }
                if (resList[i].DataSource == 1) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/tuan/' + app.globalData.mallId + '/tuan/detail?tid=' + itemList[j].ID
                } else if (resList[i].DataSource == 2) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/gift/' + app.globalData.mallId + '/detail?gid=' + itemList[j].ID
                } else if (resList[i].DataSource == 3) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/activity/detailV2?id=' + itemList[j].ID
                } else if (resList[i].DataSource == 4) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/hui/' + app.globalData.mallId + '/promotion/detail?id=' + itemList[j].ID
                } else if (resList[i].DataSource == 5) {
                  itemList[j].detailUrl = app.globalData.domain + 'a/shopping/' + app.globalData.mallId + '/Product/Detail?id=' + itemList[j].ID
                }
              }
            }
  
            let pageJson = that.data.pageJson
            if (pageJson) {
              let dlist = pageJson.find(item => {
                return item && item.Name === '吾悦集团-小程序-首页Tab组件'
              })
              if (dlist) {
                dlist.dataList = resList
                that.setData({ 
                  pageJson: pageJson,
                  tabShoppingList:resList[0],
                  tabShowIndex: 0,
                })
              }
            }
          }
  
        },
        errorCallback(err) {},
      })
    },
    onPullDownRefresh: function (check) {
      let _this=this
      //需要对下拉高度进行判断
      this.loadPageData(function () {
        _this.data.pageJson.map((item, index) => {
          if (item&&item.Name == '吾悦集团-小程序-首页定制') {
            _this.getMallWYHomeControl()
          } else if (item&&item.Name == '吾悦集团-小程序-首页Tab组件') {
            _this.getMallTabHomeControl()
          }
        })
      })
    },
  })
)
