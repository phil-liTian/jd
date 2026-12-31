const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      addressValue: [0],
      showPopup: false,
      PageIndex: 1,
      PageSize: 20,
      itemList: [],
      curId: '',
      showTips: false,
      tipData: '',
      btnDisabled: false,
      btnTxt: '预约',
      hasNextPage: false,
      goodsInfo: {},
      returnTimeDesc: '',
      showAddress: false,
      addressid: '',
      subscribeMessageConfig: [
        {
          msgkey: 205,
          template: null,
        },
      ],
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      const { hasNextPage } = this.data
      if (hasNextPage) {
        this.data.PageIndex++
        this._getLeaseList()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!common.isLogin()) {
        let url = `${this.pageUrl}`
        common.goAuthPageParamter(`_ops_id=${24}&_ops_data=${encodeURIComponent('物品租借')}`, url)
        return
      }
      console.log('options', options)
      if (options.lid) {
        this.setData({
          curId1: options.lid,
        })
      }
      this._getLeaseConfig()
      this._getLeaseList()
    },
    chooseItem(e) {
      const { id, status } = e.currentTarget.dataset
      if (status != 1) {
        return
      }
      this.setData({
        curId: id,
      })
    },
    _getLeaseConfig() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseItemsConfig?_type=3`, params, {
        successCallback: res => {
          console.log('配置信息', res)
          const config = res.d
          if (config.BookStatisticsCount >= config.LeaseCountLimit) {
            this.setData({
              btnDisabled: true,
              btnTxt: `抱歉！您最多可租借"${config.LeaseCountLimit}"件物品`,
            })
          } else if (config.IsOnlyReservation) {
            this.setData({
              showTips: true,
              tipData: '预约仅用于商场租借物品登记，请至商场客服台付款并领取物品',
              btnTxt: `预约`,
            })
          } else {
            this.setData({
              showTips: false,
              btnTxt: `预约并支付押金`,
            })
          }
        },
      })
    },
    _getLeaseList() {
      const params = {
        MallID: getApp().globalData.mallId,
        PageIndex: this.data.PageIndex,
        PageSize: this.data.PageSize,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseItems?_type=3`, params, {
        successCallback: res => {
          const list = res.d
          if (list.length < this.data.PageSize) {
            this.setData({
              hasNextPage: false,
            })
          } else {
            this.setData({
              hasNextPage: true,
            })
          }
          const itemList = [...this.data.itemList, ...list]
          for (const item of itemList) {
            item.Image = common.formatImgUrl(item.Image, 80, 80, 1, 100, '_raw')
          }

          //入口会带参数是下架了的物品，无效的id清空让重新选择才能支付
          if (list.length > 0) {
            let num = list.findIndex(item => {
              return item.ID == this.data.curId1
            })
            this.setData({
              curId: num > -1 ? this.data.curId1 : '',
            })
          }
          this.setData({
            itemList,
          })
        },
      })
    },
    closePopup() {
      this.setData({
        showPopup: false,
        showAddress: false,
      })
    },
    closepal() {
      this.setData({
        isShow: false,
      })
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`

      common.goRoutePage(url)
    },
    clearAddress() {
      this.setData({
        addressid: '',
      })
    },
    async chooseAddress() {
      this.setData({
        showPopup: false,
        showAddress: true,
      })
      await this.requestSubscribeMessageByMsgkey(205)
    },
    selAddress(e) {
      const { addressid } = e.currentTarget.dataset

      this.setData({
        addressid,
      })
    },

    bindAddressChange(e) {
      const { StockAddressList } = this.data
      const { value } = e.detail
      const addressid = StockAddressList[value].AddressId
      this.setData({
        addressid,
      })
    },
    makeAppoint() {
      const { curId } = this.data
      if (!curId) {
        common.showToast('请先选择一个租借物品')
        return
      }
      const params = {
        ID: curId,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetLeaseItemInfoWithLimit`, params, {
        successCallback: res => {
          if(res.m == 1){
              let result = res.d
              const selArr = [{ Address: '请选择', AddressId: '' }]
              const StockAddressList = [...selArr, ...result.StockAddressList]

              let aValue, aid
              StockAddressList.forEach(function(item, index) {
                if (item.IsDefault == 1) {
                  aValue = index
                  aid = item.AddressId
                }
              })
              //筛选出当前等级卡样信息
              let curitem = result.CardLevelCostList.filter(item => {
                return item.CardID == result.CardTypeID
              })
              let curitem1 = result.CardLevelCostList.filter(item => {
                return item.CardID != result.CardTypeID
              })

              // 会员专享数据
              if (!common.isNullOrEmpty(result.MemberCardConfigList)) {
                let narr = []
                result.MemberCardConfigList.map(item => {
                  narr.push(item.Title)
                })
                let str = narr.join('、')
                this.setData({
                  vipcards: str,
                })
              }

              this.setData(
                {
                  StockAddressList,
                  goodsInfo: result,
                  cardCur: curitem[0],
                  cardlist: curitem1,
                },
                function() {
                  if (aid != null) {
                    this.setData({
                      addressValue: [aValue],
                      addressid: aid,
                    })
                  }
                }
              )
              const DateLimitType = result.DateLimitType
              let returnTimeDesc = ''
              const LeaseDateLimit = result.LeaseDateLimit
              if (DateLimitType == 2) {
                returnTimeDesc = `请于租借后${result.LeaseTimeLimitEF}小时内归还`
              } else if (DateLimitType == 1) {
                if (LeaseDateLimit == 0) {
                  returnTimeDesc = `请于当天${result.LeaseTimeLimit.substring(0, result.LeaseTimeLimit.lastIndexOf(':'))}前归还`
                } else if (LeaseDateLimit == 1) {
                  const time = result.LeaseTimeLimit.substring(result.LeaseTimeLimit.lastIndexOf('.') + 1)
                  returnTimeDesc = `请于次日${time.substring(0, time.lastIndexOf(':'))}前归还`
                } else if (LeaseDateLimit == 2) {
                  const time = result.LeaseTimeLimit.substring(result.LeaseTimeLimit.lastIndexOf('.') + 1)
                  returnTimeDesc = `请于第三天${time.substring(0, time.lastIndexOf(':'))}前归还`
                } else if (LeaseDateLimit == 6) {
                  const time = result.LeaseTimeLimit.substring(result.LeaseTimeLimit.lastIndexOf('.') + 1)
                  returnTimeDesc = `请于第七天${time.substring(0, time.lastIndexOf(':'))}前归还`
                } else if (LeaseDateLimit == 14) {
                  const time = result.LeaseTimeLimit.substring(result.LeaseTimeLimit.lastIndexOf('.') + 1)
                  returnTimeDesc = `请于第十五天${time.substring(0, time.lastIndexOf(':'))}前归还`
                }
              }
              this.setData({
                returnTimeDesc,
              })
              this.setData({
                showPopup: true,
              })
            } else {
              common.showToast(res?.e)
            }
          },
        })
      },
    payMoney() {
      const { addressid, curId } = this.data
      if (!addressid) {
        common.showToast('请选择一个物品领取地点')
        return
      }

      const params = {
        MallID: getApp().globalData.mallId,
        LID: curId,
        AddressId: addressid,
        CallbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/PayResult?orderNo=`,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/BookLease`, params, {
        successCallback: res => {
          console.log('支付押金', res)
          const resultData = res.d
          this.setData({
            showAddress: false,
          })
          if (resultData.PayOrderID) {
            // const url = `${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${resultData.PayOrderID}`
            // common.goRoutePage(url)
            this.popPay.accquireOrderInfo(resultData.PayOrderID)
            this.setData({
              isShow: true,
            })
          } else {
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/ReserveResult?orderNo=${resultData.OrderNo}&isSuccess=true`
            common.goRoutePage(url)
          }
        },
        errCallback: err => {
          this.setData({
            showAddress: false,
          })
          if (common.isNullOrEmpty(err.m)) {
            common.showToast('网络出现异常,请重试')
            return
          }
          const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/ReserveResult?message=${encodeURI(err.e)}&isSuccess=false`
          common.goRoutePage(url)
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
  })
)
