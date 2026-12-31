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
      hiddenCateBox: true, //是否隐藏分类弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      categoryID: 0, // 初始业态
      cateData: [], // 分类数据
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      scrollTop: 0, //滚动条置顶,
      Cname: '', //d-san:升序
      bonusSort: '', // 积分排序 0:asc,1:desc
      canexchange: 0, //1时展示我可兑换
      currentIndex: 0,
      items: [], //；列表数据
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      over: false, //是否加载完成  true表示加载全部
      isLogin: true, //表示是否登录
      perInforNum: '', //积分
      recordHref: '', //兑换记录的链接
      categoryImgCate: false, //分类是否有图
      dataNone: 'none',
      isFixed: false, //筛选部分菜单是否吸顶
      HdHeight: 0,
      nodatatext: '', //无数据提示
      top: 0,
      topImage: {}, //会员图及蓝天白云gif
      isshowhd: true, //是否显示搜索菜单
      isshowpage: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var that = this
      let optionCe = options.ce == 1 || options.canexchange == 1 ? 1 : 0
      this.data.canexchange = optionCe
      //顶部切换数据
      var defaultNavData = [
        {
          type: 'sort',
          index: '0',
          title: '默认排序',
          iconName: 'Siconv2-sort',
          eventName: 'getSortData',
          selected: !optionCe,
        },
        {
          type: 'integral',
          index: '1',
          title: getApp().globalData.jifen,
          iconName: 'Siconv2-intgr-exchag2',
          eventName: 'getPointData',
          selected: false,
        },
        {
          type: 'canexchange',
          index: '3',
          title: '我可兑换',
          iconName: 'Siconv2-allpos',
          eventName: 'getCanExchangeData',
          selected: !!optionCe,
        },
        {
          type: 'cate',
          index: '4',
          title: '全部分类',
          iconName: 'Siconv2-allpos',
          eventName: 'getCateData',
          selected: false,
        },
      ]
      this.setData({
        navBarData: defaultNavData,
        recordHref: this.data.giftWebDomain + getApp().globalData.mallId + '/record',
        jifen: getApp().globalData.jifen,
      })
      //进入页面前判断是否已登录
      that.setData({
        isLogin: common.isLogin(),
      })
      this.data.isLogin ? this.getMallCard() : this.initUnLoginCard()

      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
      this.basicInit() //初始化获取数据(分类以及推荐位图)

      setTimeout(() => {
        that.setData({
          isshowpage: true,
        })
      }, 500)
      this.getShareContent()
    },
    //计算上面内容高度
    getHdHeight () {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#hdbox')
        .boundingClientRect(function (res) {
          that.setData({
            HdHeight: res.height,
          })
        })
        .exec()
    },
    //监听页面滚动.
    scrollTopEvent (e) {
      let { scrollTop } = e.detail
      if (scrollTop >= this.data.HdHeight) {
        this.setData({
          isFixed: true,
        })
      } else {
        this.setData({
          isFixed: false,
        })
      }
    },
    //滚图
    swiperChange: function (e) {
      this.setData({
        currentIndex: e.detail.current,
      })
    },
    /**
     * 绑定跳转事件
     */
    gotoOpenCardPage: function (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType, false, false)
      }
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
    getData: function (first, index) {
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
        _this.data.giftAPIDomain + 'giftmanager/GetGiftInfoList',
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
                _this.data.dataNone = 'block'

                if (common.isNullOrEmpty(index)) {
                  _this.data.nodatatext = '更多礼品敬请期待'
                } else if (index == 3) {
                  //如果是兑换选项无数据
                  _this.data.nodatatext = '您还没有可兑换的礼品'
                } else {
                  _this.data.nodatatext = '暂无筛选结果'
                }
              } else {
                _this.data.loadText = '' //以上为全部 商场不需要显示用图片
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
                  shopname: result[i].Remark,
                  integralOrg: integral,
                  integral: common.numSeparateFormat(integral),
                  href: _this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
                  stock: result[i].sc,
                  payType: result[i].PayType,
                  payMoneyOrg: payMoney,
                  payMoney: common.numSeparateFormat(payMoney),
                  IsVipPrice: result[i].IsVipPrice,
                  marketPrice: marketPrice,
                })
              }
              _this.data.loadText = ''
              if (result.length < _this.data.pageSize) {
                _this.data.loadText = '' //以上为全部 商场不需要显示用图片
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
              nodatatext: _this.data.nodatatext,
              isshowhd: _this.data.isshowhd,
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            _this.setData({
              loading: false,
              loadText: '',
            })
            wx.showToast({
              title: typeof res.e == 'undefined' ? '访问异常,请重试' : res.e,
              icon: 'none',
              duration: 2000,
            })
          },
        },
        1,
      )
    },
    hiddenMask: function () {
      this.setData({
        hiddenMask: true,
        hiddenCateBox: true,
      })
    },
    /**
     * 全部商户
     */
    selectedCateMenu: function (e) {
      this.setData({
        hiddenCateBox: true,
        hiddenSortBox: true,
        categoryID: e.currentTarget.dataset.key,
      })
      let navBarSelectItem = this.data.navBarData.filter(function (x) {
        return x.selected === true
      })
      if (navBarSelectItem.length > 0) {
        let navBarItem = navBarSelectItem.find(item => item.type == 'cate')
        navBarItem.selected = true
        let data = this.data.navBarData
        this.setData({
          navBarData: data,
        })
      }
      this.filterCatekey(this.data.categoryID)
    },

    /**
     * 获取分类数据
     */
    getCateData: function (event) {
      let self = this
      if (self.data.cateData.length > 0) {
        let navBarItem = self.data.navBarData.find(item => item.type == 'cate')
        if (navBarItem.selected) {
          //判断“cate”的select的状态如果是选中的则变成不选中的
          navBarItem.selected = true
          self.setData({
            hiddenCateBox: false,
            hiddenMask: false,
            navBarData: self.data.navBarData,
          })
        } //如果不是选中的则变成选中的
        else {
          navBarItem.selected = true
          self.setData({
            hiddenCateBox: false,
            hiddenMask: false,
            navBarData: self.data.navBarData,
          })
        }
      }
    },
    /*积分排序 */
    getPointData: function (e) {
      let navBar_cate = this.data.navBarData.find(item => item.type == 'cate')
      let navBar_integral = this.data.navBarData.find(item => item.type == 'integral')
      var idx = e.currentTarget.dataset.index
      // if (navBar_cate.selected && navBar_integral.selected) { //判断“cate”是否选中，如果选中，去除选中的状态以及弹框
      //   navBar_cate.selected = false;
      //   this.setData({
      //     hiddenCateBox: true,
      //     hiddenMask: true,
      //     navBarData: this.data.navBarData,
      //   })
      // } else {
      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'integral') {
          item.selected = true
        } else if (item.type == 'sort') {
          item.selected = false
        }
      })
      let data = this.data.navBarData
      let cname = 'd-san'
      let bonusSort = '0'
      if (this.data.Cname == 'd-san') {
        cname = 's-san'
        bonusSort = '1'
      }
      this.setData({
        Cname: cname,
        bonusSort: bonusSort,
        navBarData: data,
        hiddenCateBox: true,
        hiddenMask: true,
      })
      this.getData(true, idx)
      // }
    },
    /*默认排序*/
    getSortData: function (e) {
      let navBa_sort = this.data.navBarData.find(item => item.type == 'sort')
      let navBarsortSelect = navBa_sort.selected
      var idx = e.currentTarget.dataset.index
      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'sort') {
          item.selected = true
        } else if (item.type == 'integral') {
          item.selected = false
        }
      })
      let data = this.data.navBarData
      this.setData({
        hiddenCateBox: true,
        hiddenMask: true,
        navBarData: data,
        Cname: '',
        bonusSort: '',
      })
      //判断"sort"是否选中
      if (!navBarsortSelect) {
        this.getData(true, idx)
      }
    },
    /**
     * 选择排序-子项
     */
    selectedSortMenu: function (e) { },
    /**
     * 点击遮罩层时,重置显示状态
     */
    resetBoxStatus: function () {
      this.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
      })
      let navBarSelectItem = this.data.navBarData.filter(function (x) {
        return x.selected === true
      })
      if (navBarSelectItem.length > 0) {
        let navBarItem = navBarSelectItem.find(item => item.type == 'cate')
        navBarItem.selected = false
        let data = this.data.navBarData
        this.setData({
          navBarData: data,
        })
      }
    },
    /**
     * 绑定选中的分类
     */
    filterCatekey: function (categoryID) {
      //更改分类的选择
      let cateDatas = this.data.cateData
      cateDatas.forEach(function (item) {
        item.selected = false
      })
      let cateItem = cateDatas.find(item => item.Code == categoryID)
      if (cateItem) {
        cateItem.selected = true
        //更改分类选择之后的名称
        let navBarDatas = this.data.navBarData
        let navBarItem = navBarDatas.find(item => item.type == 'cate')
        navBarItem.title = cateItem.Name
        this.setData({
          cateData: cateDatas,
          navBarData: navBarDatas,
          categoryID: categoryID,
          hiddenMask: true,
        })
      }
      //每次更改选中的分类都重新加载数据
      this.getData(true, 4)
    },
    basicInit: function () {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
      }
      //获取分类
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetGiftCategoryList',
        postData,
        {
          successCallback: function (res) {
            let cateDatas = _this.data.cateData
            let result = res.d
            for (let i = 0; i < result.length; i++) {
              cateDatas.push({
                Code: result[i].ID,
                Name: result[i].n,
                imgURL: !res.isp ? '' : common.formatImgUrl(result[i].p, 150, 150, 4),
                selected: i == 0 ? true : false,
              })
            }
            _this.setData({
              cateData: cateDatas,
              categoryImgCate: res.isp,
            })
            //加载数据
            if (_this.options.cid) {
              _this.filterCatekey(_this.options.cid)
            } else {
              _this.getData(true)
            }
          },
          errorCallback: function (res) { },
        },
        1,
      )
    },
    goAuthPage: function () {
      let pageUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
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
        _this.data.giftAPIDomain + 'giftmanager/GetMallCard',
        postData,
        {
          successCallback: function (res) {
            if (res.m == 1) {
              let level = res.d.CardLevel
              let topImage = _this.data.topImage
              let bonus = res.d.Bonus
              topImage.level = level
              if (level == 1) {
                //电子会员
                topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/73g8v8aa-1300-4c55-bd9c-3a70cf4d2854.png'
                topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/79g6z6ef-284f-496c-9841-4a8b4f480040.png'
                topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/7ag4y3ff-ff39-4dca-9ef3-b4ada4455450.png'
                topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/7fhfpa5b-6ab6-4d91-9e6b-e8cf78a2497b.png'
                topImage.cardName = '电子会员'
                topImage.cardNameEng = 'ELECTRONIC MEMBER'
                topImage.cardCss = ''
              } else if (level == 2) {
                //银卡会员
                topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/73g8v8aa-1300-4c55-bd9c-3a70cf4d2854.png'
                topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/7egezb2c-3972-4a78-b86b-a91f83d4bb1e.png'
                topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/7ag4y3ff-ff39-4dca-9ef3-b4ada4455450.png'
                topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/7fhfpa5b-6ab6-4d91-9e6b-e8cf78a2497b.png'
                topImage.cardName = '银卡会员'
                topImage.cardNameEng = 'SILVER MEMBER'
                topImage.cardCss = ''
              } else if (level == 3) {
                //金卡会员
                topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/73g8v8aa-1300-4c55-bd9c-3a70cf4d2854.png'
                topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/7bgfze5c-e31d-47f3-bdbe-49f868309d2f.png'
                topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/7ag4y3ff-ff39-4dca-9ef3-b4ada4455450.png'
                topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/7fhfpa5b-6ab6-4d91-9e6b-e8cf78a2497b.png'
                topImage.cardName = '金卡会员'
                topImage.cardNameEng = 'GOLD MEMBER'
                topImage.cardCss = ''
              } else if (level == 4) {
                //黑卡会员
                topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/71h96c16-dc84-401e-a904-d44ffa1f2acc.png'
                topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/73gbza51-fecc-4d5c-94f8-07d5af10f489.png'
                topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/75g2ycdd-41e5-440c-a558-a5284edb69e9.png'
                topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/74h0p99b-6c42-42c2-a6de-b7ac74ebf973.png'
                topImage.cardName = '黑卡会员'
                topImage.cardNameEng = 'BLACK MEMBER'
                topImage.icolorName = 'icolorwhite'
                topImage.cardCss = 'blk'
              } else if (level == 5) {
                //黑钻卡会员
                topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/71h96c16-dc84-401e-a904-d44ffa1f2acc.png'
                topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/78g4z33b-2ed3-4920-ae48-971e2ca24934.png'
                topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/7ag1yeee-5daa-464e-8bc4-0e04228dd968.png'
                topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/78hfpcee-9860-4079-b5ed-494fc97f1076.png'
                topImage.cardName = '黑钻卡会员'
                topImage.cardNameEng = 'DIAMOND MEMBER'
                topImage.icolorName = 'icolorwhite'
                topImage.cardCss = 'dm'
              }
              _this.setData({
                topImage: topImage,
                perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : common.numSeparateFormat(bonus),
              })
              //计算吸顶高度滚动时固定搜索条
              _this.getHdHeight()
            }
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
                let pageUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
                common.goAuthPage(pageUrl)
                //common.goAuthPage()
              }
            }
          },
        },
        1,
      )
    },

    //获取可兑换
    getCanExchangeData: function (e) {
      if (!this.data.isLogin) {
        common.goAuthPage(`${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`)
        return
      }
      var idx = e.currentTarget.dataset.index
      let navBa_sort = this.data.navBarData.find(item => item.type == 'canexchange')
      let navBarsortSelect = navBa_sort.selected
      var canexchange = 0
      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'canexchange') {
          item.selected = !item.selected
          if (item.selected) {
            canexchange = 1
          }
        }

        // else {
        // 	item.selected = false;
        // }
      })

      //this.resetInitdata();
      this.setData({
        hiddenfilterBox: true, //是否隐藏分类弹窗框
        hiddenMask: true, //是否隐藏遮罩层
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        items: [], //；列表数据
        st: '',
        Cname: '', //d-san:升序
        bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
        canexchange: canexchange,
        navBarData: this.data.navBarData,
      })
      this.getData(true, idx)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
        isLogin: common.isLogin(),
      })
      this.data.isLogin ? this.getMallCard() : this.initUnLoginCard()
    },

    initUnLoginCard () {
      let topImage = this.data.topImage
      //电子会员
      topImage.roundimg = 'https://i1.mallcoo.cn/sp_mall/73g8v8aa-1300-4c55-bd9c-3a70cf4d2854.png'
      topImage.cardimg = 'https://i1.mallcoo.cn/sp_mall/7fg6z361-9ee8-40c3-9a06-d0f2e1219470.png'
      topImage.integimg = 'https://i1.mallcoo.cn/sp_mall/7eg1z359-3ad2-44b7-b7b6-3a0cabc27b2a.png'
      topImage.logoimg = 'https://i1.mallcoo.cn/sp_mall/7fhfpa5b-6ab6-4d91-9e6b-e8cf78a2497b.png'
      topImage.cardName = '请登录'
      topImage.cardNameEng = 'PLEASE LOGIN'
      topImage.cardCss = ''
      this.setData({
        topImage,
      })
      this.getHdHeight()
    },
    //去注册登录
    gotoauthPage: function () {
      if (!this.data.isLogin) {
        common.goAuthPage(`${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`)
      }
    },

    //获取分享图
    getShareContent: function () {
      let _this = this;
      let postData = {
        MallID: getApp().globalData.mallId
      };
      //获取推荐图
      common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetShareContent', postData, {
        successCallback: function (res) {
          let result = res.d;
          if (result.Photo) {
            result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1)
          }
          _this.setData({
            shareData: result
          })
        },
        errorCallback: function (res) { }
      });
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let pageUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
      let shareUrl = '/pages/share/index?url=' + encodeURIComponent(pageUrl)
      let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
      let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
      return {
        title: title,
        path: shareUrl,
        imageUrl: photo,
      }
    },
    onShareTimeline: function () {
      let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
      return {
        title: title,
      }
    },
  }),
)
