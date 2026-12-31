const util = require("../../../utils/util/util.js");
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');

Page(
    master.build({
        /**
         * 页面的初始数据
         */
        data: {
            mallId: 0,
            url: '',
            dialogTitle: '',
            dialogType: '',
            businessDescription: '',
            statusDescription: '',
            businessKey: 0,
            statusKey: 1,
            totalNum: 0,
            totalAmount: '0.00',
            showDialog: false,
            selectedAll: false,
            isDisabled: true,
            withdrawData: {
                CanWithdrawAmount: '0.0',
                AlreadyWithDrawAmount: '0.0',
                FrozenAmount: '0.0',
            },
            orderBusiness: [],
            orderStatus: [],
            filterList: [],
            loading: true,
            noData: false,
            isOver: false,
            list: [],
            transferOrderIds: [],
            PageIndex: 1,
            PageSize: 10,
            backgroundValue: 'rgba(255, 255, 255, 0)',
            windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
            credentialInfo: {},
        },


        /**
         * 生命周期函数--监听页面加载
         */
        onLoad: function (options) {
            const businessKey = options.businesskey ? options.businesskey : 0
            const statusKey = options.statuskey ? options.statuskey : 2
            const mallId = options.mallID ? options.mallID : getApp().globalData.mallId
            if (businessKey) {
                this.setData({
                    businessKey
                })
            }
            if (statusKey) {
                this.setData({
                    statusKey
                })
            }
            if (mallId) {
                this.setData({
                    mallId
                })
            }
            this.setData({
                credentialInfo: {
                    name: decodeURIComponent(options?.name || ''),
                    idNbr: options?.idNbr || '',
                }
            })
        },

        //关闭窗口,重置数据
        onHide: function () {

        },

        onShow: function () {
            this.getBaseSetting()
            this.resetSelectData()
            if (this.data.statusKey == 2) {
                this.getList()
            } else {
                this.getPagingList()
            }
        },
        /**
       * 页面上拉触底事件的处理函数
       */
        onReachBottom: function () {
            if (this.data.loading || this.data.isOver || this.data.statusKey == 2) return
            this.getPagingList(false)
        },
        gotoRecordPage() {
            common.goRoutePage(
                `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/list?mallID=${getApp().globalData.mallId}`
            )
        },
        gotoConfirmPage() {
            if (this.data.isDisabled) return
            let url = api.ApiRoutUrl_MallcooTranfer + "api/Withdrawal/CreateTempWithdrawal";
            let postData = {
                Mallid: getApp().globalData.mallId,
                TransferOrderIds: this.data.transferOrderIds,
            };
            common.invokeAPI(
                url, postData, {
                successCallback: (res) => {
                    if (res.m === 1) {
                        if (!common.isNullOrEmpty(res.d)) {
                            let url = `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/confirm?id=${res.d.TempWithDrawalId}&mallID=${getApp().globalData.mallId}${this.data.credentialInfo.name ? '&name=' + encodeURIComponent(this.data.credentialInfo.name) : ''}${this.data.credentialInfo.idNbr ? '&idNbr=' + this.data.credentialInfo.idNbr : ''}`;
                            common.goRoutePage(url)
                        }
                    }
                },
                errorCallback: (res) => {

                }
            }
            )
        },
        getBaseSetting() {
            let url = api.ApiRoutUrl_MallcooTranfer + "api/transferOrder/GetCurrentAccount";
            let postData = {
                Mallid: getApp().globalData.mallId
            };
            common.invokeAPI(url, postData, {
                successCallback: (res) => {

                    if (res.m == 1) {
                        if (!common.isNullOrEmpty(res.d)) {
                            let withdrawData = {
                                AlreadyWithDrawAmount: common.priceToYuan(
                                    res.d.AlreadyWithDrawAmount
                                ),
                                CanWithdrawAmount: common.priceToYuan(res.d.CanWithdrawAmount),
                                FrozenAmount: common.priceToYuan(res.d.FrozenAmount),
                            }
                            let orderBusiness = res.d.OrderBusiness
                            let orderStatus = res.d.OrderStatus
                            this.setData({
                                withdrawData,
                                orderBusiness,
                                orderStatus
                            })
                            let BusinessDescription = this.data.orderBusiness.find(
                                item => item.BusinessKey == this.data.businessKey
                            ).BusinessDescription;
                            this.setData({
                                businessDescription: BusinessDescription ? BusinessDescription : ""
                            })
                            let StatusDescription = this.data.orderStatus.find(
                                item => item.StatusKey == this.data.statusKey
                            ).StatusDescription;
                            this.setData({
                                statusDescription: StatusDescription ? StatusDescription : ""
                            })
                        }
                    }
                },
                errorCallback: (res) => {

                }
            })

        },
        getPagingList(first = true) {
            wx.showLoading({
                title: '加载中',
                mask: true,
            })
            if (first) {
                this.setData({
                    PageIndex: 1,
                    noData: false,
                    isOver: false,
                    list: [],
                })
            }
            let url = api.ApiRoutUrl_MallcooTranfer + "api/transferOrder/GetTransferOrders";
            let postData = {
                Mallid: getApp().globalData.mallId,
                TransferOrderState: this.data.statusKey,
                SystemTransferBusiness: this.data.businessKey,
                PageIndex: this.data.PageIndex,
                PageSize: this.data.PageSize,
            };
            common.invokeAPI(
                url, postData, {
                successCallback: (res) => {
                    wx.hideLoading();
                    if (res.m == 1) {
                        if (!common.isNullOrEmpty(res.d)) {
                            const result = res.d.Data
                            result.forEach((item) => {
                                item.Amount = common.priceToYuan(item.Amount)
                                item.Selected = false
                                item.CreateTime = common.dateFormat(
                                    `${item.CreateTime}`,
                                    'yyyy-MM-dd HH:mm'
                                )
                            })
                            let list = this.data.list.concat(result)
                            this.setData({
                                list
                            })
                            if (result.length < this.data.PageSize) {
                                if (this.data.PageIndex == 1 && result.length == 0) {
                                    this.setData({
                                        noData: true
                                    })

                                }
                                this.setData({
                                    isOver: true
                                })

                            } else {
                                let p = this.data.PageIndex;
                                p++
                                this.setData({
                                    PageIndex: p
                                })

                            }
                            this.setData({
                                loading: false
                            })

                        } else {
                            if (first) {
                                this.setData({
                                    noData: true
                                })

                            }
                            this.setData({
                                isOver: true,
                                loading: false
                            })
                        }
                    }
                },
                errorCallback: (res) => {

                }
            }
            )

        },
        getList() {
            this.setData({
                noData: false,
                isOver: false,
                list: []
            })

            let url = api.ApiRoutUrl_MallcooTranfer + "api/transferOrder/GetTransferOrders";
            let postData = {
                Mallid: getApp().globalData.mallId,
                TransferOrderState: this.data.statusKey,
                SystemTransferBusiness: this.data.businessKey,
                PageIndex: 1,
                PageSize: 500,
            };
            common.invokeAPI(
                url, postData, {
                successCallback: (res) => {
                    if (res.m == 1) {
                        if (!common.isNullOrEmpty(res.d)) {
                            const result = res.d.Data
                            result.forEach((item) => {
                                item.Amount = common.priceToYuan(item.Amount)
                                item.Selected = false
                                item.CreateTime = common.dateFormat(
                                    `${item.CreateTime}`,
                                    'yyyy-MM-dd HH:mm'
                                )
                            })
                            this.setData({
                                list: result
                            })

                            if (!result.length) {
                                this.setData({
                                    noData: true,
                                    isOver: true
                                })
                            } else {
                                this.setData({
                                    noData: false,
                                    isOver: true
                                })
                            }
                        } else {
                            this.setData({
                                noData: true,
                                isOver: true
                            })
                        }
                    }
                },
                errorCallback: (res) => {

                }
            }
            )

        },
        handleHideDialog() {
            this.setData({
                showDialog: false
            })
        },
        resetSelectData() {
            this.setData({
                totalNum: 0,
                totalAmount: '0.00',
                isDisabled: true,
                selectedAll: false,
                transferOrderIds: []
            })
        },


        handleClickFilterItem(e) {
            let key = e.currentTarget.dataset.key
            if (this.data.dialogType == 1) {
                let businessKey = key
                let businessDescription = this.data.orderBusiness.find(
                    item => item.BusinessKey == key
                ).BusinessDescription
                this.setData({
                    businessKey,
                    businessDescription
                })

            } else {
                let statusKey = key
                let statusDescription = this.data.orderStatus.find(
                    item => item.StatusKey == key
                ).StatusDescription
                this.setData({
                    statusKey,
                    statusDescription
                })
            }
            this.setData({
                showDialog: false
            })
            this.resetSelectData()
            if (this.data.statusKey == 2) {
                this.getList()
            } else {
                this.getPagingList()
            }
        },
        handleShowDialog(e) {

            let type = e.currentTarget.dataset.type;
            let filterList = JSON.parse(
                JSON.stringify(type == 1 ? this.data.orderBusiness : this.data.orderStatus)
            )
            let dialogType = type
            let dialogTitle = type == 1 ? '按场景筛选' : '按提现状态筛选'
            let showDialog = true
            this.setData({
                filterList,
                dialogType,
                dialogTitle,
                showDialog
            })

        },
        handleToggleItem(e) {
            let index = e.currentTarget.dataset.index;
            let selected = this.data.list[index].Selected;
            this.setData({
                [`list[${index}].Selected`]: !selected
            })
            let selectedAll = this.data.list.every(item => item.Selected)
            this.setData({
                selectedAll
            })
            this.getResult()
        },
        handleToggleSelectAllItem() {
            if (!this.data.list.length) return
            let selectedAll = !this.data.selectedAll
            this.setData({
                selectedAll
            })
            let datalist = this.data.list
            datalist.forEach(item => (item.Selected = this.data.selectedAll))
            this.setData({
                list: datalist
            })
            this.getResult()
        },
        getResult() {
            const filterData = this.data.list.filter(item => item.Selected)
            const amount = filterData.reduce(
                (total, item) => total + util.signFigures(item.Amount * 100),
                0
            )
            let totalNum = filterData.length
            let totalAmount = common.priceToYuan(amount)
            let isDisabled = totalNum == 0
            let transferOrderIds = filterData.map(item => item.ID)
            this.setData({
                totalNum,
                totalAmount,
                isDisabled,
                transferOrderIds
            })
        },
    })
)
