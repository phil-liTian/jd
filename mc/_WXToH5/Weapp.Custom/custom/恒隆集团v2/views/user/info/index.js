const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
const api = require('../../../utils/config/api')
const siteCommon = require('../../../utils/config/site')
import { getModulesByName } from '../../../extra/apis/common'
Page(
  master.build({
    data: {
      ...(function () {
        const { domain, mallId } = getApp().globalData
        return {
          authSettingManageUrl: `${domain}a/custom/${mallId}/HL/authManage`,
          userSettingManage: `${domain}a/custom/${mallId}/HL/userSettingManage`,
        }
      })(),
      isdialogShow: false, // 删除弹框显示隐藏
    },
    onLoad () {
      this.getTemplateConfig()
    },
    getTemplateConfig () {
      getModulesByName({
        templateName: '跳转链接配置',
      }).then(res => {
        if (!res.d.data) {
          return
        }
        const { elementList } = res.d.data[0] || []
        function getUrl (name) {
          return elementList.find(n => n.name === name)?.linkConfig?.url
        }
        this.setData({
          protocolUrl: getUrl('用户协议'),
        })
      })
    },
    deletap () {
      this.setData({
        isdialogShow: true,
        isShowSecond: true,
        second: 10,
      })
      this.data.setTimeInterval = setInterval(() => {
        this.countDown()
      }, 1000)
    },

    countDown () {
      let { second } = this.data
      if (second > 0) {
        second--
        this.setData({
          second: second,
        })
      } else {
        this.setData({
          isShowSecond: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
    },
    confirmcancel: function () {
      this.setData({
        isdialogShow: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    // 获取用户数据
    loginOut: function () {
      this.setData({
        isdialogShow: true,
      })
    },
    confirmdele: function () {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: common.getWxOpenId() || '',
        MiniOpenID:
          common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`,
        requestData,
        {
          successCallback: function (res) {
            if (res.m === 1) {
              common.removeCookie(siteCommon.Cookie_TokenName)
              common.removeCookie(siteCommon.Cookie_UidName)
              common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
              common.removeCookie(siteCommon.Cookie_Mobile)
              common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
              // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
              common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
              let url = self.data.redirectUrl
                ? self.data.redirectUrl
                : `${self.domain}a/home/${getApp().globalData.mallId}`
              console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', url)
              common.goRoutePage(url, 'reLaunch')
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
            common.showToast(res.e)
          },
        }
      )
    },
    isWithin24Months (date1, date2) {
      const toDate = d => {
        if (!d) return null
        if (d instanceof Date) return d
        return new Date(String(d).replace(/-/g, '/'))
      }
      const a = toDate(date1)
      const b = toDate(date2)
      if (!a || isNaN(a) || !b || isNaN(b)) return false

      const start = a < b ? a : b
      const end = a < b ? b : a

      const limit = new Date(start)
      limit.setMonth(limit.getMonth() + 24)

      return end <= limit
    },
    handlerRoute (res) {
      const { domain, mallId } = getApp().globalData
      let updateMembershipUrl = `${domain}a/user/${mallId}/membership`
      let membershipHistoryUrl = `${domain}a/user/${mallId}/historyUpdate`
      if (!res) {
        common.goRoutePage(updateMembershipUrl)
        return
      }
      // const { ReturnTime, ApplyTime } = res
      // const isAllow = this.isWithin24Months(ApplyTime, ReturnTime)
      if ( res.AuditStatus !== 1) {
        common.goRoutePage(updateMembershipUrl)
      } else {
        common.goRoutePage(membershipHistoryUrl)
      }
    },
    //更改会籍
    updateMembership () {
      // membershipId 
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/HL/GetMembershipChangeInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1) {
              this.handlerRoute(res.d?.data)
            }else{
              common.showToast(res.d.msg)
            }
          },
          errorCallback: res => {
            common.showToast(res.e)
          },
        }
      )
    },
  })
)

// new RegExp()
