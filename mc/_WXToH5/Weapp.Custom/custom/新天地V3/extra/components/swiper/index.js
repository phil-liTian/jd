// views/12/index.js
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  options: {
    addGlobalClass: true,
  },
  properties: {
    ua_page: {
      type: String,
    },
    idx: {
      type: Number,
    },
    componentData: {
      type: Object,
      value: {},
      observer(value) {
        this.setData(
          {
            localComponentData: {
              ...value,
              curMcwxSwiperIdx: this.data?.localComponentData?.curMcwxSwiperIdx || 0,
            },
          },
          value?.PhotoInfoList?.map((n, i) => {
            if (n.isVideo) {
              this[`videoContext${i}`] = wx.createVideoContext(`myVideo${i}`, this)
            }
          }),
        )
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    localComponentData: {},
    // componentData: {
    // PhotoInfoList: [
    //   {
    //     Photo: 'https://i1-t.mallcoo.cn/sp_mall/7e5a8df5-4768-46a2-a984-304a09afd067_750x750_4_0_80.png',
    //     TargetPageType: 2,
    //     Type: 1,
    //     CategoryID: 0,
    //     CategoryName: '',
    //     SubCategoryID: 0,
    //     SubCategoryName: null,
    //     ActivityID: 0,
    //     ActivityName: '',
    //     PhotoForWeb: '',
    //     StartTime: null,
    //     EndTime: null,
    //     Content: '',
    //     NeedLogin: false,
    //     Rank: 0,
    //     OffLineTime: null,
    //     Name: '选项1',
    //     SysfunctionResID: 0,
    //     ResDesc: '',
    //     Url: '',
    //     TarOption: null,
    //   },
    //   {
    //     Photo: 'https://i1-t.mallcoo.cn/sp_mall/7c588785-2f2c-4934-b5a7-693e84391a10_750x750_4_0_80.png',
    //     TargetPageType: 2,
    //     Type: 1,
    //     CategoryID: 0,
    //     CategoryName: '',
    //     SubCategoryID: 0,
    //     SubCategoryName: null,
    //     ActivityID: 0,
    //     ActivityName: '',
    //     PhotoForWeb: '',
    //     StartTime: null,
    //     EndTime: null,
    //     Content: '',
    //     NeedLogin: false,
    //     Rank: 0,
    //     OffLineTime: null,
    //     Name: '选项2',
    //     SysfunctionResID: 0,
    //     ResDesc: '',
    //     Url: '',
    //     TarOption: null,
    //   },
    //   {
    //     Photo: 'https://i1-t.mallcoo.cn/sp_mall/7357883e-7ed0-45f9-b645-3a855344e8a5_750x750_4_0_80.png',
    //     TargetPageType: 2,
    //     Type: 1,
    //     CategoryID: 0,
    //     CategoryName: '',
    //     SubCategoryID: 0,
    //     SubCategoryName: null,
    //     ActivityID: 0,
    //     ActivityName: '',
    //     PhotoForWeb: '',
    //     StartTime: null,
    //     EndTime: null,
    //     Content: '',
    //     NeedLogin: false,
    //     Rank: 0,
    //     OffLineTime: null,
    //     Name: '选项3',
    //     SysfunctionResID: 0,
    //     ResDesc: '',
    //     Url: '',
    //     TarOption: null,
    //   },
    //   {
    //     Photo: 'https://i1-t.mallcoo.cn/sp_mall/7e5e8c6c-2dda-446e-bb8c-66273c4021ba_750x750_4_0_80.png',
    //     TargetPageType: 2,
    //     Type: 1,
    //     CategoryID: 0,
    //     CategoryName: '',
    //     SubCategoryID: 0,
    //     SubCategoryName: null,
    //     ActivityID: 0,
    //     ActivityName: '',
    //     PhotoForWeb: '',
    //     StartTime: null,
    //     EndTime: null,
    //     Content: '',
    //     NeedLogin: false,
    //     Rank: 0,
    //     OffLineTime: null,
    //     Name: '选项4',
    //     SysfunctionResID: 0,
    //     ResDesc: '',
    //     Url: '',
    //     TarOption: null,
    //   },
    // ],
    // FocusPhotoStyle: 4,
    // IsFull: false,
    // IsBow: false,
    // DisplayWidth: 750,
    // DisplayHeight: 750,
    // PublishState: 0,
    // VideoType: 2,
    // FocusVideo: null,
    // VideoCover: '',
    // BgPhoto: null,
    // BgColor: null,
    // FontColor: null,
    // MarginTop: 0,
    // MarginLeft: 0,
    // MarginRight: 0,
    // CreatorID: 25320,
    // curMcwxSwiperIdx: 2,
    // showDots: false,
    // indicatorColor: '#fff',
    // indicatorActiveColor: '#f5a623',
    // attr: { 'padding-left': '32rpx', 'padding-right': '32rpx' },
    // swiperHeight: '686rpx',
    // auto: true,
    // play: false,
    // playTime: 0,
    // },
  },
  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    mcwxSwiperChage(e) {
      const current = e.detail.current
      const { localComponentData } = this.data
      this.triggerEvent('change', e)
      if (localComponentData.play && !localComponentData.PhotoInfoList[current].isVideo) {
        this.setData({
          ['localComponentData.play']: false,
          ['localComponentData.curMcwxSwiperIdx']: e.detail.current,
        })
        return
      }
      this.setData({
        ['localComponentData.curMcwxSwiperIdx']: e.detail.current,
      })
    },
    showVideo: function(e) {
      const { index } = e.currentTarget.dataset
      const obj = `localComponentData.play`
      this.setData(
        {
          [obj]: true,
          obj,
        },
        () => {
          this[`videoContext${index}`]?.play()
        },
      )
    },
    //隐藏停止视频播放
    hideVideo: function(e) {
      const { index } = e.currentTarget.dataset
      const obj = `localComponentData.play`
      this.setData(
        {
          [obj]: true,
          obj,
        },
        () => {
          this[`videoContext${index}`]?.pause()
        },
      )
    },
    //播放结束
    endVideo() {
      this.setData({
        [this.data.obj]: false,
      })
    },
  },
})
