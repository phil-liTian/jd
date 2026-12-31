// formePackage/components/navbar/index.js
Component({
  options: {
    multipleSlots: true // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    navbarData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {}

    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    statusBarHeight: 0, // 状态栏高度

    navbarHeight: 0, // 顶部导航栏高度

    navbarBtn: { // 胶囊位置信息

      height: 0,

      width: 0,

      top: 0,

      bottom: 0,

      right: 0

    }
  },



  attached: function () {

    wx.getSystemInfo({ // 获取设备信息

      success: (res) => {

        let statusBarHeight = res.statusBarHeight
        let headerPosi = wx.getMenuButtonBoundingClientRect() // 胶囊位置信息
        /**
         * wx.getMenuButtonBoundingClientRect() 坐标信息以屏幕左上角为原点
         * 菜单按键宽度： 87
         * 菜单按键高度： 32
         * 菜单按键左边界坐标： 278
         * 菜单按键上边界坐标： 26
         * 菜单按键右边界坐标： 365
         * 菜单按键下边界坐标： 58
         */

        let btnPosi = { // 胶囊实际位置，坐标信息不是左上角原点

          height: headerPosi.height,

          width: headerPosi.width,

          // 胶囊top - 状态栏高度

          top: headerPosi.top - statusBarHeight,

          // 胶囊bottom - 胶囊height - 状态栏height （现胶囊bottom 为距离导航栏底部的长度）

          bottom: headerPosi.bottom - headerPosi.height - statusBarHeight,

          // 屏幕宽度 - 胶囊right

          right: res.screenWidth - headerPosi.right

        }
        this.setData({
          statusBarHeight: statusBarHeight,
          navbarHeight: headerPosi.bottom + btnPosi.bottom, // 原胶囊bottom + 现胶囊bottom
          navbarBtn: btnPosi

        },()=>{
          let myEventOption = {
            bubbles: false,
            composed: false,
            capturePhase: false
          } // 触发事件的选项
          let myEventDetail = {
            ...this.data
          }
          this.triggerEvent('ready', myEventDetail, myEventOption)
        })
      },

    })






  },

  /**
   * 组件的方法列表
   */
  methods: {
    goBack(){
     let ps = getCurrentPages();
     console.log(ps)
     let isShopPage = ps.some(item=>item.route == 'formePackage/pages/j_shop/index');
     if(isShopPage){
      this.triggerEvent("navbarBack");
       return;
     }
     if(ps.length <= 1){
      wx.reLaunch({
        url: '/formePackage/pages/j_index/index',
      })
       return;
     }
     console.log('jin')
      wx.navigateBack()
    }
  }
})