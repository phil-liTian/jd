// switchMall 组件核心改造代码片段 (珠光集团)

import behavior from '../commonBehavior.js'
import { getZhuguangHomeConfig } from '../../apis/config'

Component({
  behaviors: [behavior],
  
  data: {
    mallInfoList: [],  // 商场列表
  },

  lifetimes: {
    attached() {
      this._getMallInfoList()
    },
  },

  methods: {
    /**
     * 获取商场列表,并合并配置中心 logoList
     * 关键改造点:
     *   1. 先渲染 globalData.mallInfoList 原始数据
     *   2. 异步读取配置并按 mallId 匹配合并 Logo
     *   3. 失败时仅 console.warn,不报错
     */
    _getMallInfoList() {
      const rawList = getApp().globalData.mallInfoList || []
      // 先渲染默认数据,避免空列表
      this.setData({ mallInfoList: rawList })
      if (rawList.length === 0) return

      getZhuguangHomeConfig().then(cfg => {
        const cfgList = (cfg && cfg['logoList']) || []
        if (!Array.isArray(cfgList) || cfgList.length === 0) return

        // 构建 mallId -> logo 映射
        const logoMap = {}
        cfgList.forEach(it => {
          if (it && it.mallId && it.logo) {
            logoMap[String(it.mallId)] = it.logo
          }
        })
        if (Object.keys(logoMap).length === 0) return

        // 按"城市分组 → Mall 数组"结构合并 Logo 到 Image 字段
        const merged = rawList.map(group => ({
          ...group,
          Mall: (group.Mall || []).map(mall => ({
            ...mall,
            Image: logoMap[String(mall.MallId)] || mall.Image
          }))
        }))
        this.setData({ mallInfoList: merged })
      }).catch(err => {
        console.warn('[switchMall] logoList 读取失败,保留默认', err)
      })
    },
  },
})
