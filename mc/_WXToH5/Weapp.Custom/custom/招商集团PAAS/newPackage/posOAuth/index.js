import master from '../../utils/app/master'
import common from '../../utils/common'
import { liteAppCheckIsUserAuthored, liteAppOAuthGetTicket } from '../../extra/apis/liteApp'
import { getOAuthConfig } from './oAuthConfig'

Page(
  master.build({
    data: {
      callbackUrl: '',
      APPID: '',
      PublicKey: '',
      step: 1, // 1: 授权确认，2: 授权完成
      btnConfirmText: '同意授权并继续',
      btnCancelText: '我不同意授权',
      ticket: '',
      mallName: '',
      mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
      devName:'',
      devLogo: 'https://i1.mallcoo.cn/sp_mall/66n4656d-54a9-49d7-bd9a-77f10ff1a243.png',
    },
    onLoad (options) {
      // this.getMall()
      const { callbackUrl } = options
      if (!callbackUrl) {
        common.showToast('参数错误')
        setTimeout(() => {
          common.goHomePage()
        }, 1500)
        return
      }
      this.setData({ callbackUrl: decodeURIComponent(callbackUrl) })

      // 根据 mallId 获取 OAuth 配置
      const mallId = getApp().globalData.mallId
      const oAuthInfo = getOAuthConfig(mallId)
      this.setData({
        APPID: oAuthInfo.AppID,
        PublicKey: oAuthInfo.PublicKey,
      })

      // this.getIsAuth()
      this.oauthConfirm()
    },
    async getIsAuth () {
      // 检查是否已授权
      const res = await liteAppCheckIsUserAuthored({
        AppID: this.data.APPID,
        PublicKey: this.data.PublicKey,
      })

      // 设置开发者信息
      this.setData({
        devName: res.d?.DevName || 'POS系统',
        devLogo: res.d?.DevLogo || 'https://i1.mallcoo.cn/sp_mall/66n4656d-54a9-49d7-bd9a-77f10ff1a243.png',
      })

    },
    
    async handleOAuth () {
      try {
        const res = await liteAppOAuthGetTicket({ AppID: this.data.APPID, PublicKey: this.data.PublicKey })
        if (!res.d?.Ticket) {
          // 未授权，显示授权界面
          this.setData({
            step: 1,
          })
          return
        }

        // 已授权，直接跳转
        this.setData({
          ticket: res.d.Ticket,
          step: 2,
          btnConfirmText: '继续',
          btnCancelText: '',
        })
      } catch (error) {
        console.error('检查授权失败:', error)
        common.showToast('检查授权失败')
      }
    },

    // 同意授权
    oauthConfirm () {
      liteAppOAuthGetTicket({
        AppID: this.data.APPID,
        PublicKey: this.data.PublicKey,
      }).then(res => {
        if (!res.d?.Ticket) {
          common.showToast('授权失败')
          return
        }
        this.jumpToH5(res.d.Ticket)

        // this.setData({
        //   ticket: res.d.Ticket,
        //   step: 2,
        //   btnConfirmText: '继续',
        //   btnCancelText: '',
        // })
      }).catch(error => {
        console.error('授权失败:', error)
        common.showToast('授权失败')
      })
    },

    // 不同意授权
    oauthCancel () {
      wx.navigateBack({ delta: 1 })
    },

    // 获取商场信息
    getMall () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/home/mall/get`,
        { ID: getApp().globalData.mallId },
        {
          successCallback: (res) =>{
            this.setData({
              mallName: res.d?.Name || '商场',
              mallLogo: res.d?.Logo ? common.formatImgUrl(res.d.Logo) : 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
            })
          },
          errorCallback (err) {
            console.log(err)
          },
        }
      )
    },

    // 跳转到 H5 页面
    jumpToH5 (ticket) {
      // const ticket = this.data.ticket
      const url = this.data.callbackUrl

      // 处理 URL 中包含 hash 的情况
      let baseUrl = url
      let hash = ''

      const hashIndex = url.indexOf('#')
      if (hashIndex !== -1) {
        baseUrl = url.substring(0, hashIndex)
        hash = url.substring(hashIndex)
      }

      // 判断 H5 链接是否已有参数
      const separator = baseUrl.includes('?') ? '&' : '?'
      const finalUrl = `${baseUrl}${separator}ticket=${ticket}&mallId=${getApp().globalData.mallId}${hash}`

      // 跳转到 H5 页面
      common.goRoutePage(finalUrl, 'redirectTo')
    },
  })
)