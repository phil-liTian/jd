import gmstools from '../gmstools.js';
const app = getApp();

Page({
    home_path: 'scene/home',
    tag: '',
    data: {
        window_w: 360,
    },
    onLoad(options) {
        var that = this;
        this.sysinfo = wx.getSystemInfoSync();
        this.setData({
            window_w: this.sysinfo.windowWidth
        });

        if (options.hasOwnProperty('tag'))
            this.tag = options.tag;

        if (this.tag == '') {
            gmstools.showMessage('访问失败，缺少参数', app.globalData.gmsroot + this.home_path);
            return;
        }

        gmstools.init(app, {
            success(res) {
                gmstools.getTask(that.tag, {
                    success(res) {
                        if (parseInt(res.state) > 1) {
                            //已完成任务
                            app.globalData.gmscheck = true;
                            gmstools.showMessage(res.msg, app.globalData.gmsroot + that.home_path);
                        } else {
                            //只完成关卡
                            if (res.task.tas_url.length > 10) {
                                gmstools.showMessage(res.msg, res.task.tas_url);
                            } else {
                                //返回窗口
                                var pages = getCurrentPages();
                                if (pages.length > 1) {
                                    gmstools.showMessage(res.msg, "");
                                }else{
                                    gmstools.showMessage(res.msg, app.globalData.gmsroot + that.home_path);
                                }
                            }
                        }
                    },
                    fail(res) {
                        gmstools.showMessage(res.msg, app.globalData.gmsroot + that.home_path);
                    }
                });
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + that.home_path);
            }
        });
    },
});