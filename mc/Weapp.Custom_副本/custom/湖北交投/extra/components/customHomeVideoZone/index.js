import commonBehavior from '../commonBehavior.js'

// 湖北交投视频号
const finderUserName = 'sphwQ39Q32RjmF7'

Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer (val) {
        const list = val && val.homeVideo
        console.log('[videoZone] observer customConfig.homeVideo:', JSON.stringify(list))
        if (!list || !list.length) {
          console.log('[videoZone] homeVideo 为空，不渲染')
          return
        }
        // name 即 feedToken（格式 token/xxx，原样保留），openChannelsActivity 需要 feedId
        // picture=封面图，点击封面后调 openChannelsActivity 直接跳转视频号视频全屏播放
        const videoList = list.map((n, i) => ({
          id: i,
          feedToken: n.name || '',
          cover: n.picture || '',
        })).filter(n => n.feedToken)
        console.log('[videoZone] 解析后 videoList:', JSON.stringify(videoList))
        this.setData({
          videoList,
        })
      },
    },
  },
  data: {
    // 视频号列表（全部）
    videoList: [],
    finderUserName,
    // 右箭头图标
    arrowIcon: 'https://i1.chudy.cn/sp_mall/8fdef1a6-a2c8-4ddd-8146-e2b14cec79ac.png',
    // 楼层背景图 686×401
    zoneBgImage: 'https://i1.chudy.cn/sp_mall/8ed1fde0-dede-4a00-a630-94c7ca107621.png',
  },
  methods: {
    // 点击右箭头打开视频号主页
    onOpenVideoHome () {
      wx.openChannelsUserProfile({
        finderUserName,
        fail (err) {
          console.log('[videoZone] 打开视频号主页失败', err)
        },
      })
    },
    // 点击封面图，直接跳转视频号视频全屏播放
    onPlayVideo (e) {
      const { feedtoken } = e.currentTarget.dataset
      console.log('[videoZone] onPlayVideo feedToken:', feedtoken)
      if (!feedtoken) {
        // 无 feedToken，兜底打开视频号主页
        console.log('[videoZone] 无 feedToken，兜底打开视频号主页')
        wx.openChannelsUserProfile({
          finderUserName,
          fail (err) {
            console.log('[videoZone] 打开视频号主页失败', err)
          },
        })
        return
      }
      wx.openChannelsActivity({
        feedId: feedtoken,
        finderUserName,
        fail (err) {
          console.log('[videoZone] openChannelsActivity 失败，feedToken:', feedtoken, '兜底打开视频号主页', err)
          wx.openChannelsUserProfile({
            finderUserName,
            fail (err2) {
              console.log('[videoZone] 打开视频号主页失败', err2)
            },
          })
        },
      })
    },
  },
})
