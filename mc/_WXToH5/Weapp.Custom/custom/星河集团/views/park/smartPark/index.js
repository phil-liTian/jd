import master from '../../../utils/app/master.js'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(
  master.build({
    data: {
      ua_page: 'park',
      headTitle: '智慧停车',
      toolsList: [],
    },
    onLoad () {
      this.getData()
    },
    getData () {
      getDataByTemplate('parkConfig', 'smartParking', ['photo', 'tips']).then(res => {
        this.setData({
          list: res.list,
        })
      })
    },
  })
)
