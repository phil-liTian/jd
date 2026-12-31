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
        auditStatus: '0',
        remark: '',
        upgradeIntro: '',
        paystatus: '',
        tit: '私定官',
      },
      udataCopy: {},
      isShowConfrim: false,
      superInviteCode: '',// 上级邀请码
    },
    handleConfirm() {
      this.setData({
        isShowConfrim: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        superInviteCode: options?.code || '',
      })
      if (!common.isLogin()) {
        const urln = `${getApp().globalData.domain}a/privator/${getApp().globalData.mallId}/apply/index?code=${this.data.superInviteCode}`
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(urln)}`
        )
      } else {
        Promise.all([this.getdata()]).then(() => {
          this.getstatus()
        })
      }
    },
    getdata() {
      let url = `${getApp().globalData.domain}api/distribution/privator/config`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d && res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res?.d?.data
              this.setData({
                ['udata.depositAmt']: result.depositAmt,
                ['udata.upgradeIntro']: result.upgradeIntro,
                ['udata.auditSwitch']: result.auditSwitch,
              })
            }
          },
        }
      )
    },
    getstatus() {
      let url = `${getApp().globalData.domain}api/distribution/privator/apply/detail`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            let auditStatus = 0
            let statusName = ''
            let showBuyCount = false
            let isdisabled = false
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              auditStatus = res.d.data.auditStatus
              showBuyCount = false
              this.setData({
                ['udata.remark']: res.d.data.remark,
                ['udata.paystatus']: res.d.data.payInfo?.status,
              })
              if (res.d.data.payInfo?.status) {
                isdisabled = true
                statusName = '已申请通过'
              }
            } else if (res?.d?.bizCode === 1101) {
              isdisabled = true
              statusName = '立即申请成为私定官'
              this.setData({
                isShowConfrim: true,
              })
            }
            if (auditStatus === 0 || auditStatus === 4) {
              statusName = '立即申请成为私定官'
              showBuyCount = true
            } else if (auditStatus === 1) {
              if (res.d?.data?.payInfo?.status === 1 && res.d?.data?.applyWay === 2) {
                // 申请过待支付
                statusName = '立即申请成为私定官'
              } else {
                statusName = '平台审核中'
              }
            } else if (auditStatus === 3) {
              statusName = '平台审核驳回,重新提交'
            }
            this.setData({
              ['udata.auditStatus']: auditStatus,
              ['udata.showBuyCount']: showBuyCount,
              ['udata.statusName']: statusName,
              ['udata.isdisabled']: isdisabled,
            })
            this.setData({
              udataCopy: { ...this.data.udata },
            })
          },
        }
      )
    },
    applyAgent() {

      const url = `${getApp().globalData.domain}a/privator/${getApp().globalData.mallId}/outhreal/index?code=${this.data.superInviteCode}`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {


    },
  })
)
