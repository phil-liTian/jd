import { getActivity, receiveCoupon,getTicket } from '../../../extra/apis/qmCoupon'
import master from '../../../utils/app/master'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getUserAndMallCard2} from '../../../extra/apis/common'
Page(master.build({
  data: {
    showSuccess: false,
    type: 'error',
    activityId: null,
    detail: null,
    loading: true,
    showConfrim: false,
    ...getPageUrl([
      {
        pre: 'coupon', next: '', name:'coupon',
      },
      {
        pre: 'user', next: 'obc', name:'obc',
      },
    ]),
  },

  onLoad (options) {
    if (options.id) {
      this.setData({
        activityId: Number(options.id),
      })
      this.loadDetail()
    }
  },
  getUserAndMallCard2 () {
    return getUserAndMallCard2().then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
  onShow () {
    const enterOptions = wx.getEnterOptionsSync()
    if (enterOptions && enterOptions.referrerInfo) {
      if (enterOptions.referrerInfo.extraData?.callback) {
        let query =  common.queryStringToObj(enterOptions.referrerInfo.extraData.callback) || {}
        const returnOpenid = query.openid 
        if(returnOpenid) {
          this.handleReceive(returnOpenid)
        }
      }
    }
  },
  closeHandler () {
    this.setData({
      showSuccess: false,
      showConfrim: false,
    })
  },
  // onShareAppMessage () {
  //   return {}
  // },
  confrimHandler () {
    this.getTicket()
    this.closeHandler()
  },
  showConfirmHandler () {
    if(!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.setData({
      showConfrim: true,
    })
  },
  getTicket ()  {
    if(!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    if(!this.data.userInfo.CardNo) {
      common.goRoutePage(`${this.data.obcUrl}?redirectUrl=${encodeURIComponent(this.pageUrl)}`, 'redirectTo')
      return
    }
    const {mallId, appId } = getApp().globalData

    getTicket({
      AppId: appId,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const {data: {openId, ...data}} = res.d
      if(openId) {
        this.handleReceive( openId)
        return
      }
      const pathParams = Array.from(Object.keys(data)).sort().reduce((res, n,i) => `${res}${i !== 0 ? '&' : ''}${n}=${data[n]}`, '')
      wx.navigateToMiniProgram({
        // appId: mallId === 11572 ? 'wx83d57bea33b0e894' : 'wxb06799d602699f3e',
        appId: 'wx83d57bea33b0e894',
        path: `/tpjump/pages/openid?${pathParams}`,
        envVersion: wx.getAccountInfoSync().miniProgram.envVersion === 'release' ? 'release' : 'trial',
        success () {
        // 打开成功
        },
      })
    })
  },
  async loadDetail () {
    try {
      if(common.isLogin()) {
        await this.getUserAndMallCard2()
      }
      const res = await getActivity({
        ActivityPutId: this.data.activityId,
      })
      const { bizCode, data, msg } = res.d || {}
      
      if (bizCode === 1) {
        const {CardTitle} = this.data.userInfo || {}
        this.setData({
          detail: {
            ...data,
          },
          canReceive: !CardTitle || !data.IsCardLevelLimited || data.CardTypeLimit.some(m => m.Title === CardTitle),
          loading: false,
        })
      } else {
        wx.showToast({
          title: msg || '加载失败',
          icon: 'none',
        })
      }
    } catch (error) {
      wx.showToast({
        title: '加载失败',
        icon: 'none',
      })
    }
  },

  async handleReceive (openid) {
    try {
      if(this.data.isLoading) {
        return
      }
      this.data.isLoading = true
      const res  = await receiveCoupon({
        ActivityPutId: this.options.id,
        openid,
        MiniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      })
      const { bizCode,msg } = res.d || {}

      this.setData({
        showSuccess: true,
        type: bizCode === 1 ? 'success' : 'error',
        errorMsg: msg || '兑换失败',
      })

      if (bizCode === 1) {
        // 刷新详情
        this.loadDetail()
        this.getUserAndMallCard2()
      }
    } catch (error) {
    
      this.setData({
        showSuccess: true,
        type: 'error',
        errorMsg: error?.d?.msg || '',
      })
    }
    this.data.isLoading = false
  },
  // openCard () {
  //   wx.openCard({
  //     cardList: [
  //       {  cardId: '119136095583',
  //         code: '119136095583'},
  //     ],
  //     fail (eror){
  //       console.log(eror)
  //     },
  //   })
  // },
}))