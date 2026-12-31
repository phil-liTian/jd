import { goRoutePage } from '../../../../../utils/route/route.js'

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

      this.setData({
        id,
        image,
        title,
        points,
        path,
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