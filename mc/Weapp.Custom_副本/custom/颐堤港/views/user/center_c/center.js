const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
import {getMallCardUpConditionStandard, getNewMallCardPreDeCondition} from '../../../extra/apis/user'
Page(
  master.build({
    data: {
      hasDeCondition: true,
      img0: '',
      img1: '',
      startDegree: 270,
      gradeRuleConditionDTOs: [],
      needDayConsumeAmount: 0,
      needYearConsumeAmount: 0,
      maxValue: 100,
      minValue: 0,
      lineColor: '#563D32',
      lineWidth: 5,
      gradeExpireTime: '',
      showGrade: false,
      saveValue: 0, // 保级需要的条件金额
      needConsumptionAmount: 0, // 保级需要在消费金额  单位：分
      memberService: [],
      toolsList: [],
      slidesList: [],
      taskList: [],
      activityImg: '',
      isLogin: false,
      showService: false,
      showtools: false,
      showTask: false,
      showSlide: false,
      actiName: '',
      showPopup: false,
      hassaleValue: 0,
      dayConsumeAmount: 0, // 当天已消费
      yearConsumeAmount: 0, // 12个月已消费
      isShowComfirm: false,
      customdata: '退出后需要使用当前手机号验证登录',
      todayUpgrade: 0, // 今日升级条件
      yearUpgrade: 0,
      showBottom: false,
      bottomImg: '',
      upgradeUrl: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=11374`,
    },
    setUserQrShow ({detail}) {
      this.setData({
        isShowQrCode:detail,
      })
    },
    onShow: function () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      const showGrade = wx.getStorageSync('showGrade')
      console.log('showGrade',showGrade)
      if (!common.isNullOrEmpty(showGrade)) {
        this.setData({
          showGrade,
        })
      }
       
      this._getModules()
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    async onLoad () {
      if (common.isLogin()) {
        await this._getUpGradeContion()
        await this._getDownGradeTime()
        if(this.data.hasDeCondition) {
          this.drawProgressbg('canvasArc2', 2, this.data.deGradeProgress)
        }

      }
     
    },
    showGradePopup () {
      this.setData({
        showPopup: true,
      })
    },
    loginOut () {
      this.setData({
        isShowComfirm: true,
      })
    },
    confirm () {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: common.getWxOpenId() || '',
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
        successCallback: function (res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            let url = self.data.redirectUrl ? self.data.redirectUrl : `${self.domain}a/user/${getApp().globalData.mallId}/center`
            common.goRoutePage(url, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      })
    },
    hidePopip () {
      this.setData({
        showPopup: false,
      })
    },
    _getModules () {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '个人中心页面',
      }
      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: res => {
          const list = res.d.data
          if(!list) {
            return
          }

          const toolsList = list.filter(ele => ele.moduleId === 'module1') // 功能球
          const showtools = toolsList[0].show

          const activityDesc = list.filter(ele => ele.moduleId === 'module3') // 滑一滑标题图片

          const taskList = list.filter(ele => ele.moduleId === 'module2') // 任务
          const showTask = taskList[0].show

          const slide1 = list.filter(ele => ele.moduleId === 'module4') // 划一划
          const slide2 = list.filter(ele => ele.moduleId === 'module6') // 划一划
          const slide3 = list.filter(ele => ele.moduleId === 'module7') // 划一划

          const btooomLogo = list.filter(ele => ele.moduleId === 'module8') // 底部logo图
          if (btooomLogo.length > 0) {
            const showBottom = btooomLogo[0].show
            this.setData({
              showBottom,
            })
          }

          let slidesList = []
          let actiName = ''
          let showSlide = false
          if (slide1[0].show) {
            slidesList = slide1[0].elementList
            actiName = slide1[0].name
            showSlide = true
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module3ele2.value, 700, 400, 1, 100, '_raw')
              item.title = item.property.module3ele0.value
              item.subtitle = item.property.module3ele1.value
              item.linkUrl = item.linkConfig?.url
            }
          } else if (slide2[0].show) {
            showSlide = true
            slidesList = slide2[0].elementList
            actiName = slide2[0].name
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module6ele0.value, 500, 500, 1, 100, '_raw')
              item.title = item.property.module6ele1.value
              item.subtitle = item.property.module6ele2.value
              item.linkUrl = item.linkConfig?.url
            }
          } else if (slide3[0].show) {
            showSlide = true
            slidesList = slide3[0].elementList
            actiName = slide3[0].name
            for (const item of slidesList) {
              item.imgUrl = common.formatImgUrl(item.property.module7ele0.value, 428, 320, 1, 100, '_raw')
              item.title = item.property.module7ele1.value
              item.subtitle = item.property.module7ele2.value
              item.linkUrl = item.linkConfig?.url
            }
          }

          const memberService = list.filter(ele => ele.moduleId === 'module5') // 会员服务
          const showService = memberService[0].show

          let taskids = []
          const taskLists = taskList[0].elementList
          for (const ele of taskLists) {
            taskids.push(ele.name)
            ele.property.module2ele1.value = common.formatImgUrl(ele.property.module2ele1.value, 40, 40, 1, 100, 'png')
            ele.property.module2ele2.value = ele.property.module2ele2.value.split(/[(\r\n)\r\n]+/)
          }
          this._getProgress(taskids, taskLists)
          if (activityDesc.length > 0) {
            const activityTit = activityDesc[0].elementList[0]
            const activityImg = common.formatImgUrl(activityTit.property.module3ele0.value)
            this.setData({
              activityImg,
            })
          }
          const memberServiceLen = memberService[0].elementList
          if (memberServiceLen && memberServiceLen.length > 0) {
            for (const item of memberService) {
              for (const ele of item.elementList) {
                ele.property.module5ele1.value = common.formatImgUrl(ele.property.module5ele1.value, 40, 40, 1, 100, '_raw')
              }
            }
          }
          const toolsListLen = toolsList[0].elementList
          if (toolsListLen.length > 0) {
            for (const item of toolsList) {
              for (const ele of item.elementList) {
                ele.property.module1ele1.value = common.formatImgUrl(ele.property.module1ele1.value, 40, 40, 1, 100, '_raw')
              }
            }
          }
          if (btooomLogo.length > 0 && btooomLogo[0].elementList.length > 0) {
            const imgs = btooomLogo[0].elementList[0].property.module8ele0.value
            const bottomImg = common.formatImgUrl(imgs, 750, 240, 1, 100, 'png')
            this.setData({
              bottomImg,
            })
          }
          this.setData({
            showService,
            showtools,
            showTask,
            showSlide,
            actiName,
            slidesList,
            toolsList,
            memberService,
            clearPointsConfig: list?.find(n => n.name === '积分清零'),
          })
        },
      })
    },
    _getProgress (taskids, taskList) {
      const elementList = taskList
      const params = {
        MallID: getApp().globalData.mallId,
        taskId: taskids,
        userId: common.getUid(),
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/userMission`, params, {
        successCallback: res => {
          const list = res.d.data
          for (const ele of list) {
            for (const item of elementList) {
              if (!ele.type) {
                item.type = null
              }
              if (+item.name === ele.missionID && ele.type === 2) {
                // 进度型
                item.prizeType = ele.prizeType
                item.type = ele.type
                item.progressCount = ele.progressCount
                item.limitCount = ele.limitCount

                item.ProgressRate = parseInt((ele.progressCount / ele.limitCount) * 100)
              } else if (+item.name === ele.missionID && ele.type === 1) {
                // 非进度型

                item.type = ele.type
                item.prizeType = ele.prizeType
                if (ele.completeTime) {
                  item.progressCount = 1
                  item.limitCount = 1
                  item.ProgressRate = 100
                } else {
                  item.progressCount = 0
                  item.limitCount = 1
                  item.ProgressRate = 0
                }
              }
            }
          }
          const tasks = elementList.filter(ele => ele.type)
          this.setData({
            taskList: tasks,
          })
        },
      })
    },
    changeShowGrade () {
      const { showGrade } = this.data
      this.setData({
        showGrade: !showGrade,
      })
      wx.setStorageSync('showGrade',this.data.showGrade)
    },
    thousandSeparator (num) {
      return (
        num &&
        (num.toString().indexOf('.') !== -1
          ? num.toString().replace(/(\d)(?=(\d{3})+\.)/g, function ($1, $2) {
            return `${$2},`
          })
          : num.toString().replace(/(\d)(?=(\d{3})+\b)/g, function ($1, $2) {
            return `${$2},`
          }))
      )
    },
    _getDownGradeTime () {
      return getNewMallCardPreDeCondition().then(res => {
        const {EndTime, ConditionValue,MallCardConditionValue} = res.d.data || {}
        const needAmount = Math.max(parseFloat((ConditionValue - MallCardConditionValue).toFixed(2)), 0)
        const needConsumptionAmount = this.thousandSeparator(needAmount)
        const progress = ( MallCardConditionValue/ ConditionValue) * 100
        const hassaleValue = this.thousandSeparator(MallCardConditionValue)
        this.setData({
          gradeExpireTime: EndTime ? common.dateFormat(EndTime || '', 'yyyy-MM-dd'): '永久有效',
          hassaleValue,
          deGradeProgress: progress,
          saveValue: this.thousandSeparator(ConditionValue),
          needConsumptionAmount: needAmount,
          needConsumptionAmountStr: needConsumptionAmount,
        })
      })
    },

    _getUpGradeContion () {
      return getMallCardUpConditionStandard().then(res => {
        const {GradeConditionList, GradingGradeConditionList, NextMemberCardName: nextGradeName} = res.d || {}
        this.setData({
          hasDeCondition: GradingGradeConditionList?.length > 0,
          hasGradeCondition: GradeConditionList?.length > 0,
          nextGradeName,
          gradeRuleConditionDTOs: GradeConditionList.slice(0,2)?.map(n => {
            return {
              ...n,
              CurrentValueStr: this.thousandSeparator(n.CurrentValue),
              needConsumptionAmount: Math.max(parseFloat((+n.ConditionNumberValue - Number(n.CurrentValue)).toFixed(2)), 0),
              needConsumptionAmountStr: this.thousandSeparator(Math.max(parseFloat((+n.ConditionNumberValue - Number(n.CurrentValue)).toFixed(2)), 0)),
              ConditionNumberValue: n.ConditionNumberValue,
              ConditionNumberValueStr: this.thousandSeparator(n.ConditionNumberValue),
              
            }
          }),
        }, () => {
          if(this.data.hasGradeCondition) {
            this.drawCirlce()
          }
        })
      })

    },
    drawCirlce () {
      const GradeConditionList = this.data.gradeRuleConditionDTOs
      GradeConditionList.forEach((ele, index) => {
        var id = `canvasArc${index}`
        setTimeout(() => {
          this.drawProgressbg(id, index, (+ele.CurrentValue / +ele.ConditionNumberValue) * 100)
        }, 100)
      })
    },
    drawProgressbg (id, index, ProgressRate) {
      ProgressRate = Math.min(ProgressRate, 100)
      var ctx = wx.createCanvasContext(id) // 创建并返回绘图上下文context对象。
      wx.createSelectorQuery()
        .select(`.cir${index}`)
        .boundingClientRect(rect => {
          if (!rect) { 
            return
          }
          var circle_r = rect.width / 2 // 画布的一半，用来找中心点和半径
          var startDegree = this.data.startDegree // 从什么角度开始
          var maxValue = this.data.maxValue // 最大值
          var minValue = this.data.minValue // 最小值
          var value = ProgressRate // 当前的值
          var lineWidth = this.data.lineWidth // 线条宽度
          const degree = 180
          var percent = degree * ((value - minValue) / (maxValue - minValue)) // 计算结果

          // 定义起始点
          ctx.translate(circle_r, circle_r)
          // 灰色圆弧
          ctx.beginPath()
          ctx.strokeStyle = '#e4e5e8'
          ctx.lineWidth = lineWidth

          ctx.arc(0, 0, circle_r - 10, 0, Math.PI, true)
          ctx.stroke()
          ctx.closePath()
          // 有色彩的圆弧
          ctx.beginPath()
          if (id === 'canvasArc0') {
            ctx.strokeStyle = '#E8C484'
          } else if (id === 'canvasArc1' || id === 'canvasArc2') {
            ctx.strokeStyle = '#C29755'
          }

          ctx.lineWidth = lineWidth

          ctx.arc(
            0,
            0,
            circle_r - 10,
            (startDegree * Math.PI) / 180 - 0.5 * Math.PI,
            (percent * Math.PI) / 180 + (startDegree * Math.PI) / 180 - 0.5 * Math.PI,
            false
          )
          ctx.stroke()
          ctx.closePath()
          ctx.draw(false, () => {
            setTimeout(() => {
              wx.canvasToTempFilePath({
                canvasId: id,
                success: res => {
                  this.setData({
                    [`img${index}`]: res.tempFilePath,
                  })
                },
              })
            }, 200)
          })
        })
        .exec()
    },
  })
)
