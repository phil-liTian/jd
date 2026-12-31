// formePackage/components/activity/index.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    activityData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        if(newVal && newVal.turnOn == 1){
          this.showActivity();
        }
      }

    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    activityVisible:false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showActivity(){
      this.setData({
        activityVisible:true
      })
    },
    closeActivity(){
      this.setData({
        activityVisible:false
      })
    },
    receiveActivity(){
      let activityData = this.data.activityData || {};
      if(!activityData.path){
        wx.showToast({
          title: '暂无活动地址',
          icon:'none',
        })
        this.closeActivity();
        return;
      }
      console.log(activityData,'活动弹窗数据')
      wx.reLaunch({
        url: activityData.path,
      })
    },
  }
})
