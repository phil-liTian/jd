// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      canexchange: 0, //1时展示我可兑换
      bonusSort: '', //积分排序 '':默认, '0':asc升序, '1':desc降序
      imgUrls: [],
      indicatorDots: true, //是否显示点
      items: [], //；列表数据
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: `${getApp().globalData.domain}a/gift/`, //web域名
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      over: false, //是否加载完成  true表示加载全部
      isLogin: true, //表示是否登录
      perInforNum: '', //积分
      recordHref: '', //兑换记录的链接
      cateData: [], // 分类数据
      currentTabIndex: 0, // 当前选中的 tab 索引
      categoryID: 0, // 当前选中的分类 ID
      dataNone: 'none',
      autoplay: true, //是否自动轮播
      isShowRain: false, //表示显示波浪
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var that = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
      this.setData({
        recordHref: `${this.data.giftWebDomain + getApp().globalData.mallId}/record`,
        jifen: getApp().globalData.jifen,
      })
      this.basicInit() //初始化获取数据(分类以及推荐位图)
    },
    /**
     * 加载更多
     */
    loadMore: function () {
      this.getData(false)
    },
    /**
     * 加载全部数据
     */
    getData: function (first) {
      //first:表示是否从第一页重新加载
      let _this = this
      if (_this.data.loading) {
        //加载中
        return
      }
      if (first) {
        //如果重新加载则初始化pageIndex=1；items=[]
        _this.setData({
          pageIndex: 1,
          items: [],
          over: false,
          dataNone: 'none',
        })
      }
      if (_this.data.over) {
        //加载完成
        return
      }
      let postData = {
        mid: getApp().globalData.mallId,
        pi: _this.data.pageIndex,
        ps: _this.data.pageSize,
        cid: _this.data.categoryID,
        bs: _this.data.bonusSort,
        ce: _this.data.canexchange,
      }
      // 加载中
      this.setData({
        loading: true,
        loadText: '正在加载中...',
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetGiftInfoList`,
        postData,
        {
          successCallback: function (res) {
            wx.hideLoading()
            let result = res.d
            let list = _this.data.items
            _this.data.dataNone = 'none'
            if (result == null || result.length == 0) {
              //没有数据的时候
              if (_this.data.pageIndex == 1) {
                _this.data.loadText = ''
                _this.data.dataNone = 'display'
              } else {
                _this.data.loadText = '以上为全部'
              }
              _this.data.over = true
            } else {
              for (let i = 0; i < result.length; i++) {
                let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
                if (result[i].iht) {
                  imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
                }
                var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b
                var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney
                var marketPrice = result[i].MarketPrice
                list.push({
                  id: result[i].id,
                  img: imgUrl,
                  title: result[i].n,
                  integralOrg: integral,
                  integral: common.numSeparateFormat(integral),
                  href: `${_this.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${result[i].id}`,
                  stock: result[i].sc,
                  payType: result[i].PayType,
                  payMoneyOrg: payMoney,
                  payMoney: common.numSeparateFormat(payMoney),
                  IsVipPrice: result[i].IsVipPrice,
                  marketPrice: marketPrice,
                  IsAboutBegin: result[i].IsAboutBegin,
                })
              }
              _this.data.loadText = ''
              if (result.length < _this.data.pageSize) {
                _this.data.loadText = '以上为全部'
                _this.data.over = true
              }
            }

            _this.setData({
              pageIndex: _this.data.pageIndex + 1,
              items: list,
              over: _this.data.over,
              loadText: _this.data.loadText,
              loading: false,
              dataNone: _this.data.dataNone,
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            _this.setData({
              loading: false,
              loadText: '',
            })
            wx.showToast({
              title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
              icon: 'none',
              duration: 2000,
            })
          },
        },
        1
      )
    },
    /**
     * Tab 切换事件
     */
    onTabChange: function (e) {
      const { index, cateId } = e.detail
      this.setData({
        currentTabIndex: index,
        categoryID: cateId,
      })
      this.getData(true)
    },
    /**
     * 积分值排序
     * 0: asc(升序/小到大), 1: desc(降序/大到小)
     */
    onSortTap: function () {
      let sort = ''
      if (this.data.bonusSort === '') {
        // 第一次点击:降序(大到小)
        sort = '1'
      } else if (this.data.bonusSort === '1') {
        // 第二次点击:升序(小到大)
        sort = '0'
      } else {
        // 第三次点击:恢复默认
        sort = ''
      }
      this.setData({
        bonusSort: sort,
      })
      this.getData(true)
    },
    /**
     * 我可兑换
     */
    onExchangeTap: function () {
      this.setData({
        canexchange: this.data.canexchange === 0 ? 1 : 0,
      })
      this.getData(true)
    },
    basicInit: function () {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
      }
      //获取推荐图
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetFocusPhotoList`,
        postData,
        {
          successCallback: function (res) {
            let result = res.d
            for (let i = 0; i < result.length; i++) {
              result[i].Photo = common.formatImgUrl(result[i].Photo, 750, 320, 4)
            }
            _this.setData({
              imgUrls: result,
            })
          },
          errorCallback: function (res) {},
        },
        1
      )
      //获取分类
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetGiftCategoryList`,
        postData,
        {
          successCallback: function (res) {
            let cateDatas = _this.data.cateData
            let result = res.d
            for (let i = 0; i < result.length; i++) {
              cateDatas.push({
                ID: result[i].ID,
                Name: result[i].n,
              })
            }
            _this.setData({
              cateData: cateDatas,
            })
            //加载数据
            if (_this.options.cid) {
              const index = cateDatas.findIndex(item => item.ID == _this.options.cid)
              if (index > -1) {
                _this.setData({
                  currentTabIndex: index,
                  categoryID: _this.options.cid,
                })
              }
              _this.getData(true)
            } else {
              _this.getData(true)
            }
          },
          errorCallback: function (res) {},
        },
        1
      )
    },
    goAuthPage: function () {
      let pageUrl = this.pageUrl
      common.goAuthPage(pageUrl)
    },
    //查询会员信息
    getMallCard: function () {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      //获取分类
      common.invokeAPI(
        `${_this.data.giftAPIDomain}giftmanager/GetMallCard`,
        postData,
        {
          successCallback: function (res) {
            let bonus = res.d.Bonus
            _this.setData({
              perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus,
            })
          },
          errorCallback: function (res) {
            if (res.m == -1 || res.m == -909) {
              // 超时
              _this.setData({
                perInforNum: '0',
              })
            } else {
              _this.setData({
                perInforNum: '0',
              })
              if (res.m == 320) {
                let pageUrl = _this.pageUrl
                common.goAuthPage(pageUrl)
                //common.goAuthPage()
              }
            }
          },
        },
        1
      )
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
        isLogin: common.isLogin(),
        isShowRain: common.isLogin(),
      })
      if (this.data.isLogin) {
        this.getMallCard()
      }
    },
    //去注册登录
    gotoauthPage: function () {
      common.goAuthPage(this.pageUrl)
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: `${getApp().globalData.jifen}换礼`,
        path: shareUrl,
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/6452nd43-1435-4277-a5ff-e7d966d5444b_300x240_1_0_0.png',
      }
    },
    onShareTimeline: function () {
      return {
        title: `${getApp().globalData.jifen}换礼`,
      }
    },
  })
)
