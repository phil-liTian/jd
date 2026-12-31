import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extraUtils/customComponentConfig'

/* 视频+图片最多 9 个（需求约定） */
const MAX_COUNT = 9

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    list: [],
    current: 0,
    autoplay: true,
    interval: 5000,
    inView: true,
  },

  lifetimes: {
    attached () {
      this.load()
    },
    detached () {
      this.teardownVisibilityObserver()
    },
  },

  methods: {
    /* 配置驱动渲染；首次 attached 与下拉刷新广播（homeRefreshBehavior）共用 */
    load () {
      return getHomeConfig()
        .then(config => {
          const cfg = config[HOME_KEYS.cardBanner] || {}
          const list = this.normalizeList(cfg.bannerList)
          if (!list.length) return

          const sec = cfg.interval == null ? 5 : Number(cfg.interval)
          this.setData({
            list,
            autoplay: sec > 0,
            interval: (sec > 0 ? sec : 5) * 1000,
          }, () => {
            this.playCurrentVideo()
            this.setupVisibilityObserver()
          })
        })
        .catch(() => {})
    },
    /* 后台 list 拖拽排序即展示顺序，过滤无图项，截断至 MAX_COUNT */
    normalizeList (list) {
      return toArray(list)
        .map((item, idx) => ({
          idx,
          src: (item.media && item.media.url) || '',
          mediaType: (item.media && item.media.mediaType) || '',
          url: extractLinkUrl(item.mediaLink),
        }))
        .filter(item => item.src)
        .slice(0, MAX_COUNT)
    },

    changeHandler (e) {
      this.setData({ current: e.detail.current }, () => {
        this.playCurrentVideo()
      })
    },

    /* 切到视频项自动播放，切走自动暂停 */
    playCurrentVideo () {
      const { list, current } = this.data
      list.forEach(item => {
        const media = this.selectComponent(`#media-${item.idx}`)
        media && media.pause && media.pause()
      })
      const cur = list[current]
      if (cur) {
        const media = this.selectComponent(`#media-${cur.idx}`)
        media && media.play && media.play()
      }
    },

    pauseAllVideos () {
      const { list } = this.data
      list.forEach(item => {
        const media = this.selectComponent(`#media-${item.idx}`)
        media && media.pause && media.pause()
      })
    },

    /* 滚出视口暂停视频/轮播，滚回恢复 */
    setupVisibilityObserver () {
      if (this._observer) return
      this._observer = this.createIntersectionObserver()
      this._observer.relativeToViewport().observe('.wbc-card-banner', (res) => {
        const inView = res.intersectionRatio > 0
        if (inView === this.data.inView) return
        this.setData({ inView }, () => {
          if (inView) {
            this.playCurrentVideo()
          } else {
            this.pauseAllVideos()
          }
        })
      })
    },

    teardownVisibilityObserver () {
      if (this._observer) {
        this._observer.disconnect()
        this._observer = null
      }
    },
  },
})
