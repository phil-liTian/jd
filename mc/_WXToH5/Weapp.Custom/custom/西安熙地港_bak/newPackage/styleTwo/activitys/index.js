
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
    master.build({
        data:{
            InviteNewBackground:'',
            pageIndex:1,
            pageSize:3,
            actList:[],
            hasNextPage:false
        },
        onLoad () {
            this._getBasicConfig()
            this._getActs()
        },
        _getBasicConfig () {
            const params = {
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewConfig`,params,{
                successCallback: res => {
                    const result = res.d.data;
                    const InviteNewBackground = common.formatImgUrl(result.InviteNewBackground)
                    this.setData({
                        InviteNewBackground
                    })
                }
            })
        },
        loadMore () {
            const {hasNextPage} = this.data;
            if (hasNextPage) {
                this.data.pageIndex++
                this._getActs()
            }
        },
        goDetail (e) {
            const {id} = e.currentTarget.dataset;
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/style-activity/activity-detail?id=${id}`
            common.goRoutePage(url)
        },
        _getActs () {
            const params = {
                pageIndex:this.data.pageIndex,
                pageSize:this.data.pageSize,
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewActivityList`,params,{
                successCallback:res => {
                    console.log('活动列表',res)
                    const list = res.d.data.data;
                    const actList = this.data.actList;
                    const totalCount = res.d.data.totalCount;
                    const actLists = [...actList, ...list]
                    for (const item of actLists) {
                        item.MainPicture = common.formatImgUrl(item.MainPicture,512,473,1, 100, '_raw')
                    }
                    this.setData({
                        actList:actLists
                    })
                    if (this.data.actList.length >= totalCount) {
                        this.setData({
                            hasNextPage:false
                        })
                    } else {
                        this.setData({
                            hasNextPage:true
                        })
                    }
                }
            })
        },

    })
)