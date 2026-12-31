import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { extractLinkUrl, toArray } from '../../../extraUtils/customComponentConfig'
import { getActiveBannerGroup } from '../../../extraUtils/activityMode'

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    list: [],
    current: 0,
    interval: 5000,
    autoplay: true,
    displayPosition: 'top',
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
          const { active, group } = getActiveBannerGroup(config[HOME_KEYS.banner])
          const list = this.normalizeList(group.bannerList)
          if (!list.length) return // 空配置：不渲染、不占位

          // interval 为 0 表示不自动轮播，不能用 || 兜底
          const sec = group.interval == null ? 5 : Number(group.interval)
          // 活动模式默认全屏裁剪（full），非活动模式默认按比例（top）
          const defaultPosition = active ? 'full' : 'top'
          this.setData({
            show: true,
            list,
            autoplay: sec > 0,
            interval: (sec > 0 ? sec : 5) * 1000,
            displayPosition: group.displayPosition || defaultPosition,
          }, () => {
            this.playCurrentVideo()
            this.setupVisibilityObserver()
          })
        })
        .catch(() => {})
    },
    /* 后台 list 控件原生支持拖拽排序，数组顺序即展示顺序，无需 sort/isCover 字段 */
    normalizeList (list) {
      return toArray(list)
        .map((item, idx) => ({
          idx,
          src: (item.media && item.media.url) || '',
          mediaType: (item.media && item.media.mediaType) || '',
          url: extractLinkUrl(item.mediaLink),
        }))
        .filter(item => item.src)
    },

    onSwiperChange (e) {
      this.setData({ current: e.detail.current }, () => {
        this.playCurrentVideo()
      })
    },

    /* 切换到视频项自动播放，切走自动暂停 */
    playCurrentVideo () {
      const { list, current } = this.data
      // 先暂停所有视频
      list.forEach(item => {
        const media = this.selectComponent(`#media-${item.idx}`)
        media && media.pause && media.pause()
      })
      // 当前项是视频则播放
      const cur = list[current]
      if (cur) {
        const media = this.selectComponent(`#media-${cur.idx}`)
        media && media.play && media.play()
      }
    },

    /* 暂停所有视频（滚出视图时调用） */
    pauseAllVideos () {
      const { list } = this.data
      list.forEach(item => {
        const media = this.selectComponent(`#media-${item.idx}`)
        media && media.pause && media.pause()
      })
    },

    /* 监听 banner 是否在视口内：滚出暂停视频/轮播，滚回恢复 */
    setupVisibilityObserver () {
      if (this._observer) return
      this._observer = this.createIntersectionObserver()
      this._observer.relativeToViewport().observe('.wbc-banner', (res) => {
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

    /* 下滑箭头：滚过整个 Banner，露出下方内容区 */
    onArrowTap () {
      this.createSelectorQuery()
        .select('.wbc-banner')
        .boundingClientRect(rect => {
          if (rect) wx.pageScrollTo({ scrollTop: rect.height, duration: 300 })
        })
        .exec()
    },
  },
})
