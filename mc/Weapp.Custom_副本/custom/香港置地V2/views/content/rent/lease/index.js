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
      detailDragStyle: '',
      addressDragStyle: '',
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
    onReachBottom: function () {
      const { hasNextPage } = this.data
      if (hasNextPage) {
        this.data.PageIndex++
        this._getLeaseList()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!common.isLogin()) {
        let url = `${this.pageUrl}`
        common.goAuthPageParamter(`_ops_id=${24}&_ops_data=${encodeURIComponent('物品租借')}`, url)
        return
      }
      if (options.lid) {
        this.setData({
          curId1: options.lid,
        })
      }
      // 会员卡配置（用于匹配当前等级卡的具体卡名称）
      this.memberCardConfigs = []
      this._getMemberCardConfigs()
      this._getLeaseConfig()
      this._getLeaseList()
    },
    chooseItem (e) {
      const { id, status } = e.currentTarget.dataset
      if (status != 1) {
        return
      }
      if (this.data.btnDisabled) {
        common.showToast(this.data.btnTxt)
        return
      }
      this.setData({
        curId: id,
      }, () => {
        this.makeAppoint()
      })
    },
    _getLeaseConfig () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseItemsConfig?_type=3`, params, {
        successCallback: res => {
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
              btnTxt: '预约',
            })
          } else {
            this.setData({
              showTips: false,
              btnTxt: '预约并支付押金',
            })
          }
        },
      })
    },
    _getLeaseList () {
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
    closePopup () {
      this.setData({
        showPopup: false,
        showAddress: false,
        detailDragStyle: '',
        addressDragStyle: '',
      })
    },
    handleSheetTouchStart (e) {
      const touch = e.touches && e.touches[0]
      if (!touch) {
        return
      }
      this.leaseSheetDrag = {
        sheet: e.currentTarget.dataset.sheet,
        startY: touch.clientY,
        startTime: Date.now(),
      }
    },
    handleSheetTouchMove (e) {
      const touch = e.touches && e.touches[0]
      const drag = this.leaseSheetDrag
      if (!touch || !drag || drag.sheet !== e.currentTarget.dataset.sheet) {
        return
      }
      const offset = Math.max(0, touch.clientY - drag.startY)
      const styleKey = drag.sheet === 'detail' ? 'detailDragStyle' : 'addressDragStyle'
      this.setData({
        [styleKey]: `transform: translateY(${offset}px); transition: none;`,
      })
    },
    handleSheetTouchEnd (e) {
      const drag = this.leaseSheetDrag
      if (!drag || drag.sheet !== e.currentTarget.dataset.sheet) {
        return
      }
      const touch = e.changedTouches && e.changedTouches[0]
      const offset = touch ? Math.max(0, touch.clientY - drag.startY) : 0
      const duration = Math.max(Date.now() - drag.startTime, 1)
      const shouldClose = offset >= 80 || (offset >= 20 && offset / duration >= 0.5)
      const isDetail = drag.sheet === 'detail'
      this.leaseSheetDrag = null
      if (shouldClose) {
        this.setData({
          [isDetail ? 'showPopup' : 'showAddress']: false,
          [isDetail ? 'detailDragStyle' : 'addressDragStyle']: '',
        })
        return
      }
      this.setData({
        [isDetail ? 'detailDragStyle' : 'addressDragStyle']: 'transform: translateY(0);',
      })
    },
    handleSheetTouchCancel (e) {
      const drag = this.leaseSheetDrag
      if (!drag || drag.sheet !== e.currentTarget.dataset.sheet) {
        return
      }
      const styleKey = drag.sheet === 'detail' ? 'detailDragStyle' : 'addressDragStyle'
      this.leaseSheetDrag = null
      this.setData({
        [styleKey]: 'transform: translateY(0);',
      })
    },
    closepal () {
      this.setData({
        isShow: false,
      })
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`

      common.goRoutePage(url)
    },
    clearAddress () {
      this.setData({
        addressid: '',
      })
    },
    async chooseAddress () {
      this.setData({
        showPopup: false,
        showAddress: true,
        detailDragStyle: '',
        addressDragStyle: '',
      })
      await this.requestSubscribeMessageByMsgkey(205)
    },
    selAddress (e) {
      const { addressid } = e.currentTarget.dataset

      this.setData({
        addressid,
      })
    },

    bindAddressChange (e) {
      const { StockAddressList } = this.data
      const { value } = e.detail
      const addressid = StockAddressList[value].AddressId
      this.setData({
        addressid,
      })
    },
    makeAppoint () {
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
            StockAddressList.forEach(function (item, index) {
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

            // 按卡ID从已缓存的会员卡配置中匹配当前等级卡的具体卡名称
            const cardTitle = this._getCardTitleById(result.CardTypeID || (curitem[0] && curitem[0].CardID))
            const cardCur = cardTitle ? { ...curitem[0], Title: cardTitle } : curitem[0]

            this.setData(
              {
                StockAddressList,
                goodsInfo: result,
                cardCur,
                cardlist: curitem1,
              },
              function () {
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
              detailDragStyle: '',
            })
          } else {
            common.showToast(res?.e)
          }
        },
      })
    },
    /**
     * 获取会员卡配置列表（进页面调用一次），缓存到实例供按卡ID匹配具体卡名称
     * GetLeaseItemInfoWithLimit 返回的 CardLevelCostList 不带卡名称，需用此接口的 MemberCardConfigs 补齐
     */
    _getMemberCardConfigs () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2`, params, {
        successCallback: res => {
          if (res.m !== 1 || !res.d || res.d.bizCode !== 1) {
            return
          }
          this.memberCardConfigs = (res.d.data && res.d.data.MemberCardConfigs) || []
        },
      })
    },
    /**
     * 按卡ID从已缓存的会员卡配置中查询具体卡名称，查不到返回空字符串
     */
    _getCardTitleById (cardId) {
      if (common.isNullOrEmpty(cardId)) {
        return ''
      }
      const card = (this.memberCardConfigs || []).find(item => String(item.ID) === String(cardId))
      return (card && card.Title) || ''
    },
    payMoney () {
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
          const resultData = res.d
          this.setData({
            showAddress: false,
            addressDragStyle: '',
          })
          if (resultData.PayOrderID) {
            // const url = `${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${resultData.PayOrderID}`
            // common.goRoutePage(url)
            this.popPay.accquireOrderInfo(resultData.PayOrderID)
            this.setData({
              isShow: true,
            })
          } else {
            // 免押金预约：不再跳转 ReserveResult 页，直接在当前页用 Figma 弹框展示结果
            this.leaseResultDialog.showSuccess(resultData.OrderNo)
          }
        },
        errCallback: err => {
          this.setData({
            showAddress: false,
            addressDragStyle: '',
          })
          if (common.isNullOrEmpty(err.m)) {
            common.showToast('网络出现异常,请重试')
            return
          }
          this.leaseResultDialog.showFailure(err.e)
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
      this.leaseResultDialog = this.selectComponent('#leaseResultDialog')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},
  })
)
