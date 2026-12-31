import gmstools from '../gmstools.js';
import Modal from '../ui/components/modal/modal';
const app = getApp();
Page({
    gmsdata: null,
    data: {
        show_content: false,
    },
    onLoad() {
        var that = this;
        wx.showLoading({
            title: '加载中',
          });
          
        gmstools.init(app, {
            success(res) {
                console.log('GMS inited.');
                gmstools.getMissionList({
                    success(res) {
                        that.gmsdata = res;
                         that.viewMissionList();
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
    onShow() {},
    viewMissionList() {
        this.setData({
            show_content: true,
            list: this.gmsdata.list
        });
    },
    viewMission(e) {
        var transid = e.currentTarget.dataset.id;
        wx.navigateTo({
          url: 'detail?transid='+transid,
        })
    },
    onShareAppMessage() {
        return {
            title: '用心好生活节',
            imageUrl: '../assets/share.png',
            path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
        } 
      },
});
