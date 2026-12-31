import { goRoutePage } from '../../../../../utils/route/route.js'
import extraCommon from '../../../../utilsv3/common.js'

Component({
  properties: {
    // 积分商品数据（父组件已归一化：{ id, image, title, points, path }）
    item: {
      type: Object,
      value: {},
    },
  },

  data: {
    id: '',
    image: '',
    title: '',
    points: '0',
    path: '',
    labels: [],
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
    // 根据归一化后的数据更新展示字段
    _updateFromItem (item) {
      const id = item.id || ''
      const image = item.image || ''
      const title = item.title || ''
      const points = item.points || '0'
      const path = item.path || ''
      // 专享角标：复用 gift-waterfall 的 formatLabels（业主/办公/黑金等显图标，其余走 3 色循环）
      const labels = extraCommon.formatLabels(item.Labels || item.labels || [])

      this.setData({
        id,
        image,
        title,
        points,
        path,
        labels,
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