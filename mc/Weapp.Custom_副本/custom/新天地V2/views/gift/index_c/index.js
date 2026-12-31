import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      backgroundValue: 'rgba(255, 255, 255, 0)',
      navBarData: [],
      isLogin: true,
      perInforNum: '', //积分
      recordHref: '', //兑换记录的链接
      categoryID: 0, // 初始业态
      cateData: [], // 分类数据
      filtrateSelected: [], // 选中的分类数据
      hiddenSortBox: true, //是否隐藏默认选项弹框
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
      pointWebDomain: getApp().globalData.domain + 'a/user/',
      st: '', //最新默认参数   1.最新，2.最热
      NotSellOut: '', //不看售罄参数
      showrecomment: false,
      windowHeight: 0,
      defaultNavData: [
        {
          type: 'new',
          index: '0',
          title: '默认',
          eventName: 'getNewData',
          selected: true,
          scsaeventKey: 32,
          subMenu: [
            {
              id: 0,
              Name: '默认',
              st: 0,
              selected: true,
            },
            {
              id: 1,
              Name: '上架时间',
              st: 1,
              selected: false,
            },
            {
              id: 2,
              Name: '人气优先',
              st: 2,
              selected: false,
            },
          ],
        },
        {
          type: 'integral',
          index: '1',
          title: getApp().globalData.jifen + '排序',
          switchIcon: 'normal', //normal ,up, down
          eventName: 'getPointData',
          selected: false,
          scsaeventKey: 37,
        },
        {
          type: 'sellout',
          index: '2',
          title: '不看售罄',
          eventName: 'handleNoSellOut',
          selected: false,
          scsaeventKey: 35,
        },
        {
          type: 'canexchange',
          index: '3',
          title: '我能兑换',
          eventName: 'getCanExchangeData',
          selected: false,
          scsaeventKey: 34,
        },
      ],
      categoryLineMove: '',
      expiredBounsTips: '',
      indicatorDots: true, //是否显示点
      autoplay: true, //是否自动轮播
      recordHref: '',
      pointHref: '',
      jifen: '',
      top: 0,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      expiredBounsTipsUrl: "",
      proportion: -1,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        isLogin: common.isLogin(),
        noShowCategory: +options.noShowCategory,
        //isShowRain: common.isLogin()
      })
      //假数据，请勿使用
      this.setData({
        wrapStyle: 'padding-top:' + (app.globalData.statusBarHeight + 44) + 'px',
      })
      this.setData({
        recordHref: getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/record',
        pointHref: this.data.pointWebDomain + getApp().globalData.mallId + '/point/list',
        jifen: getApp().globalData.jifen,
      })
      //获取页面高度用于scroll分页加载
      var _this = this
      wx.getSystemInfo({
        success: function (res) {
          _this.setData({
            // windowHeight: res.windowHeight - _this.data.navigationBarHeight
            windowHeight: res.windowHeight,
          })
        },
      })
      // this.getrecommend() //获取推荐位
      this.getAmountExchangeRule() //初始化获取数据(分类以及推荐位图)
      // let p1 = this.getBonusTips(); //获取tips
      // let p2 = this.getGiftConfig();//获取icons和轮播
      if (this.data.isLogin) {
        Promise.all([this.getBonusTips(), this.getGiftConfig()])
          .then(result => {
            _this.getTopHeight() //['成功了', 'success']
          })
          .catch(error => {
            _this.getTopHeight()
          })
      } else {
        this.getGiftConfig().then(() => {
          this.getTopHeight()
        })
      }
    },
    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.setData({
            proportion: res.d.data.Proportion
          })
        }
        this.basicInit();
      }).catch(err => {
        this.basicInit();
      })
    },
    //去注册登录
    gotoauthPage: function () {
      common.goAuthPage(this.pageUrl)
    },
    //获取吸顶元素距离顶部的高度
    getTopHeight() {
      let _this = this
      const query = wx.createSelectorQuery()
      query
        .select('#d1')
        .boundingClientRect(function (res) {
          _this.data.top = res.top
        })
        .exec()
    },
    getBonusTips: function () {
      let p = new Promise((resolve, reject) => {
        var requestData = {
          MallID: getApp().globalData.mallId,
          Source: 3, //表示积分明细页
        }
        let _this = this
        common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetUserExpiredBonus', requestData, {
          successCallback: function (res) {
            if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
              _this.setData({
                expiredBounsTips: res.d.ExpiredBounsTips,
                expiredBounsTipsUrl: res.d.ExpiredBounsTipsUrl,
              })
            }
            resolve(res)
          },
          errorCallback: function (res) {
            reject(res)
          },
        })
      })
      return p
    },
    getGiftConfig: function () {
      let p = new Promise((resolve, reject) => {
        var requestData = { Mallid: getApp().globalData.mallId }
        let _this = this
        common.invokeAPI(getApp().globalData.domain + 'api/custom/XTD/GetGiftConfig', requestData, {
          successCallback: function (res) {
            if (res != null && res != '' && res.d != null && res.d != '') {
              let result = res.d
              if (result.IconList.length > 0) {
                let list = result.IconList
                for (let i = 0; i < list.length; i++) {
                  list[i].Photo = common.formatImgUrl(list[i].Photo, 300, 300, 1, 100, '_raw')
                }
                let len = list.length
                let n = 4
                let lineNum = len % 4 === 0 ? len / 4 : Math.floor(len / 4 + 1)
                let newArray = []
                for (let i = 0; i < lineNum; i++) {
                  let temp = list.slice(i * n, i * n + n)
                  newArray.push(temp)
                }
                // console.log(JSON.stringify(newArray));
                _this.setData({
                  categoryList: newArray,
                })
              }
              if (result.FocusPhotoList.length > 0) {
                let list = result.FocusPhotoList
                for (let i = 0; i < list.length; i++) {
                  list[i].Photo = common.formatImgUrl(list[i].Photo, 354 * 2, 110 * 2, 4)
                }
                _this.setData({
                  focusPhotoList: list,
                })
              }
              resolve(res)
            }
          },
          errorCallback: function (res) {
            reject(res)
          },
        })
      })
      return p
    },
    handleScrollIcon: function (e) {
      let l = this.data.categoryList.length - 1
      let c = e.detail.current
      let p = (32 / l) * c + 'rpx'
      this.setData({
        categoryLineMove: p,
      })
    },
    /**
     * 加载更多
     */
    loadMore: function () {
      this.getData(false)
    },
    scrollTopEvent(e) {
      let { scrollTop } = e.detail
      if (scrollTop > this.data.top - this.data.navigationBarHeight) {
        let backgroundValue = common.hexToRgba('#ffffff', 2.4)
        this.setData({
          backgroundValue,
        })
        this.setData({
          isFixed: true,
          isScrollTop: true,
        })
      } else {
        let opacity = (scrollTop / 44) * 0.6
        let backgroundValue = common.hexToRgba('#ffffff', opacity)
        this.setData({
          backgroundValue,
        })
        this.setData({
          isFixed: false,
        })
      }
      if (scrollTop < 60) {
        let backgroundValue = common.hexToRgba('#ffffff', 0)
        this.setData({
          backgroundValue,
        })
      }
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
        cids: _this.data.filtrateSelected,
        bs: _this.data.bonusSort, //积分
        st: _this.data.st, //最新最热
        ce: _this.data.canexchange, //可兑换
        NotSellOut: _this.data.NotSellOut, //不看售罄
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
                _this.data.dataNone = 'display'
              } else {
                _this.data.loadText = '以上为全部'
              }
              _this.data.over = true
            } else {
              // let iseven = false
              // if(result.length%2 === 0){
              //   even = true;
              // }
              for (let i = 0; i < result.length; i++) {
                let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
                if (result[i].iht) {
                  imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
                }
                if (result[i].sc <= 0 && _this.data.canexchange == 1) {
                  continue
                }
                var IsBegin = false
                var IsEnd = false
                var NowDate = new Date()
                var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
                var OfflineData = Date.parse(result[i].OfflineTime.replace(/\-/g, '/'))
                var ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
                  ? result[i].ExchangeStartTime
                  : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
                var ExchangeEndTime = common.isNullOrEmpty(result[i].ExchangeEndTime)
                  ? result[i].ExchangeEndTime
                  : Date.parse(result[i].ExchangeEndTime.replace(/\-/g, '/'))
                if (OnlineData > NowDate || ExchangeStartData > NowDate) {
                  IsBegin = true
                }
                if (ExchangeEndTime <= NowDate) {
                  IsEnd = true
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
                  IsEnd,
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
            if (_this.data.isScrollTop && first) {
              _this.setData({
                scrollTop: _this.data.top - _this.data.navigationBarHeight,
              })
            }
            // console.log(_this.data.items)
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
        1,
      )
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
                let pageUrl = this.pageUrl
                common.goAuthPage(pageUrl)
                //common.goAuthPage()
              }
            }
          },
        },
        1,
      )
    },
    goAuthPage: function () {
      let pageUrl = this.pageUrl
      common.goAuthPage(pageUrl)
    },
    /**
     * 切换顶部选项卡
     */
    selectedNavMenu: function (e) {
      var type = e.currentTarget.dataset.type
      var self = this
      let navBarData = this.data.navBarData

      navBarData.forEach(function (item, index) {
        // if (item.type == type) {
        //   item.selected = !item.selected
        // } else {
        // item.selected = false
        // if (item.type == 'integral') {
        //   item.switchIcon = 'normal'
        // }
        // if (item.type == 'new') {
        //   if (item.subMenu) {
        //     item.subMenu.forEach((i, j) => {
        //       if (j == 0) {
        //         i.selected = true;
        //         item.title = i.Name;
        //       } else {
        //         i.selected = false;
        //       }
        //     })
        //   }
        // }
        // }
      })
      this.setData({
        navBarData,
      })
    },
    /*积分排序 */
    getPointData: function () {
      let self = this
      let navBar_cate = this.data.navBarData.find(item => item.type == 'new')
      let navBar_integral = this.data.navBarData.find(item => item.type == 'integral')
      // if (navBar_cate.selected && navBar_integral.selected) {
      //   //判断“cate”是否选中，如果选中，去除选中的状态以及弹框
      //   navBar_cate.selected = false
      //   this.setData({
      //     hiddenSortBox: true,
      //     hiddenMask: true,
      //     navBarData: this.data.navBarData,
      //   })
      // } else {
      let bonusSort = ''
      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'new') {
          item.selected = false
          if (item.subMenu) {
            item.subMenu.forEach((i, j) => {
              if (j == 0) {
                i.selected = false
                item.title = i.Name
              } else {
                i.selected = false
              }
            })
          }
        }
        if (item.type == 'integral') {
          var order_selected = ''
          if (item.switchIcon == 'normal') {
            item.selected = true
            item.switchIcon = 'up'
            order_selected = '积分由高到低'
            bonusSort = 0
          } else if (item.switchIcon == 'up') {
            item.selected = true
            item.switchIcon = 'down'
            order_selected = '积分由低到高'
            bonusSort = 1
          } else if (item.switchIcon == 'down') {
            item.selected = false
            item.switchIcon = 'normal'
            order_selected = '积分由高到低'
            bonusSort = ''
          }
          common.saAddEventArg(`${JSON.stringify({ eventKey: 38, eventData: { order_selected: order_selected } })}`)
        } //else {
        // item.selected = false
        // item.switchIcon = 'normal';
        //}
      })
      let data = this.data.navBarData
      //let cname = 's-san'
      //let bonusSort = '0'
      //if (this.data.Cname == 's-san') {
      //  cname = 'd-san'
      //  bonusSort = '1'
      //}
      // this.setData({
      //   st: '',//最新最热
      //   NotSellOut: ''//不看售罄
      // })
      //this.resetInitdata()
      this.setData({
        st: '', //最新最热
        //Cname: cname,
        bonusSort: bonusSort,
        navBarData: data,
        hiddenSortBox: true,
        hiddenMask: true,
      })
      this.getData(true)
      // }
    },
    /**
     * 获取分类数据
     */
    getCateData: function (event) {
      // if (this.data.cateData.length > 0) {
      //   let navBarItem = this.data.navBarData.find((item) => item.type == "cate")
      //   if (navBarItem.selected) { //判断“cate”的select的状态如果是选中的则变成不选中的
      //     navBarItem.selected = false;
      //     let data = this.data.navBarData;
      //     this.setData({
      //       hiddenSortBox: true,
      //       hiddenMask: true,
      //       navBarData: data
      //     })
      //   } else //如果不是选中的则变成选中的
      //   {
      //     navBarItem.selected = true;
      //     let data = this.data.navBarData;
      //     this.setData({
      //       hiddenSortBox: false,
      //       hiddenMask: false,
      //       navBarData: data
      //     })
      //   }
      // }
    },
    //不看售罄
    handleNoSellOut: function () {
      if (!this.data.isLogin) {
        common.goAuthPage(this.pageUrl)
        return
      }
      let navBarData = this.data.navBarData
      let NotSellOut = ''
      navBarData.forEach(function (item, index) {
        if (item.type == 'sellout') {
          if (item.selected) {
            item.selected = false
            NotSellOut = ''
          } else {
            item.selected = true
            NotSellOut = 1
          }
        }
      })
      this.setData({
        navBarData,
      })
      // this.resetInitdata()
      this.setData({
        hiddenSortBox: true, //是否隐藏默认选项弹框
        hiddenMask: true, //是否隐藏遮罩层
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        items: [], //；列表数据
        Cname: '', //d-san:升序
        // bonusSort: '0', // 积分排序 0:asc,1:desc
        // st: '',
        // canexchange: 0,
        NotSellOut,
      })
      this.getData(true)
    },
    //获取可兑换
    getCanExchangeData: function () {
      if (!this.data.isLogin) {
        common.goAuthPage(this.pageUrl)
        return
      }
      let navBarData = this.data.navBarData
      let canexchange = ''
      navBarData.forEach(function (item, index) {
        if (item.type == 'canexchange') {
          if (item.selected) {
            item.selected = false
            canexchange = 0
          } else {
            item.selected = true
            canexchange = 1
          }
        }
      })
      this.setData({
        navBarData,
      })
      // this.resetInitdata()
      this.setData({
        hiddenSortBox: true, //是否隐藏默认选项弹框
        hiddenMask: true, //是否隐藏遮罩层
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        items: [], //；列表数据
        Cname: '', //d-san:升序
        // bonusSort: '0', // 积分排序 0:asc,1:desc
        // st: '',
        // NotSellOut: '',
        canexchange,
      })
      this.getData(true)
    },
    // 获取最新
    getNewData: function () {
      let b = this.data.hiddenSortBox
      let m = this.data.hiddenMask
      this.setData({
        hiddenSortBox: !b,
        hiddenMask: !m,
      })
      // let st = this.data.st == 1 ? 2 : 1
      // let stName = this.data.st == 1 ? '最热' : '最新'
      // console.log(st)
      // common.saAddEventArg(`${JSON.stringify({ eventKey: 33, eventData: { order_selected: stName } })}`)
      // let defaultNavData = this.data.defaultNavData
      // defaultNavData[0].title = stName
      // this.resetInitdata()
      // this.setData({
      //   st: st,
      //   defaultNavData: defaultNavData,
      // })

      // this.getData(true)
    },
    handleSubMenu: function (e) {
      let id = e.currentTarget.dataset.index
      let st = e.currentTarget.dataset.st == 0 ? '' : e.currentTarget.dataset.st
      let name = e.currentTarget.dataset.name
      let navBarData = this.data.navBarData
      // let navBa_sort = navBarData.find((item) => item.type == "sort");
      // let navBarsortSelect = navBa_sort.selected;
      navBarData.forEach(function (item, index) {
        if (item.type == 'new') {
          item.title = name
          item.selected = true
          item.subMenu.forEach((i, j) => {
            if (i.id == id) {
              i.selected = true
            } else {
              i.selected = false
            }
          })
        }
        if (item.type == 'integral') {
          item.selected = false
          item.switchIcon = 'normal'
        }
      })
      this.setData({
        navBarData,
        st,
        // canexchange: 0,
        // NotSellOut: "",
        bonusSort: '',
        hiddenSortBox: true,
        hiddenMask: true,
      })
      this.getData(true)
    },
    // 点击选项卡后初始化数据
    resetInitdata: function () {
      this.setData({
        hiddenSortBox: true, //是否隐藏默认选项弹框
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
    //筛选选中了某个类型
    selectedSortMenu: function (e) {
      // let navBarData = this.data.navBarData;
      // navBarData.forEach(function (item, index) {
      //   if (item.type == 'new') {
      //     item.selected = true;
      //     item.title = "默认";
      //     item.subMenu.forEach((i, j) => {
      //       if (i.id == 0) {
      //         i.selected = true;
      //       } else {
      //         i.selected = false;
      //       }
      //     })
      //   } else if (item.type == 'integral') {
      //     item.switchIcon = "normal";
      //     item.selected = false;
      //   } else {
      //     item.selected = false;
      //   }
      // })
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
              selectdata = [sortData]
            }
          }
        } else {
          cateData[i].selected = false
        }
      }
      this.setData({
        // navBarData,
        cateData: cateData,
        filtrateSelected: selectdata,
      })
      this.filtrateSure()
    },
    filtrateSure: function () {
      this.setData({
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        dataNone: 'none',
        items: [], //；列表数据
        Cname: '', //d-san:升序
        // bonusSort: '', // 积分排序 0:asc,1:desc
        categoryID: 0, // 初始业态
        //cateData: [], // 分类数据
        // canexchange: 0,
        // hiddenSortBox: true, //是否隐藏默认选项弹框
        // hiddenMask: true, //是否隐藏遮罩层
      })
      this.setData({
        categoryID: this.data.filtrateSelected,
        //navBarData:this.data.defaultNavData,
      })
      var category_selected = ''
      var filtrateSelected = this.data.filtrateSelected
      try {
        if (this.data.filtrateSelected) {
          var selectCate = this.data.cateData.filter(function (item) {
            return filtrateSelected.indexOf(item.Code) > -1
          })
          var selectCateArr = selectCate.map(function (item) {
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
    maskclicked: function () {
      this.setData({
        hiddenSortBox: true,
        hiddenMask: true,
      })
    },
    /**
     * 点击遮罩层时,重置显示状态
     */
    resetBoxStatus: function () {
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
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      //顶部切换数据
      //初始数据为空

      this.setData({
        isLogin: common.isLogin(),
        //isShowRain: common.isLogin()
      })

      if (this.data.isLogin) {
        this.getMallCard()
      }
      this.setData({
        navBarData: this.data.defaultNavData,
      })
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
    // getrecommend: function () {
    //   var self = this
    //   common.invokeAPI(
    //     self.domain + 'api/content/Recommend/GetRecommend',
    //     {
    //       MallID: getApp().globalData.mallId,
    //       ModuleID: 8,
    //       RefID: '',
    //       SubModuleID: 81,
    //     },
    //     {
    //       successCallback: function (res) {
    //         if (res != null && res.d != null) {
    //           var imgUrl = common.formatImgUrl(res.d.Photo)
    //           res.d.Photo = imgUrl
    //           if (!common.isNullOrEmpty(res.d.ResUrl)) {
    //             // var dataHref = res.d.ResUrl.replace("{PPRID}", pprId);
    //             // res.d.ResUrl = dataHref;
    //           } else {
    //             res.d.ResUrl = ''
    //           }
    //           self.setData({
    //             recommendData: res.d,
    //             showrecomment: true,
    //           })
    //         }
    //       },
    //     }
    //   )
    // },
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
          errorCallback: function (res) { },
        },
        1,
      )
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
      let shareUrl = this.shareUrl
      return {
        title: '积分换礼',
        path: shareUrl,
        // imageUrl: 'https://i1.mallcoo.cn/sp_mall/6452nd43-1435-4277-a5ff-e7d966d5444b_300x1_3_0_0.png',
      }
    },
  }),
)
