// components/tipview/tipview.js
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
        isShow: false, // 组件显示控制
    },

    lifetimes: {
        attached() {
          // 此处可根据项目自定义需求实现控制，如定位点在某一poi附近或在某一地理围栏区域中
          setTimeout(() => {
            this.setData({
              isShow: true
            })
          }, 2000);
        },
    },

    /**
     * 组件的方法列表
     */
    methods: {

    }
})
