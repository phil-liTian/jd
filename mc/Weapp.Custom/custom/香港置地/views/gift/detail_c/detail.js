// / views/gift/detail/detail.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import getIcon from '../../../extra/extraUtils/iconManager'

Page(
    master.build({
        /**
         * 页面的初始数据
         */
        data: {
            giftInfo: null, // 礼品详情数据
            currentSwiper: 0,
            autoplay: true, // 是否自动切换
            interval: 2000, // 切换间隔
            picList: [],
            shareData: {},
            memberRight: false, // 是否会员专享
            giftAPIDomain: api.ApiRootUrl_Gift, // api域名
            giftWebDomain: `${getApp().globalData.domain}a/gift/`, // web域名
            recordHref: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/record`,
            pointListHref: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
            modal: null, // 弹框的数据
            ispopshow: true, // 是否显示弹框true表示不显示
            hideDiscountMcConModel: false,
            isShowMcComfirm: false,
            isGoodsComfirm: false,
            beginShare: false,
            isArrivalNotice: false, // 是否正在执行到货提醒的通知操作
            isComfirm: false, // 返回弹框
            isRefreshComfirm: false, // 刷新弹框
            isNotVipConfirm: false, // 开卡弹框
            memerPlusData: {}, // 付费会员包含名字是否是付费会员等
            nowSelectDiscountData: {}, //选中的优惠
            isShare: false,
            subscribeMessageConfig: [
                {
                    msgkey: 801, // key值根据msg.js中的来
                    template: null,
                },
            ],
            isShowPics: false,
            checkToken: '',
            elementList: [],
            levelIcon: '',
        },
        /**
         * 生命周期函数--监听页面加载
         */
        onLoad: function (options) {
            this.setData({
                signid: options.gid,
                jifen: getApp().globalData.jifen,
            })
            this.getUserAndMallCard()
            this.getMallCard2()
        },

        getMallCard2: function () {
          let self = this
          wx.showLoading({
            title: '',
          })
          common.invokeAPI(`${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`, {
            MallID: getApp().globalData.mallId,
          }, {
            successCallback: function (res) {
              wx.hideLoading()
              var data = res.d
              getIcon(String(data.CardLevel), '卡级图标').then(iconItem => {
                self.setData({
                  levelIcon: iconItem?.icon ? common.formatImgUrl(iconItem.icon, 36, 22, 4, 100, '_raw') : '',
                })
              })
      
            },
            errorCallback: function (res) {
              wx.hideLoading()
              // 如果没有会员卡的话，就跳转到开卡页面
              if (res.m == 403) {
                self.gotoOBC()
              } else {
                common.showToast(common.errMsg(res.e))
                // ui_ctrl.showError(errMsg(res.e));
              }
            },
          })
        },

        /**
         * 处理头图轮播图的加载
         */
        handloadImage (e) {
            const { height, width } = e.detail
            const { index } = e.currentTarget.dataset
            this.setData({
                [`picList[${index}].width`]: 680,
                [`picList[${index}].height`]: height * (680 / width),
                isShowPics: true,
            })
        },
        /**
         * 生命周期函数--监听页面初次渲染完成
         */
        onReady: function () { },
        /**
         * 生命周期函数--监听页面显示
         */
        onShow: function () {
            this.getGiftInfoDetail()
        },

        /**
         * 生命周期函数--监听页面隐藏
         */
        onHide: function () {
        },

        /**
         * 生命周期函数--监听页面卸载
         */
        onUnload: function () {
        },

        /**
         * 页面相关事件处理函数--监听用户下拉动作
         */
        onPullDownRefresh: function () { },

        /**
         * 页面上拉触底事件的处理函数
         */
        onReachBottom: function () { },

        /**
         * 用户点击右上角分享
         */
        onShareAppMessage: function () {
            this.closepal()
            let _this = this
            let shareUrl = _this.shareUrl
            return {
                title: _this.data.shareData.Title,
                path: shareUrl, // "/views/gift/detail/detail?gid=" + _this.options.gid + "&mallId=" + getApp().globalData.mallId,
                imageUrl: _this.data.shareData.Picture,
            }
        },
        onShareTimeline: function () {
            return {
                title: this.data.shareData.Title,
                query: `gid=${this.data.signid}&changeMid=${getApp().globalData.mallId}&pageUrl=${encodeURIComponent(this.pageUrl)}`,
            }
        },

        getModulsByName () {
            let that = this
            let postData = {
                mallid: getApp().globalData.mallId,
                configNo: 'xajr_integral_earn',
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
                successCallback: function (res) {
                    if (res.d.bizCode == 1) {
                        let elementList = res.d.data.find(f => f.moduleId == 'module1').elementList
                        that.setData({
                            elementList,
                        })
                    }

                },
                errorCallback: function (res) { },
            })
        },
        gotoEarn () {
            let elementList = this.data.elementList
            let v = this.data.giftInfo.DiscountPrice.Bonus - this.data.userInfo.Bonus
            elementList.forEach(ele => {
                if (v >= ele.property.min.value && v <= ele.property.max.value) {
                    common.goRoutePage(ele.linkConfig.url)
                    return
                }
            })
        },

        /**
         * 获取礼品详情
         */
        getGiftInfoDetail: function () {
            let _this = this
            this.setData({
                checkToken: common.getAuthToken(),
            })
            var postData = {
                mid: getApp().globalData.mallId,
                gid: _this.options.gid,
                m: common.getUid(),
            }
            wx.showLoading({
                title: '加载中',
                mask: true,
            })
            common.invokeAPI(
                `${_this.data.giftAPIDomain}giftmanager/GetGiftInfoDetail`,
                postData, {
                successCallback: function (res) {
                    wx.hideLoading()
                    let giftInfo = res.d
                    // 新版礼品详情，头图可以轮播
                    var photos = []
                    _this.setData({
                        picList: [],
                    })
                    if (giftInfo.Photos && giftInfo.Photos.length > 0) {
                        giftInfo.Photos.map(function (item) {
                            photos.push({
                                src: common.formatImgUrl(item, 680, 0, 3),
                            })
                        })
                    } else {
                        photos.push({
                            src: common.formatImgUrl(giftInfo.p, 680, 0, 3),
                        })
                    }
                    _this.setData({
                        picList: photos,
                        interval: giftInfo.WheelPlantingRate <= 0 ? 5000 : giftInfo.WheelPlantingRate * 1000,
                        autoplay: giftInfo.IsWheelPlanting,
                    })
                    let memberCount = giftInfo.mtl.length
                    let memberRight = false
                    if (memberCount > 0 || giftInfo.IsNeedVIPCard) {
                        memberRight = true
                    }
                    // 分享相关
                    let shareData = {
                        Picture: common.formatImgUrl(giftInfo.p, 500, 400, 1, 100, 'jpg'),
                        Title: giftInfo.n,
                        Content: '',
                    }
                    if (
                        res.d.ShareContent != null &&
                        !common.isNullOrEmpty(res.d.ShareContent.Title)
                    ) {
                        shareData.Title = res.d.ShareContent.Title
                    }
                    if (
                        res.d.ShareContent != null &&
                        !common.isNullOrEmpty(res.d.ShareContent.Photo)
                    ) {
                        shareData.Picture = common.formatImgUrl(res.d.ShareContent.Photo, 300, 240, 1, 100, '_raw')
                    }
                    if (
                        res.d.ShareContent != null &&
                        !common.isNullOrEmpty(res.d.ShareContent.Content)
                    ) {
                        shareData.Content = res.d.ShareContent.Content
                    }
                    if (!common.isNullOrEmpty(giftInfo.MarketPrice)) {
                        giftInfo.MarketPrice = common.numSeparateFormat(giftInfo.MarketPrice)
                    }

                    giftInfo.IsShare ? wx.showShareMenu() : wx.hideShareMenu()
                    giftInfo.startTime = new Date(giftInfo.ExchangeStartTime.replace(/-/g, '/')).getTime()
                    giftInfo.endTime = new Date(giftInfo.ExchangeEndTime.replace(/-/g, '/')).getTime()
                    giftInfo.timeS = `兑换期${common.dateFormat(giftInfo.ExchangeStartTime, 'yyyy.MM.dd')} 至 ${common.dateFormat(giftInfo.ExchangeEndTime, 'yyyy.MM.dd')}`
                    giftInfo.mtlStr = ''
                    if (giftInfo.mtl.length > 0) {
                        giftInfo.mtl.forEach(function (item, index, array) {
                            giftInfo.mtlStr += `${item.Name},`
                        })
                        giftInfo.mtlStr = giftInfo.mtlStr.substr(0, giftInfo.mtlStr.length - 1)
                    }
                    giftInfo.payNeed = giftInfo.PayType == 0 || giftInfo.DiscountPrice.Bonus > 0 ? giftInfo.DiscountPrice.Bonus + giftInfo.cn : ''
                    giftInfo.payNeed += giftInfo.PayType == 1 && giftInfo.DiscountPrice.Bonus > 0 ? '+' : ''
                    giftInfo.payNeed += giftInfo.PayType == 1 ? `${giftInfo.DiscountPrice.Price}元` : ''

                    _this.setData({
                        giftInfo: giftInfo,
                        isShare: giftInfo.IsShare,
                        memberRight: memberRight,
                        nowSelectDiscountData: giftInfo.DiscountPrice,
                        shareData: shareData,
                    })
                    if (common.getAuthToken()) {
                        _this.getMallCard()
                    }

                    // 地址管理
                    if (giftInfo.ExpressType == 1) {
                        _this.getDefaultShippingAddress()
                    }
                },
                errorCallback: function (res) {
                    wx.hideLoading()
                    if (res.m == 320) {
                        let pageUrl = _this.pageUrl
                        common.goAuthPage(pageUrl)
                        // common.goAuthPage();
                    }
                    if (res.m == -1000) {
                        _this.setData({
                            serviceGiftContent: res.e,
                            isServiceGift: true,
                        })
                        return
                    }
                    common.showToast(
                        typeof res.e === 'undefined' ? '网络异常,请重试' : res.e
                    )
                },
            },
                1
            )
        },


        serGiftConfirm: function () {
            wx.navigateBack({
                delta: 1,
            })
        },

        // 查询会员信息
        getUserAndMallCard: function () {
            let _this = this
            let postData = {
                MallID: getApp().globalData.mallId,
            }
            // 获取分类
            common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
                successCallback: function (res) {
                    let userInfo = res.d
                    userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 80, 80, 1, 100, '_raw')
                    switch (userInfo.CardTitle) {
                        case 'ONE HUB':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/74q28111-c62e-4d66-bf7b-988304439167.png'
                            break
                        case 'T1':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7cq98a95-8d02-471a-ab9d-d10d2781eccb.png'
                            break
                        case 'T2':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/77qe8bfa-1b9f-4881-acc4-6b50b917edbb.png'
                            break
                        case 'T3':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7eqe87d4-eaf8-489a-9988-2ceb013f1d3c.png'
                            break
                        case 'T4':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7fq2842d-621d-4300-87f2-0e3aaf5897a2.png'
                            break
                        case 'T5':
                            userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/76qb8155-e26c-4fe6-b641-fb35ae4920c5.png'
                            break
                    }
                    _this.setData({
                        userInfo,
                    })
                    _this.getModulsByName()
                },
                errorCallback: function (res) {

                },
            }, 1)
        },

        /**
         * 获取会员卡信息
         */
        getMallCard: function () {
            let _this = this
            let postData = {
                MallID: getApp().globalData.mallId,
                ISRealBonus: true,
            }
            wx.showLoading({
                title: '',
                mask: true,
            })
            common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetMallCard`, postData, {
                successCallback: function (res) {
                    wx.hideLoading()
                    _this.setData({
                        mallCard: res.d,
                    })
                    // _this.getMemberPlusCard();//是否开通付费会员
                    // 检查卡等级是否符合
                    _this.checkCardGrade()
                },
                errorCallback: function (res) {
                    wx.hideLoading()
                    _this.setData({
                        mallCard: res.d,
                    })
                    if (res.m == -909) {
                        // 超时
                        let modal_info = {
                            title: '系统服务繁忙',
                            content: `${getApp().globalData.jifen}兑换服务繁忙（CRM），请稍后重试`,
                            cancel: 'returnfunction',
                            confirm: 'refreshfunction',
                            confirmText: '点击重试',
                            cancelText: '返回',
                        }
                        _this.setData({
                            isComfirm: true,
                            modal: modal_info,
                        })
                    } else if (res.e == '未开通线上会员卡或已冻结') {
                        _this.notVip()
                    } else {
                        common.showToast(
                            typeof res.e === 'undefined' ? '网络异常,请重试' : res.e
                        )
                    }
                },
            },
                1
            )
        },
        /**
         * 没有开通会员，提醒框
         */
        notVip: function () {
            let modal_info = {
                title: '提示',
                content: '您未开通线上会员卡，是否现在去开通？',
            }
            this.setData({
                isNotVipConfirm: true,
                modal: modal_info,
            })
        },
        /**
         * 等级不够的提示
         */
        showInvalidCardGrade: function () {
            let modalData = {}
            let mtlStr = ''
            if (this.data.giftInfo.mtl.length > 0) {
                this.data.giftInfo.mtl.forEach(function (item, index, array) {
                    mtlStr += `${item.Name},`
                })
                mtlStr = mtlStr.substr(0, mtlStr.length - 1)
                modalData.mallCardType = mtlStr
            }
            modalData.isNeedVIPCard = this.data.giftInfo.IsNeedVIPCard
            if (this.data.giftInfo.IsNeedVIPCard) {
                modalData.vipCardName = this.data.giftInfo.VipCardName
            }
            modalData.title = '以下卡等级可购买'
            this.setData({
                modal: modalData,
                isShowMcComfirm: true,
            })
        },
        /**
         * 到货通知和取消到货通知
         */
        arrivalNotice: common.throttle(function (evet) {
            let _this = this
            if (_this.data.isArrivalNotice) {
                return
            }
            if (!common.getAuthToken()) {
                let pageUrl = _this.pageUrl
                common.goAuthPage(pageUrl)
                // common.goAuthPage();
            }
            let ia = evet.currentTarget.dataset.ia
            let modal_info = {
                ia: evet.currentTarget.dataset.ia,
                gds: ia == 1 ? 5 : 3,
                title: ia == 1 ? '到货通知' : '取消到货通知',
                content: ia == 1 ? '该礼品到货时，我们会第一时间推送消息给您。' : '您确定取消到货通知？取消后，礼品到货时将不会推送消息给您。',
                msg: ia == 1 ? '设置成功' : '已取消到货通知',
            }
            this.setData({
                ia: evet.currentTarget.dataset.ia,
                isGoodsComfirm: true,
                modal: modal_info,
                isArrivalNotice: true,
            })
        }),
        CancelGoodsModal: common.throttle(function () {
            this.setData({
                isGoodsComfirm: false,
                isArrivalNotice: false,
            })
        }),
        hideGoodsModel: common.throttle(function () {
            let _this = this,
                ia = _this.data.ia
            _this.setData({
                isGoodsComfirm: false,
            })
            _this.doArrivalNotice(ia, function () {
                let giftInfo = _this.data.giftInfo
                giftInfo.gds = _this.data.modal.gds
                _this.setData({
                    giftInfo: giftInfo,
                },
                    function () {
                        _this.setData({
                            isArrivalNotice: false,
                        })
                    }
                )
                common.showToast(_this.data.modal.msg)
            })
        }),
        /**
         * 更改到货通知的数据
         */
        async doArrivalNotice (ia, callback) {
            let _this = this
            let postData = {}
            if (ia == 1) {
                const AuthApplyId = await this.requestSubscribeMessageByMsgkey(801)
                postData = {
                    mid: getApp().globalData.mallId,
                    gid: _this.options.gid,
                    m: common.getUid(),
                    ia: parseInt(ia),
                    AuthApplyId,
                }
            } else {
                postData = {
                    mid: getApp().globalData.mallId,
                    gid: _this.options.gid,
                    m: common.getUid(),
                    ia: parseInt(ia),
                }
            }
            common.invokeAPI(
                `${_this.data.giftAPIDomain}giftmanager/ArrivalNotice`,
                postData, {
                successCallback: function (res) {
                    callback()
                },
                errorCallback: function (res) {
                    let modal_info = {
                        title: '提示',
                        content: typeof res.e === 'undefined' ? '网络异常,请重试' : res.e,
                        cancel: 'cancelRefreshfunction',
                        confirm: 'confirmRefreshfunction',
                        confirmText: '重新加载',
                        cancelText: '取消',
                    }
                    _this.setData({
                        isComfirm: true,
                        modal: modal_info,
                    })
                },
            },
                1
            )
        },
        /**
         * 刷新默认地址
         */
        getDefaultShippingAddress: function () {
            let _this = this
            common.invokeAPI(
                `${_this.data.giftAPIDomain}giftmanager/GetDefaultShippingAddress`, {}, {
                successCallback: function (res) {
                    if (res.d.ID > 0) {
                        // 有默认地址
                        // 写入cookie
                        common.setCookie('_SelShippingAddress', JSON.stringify(res.d))
                    } else {
                        // 清掉cookie
                        wx.removeStorage({
                            key: '_SelShippingAddress',
                            success (res) {
                                console.log(res.data)
                            },
                        })
                    }
                },
                errorCallback: function (res) {
                    if (res.m == 320) {
                        let pageUrl = _this.pageUrl
                        common.goAuthPage(pageUrl)
                    } else {
                        common.showToast(
                            typeof res.e === 'undefined' ? '网络异常,请重试' : res.e
                        )
                    }
                },
            },
                1
            )
        },
        /**
         * 检查卡等级
         */
        checkCardGrade: function () {
            var _this = this
            var canExchange = false
            canExchange = _this.checkVipCard()
            return canExchange
        },
        checkVipCard: function () {
            var _this = this
            var canExchange = _this.data.giftInfo.CanExchange // _this.data.giftInfo.IsNeedVIPCard && !_this.data.giftInfo.UserIsVipCard;
            if (!canExchange) {
                _this.showInvalidCardGrade()
            }
            return canExchange
        },
        checkForExchangeGift: function () {
            return new Promise((resolve, rejected) => {
                let postData = {
                    'MallID': getApp().globalData.mallId, // 商场ID 
                    'GID': this.options.gid,// 礼品ID
                    'UID': common.getUid(),// 用户ID
                }
                common.invokeAPI(
                    `${this.data.giftAPIDomain}giftmanager/CheckForExchangeGift`,
                    postData, {
                    successCallback: function (res) {
                        if (res.m == 1) {
                            let m = res.m
                            resolve({ m })
                        } else {
                            wx.showToast({
                                icon: 'none',
                                duration: 2000,
                                title: res.e ? res.e : res.errMsg,
                            })
                            try {
                                rejected(res)
                            } catch (res) {
                                console.log(`${res}ressssss`)
                            }
                        }
                    },
                    errorCallback: function (res) {
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: res.e ? res.e : res.errMsg,
                        })
                        rejected(res)
                    },
                }
                )
            })
        },
        /**
         * 自己兑换
         */
        click: function () {
            var _this = this
            if (!common.getAuthToken() || this.data.checkToken != common.getAuthToken()) {
                let pageUrl = _this.pageUrl
                common.goAuthPage(pageUrl)
                return
                // common.goAuthPage();
            }
            // 检查卡等级
            if (!_this.checkCardGrade()) return false
            if (!this.data.giftInfo.NewPeopleCanBuy) {
                common.showToast('抱歉，本礼品仅限新注册会员可购买')
                return
            }

            // 直接跳转至兑换页面
            this.checkForExchangeGift().then((res) => {
                if (res.m == 1) {
                    var url = `${this.data.giftWebDomain + getApp().globalData.mallId}/Exchange?gid=${_this.options.gid}`
                    if (_this.data.nowSelectDiscountData.DiscountID != 0 && !common.isNullOrEmpty(_this.data.nowSelectDiscountData.DiscountID)) {
                        url += '&did=' + _this.data.nowSelectDiscountData.DiscountID
                    }

                    common.goRoutePage(url, 'navigateTo', false, true)
                }
            })

            return false
        },
        confirm: function () {
            this.setData({
                ispopshow: true,
            })
        },
        hideDiscountMcConModel: function () {
            this.setData({
                isShowMcComfirm: false,
            })
        },
        // 点击分享操作
        shareThis: function () {
            this.setData({
                beginShare: true,
            })
        },
        // 关闭分享
        closepal: function () {
            this.setData({
                beginShare: false,
            })
        },
        returnfunction: common.throttle(function () {
            this.setData({
                isComfirm: false,
            })
            common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId)
        }),
        refreshfunction: common.throttle(function () {
            this.setData({
                isComfirm: false,
            })
            this.getGiftInfoDetail()
        }),
        confirmNotVipfunction: common.throttle(function () {
            this.setData({
                isNotVipConfirm: false,
            })
            common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?` + `redirectUrl=${encodeURIComponent(this.pageUrl)}`
            )
        }),
        cancelRefreshfunction: common.throttle(function () {
            this.setData({
                isRefreshComfirm: false,
                isArrivalNotice: false,
            })
        }),
        confirmRefreshfunction: common.throttle(function () {
            this.setData({
                isRefreshComfirm: false,
                isArrivalNotice: false,
            })
            this.getGiftInfoDetail()
        }),
        //  banner切换
        swiperChange: function (e) {
            this.setData({
                currentSwiper: e.detail.current,
            })
        },
    })
)
