const common = require('../../../utils/common.js')
import { thousandSeparator } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    taskList: [], // 任务列表
    missionID: 0,  // 任务id
    MemberCardConfigs: [],
    progressRate: 0,  // 进度条
    remAmount: 0, // 剩余金额
    nextTaskName: '', // 下个任务
    userInfo: {},
    Avatar: '',
    Mobile: '',
    // 添加宝贝信息
    toastChildren: {
      isShow: false,
    },
    toastMessage: {
      isShow: false,
      message: '',
      subMessage: '',
      taskName: '',
      taskTip1: '',
      taskTip2: '',
    },
  },
  ready () {
    // console.log('是否登录', common.isLogin())
    if (common.isLogin()) {
      this.getModule()
      this.getUserInfo()
      this.getWinCountByUserID()
    } else {
      const pageUrl = getCurrentPages()[getCurrentPages().length - 1].pageUrl
      common.goAuthPage(pageUrl)
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getModule () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '长沙IFS-个人中心',
      }
      let taskList = []
      let differNum = 0
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          if (data.length > 0) {
            data.forEach(v => {
              if (v.moduleId === 'module2' && v.show) {
                v.elementList.forEach(item => {
                  // console.log(item.property.price.value, v.elementList[v.elementList.length - 1])
                  taskList.push({
                    taskName: item.property.taskName.value,
                    price: item.property.price.value,
                    left: `${(item.property.price.value / v.elementList[v.elementList.length - 1].property.price.value)}`,
                    differNum: item.property.price.value - differNum,
                    sumPrice: v.elementList[v.elementList.length - 1].property.price.value,
                    taskTip: item.property.taskTip.value,
                  })
                  differNum = item.property.price.value
                })
              }
              if (v.moduleId === 'module3' && v.show) {
                this.setData({
                  missionID: +v.elementList[0].property.taskId.value,
                })
              }
            })
          }
          this.setData({
            taskList,
          })
        },
      })
    },
    gotoUserInfo () {
      if (common.isLogin()) {
        const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
        common.goRoutePage(url)
      } else {
        const pageUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
        common.goAuthPage(pageUrl)
      }
    },
    // 获取标准勋章数量
    getWinCountByUserID () {
      let data = {
        mallId: getApp().globalData.mallId,
        effective: true,
        pageIndex: 1,
        pageSize: 999,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/mission/getListByUserID`, data, {
        successCallback:  (res)  => {
          // console.log('res', res, this.data.missionID)
          let flag = true
          let firstShow = common.getCookie('_firstShow') ? 0 : 1
          res.d.data.forEach(item => {
            // console.log('999', item.missionID, this.data.missionID)
            if (item.missionID === this.data.missionID) {
              let progressCount = item.progressCount ? item.progressCount : 0
              let limitCount = item.limitCount ? item.limitCount : 0
              
              this.data.taskList.forEach(v => {
                if (progressCount < v.price && flag) {
                  this.setData({
                    remAmount: thousandSeparator(v.price - progressCount),
                    nextTaskName: v.taskName,
                    progressRate: limitCount ? `${progressCount / limitCount * 100}%` : 0,
                  })
                  flag = false
                  // console.log('剩余金额',thousandSeparator(10000), this.data.remAmount, this.data.progressRate)
                }
                if (progressCount >= v.price && firstShow === 1) {
                  common.setCookie('_firstShow', 0)
                  firstShow = 0
                  // console.log('e33', v.price, v.taskName)
                  this.setData({
                    toastMessage: {
                      isShow: true,
                      message: `${v.taskName}已点亮`,
                      subMessage: '礼券已投放至您的券包',
                      taskName: '',
                      taskTip1: '',
                      taskTip2: '',
                    },
                  })
                }
              })
            }
          })
          // let pageJson = this.data.pageJson
          // let isNeedRefresh = false
          // let currentCount = 0
          // if (res.d !== null) {
          //   let data = res.d
          //   for (var i in data) {
          //     currentCount += data[i].userWinCount
          //   }
          // }
          // if (pageJson !== null) {
          //   for (var item in pageJson) {
          //     if (pageJson[item] && pageJson[item].Name === '新天地小程序会员信息'||pageJson[item] && pageJson[item].Name == '新天地小程序积分信息') {
          //       if (common.isNullOrEmpty(pageJson[item].UserInfo.medals)) {
          //         pageJson[item].UserInfo.medals = currentCount
          //         isNeedRefresh = true
          //       } else {
          //         if (pageJson[item].UserInfo.medals !== currentCount) {
          //           pageJson[item].UserInfo.medals = currentCount
          //           isNeedRefresh = true
          //         }
          //       }
          //     }
          //   }
          //   if (isNeedRefresh) {
          //     this.setData({
          //       pageJson: pageJson,
          //     })
          //   }
          // }
        },
        errorCallback (res) {
          console.log(res)
        },
        tokenInvalid: function () {
          console.log('getWinCountByUserID----tokenInvalid获取用户信息失败')
        },
      })
    },
    bindMemberTap (e) {
      this.setData({
        toastMessage: {
          isShow: true,
          message: e.currentTarget.dataset.tip,
          subMessage: '',
          taskName: e.currentTarget.dataset.name,
          taskTip1: '*礼遇以实际发放为准',
          taskTip2: '*当年消费有效，每年12月31日消费累积金额清零，次年消费金额重计',
        },
      })
    },
    getUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`, postData, {
        successCallback: res => {
          let reg = /^(\d{3})\d{4}(\d{4})$/
          let Mobile = res.d.Mobile

          Mobile = Mobile.replace(reg, '$1****$2')
          const Avatar = common.formatImgUrl(res.d.Avatar, 112, 112, 1, 100, 'png')
          this.setData({
            userInfo: res.d,
            Avatar,
            Mobile,
          })
        },
      })
    },
    // 添加宝贝信息
    addBody () {
      this.setData({
        toastChildren: {
          isShow: true,
        },
      })
    },
    editBodyHandler (e) {
      this.setData({
        toastChildren: {
          isShow: e.detail.value,
        },
      })
    },
    cancelMaskHandler (e) {
      this.setData({
        'toastMessage.isShow': e.detail.value,
      })
    },
  },
})
