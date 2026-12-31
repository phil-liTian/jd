// views/general/wecom/equity/equity.js
const master = require('../../../../utils/app/master.js')
import common from '../../../../utils/common.js'
import siteCommon from '../../../../utils/config/site.js'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '领取权益',
      sendJobId: 0,
      detailData: null,
      unitType: {
        1: '张',
        2: '积分',
        3: '次',
      },
      confirmData: {
        title: '',
        content: '',
        confirmText: '',
        confirm: () => {},
        cancel: () => {},
      },
      isSubmit: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.data.sendJobId = options.sendJobId || 0
      this.getDetail()
    },

    getDetail() {
      common.invokeAPI(
        `${getApp().globalData.domain}api/enterprisewx/equity/detail`,
        {
          id: this.data.sendJobId,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              let result = res.d.data || {}
              const unit = this.data.unitType[result.equityType]
              result.unit = unit
              // 领取限制
              let inviteLimitDesc = ''
              // 开启数量限制
              if (result.receiveNumRestriction) {
                inviteLimitDesc += result.isMaxReceiveNum ? `每人限领${result.maxReceiveNum}${unit}\n` : ''
                inviteLimitDesc += result.isMaxReceiveNumOfDay ? `每人每天限领${result.maxReceiveNumOfDay}${unit}\n` : ''
              }
              // 开启范围限制
              if (result.receiveScopeRestriction) {
                inviteLimitDesc += result.isReceiveOfCustomerTags ? `仅客户标签“${result.receiveOfCustomerTags.join('、')}”用户可领取\n` : ''
                inviteLimitDesc += result.isReceiveOfCorpUsers ? `仅对应客户联系人“${result.receiveOfCorpUsers.join('、')}”的客户可领取\n` : ''
                inviteLimitDesc += result.isReceiveOfCorpChats ? `仅对应客户群“${result.receiveOfCorpChats.join('、')}”内客户可领取\n` : ''
                inviteLimitDesc += result.isMemberCardType ? `仅对应${result.memberCardType.join('、')}可领取\n` : ''
                inviteLimitDesc += result.isMcMemberPlus ? `仅付费会员可领取` : ''
              }
              result.inviteLimitDesc = inviteLimitDesc || '无'
              this.setData({
                detailData: result,
              })
            }
          },
          errorCallback: () => {},
        }
      )
    },

    getWxLoginCode() {
      return new Promise(resolve => {
        wx.login({
          success: res => {
            resolve(res.code)
          },
          fail: () => {
            resolve('')
          },
        })
      })
    },

    async sendData() {
      if (!common.isLogin()) {
        this.setData({
          confirmData: {
            title: '温馨提示',
            isShow: true,
            content: '您尚未登录，无法领取会员权益，请登录后重试',
            confirmText: '去登录',
            confirm: () => {
              this.setData({
                'confirmData.isShow': false,
              })
              common.goAuthPage(this.pageUrl)
            },
            cancel: () => {
              this.setData({
                'confirmData.isShow': false,
              })
            },
          },
        })
        return
      }

      if (this.data.isSubmit) return

      this.data.isSubmit = true

      wx.showLoading({
        title: '领取中...',
        mask: true,
      })

      let obj = {}

      const unionId = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
      if (unionId && unionId !== 'undefined') {
        obj = {
          unionId,
        }
      } else {
        const code = await this.getWxLoginCode()
        obj = {
          appId: getApp().globalData.appId,
          code,
        }
      }
      const postData = {
        miniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        equitySendJobId: this.data.sendJobId,
        mallId: getApp().globalData.mallId,
        ...obj,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/enterprisewx/equity/save`, postData, {
        successCallback: res => {
          if (res?.d?.bizCode === 1) {
            this.gotoResultPage({
              status: 1,
              message: '',
            })
          } else {
            this.gotoResultPage({
              status: 0,
              message: res?.d?.msg || res?.e || '权益发放失败',
            })
          }
          this.data.isSubmit = false
          wx.hideLoading()
        },
        errorCallback: res => {
          this.gotoResultPage({
            status: 0,
            message: res?.d?.msg || res?.e || '权益发放失败',
          })
          this.data.isSubmit = false
          wx.hideLoading()
        },
      })
    },

    handleConfirm() {
      this.data.confirmData.confirm()
    },

    handleCancel() {
      this.data.confirmData.cancel()
    },

    gotoResultPage(result) {
      common.goRoutePage(
        `${getApp().globalData.domain}a/general/${getApp().globalData.mallId}/wecom/equityresult?sendJobId=${this.data.sendJobId}&status=${
          result.status
        }&message=${encodeURIComponent(result.message)}`
      )
    },
  })
)
