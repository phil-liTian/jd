import master from '../../utils/app/master'
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
import {queryMemberHasJoinActivity} from '../../extra/apis/customv3'
import {liteAppOAuthGetTicket} from '../../extra/apis/liteApp'
import {getMallExtentionConfig} from '../../extra/apis/common'
import common from '../../utils/common'
Page(master.build({
  data: {
    cannotJoin: true,
  },
  onShow () {
    this.getData()
    if(common.isLogin()) {
      this.queryMemberHasJoinActivity()

    }
    this.data.getConfigPromise = this.getConfig()
  },
  async getConfig () {
    try{
      const res = await getMallExtentionConfig({
        ConfigKey: 'iTiandi_Brilliant_MemberConfig',
      })
      return JSON.parse(res.d.ConfigValue)
    }catch(e) {
      return {}
    }
  },
  queryMemberHasJoinActivity () {
    queryMemberHasJoinActivity({
      activityId: this.options.activityId,
    }).then(res => {
      this.setData({
        cannotJoin: res.d.data,
      })
    }).catch(() => {
      this.setData({
        cannotJoin: true,
      })
    })

  },
  getData () {
    getDataByTemplate('ltHotalConfig', 'ltHotalConfig', ['desc', 'memberRule', 'activityRule']).then((res) => {
      const configs = res.list[0]
      this.setData({
        configs,
      })

    })
  },
  authProtocol () {
    this.setData({
      isAuth: !this.data.isAuth,
    })
  },
  async upHandler () {
    if(!this.data.isAuth) {
      common.showToast('请先阅读并同意协议')
      return
    }
    const config = await this.data.getConfigPromise
    const {APPID, PublicKey,ltAppId,ltPath} = config
    liteAppOAuthGetTicket({
      AppID: APPID,
      PublicKey: PublicKey,
      
    }).then(res => {

      if(!res.d.Ticket) {
        return
      }
      const {
        miniProgram: { envVersion },
      } = wx.getAccountInfoSync()
      const env = envVersion === 'develop' ? 'trial' : envVersion
      const ticket = res.d.Ticket
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', (`${ltPath}${ticket}`))
      wx.navigateToMiniProgram({
        envVersion: env,
        appId: ltAppId,
        path: `${ltPath}${ticket}`,
        fail (e) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
        },
        success (e){
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
        },
      })
    })
  },
}))
