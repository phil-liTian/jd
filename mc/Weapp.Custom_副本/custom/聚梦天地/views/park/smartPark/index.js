import { getSmartParkingTools } from '../../../extra/apis/smallPark'
import common from '../../../utils/common.js'
import master from '../../../utils/app/master.js'
const app = getApp()
Page(
  master.build({
    data: {
      ua_page: 'park',
      headTitle: '智慧停车',
      toolsList: [],
      iconBaseUrl: app.globalData.domain_dynamicImagePath,
    },
    onLoad () {
      this.setData({
        mallID: app.globalData.mallId,
      })
      this.getTools()
    },
    getTools () {
      const postData = {
        mallID: this.data.mallID,
        parkType: this.options.parkType,
      }
      getSmartParkingTools(postData).then(res => {
        if (res.d) {
          this.setData({
            toolsList: res.d.map(n => {
              n.path = common.formatImgUrl(
                n.path,
                null,
                null,
                null,
                null,
                '_raw'
              )
              n.iconPath = common.formatImgUrl(
                n.iconPath,
                null,
                null,
                null,
                null,
                'png'
              )
              return n
            }),
          })
        }
      })
    },
  })
)
