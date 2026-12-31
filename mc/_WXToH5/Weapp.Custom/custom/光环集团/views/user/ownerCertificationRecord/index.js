import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getUserAndMallCard } from '../../../extra/apis/common'
import { getAvailablePrivileges } from '../../../extra/apis/user'
import { getMemberCardConfig } from '../../../extra/apis/custom'
import { getInviteRecord } from '../../../extra/apis/customv3'
import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
Page(master.build({
  data: {
    inviteCount: 0,
    inviteList: [],
    shareData: {},
  },
  autologinCallback () {
    getUserAndMallCard().then(res => {
      if (res.d) {
        this.setData({
          userInfo: res.d,
        })
      }
    })
    this.getRights()
    this.getInviteRecord()
  },
  onLoad () {
    this.getShareConfig()
    this.getConfig()
  },
  getConfig () { 
    getDataByTemplate2('ownerCertificationRightConfig', 'photoConfig', ['topBg']).then(res => {
      this.setData({
        topBg: common.formatImgUrl(res?.list?.[0]?.topBg,null, null, 1, 100, '_raw'),
      })
    })
  },
  getShareConfig () {
    getDataByTemplate2('ownerCertificationRightConfig', 'shareConfig', ['title', 'image']).then(res => {
      this.setData({
        shareData: res?.list?.[0] || {},
      })
    })
  },
  async getRights () {
    const res = await getMemberCardConfig()
    if (res.m !== 1) {
      return
    }
    const cardList = res.d
    const level2Config = cardList.find(n => n.CardLevel === 2)
    if (!level2Config) {
      return
    }
    getAvailablePrivileges({
      MemberCardConfigID: level2Config.ID,
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setData({
        rightList: res.d.data?.map(n => ({
          ...n,
        })),
      })
    })
  },
  getInviteRecord () {
    getInviteRecord().then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      const { totalCount, data } = res.d.data
      this.setData({
        inviteCount: totalCount,
        inviteList: data,
      })
    })
  },
  onShareAppMessage () {
    const { domain, mallId } = getApp().globalData
    const { userInfo: { NickName }, shareData } = this.data
    const uid = common.getUid()
    console.log(common.getShareUrl(`${domain}a/user/${mallId}/center?InviteUserId=${uid}&InviteUserName=${encodeURIComponent(NickName)}`))
    return {
      title: shareData.title,
      path: common.getShareUrl(`${domain}a/user/${mallId}/center?InviteUserId=${uid}&InviteUserName=${encodeURIComponent(NickName)}`),
      imageUrl: common.formatImgUrl(shareData.image),
    }
  },
}))