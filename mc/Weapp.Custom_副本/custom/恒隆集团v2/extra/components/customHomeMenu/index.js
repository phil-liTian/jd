import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import {getModulesByName} from '../../apis/common'
Component({
  behaviors: [commonBehavior],
  properties: {
  },
  data: {
    ...(function () {
      return {
        showMore: false,
        showMenus: [],
      }
    })(),
  },
  ready () {
    getModulesByName({
      templateName: '恒隆集团首页配置',
    }).then(res => {
      if (!res.d.data) {
        return
      }
      const templateList = res.d.data
      this.setData({
        templateList,
      })
      this.init(templateList)
    })
  },
  methods: {
    openMoreModal () {
      this.setData({
        showMore: true,
      })
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      const handler = url?.replace(/.*#/, '')
      if(handler && this[handler]) {
        this[handler]?.()
        return
      }
      if (url) {
        common.goRoutePage(url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    init (templateList) {
      if(!templateList) {
        return
      }
      const config = templateList.find(n => n.name === '恒隆集团-小程序-首页-菜单组件') || {elementList: []}
      const {elementList } = config
      const menus = elementList.map(n => {
        const {property: {photo, name}, linkConfig} = n
        return {
          photo: photo?.value,
          name: name?.value,
          url: linkConfig?.url,
        }
      })
      this.setData({
        menus: menus.filter(n => !/^https:\/\/m(-t)?.mallcoo.cn#/.test(n.url)),
        showMenus: menus?.slice(0, 4),
      })
    },
    close () {
      this.setData({
        showMore: false,
      })
    },
  },
})
