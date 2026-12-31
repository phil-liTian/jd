import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import { getInviteTaskDetail, hasHelp, inviteNewHelp, getInvitedUser } from '../apis/index'

Page(master.build({
  behaviors: [styleBehavior],
  data: {
    ...getPageUrl([
      { pre: 'custom', name: 'greenUser', next: 'greenEnergyUser' },
      { pre: 'custom', name: 'greenIndex', next: 'greenEnergyIndex' },
    ]),
    ...(function () {
      return {
        recordList: [{},{},{},{},{}],
      }
    }()),
  },
  autologinCallback () {
    const isLogin = common.isLogin()
    if (isLogin) {
      this.checkBlackList()
    }
  },
  onLoad () {
    this.getThemeConfig(1)
    getInviteTaskDetail().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.setData({
        detail: res.data,
      })
      this.hasHelp()
      this.getInvitedUser()
    })
  },
  getInvitedUser () {
    getInvitedUser({
      inviteUID: this.options.inviteUID,
      id: this.data.detail.id,
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        inviteUserInfo: res.data,
      })
    })
  },
  helpHandler () {
    inviteNewHelp({
      inviteUID: this.options.inviteUID,
      id: this.data.detail.id,
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      const {taskEnergy} = this.data.detail
      if(taskEnergy ) {
        common.showToast(`助力成功，获得${taskEnergy}绿色能量`)
      }else {
        common.showToast('助力成功')
      }
      this.hasHelp(true)
    })
  },
  hasHelp () {
    hasHelp({
      inviteUID: this.options.inviteUID,
      id: this.data.detail.id,
    }, {
      noShowLoading: true,
    }).then(res => {
      this.setData({
        canHelp: res.bizCode === 1 && res.data,
        errorText: res.msg,
      })
    }).catch(res => {
      this.setData({
        canHelp: false,
        errorText: res.msg,
      })
    })
  },
  
}))
