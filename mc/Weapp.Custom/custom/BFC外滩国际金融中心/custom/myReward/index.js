const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      rewardTypes: {
        1: {
          name: '积分奖励',
          icon: 'https://i1.mallcoo.cn/sp_mall/6eu3f600-b978-4763-87fb-5743970271a3.png',
          iconHL: 'https://i1.mallcoo.cn/sp_mall/67u0f333-970a-4225-a77a-038afab1eb1a.png'
        },
        2: {
          name: '优惠券',
          icon: 'https://i1.mallcoo.cn/sp_mall/6buafb63-dd92-48db-b1b2-e393f6234019.png',
          iconHL: 'https://i1.mallcoo.cn/sp_mall/66ubfd11-f637-4402-829e-6e00f5f2ab57.png'
        },
        3: {
          name: '抽奖活动',
          icon: 'https://i1.mallcoo.cn/sp_mall/61u0fb31-fe6c-4b00-8ab0-325f7047f91d.png',
          iconHL: 'https://i1.mallcoo.cn/sp_mall/68ubf42e-5582-4f05-b372-2dd336af6199.png'
        }
      },
      isShowPop: false, // 显示奖励弹窗
      rewardList: [],
      loadFinish: false, // 奖励列表是否加载完成
      pageIndex: 1,
      choosedReward: null // 选奖励选中奖励obj
    },

    onLoad: function () {
      this.getRewardList()
    },

    onReachBottom: function () {
      if (!this.data.loadFinish) {
        this.getRewardList()
      }
    },

    // 获取奖励列表
    getRewardList (reset) {
      let { rewardList, loadFinish, pageIndex } = this.data
      const postData = {
        MallID: app.globalData.mallId,
        UID: common.getUid(),
        PageIndex: pageIndex
      }

      const api = `${app.globalData.domain}api/custom/MemberQuest/GetRewardList`
      common.invokeAPI(api, postData, {
        isShowLoading: true,
        successCallback: (res) => {
          let list = res.d

          if (reset) { // reset重置数据
            rewardList = [],
            loadFinish = false,
            pageIndex = 1
          }

          list.forEach(item => {
            if (item.IsUserSelectReward) {
              const rewardInfo = item.RewardInfos
              if (rewardInfo && rewardInfo.length > 0) { // 处理奖励字段展示
                rewardInfo.forEach(rewardItem => {
                  rewardItem.rewardName = ''
                  if (rewardItem.Type === 1) {
                    rewardItem.rewardName = `${rewardItem.Bonus}积分`
                  } else if (rewardItem.Type === 2 && rewardItem.Coupons && rewardItem.Coupons.length > 0) {
                    rewardItem.Coupons.forEach(coupon => {
                      rewardItem.rewardName += `${coupon.Name} `
                      if (!coupon.IsInStock) { // 判断券是否有库存
                        rewardItem.noStock = true
                      }
                    })
                  } else if (rewardItem.Type === 3 && rewardItem.Games && rewardItem.Games.length > 0) {
                    rewardItem.Games.forEach(game => {
                      rewardItem.rewardName += `${game.Name} `
                    })
                    if (rewardItem.IsSelect) {
                      item.RewardedID = rewardItem.Games[0].ID // 提取选择抽奖活动时的抽奖ID 默认只允许配置一个抽奖活动
                    }
                  }

                  if (item.IsRewarded && rewardItem.IsSelect) { // 获取奖励已领取时用户选中的奖励
                    item.RewardedName = rewardItem.rewardName
                    item.RewardedType = rewardItem.Type
                  }
                })
              }
            }
          })

          rewardList = rewardList.concat(list)
          if (res.c <= rewardList.length) {
            loadFinish = true
          } else {
            pageIndex += 1
          }
          this.setData({
            rewardList,
            loadFinish,
            pageIndex
          })
        },
        errorCallback: (err) => {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    // 选择奖励
    chooseReward (e) {
      const type = e.currentTarget.dataset.rewardtype
      const index = e.currentTarget.dataset.index
      this.setData({
        ['choosedReward.RewardType']: type,
        ['choosedReward.index']: index
      })
    },

    // 展示奖励浮层
    showReward (e) {
      const reward = e.currentTarget.dataset.reward
      const id = e.currentTarget.dataset.rewardid
      this.setData({
        isShowPop: true,
        rewardInfos: reward,
        ['choosedReward.RewardId']: id
      })
    },

    // 关闭奖励浮层
    closeReward () {
      this.setData({
        isShowPop: false,
        choosedReward: null
      })
    },

    // 确认奖励
    confirmReward () {
      const _this = this
      const postData = {
        MallID: app.globalData.mallId,
        UID: common.getUid(),
        RewardID: _this.data.choosedReward.RewardId,
        RewardType: _this.data.choosedReward.RewardType
      }
      const api = `${app.globalData.domain}api/custom/MemberQuest/ReceiveQuestClearReward`
      common.invokeAPI(api, postData, {
        successCallback (res) {
          _this.closeReward()
          common.showToast('领取成功')
          _this.getRewardList(true)
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    // 去抽奖
    goGamePage (e) {
      const id = e.currentTarget.dataset.gameid
      const url = `${app.globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${id}`
      common.goRoutePage(url)
    },

    // 去任务页面
    goTaskPage () {
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/bfc/GetRewardlist`
      common.goRoutePage(url)
    }
  })
)