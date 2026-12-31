// views/shop/list/index.js
const util = require("../../../utils/util/util.js");
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');


//Page Build
Page(
    master.build({
        /**
         * 页面的初始数据
         */
        data: {
            PageSize: 10,
            PageIndex: 1,
            noData: false,
            refreshText: true,
            list: [],
            backgroundValue: 'rgba(255, 255, 255, 0)',
            windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        },
        onLoad: function (options) {
            this.pullDownComponent = this.selectComponent('#pulldown')
            this.getOrderList()
        },
        handleRefresh() {
            this.getOrderList()
        },
        handleLoadMore() {
            this.getOrderList(false)
        },
        getOrderList(first = true) {
            if (first) {
                this.data.PageIndex = 1
                this.setData({
                    noData: false,
                })
            }

            this.pullDownComponent.loadingStatus(1)

            let url = api.ApiRoutUrl_MallcooTranfer + "api/Withdrawal/GetWithDrawalRecord";
            let postData = {
                MallID: getApp().globalData.mallId,
                PageIndex: this.data.PageIndex,
                PageSize: this.data.PageSize,
            };
            common.invokeAPI(
                url, postData, {
                successCallback: (res) => {
                    if (res.m == 1) {
                        if (!common.isNullOrEmpty(res.d)) {
                            const result = res.d.Data
                            result.forEach((item) => {
                                item.ActualAmountDes = common.priceToYuan(item.ActualAmount)
                                item.TotalAmountDes = common.priceToYuan(item.TotalAmount)
                                item.CreateTime = common.dateFormat(
                                    item.CreateTime,
                                    'yyyy-MM-dd HH:mm:ss'
                                )
                                item.DataHref = `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/detail?mallID=${getApp().globalData.mallId}&withdrawalOrderId=${item.ID}&tempWithOrderId=${item.TempWithOrderId}`
                            })

                            let list = this.data.PageIndex === 1 ? result : this.data.list.concat(result);

                            if (this.data.PageIndex === 1 && !result.length) {
                                this.setData({
                                    noData: true
                                })
                            }

                            this.setData({
                                list,
                            })

                            this.data.PageIndex++

                            this.pullDownComponent.loadingStatus(2, result.length === this.data.PageSize)
                        } else {
                            if (this.data.PageIndex === 1) {
                                this.setData({
                                    list: [],
                                    noData: true
                                })
                            }
                            this.pullDownComponent.loadingStatus(0, this.data.PageIndex === 1)
                        }
                    }
                },
                errorCallback: (res) => {
                    this.pullDownComponent.loadingStatus(-1)
                }
            }
            )

        },

    })
)
