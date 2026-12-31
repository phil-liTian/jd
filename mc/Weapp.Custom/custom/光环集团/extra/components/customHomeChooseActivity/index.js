import common from '../../../utils/common.js'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {setImages} from '../../extraUtils/setImageTemplate'
import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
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
    this.getConfig()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getConfig () {
      getDataByTemplate('211', 'tabConfig', ['tabBg', 'contentBg']).then(res => {
        this.setData({
          tabConfig: setImages(res?.list?.[0],['tabBg', 'contentBg']),
        })
      })

      getModulesByName({
        configNo: '211',
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const list = res.d.data?.filter(item => item.moduleId !== 'tabConfig' && item.show)?.map(n => {
          return {
            name: n.name,
            list: n.elementList?.map(n => parseTemplate(n, ['time', 'title', 'position', 'photo','height'])),
          }
        })

        this.setData({list})
        this.changetab({currentTarget: {dataset: {index: 0}}})

      })



    },
    // 切换tab
    changetab (e) {
      let idx = e.currentTarget.dataset.index
      const list = this.data.list[idx].list
      this.handlewater(list)
      this.setData({
        curtab: +idx,
        pbList: this.data.list[idx].list,
      })
    },


    // 处理瀑布流数据
    handlewater (data) {
      let [arr1, arr2] = [[],[]]
      let [lH, rH] = [0,0]
      data.forEach((item) => {
        if(lH > rH) {
          arr2.push(item)
          rH += (item.height || 0)
        }else {
          arr1.push(item)
          lH += (item.height || 0)
        }
      })
      this.setData({
        pblistleft: arr1,
        pblistright: arr2,
      })
    },

    // 跳转
    linktap (e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
  },
})
