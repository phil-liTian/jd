const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      userInfo: {},
      filterAllMedals: [],   // 根据标准勋章匹配出的
      allMedal: [],        // 所有的勋章
      medalClassifiList: [], // 所有勋章分类
      activityMedal: [],   // 活动勋章
      stardarsMedal: [],   // 标准勋章
      gotMedals: [],   // 已点亮勋章
      noGotMedals: [],   // 未点亮勋章
      isShowPopup: false,
      medalInfo: {},   // 勋章详情
      btnDescs: [],      // 勋章描述中跳转按钮
      btnDontasks: [],   // 完成勋章按钮
      beforeMedals: [],    // 完成任务前扩展按钮
      btnAfterMedals: [],    // 完成任务后扩展按钮 
      hasGetActMedas: [],   // 活动勋章中  已获得的勋章
      allGotMedals: [],  //  已点亮全部勋章
      showShare: true,
      Avatar: '',
      shareMedalId: '',
    },
    onShareAppMessage () {
      this.setData({
        isShowPopup: false,
      })
      this._addSharePoint()
      return {
        title: '我已获得重庆IFS特别勋章，邀请你参与',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/67x4e384-4efe-472c-a303-1287183aa27c.jpg',
      }
    },
    onLoad () {
      this._getUserInfo()
      this._getmyAllMedal()
      this._getMedalClassifi()
    },

    onReachBottom: function () {
    },
    _addSharePoint () {
      const shareMedalId = this.data.shareMedalId
      if (!shareMedalId) {
        return
      }
      var postData = {
        MallId: getApp().globalData.mallId,
        Value: shareMedalId,
      }
      const api = `${app.globalData.domain}api/customv2/IFS/ShareRewards`
      common.invokeAPI(api, postData, {
        successCallback: (res) => {

        },
      })
    },
    shareMedal (e) {
      this.setData({
        shareMedalId: e.detail,
      })
    },
    headImgError (e) {
      // this.setData({
      //   Avatar:getApp().globalData.defaultImgUrl
      // })
    },
    _share () {
      this.setData({
        beginShare: true,
        isShowPopup: false,
      })
    },
    closepal () {
      this.setData({
        beginShare: false,
        isShowPopup: false,
      })
    },
    goActMedals () {
      var url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/csifs/actMedals`
      common.goRoutePage(url)
    },
    goUserCenter () {
      var raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      common.goRoutePage(raidersUrl)
    },
    goMyMedal () {
      var pointListUrl = `${getApp().globalData.domain}` + `a/custom/${getApp().globalData.mallId}/csifs/myMedal`
      common.goRoutePage(pointListUrl)
    },
    _getUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${app.globalData.domain}api/user/user/GetUserAndMallCard`
      common.invokeAPI(api, postData, {
        successCallback: (res) => {
          console.log('success---个人信息', res)
          res.d.Avatar = common.getAvatar(res.d.Avatar, 320, 320)
          this.setData({
            userInfo: res.d,
            Avatar: common.getAvatar(res.d.Avatar, 320, 320),
          })
        },
      })
    },
    async _getMedalClassifi () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/IFS/MedalTypeGroupList`
      const data1 = await common.invokeAPI(api, postData)
      const activityMedal = data1.d.filter(ele => ele.limit)
      const medalClassifiList = data1.d.filter(ele => !ele.limit)
      for (const act of activityMedal) {
        act.logo = common.formatImgUrl(act.logo, 288, 288, 0, 100, 'png', 1)
        act.imgPath = common.formatImgUrl(act.imgPath, 288, 288, 0, 100, 'png', 1)
        let medalIdList = []
        for (const item of act.medals) {
          medalIdList.push(item.standardMedalId)
        }
        const api2 = `${getApp().globalData.domain}api/medal/medal/getListByMedalIds`
        common.invokeAPI(api2, { mallId: getApp().globalData.mallId, medalIdList }, {
          successCallback: (res) => {
            const stardarsMedal = res.d
            console.log('活动限定1', stardarsMedal)
            for (let i = 0; i < act.medals.length; i++) {
              for (let j = 0; j < stardarsMedal.length; j++) {
                if (act.medals[i].standardMedalId == stardarsMedal[j].id) {
                  act.medals[i].progressCount = stardarsMedal[j].missionList[0].progressCount
                  act.medals[i].targetCount = stardarsMedal[j].missionList[0].targetCount
                  act.medals[i].showProgress = stardarsMedal[j].missionList[0].showProgress
                  act.medals[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
                  act.medals[i].hasObtained = stardarsMedal[j].hasObtained
                }
              }
            }
            const hasGetActMedas = act.medals.filter(ele => ele.missionStatus == 5 || ele.missionStatus == 8 || ele.missionStatus == 4)
            console.log('hasGetActMedas', hasGetActMedas)
            this.setData({
              hasGetActMedas,
            })
          },
        })
      }
      for (let ele of medalClassifiList) {
        ele.logo = common.formatImgUrl(ele.logo, 64, 64, 0, 100, 'png', 1)
        for (let i = 0; i < ele.medals.length; i++) {
          ele.medals[i].lightLogo = common.formatImgUrl(ele.medals[i].lightLogo, 288, 288, 0, 100, 'png', 1)
          ele.medals[i].darkLogo = common.formatImgUrl(ele.medals[i].darkLogo, 288, 288, 0, 100, 'png', 1)
          let medalIdList = []
          for (const item of ele.medals) {
            medalIdList.push(item.standardMedalId)
          }
          const api2 = `${getApp().globalData.domain}api/medal/medal/getListByMedalIds`
          common.invokeAPI(api2, { mallId: getApp().globalData.mallId, medalIdList }, {
            successCallback: (res) => {
              if(res.d){
                const stardarsMedal = res.d
                for (let j = 0; j < stardarsMedal.length; j++) {
                  if (ele.medals[i].standardMedalId == stardarsMedal[j].id) {
                    ele.medals[i].progressCount = stardarsMedal[j].missionList[0].progressCount
                    ele.medals[i].targetCount = stardarsMedal[j].missionList[0].targetCount
                    ele.medals[i].showProgress = stardarsMedal[j].missionList[0].showProgress
                    ele.medals[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
                    ele.medals[i].hasObtained = stardarsMedal[j].hasObtained // 是否已获得当前勋章
                    ele.medals[i].show=true
                  }
                }
                this.setData({
                  medalClassifiList,
                })
              }

            },
          })

        }

      }
      // medalClassifiList.map(async (ele,idx) => {
      //   ele.logo =  common.formatImgUrl(ele.logo, 64,64, 0, 100, "png", 1);
      //   for (let i=0;i<ele.medals.length;i++) {
      //     ele.medals[i].lightLogo = common.formatImgUrl(ele.medals[i].lightLogo, 288,288, 0, 100, "png", 1);
      //     ele.medals[i].darkLogo = common.formatImgUrl(ele.medals[i].darkLogo, 288,288, 0, 100, "png", 1);
      //     let medalIdList = []
      //     for (const item of ele.medals) {
      //       medalIdList.push(item.standardMedalId)
      //     }
      //       const api2 =  `${getApp().globalData.domain}api/medal/medal/getListByMedalIds`
      //       common.invokeAPI(api2,{mallId: getApp().globalData.mallId,medalIdList},{
      //         successCallback:(res) => {
      //           const stardarsMedal = res.d;
      //           for (let j=0; j<stardarsMedal.length;j++) {
      //             if (ele.medals[i].standardMedalId == stardarsMedal[j].id) {
      //               ele.medals[i].progressCount = stardarsMedal[j].missionList[0].progressCount
      //               ele.medals[i].targetCount = stardarsMedal[j].missionList[0].targetCount
      //               ele.medals[i].showProgress = stardarsMedal[j].missionList[0].showProgress
      //               ele.medals[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
      //               ele.medals[i].hasObtained = stardarsMedal[j].hasObtained //是否已获得当前勋章
      //             }
      //           }
      //         }
      //       })

      //   }
      //   return ele;

      // })
      this.setData({
        activityMedal,
      })

    },
    _getmyAllMedal () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/IFS/ListMedal`
      common.invokeAPI(api, postData, {
        successCallback: async (res) => {
          const allMedal = res.d
          if (allMedal != null) {
            // 标准所有获得勋章（包括点亮和未点亮）
            let medalIdList = []
            for (const item of allMedal) {
              medalIdList.push(item.standardMedalId)
            }
            const data = await common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getListByMedalIds`, { mallId: getApp().globalData.mallId, medalIdList })
            const stardarsMedal = data.d
            console.log('我的勋章', allMedal)
            console.log('stardarsMedal', stardarsMedal)
            this._handleMedals(allMedal, stardarsMedal.reverse())
          } else {
            this.setData({
              allMedal: [],
            })
          }

        },
      })
    },
    _handleMedals (allMedal, stardarsMedal) {
      for (let i = 0; i < allMedal.length; i++) {
        allMedal[i].lightLogo = common.formatImgUrl(allMedal[i].lightLogo, 288, 288, 0, 100, 'png', 1)
        allMedal[i].darkLogo = common.formatImgUrl(allMedal[i].darkLogo, 288, 288, 0, 100, 'png', 1)
        for (let j = 0; j < stardarsMedal.length; j++) {
          if (allMedal[i].standardMedalId == stardarsMedal[j].id && !allMedal[i].show) {
            console.log('allMedal[i].standardMedalId', allMedal[i].standardMedalId, stardarsMedal[j].id)
            allMedal[i].progressCount = stardarsMedal[j].missionList[0].progressCount ? stardarsMedal[j].missionList[0].progressCount : 0
            allMedal[i].targetCount = stardarsMedal[j].missionList[0].targetCount ? stardarsMedal[j].missionList[0].targetCount : 0
            allMedal[i].showProgress = stardarsMedal[j].missionList[0].showProgress
            allMedal[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
            allMedal[i].hasObtained = stardarsMedal[j].hasObtained // 是否已获得当前勋章
            allMedal[i].show = true
          }
        }
      }
      allMedal = allMedal.filter(x => x.show)
      const allGotMedals = allMedal.filter(ele => ele.hasObtained || ele.missionStatus == 4 || ele.missionStatus == 5 || ele.missionStatus == 8).reverse()  // 已点亮的全部 
      const gotMedals = allMedal.filter(ele => ele.hasObtained || ele.missionStatus == 4 || ele.missionStatus == 5 || ele.missionStatus == 8).reverse().slice(0, 4) // 已点亮的前4个
      const noGotMedals = allMedal.filter(ele => !ele.hasObtained && !(ele.missionStatus == 4 || ele.missionStatus == 5 || ele.missionStatus == 8)).reverse().slice(0, 4)  // 未点亮前4个
      this.setData({
        allMedal,
        gotMedals,
        allGotMedals,
        noGotMedals,
      })

    },
    // 我的勋章和即将点亮勋章
    // handleData (allMedal,stardarsMedal) {

    //   for (let i= 0;i<allMedal.length;i++) {
    //     allMedal[i].lightLogo = common.formatImgUrl(allMedal[i].lightLogo, 288,288, 0, 100, "png", 1);
    //     allMedal[i].darkLogo = common.formatImgUrl(allMedal[i].darkLogo, 288,288, 0, 100, "png", 1);
    //     for (let j = 0; j<stardarsMedal.length;j++) {
    //       if(allMedal[i].standardMedalId == stardarsMedal[j].medalID) {
    //         allMedal[i].progressCount = stardarsMedal[j].progressCount
    //         allMedal[i].limitCount = stardarsMedal[j].limitCount
    //        allMedal[i].showProgress = stardarsMedal[j].showProgress
    //        allMedal[i].missionStatus = stardarsMedal[j].missionStatus

    //       }
    //     }
    //   }
    //   const filterAllMedals =  allMedal.filter(ele => ele.missionStatus)  // 选出和标准能匹配上的勋章
    //   const allGotMedals = filterAllMedals.filter(ele => ele.missionStatus == 4 ||  ele.missionStatus == 5 ||  ele.missionStatus == 8 ).reverse() //已点亮

    //   const gotMedals = filterAllMedals.filter(ele => ele.missionStatus == 4 ||  ele.missionStatus == 5 ||  ele.missionStatus == 8 ).reverse().slice(0,4)   //已点亮
    //   const noGotMedals = filterAllMedals.filter(ele => (ele.missionStatus == 2 || ele.missionStatus == 3) ).slice(0,4)  //未点亮   
    //   this.setData({
    //     allGotMedals,
    //     filterAllMedals,
    //     allMedal,
    //     gotMedals,
    //     noGotMedals
    //   })
    // },
    closeModal () {
      this.setData({
        isShowPopup: false,
      })
    },
    showDetail (e) {
      const medalInfo = e.currentTarget.dataset.item
      console.log('medalInfo', medalInfo)
      if (medalInfo.showProgress) {  // 进度型
        if (medalInfo.progressCount >= medalInfo.targetCount) {
          medalInfo.progress = 100
        } else {
          medalInfo.progress = parseFloat((medalInfo.progressCount / medalInfo.targetCount * 100).toFixed(2))

        }
      }
      const btnDescs = medalInfo.buttons.filter(ele => ele.btnType == 0)  // 勋章描述中跳转
      const btnDontasks = medalInfo.buttons.filter(ele => ele.btnType == 1)  // 完成勋章链接地址
      const btnBeforeMedals1 = medalInfo.buttons.filter(ele => ele.btnType == 2)  // 获得勋章前按钮1
      const btnBeforeMedals2 = medalInfo.buttons.filter(ele => ele.btnType == 3)  // 获得勋章前按钮2
      const beforeMedals = [...btnBeforeMedals1, ...btnBeforeMedals2]   // 组合获得勋章前按钮

      const btnAfterMedals1 = medalInfo.buttons.filter(ele => ele.btnType == 4)  // 获得勋章后按钮1
      const btnAfterMedals2 = medalInfo.buttons.filter(ele => ele.btnType == 5)  // 获得勋章后按钮2
      const btnAfterMedals = [...btnAfterMedals1, ...btnAfterMedals2]   // 获得勋章后按钮组合
      this.setData({
        medalInfo,
        btnDescs,
        btnDontasks,
        beforeMedals,
        btnAfterMedals,
        isShowPopup: true,
      })
      this.drowCricle()

    },
    drowCricle: function () {
      // 绘制的圆弧度数
      const medalInfo = this.data.medalInfo
      var x = 0
      if (medalInfo.showProgress) {
        x = (medalInfo.progressCount / medalInfo.targetCount * 100) * 360 / 100
        if (medalInfo.progressCount >= medalInfo.targetCount) {
          x = 360
        }
      } else {
        if (medalInfo.missionStatus == 4 || medalInfo.missionStatus == 5 || medalInfo.missionStatus == 8 || medalInfo.hasObtained) {
          x = 360
        } else {
          x = 0
        }
      }

      var degrees = x // 进度

      var end = -((2 * Math.PI) / 360) * degrees
      console.log('end', end)
      this.drawProgressbg('canvasArc', end)
    },
    drawProgressbg: function (id, end) {
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id) // 创建并返回绘图上下文context对象。
      var w, h
      wx.createSelectorQuery()
        .select('.cir')
        .boundingClientRect(function (rect) {
          w = rect.width / 2
          h = rect.height / 2

          // 背景圆弧
          cxt_arc.setLineWidth(10)
          cxt_arc.setStrokeStyle('#F8F0E4')
          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() // 开始一个新的路径
          // 参数分别：圆心的x坐标；圆心的y坐标；圆半径；起始弧度，单位弧度（在6点钟方向）；终止弧度；弧度的方向是否是逆时针
          cxt_arc.arc(w, h, w - 10, 0, 2 * Math.PI, true) // 设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() // 对当前路径进行描边

          // 进度圆弧 0和 180度特殊处理
          if (end != '0') {
            var grd = cxt_arc.createLinearGradient(w, 2 * h, w * Math.cos(end) + w, w * Math.sin(end) + w)
            if (end == -Math.PI) {
              grd = cxt_arc.createLinearGradient(w, 2 * h, w, 0)
            }

            grd.addColorStop(0, '#B59F88')
            grd.addColorStop(1, '#B59F88')

            cxt_arc.setLineWidth(10)
            cxt_arc.setStrokeStyle(grd)
            cxt_arc.setLineCap('round')
            cxt_arc.beginPath() // 开始一个新的路径
            cxt_arc.arc(w, h, w - 10, (Math.PI * 1) / 2, end + (Math.PI * 1) / 2, true)
            cxt_arc.stroke() // 对当前路径进行描边
          }

          cxt_arc.draw()
        })
        .exec()
    },

  })
)
