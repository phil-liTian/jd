const master = require('../../../utils/app/master.js');
// @ts-ignore
import common from '../../../utils/common';
import { getShopDetail, getCommentList, getIsLaud, laudInsertAsy, favourite, getIsCollection, getLineStatusBatch } from '../../../extra/apis/shop/index';
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils';
import { toChinesNum, getRect } from '../../../extra/extraUtils/extraUtils';
Page(master.build({
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/njjywy/shop/detail',
            _signid: 0,
            _tit: '商户详情',
        },
        shopDetail: {},
        descOpenStatus: false,
        descTextHeight: 0,
        shopId: '',
        cellectClass: '',
        laudCount: '',
        laudClass: '',
        IsCancel: false,
        commentListData: {}, //评论列表数据
    },
    onLoad: function () {
        this.setData({
            shopId: this.options.id,
        });
        this.getShopDetail();
    },
    getBlockHeight() {
        wx.nextTick(() => {
            getRect(this, '.shop-info-content-text').then(res => {
                if (res) {
                    const { height } = res;
                    this.setData({
                        descTextHeight: height,
                    });
                }
            });
        });
    },
    /**
     * @describe: 获取商户详情
     * @user: holmes
     * @date: 2021/11/25
     * @params:
     * @return:
     */
    getShopDetail() {
        getShopDetail({
            ID: this.options.id,
        }).then((res) => {
            var _a, _b;
            if (res.d) {
                const { FloorName, DoorNo, MallName, HasQueue, TelphoneList } = res.d;
                const floorMatched = FloorName.match(/\d+/);
                const floorMatchedNumber = floorMatched && floorMatched[0];
                const floor = FloorName.includes('B') ? 0 - Number(floorMatchedNumber) : Number(floorMatchedNumber);
                if (HasQueue) {
                    this.getLineList();
                }
                /* 转化成：吾悦广场B座一层 B1066 */
                // const floorWord = FloorName.substring(0, 1)
                this.setData({
                    shopDetail: Object.assign(Object.assign({}, res.d), { position: `${MallName}${toChinesNum(floor, '地下')}层 ${DoorNo}`, TelphoneString: (_b = (_a = TelphoneList.map(n => n.Phone)) === null || _a === void 0 ? void 0 : _a.filter(n => n)) === null || _b === void 0 ? void 0 : _b.join('') }),
                }, () => {
                    this.getBlockHeight();
                });
            }
        });
    },
    getLineList() {
        getLineStatusBatch({
            ShopIDList: [this.options.id],
        }).then(res => {
            if (!res.d) {
                return;
            }
            const { IsQueue: isQueue, ShopQueueStatusList: shopQueueStatusList } = res.d;
            if (isQueue && (shopQueueStatusList === null || shopQueueStatusList === void 0 ? void 0 : shopQueueStatusList.length)) {
                const id = +this.options.id;
                const item = shopQueueStatusList.find(n => n.ShopID === id) || {};
                const { ShopQueueStatus: status, SeatModelList: seatModelList } = item;
                const { domain, mallId } = getApp().globalData;
                const number = seatModelList === null || seatModelList === void 0 ? void 0 : seatModelList.reduce((sum, n) => sum + n.WaitNum, 0);
                switch (status) {
                    case 0:
                        item.numStr = number + item.QueueUnit;
                        item.statusStr = '正在排队';
                        item.isNeednLineUp = true;
                        item.lineUpUrl = `${domain}a/catering/${mallId}/food/lineup?sid=${item.ShopID}`;
                        break;
                    case 1:
                        item.statusStr = '需要现场取号';
                        item.isNeednLineUp = false;
                        break;
                    case 2:
                        item.statusStr = '当前不需要排队';
                        item.isNeednLineUp = false;
                        break;
                    case 3:
                        item.statusStr = '休息中';
                        item.isNeednLineUp = false;
                        break;
                    case 4:
                        item.statusStr = '暂停取号~';
                        item.isNeednLineUp = false;
                        break;
                    case 5:
                        item.statusStr = '暂停取号';
                        item.isNeednLineUp = false;
                        break;
                }
                this.setData({
                    ['shopDetail.shopQueueStatusList']: item,
                });
            }
        });
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
        this.commentList();
        this.laudCount();
        this.favourite();
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
    openDesc() {
        if (!this.data.descOpenStatus) {
            getRect(this, '.shop-info-content-text').then(res => {
                if (res) {
                    const { height } = res;
                    this.setData({
                        descTextHeight: height,
                        descOpenStatus: true,
                    });
                }
            });
            return;
        }
        this.setData({
            descOpenStatus: !this.data.descOpenStatus,
        });
    },
    //评论列表
    commentList: function () {
        const { shopId } = this.properties;
        const { mallId, domain } = getApp().globalData;
        getCommentList({
            RID: shopId,
            MallID: mallId,
            CommentType: 1,
        }).then(res => {
            const result = res.d;
            result.List.forEach(function (item) {
                if (common.isNullOrEmpty(item.UserAvatar)) {
                    item.imgAvatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png';
                }
                else {
                    item.imgAvatar = common.getAvatar(item.UserAvatar, 100, 100);
                }
                item.CommentTime = common.dateSlotFromat(item.CommentTime);
                if (common.isNullOrEmpty(item.ReplyContent)) {
                    item.ReplyContent = '';
                }
                var arrImg = item.Photo.split(',');
                item.arrImg = arrImg.filter(item => item).map(item => common.formatImgUrl(item));
            });
            result.commentListUrl = `${domain}a/home/${mallId}/Comment/List?rid=${shopId}`;
            result.addCommentUrl = `${domain}a/home/${mallId}/Comment/Add?rid=${shopId}`;
            this.setData({
                commentListData: result,
            });
        });
    },
    //点赞数
    laudCount: function () {
        const { mallId } = getApp().globalData;
        getIsLaud({
            RID: this.properties.shopId,
            Type: 1,
            MID: mallId,
        }).then(res => {
            if (res.d) {
                const { LaudCount, IsLaud } = res.d;
                this.setData({
                    laudCount: LaudCount < 1000 ? LaudCount : '999+',
                    laudClass: IsLaud ? 'Siconv2-assist cur' : this.data.laudClass,
                });
            }
        });
    },
    toLaud() {
        if (this.data.laudClass) {
            return;
        }
        const { mallId } = getApp().globalData;
        if (!common.isLogin()) {
            let pageUrl = this.pageUrl;
            common.goAuthPage(pageUrl);
        }
        else {
            laudInsertAsy({
                RID: this.properties.shopId,
                MID: mallId,
                Type: 1,
            }).then(res => {
                if (res.m) {
                    const count = res.d;
                    this.setData({
                        laudCount: count < 1000 ? count : '999+',
                        laudClass: res.d ? 'Siconv2-assist cur' : '',
                    });
                }
            });
        }
    },
    //收藏
    collection() {
        if (!common.isLogin()) {
            // 去登陆界面
            let pageUrl = this.pageUrl;
            common.goAuthPage(pageUrl);
        }
        else {
            const { mallId } = getApp().globalData;
            favourite({
                RID: this.properties.shopId,
                MID: mallId,
                Type: 3,
                IsCancel: this.data.isCancel,
            }).then(res => {
                if (res.m) {
                    this.setData({
                        isCancel: res.d,
                        cellectClass: res.d ? 'Siconv2-store cur' : '',
                    });
                }
            });
        }
    },
    //是否收藏
    favourite() {
        const { mallId } = getApp().globalData;
        getIsCollection({
            RID: this.properties.shopId,
            MID: mallId,
            Type: 3,
        }).then(res => {
            if (res.m) {
                this.setData({
                    isCancel: res.d,
                    cellectClass: res.d ? 'Siconv2-store cur' : '',
                });
            }
        });
    },
    //点击分享操作
    shareThis: function () {
        if (Object.keys(this.data.shopDetail).length === 0)
            return;
        this.setData({
            beginShare: true,
        });
    },
    /* 关闭分享弹窗 */
    closepal: function () {
        this.setData({
            beginShare: false,
        });
    },
    onShareAppMessage: function () {
        this.closepal();
        let shareTitle = '';
        let sharePhoto = '';
        if (this.data.shopDetail.STitle) {
            shareTitle = this.data.shopDetail.STitle;
        }
        else {
            shareTitle = this.data.shopDetail.Name;
        }
        if (this.data.shopDetail.SPhoto) {
            sharePhoto = dealWidthImage(this.data.shopDetail.SPhoto);
        }
        else {
            sharePhoto = this.data.shopDetail.shopPhoto;
        }
        let shareUrl = this.shareUrl;
        return {
            title: shareTitle,
            path: shareUrl,
            imageUrl: sharePhoto,
        };
    },
    // 打开电话弹窗
    openPhoneModal: function () {
        this.setData({
            isShowPhoneModal: true,
        });
    },
    closePhoneModal: function () {
        this.setData({
            isShowPhoneModal: false,
        });
    },
    /**
     * 用户点击右上角分享
     */
}));
