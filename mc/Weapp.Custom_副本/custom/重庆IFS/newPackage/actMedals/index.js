const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      isShowPopup:false,
      medalInfo:{},
      userInfo:{},
      medalList:[],
      btnAfterMedals:[],
      btnDescs:[],
      btnDontasks:[],
      beforeMedals:[],
      activityMedal:[],
      list1:[],
      list2:[],
      list3:[],
      list4:[],
      shareMedalId:'',
    },
    onShareAppMessage () {
      this.setData({
        isShowPopup:false,
      })
      this._addSharePoint()
      return {
        path: common.getShareUrl(
          `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/csifs/medalHome`
        ),
        title: '我已获得重庆IFS特别勋章，邀请你参与',
        imageUrl:'https://i1.mallcoo.cn/sp_mall/67x4e384-4efe-472c-a303-1287183aa27c.jpg',
      }
    },

    onLoad: function () {
      this._getUserInfo()
      this._getMedalClassifi()
      this._getmyAllMedal()
    },
    _addSharePoint () {
      const shareMedalId = this.data.shareMedalId
      if (!shareMedalId) {
        return
      }
      var postData = {
        MallId: getApp().globalData.mallId,
        Value:shareMedalId,
      }
      const api = `${app.globalData.domain}api/customv2/IFS/ShareRewards`
      common.invokeAPI(api,postData,{
        successCallback:(res) => {
         
        },
      })
    },
    shareMedal (e) {
      this.setData({
        shareMedalId:e.detail,
      })
    },
    closeModal () {
      this.setData({
        isShowPopup:false,
      })
    },
    _getmyAllMedal () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/IFS/ListMedal`
      common.invokeAPI(api,postData,{
        successCallback:async (res) => {
          const medalList = res.d
          let medalIdList = []
          for (const item of medalList) {
            medalIdList.push(item.standardMedalId)
          }
          // 标准已经点亮勋章
          const data = await common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getListByMedalIds`,{mallId: getApp().globalData.mallId,medalIdList})
          const stardarsMedal = data.d
          if (medalList != null && data.d != null) {
            this._handleMedals(medalList,stardarsMedal)
          } else {
            this.setData({
              medalList:[],
            })
          }
         
        },
      })
    },
    _handleMedals (allMedal,stardarsMedal) {
      for (let i= 0;i<allMedal.length;i++) {
        allMedal[i].lightLogo = common.formatImgUrl(allMedal[i].lightLogo, 80,80, 0, 100, 'jpg', 1)
        allMedal[i].darkLogo = common.formatImgUrl(allMedal[i].darkLogo, 80,80, 0, 100, 'jpg', 1)
        for (let j = 0; j<stardarsMedal.length;j++) {
          if(allMedal[i].standardMedalId == stardarsMedal[j].id) {
            allMedal[i].progressCount = stardarsMedal[j].missionList[0].progressCount
            allMedal[i].targetCount = stardarsMedal[j].missionList[0].targetCount
            allMedal[i].showProgress = stardarsMedal[j].missionList[0].showProgress
            allMedal[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
            allMedal[i].hasObtained = stardarsMedal[j].hasObtained // 是否已获得当前勋章
          }
        }
      }
      const medalList = allMedal.filter(ele => ele.hasObtained || ele.missionStatus == 4 || ele.missionStatus == 5 || ele.missionStatus == 8).reverse()
      this.setData({
        medalList,
      })
    },
    // handleData (allMedal,stardarsMedal) {
   
    //   for (let i= 0;i<allMedal.length;i++) {
    //     allMedal[i].lightLogo = common.formatImgUrl(allMedal[i].lightLogo, 80,80, 0, 100, "jpg", 1);
    //     allMedal[i].darkLogo = common.formatImgUrl(allMedal[i].darkLogo, 80,80, 0, 100, "jpg", 1);
    //     for (let j = 0; j<stardarsMedal.length;j++) {
    //       if(allMedal[i].standardMedalId == stardarsMedal[j].medalID) {
    //         allMedal[i].progressCount = stardarsMedal[j].progressCount
    //         allMedal[i].limitCount = stardarsMedal[j].limitCount
    //         allMedal[i].showProgress = stardarsMedal[j].showProgress
    //         allMedal[i].missionStatus = stardarsMedal[j].missionStatus
    //       }
    //     }
    //   }
    //   console.log('allMedal',allMedal)
    //   const filterAllMedals =  allMedal.filter(ele => ele.missionStatus)  // 选出和标准能匹配上的勋章
    //   const medalList = filterAllMedals.filter(ele => ele.missionStatus == 4 || ele.missionStatus == 5 || ele.missionStatus == 8).reverse()
    //   this.setData({
    //     medalList
    //   })
    // },

    _getUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${app.globalData.domain}api/user/user/GetUserAndMallCard`
      common.invokeAPI(api,postData,{
        successCallback:(res) => {
          console.log('success---个人信息',res)
          this.setData({
            userInfo:res.d,
          })
        },
      })
    },

    async _getMedalClassifi () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/IFS/MedalTypeGroupList`
      const data1 = await common.invokeAPI(api,postData)
      
     
      let activityMedal = data1.d.filter(ele => ele.limit)
      console.log('勋章分类',activityMedal)
      for (const act of activityMedal) {
        act.logo = common.formatImgUrl(act.logo, 140,140, 0, 100, 'png', 1)
        act.imgPath = common.formatImgUrl(act.imgPath, 80,80, 0, 100, 'png', 1)
        let medalIdList = []
        for (const item of act.medals) {
          item.lightLogo = common.formatImgUrl(item.lightLogo, 288,288, 0, 100, 'png', 1)
          item.darkLogo = common.formatImgUrl(item.darkLogo, 288,288, 0, 100, 'png', 1)
          medalIdList.push(item.standardMedalId)
        }
        const api2 =  `${getApp().globalData.domain}api/medal/medal/getListByMedalIds`
        common.invokeAPI(api2,{mallId: getApp().globalData.mallId,medalIdList},{
          successCallback:(res) => {
            console.log('biaozhun',res.d)
            const stardarsMedal = res.d
            for (let i =0 ; i < act.medals.length;i++) {
              for (let j=0; j<stardarsMedal.length;j++) {
                if (act.medals[i].standardMedalId == stardarsMedal[j].id) {
                  act.medals[i].progressCount = stardarsMedal[j].missionList[0].progressCount
                  act.medals[i].targetCount = stardarsMedal[j].missionList[0].targetCount
                  act.medals[i].showProgress = stardarsMedal[j].missionList[0].showProgress
                  act.medals[i].missionStatus = stardarsMedal[j].missionList[0].missionStatus
                  act.medals[i].hasObtained = stardarsMedal[j].hasObtained
                  act.medals[i].show=true
                }
              }
            }

            const medalArr = activityMedal[0].medals.filter(ele => ele.show)
            // const medalArr = activityMedal[0].medals

            const list1 = medalArr.slice(0,4)
            const list2 = medalArr.slice(4,8)
            console.log('list2',list2)
            const list3 = medalArr.slice(8,12)
            console.log('list3',list3)
            const list4 = medalArr.slice(12,13)
            console.log('list1',list1)
            this.setData({
              list1,
              list2,
              list3,
              list4,
            })
          },
        })
      }

  
      // const medalArr = activityMedal[0].medals
      // const list1 = medalArr.slice(0,4)
      // console.log('list1',list1)

      // const list2 = medalArr.slice(4,8)
      // console.log('list2',list2)
      // const list3 = medalArr.slice(8,12)
      // console.log('list3',list3)

      // const list4 = medalArr.slice(12,13)
      // console.log('list3',list4)

      // this.setData({
      //   list1,
      //   list2,
      //   list3,
      //   list4
      // })
    },
    showDetail (e) {
      const medalInfo = e.currentTarget.dataset.item
      console.log('medalInfo',medalInfo)
      if (medalInfo.showProgress) {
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
      const beforeMedals = [...btnBeforeMedals1,...btnBeforeMedals2]   // 组合获得勋章前按钮

      const btnAfterMedals1 = medalInfo.buttons.filter(ele => ele.btnType == 4)  // 获得勋章后按钮1
      const btnAfterMedals2 = medalInfo.buttons.filter(ele => ele.btnType == 5)  // 获得勋章后按钮2
      const btnAfterMedals = [...btnAfterMedals1,...btnAfterMedals2]   // 获得勋章后按钮组合
      this.setData({
        medalInfo,
        btnDescs,
        btnDontasks,
        beforeMedals,
        btnAfterMedals,
        isShowPopup:true,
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
          x= 360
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
      console.log('end',end)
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

    onReachBottom: function () {
      console.log('触底')
    },

    handleClick () {
      this.setData({
        isShowPopup:true,
      })
      this.drowCricle()
    },

  })
)
