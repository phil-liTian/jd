const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navBarData: [],
      isLogin: true,
      perInforNum: '', //积分
      recordHref: '', //兑换记录的链接
      categoryID: 0, // 初始业态
      cateData: [], // 分类数据
      filtrateSelected: [], // 选中的分类数据
      hiddenfilterBox: true, //是否隐藏分类弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      over: false, //是否加载完成  true表示加载全部
      dataNone: 'none',
      canexchange: 0, //是否可兑换
      Cname: '', //d-san:升序
      bonusSort: '', // 积分排序 0:asc,1:desc
      items: [], //；列表数据
      recommendData: {}, //获取推荐图
      giftAPIDomain: getApp().globalData.domain + 'api/gift/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      st: 2, //最新默认参数   1.最新，2.最热
      recommendData: {}, //推荐位
      showrecomment: false,
      windowHeight: 0,
      defaultNavData: [
        {
          type: 'new',
          index: '0',
          title: '最热',
          eventName: 'getNewData',
          selected: true,
          scsaeventKey: 32,
        },
        {
          type: 'canexchange',
          index: '1',
          title: '可兑换',
          eventName: 'getCanExchangeData',
          selected: false,
          scsaeventKey: 34,
        },
        {
          type: 'cate',
          index: '2',
          title: '分类',
          eventName: 'getCateData',
          selected: false,
          scsaeventKey: 35,
        },
        {
          type: 'integral',
          index: '3',
          title: '积分',
          switchIcon: 'normal', //normal ,up, down
          eventName: 'getPointData',
          selected: false,
          scsaeventKey: 37,
        },
      ],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      //假数据，请勿使用
      this.setData({
        wrapStyle: 'padding-top:' + (app.globalData.statusBarHeight + 44) + 'px',
      })
      this.getrecommend() //获取推荐位
      this.basicInit() //初始化获取数据(分类以及推荐位图)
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
        cids: _this.data.filtrateSelected,
        bs: _this.data.bonusSort,
        st: _this.data.st,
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
                if (result[i].sc <= 0 && _this.data.canexchange == 1) {
                  continue
                }
                var IsBegin = false
                var NowDate = new Date()
                var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
                var ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
                  ? result[i].ExchangeStartTime
                  : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
                if (OnlineData > NowDate || ExchangeStartData > NowDate) {
                  IsBegin = true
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
                  IsBegin: IsBegin,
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
    goAuthPage: function() {
      let pageUrl = this.pageUrl
      common.goAuthPage(encodeURIComponent(pageUrl))
    },
    /**
     * 切换顶部选项卡
     */
    selectedNavMenu: function(e) {
      var data = []
      var type = e.currentTarget.dataset.type
      var self = this
      this.data.navBarData.forEach(function(item, index) {
        if (item.type == type) {
          item.selected = true
          if (type == 'cate') {
            self.setData({
              hiddenfilterBox: false,
              hiddenMask: false,
            })
          }
        } else {
          item.selected = false
          if (item.type == 'integral') {
            item.switchIcon = 'normal'
          }
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
      // if(type != 'cate'){
      //   self.getData(true);
      // }
    },
    /*积分排序 */
    getPointData: function() {
      let self = this
      let navBar_cate = this.data.navBarData.find(item => item.type == 'cate')
      let navBar_integral = this.data.navBarData.find(item => item.type == 'integral')
      if (navBar_cate.selected && navBar_integral.selected) {
        //判断“cate”是否选中，如果选中，去除选中的状态以及弹框
        navBar_cate.selected = false
        this.setData({
          hiddenfilterBox: true,
          hiddenMask: true,
          navBarData: this.data.navBarData,
        })
      } else {
        this.data.navBarData.forEach(function(item, index) {
          if (item.type == 'integral') {
            item.selected = true
            var order_selected = ''
            if (item.switchIcon == 'normal') {
              item.switchIcon = 'up'
              order_selected = '积分由高到低'
            } else if (item.switchIcon == 'up') {
              item.switchIcon = 'down'
              order_selected = '积分由低到高'
            } else if (item.switchIcon == 'down') {
              item.switchIcon = 'up'
              order_selected = '积分由高到低'
            }
            common.saAddEventArg(`${JSON.stringify({ eventKey: 38, eventData: { order_selected: order_selected } })}`)
          } else {
            item.selected = false
            // item.switchIcon = 'normal';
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
          st: '',
        })
        this.resetInitdata()
        this.setData({
          Cname: cname,
          bonusSort: bonusSort,
          navBarData: data,
          hiddenfilterBox: true,
          hiddenMask: true,
        })
        this.getData(true)
      }
    },
    /**
     * 获取分类数据
     */
    getCateData: function(event) {
      // if (this.data.cateData.length > 0) {
      //   let navBarItem = this.data.navBarData.find((item) => item.type == "cate")
      //   if (navBarItem.selected) { //判断“cate”的select的状态如果是选中的则变成不选中的
      //     navBarItem.selected = false;
      //     let data = this.data.navBarData;
      //     this.setData({
      //       hiddenfilterBox: true,
      //       hiddenMask: true,
      //       navBarData: data
      //     })
      //   } else //如果不是选中的则变成选中的
      //   {
      //     navBarItem.selected = true;
      //     let data = this.data.navBarData;
      //     this.setData({
      //       hiddenfilterBox: false,
      //       hiddenMask: false,
      //       navBarData: data
      //     })
      //   }
      // }
    },
    //获取可兑换
    getCanExchangeData: function() {
      if (!this.data.isLogin) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.resetInitdata()
      this.setData({
        hiddenfilterBox: true, //是否隐藏分类弹窗框
        hiddenMask: true, //是否隐藏遮罩层
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        Cname: '', //d-san:升序
        bonusSort: '0', // 积分排序 0:asc,1:desc
        items: [], //；列表数据
        st: '',
        canexchange: 1,
      })
      // this.setData({
      //   st: '',
      //   canexchange: 1
      // })
      this.getData(true)
    },
    // 获取最新
    getNewData: function() {
      let st = this.data.st == 1 ? 2 : 1
      let stName = this.data.st == 1 ? '最热' : '最新'
      console.log(st)
      common.saAddEventArg(`${JSON.stringify({ eventKey: 33, eventData: { order_selected: stName } })}`)
      let defaultNavData = this.data.defaultNavData
      defaultNavData[0].title = stName
      this.resetInitdata()
      this.setData({
        st: st,
        defaultNavData: defaultNavData,
      })

      this.getData(true)
    },

    // 点击选项卡后初始化数据
    resetInitdata: function() {
      this.setData({
        hiddenfilterBox: true, //是否隐藏分类弹窗框
        hiddenMask: true, //是否隐藏遮罩层
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        Cname: '', //d-san:升序
        bonusSort: '', // 积分排序 0:asc,1:desc
        items: [], //；列表数据
        //categoryID: 0, // 初始业态
        //cateData: [], // 分类数据
        canexchange: 0,
        //filtrateSelected:[],
      })
    },
    filtrateSure: function() {
      this.setData({
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        Cname: '', //d-san:升序
        bonusSort: '', // 积分排序 0:asc,1:desc
        items: [], //；列表数据
        categoryID: 0, // 初始业态
        //cateData: [], // 分类数据
        canexchange: 0,
        hiddenfilterBox: true, //是否隐藏分类弹窗框
        hiddenMask: true, //是否隐藏遮罩层
      })
      this.setData({
        categoryID: this.data.filtrateSelected,
        //navBarData:this.data.defaultNavData,
      })
      var category_selected = ''
      var filtrateSelected = this.data.filtrateSelected
      try {
        if (this.data.filtrateSelected) {
          var selectCate = this.data.cateData.filter(function(item) {
            return filtrateSelected.indexOf(item.Code) > -1
          })
          var selectCateArr = selectCate.map(function(item) {
            return item.Name
          })
          category_selected = selectCateArr.join(',')
        }
        common.saAddEventArg(`${JSON.stringify({ eventKey: 36, eventData: { category_selected: category_selected } })}`)
      } catch (error) {
        console.log('构建埋点数据失败')
      }
      //this.selectedNavMenu({ currentTarget: { dataset: { type: 'new' } } })
      this.getData(true)
    },
    maskclicked: function() {
      this.setData({
        hiddenfilterBox: true,
        hiddenMask: true,
      })
    },
    /**
     * 点击遮罩层时,重置显示状态
     */
    resetBoxStatus: function() {
      let cateData = this.data.cateData
      for (var i in cateData) {
        cateData[i].selected = false
      }
      this.setData({
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        items: [], //；列表数据
        canexchange: 0,
        cateData: cateData,
        filtrateSelected: [],
        hideLoading: true,
        categoryID: 0,
      })
      this.getData(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      //顶部切换数据
      //初始数据为空
      this.setData({
        //mapUrl: $Domain_Map_WebSite + $mid,
        windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      })

      this.setData({
        isLogin: common.isLogin(),
        //isShowRain: common.isLogin()
      })

      if (this.data.isLogin) {
        this.getMallCard()
      }
      this.setData({
        navBarData: this.data.defaultNavData,
        recordHref: this.data.giftWebDomain + getApp().globalData.mallId + '/record',
      })

      wx.createSelectorQuery()
        .select('#hd_nav1')
        .boundingClientRect(rect => {
          if (rect && rect.height) {
            this.setData({
              showBoxTopStyle: `top: ${rect.height}px;`,
            })
          }
        })
        .exec()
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
          filtrateSelected: [categoryID],
          hiddenMask: true,
        })
      }
      //每次更改选中的分类都重新加载数据
      this.getData(true)
    },
    //获取商场推荐位
    getrecommend: function() {
      var self = this
      common.invokeAPI(
        self.domain + 'api/content/Recommend/GetRecommend',
        {
          MallID: getApp().globalData.mallId,
          ModuleID: 8,
          RefID: '',
          SubModuleID: 81,
        },
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var imgUrl = common.formatImgUrl(res.d.Photo)
              res.d.Photo = imgUrl
              if (!common.isNullOrEmpty(res.d.ResUrl)) {
                // var dataHref = res.d.ResUrl.replace("{PPRID}", pprId);
                // res.d.ResUrl = dataHref;
              } else {
                res.d.ResUrl = ''
              }
              self.setData({
                recommendData: res.d,
                showrecomment: true,
              })
            }
          },
        }
      )
    },
    //
    basicInit: function() {
      let _this = this
      let postData = {
        mid: getApp().globalData.mallId,
      }
      //获取分类
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GetGiftCategoryList',
        postData,
        {
          successCallback: function(res) {
            let cateDatas = _this.data.cateData
            let result = res.d
            for (let i = 0; i < result.length; i++) {
              if (result[i].ID == 0) {
                continue
              }
              cateDatas.push({
                Code: result[i].ID,
                Name: result[i].n,
                // imgURL: !res.isp ? "" : common.formatImgUrl(result[i].p, 150, 150, 4),
                // selected: i == 0 ? true : false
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
          errorCallback: function(res) {},
        },
        1
      )
    },
    //筛选选中了某个类型
    selectedSortMenu: function(e) {
      let sortData = e.currentTarget.dataset.url
      let cateData = this.data.cateData
      let selectdata = this.data.filtrateSelected
      for (var i in cateData) {
        if (cateData[i].Code == sortData) {
          // cateData[i].selected = true;
          if (cateData[i].selected) {
            cateData[i].selected = false
            for (var j in selectdata) {
              if (selectdata[j] == sortData) {
                selectdata.splice(j, 1)
              }
            }
          } else {
            cateData[i].selected = true
            if (selectdata.indexOf(sortData) == -1 && sortData != 0) {
              //暂时处理分类id 为0的情况
              selectdata.push(sortData)
            }
          }
        }
        //  else {
        //   cateData[i].selected = false;
        // }
      }
      this.setData({
        cateData: cateData,
        filtrateSelected: selectdata,
      })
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
        // imageUrl: 'https://i1.mallcoo.cn/sp_mall/6452nd43-1435-4277-a5ff-e7d966d5444b_300x1_3_0_0.png',
      }
    },
  })
)
