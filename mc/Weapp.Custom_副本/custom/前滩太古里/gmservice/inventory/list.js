import gmstools from '../gmstools.js';
import Modal from '../ui/components/modal/modal';
const app = getApp();
Page({
    _badges: null,
    _tickets: null,
    gmsdata: null,
    data: {
        show_content: false,
        iconList: [
            {
                icon: 'https://www.iffline.com/upload/gms/20210509/inv-123461-1620563820.jpg',
                color: 'red',
                name: '智慧达人'
            },
            {
                icon: 'https://www.iffline.com/upload/gms/20210509/inv-123461-1620563777.jpg',
                color: 'red',
                name: '上生之星'
            }
        ],
        gridCol: 4,
        gridBorder: false
    },
    onLoad() {
        wx.showLoading({
            title: '加载中',
          });

        var that = this;
        this._badges = new Array();
        this._tickets = new Array();
        gmstools.init(app, {
            success(res) {
                console.log('GMS inited.');
                gmstools.getInventoryList({
                    success(res) {
                        that.gmsdata = res;
                        that.viewInventoryList();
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
    viewInventoryList() {
        for (var i = 0; i < this.gmsdata.list.length; i++) {
            if (this.gmsdata.list[i].inv_type == 2)
                this._badges.push(this.gmsdata.list[i]);
            else
                this._tickets.push(this.gmsdata.list[i]);
        }
        this.setData({
            badges: this._badges,
            tickets: this._tickets,
            show_content: true
        })
    },
    viewInventory(e) {
        var transid = e.currentTarget.dataset.id;
        var url = e.currentTarget.dataset.url;
        var type = parseInt(e.currentTarget.dataset.type);
        var state = parseInt(e.currentTarget.dataset.state);

        //已经核销将不能在查看。
        if (state == 1)
            return;

        if (type == 1 || type == 2) {
            wx.navigateTo({
                url: 'detail?transid=' + transid,
            });
        } else {
            //判定是否是第三方小程序
            var params = url.split('|');
            if (params.length == 2) {
                wx.navigateToMiniProgram({
                    appId: params[0],
                    path: params[1],
                });
            } else {
                wx.navigateTo({
                    url: url,
                });
            }
        }
    }
});
