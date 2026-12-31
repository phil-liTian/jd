// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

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
      filtrateSelected: [], // 选中的分类数据
      pageIndex: 1,
      pageSize: 10,
      canexchange: 0, //是否可兑换
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      scrollTop: 0, //滚动条置顶,
      Cname: '', //d-san:升序
      bonusSort: '', // 积分排序 0:asc,1:desc
      imgUrls: [],
      indicatorDots: true, //是否显示点
      items: [], //；列表数据
      giftAPIDomain: getApp().globalData.domain + 'api/gift/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      over: false, //是否加载完成  true表示加载全部
      isLogin: true, //表示是否登录
      perInforNum: '', //积分
      recordHref: '', //兑换记录的链接
      categoryImgCate: false, //分类是否有图
      isShowRain: false, //表示显示波浪
      dataNone: 'none',
      autoplay: true, //是否自动轮播
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var that = this
      this.setData({
        recordHref: this.data.giftWebDomain + getApp().globalData.mallId + '/record',
      }),
        //获取页面高度用于scroll分页加载
        wx.getSystemInfo({
          success: function(res) {
            that.setData({
              windowHeight: res.windowHeight - that.data.navigationBarHeight,
            })
          },
        })
      this.basicInit() //初始化获取数据(分类以及推荐位图)
    },
    /**
     * 绑定跳转事件
     */
    gotoOpenCardPage: function(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType, false, false)
      }
    },

    /**
     * 加载更多
     */
    loadMore: function() {
      this.getData(false)
    },
    /**
     * 加载全部数据
     */
    getData: function(first) {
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
          successCallback: function(res) {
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
                list.push({
                  id: result[i].id,
                  img: imgUrl,
                  title: result[i].n,
                  integral: result[i].b,
                  href: _this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
                  stock: result[i].sc,
                  payType: result[i].PayType,
                  payMoney: result[i].PayMoney,
                  marketPrice: result[i].MarketPrice,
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
            console.log(_this.data.items)
          },
          errorCallback: function(res) {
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
        1
      )
    },

    /**
     * 选择分类
     */
    selectedCategoryMenu: function(e) {
      this.setData({
        hiddenCateBox: true,
        hiddenSortBox: true,
        categoryID: e.currentTarget.dataset.key,
      })
      this.filterCatekey(this.data.categoryID)
    },

    /**
     * 获取分类数据
     */
    getCateData: function(event) {
      if (this.data.cateData.length > 0) {
        let navBarItem = this.data.navBarData.find(item => item.type == 'cate')
        if (navBarItem.selected) {
          //判断“cate”的select的状态如果是选中的则变成不选中的
          navBarItem.selected = false
          let data = this.data.navBarData
          this.setData({
            hiddenCateBox: true,
            hiddenMask: true,
            navBarData: data,
          })
        } //如果不是选中的则变成选中的
        else {
          navBarItem.selected = true
          let data = this.data.navBarData
          this.setData({
            hiddenCateBox: false,
            hiddenMask: false,
            navBarData: data,
          })
        }
      }
    },
    /*积分排序 */
    getPointData: function() {
      let navBar_cate = this.data.navBarData.find(item => item.type == 'cate')
      let navBar_integral = this.data.navBarData.find(item => item.type == 'integral')
      if (navBar_cate.selected && navBar_integral.selected) {
        //判断“cate”是否选中，如果选中，去除选中的状态以及弹框
        navBar_cate.selected = false
        this.setData({
          hiddenCateBox: true,
          hiddenMask: true,
          navBarData: this.data.navBarData,
        })
      } else {
        this.data.navBarData.forEach(function(item, index) {
          if (item.type == 'integral') {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        let data = this.data.navBarData
        let cname = 's-san'
        let bonusSort = '1'
        if (this.data.Cname == 's-san') {
          cname = 'd-san'
          bonusSort = '0'
        }
        this.setData({
          Cname: cname,
          bonusSort: bonusSort,
          navBarData: data,
          hiddenCateBox: true,
          hiddenMask: true,
        })
        this.getData(true)
      }
    },
    /*默认排序*/
    getSortData: function() {
      let navBa_sort = this.data.navBarData.find(item => item.type == 'sort')
      let navBarsortSelect = navBa_sort.selected
      this.data.navBarData.forEach(function(item, index) {
        if (item.type == 'sort') {
          item.selected = true
        } else {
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
        this.getData(true)
      }
    },
    /**
     * 点击遮罩层时,重置显示状态
     */
    resetBoxStatus: function() {
      this.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
      })
      let navBarSelectItem = this.data.navBarData.filter(function(x) {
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
    filterCatekey: function(categoryID) {
      //更改分类的选择
      let cateDatas = this.data.cateData
      cateDatas.forEach(function(item) {
        item.selected = false
      })
      let cateItem = cateDatas.find(item => item.Code == categoryID)
      if (cateItem) {
        cateItem.selected = true

        this.setData({
          cateData: cateDatas,
          categoryID: categoryID,
          hiddenMask: true,
        })
      }
      //每次更改选中的分类都重新加载数据
      this.getData(true)
    },
    basicInit: function() {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
      }
      //获取推荐图
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetFocusPhotoList',
        postData,
        {
          successCallback: function(res) {
            let result = res.d
            for (let i = 0; i < result.length; i++) {
              result[i].Photo = common.formatImgUrl(result[i].Photo, 750, 320, 4)
            }
            _this.setData({
              imgUrls: result,
            })
          },
          errorCallback: function(res) {},
        },
        1
      )
      //获取分类
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetGiftCategoryList',
        postData,
        {
          successCallback: function(res) {
            let cateDatas = _this.data.cateData
            let result = res.d
            let cateid = ''
            for (let i = 1; i < result.length; i++) {
              cateDatas.push({
                Code: result[i].ID,
                Name: result[i].n,
                imgURL: !res.isp ? '' : common.formatImgUrl(result[i].p, 150, 150, 4),
                selected: i == 1 ? true : false,
              })
              if (i === 1) {
                cateid = result[i].ID
              }
            }
            _this.setData({
              cateData: cateDatas,
              categoryImgCate: res.isp,
              categoryID: cateid,
            })
            //加载数据
            if (_this.options.cid) {
              _this.filterCatekey(_this.options.cid)
            } else {
              _this.getData(true)
            }
          },
          errorCallback: function(res) {},
        },
        1
      )
    },
    goAuthPage: function() {
      let pageUrl = this.pageUrl
      common.goAuthPage(pageUrl)
    },
    //查询会员信息
    getMallCard: function() {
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
          successCallback: function(res) {
            let bonus = res.d.Bonus
            _this.setData({
              perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus,
            })
          },
          errorCallback: function(res) {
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
                let pageUrl = this.pageUrl
                common.goAuthPage(encodeURIComponent(pageUrl))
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
    onReady: function() {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        isLogin: common.isLogin(),
        isShowRain: common.isLogin(),
      })
      if (this.data.isLogin) {
        this.getMallCard()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        title: '积分换礼',
        path: shareUrl,
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/6452nd43-1435-4277-a5ff-e7d966d5444b_300x1_3_0_0.png',
      }
    },
    /**
     * 页面固定 点击事件
     */
    bottomClicked: function(e) {
      if (!this.data.isLogin) {
        this.goAuthPage()
        return
      }
      let index = e.currentTarget.dataset.index
      if (index == 1) {
        //可兑换
        let canexchangenum = 1
        if (this.data.canexchange === 1) {
          canexchangenum = 0
        }
        this.setData({
          pageIndex: 1,
          pageSize: 10,
          loadText: '', //加载提醒文案
          loading: false, //加载状态   true表示加载中
          over: false, //是否加载完成  true表示加载全部
          dataNone: 'none',
          items: [], //；列表数据
          canexchange: canexchangenum,
          hideLoading: true,
        })
         this.getData(true)
      } else if (index == 2) {
        let url = this.domain + 'a/gift/' + getApp().globalData.mallId + '/record'
        common.goRoutePage(url)
      } else if (index == 3) {
        let url = this.domain + 'a/coupon/' + getApp().globalData.mallId
        common.goRoutePage(url)
      }
    },
  })
)
