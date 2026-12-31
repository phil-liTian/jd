import { getRect } from '../../extraUtils/extraUtils'
Component({
  externalClasses: ['input-class'],
  properties: {
    options: {
      type: Array,
    },
    placeholder: {
      type: String,
    },
    placeholderStyle: {
      type: String,
    },
  },
  data: {
    isShow: false,
    localValue: '',
    localName: '',
    dis: 'bottom',
    ...(function (){
      const { screenHeight } = wx.getSystemInfoSync()
      return {
        screenHeight,
      }

    }()),
  },
  methods: {
    show () {
      getRect(this, '.input').then(res => {
        const {bottom} =  res
        const { screenHeight } = this.data
        if (screenHeight - bottom < 200) {
          this.setData({
            dis: 'bottom',
          })
        }else {
          this.setData({
            dis: 'top',
          })
        }
        this.setData({
          isShow: true,
        })
      })
    },
    close () {
      this.setData({
        isShow: false,
      })
    },
    selectHandler ({currentTarget: {dataset: {index,item}}}) {
      this.setData({
        localValue: item.value,
        localName: item.label,
      })
      this.triggerEvent('change', {index,item: item.value})
    },
  
  
    clearHandler () {
      this.setData({
        localValue: '',
        localName: '',
      })
      this.triggerEvent('search', '')
      this.triggerEvent('change', { index: -1, item: '' })
    },
    inputHandler ({ detail: { value } }) {
      this.data.keyword = value
      this.triggerEvent('search', value)
    },
    loadMore () {
      this.triggerEvent('loadMore')
    },
  },
})