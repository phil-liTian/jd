// views/gift/address/fillindex.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

import initAreaPicker, { getAreaData, showAreaPicker } from '../../../template/AreaPicker/index';

let initAddr = ''
let initAddrCode = ''
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isDefaultAddress: false,//是否是默认地址   false表示不是
    isDefaultShow: false,//默认地址是否显示   false表示不显示
    shippingName: "",//联系人
    mobile: "",//手机号
    post: "",//邮政编码
    provincialAreas: "",//地区信息
    address: "",//地址
    editAddress: [],
    isPickerShow: false,
    isShow:false,
    isDisabled:true,
    hidebg:false,
    windowHeight:"",
    navigationBarHeight: (getApp().globalData.statusBarHeight+44),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let _this=this;
    wx.getSystemInfo({
      success: function (res) {
        _this.setData({
          windowHeight: res.windowHeight
        })
      },
    })
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    let id = options.id;
    if (this.isNum(id) && id > 0) {
      this.getShippingAddress();
    }
    else {
      let addType = options.addType;
      if (this.isNum(addType) && addType == 1) {//addtype=1的时候默认地址选中，并且默认地址不显示
        this.setData({
          isDefaultAddress: true,
          isDefaultShow: false,
          isShow:true,
        })
      } 
      else {
        this.setData({
          isDefaultShow: true, 
          isShow:true,
        })
      }
      getAreaData()
    }
    wx.hideLoading();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    initAreaPicker({
      //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
    });
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  /**
   * 获取地址信息
   */
  getShippingAddress: function () {
    let _this = this;
    common.invokeAPI(api.ApiRootUrl_User + 'user/GetShippingAddress', { ID: this.options.id, UID: common.getUid() }, {
      successCallback: function (res) {
        if (res.m == 1 && res != null && res.d != null) {
          if (res.d.ID > 0) {
            initAddr = res.d.ProvincialAreas
            let provincialAreasNew = res.d.ProvincialAreasNew
            if(provincialAreasNew) {
              let json = JSON.parse(provincialAreasNew);
              let districtsID = json.DistrictsID ? json.DistrictsID : ""
              initAddrCode = json.ProvinceID + " " + json.CityID + " " + districtsID
            }
            _this.data.areaPicker.address = res.d.ProvincialAreas
            _this.data.areaPicker.codes = initAddrCode
            _this.setData({
              shippingName: res.d.ShippingName,//联系人
              mobile: res.d.Mobile,//手机号
              post: res.d.Post,//邮政编码
              provincialAreas: res.d.ProvincialAreas,//地区信息
              address: res.d.Address,//地址
              editAddress: res.d,
              isDefaultAddress: res.d.IsDefaultAddress,
              isDefaultShow: !res.d.IsDefaultAddress,
              //initAddr: res.d.ProvincialAreas,
              //initAddrCode: initAddrCode,
              isShow:true,
              isDisabled:false,
              areaPicker: _this.data.areaPicker
            });
            getAreaData((isAreasWrong)=>{
              if(isAreasWrong) {
                _this.setData({
                  'areaPicker.address': '',
                  'areaPicker.codes': '', 
                  initAddr: '',
                  initAddrCode: ''
                });
              } else {
                _this.setData({
                  initAddr: res.d.ProvincialAreas,
                  initAddrCode: initAddrCode,
                });
              }
            })
          }
        }
      },
      errorCallback: function (res) {
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
      }
    });
  },
  /**
   *    //是否为数字
   */
  isNum: function (value) {
    var tNum = /^[0-9]*$/;
    if (value != undefined && value != "" && tNum.test(value)) {
      return true;
    }
    else return false;
  },
  /**
   * 点击默认地址
   */
  changeIsDefault: function () {
    this.setData({
      isDefaultAddress: !this.data.isDefaultAddress
    })
  },
  /**
   * 点击选择地区
   */
  getSelecedData: function () {
    if (this.data.areaPicker._bottom == '0px'){
       return;
    }
    showAreaPicker({ 
      defaultValue: this.data.areaPicker.address,
      defaultCodes: this.data.areaPicker.codes
    });
    this.data.areaPicker._bottom = '0px';
    this.setData({
      areaPicker: this.data.areaPicker
    })
  },
  /**
   * 修改名称
   */
  changeShippingName: function (e) {
    var value = e.detail.value;
    this.setData({
      shippingName: msg,
      isDisabled: !this.isNullOrEmptyData()
    });   
  },
  /**
  * 修改名称
  */
  changeShippingName: function (e) {
    var value = e.detail.value;
    this.setData({
      shippingName: value
    });
    this.setData({
      isDisabled: !this.isNullOrEmptyData()
    });
  },
  /**
   * 修改手机号
   */
  changeMobile: function (e) {
    var value = e.detail.value;
    this.setData({
      mobile: value
    });
    this.setData({
      isDisabled: !this.isNullOrEmptyData()
    });
  },
  /**
   * 修改邮政编码
   */
  changePost: function (e) {
    var value = e.detail.value;
    this.setData({
      post: value
    });
    this.setData({
      isDisabled: !this.isNullOrEmptyData()
    });
  },
  /**
   * 修改地址
   */
  changeAddress: function (e) {
    var value = e.detail.value;
    this.setData({
      address: value
    });
    this.setData({
      isDisabled: !this.isNullOrEmptyData()
    });
  },
  /**
   * 数据验证
   */
  dataValidate: function () {
    if (common.isNullOrEmpty(this.data.shippingName)) {
      common.showToast("收件人姓名不能为空");
      return false;
    } else if (this.data.shippingName.length > 10) {
      common.showToast("收件人姓名不能超过10个字");
      return false;
    }
    if (common.isNullOrEmpty(this.data.mobile)) {
      common.showToast("联系电话不能为空");
      return false;
    }
    if (!common.isNullOrEmpty(this.data.mobile) && !common.isMobile(this.data.mobile)) {
      common.showToast("请输入正确的手机号码");
      return false;
    }
    if (!common.isNullOrEmpty(this.data.post) && !this.isNum(this.data.post)) {
      common.showToast("请输入正确的邮政编码");
      return false;
    }
    if (!common.isNullOrEmpty(this.data.post) && this.data.post.length > 6) {
      common.showToast("邮政编码不能超过6位数");
      return false;
    }
    if (common.isNullOrEmpty(this.data.areaPicker.address)) {
      common.showToast("省市区不能为空");
      return false;
    }
    if (common.isNullOrEmpty(this.data.address)) {
      common.showToast("详细地址不能为空");
      return false;
    } else if (this.data.address.length > 60) {
      common.showToast("详细地址不能超过60个字");
      return false;
    }
    return true;
  },
  /**
   * 点击确认
   */
  btnSave: function () {
    let _this = this;
    if (this.dataValidate()) {
      let areas = this.data.areaPicker.address.trim()
      let codes = this.data.areaPicker.codes.trim()
      let provincialAreasNew = ''
      if (codes) {
          if (codes.split(" ").length < 3) {
              provincialAreasNew = '{"ProvinceID":' + codes.split(" ")[0] + ',"CityID":' + codes.split(" ")[1] + ',"Province":"' + areas.split(" ")[0] + '","City":"' + areas.split(" ")[1] + '"}'
          } else {
              provincialAreasNew = '{"ProvinceID":' + codes.split(" ")[0] + ',"CityID":' + codes.split(" ")[1] + ',"DistrictsID":' + codes.split(" ")[2] + ',"Province":"' + areas.split(" ")[0] + '","City":"' + areas.split(" ")[1] + '","Districts":"' + areas.split(" ")[2] + '"}'
          }
      }
      var infoData = {
        ID: this.options.id,
        UID: common.getUid(),
        ShippingName: this.data.shippingName,
        Mobile: this.data.mobile,
        Post: this.data.post,
        ProvincialAreas: areas,
        ProvincialAreasNew: provincialAreasNew,
        Address: this.data.address.trim(),
        IsDefaultAddress: this.data.isDefaultAddress
      };
      common.invokeAPI(api.ApiRootUrl_User + 'user/RegisterShippingAddress', infoData, {
        successCallback: function (res) {
          //issubmit = false;
          if (res.m == 1) {
            if (!common.isNullOrEmpty(_this.options.id)) {
              let id = _this.options.id;
              var address = common.getCookie("_SelShippingAddress");
              if (!common.isNullOrEmpty(address)) {
                var addressobj = JSON.parse(address);
                if (addressobj != null && addressobj.ID == id) {
                  // 清掉cookie
                  wx.removeStorage({
                    key: '_SelShippingAddress',
                    success(res) {
                      console.log(res.data)
                    }
                  })
                }
              }
            }
            wx.navigateBack({
              delta: 1
            })
          } else {
            common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
          }
        },
        errorCallback: function (res) {
          common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
        }
      });
    }
  },
  /**
   * 点击地址选择框的确定按钮
   */
  cfmbtap: function () {
    initAddr = this.data.areaPicker.address
    initAddrCode = this.data.areaPicker.codes
    this.setData({
      initAddr,
      "areaPicker._bottom":'-100%',
      isDisabled: !this.isNullOrEmptyData()//大致验证数据显示按钮
    })
  },
  /**
   * 点击地址选择框的取消按钮
   */
  canceltap: function () {
    this.setData({
      "areaPicker._bottom":'-100%',
      'areaPicker.address': initAddr,
      'areaPicker.codes': initAddrCode
    })
  },
  /**
   * 大致判断数据是不是都填写完成
   */
  isNullOrEmptyData:function(){
    if (common.isNullOrEmpty(this.data.shippingName)) {
      return false;
    } 
    if (common.isNullOrEmpty(this.data.mobile)) {
      return false;
    }
    if (common.isNullOrEmpty(this.data.areaPicker.address)) {
      return false;
    }
    if (common.isNullOrEmpty(this.data.address)) {
      return false;
    }
    return true;
  },
  /**
   * 
   */
  hideAreaPicker:function(evet){
    console.log(evet);
    if (evet.target.id =="provincialAreas"){
       return;
    }
    // this.cfmbtap();
  }
}))