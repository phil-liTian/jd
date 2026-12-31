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
        tit: '分享官',
        evSwitch: 1, // 是否需要关注企业微信 1| 开启 2| 关闭
      },
      udataCopy: {},
      showConfrim: {
        showOneBtn: false,
        showTwoBtn: false,
        confirmBtnText: '知道了',
        cancelBtnText: '再想想',
        type: 0, // 0，1申请成功
      },
      superInviteCode: '', // 上级邀请码
    },
    handleCancle() {
      this.setData({
        ['showConfrim.showOneBtn']: false,
      })
      // 我的钱包
      if (this.data.showConfrim.type === 1) {
        let url = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/mywallet/index`
        common.goRoutePage(url, 'reLaunch')
      }
    },
    handleConfirm1() {
      this.setData({
        ['showConfrim.showOneBtn']: false,
      })
      if (this.data.udata.auditStatus === 3) {
        let url = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/outhreal/index?code=${this.data.superInviteCode}`
        common.goRoutePage(`${url}&status=3&type=2&auditSwitch=${this.data.udata.auditSwitch}`, 'reLaunch')
      }
      // 我的钱包
      if (this.data.showConfrim.type === 1) {
        let url = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/mywallet/index`
        common.goRoutePage(url, 'reLaunch')
      }
      // 其他角色弹框体时候返回上一页
      if (this.data.udata.auditStatus === -1) {
        if (getCurrentPages().length == 1) {
          // 说明当前是第一页
          common.goHomePage('reLaunch')
        } else {
          wx.navigateBack()
        }
      }
    },
    handleConfirm() {
      this.setData({
        ['showConfrim.showOneBtn']: false,
        ['showConfrim.showTwoBtn']: false,
      })
      if (this.data.udata.auditStatus === 1) {
        if (this.data.udata.paystatus !== 1 && this.data.udata.paystatus !== 2) {
          this.cancelapply()
        }
      }
      // 去推广
      if (this.data.showConfrim.type === 1) {
        let url = `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index`
        common.goRoutePage(url, 'reLaunch')
      }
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
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res?.d?.data
              this.setData({
                ['udata.depositAmt']: result.depositAmt,
                ['udata.upgradeIntro']: common.formatRichText(result.upgradeIntro),
                ['udata.auditSwitch']: result.auditSwitch,
                ['udata.evSwitch']: result.evSwitch,
                ['udata.evBusinessConfigId']: result.evBusinessConfigId,
              })
              this.getstatus()
            }
          },
        },
      )
    },
    getstatus() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/apply/detail`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            let auditStatus = 0
            let statusName = ''
            let showBuyCount = false
            let isdisabled = false
            let remark = ''
            let showMoeny = false
            let paystatus = 0
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              auditStatus = res.d.data.auditStatus
              showBuyCount = false
              remark = res.d.data.remark
              showMoeny = false
              paystatus = res.d.data.payInfo.status
              if (res.d.data.payInfo?.status === 2) {
                isdisabled = true
                statusName = '已申请通过'
                if (auditStatus === 2) {
                  this.setData({
                    ['showConfrim.showTwoBtn']: true,
                    ['showConfrim.type']: 1,
                    ['showConfrim.confirmBtnText']: '去推广',
                    ['showConfrim.cancelBtnText']: '我的券包',
                  })
                } else {
                  // 需要审核
                  if (this.data.udata.auditSwitch === 1) {
                    this.setData({
                      ['showConfrim.showOneBtn']: true,
                    })
                  } else {
                    this.setData({
                      ['showConfrim.showOneBtn']: true,
                      ['showConfrim.confirmBtnText']: '知道了',
                    })
                  }
                }
              }
            } else if (res?.d?.bizCode === 1101) {
              isdisabled = true
              statusName = '立即申请成为分享官'
              showMoeny = true
              auditStatus = -1
              this.setData({
                ['showConfrim.showOneBtn']: true,
                ['showConfrim.confirmBtnText']: '知道了',
              })
            } else {
              auditStatus = 0
            }
            if (auditStatus === 0 || auditStatus === 4) {
              statusName = '立即申请成为分享官'
              showMoeny = true
              showBuyCount = true
            } else if (auditStatus === 1) {
              if (res.d?.data?.payInfo?.status === 1 && res.d?.data?.applyWay === 2) {
                // 申请过待支付
                statusName = '立即申请成为分享官'
                showMoeny = true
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
              ['udata.showMoeny']: showMoeny,
              ['udata.paystatus']: paystatus,
              ['udata.remark']: remark,
            })
            this.setData({
              udataCopy: { ...this.data.udata },
            })
          },
        },
      )
    },
    // 确定申请
    applyAgent() {
      const url = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/outhreal/index?code=${this.data.superInviteCode}&auditSwitch=${
        this.data.udata.auditSwitch
      }`
      if (this.data.udata.isdisabled) return
      if (this.data.udata.auditStatus === 0) {
        common.goRoutePage(`${url}&status=0&type=2`)
      } else if (this.data.udata.auditStatus === 1) {
        if (this.data.udata.paystatus === 1) {
          common.goRoutePage(`${url}&status=4&type=2`)
        } else {
          this.setData({
            ['showConfrim.showTwoBtn']: true,
            ['showConfrim.type']: 0,
            ['showConfrim.cancelBtnText']: '再想想',
          })
        }
      } else if (this.data.udata.auditStatus === 3) {
        // 申请驳回
        this.setData({
          ['showConfrim.showOneBtn']: true,
          ['showConfrim.confirmBtnText']: '重新提交申请',
        })
      } else if (this.data.udata.auditStatus === 4) {
        // 重新申请过跳去分享官实名认证
        common.goRoutePage(`${url}&status=4&type=2`)
      }
    },
    // 取消申请
    cancelapply() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/apply/cancel`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              common.showToast('取消申请成功')
              setTimeout(() => {
                // 重新获取申请状态，状态变更后可重新申请
                this.getstatus()
              }, 1000)
            } else {
              common.showToast(res?.d?.msg || '取消申请失败')
            }
          },
          errorCallback: err => {
            common.showToast(err?.d?.msg || '取消申请失败')
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      if (!common.isLogin()) {
        const urln = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index?code=${this.data.superInviteCode}`
        common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(urln)}`)
      } else {
        this.getdata()
      }
    },
  }),
)
