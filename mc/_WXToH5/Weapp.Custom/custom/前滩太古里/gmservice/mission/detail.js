import gmstools from '../gmstools.js';
const app = getApp();
Page({
    bRefresh: false,
    bUnloaded: false,
    bDevelopment: false,
    tag: '',
    transid: '',
    gmsdata: null,
    token: '',
    sysinfo: null,
    mission_ready: true,
    data: {
        customBar: app.globalData.customBar,
        isBack: true,
        isHome: false,
        show_content: false,
        show_mission: false,
        show_completion: false,
        show_progress: false,
        show_arscanner: false,
        show_map: false,
        show_about: false,
        mission_ready: false,
        show_page: false
    },
    onLoad(options) {
        this.sysinfo = wx.getSystemInfoSync();
        if (this.sysinfo.platform == 'devtools')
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

        if (options.hasOwnProperty('token'))
            this.token = options.token;

        if (options.hasOwnProperty('tag'))
            this.tag = options.tag;

        if (options.hasOwnProperty('transid'))
            this.transid = options.transid;

        if (this.tag == '' && this.transid == '') {
            gmstools.showMessage('访问失败，缺少参数', app.globalData.gmsroot + "index");
            return;
        }

        wx.showLoading({
            title: '加载中',
            mask: true
        });

        var that = this;
        gmstools.init(app, {
            success(res) {
                console.log('GMS inited.');
                gmstools.getMissionDetail(that.transid, that.tag, that.token, {
                    success(res) {
                        that.gmsdata = res;
                        that.viewMission();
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
        this.bUnloaded = true;
    },
    viewMission() {
        var bCompleted = false;
        var bProgress = false;
        var _log_count = 0;
        //如果是已经获取的任务，则读取交易编号
        if (this.gmsdata.mission.hasOwnProperty('log_transid')) {
            this.transid = this.gmsdata.mission.log_transid;
            if (this.gmsdata.mission.state == 1)
                bCompleted = true;
            else
                bProgress = true;

            _log_count = parseInt(this.gmsdata.mission.log_count);
        }

        var _mis_count = parseInt(this.gmsdata.mission.mis_count_task);
        if (parseInt(this.gmsdata.mission.mis_type) == 3)
            _mis_count = parseInt(this.gmsdata.mission.mis_count_checkpoint);

        var _percents = 0;
        if (_mis_count > 0) {
            if (_log_count == 0)
                _percents = (0.1 * 100) / _mis_count;
            else
                _percents = _log_count * 100 / _mis_count;
        }

        var mis_type = parseInt(this.gmsdata.mission.mis_type);
        //如果推理任务，则灰度后续关卡
        var _active = 100;
        if (mis_type == 2) {
            for (var i = 0; i < this.gmsdata.tasklist.length; i++) {
                if (this.gmsdata.tasklist[i].state == 0) {
                    _active = this.gmsdata.tasklist[i].index;
                    break;
                }
            }
        }

        //判定开始状态
        this.mission_ready = parseInt(this.gmsdata.mission.mis_ready) == 1;

        //2021.9.12, 初始化地图任务的热点标注
        var def_flag_size = Math.round(this.sysinfo.windowWidth * 100 / 600);
        var def_flag_on = this.gmsdata.mission.mis_flag_on;
        var def_flag_off = this.gmsdata.mission.mis_flag_off;
        for (var i = 0; i < this.gmsdata.tasklist.length; i++) {
            if (parseInt(this.gmsdata.tasklist[i].flag_size) > 0)
                this.gmsdata.tasklist[i].flag_size = Math.round(this.sysinfo.windowWidth * parseInt(this.gmsdata.tasklist[i].flag_size) / 600);
            else
                this.gmsdata.tasklist[i].flag_size = def_flag_size;
            if (this.gmsdata.tasklist[i].flag_on == '')
                this.gmsdata.tasklist[i].flag_on = def_flag_on;
            if (this.gmsdata.tasklist[i].flag_off == '')
                this.gmsdata.tasklist[i].flag_off = def_flag_off;
        }

        this.setData({
            show_content: this.gmsdata.mission.state != -1,
            mis_image: this.gmsdata.mission.mis_image,
            mis_title: this.gmsdata.mission.mis_title,
            mis_brief: this.gmsdata.mission.mis_brief,
            mis_map: this.gmsdata.mission.mis_map,
            mis_mode: parseInt(this.gmsdata.mission.mis_mode),
            tasklist: this.gmsdata.tasklist,
            ended: parseInt(this.gmsdata.ended) == 1 ? true : false,
            sharable: parseInt(this.gmsdata.sharable) == 1 ? true : false,
            acceptable: parseInt(this.gmsdata.acceptable) == 1 ? true : false,
            show_accept: this.gmsdata.mission.state == -1,
            show_completion: bCompleted,
            show_progress: bProgress,
            show_arscanner: (parseInt(this.gmsdata.owned) == 1 && this.gmsdata.mission.mis_arscanner.length > 10 && bProgress) ? true : false,
            mis_count: _mis_count,
            log_count: _log_count,
            percents: _percents,
            note: this.gmsdata.mission.note,
            active: _active,
            window_h: this.sysinfo.windowHeight,
            window_w: this.sysinfo.windowWidth,
            map_ratio: this.sysinfo.windowWidth / 600,
            mission_ready: this.mission_ready,
            show_page: true
        });
        this.updateRestTime();
    },
    updateRestTime() {
        if (this.bUnloaded)
            return;

        //计算结束时间
        var rest_time = '';
        var bUpdating = false;
        var tm = Math.floor(new Date().getTime() / 1000);
        var deadline = parseInt(this.gmsdata.mission.expdate);
        if ((deadline - tm) > 86400 * 10)
            rest_time = this.gmsdata.mission.expdate_text;
        else if (deadline <= tm) {
            rest_time = '任务已过期';
        } else {
            var days = 0;
            var hours = 0;
            var minutes = 0;
            deadline -= tm;
            if (deadline >= 86400) {
                days = Math.floor(deadline / 86400);
                deadline -= 86400 * days;
            } else {
                bUpdating = true;
            }
            if (deadline >= 3600) {
                hours = Math.floor(deadline / 3600);
                deadline -= 3600 * hours;
            }
            if (deadline >= 60) {
                minutes = Math.floor(deadline / 60);
                deadline -= 60 * minutes;
            }
            if (days > 0)
                rest_time = '还剩时间：' + days + '天' + hours + '小时' + minutes + '分钟';
            else if (hours > 0)
                rest_time = '还剩时间：' + hours + '小时' + minutes + '分钟' + deadline + '秒';
            else
                rest_time = '还剩时间：' + minutes + '分钟' + deadline + '秒';
        }
        this.setData({
            expdate_text: rest_time
        });

        if (bUpdating) {
            var that = this;
            setTimeout(function () {
                that.updateRestTime();
            }, 1000);
        }
    },
    onShow() {
        //如果跳转后，需要重新刷新下此页面
        if (this.bRefresh) {
            this.bRefresh = false;
            var that = this;
            wx.showLoading({
                title: '更新中',
                mask:true
            });
            gmstools.getMissionDetail(that.transid, that.tag, that.token, {
                success(res) {
                    that.gmsdata = res;
                    that.viewMission();
                    wx.hideLoading();
                },
                fail(res) {
                    gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
                }
            });
        }
    },
    onAccept() {
        var that = this;
        gmstools.getMission(this.tag, {
            success(res) {
                wx.showModal({
                    title: '提示',
                    content: res.msg,
                    showCancel: false,
                    success(res) {
                        wx.redirectTo({
                            url: 'detail?tag=' + that.tag,
                        });
                    }
                });
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            }
        });
    },
    onARScan() {
        wx.navigateTo({
            url: this.gmsdata.mission.mis_arscanner,
        });
        this.bRefresh = true;
    },
    /*
    onShareAppMessage() {
        return {
            title: '您的好友转让任务：' + this.gmsdata.mission.mis_title,
            imageUrl: this.gmsdata.mission.mis_image,
            path: 'pages/gms/mission/detail?ref=share&transid=' + this.transid + '&token=' + this.gmsdata.token,
        }
    },*/
    onShareAppMessage() {
        return {
            title: '用心好生活节',
            imageUrl: '../assets/share.png',
            path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
        } 
      },
    onAcceptFromFriend() {
        var that = this;
        gmstools.transferMission(this.transid, {
            success(res) {
                wx.showModal({
                    title: '提示',
                    content: res.msg,
                    showCancel: false,
                    success(res) {
                        that.setData({
                            show_accept: false,
                            show_arscanner: that.gmsdata.mission.mis_arscanner.length > 10 ? true : false,
                        });
                    }
                });
            },
            fail(res) {
                gmstools.showMessage(res.msg, app.globalData.gmsroot + "index");
            }
        });
    },
    onViewAbout() {
        this.setData({
            show_about: true
        });
    },
    onViewMap() {
        this.setData({
            show_map: true
        });
    },
    onViewTips(e) {
        if (this.data.show_completion)
            return;

        var id = e.currentTarget.dataset.id;
        var _tips = this.gmsdata.tasklist[id].tips;
        if (_tips == "")
            return;

        this.setData({
            show_tips: true,
            tips: _tips
        });
    }
});