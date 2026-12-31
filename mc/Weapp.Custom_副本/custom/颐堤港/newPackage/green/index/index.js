// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
     * 页面的初始数据
     */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 18),
    maskshow: false,
    step: 0,
    stepData: {
      img: 'https://i1.mallcoo.cn/sp_mall/76p9nad3-501b-412e-a449-40d7503e3853.png',
      title: '领取绿意值',
      content: '完成绿色任务，及时收取绿意值，超30天未收取的绿意值自动消失。',
      btn: '下一步',
    },
    completeTask: 0,
    mallLocation: {},
    medals: [],
    banList: [],
    taskList: [],
    taskGrid: [],
    userInfo: {},
    giftList: [],
    delayed: false,
    finishedImg: 'https://i1.mallcoo.cn/sp_mall/71p7o318-1ff4-4f69-a902-8898b560773c.png',
    waitImg: 'https://i1.mallcoo.cn/sp_mall/7ep5o7e1-eebb-4ff5-82e6-c3e36a63e8c1.png',
    errImg: 'https://i1.mallcoo.cn/sp_mall/72p7tfa7-058d-4a49-931b-79a74646a9b5.png',
    dialogShow: false,
    dialogData: {
      style: 't1',
      typeStr: '任务完成',
      title: '恭喜今日完成5个任务，贡献举手之劳，奖励200绿意值',
      img: 'https://i1.mallcoo.cn/sp_mall/71p7o318-1ff4-4f69-a902-8898b560773c.png',
      condition: '分享助力可获得',
      conditionTips: '每人限得到3次助力奖励，为好友助力3次',
      ltxt: '助力进度',
      lcont: '2/3',
      rtxt: '今日领取',
      rcont: '20',
      btn: '知道了',
      btnNum: '90',
      tips: '打卡任务得1绿意值',
      richText: '',
      item: {},
    },
    taskExplain: '',
    strategy: '',
    isFadeIn: false,
    giftHref: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/gift/index?cid=13906`,
    recordHref: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/record`,
    rankHref: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/rank`,
    taskId: '',
    pointId: '',
    fromUid: '',
    today: '',
    inputValue: '',
    exchangeValue: '',
    isBtShare: false,
    bgUrl: '',
  },

  /**
     * 生命周期函数--监听页面加载
     */
  onLoad: function (options) {
    //判断是否登录
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    let isFirstIn = common.getCookie('YDG_greenlife_first')
    this.setData({
      taskId: options.taskId ? options.taskId : '',
      pointId: options.pointId ? options.pointId : '',
      fromUid: options.fromUid ? options.fromUid : '',
      maskshow: isFirstIn != 0,
      step: isFirstIn != 0 ? 1 : 0,
    })
    this.getBgImg()
    this.checkAssistance()
    this.getTaskExplain()
    this.getStrategy()
    this.getModulsByName()
    this.getMedals()
    this.getMallLocation()
  },
  /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
  onPullDownRefresh: function () {
    wx.stopPullDownRefresh()
    this.getTaskExplain()
    this.getStrategy()
    this.getModulsByName()
    this.getTaskList()
    this.getUserGreenValue()
    this.getMedals()
    this.getMallLocation()
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    //判断是否登录
    if (!common.isLogin()) {
      return
    }
    this.getUserAndMallCard()

  },
  //判断用户是否开卡
  getUserAndMallCard () {
    let that = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let info = res.d
          if (info.SyncState != 2) {
            var obcUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(that.pageUrl)}`
            common.goRoutePage(obcUrl)
          } else {
            that.qrCodeTask()
            that.getTaskList()
            that.getUserGreenValue()
          }
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  checkAssistance () {
    if (this.data.fromUid && this.data.taskId && this.data.step == 0) {
      this.initDialog('t1', '助力得绿意值', '我正在参加绿意生活，帮我助力吧', this.data.waitImg, '为 Ta 助力')
    }
  },
  assistance () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      id: this.data.taskId,
      shareUserId: this.data.fromUid,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/Assistance`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          that.initDialog('t1', '助力成功', `-恭喜获得${res.d.data}绿意值-`, that.data.finishedImg, '知道了')
          that.getTaskList()
          that.getUserGreenValue()
        } else {
          common.showToast(res.d.msg, 'none', 4000)
        }
      },
      errorCallback: function (res) { },
    })
  },
  qrCodeTask () {
    if (!this.data.taskId || !this.data.pointId) {
      return
    }
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      taskId: this.data.taskId,
      pointId: this.data.pointId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/qrCodeTask`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          that.initDialog('t1', '打卡成功', res.d.data > 0 ? `-恭喜获得${res.d.data}绿意值-` : '', that.data.finishedImg, '知道了')
        } else {
          let item = that.data.dialogData.item
          that.initDialog('t1', item.name, res.d.msg, that.data.errImg, '知道了')
        }
        that.setData({
          pointId: '',
        })
      },
      errorCallback: function (res) {
        that.setData({
          pointId: '',
        })
      },
    })
  },
  getMallLocation () {
    let that = this
    common.invokeAPI(
      `${getApp().globalData.domain}api/home/Mall/Get`,
      {
        ID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {

            console.log('商场坐标', res.d.Location)
            that.setData({
              mallLocation: res.d.Location,
            })
          }
        },
        errorCallback: function (res) {
        },
      }
    )
  },
  //查询任务列表
  getTaskList: function () {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/getTaskList`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let taskList = res.d.data
          taskList.forEach(element => {
            switch (element.taskType) {
            case 1:
              element.img = 'https://i1.mallcoo.cn/sp_mall/79p0m8ea-6503-4932-b7c7-cdced4772bc3.png'
              break
            case 2:
              element.img = 'https://i1.mallcoo.cn/sp_mall/78pbn01f-6080-4c0a-ac9e-ee8fb92408b1.png'
              break
            case 3:
              element.img = 'https://i1.mallcoo.cn/sp_mall/70p0n46e-f405-4d14-a6c2-8a70030d6ae5.png'
              break
            case 4:
              element.img = 'https://i1.mallcoo.cn/sp_mall/78pcne3f-dc60-4097-9220-db99bf641c4e.png'
              break
            case 5:
              element.img = 'https://i1.mallcoo.cn/sp_mall/72pcna57-7ea2-4a2c-88ad-67771131d274.png'
              break
            case 6:
              element.img = 'https://i1.mallcoo.cn/sp_mall/72p7n448-d4af-4471-afc3-5135b3bda435.png'
              break
            case 100:
              element.img = 'https://i1.mallcoo.cn/sp_mall/8e58603e-a69b-4fde-a090-834398600e00.png'
              break
            default: 
              element.img = ''
            }
          })

          that.setData({
            taskList,
          })
        }
      },
      errorCallback: function (res) { },
    })
  },
  showTaskExplain () {
    let dialogData = this.data.dialogData
    dialogData.style = 't3'
    dialogData.typeStr = '任务说明'
    dialogData.richText = this.data.taskExplain
    this.setData({
      maskshow: true,
      dialogShow: true,
      dialogData,
    })
  },
  showStrategy () {
    let dialogData = this.data.dialogData
    dialogData.style = 't3'
    dialogData.typeStr = '活动攻略'
    dialogData.richText = this.data.strategy
    this.setData({
      maskshow: true,
      dialogShow: true,
      dialogData,
    })
  },
  getTaskExplain () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      id: 25742,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          that.setData({
            taskExplain: res.d.c,
          })
        }
      },
      errorCallback: function (res) { },
    })
  },
  getStrategy () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      id: 25741,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          that.setData({
            strategy: res.d.c,
          })
        }
      },
      errorCallback: function (res) { },
    })
  },
  getBgImg () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      configNo: 'gf_bg_img',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let elementList = res.d.data.find(f => f.moduleId == 'module1').elementList
          that.setData({
            bgUrl: common.formatImgUrl(elementList[0].property.homeBg.value, 750, 3377, 1, 100, '_raw'),
          })
        }

      },
      errorCallback: function (res) { },
    })
  },
  getModulsByName () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      configNo: 'gf_task_list',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let taskGrid = res.d.data.find(f => f.moduleId == 'module1').elementList
          let banList = res.d.data.find(f => f.moduleId == 'module2').elementList
          taskGrid.forEach(ele => {
            ele.url = common.formatImgUrl(ele.property.taskImg.value, 40, 40, 1, 100, '_raw')
          })
          banList.forEach(ele => {
            ele.url = common.formatImgUrl(ele.property.banner.value, 700, 280, 1, 100, '_raw')
          })
          that.setData({
            taskGrid,
            banList,
          })
        }

      },
      errorCallback: function (res) { },
    })
  },
  getUserGreenValue () {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/getUserGreenValue`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let userInfo = res.d.data
          userInfo.avatar = common.formatImgUrl(userInfo.avatar, 103, 103, 1, 100, '_raw')
          let completeTask = res.d.data.toDayCompletionTaskTime
          let taskFDayGreenValue = res.d.data.taskFDayGreenValue
          that.setData({
            completeTask,
            userInfo,
          })
          that.getGiftList()
          let today = that.getToday()
          let last = common.getCookie('YDG_task_finished_day')
          if (completeTask > 4 && today != last) {
            that.initDialog('t1', '任务完成', `恭喜今日完成5个任务，贡献举手之劳，奖励${taskFDayGreenValue}绿意值`, that.data.finishedImg, '知道了')
            common.setCookie('YDG_task_finished_day', today)
          }
        }
      },
      errorCallback: function (res) { },
    })
  },
  getToday () {
    const today = new Date()
    return `${today.getFullYear()}${today.getMonth() + 1}${today.getDate()}`
  },
  getGiftList () {
    let that = this
    let postData = {
      mid: getApp().globalData.mallId,
      pi: 1,
      ps: 6,
      cid: '13906',
      ce: 0,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let giftList = res.d
        giftList.forEach(ele => {
          ele.imgUrl = ele.iht ? common.formatImgUrl(ele.tn, 196, 196, 1) : common.formatImgUrl(ele.p, 196, 196, 1)
          ele.greenValue = that.data.userInfo.amountRatios * (ele.PayMoney * 1000) / 1000
          ele.href = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/gift/detail?gid=${ele.id}`
        })
        that.setData({
          giftList,
        })

      },
      errorCallback: function (res) { },
    })
  },
  getMedals () {
    var requestData = { mallId: getApp().globalData.mallId }
    common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getWinListByUserID`, requestData, {
      successCallback: res => {
        let allmedals = res.d
        if (allmedals && allmedals.length > 0) {
          const medals = []
          let item1 = allmedals.find(f => f.medalName.includes('绿意'))
          let item2 = allmedals.find(f => f.medalName.includes('写字楼'))
          if (item1) {
            medals.push(item1)
          }
          if (item2) {
            item1.isMallMedal = true
            medals.push(item2)
          }
          this.setData({
            medals,
          })
        }
      },
    })
  },
  openExchange () {
    this.setData({
      isFadeIn: true,
      maskshow: true,
    })
  },
  closeExchange () {
    this.setData({
      exchangeValue: '',
      isFadeIn: false,
      maskshow: false,
      inputValue: '',
    })
  },
  onKeyInput: function (e) {
    let val = e.detail.value <= 0 ? '' : e.detail.value
    val = this.isNumber(val) ? val : this.data.userInfo.inputValue
    let exchangeValue = val % this.data.userInfo.bounsRatios == 0 ? val / this.data.userInfo.bounsRatios : ''
    this.setData({
      inputValue: val,
      exchangeValue: exchangeValue == 0 ? '' : exchangeValue,
    })
  },
  isNumber (val) {
    var n = Number(val)
    return !isNaN(n)
  },
  exchange () {
    if (!this.data.inputValue) {
      return
    }
    if (this.data.inputValue % this.data.userInfo.bounsRatios != 0) {
      common.showToast('请输入兑换比例的整数倍', 'none', 3000)
      return
    }
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      points: this.data.inputValue,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/RedeemingPoint`, postData, {
      successCallback: function (res) {
        res.d.bizCode == 1 && res.d.data ? common.showToast('兑换成功', 'none', 4000) : common.showToast(res.d.msg, 'none', 4000)
        if (res.d.bizCode == 1 && res.d.data) {
          that.closeExchange()
          that.getUserGreenValue()
        }
      },
      errorCallback: function (res) { },
    })
  },
  stepTap () {
    let step = this.data.step
    let stepData = this.data.stepData
    let maskshow = true
    step++
    this.setData({
      delayed: true,
    })
    switch (step) {
    case 2:
      stepData.img = 'https://i1.mallcoo.cn/sp_mall/75p4nafb-ec8b-4535-8bce-a86e83c35969.png'
      stepData.title = '做任务 得绿意值'
      stepData.content = '完成绿色步数打卡、分享助力、活动报名等任务，得相应绿意值。'
      this.moveTarget(170)
      break
    case 3:
      stepData.img = 'https://i1.mallcoo.cn/sp_mall/7dpdn9ce-fcf7-48fb-889a-fcba4fab50c5.png'
      stepData.title = '礼品兑换'
      stepData.content = '使用绿意值兑换绿色礼品。'
      stepData.btn = '知道了'
      this.moveTarget(470)
      break
    case 4:
      step = 0
      maskshow = false
      this.moveTarget(0)
      common.setCookie('YDG_greenlife_first', 0)
      break
    }
    this.setData({
      stepData,
      step,
      maskshow,
    })
    this.checkAssistance()
  },

  moveTarget: function (x) {
    let that = this
    wx.pageScrollTo({
      scrollTop: x,
      duration: 500,
      success: function () {
        that.setData({
          delayed: false,
        })
      },
    })
  },

  dialoClose: function () {
    wx.showShareMenu({
      menus: ['shareAppMessage'],
    })
    this.setData({
      dialogShow: false,
      maskshow: false,
      isBtShare: false,
    })
  },
  dialogBtTap: function () {
    let dialogData = this.data.dialogData
    if (dialogData.style == 't1') {
      if (dialogData.btn == '为 Ta 助力') {
        this.assistance()
      }
      if (dialogData.btn == '继续打卡') {
        let param = dialogData.item.pageUrl.includes('?') ? `&taskid=${dialogData.item.id}` : `?taskid=${dialogData.item.id}`
        let scanUrl = dialogData.item.pageUrl ? `${dialogData.item.pageUrl}${param}` : `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/scan?taskid=${dialogData.item.id}`
        common.goRoutePage(scanUrl)
      }
      if (dialogData.btn === '继续浏览') {
        this.gotoPage({
          currentTarget: {
            dataset: {
              url: dialogData.item.task?.linkUrl?.url,
            },
          },
        })
        common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/visitTask`,{
          id: dialogData.item.id,
          MallID: getApp().globalData.mallId,
        })
      }
      this.dialoClose()
      return
    }
    switch (dialogData.btn) {
    case '去认证':
      let certUrl = dialogData.item.pageUrl ? dialogData.item.pageUrl : `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ytg/medalCertification`
      common.goRoutePage(certUrl)
      this.dialoClose()
      break
    case '待领取':
      this.drawOfTask()
      break
    case '为 Ta 助力':
      this.assistance()
      break
    case '更新位置及步数':
      this.stepTask(dialogData.item)
      break
    case '去扫码打卡':
      let param = dialogData.item.pageUrl.includes('?') ? `&taskid=${dialogData.item.id}` : `?taskid=${dialogData.item.id}`
      let scanUrl = dialogData.item.pageUrl ? `${dialogData.item.pageUrl}${param}` : `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/scan?taskid=${dialogData.item.id}`
      common.goRoutePage(scanUrl)
      this.dialoClose()
      break
    case '去报名':
      common.goRoutePage(dialogData.item.task.url)
      this.dialoClose()
      break
    case '去浏览':
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: dialogData.item.task?.linkUrl?.url,
          },
        },
      })
    
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/visitTask`,{
        id: dialogData.item.id,
        MallID: getApp().globalData.mallId,
      })
      this.dialoClose()
      break
    default:
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: dialogData.item.task?.linkUrl?.url,
          },
        },
      })
      this.dialoClose()
    }
  },
  //领取绿意值
  drawOfTask: common.throttle(function () {
    wx.showLoading({
      title: '领取中',
      mask: true,
    })
    let id = this.data.dialogData.item.id
    let waitGreenValue = this.data.dialogData.item.task.waitGreenValue
    const params = {
      MallID: getApp().globalData.mallId,
      id,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/drawOfTask`, params, {
      successCallback: res => {
        wx.hideLoading()
        if (res.d.bizCode == 1 && res.d.data) {
          this.initDialog('t1', '领取成功', `-恭喜获得${waitGreenValue}绿意值-`, this.data.finishedImg, '知道了')
          this.getTaskList()
        } else {
          common.showToast(res.d.msg, 'none', 4000)
        }
      },
      errorCallback: res => {
        wx.hideLoading()
        common.showToast(res.e, 'none', 4000)
      },
    })
  }),
  stepTask (item) {
    wx.showLoading({
      title: '加载中',
      mask: true,
    })
    wx.getLocation({
      type: 'gcj02',
      isHighAccuracy: true,
      complete: (res) => {
        if (res.errMsg == 'getLocation:ok') {
          let { latitude, longitude } = res
          let distance = common.getDistance(latitude, longitude, this.data.mallLocation.latitude, this.data.mallLocation.longitude)
          if (distance > 1) {
            this.initDialog('t1', '绿色步数', '-当前位置不在任务范围内- ', this.data.errImg, '知道了')
            wx.hideLoading()
            return
          }
          wx.login({
            complete: ret => {
              wx.getWeRunData({
                complete: (result) => {
                  const encryptedData = result.encryptedData
                  const iv = result.iv
                  this.getWxStepInfo(ret.code, encryptedData, iv, item)
                },

              })
            },
          })
        } else {
          wx.hideLoading()
          common.showToast('请您打开小程序设置，检查位置信息是否已开启', 'none', 4000)
        }
      },
    })
  },
  getWxStepInfo (code, encryptedData, iv, item) {

    let stepLimit = item.task.stepLimit
    const params = {
      MallID: getApp().globalData.mallId,
      appId: getApp().globalData.appId,
      taskId: item.id,
      code,
      encryptedData,
      iv,
    }
    console.log(JSON.stringify(params))
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/weChatStep`, params, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          const step = res.d.data.step
          const waitGreenValue = res.d.data.awaitGreenValue
          let btn = step < stepLimit ? '更新位置及步数' : '待领取'
          const todayGreenValue = res.d.data.todayGreenValue
          item.task.waitGreenValue = waitGreenValue
          this.initDialog('t2', item.name, '', '', btn, `微信步数当日满${stepLimit}步得`, '', '今日步数', step, '今日领取', todayGreenValue, waitGreenValue, '', item)
        } else {
          this.initDialog('t1', item.name, '-暂未开始，敬请期待-', this.data.waitImg, '知道了')
        }
        wx.hideLoading()
      },
      errorCallback: res => {
        wx.hideLoading()
        common.showToast(res.e, 'none', 4000)
      },
    })
  },
  taskGridTap (e) {
    let id = e.currentTarget.dataset.id
    let name = e.currentTarget.dataset.name
    let url = e.currentTarget.dataset.url
    const params = {
      MallID: getApp().globalData.mallId,
      id,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/getTask`, params, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let item = res.d.data
          item.pageUrl = url ? url : ''
          this.taskStart(item)

        } else {
          this.initDialog('t1', name, '-暂未开始，敬请期待-', this.data.waitImg, '知道了')
        }
      },
    })
  },
  taskTap (e) {
    let item = e.currentTarget.dataset.item
    let waitGreenValue = item.task.waitGreenValue
    if (waitGreenValue > 0) {
      this.taskStart(item)
    }
  },
  taskStart (item) {
    let status = item.task.status
    let waitGreenValue = item.task.waitGreenValue
    let greenValue = item.task.greenValue
    let recipient = item.task?.reward?.recipient
    switch (item.taskType) {
    case 1:
      //写字楼认证
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成写字楼认证任务-', this.data.finishedImg, '知道了')
        return
      }
      var btn = waitGreenValue > 0 ? '待领取' : '去认证'
      this.initDialog('t2', item.name, '', '', btn, '完成北京太古坊一座写字楼身份认证可获得', '', '', '', '已领取', recipient, waitGreenValue, `完成认证可获得${greenValue}绿意值`, item)
      break
    case 2:
      //分享助力
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成分享助力任务-', this.data.finishedImg, '知道了')
        return
      }
      if (waitGreenValue == 0) {
        wx.hideShareMenu({
          menus: ['shareAppMessage'],
        })
        this.setData({
          isBtShare: true,
        })
      }
      var btn = waitGreenValue > 0 ? '待领取' : '分享助力'
      var shareLimit = item.task.shareLimit
      var assistanceLimit = item.task.assistanceLimit
      var toDayGreenValue = item.task.reward.toDayGreenValue
      var progress = `${item.task.reward.done}/${shareLimit}`
      this.initDialog('t2', item.name, '', '', btn, '分享助力可获得', `每人限得到${shareLimit}次助力奖励，为好友助力${assistanceLimit}次`, '助力进度', progress, '今日领取', toDayGreenValue, waitGreenValue, `分享助力得${greenValue}绿意值`, item)
      break
    case 3:
      //绿色步数
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成今日绿色步数任务-', this.data.finishedImg, '知道了')
        return
      }
      this.stepTask(item)
      break
    case 4:
      //绿色消费
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成绿色消费任务-', this.data.finishedImg, '知道了')
        return
      }
      var btn = waitGreenValue > 0 ? '待领取' : '还未完成绿色消费'
      var timesLimit = item.task.timesLimit
      this.initDialog('t2', item.name, '', '', btn, '指定绿色品牌消费可获得', '', '', '', '已领取', recipient, waitGreenValue, `每人每天限${timesLimit}笔消费可获得绿意值`, item)
      break
    case 5:
      //打卡任务
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成打卡任务-', this.data.finishedImg, '继续打卡', '', '', '', '', '', '', '', '', item)
        return
      }
      var btn = waitGreenValue > 0 ? '待领取' : '去扫码打卡'
      this.initDialog('t2', item.name, '', '', btn, '打卡任务可获得', '', '', '', '已领取', recipient, waitGreenValue, `打卡任务得${greenValue}绿意值`, item)
      break
    case 6:
      //报名活动
      if (status == 2 && waitGreenValue == 0) {
        this.initDialog('t1', '任务完成', '-已完成活动报名任务-', this.data.finishedImg, '知道了')
        return
      }
      var btn = waitGreenValue > 0 ? '待领取' : '去报名'
      this.initDialog('t2', item.name, '', '', btn, '活动报名可获得', '', '', '', '已领取', recipient, waitGreenValue, `活动报名得${greenValue}绿意值`, item)
      break
       
    case 100:
      if (status === 2 && waitGreenValue === 0) {
        this.initDialog('t1', '任务完成', '-已完成浏览任务-', this.data.finishedImg, '继续浏览',null,null,null,null,null,null,null,null,item)
        return
      }
      var btn = waitGreenValue > 0 ? '待领取' : '去浏览'
      this.initDialog('t2',item.name,'','',btn,'浏览页面可获得','','','','已领取',recipient || 0,waitGreenValue,`浏览获得${greenValue}绿意值`,item)
      break
    default: 
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: item?.task?.linkUrl?.url,
          },
        },
      })
    }
    
  },
  initDialog (style, name, title, img, btn, condition, conditionTips, ltxt, lcont, rtxt, rcont, btnNum, tips, item) {
    let dialogData = this.data.dialogData
    dialogData.style = style
    dialogData.typeStr = name
    dialogData.title = title
    dialogData.img = img
    dialogData.btn = btn
    dialogData.condition = condition
    dialogData.conditionTips = conditionTips
    dialogData.ltxt = ltxt
    dialogData.lcont = lcont
    dialogData.rtxt = rtxt
    dialogData.rcont = rcont
    dialogData.btnNum = btnNum
    dialogData.tips = tips
    dialogData.item = item
    this.setData({
      maskshow: true,
      dialogShow: true,
      dialogData,
    })
    if (name == '领取成功' || name == '助力成功' || name == '打卡成功') {
      this.getUserGreenValue()
    }
  },
  /**
    * 用户点击右上角分享
    */
  onShareAppMessage: function (res) {
    let shareUrl = common.getShareUrl(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/index`)
    let shareTitle
    if (this.data.isBtShare) {
      shareTitle = '我正在参加绿意生活，帮我助力吧'
      var item = this.data.dialogData.item
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/index?fromUid=${common.getCookie('_uid')}&taskId=${item.id}`
      shareUrl = common.getShareUrl(url)
    }
    this.dialoClose()
    console.log(shareUrl)
    return {
      title: shareTitle,
      path: shareUrl,
    }
  },

  /**
     * 生命周期函数--监听页面初次渲染完成
     */
  onReady: function () {

  },

  /**
     * 生命周期函数--监听页面隐藏
     */
  onHide: function () {

  },

  /**
     * 生命周期函数--监听页面卸载
     */
  onUnload: function () {

  },

}))