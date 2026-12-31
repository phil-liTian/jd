
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
    master.build({
        data:{
            bottomIconList:[],
            bannerList:[],
            BubbleList:[]
        },
        onLoad () {
            this._getBasicConfig()
        },
        _getBasicConfig () {
            const params = {
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewConfig`,params,{
                successCallback:res => {
                    console.log('基础配置',res)
                    const IconList = res.d.data?.IconList
                    const bannerList =  res.d.data?.BannerList
                    const BubbleList = res.d.data?.BubbleList
                    for (const item of IconList) {
                        item.iconUrl = common.formatImgUrl(item.picture,80,80,1,100,'png')
                    }
                    for (const item of bannerList) {
                        item.imgUrl = common.formatImgUrl(item.picture,750,256,1,100,'png')
                    }
                    this.setData({
                        BubbleList,
                        bannerList,
                        bottomIconList: IconList
                    })
                }
            })

        }

    })
)