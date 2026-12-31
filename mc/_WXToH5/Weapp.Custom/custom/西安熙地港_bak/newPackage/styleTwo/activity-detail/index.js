
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
    master.build({
        data:{
            showCounpon:false,
            showShopList:false,
            showPopup:false,
            shareNo:'',
            showByShare:false,
            detailInfo:{},
            counponInfo:{},
            shareInfo:{},  //被分享人打开后的数据
            Pictures:[],
            myCounponUrl:`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
            flag:true,
        },
       async onShareAppMessage (event) {
            if (event.from == 'button') {
                const params = {
                    MallID:getApp().globalData.mallId,
                    ActivityId:this.options.id,
                    ActivityCouponId:this.data.counponInfo.ID
                }
                const {d}  = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewShareNo`,params)
                const shareNo = d.data;
                const path =  common.getShareUrl(getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/style-activity/activity-detail?id=' +this.options.id + '&ActivityCouponId=' + this.data.counponInfo.ID + '&shareNo=' + shareNo )
                return {
                  path,
                  title:this.data.detailInfo.Name, 
                  imageUrl:common.formatImgUrl(this.data.detailInfo.MainPicture)
                }
            } else {
                let shareUrl = this.shareUrl;
                return {
                    title:this.data.detailInfo.Name, 
                    imageUrl:common.formatImgUrl(this.data.detailInfo.MainPicture),
                    path: shareUrl
                }
            }
        },
        onLoad() {
            console.log('this',this)
            console.log('this.options',this.options)
            this._getActDetail()
            if (this.options.shareNo) {
                this.setData({
                    shareNo:this.options.shareNo
                })
                this._getShopByShareNo()
            }
        },

        _getShopByShareNo () {
            const params = {
                ShareNo:this.options.shareNo,
                MallID:getApp().globalData.mallId
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetRecordByShareNo`,params,{
                successCallback:res => {
                    const shareInfo = res.d?.data || {}
                    this.setData({
                        showByShare:true,
                        shareInfo
                    })
                }
            })
        },
    
        _getActDetail () {
            const params = {
                MallID: getApp().globalData.mallId,
                id:this.options.id
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewActivity`,params,{
                successCallback:res => {
                    console.log('活动详情',res)
                    const detailInfo = res.d?.data || {}
                    detailInfo.Background = common.formatImgUrl(detailInfo.Background)
                    const Pictures =  [...detailInfo.Pictures]
                    const pics = []
                    for (let item of Pictures) {
                        item = common.formatImgUrl(item,533,566,1, 100, '_raw')
                        pics.push(item)
                    }
                    console.log('pics',pics)
                   
                    this.setData({
                        detailInfo,
                        Pictures:pics
                    })
                }
            })
        },
       
        chooseShop () {
            const {showShopList} = this.data;
            this.setData({
                showShopList:!showShopList
            })
        },
        selShop (e) {
            const {item} = e.currentTarget.dataset;
            item.ShopLogo = common.formatImgUrl(item.ShopLogo)
            item.SharePicture =  common.formatImgUrl(item.SharePicture)
            this.setData({
                counponInfo:item,
                showShopList:false,
                showCounpon:true
            })
        },
        closeClick () {
            this.setData({
                showCounpon:false,
                showPopup:false,
                showByShare:false
            })
        },
        _getCounpon () {
            const {flag} = this.data;
            if (!flag) {
                return;
            }
            this.setData({
                flag:false
            })
            const params = {
                ActivityId:this.options.id,
                ActivityCouponId:this.data.counponInfo.ID,
                MallID:getApp().globalData.mallId,
            }
            if(this.options.shareNo) {
                params.ShareNo = this.options.shareNo
                params.ActivityCouponId = this.options.ActivityCouponId
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/ReceiveCoupon`,params,{
                successCallback: res => {
                    if (res.d.bizCode == 1) {
                        this.setData({
                            showByShare:false,
                            showCounpon:false,
                            showPopup:true,
                        })
                        setTimeout(() => {
                            this.setData({
                                flag:true
                            })
                        },1000)
                    } else {
                        common.showToast(res.d.msg)
                        this.setData({
                            flag:true
                        })
                    }
                },
                errorCallback: err => {
                    common.showToast(err.msg || '未知错误')
                    this.setData({
                        flag:true
                    })
                }
            })
          
        },
       
    })
)