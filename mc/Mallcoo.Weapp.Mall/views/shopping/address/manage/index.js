const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
var eventChannel
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      MAX_DIS: -80,
      mesitems: [],
      x: 0, // x轴方向的偏移
      currentX: 0, // 当前x的值
      showCancel: false, //弹框提示
      itemID: '',
      callbackUrl: '',
      adduserAddressUrl: '', //新增用户地址
      ishowdata: false,
      pageType: 0, //0 确认信息页面 1 发票地址
    },
    //获取用户快递消息列表
    getdata: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'UserInfo/GetUserAddressList?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.m == 1 && res.d != null && res.d.GetUserAddressList.length > 0) {
              var data = res.d.GetUserAddressList
              data.forEach(item => {
                item.height = ''
                item.isshow = false
                item.istrig = false
                item.hasAni = false
                item.isedit = item.IsValid
                item.x = 0 // x轴方向的偏移
                item.currentX = 0 // 当前x的值
                item.Mobile = common.mobileDimmed(item.Mobile)
                item.addres = item.Province + item.City + item.District + (item.Town || '') + item.Address
              })

              if (data.length >= 50) {
                data.slice(50)
              }
              self.setData({
                mesitems: data,
                ishowdata: false,
              })
            } else {
              self.setData({
                ishowdata: true,
                mesitems: [],
              })
            }
          },
          errorCallback: function(res) {
            self.setData({
              ishowdata: true,
            })
          },
        }
      )
    },

    //编辑
    edit: function(e) {
      let self = this
      let msgId = e.currentTarget.dataset.itemid
      //修改后让收货地址页面还原
      var urlUserAddress = self.data.adduserAddressUrl
      if (parseInt(msgId) > 0) {
        var splicFlag = '?'
        if (urlUserAddress.indexOf('?') >= 0) {
          splicFlag = '&'
        }
        var url = urlUserAddress + splicFlag + 'id=' + msgId + '&pageType=' + self.data.pageType
        common.goRoutePage(url)
      } else {
        common.showToast('数据出错，请重试')
      }
    },
    //删除
    deleteItem: function(e) {
      let self = this
      let index = e.currentTarget.dataset.itemindex
      let msgId = e.currentTarget.dataset.itemid
      if (parseInt(msgId) < 1) {
        common.showToast('数据出错，请重试')
      } else {
        self.setData({
          showCancel: true,
          itemID: msgId,
        })
      }
    },
    //设置为默认地址
    setdefault: function(e) {
      let self = this
      let index = e.currentTarget.dataset.itemindex
      let msgid = e.currentTarget.dataset.itemid
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'UserInfo/SetDefault?_mid=' + getApp().globalData.mallId + '&addrId=' + msgid,
        {},
        {
          successCallback: function(res) {
            if (res && res.m == 1) {
              var data = self.data.mesitems
              data.forEach(item => {
                if (item.ID == msgid) {
                  item.IsFrequent = true
                  item.height = ''
                  item.isshow = false
                  item.istrig = false
                  item.hasAni = false
                  item.x = 0 // x轴方向的偏移
                  item.currentX = 0 // 当前x的值
                } else {
                  item.IsFrequent = false
                }
              })
              self.setData({
                mesitems: data,
              })
              // self.handleMovableChange({ "currentTarget": {"dataset":index},"detail":{"x":''}});
            }
          },
        }
      )
    },
    //点击某行为默认选中此行
    mtoggle: function(e) {
      let self = this
      let msgid = e.currentTarget.dataset.itemid
      let itemIndex = e.currentTarget.dataset.index
      let itemdata = self.data.mesitems[itemIndex]
      if (getCurrentPages().length > 1) {
        let pages = getCurrentPages()[getCurrentPages().length - 2]
        if (pages?.newAddressData) {
          pages?.newAddressData({
            addrId: msgid,
            pageType: self.data.pageType,
            Mobile: itemdata.Mobile,
            UserName: itemdata.UserName,
            Address: itemdata.Province + itemdata.City + itemdata.District + itemdata.Town + itemdata.Address,
          })
          wx.navigateBack({
            deltal: 1,
          })
          return
        }
      }
      self.edit(e)
    },
    //从微信导入地址
    getWXAddress: function() {
      let self = this
      wx.chooseAddress({
        success(res) {
          var isFrequent = true
          if (self.data.mesitems.length > 0) {
            isFrequent = false
          }
          var data = {
            provinceName: res.provinceName,
            cityName: res.cityName,
            countyName: res.countyName,
            townName: res.townName || '',
            // regionAddress: res.provinceName + res.cityName + res.countyName,
            userName: res.userName,
            mobile: res.telNumber,
            zipcode: res.postalCode,
            address: res.detailInfo,
            isFrequent: isFrequent,
          }

          common.goRoutePage(self.data.adduserAddressUrl + '&wxAddress=' + JSON.stringify(data) + '&pageType=' + self.data.pageType)
        },
        fail(res) {
          if (res.errMsg.indexOf('cancel') > 0) {
            common.showToast('用户取消')
          } else {
            common.showToast('您已拒绝授权，可删除小程序重新发起授权申请')
          }
        },
      })
    },

    //新增
    addAddress: function() {
      let self = this
      var isFrequent = true
      if (self.data.mesitems.length > 0) {
        isFrequent = false
      }
      common.goRoutePage(self.data.adduserAddressUrl + '&isFrequent=' + isFrequent + '&pageType=' + self.data.pageType)
    },
    //删除弹框
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'userinfo/DeleteById?_mid=' + getApp().globalData.mallId + '&addrId=' + self.data.itemID,
        {},
        {
          successCallback: function(res) {
            if (res && res.m == 1) {
              //如果删除的是当前已选中过的收货地址，则将当前选中的地址删除
              if (common.getCookie('shoppingAddressID') == self.data.itemID) {
                common.removeCookie('shoppingAddressID')
              }
              common.showToast('删除成功')
              self.getdata()
              let pagesarr = getCurrentPages()
              if (pagesarr.length > 1) {
                let pages = null
                let pagesindex = pagesarr.findIndex(item => item?.newAddressData)
                pages = pagesarr[pagesindex]
                if (pages?.newAddressData && (pages.data.addrId == self.data.itemID || pages.data.invoiceData.AddrId == self.data.itemID)) {
                  pages?.newAddressData({
                    addrId: 0,
                    pageType: self.data.pageType,
                    Mobile: '',
                    UserName: '',
                    Address: '',
                  })
                }
              }
            }
            self.setData({
              showCancel: false,
            })
          },
        }
      )
    },
    handleMovableChange(e) {
      this.currentX = e.detail.x
      //this.$apply();
    },
    handleTouchend(e) {
      console.log('handleTouchend')
      if (this.currentX < -80) {
        this.x = -92
        this.setData({
          x: this.x,
        })
      } else {
        this.x = 0
        this.setData({
          x: this.x,
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var callbackUrl = decodeURIComponent(options.callbackUrl)
      if (common.isNullOrEmpty(callbackUrl)) {
        callbackUrl = this.domain + 'a/shopping/' + getApp().globalData.mallId
      }
      this.setData({
        callbackUrl: callbackUrl,
        pageType: common.isNullOrEmpty(options.pageType) ? 0 : options.pageType,
        adduserAddressUrl: this.domain + 'a/shopping/' + getApp().globalData.mallId + '/User/UserAddress' + '?callbackUrl=' + encodeURIComponent(callbackUrl),
      })
    },
    handleMovableChange(e) {
      console.log('handleMovableChange')
      let i = e.currentTarget.dataset.index
      this.setData({
        ['mesitems[' + i + '].currentX']: e.detail.x,
      })
    },
    initBlockPositionStatus(i) {
      this.setData({
        ['mesitems[' + i + '].istrig']: false,
        ['mesitems[' + i + '].currentX']: 0,
        ['mesitems[' + i + '].x']: 0,
      })
    },
    resetOtherBlockStatus(i) {
      console.log('resetOtherBlockStatus')
      this.data.mesitems.forEach((item, index) => {
        if (i != index) {
          if (item.isshow) {
            item.isshow = false
          }
          if (item.istrig) {
            this.initBlockPositionStatus(index)
          }
        }
      })
    },
    handleTouchend(e) {
      console.log('handleTouchend')
      let i = e.currentTarget.dataset.index
      this.resetOtherBlockStatus(i)
      if (this.data.mesitems[i].currentX >= 0) {
        this.initBlockPositionStatus(i)
        return
      }
      if (this.data.mesitems[i].currentX < this.data.MAX_DIS) {
        this.setData({
          ['mesitems[' + i + '].istrig']: true,
          ['mesitems[' + i + '].x']: '-320rpx',
        })
      } else {
        this.initBlockPositionStatus(i)
      }
    },
    handleDeleteMsg: function(e) {
      let index = e.currentTarget.dataset.index
      let msgId = e.currentTarget.dataset.id
      console.log('handleDeleteMsg')
      this.removeMsg(msgId, index)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getdata()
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
  })
)
