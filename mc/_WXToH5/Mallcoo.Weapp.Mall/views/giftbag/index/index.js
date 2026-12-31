// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
var $mid = getApp().globalData.mallId

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    backgroundValue: 'rgba(255, 255, 255, 0)',
    APIDomain: getApp().globalData.domain + 'api/giftbag/', //api域名
    WebDomain: getApp().globalData.domain + 'a/giftbag/', //web域名
    OrderListUrl: getApp().globalData.domain + 'a/giftbag/' + getApp().globalData.mallId + '/giftbag/order', //我的订单地址
    couponData: "",
    Packages: [],
    isPayShow: false,
    isPayClick: true,
    confirmTitle: "",
    isShowConfirm: false,
    isShowVipConfirm: false,
    isPopSessionShow: false,
    packageId: "",
    session: "",
    toView:"",
    isShowNoPurchaseChance: false, // 是否显示无购买机会弹窗
    isShowPhoneModal: false, // 是否显示电话弹窗
    starttime:'', //点击触发时间
    endtime:'',   //触发结束时间
    strword:'',   //底部按钮显示
    filnum:'', //选中条个数
    beginShare: false, //分享弹框
    postData:{}, //海报数据
    showtip1:true,
    showtip2:true,
    subscribeMessageConfig: [
      {
        msgkey: 1500,
        template: null,
      },
    ],
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: options.id
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
    this.popSession = this.selectComponent("#popSession");
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.setData({
      isPayShow: false,
      islogin:common.isLogin()?true:false,
    })
    console.log('islogin',this.data.islogin)
    this.getCouponPackage();

    //未登录则还是老逻辑。
    //已登录：如果已经打开新人专享开关，则根据IsNewUserCanBuy判断是否满足购买条件.不管有没有售罄，按钮都显示新人专享。满足购买条件则高亮，不满足则灰掉。

    
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {
    wx.stopPullDownRefresh()
    this.getCouponPackage();
  },
  
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    
    if (this.data.beginShare) {
      this.setData({
        beginShare: false,
      })
    }
    let couponData = this.data.couponData
    let miniurl = `${getApp().globalData.domain}a/giftbag/${getApp().globalData.mallId}/giftbag/index?id=${this.data.id}`
    let shareUrl = common.getShareUrl(miniurl);
    return {
      title: couponData.Name,
      path: shareUrl,
      imageUrl: common.formatImgUrl(couponData.PhotoRaw, 380, 305, 2, 80, 'jpg'),
    }
  },

  chooseSession: function (e) {
    this.setData({
      isPopSessionShow: true
    })
    let id = this.data.id; //礼包id
    let packageId = e.currentTarget.dataset.pid; //套餐ID
    let ruleId = e.currentTarget.dataset.id; //券规则ID
    let groupIndex = e.currentTarget.dataset.groupindex; //套餐索引
    let couponIndex = e.currentTarget.dataset.index; //券索引
    let sessionItem = this.data.Packages[groupIndex].PutInCoupons[couponIndex].sessionItem
    let dateIndex = sessionItem ? e.currentTarget.dataset.dateindex : '0'; //日期索引
    let sessionIndex = sessionItem ? e.currentTarget.dataset.sessionindex :'-1'; //场次索引
    let o = {
      id,
      packageId,
      ruleId,
      groupIndex,
      couponIndex,
      dateIndex,
      sessionIndex
    }
    this.popSession.getCouponSessionList(o);
  },
  
  //点击触发时间
  mytouchstart(e) {  //记录触屏开始时间
    this.setData({starttime:e.timeStamp })
  },

  //点击结束时间
  mytouchend(e) {  //记录触屏结束时间
    this.setData({endtime: e.timeStamp })
  }, 

  //长按出券详情
  popdetail(e) {  
    console.log('长按');  
    let groupIndex = e.currentTarget.dataset.groupindex //券种类父数组索引
    let index = e.currentTarget.dataset.index //子数组的当前券索引
    let quanbar=this.data.Packages[groupIndex].PutInCoupons[index]
    let quanzj=this.selectComponent("#quan")
    quanzj.GetRuleTemplate(quanbar.ID)
  },

  //点击事件
  checkevent(e) {
    let tiff = this.data.endtime - this.data.starttime
    console.log('tiff',tiff)
    if ( tiff< 500){
      //单击事件内容
      this.checkedBox(e)
    }
  },

  /**
   * 获取礼包数据
   */
  getCouponPackage: function () {
    let _this = this;
    let postData = {
      ID: _this.options.id,
      Mallid: getApp().globalData.mallId,
    };
    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/GetCouponPackage', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          resData.PhotoRaw = resData.Photo
          resData.Photo = common.formatImgUrl(resData.Photo,750, 418, 0 ,80, 'jpg');

          let checkDiaplay = [];
          resData.Packages.forEach(item => {
            item.maxDisplay = 3;
            item.hiddenDisplayBtn = item.PutInCoupons.length > 3 ? false : true;
          })

          _this.filterSelect(resData.Packages)

          let miniurl = `${getApp().globalData.domain}a/giftbag/${getApp().globalData.mallId}/giftbag/index?id=${_this.data.id}`
          _this.setData({
            couponData: resData,
            Packages: resData.Packages,
            checkDiaplay,
            posterdata: {
              titType: 9,
              Bonus: resData.Hasunitprice?0:resData.Bonus,
              SkuPrice: resData.Hasunitprice?0:resData.Price,
              Name: resData.Name,
              goodsImg: common.formatImgUrl(resData.Photo, 750, 750, 4, 80, 'jpg'),
              miniQrcode: api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCodeV2?appId=' + getApp().globalData.appId + '&path=' + encodeURIComponent(miniurl) + "&mallId=" + getApp().globalData.mallId, //分享链接地址
              bImg: 'https://i1.mallcoo.cn/sp_mall/7f5af728-3c57-4364-ad02-3175ef4d46c9.png',
            }
          })
          console.log('goodsImg',_this.data.posterdata.goodsImg)
          
          if (resData.IsSupportShare) {
            wx.showShareMenu();
          } else {
            wx.hideShareMenu();
          }
          if (resData.Hasunitprice) {
            _this.calculateUnitPrice()
          } 
          //底部按钮显示
          _this.showstr(resData)
        }
      },
      errorCallback: function (res) {
        if (res.m == 0) {
          _this.setData({
            confirmTitle: res.e ? res.e : res.errMsg,
            isShowConfirm: true
          })
        }
      },
    })
  },

  //筛选总共选中条数
  filterSelect(data){
    let arr=[]
    let filterList = data.filter((item)=>{
      let b = item.PutInCoupons.filter((x) => {
        return x.IsSelected === true
      })
      return arr.push(...b)
    })
    let filnum= arr.length
    this.setData({
      filnum
    })
  },

  //底部按钮内容显示
  showstr(resData){
    let strword=''
    let p = ''
    let b = ''
    if(this.data.filnum==0){
      strword = ''
      return
    }

    if(resData.IsMixedPay){
      //打开优惠开关则显示计算后的价格,否则显示礼包的总价与积分
      p = resData.Hasunitprice ? resData.calculatePrice : resData.Price
      b = resData.Hasunitprice ? resData.calculateBonus :resData.Bonus
      strword = (p!=0) ? (`${p}元+${b}积分`) : (`${b}积分`)
    }else{
      //关闭混合支付 
      //关闭优惠价格开关则只显示当前礼包价格，否则显示当前所有选中礼包总价格
      p = resData.Hasunitprice ? resData.calculatePrice : resData.Price
      strword = `${p}元`
    }
    this.setData({
      strword
    })
  },

  /**
   * 计算自定义价格券总价
   */
  calculateUnitPrice: function () {
    const list = this.data.Packages
    let price = 0
    let bonus = 0
    if (list && list.length > 0) {
      list.forEach(item => {
        if (item.NumType === 1 || item.NumType === 2) {
          item.PutInCoupons.forEach(item => {
            if (item.IsSelected) {
              price = ((price * 100) + (item.Price * 100 * item.CountPerTimes)) / 100
              bonus = bonus + item.Bonus * item.CountPerTimes
            }
          })
        } else if (item.NumType === 3) {
          item.PutInCoupons.forEach(item => {
            // CouponStatus 1未领完 2已领完
            if (item.CouponStatus !== 2) {
              price = ((price * 100) + (item.Price * 100 * item.CountPerTimes)) / 100
              bonus = bonus +item.Bonus * item.CountPerTimes
            }
          })
        }
      })
      price = price.toFixed(2)
      this.setData({
        ['couponData.calculatePrice']: price,
        ['couponData.calculateBonus']: bonus
      })
    }
  },

  //CouponStatus 1：未领完 2：已领完
  //NumType 券选择种类（默认全部选择）1：单选券 2：多选券 3：全选券
  //选择券
  checkedBox(e) {
    let CouponStatus = e.currentTarget.dataset.status //券种类状态
    let IsSelected = e.currentTarget.dataset.isselected //当前券是否选中
    let groupIndex = e.currentTarget.dataset.groupindex //券种类父数组索引
    let index = e.currentTarget.dataset.index //子数组的当前券索引
    let num = e.currentTarget.dataset.num //可最大显示个数
    let pid = e.currentTarget.dataset.pid //是否点击选择场次
    let Packages = this.data.Packages
    
    if (Packages[groupIndex].NumType == 1) {
      //单选

      //如果已领完或已选中
      if (CouponStatus == 2 || IsSelected) {
        return
      }

      //点击单选
      Packages.map((item, x) => {
        item.PutInCoupons.map((sitem, y) => {
          if (x == groupIndex) {
            sitem.IsSelected = false
          }

          if (x == groupIndex && y == index) {
            if (pid) {
              this.chooseSession(e)
            }
            sitem.IsSelected = true
          }
        })
      })
    } else if (Packages[groupIndex].NumType == 2) {
      //多选

      if (CouponStatus == 2) {
        return
      }
      //筛选选中条数
      let filterList = Packages[groupIndex].PutInCoupons.filter((x) => {
        return x.IsSelected === true
      })

      //点击多选
      Packages.map((item, x) => {
        item.PutInCoupons.map((sitem, y) => {
          if (x == groupIndex && y == index) {
            //如果选中的条数小于最多可选中的个数时 || 选中条数等于可选个数同时勾选掉已勾选的条时
            if (filterList.length < num || (filterList.length == num && sitem.IsSelected)) {
              //当前选中且选择的是选择场次时 排除这种情况
              if(!(sitem.IsSelected && pid)){
                sitem.IsSelected = !sitem.IsSelected}
            } else {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: `最多选择${num}种`,
              })
              return
            }
            
            //当前未选中且点击选择场次时才出选择场次弹框
            if (pid) {
              this.chooseSession(e)
            }
          }
        })
      })
    } else {
      //全选
      if (CouponStatus == 2) {
        return
      }
      if (pid) {
        this.chooseSession(e)
      } else {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: `默认全选`,
        })
      }
    }
    this.filterSelect(Packages)
    this.setData({
      Packages
    })

    //展示券详情弹框
    let quanbar = Packages[groupIndex].PutInCoupons[index]
    if (quanbar){
      let quanList = {
          ID: quanbar.ID,
          showCustomText: true,
      }
      this.setData({
        customQuanData: {
          quanList
        }
      })
    }
    
    //如果开启了优惠按钮，则重新计算价格
    if (this.data.couponData.Hasunitprice) {
      this.calculateUnitPrice()
    }

    //底部按钮显示
    this.showstr(this.data.couponData)
    
  },

  //去支付
  async gotoPay(e) {
    let _this = this;
    if(this.data.filnum==0){
      //新人专享未选择券时点击提示
      common.showToast("请先选择优惠券")
      return
    }

    _this.setData({
      isPayClick: false,
    })
    let BuyPackages = [];
    let Packages = this.data.Packages;
    Packages.forEach(item => {
      let o = {
        Num: 1
      };
      let CouponIDs = [];
      let SessionIDs = [];
      o.PackageID = item.PackageID;
      item.PutInCoupons.forEach(item2 => {
        if (item2.IsSelected) {
          CouponIDs.push(item2.ID);
          if (item2.VoucherType == 7) {
            if (item2.sessionItem) {
              SessionIDs.push(item2.sessionItem.session.SessionID);
            }
          }

        }
      })
      o.CouponIDs = CouponIDs;
      o.SessionIDs = SessionIDs
      BuyPackages.push(o);
    });

    let Price =''
    let Bonus =''
    let postData = {
      ID: _this.options.id,
      Mallid: getApp().globalData.mallId,
      BuyPackages,
      Price,
      Bonus,
      CallbackUrl: this.data.WebDomain + getApp().globalData.mallId + "/giftbag/payresult?id=",
    };

    // 自定义计价时传入Price金额字段验证
    if (this.data.couponData.Hasunitprice) {
      postData.Price = this.data.couponData.calculatePrice
    }else{
      postData.Price = this.data.couponData.Price
    }

    if (this.data.couponData.Hasunitprice && this.data.couponData.IsMixedPay) {
      postData.Bonus = this.data.couponData.calculateBonus
    }else{
      postData.Bonus = this.data.couponData.Bonus
    }

    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/BuyCouponPackage', postData, {
      successCallback: async(res) => {
        if (res.d) {
          let price = e.currentTarget.dataset.price;
          // 用户购买礼包支付成功且发券成功后请求订阅消息
          const applyId = await _this.requestSubscribeMessageByMsgkey(1500)
          if (price > 0) {
            _this.setData({
              isPayShow: true,
              isPayClick: true,
            })
            _this.popPay.accquireOrderInfo(res.d.PayOrderID);
          } else {
            let url = _this.data.WebDomain + getApp().globalData.mallId + "/giftbag/payresult?pid=" + _this.options.id + "&id=" + res.d.OrderID
            common.goRoutePage(url);
          }
        }
      },
      errorCallback: (res) => {
        if (res.m == 0) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
        if (res.m == 110) {
          this.setData({
            isShowNoPurchaseChance: true,
            noPurchaseChanceNotice: res.e,
            mallPhone: res.et && res.et[0]?.V
          })
        }
        if(res.et){
          let et = res.et;
          let s = "";
          et.forEach((item,index)=>{
            s += item.K=='PackageID'?item.V:"";
          })
          console.log(s+"========跳转id========");
          this.setData({
            toView:'id'+s
          })
        }
        _this.setData({
          isPayClick: true
        })
        if (res.m == 321) {
          _this.setData({
            isShowVipConfirm: true
          })
        }
      },
    })
  },

  // 打电话
  takePhone: function () {
    wx.makePhoneCall({
      phoneNumber: this.data.mallPhone + ""
    })
  },

  //展开更多
  clickMore(e) {
    let groupIndex = e.currentTarget.dataset.groupindex;
    let key1 = `Packages[${groupIndex}].maxDisplay`;
    let key2 = `Packages[${groupIndex}].hiddenDisplayBtn`
    this.setData({
      [key1]: "",
      [key2]: true
    })
  },

  //取消支付
  closepay() {
    this.setData({
      isPayShow: false
    })
    common.goRoutePage(getApp().globalData.domain + 'a/giftbag/' + getApp().globalData.mallId + '/giftbag/order');
  },

  //关闭选择场次弹框
  closeChooseSession: function () {
    this.setData({
      isPopSessionShow: false
    })
  },

  //选择场次
  checkSession: function (event) {
    let e = event.detail;
    let groupIndex = e.groupIndex;
    let couponIndex = e.couponIndex;
    let k = `Packages[${groupIndex}].PutInCoupons[${couponIndex}].sessionItem`;
    
    this.setData({
      [k]: e
    })
  },

  gotoVipCardPage: function () {
    let redirect = this.data.WebDomain + getApp().globalData.mallId + "/giftbag/index?id=" + this.options.id;
    let obcUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=2000&_ops_data=" + this.options.id + "&redirectUrl=" + encodeURIComponent(redirect);
    common.goRoutePage(obcUrl);
  },

  goBackPrevPage: function () {
    let pages = getCurrentPages();
    wx.navigateBack({ //返回
      delta: 1
    })
  },

  //关闭提示框
  closeremind2(){
    this.setData({
      showtip2:false,
    })
  },

  closeremind1(){
    this.setData({
      showtip1:false,
    })
  },

  //分享弹框
  sharepop(){
    // this.getUserAndMallCard()
    if(!common.isLogin()){
      common.goAuthPage(this.pageUrl);
      return
    }
    this.setData({
      beginShare: true,
    })
  },
  //关闭分享弹框
  closepal() {
    this.setData({
      beginShare: false
    });
  },
}))