import commonBehavior from '../commonBehavior'
import { getCustomComponentConfig } from '../../apis/config'
import { getCurrentPosition, filterByOnlineTime, normalizeImageItem, toRpx } from '../../extraUtils/customComponentConfig'

/* 单项未配宽高时的兜底尺寸 */
const DEFAULT_WIDTH = 335
const DEFAULT_HEIGHT = 248

Component({
  behaviors: [commonBehavior],
  properties: {
    /* home 首页 / mall 电商页 / center 个人中心，留空则按当前页面自动识别 */
    position: {
      type: String,
      value: '',
    },
  },
  data: {
    show: false,
    leftList: [],
    rightList: [],
  },
  lifetimes: {
    attached () {
      this.loadConfig()
    },
  },
  methods: {
    loadConfig () {
      const position = this.data.position || getCurrentPosition()
      if (!position) return
      getCustomComponentConfig()
        .then(cfg => {
          const group = cfg[`${position}ImgText`] || {}
          const leftList = this.pickColumn(group.leftList)
          const rightList = this.pickColumn(group.rightList)
          if (!leftList.length && !rightList.length) return
          this.setData({ show: true, leftList, rightList })
        })
        .catch(err => console.warn('[mc-custom-imgtext] 配置读取失败', err))
    },
    /* 单列：过滤掉未配图与不在上下架时间内的项，宽高与向下间距逐项生效 */
    pickColumn (list) {
      return filterByOnlineTime(Array.isArray(list) ? list : [])
        .map(cell => {
          const image = normalizeImageItem(cell)
          if (!image.src) return null
          const width = toRpx(cell.width, DEFAULT_WIDTH)
          const height = toRpx(cell.height, DEFAULT_HEIGHT)
          const gap = toRpx(cell.marginBottom, 0)
          return { ...image, style: `width:${width};height:${height};margin-bottom:${gap};` }
        })
        .filter(Boolean)
    },
  },
})
