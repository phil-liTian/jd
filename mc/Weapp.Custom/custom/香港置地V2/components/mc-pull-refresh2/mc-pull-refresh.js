// components/list/list.js
Component({
  /**
   * 组件的属性列表
   */
  options: {
    addGlobalClass: true,
  },
  properties: {
    theme: {
      type: String,
      value: 'alternate',
    },
    pulldownStyle: {
      type: String,
      value: '',
    },
    //加载更多的阈值
    lowerThreshold: {
      type: [String,Number],
      value: 100,
    },
    //是否显示刷新文案
    refreshText: {
      type: Boolean,
      value: false,
      observer(newVal, oldVal) {
        this.setData({
          showRefreshText: newVal,
        })
      },
    },
    // 刷新loading颜色
    backgroundTextStyle: {
      type: String,
      value: 'light', //dark
    },
    textStyle: {
      type: String,
      value: 'light', //dark
    },
    // loading动画持续时长
    refreshDuration: {
      type: [String,Number],
      value: 500,
    },
    showLoadingText: {
      type: Boolean | String,
      value:true
    },
    //启用 scroll-view 渲染增强（用于隐藏 iOS 原生滚动条等场景）
    enhanced: {
      type: Boolean,
      value: false,
    },
    //enhanced 模式下是否显示滚动条，默认显示，与原生行为一致
    showScrollbar: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    //显示下拉刷新的标志位
    showRefresh: false,
    //用来做主动触发刷新的标志位
    forceRefresh: false,
    //当前滚动高度
    nowScrollTop: 0,
    //刷新状态
    refreshStatus: 0,
    //显示刷新文案
    showRefreshText: false,
    //小球移动位置
    dotLeft: 0,
    dotRight: 0,

    refreshLoading: false,
    loading: false,
    loadingError: false,
    noData: false,
    isOver: false,
    scrollTop: '',
    showLoadingTextm:true,
  },

  observers: {
    refreshLoading(newVal, oldVal) {
      if (!newVal) {
        this.setData({
          dotLeft: 0,
          dotRight: 0,
        })
      }
      this.setData({
        showRefresh: newVal,
      })
    },


  },

  /**
   * 组件的方法列表
   */
  methods: {
    loadingStatus(type,isTrue = true){
      if(type == 2) {
        if(isTrue){
          this.setLoading({
            loading: false,
          })
        }else{
          this.setLoading({
            isOver: true,
          })
        }
      }else if(type == 1){
        if(isTrue){
          this.setLoading({
            loading: true
          })
        }
      }else if(type == 0){
        if(isTrue){
          this.setLoading({
            noData: true,
          })
        }else{
          this.setLoading({
            isOver: true
          })
        }
      }else if(type == -1){
        if(isTrue){
          this.setLoading({
            loadingError: true
          })
        }
      }
    },
    pullDownScrollTop() {
      this.setData({
        scrollTop: -1
      },() => {
        this.setData({
          scrollTop: 0
        })
      })
    },
    setRefreshLoading(isRefresh, refreshSuccess = true) {
      if (isRefresh) {
        this.setData({
          refreshLoading: isRefresh,
        })
      } else {
        this.setData({
          refreshStatus: refreshSuccess ? 3 : 4,
        })
        setTimeout(() => {
          this.setData({
            refreshLoading: isRefresh,
          })
        }, this.data.refreshDuration)
      }
    },
    setLoading(settingStatus = {}) {
      let { showRefresh } = this.data
      let defaultStatus = {
        loading: false,
        loadingError: false,
        noData: false,
        isOver: false,
      }

      let mixinStatus = {
        ...defaultStatus, ...settingStatus
      }

      this.setData(mixinStatus)

      //更新下拉刷新状态
      if(showRefresh){
        //开始刷新
        if(mixinStatus.loading){
          this.setRefreshLoading(true)
          return
        }
        //刷新失败
        if(mixinStatus.loadingError){
          this.setRefreshLoading(false,false)
          return
        }
        //刷新成功
        if(mixinStatus.isOver || mixinStatus.noData || (!mixinStatus.loading && !mixinStatus.isOver) ){
          this.setRefreshLoading(false)
        }
      }
    },
    /**
     * 开始刷新，如果wxs设定了刷新延迟，则延迟刷新，原因见wxs里面
     */
    refreshStart(options) {
      if (this.data.refreshStatus !== 2) {
        this.setData({
          refreshStatus: 2,
        })
      }
      if (options.setTimeout) {
        setTimeout(() => {
          this.refresh()
        }, options.setTimeout)
      } else {
        this.refresh()
      }
    },
    /**
     * 下拉到最大距离时震动提示
     */
    refreshMaxDown() {
      wx.vibrateShort()
    },
    /**
     * 取消了刷新
     */
    refreshCancel() {
      this.setData({
        showRefresh: false,
      })
    },
    /**
     * 对外暴露出了一个刷新事件
     */
    refresh() {
      // 刷新操作
      this.setData({
        showRefresh: true,
      })
      this.triggerEvent('refresh')
    },
    /**
     * 在父页面调用，通过wxs事件监听，主动触发刷新
     */
    forceRefresh() {
      this.setData({
        forceRefresh: true,
      })
      wx.nextTick(() => {
        this.setData({
          forceRefresh: false,
        })
      })
    },
    loadmore() {
      let { loading, isOver } = this.data
      if(loading || isOver) return
      this.triggerEvent('loadmore')
    },
    onscroll(event) {
      let { scrollTop } = event.detail
      this.setData({
        nowScrollTop: scrollTop,
      })
      this.triggerEvent('scroll', scrollTop)
    },
    refreshOutPull() {
      if (this.data.refreshStatus !== 1) {
        this.setData({
          refreshStatus: 1,
        })
      }
    },
    refreshPull() {
      if (this.data.refreshStatus !== 0) {
        this.setData({
          refreshStatus: 0,
        })
      }
    },
    setDotPosition(options) {
      let { scale } = options
      this.setData({
        dotLeft: 12 * scale,
        dotRight: 12 * scale,
      })
    },
  },
})
