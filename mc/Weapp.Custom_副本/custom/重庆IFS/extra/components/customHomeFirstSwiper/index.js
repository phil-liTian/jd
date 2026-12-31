import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  options: {},
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      observer: 'getList',
    },
    autoPlay: {
      type: Number,
      value: 0,
    },
    indicatorHidden: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    current: 0,
    localList: [],
    heightList: [500],
    count: 0,
  },

  pageLifetimes: {},
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    countAdd() {
      this.data.count += 1
      const { count, list } = this.data
      if (count === list.length) {
        this.triggerEvent('loaded')
      }
    },
    getList(value) {
      this.data.count = 0
      this.setData({
        localList: value?.map(n => ({
          ...n,
          isVideo: /\.mp4$/.test(n.photo),
          coverPhoto: n.coverPhoto ? this.dealWidthImage(n.coverPhoto) : '',
        })),
      })
    },
    imageLoad(e) {
      const w = wx.getSystemInfoSync().windowWidth
      const {
        detail: { width, height },
        currentTarget: {
          dataset: { index },
        },
      } = e
      this.setData({
        [`heightList[${index}]`]: (w / width) * height,
      })
      this.countAdd()
    },
    changeHandler(e) {
      const { current } = e.detail
      const source = this.data.current
      const item = this.data.localList[current]
      const sourceItem = this.data.localList[this.data.current]
      if (item?.isVideo) {
        const video = wx.createVideoContext(`swiperVideo${current}`, this)
        video.play()
      }
      if (sourceItem?.isVideo) {
        const video = wx.createVideoContext(`swiperVideo${source}`, this)
        video.pause()
      }

      this.setData({
        current,
      })
    },
    /* 播放按钮 */
    playVideo(e) {
      const { index } = e.currentTarget.dataset
      const { localList } = this.data
      const item = localList[index]
      if (item?.isVideo) {
        const video = wx.createVideoContext(`swiperVideo${index}`, this)
        video.play()
      }
    },
    /* 暂停 */
    pauseVideo(e) {
      const { index } = e.currentTarget.dataset
      const { localList } = this.data
      const item = localList[index]
      if (item?.isVideo) {
        const video = wx.createVideoContext(`swiperVideo${index}`, this)
        video.pause()
      }
    },
    /* 监听播放 */
    onPlay(e) {
      this.changeStatus('playing', e)
    } /* 监听暂停 */,
    onPause(e) {
      this.changeStatus('pause', e)
    },
    onEnded(e) {
      this.changeStatus('', e)
    },
    changeStatus(status, e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        [`localList[${index}].status`]: status,
      })
    },
    videoMetaData(e) {
      this.countAdd()
      const {
        detail: { width, height },
        currentTarget: {
          dataset: { index },
        },
      } = e
      const w = wx.getSystemInfoSync().windowWidth
      this.setData({
        [`heightList[${index}]`]: (w / width) * height,
        [`localList[${index}].isLoaded`]: true,
      })
    },
  },
})
