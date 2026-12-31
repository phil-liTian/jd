import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

Component({
  properties: {

  },

  data: {
    list: [],
  },
  ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate( 'homeComponents', '浮标',  ['photo'], true).then(res => {
        this.setData({
          list: res.list?.map(({url,photo}) =>({
            url,
            icon: photo,
            isShow: true,
            isService: url?.includes('#service'),
          })),
        })
      })
    },
  },
})
