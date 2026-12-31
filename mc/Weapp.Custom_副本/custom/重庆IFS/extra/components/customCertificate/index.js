import common from '../../../utils/common.js'
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
Component({
    data: {
        certificateList: [],
        certificateInfo: {},
        getDiscountList: [],
        processing: false,
        isAdd: '',
        isAddName: '',
        buttenTitle: '',
        allDisabled: '',
        btnTitle: [],
        btnDisabled: [],
        confirmText: '确定',
        cancelText: '取消',
        isshowerror: false,
        errorwords: '', // 领取错误提示
        $Bindmobile: '',
        $ObcUrl: '',
        $confirmType: '',
        $confirmUrl: '',
    },
    attached () {
        this.getModule()
    },
    methods: {
        getModule () {
            const params = {
                MallID: getApp().globalData.mallId,
                templateName: '长沙IFS-礼遇券',
            }
            let newEleList = []
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
                successCallback: res => {
                    const data = res.d.data
                    if (data[0].show && data.length > 0) {
                        data[0].elementList.forEach(item => {
                            newEleList.push({
                                certificateName: item.property.certificateName.value,
                                certificateDate: item.property.certificateDate.value,
                                certificateType: item.property.certificateType.value,
                                certificateImg: `${getApp().globalData.domain_dynamicImagePath}sp_mall/${item.property.certificateImg.value.slice(8).replace(/\//g, '')}`,
                                isShowDetail: false,
                                promotionID: item.linkConfig.url.split('=')[1] || '',
                            })
                        })
                        this.setData({
                            certificateList: newEleList,
                        })
                    }
                },
            })
        },
        // 了解详情
        learnMore (e) {
            let idx = e.target.dataset.index
            let item = e.target.dataset.item
            let certificateList = this.data.certificateList
            certificateList[idx].isShowDetail = !certificateList[idx].isShowDetail
            this.setData({
                certificateList,
            })
            if (certificateList[idx].isShowDetail) this.initGetDetail(item.promotionID, idx)
        },
        // 初始化优惠详情
        initGetDetail (PromotionID, idx) {
            var postData = {
                MallID: getApp().globalData.mallId,
                PromotionID,
                UserToken: common.getCookie(siteCommon.Cookie_TokenName),
            }
            common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}Get`, postData, {
                successCallback: (res) => {
                    if (res === null || res.d === null) return
                    var result = res.d
                    this.data.buttenTitle = '立即领取'
                    this.data.allDisabled = ''
                    if (result.Status === 3) {
                        this.data.buttenTitle = '优惠过期'
                        this.data.allDisabled = 'disabled'
                    } else if (result.Status === 2) {
                        this.data.buttenTitle = '优惠未开始'
                        this.data.allDisabled = 'disabled'
                    }

                    // 领取条件 start
                    // 领取条件说明
                    var conditionDesc = ''
                    // 开启了领取条件
                    if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
                        // 绑定手机号
                        if (res.d.IsBindMobile) {
                            conditionDesc = '领取时需提供手机号'
                        }
                        // 付费会员
                        if (res.d.IsIncludeVipCard) {
                            conditionDesc += `限${res.d.VipCardName}`
                        }
                        // 会员等级
                        if (res.d.IsNeedCardType && !common.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
                            if (conditionDesc.length > 0) {
                                conditionDesc += ','
                            }
                            if (res.d.IsIncludeVipCard) {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += '且为会员可领取'
                                } else {
                                    conditionDesc += `且类型为:${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}可领取`
                                }
                            } else {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += '限会员领取'
                                } else {
                                    conditionDesc += `限${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}领取`
                                }
                            }
                        }
                    }

                    result.Photo = common.formatImgUrl(res.d.Photo, 750, 340, 0, 100, 'jpg')
                    if (result.SharePhoto !== '') {
                        result.SharePhoto = common.formatImgUrl(res.d.SharePhoto, 300, 240, 1, 100, '_raw')
                    }
                    if (result.NotShowInList) {
                        wx.hideShareMenu({
                            complete: res => { console.log(res) },
                        })
                    }
                    var certificateInfo = this.data.certificateInfo
                    certificateInfo[idx] = result
                    this.setData({
                        certificateInfo,
                        buttenTitle: this.data.buttenTitle,
                        allDisabled: this.data.allDisabled,
                    })
                    this.innitGetDiscountList(PromotionID, idx)
                },
                errorCallback: (res) => {
                    console.log(`errorCallback = ${JSON.stringify(res)}`)
                    wx.showModal({
                        content: res.e,
                        showCancel: false,
                        success: function (res) {
                            if (res.confirm) {
                                // 这里是点击了确定以后
                                wx.navigateBack({
                                    delta: 1,
                                })
                            }
                        },
                    })
                },
            })
        },
        // 立即领取
        receiveTap (e) {
            var PromotionID = e.target.dataset.promotionid
            var idx = e.target.dataset.idx
            const { CID, ID, UserGetCount, Status, Name } = this.data.getDiscountList[0]
            const SiteDomainMyCouponWebSite = `${getApp().domain}a/coupon/${getApp().mallId}`
            const SiteMyCoupon = `${getApp().domain}a/custom/`
            if (Status === 2 || Status === 3) {
                // 领取
                this.lead(idx,PromotionID, ID, Name, 1)
            } else if (Status === 1) {
                // 查看
                var config = this.data.certificateInfo[idx].CouponSysType
                if (config === 2) {
                    common.goRoutePage(`${SiteMyCoupon + getApp().mallId}/ThirdCoupon/CouponList`)
                } else {
                    if (UserGetCount > 1) {
                        // 多张
                        common.goRoutePage(SiteDomainMyCouponWebSite)
                        return
                    } // 单张
                    else {
                        var url = `${SiteDomainMyCouponWebSite}/MyCoupon/Details?couponID=${CID}`
                        common.goRoutePage(url)
                        return
                    }
                }
            }
        },
        lead (idx, PromotionID, id, name) {
            this.setData({
                $Bindmobile: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/bindmobile?redirectUrl=${encodeURIComponent(`${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${id}`)}`,
                $ObcUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(`${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${id}`)}`,
            })
            // 领券 type(1:单券领取;2:多券领取; )
            if (!common.isLogin()) {
                let pageUrl = getApp().globalData.homePageUrl
                common.goAuthPage(pageUrl)
                this.setData({
                    $confirmType: 1,
                    $confirmUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login`,
                })
            } else {
                wx.showLoading({
                    mask: true,
                })
                if (this.data.processing) {
                    wx.showToast({
                        title: '当前正在提交订单，请勿重复操作',
                        icon: 'none',
                        duration: 2000, // 持续的时间
                    })
                    return false
                }
                var postData = {
                    MallID: getApp().globalData.mallId,
                    PromotionID,
                    RefIDList: id,
                    PromotionName: name,
                    GiftPackageID: this.giftPackageID, // H5无此参数
                }
                this.setData({
                    processing: true,
                })

                common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}ReceiveCoupon`, postData, {
                    successCallback: (res) => {
                        wx.hideLoading()
                        this.setData({
                            processing: false,
                        })
                        // console.log('刷新列表刷新列表刷新列表刷新列表', res, res.m, PromotionID, idx)
                        if (res.m === 1) {
                            this.gotoResult(idx, 1)
                            let newArr = this.data.certificateList
                            newArr.forEach(item => {
                                item.isShowDetail = false
                            })
                            setTimeout(() => {
                                this.setData({
                                    certificateList: newArr,
                                })
                                this.innitGetDiscountList(PromotionID, idx) // 刷新列表
                            }, 300)
                            // 单张券领取成功
                            // if (type == 1) {
                            // this.gotoResult(idx, 1)
                            // this.setData({
                            //   isReceivePop: true,
                            //   isReceiveSuccess: true,
                            //   receiveErr: '可点击下方按钮查看领取结果',
                            //   // title: '领取成功',
                            //   //confirmText: '查看券包'
                            // })
                            // $confirmType = 2
                        } // 部分失败
                        else {
                            this.gotoResult(idx, 0, res.d.ErrName)
                            this.setData({
                              isReceivePop: true,
                              receiveTitle: '领取失败',
                              receiveErr: res.d.ErrName,
                            })
                            // $confirmType = 2
                            // }
                        }
                    },
                    errorCallback: (res) => {
                        wx.hideLoading()
                        this.setData({
                            processing: false,
                        })
                        wx.showToast({
                            icon: 'none',
                            title: '领取失败',
                        })
                        if (res.m === 329) {
                            common.goRoutePage(this.data.$Bindmobile)
                        } else if (res.m === 403) {
                            common.goRoutePage(this.data.$ObcUrl)
                        } else if (res.m === 507) {
                            this.setData({
                                errorTitle: '以下等级卡可领取',
                                isshowerror: true,
                                errorwords: res.e,
                            })
                        } else {
                            this.gotoResult(idx, 0, res.e)
                            this.setData({
                              errorTitle: '领取失败',
                              isshowerror: true,
                              errorwords: res.e,
                            })
                        }
                    },
                })
            }
        },
        gotoResult (idx, type, result) {
            // type 0,失败 1,成功
            let url = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/result/result?type=${type}&result=${result}&config=${this.data.certificateInfo[idx].CouponSysType}`
            common.goRoutePage(url)
        },
        // 初始化优惠券
        innitGetDiscountList (PromotionID, idx) {
            var postData = {
                MallID: getApp().globalData.mallId,
                PromotionID,
            }
            var url = `${api.ApiRootUrl_Hui_Promotion}GetNoLoginDiscountList`
            if (!common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_TokenName))) {
                url = `${api.ApiRootUrl_Hui_Promotion}GetDiscountList`
            }
            common.invokeAPI(url, postData, {
                successCallback: (res) => {
                    var result = res.d
                    var isAdd = ''
                    var isAddName = ''
                    var btnTitle = this.data.btnTitle
                    var btnDisabled = this.data.btnDisabled
                    result.forEach((item) => {
                        if (this.data.buttenTitle === '优惠过期') {
                            btnTitle[idx] = '优惠过期'
                            btnDisabled[idx] = 'disabled'
                        } else if (this.data.buttenTitle === '优惠未开始') {
                            btnTitle[idx] = '优惠未开始'
                            btnDisabled[idx] = 'disabled'
                        } else {
                            if (item.Status === -1) {
                                btnTitle[idx] = '已过期'
                                btnDisabled[idx] = 'disabled'
                            } else if (item.Status === 0) {
                                btnTitle[idx] = '已领光'
                                btnDisabled[idx] = 'disabled'
                            } else if (item.Status === 1) {
                                btnTitle[idx] = '已领光'
                                btnDisabled[idx] = 'disabled'
                            } else if (item.Status === 4) {
                                btnTitle[idx] = '今日领完'
                                btnDisabled[idx] = 'disabled'
                            } else {
                                btnTitle[idx] = '立即领取'
                                btnDisabled[idx] = ''
                            }
                        }
                        if (item.Status === 2 || item.Status === 3) {
                            if (common.isNullOrEmpty(isAdd)) {
                                isAdd = item.ID
                            } else {
                                isAdd = `${isAdd},${item.ID}`
                            }
                            if (common.isNullOrEmpty(isAddName)) {
                                isAddName = item.Name
                            } else {
                                isAddName = `${isAddName},${item.Name}`
                            }
                        }
                    })
                    this.setData({
                        getDiscountList: result,
                        isAdd: isAdd,
                        isAddName: isAddName,
                        btnTitle,
                        btnDisabled,
                    })
                },
                errorCallback: (res) => {
                    console.log(`errorCallback = ${JSON.stringify(res)}`)
                },
            })
        },
    },
})
