/* 加载态占位图（与 mc-image 组件保持一致，来源 Figma 设计稿） */
const LOADING_SRC = 'https://i1.mallcoo.cn/sp_mall/8fe6med7-4281-4f17-9c19-58691f135772.png'
const ERROR_SRC = 'https://i1.mallcoo.cn/sp_mall/86e6mb24-d0a1-44b8-9c02-516336da54e1.png'

/* 根据文件扩展名或 mediaType 自动判断图片/视频，视频转 v1 CDN 域名 */
function getMedia (src, mediaType) {
  const videoSrc = src && src.replace(/\//g, '').replace(/sp_mall/, 'sp_mall/') || ''
  const isVideo = mediaType === 'video' || (videoSrc && /\.(avi|mp4|mov|wmv|flv|mkv|webm|m2ts|mts|h265|hevc)/.test(videoSrc))
  const { domain } = (getApp() && getApp().globalData) || {}
  const isTest = !domain || domain.includes('m-t.mallcoo.cn')
  return {
    type: isVideo ? 'video' : 'image',
    src: isVideo
      ? `https://${isTest ? 'v1-t' : 'v1'}.mallcoo.net/${videoSrc}`.split('?')[0]
      : src,
  }
}

Component({
  properties: {
    src: {
      type: null,
      optionalTypes: [String],
      value: '',
    },
    /* mediaType 由后台配置显式指定，不传则按扩展名猜 */
    mediaType: { type: String, value: '' },
    mode: { type: String, value: 'aspectFill' },
    /* 视频是否循环 */
    loop: { type: Boolean, value: true },
    /* 视频是否静音 */
    muted: { type: Boolean, value: true },
  },
  data: {
    isVideo: false,
    localSrc: '',
    videoLoading: true,
    videoError: false,
    loadingSrc: LOADING_SRC,
    errorSrc: ERROR_SRC,
  },
  observers: {
    'src, mediaType' (value, mediaType) {
      const media = getMedia(value, mediaType)
      const isVideo = media.type === 'video'
      this.setData({
        isVideo,
        localSrc: media.src,
        videoLoading: isVideo,
        videoError: false,
      })
    },
  },
  methods: {
    /* 视频元数据、播放和进度事件均可隐藏加载占位 */
    onLoadedMetadata () {
      this.onVideoLoaded()
    },
    onVideoPlay () {
      this.onVideoLoaded()
    },
    onVideoTimeupdate () {
      this.onVideoLoaded()
    },
    /* 视频可播放/开始播放即隐藏加载占位 */
    onVideoLoaded () {
      if (!this.data.videoLoading) return
      this.setData({ videoLoading: false })
    },
    /* 视频加载失败，显示失败占位 */
    onVideoError () {
      this.setData({ videoLoading: false, videoError: true })
    },
    /* CDN 已支持 Range 请求，视频 URL 直接交给 video 组件流式播放；
       每次现建 context，避免 video 节点重建后旧 context 失效 */
    play () {
      wx.createVideoContext('wbcVideo', this).play()
    },
    pause () {
      wx.createVideoContext('wbcVideo', this).pause()
    },
  },
})
