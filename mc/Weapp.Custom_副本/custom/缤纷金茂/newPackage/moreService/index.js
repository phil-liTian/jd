import master from '../../utils/app/master'
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
import { getMall } from '../../extra/apis/home'
Page(master.build({
  data: {
    services: [
     
    ],
    isLoaded: false,
  },

  async onLoad () {
    getMall().then(res => {
      this.setData({
        bg: res.d.Photo,
        mallName: res.d.Name,
      })
    })
    await getDataByTemplate('jmServiceList', 'list', ['icon']).then(res => {
      this.setData({
        services: res.list,
      })
    })
    this.setData({
      isLoaded: true,
    })
  },
}))
