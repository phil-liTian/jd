import {getCompanyList} from '../../apis/employeeCertification'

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
    value: {
      type: [String, Number],
    },
  },
  data: {
    isShow: false,
    localValue: '',
    localName: '',
    dis: 'bottom',
    ...(function () {
      const { screenHeight } = wx.getSystemInfoSync()
      return {
        screenHeight,
      }

    }()),
  },
  observers: {


  },
  methods: {
    inputHandler (e) {
      this.setData({
        keyword: e.detail.value,
      })
    },
    search () {
      this.getCompanyList()
    },
    getCompanyList () {
      return getCompanyList({
        CnName: this.data.keyword,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          companyList: res.d?.map(n => ({
            ...n,
            label: n.cnName,
            value: n.id,
          })),
        })
      })
    },
    close () {
      this.setData({
        isShow: false,
      })
    },
    show () {
      this.setData({
        isShow: true,
      })
    },
    selectHandler ({ currentTarget: { dataset: { index, item } } }) {
      this.setData({
        localValue: item.value,
        localName: item.cnName,
      })
      this.triggerEvent('change', { index, value: item })
      this.close()

    },

    loadMore () {
      this.triggerEvent('loadMore')
    },
  },
})
