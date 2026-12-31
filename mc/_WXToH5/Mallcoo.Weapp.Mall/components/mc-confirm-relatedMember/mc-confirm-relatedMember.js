import common from '../../utils/common.js';
import api from'../../utils/config/api.js';
import siteCommon from'../../utils/config/site.js';


Component({
  /**
   * 组件的属性列表
   */
  properties: {
    btnType: { //按钮个数，最多2个。1个按钮传1.
      type: Number,
      value: 2,
      observer: function (newVal) {
        this._setHasCancel((newVal > 1 ? true : false));
      }
    },
    cancelText: {
      type: String,
      value: "取消"
    },
    confirmText: {
      type: String,
      value: "确定"
    },
    hasBtn: {
      type: Boolean,
      value: true,
      observer: function (newVal, oldVal) {
        this.setData({
          _hasBtn: newVal
        })
      }
    },
    checkAgreement: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        if(newVal) {
          this.checkAgreement()
        }
      }
    }
  },
  

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _isDialogShow: false,
    _isTipsShow: false,
  },
  options: {
    multipleSlots: true
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() {
      //空函数，阻止页面滚动
    },
    btnCancel(e) {
      this.triggerEvent("cancelCallBack");
      this.setData({
        _isShow:false
      });
      // wx.navigateBackMiniProgram({
      //   success(res) {
      //     // 返回成功
      //   }
      // })
    },
    checkAgreement() {
      if(!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.isAgreement()
    },
    //会员是否已授权
    isAgreement(){
      var self = this;
      var url = api.GoldMemberIsAgreement;//glodpark.api-t.mallcoo.cn/Member/IsAgreement
      var postData={
        MallId:getApp().globalData.mallId
      };
      common.invokeAPI(url,postData,{
        successCallback:function(res){
          if(res.d.IsAgreement){
            self.triggerEvent("confirmCallBack");
          }
          self.setData({
            _isShow: !res.d.IsAgreement,
            _isDialogShow: !res.d.IsAgreement
          }); 
        },errorCallback: res => {
          self.triggerEvent("cancelCallBack");
          common.showToast(res.e);
        },
      })
    },

    btnConfirm(e) {
      var self = this;
      self.setData({
        _isDialogShow: false
      }); 
      
      var url = api.GoldMemberConfrimAgreement;// glodpark.api-t.mallcoo.cn/Member/ConfrimAgreement
      var postData = {
        MallId:getApp().globalData.mallId,
      };
      common.invokeAPI(url, postData, {
        successCallback: function (res) {          
          self.setData({
            _isTipsShow: true
          }); 
        },errorCallback: res => {
          self.setData({
            _isShow: false
          }); 
          console.log('ConfrimAgreement err =', res)
          common.showToast(res.e);
        },
      });

    },
    btnTips() {
      this.triggerEvent("confirmCallBack");
      this.setData({
        _isTipsShow: false,
        _isShow: false,
      });
    },
    gotoAgreement(){
      wx.navigateTo({
        url: '/views/identity/relatedMemberAgreement/relatedMemberAgreement',
      })
    }
  },
  ready: function () {},
  pageLifetimes:{
    show:function(){}
  }
})