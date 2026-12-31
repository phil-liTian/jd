import commonBehavior from '../../../../extra/components/commonBehavior'
import {getRect} from '../../../../extra/extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    topics: {
      type: Array,
      value: [],
    },
  },
  observers: {
    topics (list){
      this.setData({
        localList: list,
      }, this.setWidth)
    },
  },
  data: {
    localList: [],
    scrollLeft: 0,
    showMore: false,
  },
  methods: {
    itemTap (e) {
      const {item} = e.currentTarget.dataset
      this.triggerEvent('itemTap', item)
    },
    scrollHandler ({detail: {scrollLeft}}) {
      this.data.scrollLeft = scrollLeft
    },

    addScroll () {
      this.setData({
        scrollLeft: this.data.scrollLeft + 300,
      })
    },
    setWidth () {
      Promise.all([getRect(this, '.container'), getRect(this, '.topic-list')]).then(([scrollRes, listRes]) =>{
        const [{width: scrollWidth}, {width: listWidth}] = [scrollRes, listRes]
        if(listWidth - 30 > scrollWidth) {
          this.setData({
            showMore: true,
            scrollWidth: scrollWidth - 30,
          })
        }
      })
    },
  },
})
