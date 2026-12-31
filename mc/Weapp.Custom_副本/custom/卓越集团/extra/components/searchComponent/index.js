import commonBehavior from '../commonBehavior'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  properties: {
    isJump: {
      type: Boolean,
    },
    keyword: {
      type: [String, Number],
    },
  },
  data: {
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'search',
        name: 'search',
      },
    ]),
  },
  methods: {
    inputHandler ({detail}) {
      this.setData({
        keyword: detail.value,
      })
      this.triggerEvent('input', detail)
    },
    clearHandler () {
      this.inputHandler({detail: {value: ''}})
    },
    jumpToSearch () {
      const { isJump, searchUrl,keyword } = this.data
      if(!isJump) {
        return
      }
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${searchUrl}?keyword=${keyword || ''}`,
          },
        },
      })
    },
    searchHandler () {
      const {isJump,searchUrl,keyword } = this.data
      if(isJump) {
        this.gotoPage({
          currentTarget: {
            dataset: {
              url: `${searchUrl}?keyword=${keyword || ''}`,
            },
          },
        })
      }else {
        this.triggerEvent('search',keyword)
      }
    },
  },
})
