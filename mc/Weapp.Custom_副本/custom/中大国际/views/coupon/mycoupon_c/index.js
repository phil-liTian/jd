const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const CUtil = require("../utils/CUtil.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    cuponTabsData:
      [
        {
          name: '代金券',
          state: 1
        },
        {
          name: '优惠券',
          state: 3
        }
      ],
    currentTab: '0',
    cuponTypeList: [
      {
        name: '所有券',
        val: 0
      }, {
        name: '代金券',
        val: 1
      }, {
        name: '折扣券',
        val: 2
      }, {
        name: '兑换券',
        val: 3
      }, {
        name: '优惠券',
        val: 4
      }, {
        name: '停车券',
        val: 5
      }, {
        name: '入场券',
        val: 7
      }
    ],
    currentTypeItem: {
      name: '所有券',
      val: 0
    },
    checkTypeItem: {},
    showTypePicker: true,

    // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
    // index: 0,
    // currentType: ['所有券'],   
    // checkType: [],

    cuponbagList: [], //可用券
    cuponbagListHis: [], //历史券
    zdCuponList: [], //中大国际券

    //每页显示的数量
    pageSize: 10,
    //中大国际页码
    pageIndex: 1,
    //最小ID
    minID: 0,
    //是否有数据
    isData: false,
    //是否结束加载数据
    isOver: false,
    //券类型 0：代表全部
    type: 0,
    //券状态 1：代表可用券 3：代表历史券
    UseState: 1,
    //已加载数据数量
    LoadDataCount: 0,
    //是否已调用过初始化方法
    isInit: false,
    //即将过期的券是否有数据
    isAboutToExpireCoupon: false,

    isScroll: false,
    isDataTemp: false,
    isShowX: false,
    isShow: false,
    isShowD: false,

    loading: false, //上拉加载更多的loading
    refreshLoading: false, //下拉刷新页面的loading
    windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
    showMCCoupon: true,//显示猫酷券；类别
    isHisSelect: false,//是否选中了历史券

    //埋点信息
    _st_data: {
      _cp: "wsk_coupon/",
      _signid: 0,
      _tit: ""
    }
  },

  initList: function () {
    this.setData({
      refreshLoading: true,
    })
    this._pullRefresh();
    setTimeout(() => {
      this.setData({
        //list: [],
        refreshLoading: false,
      })
    }, 1000)

  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallId: app.globalData.mallId,
      scrollHeight: (app.globalData.windowHeight - app.globalData.statusBarHeight - 44),
      href: `${CUtil.mDomain}/${app.globalData.mallId}/MyCoupon/Details?couponID=`,
      isIphoneX: app.globalData.isIphoneX || false,
    });
    this.data.isInit = true;
    this.data.checkTypeItem = this.data.cuponTypeList[0];

    this.Controllers();
  },
  //阻止滚动的空函数
  preventTouchMove() { },
  changeData() {
    this.setData({
      currentTab: '0',
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      isScroll: false,
      isDataTemp: false,
      cuponbagList: [], //可用券
      cuponbagListHis: [], //历史券
      zdCuponList: [], //中大券
      pageIndex: 1,
      //已加载数据数量
      LoadDataCount: 0,
      //从详情页返回，修改了记录
      isReturn: true
    })
  },
  onShow: function () {
    if (this.data.isReturn) {
      this.data.isReturn = false;
      this.Controllers();
    }
  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  // onPullDownRefresh: function () {
  //   this._pullRefresh();
  // },
  _pullRefresh() {
    wx.stopPullDownRefresh();
    this.setData({
      //currentTab: '0',
      cuponbagList: [], //代金券
      zdCuponList: [], //中大券
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      pageIndex: 1,
    });
    this.data.isInit = true;
    this.Controllers();
    //this.GetAboutToExpireCoupon();
  },
  //获取即将到期的券
  GetAboutToExpireCoupon() {
    let postData = {}, that = this, index = that.data;
    postData.MinID = index.minID;
    postData.PageSize = 999;
    postData.MallID = index.mallId;
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetAboutToExpireCoupon", postData, {
      successCallback: function (res) {
        if (res.d != null) {
          index.isDataTemp = true;
          let list = res.d;
          list.forEach((item) => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType);
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type);
            item.toExpire = true;
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;

            //商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)
            //券列表右侧描述
            let descObj = CUtil.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit
          })
          console.log(list);



          //加载数据
          that.setData({
            cuponbagList: list,
            isData: true,
          });
        }
        index.minID = 0;
        that.GetNotAboutToExpireCoupon();
      },
      errorCallback: function (res) {
        console.log(res);
      }
    });
  },
  //获取非即将到期的券
  GetNotAboutToExpireCoupon: function () {
    let that = this, index = that.data, $mid = index.mallId;
    //判断是否还需要继续加载数据
    if (index.isOver) {
      return;
    }
    index.isOver = true;
    let postData = {};
    postData.MinID = index.minID;
    postData.PageSize = index.pageSize;
    postData.MallID = $mid;
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetNotAboutToExpireCoupon", postData, {
      successCallback: function (res) {
        if (res.d == null) {
          let opt = {
            isOver: true,
          };
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
            opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt);
          return;
        }
        let len = res.d.length, list = res.d, minid = 0;
        //设置已加载数据的数量
        index.LoadDataCount += len;
        list.forEach(item => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType);
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type);
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;


          //商户logo处理
          item.LogoList = CUtil.GetLogo(item, defImg)
          //券列表右侧描述
          let descObj = CUtil.GetRightDesc(item)
          item.isSupportMulti = descObj.isSupportMulti
          item.isShowRight = descObj.isShowRight
          item.text = descObj.text
          item.unit = descObj.unit
          //取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid));
        });
        console.log('---------------------', index.cuponbagList.concat(list))
        //加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagList: index.cuponbagList.concat(list),
          isOver: (len < index.pageSize),
          minID: minid
        })
      }
    });
  },
  usCouponTap: function () {
    this.setData({
      isHisSelect: false,
      isOver: false,
      isData: false,
      isDataTemp: false,
      hasNoData: false,
      cuponbagList: [],
      cuponbagListHis: [],
      zdCuponList: [], //中大券
      pageIndex: 1,
      minID: 0,
      LoadDataCount: 0,
    })
    this.GetAboutToExpireCoupon();
  },
  hisCouponTap: function () {
    this.setData({
      isHisSelect: true,
      isOver: false,
      isData: false,
      isDataTemp: false,
      hasNoData: false,
      cuponbagList: [],
      cuponbagListHis: [],
      zdCuponList: [], //中大券
      pageIndex: 1,
      minID: 0,
      LoadDataCount: 0,
    })
    this.GetHistoryCoupon();
  },
  //获取历史券
  GetHistoryCoupon: function () {
    let that = this, index = that.data, $mid = index.mallId;
    //判断是否还需要继续加载数据
    if (index.isOver) {
      return;
    }
    index.isOver = true;
    var postData = {};
    postData.MinID = index.minID;
    postData.PageSize = index.pageSize;

    if (index.type > 0) {
      postData.CouponTypeList = [index.type];
    }
    postData.MallID = $mid;
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetHistoryCoupon", postData, {
      successCallback: function (res) {

        if (res.d == null) {
          let opt = {
            isOver: true,
          };
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
              opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt);
          return;
        }
        index.isData = true;
        let len = res.d.length, list = res.d, minid = 0;
        //设置已加载数据的数量
        index.LoadDataCount += len;
        list.forEach(item => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType);
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type);
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;

          //商户logo处理
          item.LogoList = CUtil.GetLogo(item, defImg)

          //取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid));
        });
        //加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagListHis: index.cuponbagListHis.concat(list),
          isOver: (len < index.pageSize),
          minID: minid
        })
      }
    });
  },
  //获取分类下的券
  GetCouponByType: function () {
    let that = this, index = that.data, $mid = index.mallId;
    //判断是否还需要继续加载数据
    if (index.isOver) {
      return;
    }
    index.isOver = true;
    var postData = {};
    postData.MinID = index.minID;
    postData.PageSize = index.pageSize;
    postData.CouponTypeList = [index.type];
    postData.SearchType = index.UseState;
    postData.MallID = $mid;
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetCouponByType", postData, {
      successCallback: function (res) {
        if (res.d == null) {
          let opt = {
            isOver: true,
          };
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
              opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt);
          return;
        }
        index.isData = true;
        let len = res.d.length, list = res.d, minid = 0;
        //设置已加载数据的数量
        index.LoadDataCount += len;
        list.forEach((item, list_i) => {
          list[list_i].icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType);
          list[list_i].TypeDesc = CUtil.GetCouponTypeName(item.Type);
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;
          //商户logo处理
          list[list_i].LogoList = CUtil.GetLogo(item, defImg)
          //券列表右侧描述
          let descObj = CUtil.GetRightDesc(item)
          list[list_i].isSupportMulti = descObj.isSupportMulti
          list[list_i].isShowRight = descObj.isShowRight
          list[list_i].text = descObj.text
          list[list_i].unit = descObj.unit

          //取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid));
        });

        //加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagList: ((index.UseState == 1) ? index.cuponbagList.concat(list) : []),
          cuponbagListHis: ((index.UseState == 3) ? index.cuponbagListHis.concat(list) : []),
          isOver: (len < index.pageSize),
          minID: minid
        })
      }
    });
  },
  getZDCoupon: function () {
    let that = this, data = that.data, $mid = data.mallId;
    //判断是否还需要继续加载数据
    if (data.isOver) {
      return;
    }
    //data.isOver = true;
    var postData = {};
    postData.PageSize = data.pageSize;
    postData.PageIndex = data.pageIndex;
    postData.MallID = $mid;
    common.invokeAPI(api.ApiRootUrl_Custom + `ZhongDaGuoJi/QueryCouponsList`, postData, {
      successCallback: function (res) {
        if (res.d == null) {
          let opt = {
            isOver: true,
          };
          if (data.LoadDataCount == 0) {
            opt.isData = data.isDataTemp,
              opt.hasNoData = !data.isDataTemp
          }
          that.setData(opt);
          return;
        }
        data.isData = true;
        let len = res.d.length, list = res.d;
        //设置已加载数据的数量
        data.LoadDataCount += len;
        data.pageIndex++;
        list.forEach(item => {
          //item.url = `${app.globalData.domain}a/coupon/${$mid}/mycoupon/exchange?couponType=${item.CouponType}&couponName=${item.CouponTypeName}&balance=${item.Balance}&validPeriod=${item.ValidDateTime}`;
          item.isShowDetail = false;
          // item.showTime = "即将于" + that.judgeDate(common.dateFormat(item.ValidDateTime, 'yyyy/MM/dd HH:mm:ss')) + common.dateFormat(item.ValidDateTime, 'HH:mm') + "过期";
          item.showTime = "即将于" + common.dateFormat(item.ValidDateTime, 'yyyy-MM-dd') + "过期";
        });
        //加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          zdCuponList: data.zdCuponList.concat(list),
          isOver: (len < data.pageSize),
        })
        console.log("zdCuponList2 = ", that.data.zdCuponList)
      },
      errorCallback: function (res) {
        console.log("res = ", res);
      }
    });
  },
  judgeDate: function (d) {
    let date = new Date(d + '+0800');
    let dateYear = date.getFullYear();
    let dateMonth = date.getMonth() + 1;
    let dateDay = date.getDate();
    let today = new Date();
    let todayYear = today.getFullYear();
    let todayMonth = today.getMonth() + 1;
    let todayDay = today.getDate();
    if (dateYear == todayYear && dateMonth == todayMonth) {
      if (dateDay == todayDay) {
        return "今天"
      } else if (dateDay == todayDay + 1) {
        return "明天"
      } else if (dateDay == todayDay + 2) {
        return "后天"
      } else {
        return dateYear + "-" + dateMonth + "-" + dateDay + " "
      }
    } else {
      return dateYear + "-" + dateMonth + "-" + dateDay + " "
    }
  },
  showDetail: function (e) {
    console.log(this.data.pageIndex)
    let index = e.currentTarget.dataset.index;
    let zdCuponList = this.data.zdCuponList;
    this.setData({
      [`zdCuponList[${index}].isShowDetail`]: !zdCuponList[index].isShowDetail
    })
  },
  hidePick(e) {
    this.changetype(false);
  },
  //tab切换
  checkedTypenav: function (e) {
    if (this.data.currentTab != e.currentTarget.dataset.index) {
      this.setData({
        currentTab: e.currentTarget.dataset.index
      })
      console.log(e.currentTarget.dataset.state)
      this.GetState(e.currentTarget.dataset.state)
    }
  },
  changetypeT(e) {
    this.changetype(true);
  },
  /**
   * 选择券类型
   */
  changetype(isShow) {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    const that = this;
    if (isShow) {
      that.setData({
        showTypePicker: false,
        isShowX: isShow,
        isShowD: false
      });
      setTimeout(function () {
        that.setData({
          isShow: isShow,
        })
      }, 100);
    } else {
      that.setData({
        isShowX: isShow,
        isShowD: true
      });
      setTimeout(function () {
        that.setData({
          showTypePicker: true,
          isShowD: false,
          isShow: isShow,
        })
      }, 250);
    }
  },

  /**
   * 滑动获取当前券
   */
  bindChange(e) {
    const val = e.detail.value;
    this.setData({
      //checkType: this.data.cuponTypes[val[0]],
      checkTypeItem: this.data.cuponTypeList[val[0]]
    })
  },

  /**
   * 取消
   */
  cancelfuc() {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    this.changetype(false);
  },

  /**
   * 确定
   */
  submitfuc() {
    if (this.data.isScroll) {
      return;
    }
    this.setData({
      showTypePicker: !this.data.showTypePicker,
      //currentType: this.data.checkType,
      currentTypeItem: this.data.checkTypeItem
    })
    this.GetType(this.data.currentTypeItem.val);
  },
  loadMore() {
    let that = this, index = that.data;
    if (index.currentTypeItem.name == '所有券' && index.currentTab == 0) {
      if (!index.isInit) {
        return;
      }
      if(that.data.isHisSelect){
        that.GetHistoryCoupon();
      }else{
        that.GetNotAboutToExpireCoupon();
      }
    }
    else if (index.currentTypeItem.name != '所有券' && index.currentTab == 0) {
      that.GetCouponByType();    
    } else if (index.currentTab == 1) {
      //that.GetHistoryCoupon();
      that.getZDCoupon();
    }
  },
  //通过券类型查询的数据
  GetType: function (type) {
    let that = this, index = that.data;
    index.type = type;
    that.Controllers();
  },
  //通过券状态查询数据
  GetState: function (state) {
    let that = this, index = that.data;
    index.UseState = state;
    that.Controllers();
  },
  //路由
  Controllers: function () {
    let that = this, index = that.data;
    index.minID = 0;
    index.LoadDataCount = 0;

    that.setData({
      isOver: false,
      isData: false,
      isDataTemp: false,
      hasNoData: false,
      cuponbagList: [],
      cuponbagListHis: [],
      zdCuponList: [], //中大券
      pageIndex: 1,
    })
    if (index.type == 0 && index.UseState == 1) {
      that.setData({
        showMCCoupon: true
      })
      if(that.data.isHisSelect){
        that.GetHistoryCoupon();
      }else{
        that.GetAboutToExpireCoupon();
      }
    } else if (index.type == 0 && index.UseState == 3) {
      that.setData({
        showMCCoupon: false
      })
      that.getZDCoupon();
    } else {
        that.GetCouponByType();
    }
  },
  start(e) {
    this.setData({
      isScroll: true
    })
  },
  end(e) {
    this.setData({
      isScroll: false
    })
  }
}))