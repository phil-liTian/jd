// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
const Cookie_PersonalTag = '_CustomPersonalTag' //定制用户兴趣标签的cookie

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      backgroundValue: 'rgba(255, 255, 255, 0)',
      title:"任务奖励",
      activityEntity:{},
      pointType:false,
      couponType:false,
      gameType:false,
      tuanType:false,
      ActivityId:""
    },
    onLoad: function(options) {
      this.setData({
        ActivityId:options.id
      })
      this.getTask()
    },
    getTask: function() {
      let ActivityId = this.data.ActivityId;
      let postData = {
        ActivityId,
        UID:common.getUid(),
        CardNo:"",
        Mallid: app.globalData.mallId,
      }
      common.invokeAPI(this.domain + 'api/custom/CYDYC/CustomTaskActivityConfig', postData, {
        successCallback: (res)=> {
          console.log(`获取活动成功`,res)
          if (res != null && res.d != null) {
            // 插入 新增定制的route config
            let activityEntity = res.d;
            activityEntity.ActivityBackground = common.formatImgUrl(activityEntity.ActivityBackground, 750, 800, 3, 100, '_raw');
            activityEntity.ActivityImg = common.formatImgUrl(activityEntity.ActivityImg, 686, 320, 3, 100, '_raw');
            this.setData({
              activityEntity
            })
          }
        },
        errorCallback: (res)=> {
          console.log(`获取用户任务奖励列表失败--${typeof res.e == 'undefined' ? '访问异常,请重试' : res.e}`)
        },
      })
    },
    getActivityReceive: function(e) {
      let Receivetype = e.currentTarget.dataset.receivetype;
      let ActivityId = this.data.ActivityId;
      let postData = {
        ActivityId,
        Receivetype,
        UID:common.getUid(),
        CardNo:"",
        Mallid: app.globalData.mallId,
      }
      common.invokeAPI(this.domain + 'api/custom/CYDYC/CustomTaskActivityReceive', postData, {
        successCallback: (res)=> {
          console.log(`获取活动成功`,res)
          if (res != null && res.d != null) {
            if(res.d){
              common.showToast('领取成功');
              this.getTask();
            }
          }
        },
        errorCallback: (res)=> {
          console.log(`领取用户奖励失败--${typeof res.e == 'undefined' ? '访问异常,请重试' : res.e}`)
          common.showToast(res.e);
          this.getTask();
        },
      })
    },
    //去积分页面
    gotoPointsPage:function(){
      let url = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/point/list"
      common.goRoutePage(url)
    },
    //去券页面
    gotoCouponPage:function(){
      let url = getApp().globalData.domain + "a/coupon/" + getApp().globalData.mallId 
      common.goRoutePage(url)
    }
  })
)
