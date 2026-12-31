const master = require('../../utils/app/master.js')
const common = require('../../utils/common')
import { getUserAndMallCard, getModulesByName } from '../../extra/apis/common'
import { getUserPickupTasks, pickupTask, getWeRunData, receivePoints, totalAwardRecord } from '../../extra/apis/lowCarbon'

function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    lowCarbonIndexUrl: `${domain}a/custom/${mallId}/lowCarbon/index`,
  }
}

Page(
  master.build({
    data: {
      ...setUrl(),
      modalData: {
        text: '',
        type: 1, 
      },
      isShowModal: false,
      userInfo: {},
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      showSharePopup: false,
      isShowRulePanel: false,
      point: 0,
      jifen: getApp().globalData.jifen,
    },
    onShow () {
      common.isLogin() && this.getUserSetting(false)
    },
    onLoad () {
      const isLogin = common.isLogin()
      isLogin && this.getUserInfo()
      if (!isLogin) {
        this.getModulesByName()
        return
      }
      this.totalAwardRecord()
      Promise.all([this.getModulesByName(), this.getUserPickupTasks()]).then(() => {
        const { authList, taskList } = this.data
        this.setData({
          taskList: taskList?.map(n => {
            const fundItem = authList?.find(m => m.taskType === 2 - n.isWeRun)
            return {
              ...n,
              ...fundItem,
            }
          }),
        })
      })
    },
    /* 查询积分 */
    totalAwardRecord () {
      totalAwardRecord().then(res => {
        if (!res?.d?.data) {
          return
        }
        this.setData({
          totalValue: res.d.data,
        })
      })
    },
    getUserSetting () {
      wx.getSetting({
        success: res => {
          if (res.authSetting['scope.werun']) {
            this.setData({
              weRunAuth: true,
            })
            this.getWeRunData()
          }
        },
      })
    },
    /*  */
    getPoint (e) {
      const { index } = e.currentTarget.dataset
      const { taskList } = this.data
      const item = taskList[index]
      receivePoints({ taskType: item.taskType }).then(res => {
        if (!res?.d?.bizCode) {
          this.setData({
            isShowModal: true,
            modalData: {
              text: '对不起，您7日内尚无低碳积分奖励可领！',
              type: 2,
              confirmBtnText: '我知道了',
            },
          })
          return
        }
        this.setData({
          isShowModal: true,
          modalData: {
            text: '恭喜您，成功领取奖励！',
            type: 2,
            confirmBtnText: '明天再来',
          },
        })
        this.getUserPickupTasks(true)
        this.totalAwardRecord()
      })
    },
    /* 主动授权 */
    confirmAuth () {
      wx.showModal({
        title: '提示',
        content: '您未开启微信运动的权限，请点击确定去开启权限.',
        success: res => {
          res.confirm && // 用户点击拒绝授权，跳转到设置页，引导用户授权
            wx.openSetting({
              success: () => {
                wx.authorize({
                  scope: 'scope.werun',
                })
              },
            })
        },
      })
    },
    getWeRunData (needConfirmAuth = true) {
      wx.login({
        success: e => {
          const { code } = e
          wx.getWeRunData({
            success:  data => {
              const { encryptedData, iv } = data
              const { appId } = getApp().globalData
              getWeRunData({
                appId,
                encryptedData,
                iv,
                code,
              }).then(res => {
                if (!res?.d?.data) {
                  return
                }
                this.setData({
                  weRunData: res.d.data,
                })
              })
              this.setData({
                weRunAuth: true,
              })
            },
            fail: (e) => {
              console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
              /* 主动授权 */
              needConfirmAuth && this.confirmAuth()
            },
          })
        },
        fail (error) {
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', error)
        },
      })
    },
    async getUserPickupTasks (updateTaskList) {
      return await getUserPickupTasks().then(res => {
        if (!res.d.data) {
          return
        }
        if (updateTaskList) {
          const authList = res.d.data
          const { taskList } = this.data
          this.setData({
            taskList: taskList.map(n => {
              const fundItem = authList?.find(m => m.taskType === 2 - n.isWeRun)
              return {
                ...n,
                ...fundItem,
              }
            }),
          })

          return
        }
        this.setData({
          authList: res.d.data,
        })
      })
    },
    async getModulesByName () {
      return await getModulesByName({
        configNo: 'greenLowCarbon',
      }).then(res => {
        if (!res.d.data) {
          return
        }
        let taskList = []
        let adInfo = {}
        let ruleText = ''
        res.d.data?.forEach(n => {
          if (n.moduleId === 'module1') {
            taskList = n.elementList?.map((n = {}) => {
              const { property } = n
              return {
                icon: property?.icon?.value,
                title: property?.title?.value,
                desc: property?.desc?.value,
                isWeRun: property?.isWeRun?.value === '1',
                isOpen: property?.isOpen?.value === '1',
                bonus: property?.bonus?.value,
                value: property?.value?.value,
              }
            })
          }
          if (n.moduleId === 'module3') {
            ruleText = n.elementList?.[0]?.property?.rule?.value
          }
          if (n.moduleId === 'module2') {
            const adItem = n.elementList?.[0] || {}
            adInfo = {
              image: adItem?.property?.image?.value,
              url: adItem?.linkConfig?.url,
            }
          }
        })
        this.setData({
          taskList,
          adInfo,
          ruleText,
        })
      })
    },
    /* 微信运动授权 */
    authHandler (e) {
      /* 未登录 */
      if (!common.isLogin()) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '成为会员可赚取低碳积分',
            type: 3,
            confirmBtnText: '立即免费注册',
            cancelBtnText: '再想想',
          },
        })
        return
      }

      const { index } = e.currentTarget.dataset
      const item = this.data.taskList[index]
      if (item.taskType === 1) {
        if(this.data.weRunAuth) {
          pickupTask({ taskType: item.taskType }).then(res => {
            if (!res?.d?.data) {
              return
            }
            this.getUserPickupTasks(true)
          })
        }else{
          this.getWeRunData()
        }
       
        return
      }
      this.setData({
        isShowModal: true,
        modalData: {
          text: '我们将在会员光顾静安PAC享用停车费权益时自动识别新能源车。驾驶新能源车在静安PAC消费并为该会员账户累积消费积分，可另获25绿色积分奖励。',
          type: 1,
          confirmBtnText: '知道了',
        },
      })
    },
    confirmHandler () {
      const {
        modalData: { type },
        lowCarbonIndexUrl,
      } = this.data
      if (type === 1) {
        pickupTask({ taskType: 2 }).then(() => {
          this.getUserPickupTasks(true)
          this.closePanel()
        })
      }
      /* 关闭弹窗 */
      if (type === 2) {
        this.closePanel()
      }
      /* 登录 */
      if (type === 3) {
        common.goAuthPage(lowCarbonIndexUrl)
      }
    },
    shareFriendCircle () {
      this.setData({
        showFriendCircleTip: true,
        showSharePopup: false,
      })
    },
    getUserInfo () {
      if (this.data.getUserInfoPromise) {
        return
      }
      this.data.getUserInfoPromise = getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
    },
    closeShareFriendCircle () {
      this.setData({
        showFriendCircleTip: false,
      })
    },
    onShareAppMessage () {
      return {
        ...this.data.shareData,
        title: '参与静安PAC低碳互动，赢积分奖励！',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/71b0x264-cb92-4e86-bdc6-aa6b591cbc64.jpg',
      }
    },
    onShareTimeline () {
      return {
        title: '参与静安PAC低碳互动，赢积分奖励！',
        ...this.data.shareData,
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/71b0x264-cb92-4e86-bdc6-aa6b591cbc64.jpg',
      }
    },
    showRulePanelHandler () {
      this.setData({
        isShowRulePanel: true,
      })
    },
    showSharePopupHandler () {
      this.setData({
        showSharePopup: true,
      })
      wx.showLoading()
      this.createPoster()
    },
    closePoster () {
      this.setData({
        showSharePopup: false,
      })
    },
    closePanel () {
      this.setData({
        showSharePopup: false,
        isShowModal: false,
        isShowRulePanel: false,
      })
    },
  })
)
