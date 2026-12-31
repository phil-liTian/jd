import { getAvailablePrivileges } from '../../apis/user'
import {  getMemberCardConfig } from '../../apis/custom'
import common from '../../../utils/common'
import { getPageObj } from '../../extraUtils/extraUtils'
import { acceptInvite } from '../../apis/customv3'
import { getUserAndMallCard } from '../../../extra/apis/common'
Component({
  properties: {
   
  },
  data: {
    showPopup: false,
  },
  ready () {
    this.getRights()
    const currentPage = getPageObj(-1)
    const { InviteUserId, InviteUserName } = currentPage.options
    this.setData({
      InviteUserId, 
      InviteUserName: decodeURIComponent(InviteUserName || ''), 
    })
    this.setShow()
  },
 
  methods: {
    setShow () {
      const { InviteUserId } = this.data
      if(common.isLogin()) {
        getUserAndMallCard().then( res => {
          if(res.m !== 1) {
            return
          }
          const {CardLevel} = res.d
          if (CardLevel === 1 && InviteUserId) {
            this.setData({
              showPopup: true,
            })
          }
        })

      } else if (InviteUserId){
        this.setData({
          showPopup: true,
        })
      }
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
    acceptHandler () {
      const currentPage = getPageObj(-1)
      const { domain, mallId } = getApp().globalData
      const { InviteUserId, InviteUserName } = this.data
      if(!common.isLogin()) {
        common.goAuthPage(`${domain}a/user/${mallId}/center?InviteUserId=${InviteUserId}&InviteUserName=${encodeURIComponent(InviteUserName)}`)
        return
      }else{
        acceptInvite({
          InviteUserId: currentPage.options.InviteUserId,
        }).then((res) => {
          if(res.d.bizCode === 1) {
            common.showToast('恭喜您成为钻光体验会员')
            this.triggerEvent('refreshUserData')
          }
        })
      }
      this.setData({
        showPopup: false,
      })
    },
    closeHandler () {
      this.setData({
        showPopup: false,
      })
    },
  },
})