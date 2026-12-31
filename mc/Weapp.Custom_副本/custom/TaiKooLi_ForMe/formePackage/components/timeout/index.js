// formePackage/components/timeout/index.js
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
    isShow:false,
    time:3,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showTimeoutModel(){
      this.setData({
        isShow:true,
        time:3
      },()=>{
        this.countDown();
      })
      setTimeout(() => {
        let ps = getCurrentPages() || [];
        if(ps[0]['route'] != 'formePackage/pages/j_camera/friends')return;
        wx.reLaunch({
          url: '/formePackage/pages/j_index/index',
        })
      }, 3000);
    },
    countDown(){
      if(this.data.time <= 0)return;
      setTimeout(() => {
        this.setData({
          time:this.data.time - 1
        })
        this.countDown();
      }, 1000);
    }
  }
})
