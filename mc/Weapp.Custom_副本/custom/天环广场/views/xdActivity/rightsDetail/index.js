import master from '../../../utils/app/master'
import {getRightsDetail, receiveCoupon} from '../../../extra/apis/xdActivity'
import { getTicket } from '../../../extra/apis/qmCoupon'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'
import {getUserAndMallCard2} from '../../../extra/apis/common'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    data: {
      ...getPageUrl([
        {
          pre: 'coupon',
          next: '',
          name: 'coupon',
        },
      ]),
      // 权益详情数据
      rightsData: null,
      rightsId: '',
      loading: true,
      // 领券结果弹窗
      showSuccess: false,
      type: '',
      errorMsg: '',
      // 等级进度状态（从接口获取）
      progressStatus: 0,
      // 领取确认弹窗
      showConfirm: false,
      receiveTip: '该券每人每月限领1次，请在有效期内使用',
    },

    onLoad () {
      this.getUserAndMallCard2()
      const rightsId = this.options.rightsId || this.options.id
      if (!rightsId) {
        this.setData({ loading: false })
        return
      }
      this.setData({ rightsId })
      this.loadRightsDetail(rightsId)
    },

    onShow () {
      const enterOptions = wx.getEnterOptionsSync()
      if (enterOptions && enterOptions.referrerInfo) {
        if (enterOptions.referrerInfo.extraData && enterOptions.referrerInfo.extraData.callback) {
          let query = common.queryStringToObj(enterOptions.referrerInfo.extraData.callback) || {}
          const returnOpenid = query.openid
          if (returnOpenid) {
            this.receiveCoupon(returnOpenid)
          }
        }
      }
    },

    /**
     * 获取用户和商场卡信息
     */
    getUserAndMallCard2 () {
      return getUserAndMallCard2().then(res => {
        this.setData({
          userInfo: res.d,
        })
      })
    },

    /**
     * 加载权益详情
     * @param {string} rightsId - 权益ID
     */
    async loadRightsDetail (rightsId) {
      try {
        this.setData({ loading: true })
        const res = await getRightsDetail({ id: rightsId })
        if (res.d.bizCode === 1) {
          const data = res.d.data || {}
          // 格式化图标URL
          if (data.Icon) {
            data.Icon = common.formatImgUrl(data.Icon)
          }
          this.setData({
            rightsData: data,
            progressStatus: data.ProgressStatus || 0,
            receiveTip: data.ReceiveTip || '该券每人每月限领1次，请在有效期内使用',
            loading: false,
          })
        } else {
          this.setData({
            loading: false,
            errorMsg: res.d.msg || '加载失败',
          })
        }
      } catch (error) {
        console.error('加载权益详情失败:', error)
        this.setData({ loading: false })
      }
    },

    /**
     * 点击领券按钮，弹出确认弹窗
     */
    onCouponClick () {
      const item = this.data.rightsData
      if (!item) return
      if (this.data.progressStatus !== 1) return
      this.setData({ showConfirm: true })
    },

    /**
     * 关闭确认弹窗
     */
    closeConfirm () {
      this.setData({ showConfirm: false })
    },

    /**
     * 确认领取
     */
    async doReceive () {
      this.setData({ showConfirm: false })
      const item = this.data.rightsData
      if (!item) return
      this.data.currentItem = item
      if (item.Type === 1) {
        await this.getTicket()
      } else {
        this.receiveCoupon()
      }
    },

    /**
     * 领取优惠券
     * @param {string} openId - 用户openId
     */
    async receiveCoupon (openId) {
      try {
        const res = await receiveCoupon({
          RightsId: this.data.rightsData.Id,
          OpenId: openId || '',
          MiniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        })

        const { bizCode, msg } = res.d || {}

        this.setData({
          showSuccess: true,
          type: bizCode === 1 ? 'success' : 'error',
          errorMsg: msg || '兑换失败',
        })
      } catch (error) {
        this.setData({
          showSuccess: true,
          type: 'error',
          errorMsg: (error && error.d && error.d.msg) || '',
        })
      }
    },

    /**
     * 获取ticket并领取优惠券（type为1时使用）
     */
    getTicket () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      if (!this.data.userInfo.CardNo) {
        common.goRoutePage(`${this.data.obcUrl}?redirectUrl=${encodeURIComponent(this.pageUrl)}`, 'redirectTo')
        return
      }
      const {mallId, appId} = getApp().globalData

      getTicket({
        AppId: appId,
      }).then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const {data: {openId, ...data}} = res.d
        if (openId) {
          this.receiveCoupon(openId)
          return
        }
        const pathParams = Array.from(Object.keys(data)).sort().reduce((res, n, i) => `${res}${i !== 0 ? '&' : ''}${n}=${data[n]}`, '')
        wx.navigateToMiniProgram({
          appId: mallId === 11572 ? 'wx83d57bea33b0e894' : 'wxb06799d602699f3e',
          path: `/tpjump/pages/openid?${pathParams}`,
          envVersion: wx.getAccountInfoSync().miniProgram.envVersion === 'release' ? 'release' : 'trial',
          success () {
            // 打开成功
          },
        })
      })
    },

    /**
     * 关闭弹窗
     */
    closeHandler () {
      this.setData({
        showSuccess: false,
      })
    },
  })
)
