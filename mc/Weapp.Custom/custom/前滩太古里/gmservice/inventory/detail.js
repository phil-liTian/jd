import gmstools from '../gmstools.js';
const app = getApp();
Page({
    bDevelopment: false,
    transid: '',
    token: '',
    gmsdata: null,
    data: {
        show_content: false,
        isBack: true,
        isHome: false,
        x: 0,
        y: 0,
    },
    onLoad(options) {
        if (wx.getSystemInfoSync().platform == 'devtools')
            this.bDevelopment = true;

        //隐藏分享按钮
        if (!this.bDevelopment) {
            wx.hideShareMenu({
                menus: ['shareAppMessage', 'shareTimeline']
            });
        }

        //如果是分享过来页面，按钮由返回改为首页
        if (options.hasOwnProperty('ref') && options.ref == 'share') {
            this.setData({
                isBack: false,
                isHome: true && app.globalData.gmshome.length > 0
            });
        }

        if (options.hasOwnProperty('transid'))
            this.transid = options.transid;

        if (options.hasOwnProperty('token'))
            this.token = options.token;

        if (this.transid == '') {
            gmstools.showMessage("访问失败，缺少参数", app.globalData.gmsroot + "index");
            return;
        }

        wx.showLoading({
            title: '加载中',
          });

        var that = this;
        gmstools.init(app, {
            success(res) {
                console.log('GMS inited.');
                gmstools.getInventoryDetail(that.transid, that.token, {
                    success(res) {
                        that.gmsdata = res;
                        that.viewInventory();
                        wx.hideLoading();
                    },
                    fail(res) {
                        gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
                    }
                });
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            }
        });
    },
    onUnload() {
        if (!this.bDevelopment)
            wx.stopDeviceMotionListening();
    },
    viewInventory() {
        this.setData({
            show_content: true,
            inv_image: this.gmsdata.inventory.inv_image,
            inv_title: this.gmsdata.inventory.inv_title,
            inv_brief: this.gmsdata.inventory.inv_brief,
            expdate: this.gmsdata.inventory.expdate,
            sharable: parseInt(this.gmsdata.sharable) == 1 ? true : false,
            acceptable: parseInt(this.gmsdata.acceptable) == 1 ? true : false,
            show_accept: this.gmsdata.inventory.log_state == 0 && this.gmsdata.inventory.inv_type == 1,
        });
        if (!this.bDevelopment)
            this.detect();

    },
    onAccept() {
        var that = this;
        wx.showModal({
            title: '核销礼券',
            content: '您是否现在核销，一经核销不可恢复，请由工作人员点击',
            success(res) {
                if (res.confirm) {
                    that.onUseInventory();
                } else if (res.cancel) {
                    console.log('用户点击取消')
                }
            }
        })
    },
    onUseInventory() {
        gmstools.useInventory(this.gmsdata.inventory.log_transid, {
            success(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            }
        });
    },
    detect() {
        let self = this;
        // 设备方向
        wx.startDeviceMotionListening({
            interval: 'ui',
        });
        wx.onDeviceMotionChange((result) => {
            var xVal = -(result.gamma).toFixed(2) / 5;
            var yVal = -(result.beta - 30).toFixed(2) / 5;
            self.setData({
                x: xVal > 45 ? 30 : (xVal < -45 ? -45 : xVal),
                y: yVal > 45 ? 30 : (yVal < -45 ? -45 : yVal),
            })
        })
    },
    onShareAppMessage() {
        var preTitle = '您的好友赠送您一个奖品：';
        if (this.gmsdata.inventory.inv_type == 2)
            preTitle = '您的好友赠送您一个勋章：';

        return {
            title: preTitle + this.gmsdata.inventory.inv_title,
            imageUrl: this.gmsdata.inventory.inv_image,
            path: 'pages/gms/inventory/detail?ref=share&transid=' + this.transid + '&token=' + this.gmsdata.token,
        }
    },    
    onAcceptFromFriend() {
        gmstools.transferInventory(this.transid, {
            success(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            }
        });
    },
});