// memberCard 组件核心改造代码片段 (珠光集团)

import behavior from '../commonBehavior.js'
import { getUserAndMallCard2 } from '../../apis/common'
import { getZhuguangHomeConfig } from '../../apis/config'

Component({
  behaviors: [behavior],

  data: {
    // 会员卡背景图(由配置中心注入)
    // 为空时使用 scss 中的默认渐变兜底
    bgImage: '',
    userInfo: {},
  },

  lifetimes: {
    attached() {
      // 读取后台配置:会员卡背景图
      this._loadBgImage()
    },
  },

  methods: {
    /**
     * 读取配置中心 bgImage
     * 关键改造点:
     *   1. 使用 getZhuguangHomeConfig 读取配置
     *   2. 有值则 setData,无值则保留 scss 默认渐变
     *   3. 失败时仅 console.warn
     */
    _loadBgImage() {
                                                                                                                                                                                                     
        console.warn('[memberCard] bgImage 读取失败,使用默认背景', err)
      })
    },
  },
})
