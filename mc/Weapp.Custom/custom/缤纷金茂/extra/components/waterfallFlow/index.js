import commonBehavior from '../commonBehavior'
import {getModulesByName} from '../../apis/common'
import parseTemplate from '../../extraUtils/parseTemplate.js'
Component({
  behaviors: [commonBehavior],
  properties: {
    columns: {
      type: Number,
      value: 2,
    },
    showCategories: {
      type: Boolean,
      value: true,
    },
  },
  ready () {
    this.getData()
  },
  data: {
    leftColumn: [],
    rightColumn: [],
    leftHeight: 0,
    rightHeight: 0,
    currentCategory: 0,
    list: [],
    loading: false,
  },
  methods: {
    getData () {
      getModulesByName({
        configNo: 'JmwaterfallFlow',
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const list = res.d.data.filter(n => n.show && n.elementList.length > 0)?.map(n => ({
          name: n.name,
          children: n.elementList.map(n => parseTemplate(n, ['photo', 'width', 'height'])),
        }))
        this.setData({
          list:  list,
        })
        this.initWaterfall()
      })
    },
    // 初始化瀑布流布局
    initWaterfall () {
      const { columns } = this.properties
      if (columns === 2) {
        this.initTwoColumns(this.data.list[this.data.currentCategory].children)
      }
    },
    getHeight ({width, height}) {
      return 360 * (width / height)
    },
    // 双列瀑布流布局
    initTwoColumns (items) {
      const leftColumn = []
      const rightColumn = []
      let leftHeight = 0
      let rightHeight = 0
      
      items.forEach(item => {
        const { height} = item
        // 简单的高度计算，实际项目中可能需要更复杂的逻辑
        const itemHeight = this.getHeight(height) || 200
    
        if (leftHeight <= rightHeight) {
          leftColumn.push(item)
          leftHeight += itemHeight
        } else {
          rightColumn.push(item)
          rightHeight += itemHeight
        }
      })
      
      this.setData({
        leftColumn,
        rightColumn,
        leftHeight,
        rightHeight,
      })
    },
    
  
    onCategoryTap (e) {
      const { index } = e.currentTarget.dataset
      const { currentCategory } = this.data
      
      if (index === currentCategory) return
      
      this.setData({
        currentCategory: index,
      })
      
      this.initWaterfall()
    },
    
  
  },
  

})