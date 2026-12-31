
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js');
const { requestSubscribeMessageByMsgkey } = require('../../utils/page/msgTemplate')
const { msgKeyConfig } = require("../../utils/config/msg")

Component({
  data: {
    missionGroupID: '',
    missionGroupIcon: '',
    missionGroupName: '',
    missionList: [],
    showMedal: false,
    moreUrl: getApp().globalData.domain+'a/medal/'+getApp().globalData.mallId+'/MissionList',
    isDialogShow: false,
    dialogTitle: '',
    dialogContent: '',
    subscribeMessageConfig: [
      {
        msgkey: 1300,
        template: null,
      },
      {
        msgkey: 1301,
        template: null,
      },
    ],
  },
  methods: {
    getTaskList() {
      const _this = this
      common.invokeAPI(api.ApiRoutUrl_Medal+'missionGroup/getListByUserId', {mallId: getApp().globalData.mallId}, {
        successCallback: (res) => {
          if(res.m === 1 && res?.d?.length) {
            const list = res.d
            if(list?.length) {
              const missionList = list.reduce((a, b) => a.concat(b.missionList), [])
              _this.setData({
                missionList: missionList && missionList.length ? missionList.slice(0, 3).map(m => {
                  if(m.photo) {
                    m.photo = common.formatImgUrl(m.photo, 100, 100, 0, 100, '_raw')
                  }else {
                    m.photo = 'https://i1.mallcoo.cn/sp_mall/65ua84b2-8cb4-427b-abf1-e16f28d0f5ba.png'
                  }
                  if(m.progressCount && m.targetCount) {
                    m.process = m.progressCount > m.targetCount ? 100 : Math.floor((m.progressCount/m.targetCount)*100)
                  }else {
                    m.process = 0
                  }
                  switch (m.missionStatus) {
                    case 1:
                      //未开始
                      m.missionStatusStr = "未开始"
                      m.missionStatusCss = 'grey'
                      break
                    case 2:
                      //未完成
                      m.missionStatusStr = "未完成"
                      m.missionStatusCss = 'blue'
                      break
                    case 3:
                      //去完成
                      m.missionStatusStr = "去完成>"
                      m.missionStatusCss = 'blue'
                      break
                    case 4:
                      //领取奖励
                      m.missionStatusStr = "领取奖励"
                      break
                    case 5:
                      //已领取
                      m.missionStatusStr = "已领取"
                      m.missionStatusCss = 'received'
                      break
                    case 6:
                      //已结束
                      m.missionStatusStr = "已结束"
                      m.missionStatusCss = 'grey'
                      break
                    case 7:
                      //为满足参与条件
                      m.missionStatusStr = "条件未满足"
                      m.missionStatusCss = 'grey'
                      break
                    case 8:
                      //已完成
                      m.missionStatusStr = "已完成"
                      m.missionStatusCss = 'blue received'
                      break
                  }
                  return m
                }) : [],
                showMedal: true
              })
            }
            
          }else {
            _this.setData({ showMeda: false })
          }
        }
      })
    },

    receivePrize: function (id, index) {
      let self = this;
      var postData = {
        mallId: getApp().globalData.mallId,
        missionId: id,
      }
      wx.showLoading({
        title: '领取中',
        mask: true
      })
      common.invokeAPI(api.ApiRoutUrl_Medal + 'mission/receivePrize', postData, {
        successCallback: function (res) {
          wx.hideLoading();
          if (res.d) {
            let list = self.data.missionList
            list[index].missionStatus = 5
            list[index].missionStatusStr = '已领取'
            list[index].missionStatusCss = 'received'
  
            self.setData({
              isDialogShow: true,
              dialogTitle: '恭喜您',
              dialogContent: '奖励领取成功，请注意查收',
              missionList: list
            })
          } else {
            self.setData({
              isDialogShow: true,
              dialogTitle: '很抱歉',
              dialogContent: '您来晚了，奖励已发放完'
            })
          }
        },
        errorCallback: function (res) {
          wx.hideLoading();
          common.showToast(res.e)
        }
      });
    },
    async goRouteTo(e) {
      const self = this
      console.log(self.data)
      const { status, id, index, url } = e.currentTarget.dataset
      if (status == 4) {
        await requestSubscribeMessageByMsgkey({msgkey: 1301}, self)
        this.receivePrize(id, index)
        return
      }
      if (url) {
        common.goRoutePage(url)
      }
    },
    async getMessageTemplate() {
      const _page = this
      let subscribeMessageConfig = _page.data.subscribeMessageConfig
      if (subscribeMessageConfig?.length) {
        let targetData = JSON.parse(JSON.stringify(subscribeMessageConfig))
        for (let i = 0; i < targetData.length; i++) {
          const { moduleLabel, nodeLabel } = msgKeyConfig.find(item => item.key == targetData[i].msgkey).value // 匹配业务节点
          let res = await _page.getMsgTemplate({
            mallId: getApp().globalData.mallId,
            appId: getApp().globalData.appId,
            source: 2,
            moduleLabel,
            nodeLabel,
          })
          if (res.m === 1 && res.d != null) {
            const { templateList, moduleId, nodeId } = res.d
            if (templateList != null && templateList.length) {
              targetData[i].template = {
                templateList, moduleId, nodeId
              }
            } else {
              targetData[i].template = null
            }
          }
        }
        _page.setData({
          subscribeMessageConfig: targetData
        })
      }
    },
    getMsgTemplate(postData) {
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          `${api.ApiRoutUrl_Msg2}sub/getTemplate`,
          postData,
          {
            successCallback: function (res) {
              resolve(res)
            },
            errorCallback: function () {
              reject('')
            }
          }
        )
      })
    }
  },
  lifetimes: {
    ready() {
      this.getTaskList()
      this.getMessageTemplate()
    },
  },
})