import common from '../../../utils/common'
import parseTemplate from '../../extraUtils/parseTemplate'
import {getModulesByName} from '../../../extra/apis/common'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
  },
  /**
   * 组件的初始数据
   */
  data: {
    tablist: [],
    curtab: 0,
  },
  ready () {
    this.getwaterdata()
  },
  created (){
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 获取tab切换瀑布流数据
    getwaterdata () {
      getModulesByName({
        configNo: '212',

      }).then(res => {
        if (res?.d) {
          let result = res?.d.data

          // 限时优惠列表
          let list = result.filter((item) => {
            return item.name === '限时优惠' || item.moduleId === 'limitDiscount'
          })

          let pbList = list[0].elementList
          pbList.forEach((item)=>{
            item.txt1 = item.property.module1ele0.value
            item.txt2 = item.property.module1ele1.value
            item.url = item.linkConfig?.url
            item.p = common.formatImgUrl(item.property.module1ele2.value, 356, 356, 3, 100, '_raw')
          })

          let config2 = result.find((item) => {
            return item.moduleId === 'limitDiscountConfig'
          })
          const componentConfig = parseTemplate(config2?.elementList?.[0], ['titleBg', 'hasTitle', 'title', 'contentBg'])

          this.setData({
            pbList,
            config: {
              title: componentConfig.title,
              hasTitle: componentConfig.hasTitle === '1',
              titleBg: common.formatImgUrl(componentConfig.titleBg, null, null, 1, 100, '_raw'),
              componentBg: common.formatImgUrl(componentConfig.contentBg, null, null, 1, 100, '_raw'),
            },
          })
        }
      })
    },
    // 跳转
    linktap (e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
  },
})
