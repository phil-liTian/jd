// 服务网格通用组件，数据由配置中心驱动（办公服务 officeServices / 业主服务 residentServices 共用）
// 默认展示前 3 个服务，点击"更多"展开加载全部，点击"收起"仅展示前 3 个
import { getHomeConfig } from '../../apis/config'
import commonBehavior from '../commonBehavior'

// 默认收起时展示的数量
const FOLD_COUNT = 3

Component({
  behaviors: [commonBehavior],
  properties: {
    titleIcon: { type: String, value: 'https://i1.mallcoo.cn/sp_mall/8fcfk4e0-a03e-4dc9-9938-6767c82ac1e1.png' },
    // 中文标题
    titleCn: { type: String, value: '办公服务' },
    // 英文标题
    titleEn: { type: String, value: 'Work X Service' },
    // 配置中心字段名：officeServices（办公）/ residentServices（生活）
    configKey: { type: String, value: 'officeServices' },
  },
  data: {
    allServices: [],
    displayServices: [],
    expanded: false,
    canExpand: true,
    // 列表为空时隐藏整个模块
    visible: false,
  },
  lifetimes: {
    attached () {
      this._initServices()
    },
  },
  methods: {
    _initServices () {
      const { configKey } = this.data
      getHomeConfig()
        .then(cfg => {
          const list = (cfg && cfg[configKey]) || []
          if (!Array.isArray(list) || list.length === 0) return
          const services = list
            .filter(it => it && it.icon && it.name)
            .map(it => ({
              name: it.name,
              icon: it.icon,
              link: (it.link && it.link.Url) || '',
            }))
          if (services.length > 0) {
            this._applyServices(services)
          }
          // 列表为空：保持 visible=false，整个模块不渲染
        })
        .catch(err => {
          // 读取失败：保留默认服务，不报错、不白屏
          console.warn(`[home-office-services] ${configKey} 读取失败`, err)
        })
    },

    // 应用服务列表并按当前展开状态刷新展示项
    _applyServices (services) {
      this.setData({
        allServices: services,
        canExpand: services.length > FOLD_COUNT,
        visible: true,
      })
      this._refreshDisplay()
    },

    // 根据展开状态计算展示项
    _refreshDisplay () {
      const { allServices, expanded } = this.data
      const displayServices = expanded ? allServices : allServices.slice(0, FOLD_COUNT)
      this.setData({ displayServices })
    },

    // 切换展开/收起
    onFoldTap () {
      this.setData({ expanded: !this.data.expanded }, () => {
        this._refreshDisplay()
      })
    },
  },
})