const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      refCouponRecordList: [],
      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/MyCoupon/getCouponList',
        _signid: 0,
        _tit: '',
      },
      isShowNodata: false,
      nodataText: '',
      customQuanData: {}, //券组件数据
      quanListLength: 0,
      shopId: 0,
      btnDisabled: false,
      popObj: {
        show: false,
        btnType: 2,
        cancelText: '',
        confirmText: '',
        content: '',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        mallId: getApp().globalData.mallId,
        frozenID: decodeURIComponent(options.id || 4208),
        guid: decodeURIComponent(options.guid || '951981e8f42a6f3c'),
        isIphoneX: getApp().globalData.isIphoneX || false,
        imgHead: `${CUtil.mDomain}/assets/images/sucpic2.png`,
        href: `${CUtil.mDomain}/${getApp().globalData.mallId}`,
        allHerf: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/getCouponListResult?id=${encodeURIComponent(
          decodeURIComponent(options.id || 4208)
        )}&guid=${encodeURIComponent(options.guid || '951981e8f42a6f3c')}&shopId=${options.shopId}`,
      })
    },
    handleReceiveAll: common.throttle(function() {
      let that = this
      if (this.data.btnDisabled) return
      this.data.btnDisabled = true
      let postData = {
        MallID: that.data.mallId,
        ID: that.data.frozenID,
        GUID: that.data.guid,
      }
      console.log(postData)
      common.invokeAPI(CUtil.apicatDomain + '/MyCoupon/CheckRecieveALLCatCoupon', postData, {
        successCallback: function(res) {
          if (res?.m === 1 && res?.d) {
            let code = res.d.CodeType
            switch (code) {
              case 1:
                //正常跳转
                that.getNormalCoupon()
                break
              case 2:
                that.setData({
                  popObj: {
                    tit: '温馨提示',
                    show: true,
                    btnType: 2,
                    cancelText: '领取其他',
                    confirmText: '开通会员',
                    content: res.d.CodeMsg || '部分会员限制',
                    type: code,
                  },
                })
                break
              case 3:
                that.setData({
                  popObj: {
                    tit: '温馨提示',
                    show: true,
                    btnType: 2,
                    cancelText: '取消',
                    confirmText: '开通会员',
                    content: res.d.CodeMsg || '会员限制，是否开通会员',
                    type: code,
                  },
                })
                break
              case 4:
                that.setData({
                  popObj: {
                    tit: '温馨提示',
                    show: true,
                    btnType: 1,
                    cancelText: '',
                    confirmText: '取消',
                    content: res.d.CodeMsg || '',
                    type: code,
                  },
                })
                break
              case 5:
                that.setData({
                  popObj: {
                    tit: '温馨提示',
                    show: true,
                    btnType: 2,
                    cancelText: '取消',
                    confirmText: '领取其他',
                    content: res.d.CodeMsg || '',
                    type: code,
                  },
                })
                break
              //是含会员领取条件+其他券，含会员条件  且用户当前非会员
            }
          } else {
            wx.showToast({
              title: res?.e || '请求失败',
            })
            that.getNormalCoupon()
          }
        },
        errorCallback: function(err) {
          wx.showToast({
            title: err?.e || '请求失败',
          })
          that.getNormalCoupon()
        },
      })
    }, 500),
    //正常领取
    getNormalCoupon() {
      this.setData({
        ['popObj.show']: false,
      })
      common.goRoutePage(this.data.allHerf)
      setTimeout(() => {
        this.data.btnDisabled = false
      }, 300)
    },
    getListData() {
      let that = this,
        postData = {
          MallID: that.data.mallId,
          ID: that.data.frozenID,
          GUID: that.data.guid,
        }
      console.log(postData)
      common.invokeAPI(CUtil.apicatDomain + '/mycoupon/ReceiveCouponList', postData, {
        successCallback: function(res) {
          if (res.d != null) {
            console.log(JSON.stringify(res))
            var result = res.d
            if (result != null && result.RefCouponRecordList.length > 0) {
              let quanList = [],
                arr = [],
                curArr = result.RefCouponRecordList
              for (let j = 0, len = curArr.length; j < len; j++) {
                if (!arr.includes(curArr[j].PICMID)) {
                  let TotalPutCount = curArr
                    .filter(item => item.PICMID == curArr[j].PICMID)
                    .reduce((accumulator, currentValue) => accumulator + currentValue.PutCount, 0)
                  quanList.push({
                    ID: curArr[j].PICMID,
                    quanText: 'X' + TotalPutCount,
                    showCustomText: true,
                    quanExtData: { text: curArr[j].WXReceiveStateDesc, disabled: curArr[j].IsReceivedSuccess, id: curArr[j].PICMID, openHighVerify: false },
                  })
                  arr.push(curArr[j].PICMID)
                } else {
                  continue
                }
              }
              that.setData({
                quanListLength: result.RefCouponRecordList.length,
                customQuanData: {
                  quanList,
                },
              })
            } else {
              that.setData({
                isShowNodata: true,
                nodataText: '优惠券已被领取！',
              })
            }
          } else {
            that.setData({
              isShowNodata: true,
              nodataText: '哎呀，暂时没有可以领取的的券哦！',
            })
          }
        },
        errorCallback: function(res) {
          console.log(JSON.stringify(res))
          // that.setData({
          //   isShowNodata: true
          // })
          //lib.showTip(res.e);
        },
      })
    },
    handlePopCandel() {
      if (this.data.popObj.type == 2) {
        this.getNormalCoupon()
      } else {
        this.setData({
          ['popObj.show']: false,
        })
      }
      this.setData({
        btnDisabled: false,
      })
    },
    handlePopConfirm() {
      if (this.data.popObj.type == 2 || this.data.popObj.type == 3) {
        //开通会员会员开卡
        let url = this.domain + 'a/user/' + getApp().globalData.mallId + '/OBC?redirectUrl=' + encodeURIComponent(this.pageUrl)
        common.goRoutePage(url)
        this.setData({
          ['popObj.show']: false,
        })
      } else if (this.data.popObj.type == 5) {
        //正常领卡
        this.getNormalCoupon()
      } else {
        this.setData({
          ['popObj.show']: false,
        })
      }
      this.setData({
        btnDisabled: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (this.data.mallId == undefined) {
        //防止程序没有onload，直接进入onshow
        this.setData({
          mallId: getApp().globalData.mallId,
          frozenID: decodeURIComponent(this.options.id || 4208),
          guid: decodeURIComponent(this.options.guid || '951981e8f42a6f3c'),
          isIphoneX: getApp().globalData.isIphoneX || false,
          imgHead: `${CUtil.mDomain}/assets/images/sucpic2.png`,
          href: `${CUtil.mDomain}/${getApp().globalData.mallId}`,
          shopId: common.isNullOrEmpty(this.options.shopId) ? 0 : this.options.shopId,
          allHerf: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/getCouponListResult?id=${encodeURIComponent(
            decodeURIComponent(this.options.id || 4208)
          )}&guid=${encodeURIComponent(this.options.guid || '951981e8f42a6f3c')}&shopId=${this.options.shopId}`,
        })
      }

      this.setData({
        refCouponRecordList: [],
        isShowNodata: false,
      })
      this.getListData()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)
