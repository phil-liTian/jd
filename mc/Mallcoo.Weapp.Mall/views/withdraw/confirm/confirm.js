const util = require("../../../utils/util/util.js");
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      url: '',
      realName: '',
      bankCardNo: '',
      idCardNumber: '',
      isDisabled: true,
      isDisabled2: true,
      showDialog: false,
      bottomBtnText: '',
      tempWithdrawalId: '',
      dataSource: 4,
      withdrawData: {},
      channelData: {},
      backgroundValue: 'rgba(255, 255, 255, 0)',
      isYunAccount: false,
      isActive: false,
      disabledNameEdit: false,
      disabledNbrEdit: false,
      contractData: {},
      confirmBtnDisabled: false,
      showConfirm: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const { name, idNbr } = options
      const bankCardNo = common.getCookie('_bankCardNo')
      if (name) {
        this.setData({
          realName: decodeURIComponent(name),
          disabledNameEdit: true,
        })
      }
      if (idNbr) {
        this.setData({
          idCardNumber: idNbr,
          disabledNbrEdit: true,
        })
      }
      if (bankCardNo) {
        this.setData({
          bankCardNo: bankCardNo,
        })
      }
      this.setData({
        tempWithdrawalId: options.id || '',
        channelUserId: common.getCookie("_mnp_openid")
      })
      this.handleCountDown(5)
      this.getWithdrawData()
      this.getContract()
      this.chenckDisable()
    },
    chenckDisable() {
      let isDisabled = this.data.isDisabled
      let isDisabled1 = this.data.isDisabled1
      if (this.data.isYunAccount) {
        isDisabled1 = !this.data.isActive
        isDisabled = this.data.realName === '' || this.data.bankCardNo === '' || this.data.idCardNumber === ''
      } else {
        isDisabled = this.data.realName === ''
      }
      this.setData({
        isDisabled,
        isDisabled1,
        confirmBtnDisabled: isDisabled || isDisabled1 || this.data.isDisabled2
      })
    },
    getContract() {
      let url = `${getApp().globalData.domain}a/transfer/api/UserSign/GetContract`
      common.invokeAPI(
        url,
        {
          MallId: getApp().globalData.mallId, DataSource: this.data.dataSource,
          TransferChannel: 4,
        },
        {
          successCallback: res => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              this.setData({
                contractData: res.d?.ContractList[0] || {}
              })
            }
          }
        }
      )

    },
    handleClickContract() {
      if (this.data.contractData.ContractType === 1) {
        common.goRoutePage(
          this.data.contractData.RedirectUrl,
          '',
          true,
        )
      } else if (this.data.contractData.ContractType === 2) {
        this.setData({
          showConfirm: true,
        })
      }
    },
    handleConfirm() {
      this.setData({
        showConfirm: false,
      })
    },
    toggleActive() {
      if (this.data.isDisabled2) return
      this.setData({
        isActive: !this.data.isActive
      })
      if (!this.data.isActive) {
        this.setData({
          bottomBtnText: '阅读并同意条款后发起提现',
        })
      } else {
        this.setData({
          bottomBtnText: '确定提现',
        })
      }
      this.chenckDisable()
    },
    handleShowSelectChannel() {
      if (!this.data.withdrawData.TransferChannels.length) return
      this.setData({
        showDialog: true
      })
    },
    handleChangeChannel(e) {
      let index = e.currentTarget.dataset.index;
      let channelData = this.data.withdrawData.TransferChannels[index]
      let showDialog = false
      this.setData({
        channelData,
        showDialog,
        isYunAccount: channelData.TransferChannel === 4,
      })
    },
    handleCountDown(count) {
      let bottomBtnText = `请仔细确认以上信息（${count}S）`
      this.setData({
        bottomBtnText
      })
      const timer = setInterval(() => {
        count--
        if (count < 0) {
          this.setData({
            bottomBtnText: this.data.isDisabled1 ? '阅读并同意条款后发起提现' : '确定提现',
            isDisabled2: false
          })
          this.chenckDisable()
          clearInterval(timer)
        } else {
          let bottomBtnText = `请仔细确认以上信息（${count}S）`
          this.setData({
            bottomBtnText
          })
        }
      }, 1000)
    },
    handleConfirm() {
      if (this.data.isDisabled || this.data.isDisabled2) return
      wx.showLoading({
        title: '正在申请提现中...',
        mask: true,
      })
      let obj = {}
      if (this.data.isYunAccount) {
        obj = {
          ChannelUserId: this.data.bankCardNo,
          Extends: {
            IDCardNumber: this.data.idCardNumber,
          },
        }
        // 本地缓存银行卡号
        common.setCookie('_bankCardNo', this.data.bankCardNo)
      } else {
        obj = {
          ChannelUserId: this.data.channelUserId,
        }
      }
      let url = api.ApiRoutUrl_MallcooTranfer + "api/Withdrawal/ConfirmWithDrawal";
      let postData = {
        MallId: getApp().globalData.mallId,
        TempWithdrawalId: this.data.tempWithdrawalId,
        DataSource: this.data.dataSource,
        RealName: this.data.realName,
        TransferChannel: this.data.channelData.TransferChannel,
        ...obj,
      };
      common.invokeAPI(
        url, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          if (res.m == 1) {
            common.goRoutePage(
              `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/result?withdrawalOrderId=${res.d.WithdrawOrderId}&tempWithOrderId=${res.d.TempWithdrawalId}`, 'redirectTo')
          } else {
            common.goRoutePage(`${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/result?error=${res.e}`, 'redirectTo')
          }
        },
        errorCallback: (err) => {
          wx.hideLoading()
          common.showToast(err?.e || '')
        }
      }
      )

    },
    getWithdrawData() {
      let url = api.ApiRoutUrl_MallcooTranfer + "api/Withdrawal/GetTempWithdrawal";
      let postData = {
        MallId: getApp().globalData.mallId,
        TempWithdrawalId: this.data.tempWithdrawalId,
        DataSource: this.data.dataSource,
      };
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.m === 1) {
            if (!common.isNullOrEmpty(res.d)) {
              const result = res.d
              result.TotalAmount = common.priceToYuan(result.TotalAmount)
              let withdrawData = result
              let channelData =
                result.TransferChannels && result.TransferChannels.length
                  ? result.TransferChannels[0]
                  : {}
              this.setData({
                withdrawData,
                channelData,
                isYunAccount: channelData.TransferChannel === 4,

              })
            }
          }
        },
        errorCallback: (res) => {

        }
      })

    },
    closeShowDialog: function () {
      this.setData({
        showDialog: false
      })
    },
    bindNameInput: function (e) {
      let val = e.detail.value;
      let type = e.currentTarget.dataset.type
      this.setData({
        [`${type}`]: val
      })
      this.chenckDisable()
    }
  })
)
