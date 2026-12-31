const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp()
const siteCommon = require('../../../utils/config/site.js')
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    backgroundValue:'transparent',
    userInfo:{},
    Avatar:'',
    activeIndex:0,
    showModal:false,
    showRules:false,
    showEdit:false,
    showInfo:true,
    sexData:[{
      name:'男',
      type:1
    },{
      name:"女",
      type:2
    }],
    sex:'',
    mobile:'',
    hideMobile:'',
    tabs:[{
      name:'里程与奖励',
      type:0
    },{
      name:'历史运动',
      type:1
    },{
      name:"周运动分析",
      type:2
    }],
    rules:[{
      mile:'100公里',
      status:1
    },{
      mile:'500公里',
      status:2
    },{
      mile:'1000公里',
      status:3
    },{
      mile:'5000以上',
      status:3
    }],
    Gender:'', // 0 男  1 女
    Height:'',
    Weight:'',
    Age:'',
    customUserInfo:{},
    rankInfo:{},
    RewardInfo:{},
    SportRewardRuleList:[],
    isreward:false,
    isrewardcoupon:false,
    isrewardbonus:false,
    rewardbonus:'',
    couponrulelist:[],
    sportdistance:'',
    TotalEnergy:0,
    TotalDistance:0,
    SportWeekData:[],
    SportDayData:{},
    todaySportData:'',
    runTime:{},
    Energy:"",
    averageSecond:'',
    averageMinu:'',
    SportHistory:[],
    loadDone:false,
    weekData:[{
      name:"一",
      type:1
    },{
      name:"二",
      type:2
    },{
      name:"三",
      type:3
    },{
      name:"四",
      type:4
    },{
      name:"五",
      type:5
    },{
      name:"六",
      type:6
    },{
      name:"日",
      type:0
    }],
    weekData1:[1,2,3,4,5,6,0],
    Ranking:0,
    SumPeople:0,
    proHeight:0,
    rankHeight:'',
    isBindFace:'',
    showScreen:false,
    showSuccess:false
  },
  onPullDownRefresh:function () {
    this.onRefresh()
  },
  onRefresh(){
    //在当前页面显示导航条加载动画
    wx.showNavigationBarLoading(); 
    //显示 loading 提示框。需主动调用 wx.hideLoading 才能关闭提示框
    wx.showLoading({
      title: '刷新中...',
    })
    setTimeout(() => {
      this._isbindRunway()
      this._getBetaInfo();
    },2000)
  },
  onShow: function () {
    this._isbindRunway()
    if (wx.getStorageSync('isBindFace') && common.isLogin()) {  //从大屏进入 并注册成功之后弹出注册成功提示
      console.log('注册成功')
      this.setData({
        showSuccess:true
      })
      wx.removeStorageSync('isBindFace')
    }
    // this._getBetaInfo()
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    console.log('跑道',options)
      this._getUserInfo()
  },
  // api/custom/TGL/ShowAndHideBetaUserInfo
  bindShowInfo () {
    this.setData({
      showInfo:true
    })
    const postData = {
      MallID:getApp().globalData.mallId,
      IsHide:false
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/ShowAndHideBetaUserInfo`,postData,{
      successCallback:(res) => {
        console.log('显示',res)
      }
    })
  },
  bindHideInfo () {
    this.setData({
      showInfo:false
    })
    const postData = {
      MallID:getApp().globalData.mallId,
      IsHide:true
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/ShowAndHideBetaUserInfo`,postData,{
      successCallback:(res) => {
        console.log('隐藏',res)
      }
    })
  },
  bindeditData () {
    this.setData({
      showEdit:true
    })
  },
  bindHideEdit () {
    this.setData({
      showEdit:false
    })
  },
  bindMove () {
    return;
  },
  popupModal () {
    this.setData({
      showModal:true
    })
  },
  closeModal () {
    this.setData({
      showModal:false
    })
  },
  checkRule () {
    this.setData({
      showRules:true
    })
  },
  hideRule () {
    this.setData({
      showRules:false
    })
  },
  changeTab (e) {
    const index = e.currentTarget.dataset.index;
    this.setData({
      activeIndex:index
    })
  },
  changeSex (e) {
    console.log(e)
    const val = e.detail.value;
    const sex = this.data.sexData[val].name
    let Gender = this.data.sexData[val].type
    
    this.setData({
      sex,
      Gender
    })
  },
  _receiveGift (e) {
    const isreward = e.currentTarget.dataset.isreward 
    const RuleNo = e.currentTarget.dataset.ruleno 
    const isrewardcoupon = e.currentTarget.dataset.isrewardcoupon
    const isrewardbonus = e.currentTarget.dataset.isrewardbonus
    const rewardbonus = e.currentTarget.dataset.rewardbonus
    const couponrulelist = e.currentTarget.dataset.couponrulelist
    const isDone =  e.currentTarget.dataset.isdone
    const sportdistance =  e.currentTarget.dataset.sportdistance
    const postData = {
      RuleNo,
      MallId:getApp().globalData.mallId
    }
    this.setData({
      isDone,
      isreward,
      isrewardcoupon,
      isrewardbonus,
      rewardbonus,
      couponrulelist,
      sportdistance
    })
    if (!isDone) {
      this.setData({
        showModal:true
      })
      return;
    }
    if (isDone && isreward) {  //已领取
      this.setData({
        showModal:true
      })
      return;
    }
    if (!isreward && isDone) {  //领取奖励
      common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/ReceiveRewardsByRuleNo`,postData,{
        successCallback:(res) => {
          this.setData({
            showModal:true
          })
        },
        errorCallback:(err) => {
          common.showToast(err.e)
        }
      })
    }
  },
  formatSeconds (value) {
    var secondTime = parseInt(value)   //秒
    var minuteTime = 0; //分
    var hourTime = 0; //小时
    var resulTime = {};
    if (secondTime > 60) {
      minuteTime = parseInt(secondTime / 60); //获取分钟，除以60取整数，得到整数分钟
      secondTime = parseInt(secondTime % 60)  //获取秒数，秒数取佘，得到整数秒数
      if (minuteTime > 60) {  //如果分钟大于60，将分钟转换成小时
      //获取小时，获取分钟除以60，得到整数小时
      hourTime = parseInt(minuteTime / 60);
      //获取小时后取佘的分，获取分钟除以60取佘的分
      minuteTime = parseInt(minuteTime % 60);
      }
    } 
    resulTime.secondTime = parseInt(secondTime)
    if (minuteTime > 0) {
      resulTime.minuteTime = parseInt(minuteTime)
    } else {
      resulTime.minuteTime = '00'
    }
    if (hourTime > 0) {
      resulTime.hourTime = parseInt(hourTime)
    } else {
      resulTime.hourTime = '00'
    }
    return resulTime
  },
  hideScreen () {
    this.setData({
      showScreen:false,
      showSuccess:false
    })
  },
  _isbindRunway () {
    let data = {
      mallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/IsBetaUserBind`,data,{
      successCallback:(res) => {
        this.setData({
          isBindFace:res.d
        })
        if (!res.d) {
          this.setData({
            showScreen:true,
            loadDone:true,
            SportDayData:null
          })
        } else {
          this._getBetaInfo()
        }
      }
    })
  },
  _getBetaInfo () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    const weekData = this.data.weekData;
    common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/GetBetaUserSportData`,postData,{
      successCallback:(res) => {
        wx.hideNavigationBarLoading();
        wx.hideLoading()
        //停止下拉刷新
        wx.stopPullDownRefresh();
        this.setData({
          loadDone:true
        })
        const userInfo = res.d.UserInfo
        const rankInfo = res.d.RankInfo
        if (rankInfo) {
         const Ranking =  rankInfo.Ranking;
         const SumPeople =  rankInfo.SumPeople;
        //  const Ranking =  100;
        //  const SumPeople = 100;
         if (SumPeople) {
          this.setData({
            SumPeople
           })
         }
         if (Ranking) {
           const rankHeight = Ranking / SumPeople * 100;
           console.log('rankHeight',rankHeight)
          const proHeight = ((1 - Ranking / SumPeople) * 100).toFixed(1)
          this.setData({
            rankHeight,
            proHeight,
            Ranking,
           })
           if (Ranking == SumPeople) {
            this.setData({
              proHeight:100,
              rankHeight:1
             })
           }
         }
        }
        const RewardInfo = res.d.RewardInfo
        if (RewardInfo) {
          const TotalDistance = res.d.RewardInfo.TotalDistance / 1000
          const TotalEnergy = res.d.RewardInfo.TotalEnergy
          const SportRewardRuleList = res.d.RewardInfo.SportRewardRuleList
          for (const iterator of SportRewardRuleList) {
            if (TotalDistance >= iterator.SportDistance) {
              iterator.isDone = true
            } else {
              iterator.isDone = false
            }
          }
          this.setData({
            TotalDistance,
            TotalEnergy,
            SportRewardRuleList
          })
        }
             
    
        const SportWeekData = res.d.SportWeekData
        if (SportWeekData.length>0) {
          for (const iterator of SportWeekData) {
            iterator.weeks = JSON.parse(JSON.stringify(weekData))
          }
          for (const item of SportWeekData) {
            var arr1 = item.DayList;
            const weeks = item.weeks;
            for (let j= 0; j < arr1.length;j++) {
              let index = arr1[j] - 1
              console.log('index',index)
              if (index == -1) {
                index =6
              }
              weeks[index].light = true
            }
          }
        }
        const SportDayData = res.d.SportDayData
        const showInfo = !res.d.UserInfo.IsHide
        const SportHistory = res.d.SportHistory;
        if (SportHistory) {
          for (const iterator of SportHistory) {
            iterator.Distance =  (iterator.Distance / 1000).toFixed(2)
          }
        }
        if (SportDayData) {  //当天数据
          const todaySportData = (SportDayData.Distance / 1000).toFixed(2)
          const AveragePace = SportDayData.AveragePace
          const averageSecond = parseInt(AveragePace % 60)
          const averageMinu = parseInt(AveragePace / 60)
          const SportTime = SportDayData.SportTime
          const runTime = this.formatSeconds(SportTime)
          const Energy = SportDayData.Energy
          this.setData({
            todaySportData,
            runTime,
            Energy,
            averageSecond,
            averageMinu,
          })
        }
        this.setData({
          customUserInfo:userInfo,
          rankInfo,
          RewardInfo,
          SportWeekData,
          SportDayData,
          showInfo,
          SportHistory,
        })
      },
      errorCallback:() => {
        wx.hideNavigationBarLoading();
        wx.hideLoading()
        //停止下拉刷新
        wx.stopPullDownRefresh();
        this.setData({
          loadDone:true
        })
      }
    })
  },
  _getUserInfo () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    const api = `${app.globalData.domain}api/user/user/GetUserAndMallCard`
    common.invokeAPI(api,postData,{
      successCallback:(res) => {
        console.log('success---个人信息',res)
        res.d.Avatar = common.getAvatar(res.d.Avatar, 320, 320);
        const mobile = common.getCookie(siteCommon.Cookie_Mobile)
        const hideMobile =  mobile.substring(0, 3)+"******"+mobile.substr(mobile.length-2);
        this.setData({
          mobile,
          hideMobile,
          userInfo:res.d,
          Avatar:common.getAvatar(res.d.Avatar, 320, 320)
        })
      }
    })
  },
  bindAge (e) {
    const vlaue = e.detail.value;
    this.setData({
      Age:vlaue
    })
  },
  bindWeight (e) {
    const vlaue = e.detail.value;
    this.setData({
      Weight:vlaue
    })
  },

  bindHeight (e) {
    const vlaue = e.detail.value;
    this.setData({
      Height:vlaue
    })
  },
  subForm () {
    const Height = this.data.Height;
    const Weight = this.data.Weight;
    const Age = this.data.Age;
    const Gender = this.data.Gender;
    const postData = {
      Height,
      Weight,
      Age,
      Gender,
      MallID:getApp().globalData.mallId
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/UpdateBetaUserInfo`,postData,{
      successCallback:(res) => {
        console.log('res',res)
        this.setData({
          showEdit:false
        })
        this._getBetaInfo()
      },
      errorCallback:(err) => {
        common.showToast(err.e)
      }
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))