import { getPageUrl } from '../../../../extraUtils/extraUtils'
import { goRoutePage } from '../../../../../utils/route/route.js'
import { formatLabels } from '../../../../utilsv3/common.js'

// 会员领券详情页路径（web: a/hui/{mallId}/promotion/detail?id=xxx → /views/hui/promotion/detail）
const buildPromotionDetailUrl = () => {
  const urls = getPageUrl([{ name: 'detail', pre: 'hui', next: 'promotion/detail' }])
  return urls.detailUrl
}

Component({
  properties: {
    // 优惠券数据（来自接口 PromotionModelList 的单项）
    item: {
      type: Object,
      value: {},
    },
  },

  computed: {},

  data: {
    bgImage: 'https://i1.mallcoo.cn/sp_mall/8ab3f766-80aa-40c5-9800-314107e123c0.png',
    arrowImage: 'https://i1.mallcoo.cn/sp_mall/87b5h9df-f5c0-457e-89c4-a923b35168fa.png',
    // 计算后的展示字段（由 item 映射）
    name: '',
    condition: '',
    discount: '',
    validTime: '',
    received: false,
    path: '',
    tags: [],
  },

  observers: {
    'item' (val) {
      if (!val || typeof val !== 'object') return
      this._updateFromItem(val)
    },
  },

  lifetimes: {
    attached () {
      if (this.data.item && typeof this.data.item === 'object') {
        this._updateFromItem(this.data.item)
      }
    },
  },

  methods: {
    // 根据接口原始数据更新展示字段
    _updateFromItem (item) {
      const name = item.Name || ''
      const condition = item.PayAmount !== null && item.PayAmount !== undefined ? String(item.PayAmount) : '0'
      const discount = item.PayBonus !== null && item.PayBonus !== undefined ? String(item.PayBonus) : '0'
      const validTime = item.StartTime || item.EndTime || ''
      const path = `${buildPromotionDetailUrl()}?id=${item.ID || item.Id || item.id || ''}`
      const tags = formatLabels(item.ActLabels)
    
      this.setData({
        image: item.PhotoSmall || item.Photo, 
        name,
        condition,
        discount,
        validTime,
        path,
        tags,
      })
    },

    // 点击跳转详情页
    onTap () {
      const { path } = this.data
      if (path) {
        goRoutePage(path)
      }
    },
  },
})