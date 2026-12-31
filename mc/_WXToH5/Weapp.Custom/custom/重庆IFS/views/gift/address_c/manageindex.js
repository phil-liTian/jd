// views/gift/address/manageindex.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      addlist: [],
      userWebDomain: getApp().globalData.domain + 'a/user/',
      mallId: getApp().globalData.mallId,
      isOnShow: false, //判断是否执行了onshow
      isComfirm: false,
      delId: null,
      windowHeight: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44 + 'px',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let _this = this
      wx.getSystemInfo({
        success: function(res) {
          _this.setData({
            windowHeight: res.windowHeight,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.getShippingAddressList(true)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      let _this = this
      if (_this.data.isOnShow) {
        //判断是否执行了onshow事件，如果执行过了则重新获取列表
        this.getShippingAddressList()
      } else {
        _this.setData({
          //如果还没有执行则设置isonshow为true
          isOnShow: true,
        })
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
     * 获取地址列表
     */
    getShippingAddressList: function(isgoPage) {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let _this = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/GetShippingAddressList',
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1 && res != null && res.d != null) {
              if (res.d.length <= 0 && isgoPage) {
                common.goRoutePage(_this.data.userWebDomain + getApp().globalData.mallId + '/ShippingAddressSubmit?addType=1&id=' + 0)
              } else {
                let addList = []
                for (let i = 0; i < res.d.length; i++) {
                  let additem = res.d[i]
                  additem.formatMobile = _this.formatMobile(additem.Mobile)
                  addList.push(additem)
                }
                _this.setData({
                  addlist: addList,
                })
              }
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
      )
    },
    /**
     * 删除
     */
    delShippingAddres: function(evet) {
      let id = evet.currentTarget.dataset.id
      let _this = this
      let modal_info = {
        title: '确定删除此地址吗?',
        cancel: 'cancelfunction',
        confirm: 'confirmfunction',
        confirmText: '确定删除',
        cancelText: '取消',
      }
      _this.setData({
        isComfirm: true,
        modal: modal_info,
        delId: id,
      })
    },
    /**
     * 影藏电话号码中间四位
     */
    formatMobile: function(mobile) {
      if (common.isNullOrEmpty(mobile)) {
        return mobile
      } else {
        let reg = /(\d{3})\d{4}(\d{4})/
        return mobile.replace(reg, '$1****$2')
      }
    },
    gotoPageAddressSubmit: function() {
      if (this.data.addlist.length > 0) {
        common.goRoutePage(this.data.userWebDomain + getApp().globalData.mallId + '/ShippingAddressSubmit')
      } else {
        common.goRoutePage(this.data.userWebDomain + getApp().globalData.mallId + '/ShippingAddressSubmit?addType=1&id=' + 0)
      }
    },
    confirmfunction: common.throttle(function() {
      let _this = this
      let id = _this.data.delId
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/DelShippingAddress',
        {
          ID: _this.data.delId,
        },
        {
          successCallback: function(res) {
            if (res.m == 1 && res != null) {
              let addlist = _this.data.addlist
              let addItem = _this.data.addlist.findIndex(item => item.ID == id)
              addlist.splice(addItem, 1)
              _this.setData({
                addlist,
              })
              var address = common.getCookie('_SelShippingAddress')
              if (!common.isNullOrEmpty(address)) {
                var addressobj = JSON.parse(address)
                if (addressobj != null && addressobj.ID == id) {
                  // 清掉cookie
                  wx.removeStorage({
                    key: '_SelShippingAddress',
                    success(res) {
                      console.log(res.data)
                    },
                  })
                }
              }
            }
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1,
      )
      _this.setData({
        delId: null,
      })
    }),
    cancelfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
        delId: null,
      })
    }),
  }),
)
