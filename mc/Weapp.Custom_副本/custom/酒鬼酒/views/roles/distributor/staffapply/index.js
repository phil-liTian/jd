// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      udata: {
        depositAmt: 0,
        auditStatus: 0,
        remark: '',
        upgradeIntro: '',
        paystatus: 2,
        tit: '分享官',
        evSwitch: 1,// 是否需要关注企业微信 1| 开启 2| 关闭
        isdisabled: false,
        statusName: '立即申请成为分享官',
        showMoeny: true,

      },
      udataCopy: {},
      superInviteCode: '',// 上级邀请码
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        superInviteCode: options?.code || '',
      })
    },
    getdata() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/config`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d && res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res?.d?.data
              this.setData({
                ['udata.depositAmt']: result.depositAmt,
                ['udata.upgradeIntro']: common.formatRichText(result.upgradeIntro),
                ['udata.auditSwitch']: result.auditSwitch,
                ['udata.evSwitch']: result.evSwitch,
                ['udata.evBusinessConfigId']: result.evBusinessConfigId,
              })
              this.setData({
                udataCopy: this.data.udata,
              })
            }
          },
        }
      )
    },

    // 确定申请
    applyAgent() {
      const gourl = `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index?applystatus=success`
      let url = `${getApp().globalData.domain}api/distribution/staff/apply/toDistributor`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              common.goRoutePage(gourl, 'reLaunch')
            } else {
              common.showToast(res?.d?.msg || '申请失败')
            }
          },
          errorCallback: err => {
            common.showToast(err?.d?.msg || '申请失败')
          },
        }
      )

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {

      if (!common.isLogin()) {
        const urln = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index?code=${this.data.superInviteCode}`
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(urln)}`
        )
      } else {
        this.getdata()
      }

    },
  })
)
