Component({
  properties: {
    current: {
      type: String,
      value: '',
    },
  },

  data: {
    tabbarList: [
      // {
      //   name: '新奇特',
      //   icon: 'icon3-tabbar-1',
      //   src: '/custom/newstrange/index/index',
      //   checked: true,
      // },
      {
        name: '首页',
        icon: 'icon3-tabbar-2',
        src: '/custom/home/index/index',
        checked: false,
      },
      {
        name: '停车',
        icon: 'icon3-tabbar-3',
        src: '/views/park/index_1/index',
        checked: false,
      },
      {
        name: '我的',
        icon: 'icon3-tabbar-4',
        src: '/views/user/center_c/center',
        checked: false,
      },
    ],
  },

  ready () {
    wx.createSelectorQuery().in(this).select('#parkMenu').boundingClientRect((rect) => {
      if (rect != null) {
        this.triggerEvent('load', { bottom: rect.height })
      }else{
        this.triggerEvent('load', { bottom: 0 })
      }
    }).exec()
  },

  methods: {
    checktab: function (e) {
      var cur = e.currentTarget.dataset.current
      var tabbarList = this.data.tabbarList
      tabbarList.forEach(item => {
        item.checked = false
      })
      tabbarList[cur].checked = true
      wx.redirectTo({
        url: tabbarList[cur].src,
      })
      this.setData({
        tabbarList: tabbarList,
      })
    },
  },
})
