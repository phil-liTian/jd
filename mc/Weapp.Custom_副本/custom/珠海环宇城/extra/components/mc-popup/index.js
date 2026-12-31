const common = require('../../../utils/common.js')
import {throttle} from '../../extraUtils/extraUtils'

Component({
  options: {
    multipleSlots: true,
  },
  externalClasses: ['container-class' ,'close-icon'],
  /**
   * 组件的属性列表
   */
  properties: {
    position: {
      type: String,
      value: 'center',
    },
    show: {
      type: Boolean,
      value: false,
      immediate: true,
      observer: function(newVal) {
        this.setData({
          show: newVal,
        })
      },
    },
    title: {
      type: String,
    },
    showCloseIcon: {
      type: Boolean,
    },
  },
  data: {
    localShow: false,
    animateLoading: false,
    codeJson: {
      barCodeUrl: '', //会员卡条形码
      qrCodeUrl: '', //会员卡二维码
      cardNo: '', //卡号
      cardTitle: '', //卡标题
      codeHide: true, //是否隐藏,
      qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
    },
  },
  ready () {
  },

  methods: {
    closeHandler:throttle( function () {
      if(this.data.animateLoading) {
        return
      }
      this.triggerEvent('close')
    }, 50),

    //展示二维码、条形码
    getMallCard(e) {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/MallCard/Get', postData, {
        successCallback: (res)=> {
          let data = res.d;
          if (data != null) {
            let barCode = encodeURIComponent(data.BarCode);
            let qrCode = encodeURIComponent(data.QrCode);
            let barCodeUrl = data.BarCode;
            let qrCodeUrl = data.QrCode;
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateBarCode?code=" + barCode + "&w=710&h=140";
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440";
            }

            let obj = {
              barCodeUrl: barCodeUrl,
              qrCodeUrl: qrCodeUrl,
              codeHide:false,
              RefreshTime:common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime,
              VerificationCode:data.VerificationCode,
              ...data,
            }

            this.setData({
              codeJson: obj
            })

            if (data.RefreshTime > 0) {
              clearInterval(this.data.setListInterval);
              var setListInterval = setInterval(()=> {
                this.getMallCardNew(e);
              }, data.RefreshTime * 1000);
              this.setData({
                setListInterval: setListInterval
              });
            }
          }
        },
        errorCallback: (res)=> {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },

    getMallCardNew: function (e) {
      let codeJson = this.data.codeJson;
      codeJson.qrCodeShowLoading = true;
      this.setData({
        codeJson: codeJson
      })
      setTimeout(() => {
        codeJson.qrCodeShowLoading = false;
        this.setData({
          codeJson: codeJson
        })
      }, 500);
      
      this.getMallCard(e)
    },

    //关闭二维码，条形码
    codeClose: function () {
      let codeJson = this.data.codeJson;
      codeJson.codeHide = true;
      this.setData({
        codeJson: codeJson
      })
      clearInterval(this.data.setListInterval);
    },

    //会员码
    codeclap1(e){
      this.setData({
        show:false,
      })
      this.getMallCard(e)
    },

    //一码付
    codeclap2(){
      this.setData({
        showpaypop:true,
        show:false,
        taptype:1,
      })
    },

    //领取优惠
    codeclap3(){
      this.setData({
        showpaypop:true,
        show:false,
        taptype:2,
      })
    },
    //我的订单
    codeclap4(){
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/ZHZX/GetOrderUrl', postData, {
        successCallback: (res)=> {
          if(res.d && res.d.bizCode == 1){
            common.goRoutePage(res.d.data)
          }
        },
        errorCallback:(res)=>{
          common.showToast(res.e)
        }
      })
    }
  },
})
