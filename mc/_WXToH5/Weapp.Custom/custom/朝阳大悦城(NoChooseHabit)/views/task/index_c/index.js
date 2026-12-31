// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      activityEntity:{},
      ActivityId:""
    },
    onLoad: function(options) {
      this.setData({
        ActivityId:options.id
      })
    //this.getTask();
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getTask();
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
          console.log(`获取活动任务成功`,res)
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
          console.log(`获取用户任务列表失败--${typeof res.e == 'undefined' ? '访问异常,请重试' : res.e}`)
          common.showToast(res.e);
        },
      })
    },
    showExplain:function(e){
      let index = e.currentTarget.dataset.index;
      let isShow = this.data.activityEntity.SubTasks[index].isShowExplain?this.data.activityEntity.SubTasks[index].isShowExplain:false
      this.setData({
        [`activityEntity.SubTasks[${index}].isShowExplain`]:!isShow
      })
    },
    gotoAward:function(){
      let url = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/task/award?id="+this.data.ActivityId
      common.goRoutePage(url)
    }
  })
)
