const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      taskList: []
    },

    onLoad: function () {
      this.getTaskList()
    },

    onShow: function () {
      this.getTaskList()
    },

    // 获取任务列表
    getTaskList () {
      const _this = this
      const postData = {
        MallID: app.globalData.mallId,
        UID: common.getUid()
      }

      const api = `${app.globalData.domain}api/custom/MemberQuest/GetQuestListV3`
      common.invokeAPI(api, postData, {
        isShowLoading: true,
        successCallback (res) {
          /**
           * IsClear 是否已完成
           * QuestType 任务类型 1:永久 2:周期 3:限时
           * QuestClearType 任务消耗类型 1:次数 2:金额
           * rewardItem {
           *   Type 奖励类型 1:积分 2:券 3:抽奖机会
           * }
           */
          const list = res.d
          list.forEach(item => {
            item.drawerTogger = true // 展开收起标示

            if (item.QuestClearType === 1) { // 次数任务计算rate
              const rate = ((item.ConsumeNum / item.QuestConsumeNum) * 100).toFixed(0)
              item.rate = `${rate > 100 ? 100 : rate}%`
            } else if (item.QuestClearType === 2) { // 金额任务计算rate
              const rate = ((item.Amount / item.QuestAmount) * 100).toFixed(0)
              item.rate = `${rate > 100 ? 100 : rate}%`
            }
            
            if (item.IsUserSelectReward) { // 是否为用户自选奖励
              const rewardList = item.RewardInfos
              if (rewardList && rewardList.length > 0) { // 处理奖励字段展示
                rewardList.forEach(rewardItem => {
                  rewardItem.rewardName = ''
                  if (rewardItem.Type === 1) {
                    rewardItem.rewardName = `${rewardItem.Bonus}积分`
                  } else if (rewardItem.Type === 2 && rewardItem.Coupons && rewardItem.Coupons.length > 0) {
                    rewardItem.Coupons.forEach(coupon => {
                      rewardItem.rewardName += `${coupon.Name} `
                    })
                  } else if (rewardItem.Type === 3 && rewardItem.Games && rewardItem.Games.length > 0) {
                    rewardItem.Games.forEach(game => {
                      rewardItem.rewardName += `${game.Name} `
                    })
                  }

                  if (item.IsClear && rewardItem.IsSelect) { // 获取奖励已领取时用户选中的奖励
                    item.RewardedName = rewardItem.rewardName
                    // item.RewardedType = rewardItem.Type
                  }
                })
              }
            }
          })
          console.log('taskList', list)
          _this.setData({
            taskList: list
          })
        },

        errorCallback (err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    goMyReward () {
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/bfc/myReward`
      common.goRoutePage(url)
    },

    // 活动详情展开收起
    handleDrawer (e) {
      const index = e.currentTarget.dataset.index
      this.setData({
        [`taskList[${index}].drawerTogger`]: !this.data.taskList[index].drawerTogger
      })
    }
  })
)