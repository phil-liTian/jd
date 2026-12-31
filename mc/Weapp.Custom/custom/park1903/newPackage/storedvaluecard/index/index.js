const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const QRCode = require('./utils/weapp-qrcode-img.js')
import rpx2px from './utils/rpx2px.js'
const qrcodeWidth = rpx2px(368).toFixed(0)
const app = getApp()


Page(
  master.build({
    data: {
      isshowsend: false,
      isshowuse: false,
      storedlist: [], //列表数据
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      dataNone: "none",
      loadText: "",
      coupondata: {}, //券码信息
      isdisabled: true,
      membernum: '', //输入的会员卡号
      couponid: '',//当前couponid
    },
    onLoad: function () {
      this.getstoredlist()
    },

    //获取列表数据
    getstoredlist: function (first) {
      let _this = this;
      let over = this.data.over;
      let loadText = this.data.loadText;
      if (_this.data.loading) { //加载中
        return;
      }
      if (first) //如果重新加载则初始化pageIndex=1；items=[]
      {
        _this.setData({
          pageIndex: 1,
          storedlist: [],
          over: false,
          dataNone: "none"
        })
      }
      if (_this.data.over) { //加载完成
        return;
      }
      var postData = {
        MallID: getApp().globalData.mallId,
      };
      wx.showLoading({
        title: '加载中',
        mask: true
      })
      common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/GetElectronicCouponses', postData, {
        successCallback: function (res) {
          wx.hideLoading();
          var storedlist = res.d;
          
          if (storedlist != null && storedlist.length > 0) { //没有数据的时候
            if (storedlist.length < _this.data.pageSize) {
              over = true
              loadText = '以上为全部'
            } else {
              loadText = '正在加载中...'
            }

            storedlist.map((item) => {
              
              item.EffectiveDate = item.EffectiveDate.replace(/\-/g, '.')
              item.ExpiryDate = item.ExpiryDate.replace(/\-/g, '.')
              item.IntBalanceAmount = parseInt(item.BalanceAmount)

              var usetime = item.ExpiryDate.replace(/\./g, '-')
              
              var d2 = new Date(); //取今天的日期  
              // var d1 = new Date(usetime);//失效时间 + 1 天；
              var expiryDay = new Date(new Date(new Date(usetime).toLocaleDateString()).getTime()+24*60*60*1000-1);

              if (d2 > expiryDay) { //当当前时间大于结束时间时表示已经过期
                //已过期
                item.isexpired = true
              } else {
                item.isexpired = false 
              }
            });
            _this.setData({
              pageIndex: _this.data.pageIndex + 1,
              over: _this.data.over,
              loadText: _this.data.loadText,
              loading: false,
              storedlist: storedlist,
              dataNone: _this.data.dataNone
            })
          } else {
            _this.setData({
              over: true,
              loadText: '',
              dataNone: _this.data.pageIndex == 1 ? "dis_block" : "dis_none",
            })
          }

        },
        errorCallback: function (res) {
          if (res.m == -1) {
            wx.hideLoading();
            _this.setData({
              loadText: "",
              dataNone: "dis_block"
            })
          }
        }
      }, 1);
    },

    //转赠
    gotosend(e) {
      var couponid = e.currentTarget.dataset.couponid
      this.setData({
        isshowsend: true,
        couponid: couponid
      })
    },
    //关闭转赠弹框
    closesendpop() {
      debugger;
      this.setData({
        isshowsend: false
      })
      // this.getstoredlist(true)
    },
    //监听卡号输入
    memberchange(e) {
      let val = e.detail.value
      if (val.length > 0) {
        this.setData({
          isdisabled: false
        })
      } else {
        this.setData({
          isdisabled: true
        })
      }
      this.setData({
        membernum: val
      })
    },
    //赠送
    sendclick(e) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CouponNo: self.data.couponid,
        // RecipientCardNo: self.data.membernum
        RecipientMobile:self.data.membernum
      };

      common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/ElectronicCouponseGive', postData, {
        successCallback: function (res) {
          if (res.m==1){

            self.setData({
              isshowsend: false,
            })
            common.showToast("转赠成功！");
            self.getstoredlist(true)

          }
        },
        errorCallback: function (res) {
          if (res.m == -1){
            common.showToast(res.e);
          } 
        }
      })
    },
    //使用
    gotouse(e) {
      var self = this
      var id = e.currentTarget.dataset.couponid
      //获取券二维码
      var postData = {
        MallID: getApp().globalData.mallId,
        CouponNo: id
      };

      common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/GetElectronicCouponseQRCode', postData, {
        successCallback: function (res) {
          let coupondata = res.d[0]
          coupondata.codenum = coupondata.SaleID
          //生成二维码
          coupondata.codeUrl = QRCode.drawImg(coupondata.SaleID, {
            typeNumber: 4,
            errorCorrectLevel: 'M',
            size: qrcodeWidth
          });
          self.setData({
            coupondata: coupondata
          })
        },
      })
      this.setData({
        isshowuse: true
      })
    },
    //关闭使用弹框
    closeusepop() {
      debugger;
      this.setData({
        isshowuse: false
      })
      this.getstoredlist(true)
    },
    //点击遮罩关闭弹框
    closepop() {
      debugger;

      if(this.data.isshowuse){
        this.setData({
          isshowsend: false,
          isshowuse: false
        })
        this.getstoredlist(true)
      }else{
        this.setData({
          isshowsend: false,
          isshowuse: false
        })
      }

    }
  })
)
