import commonBehavior from '../commonBehavior.js'
import { getCustomConfig } from '../../apis/common.js'
import common from '../../../utils/common'

Component({
  behaviors: [commonBehavior],

  data: {
    tabs: [],
    activeTabIndex: 0,
    activeSectionData: null,
    customSections: [],
    loaded: false,
    swiperCurrent: 0,
  },

  lifetimes: {
    attached () {
      this.getConfig()
    },
  },

  methods: {
    /**
     * 获取配置中心数据并更新组件
     */
    getConfig () {
      getCustomConfig({ key: 'HjHomeCustomSection' }) // eslint-disable-line
        .then(res => {
          const raw = res?.data?.configValuesJson
          if (!raw) return
          const cfg = JSON.parse(raw)

          // 新配置结构：3个固定Tab，key带编号后缀（name_1, bgImage_1...）
          const customSections = [1, 2, 3].map((n) => {
            const name = cfg[`name_${n}`]
            const bgImageRaw = cfg[`bgImage_${n}`] || ''
            const bgImage = bgImageRaw ? common.formatImgUrl(bgImageRaw, 750, 0, 3, 80) : ''
            const autoplay = cfg[`autoplay_${n}`] === 'true'
            const interval = parseInt(cfg[`interval_${n}`], 10) || 3000
            const items = (cfg[`items_${n}`] || []).map(item => ({
              ImageUrl: common.formatImgUrl(item.ImageUrl || '', 480, 480, 3, 80),
              JumpUrl: item.JumpUrl?.Url || '',
              Title: item.Title || '',
              SubTitle: item.SubTitle || '',
              Tag: item.Tag || '',
              DateIcon: item.DateIcon ? common.formatImgUrl(item.DateIcon, 44, 48, 3, 80) : '',
            }))
            return { name, bgImage, autoplay, interval, items }
          })

          const tabs = customSections.map((s, i) => ({
            name: s.name,
            isActive: i === 0,
          }))

          this.setData({
            customSections,
            tabs,
            activeTabIndex: 0,
            activeSectionData: customSections[0] || null,
            loaded: true,
          })
        })
        .catch(err => {
          console.warn('[hj-custom-section] 配置读取失败，使用默认值', err)
        })
    },

    /**
     * 板块标签点击切换
     */
    onSectionTabTap (e) {
      const index = e.currentTarget.dataset.index
      if (index === this.data.activeTabIndex) return

      const tabs = this.data.tabs.map((t, i) => ({
        ...t,
        isActive: i === index,
      }))
      this.setData({
        tabs,
        activeTabIndex: index,
        activeSectionData: this.data.customSections[index] || null,
        swiperCurrent: 0,
      })
    },
  },
})