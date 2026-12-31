const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const CUtil = require("../utils/CUtil.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    cuponTypeList: [
      {
        name:'所有券',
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
    currentTypeItem:{
      name: '所有券',
      val: 0
    },
    checkTypeItem:{},
    showTypePicker: true,

    // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
    // index: 0,
    // currentType: ['所有券'],   
    // checkType: [],

    cuponbagListHis: [], //历史券

    //每页显示的数量
    pageSize: 10,
    //最小ID
    minID: 0,
    //是否有数据
    isData: false,
    //是否结束加载数据
    isOver: false,
    //券类型 0：代表全部
    type: 0,
    //已加载数据数量
    LoadDataCount: 0,
    //即将过期的券是否有数据
    isAboutToExpireCoupon: false,
    
    isScroll: false,
    isDataTemp: false,
    isShowX: false,
    isShow: false,
    isShowD: false,

    loading: false, //上拉加载更多的loading
    refreshLoading: false, //下拉刷新页面的loading
    windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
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
      mallId: getApp().globalData.mallId,
      scrollHeight: (getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44),
      href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
      isIphoneX: getApp().globalData.isIphoneX || false,
    });
    this.data.checkTypeItem = this.data.cuponTypeList[0];
    
    this.Controllers();
  },
  //阻止滚动的空函数
  preventTouchMove() { },
  changeData(){
    this.setData({
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      isScroll: false,
      isDataTemp: false,
      cuponbagListHis: [], //历史券
      //已加载数据数量
      LoadDataCount: 0,
      //从详情页返回，修改了记录
      isReturn: true
    })
  },
  onShow: function(){
    if(this.data.isReturn){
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
  _pullRefresh(){
    wx.stopPullDownRefresh();
    this.setData({
      cuponbagListHis: [], //历史券
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      //券类型 0：代表全部
      // type: 0,
      // //已加载数据数量
      // LoadDataCount: 0,
      // checkTypeItem: this.data.cuponTypeList[0],
      // currentTypeItem: {
      //   name: '所有券',
      //   val: 0
      // }
    });
    this.Controllers();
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
    postData.PageSize = index.pageSize;
    postData.PageType = 2;
    postData.PageIndex = 1;
    
    if (index.type > 0) {
      postData.CouponTypeList = [index.type];
    }
    postData.MallID = $mid;
    postData.SearchType = 4
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetHistoryCoupon", postData, {
      successCallback: function (res) {
        
        if (!(res.d && res.d.length)) {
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
          let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;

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
    postData.PageType = 2;
    postData.PageIndex = 1;
    postData.PageSize = index.pageSize;
    postData.CouponTypeList = [index.type];
    postData.SearchType = 4;
    postData.MallID = $mid;
    common.invokeAPI(CUtil.apiDomain + "/mycoupon/GetCouponByType", postData, {
      successCallback: function (res) {
        if (!(res.d && res.d.length)) {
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
          let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`;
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
          cuponbagListHis: index.cuponbagListHis.concat(list),
          isOver: (len < index.pageSize),
          minID: minid
        })
      }
    });
  },
  hidePick(e) {
    this.changetype(false);
  },
  changetypeT(e){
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
        isShowD : true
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
  loadMore(){
    this.GetHistoryCoupon();
  },
  //通过券类型查询的数据
  GetType: function (type) {
    let that = this, index = that.data;
    index.type = type;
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
      cuponbagListHis: []
    })
    if (index.type == 0) {
      that.GetHistoryCoupon();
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
  },
}))