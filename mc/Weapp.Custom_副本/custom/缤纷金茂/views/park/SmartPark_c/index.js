// import { getSmartParkingTools } from '../../../extra/apis/smallPark'
import common from '../../../utils/common.js'
import master from '../../../utils/app/master.js'
// const app = getApp()
Page(
  master.build({
    data: {
      ua_page: 'park',
      headTitle: '智慧停车',
      toolsList: [],
      toolsData:[
        {
          "Title": "停车缴费",
          "IconPath": "https://i1.mallcoo.cn/sp_mall/74bdaf65-ad42-473b-be77-f01264421437.png",
          "Path":"https://i1.mallcoo.cn/sp_mall/7cbaae05-831d-41f6-a3f9-d9646a9a1e61.png",
          "Weight": 3,
          "Url": `https://m.mallcoo.cn/a/parking/${getApp().globalData.mallId}`
        },
        {
          "Title": "反向寻车",
          "IconPath": "https://i1.mallcoo.cn/sp_mall/70b5a8b5-9b3f-4e97-afc5-4078756b3249.png",
          "Path": "https://i1.mallcoo.cn/sp_mall/7bbba594-9ebd-410f-9159-426c0c59b242.png",
          "Weight": 2,
          "Url": `https://m.mallcoo.cn/a/custom/${getApp().globalData.mallId}/aibee/index?type=2`//"https://parking-vipreserve-aibee-cn.mallcoo.co/#/SelectVehicle"
        },
        {
          "Title": "优享车位",
          "IconPath": "https://i1.mallcoo.cn/sp_mall/7cbead09-0aa5-4d08-8764-ac26e5205503.png",
          "Path": "https://i1.mallcoo.cn/sp_mall/75bdaa50-e094-4a3c-89f7-ad114784f0a7.png",
          "Weight": 1,
          "Url": "https://parking-vipreserve-zjglxc-aibee-cn.mallcoo.co/#/ReservedParking"
        }
      ],
      iconBaseUrl: getApp().globalData.domain_dynamicImagePath,
    },
    onLoad() {
      this.setData({
        mallID: getApp().globalData.mallId,
      })
      this.getTools()
    },
    getTools() {
    //   const postData = {
    //     mallID: this.data.mallID,
    //     parkType: this.options.parkType,
    //   }
    //   getSmartParkingTools(postData).then(res => {
    //     if (res.d) {
          this.setData({
            toolsList: this.data.toolsData.map(n => {
              n.path = common.formatImgUrl(n.path, null, null, null, null, '_raw')
              n.iconPath = common.formatImgUrl(n.iconPath, null, null, null, null, 'png')
              return n
            }),
          })
    //     }
    //   })
    },
  }),
)
