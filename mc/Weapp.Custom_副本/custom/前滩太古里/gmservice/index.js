import gmstools from './gmstools.js';
var app = getApp(); //取得全局App实例

Page({
    isMain: true, //判定是否是主程序
    _swiperList: null,
    lastUpdate: 0,
    mis_tag: '',
    gmsdata: null,
    data: {
        stage_height: 500, //app.globalData.custom ? 500 : 300,
        scene_height: 500, //app.globalData.custom ? 500 : 400,
        badge_margin_top: 230, //app.globalData.custom ? 230 : 180,
        level_margin_top: 0, //app.globalData.custom ? 0 : 100,
        show_content: false,
        show_back: false,
        show_home: false,
        list: [{
                icon: 'cuIcon-list',
                en: 'color',
                cn: '我的任务',
                url: '/gmservice/mission/list'
            },
            {
                icon: 'cuIcon-selection',
                en: 'layout',
                cn: '我的宝箱',
                url: '/gmservice/inventory/list'
            }
        ],
        isSquare: false,
        swiperList: null,
    },
    onLoad() {
        
        //非通用模式，跳转到子页面
        wx.redirectTo({
          url: 'scene/home',
        });
        return;
        
        var that = this;
        this.lastUpdate = new Date().getTime();
        wx.showLoading({
            title: '加载中',
        });

        var pages = getCurrentPages();
        if (pages.length > 1) {
            this.setData({
                show_back: true
            });
        } else {
            if (app.globalData.gmshome.length > 0 && !this.isMain) {
                this.setData({
                    show_home: true
                });
            }
        }
        gmstools.init(app, {
            success(res) {
                console.log('GMS inited.');
                that.onStart();
            },
            fail(res) {
                gmstools.showMessage(res.msg, '');
            }
        });
    },
    onStart() {
        app.globalData.gmscheck = false;
        
        var that = this;
        gmstools.start({
            success(res) {
                that.gmsdata = res;
                that._swiperList = new Array();
                for (var i = 0; i < res.missionlist.length; i++) {
                    that._swiperList.push({
                        id: i,
                        tag: res.missionlist[i].mis_tag,
                        url: res.missionlist[i].mis_image
                    }); 
                }
                if (res.missionlist.length > 0)
                    that.mis_tag = that._swiperList[0].tag;

                that.setData({
                    show_content: true,
                    oid: 'ID:' + res.userinfo.oid,
                    swiperList: that._swiperList,
                    xplist: res.xplist,
                    badge: res.level.lev_image,
                    xp: parseInt(res.userinfo.use_xp),
                    level_name: res.level.lev_title,
                    next_level_score: parseInt(res.next_level.lev_score),
                    next_level_name: res.next_level.lev_title,
                    level_percentage: Math.round(parseInt(res.userinfo.use_xp) * 100 / parseInt(res.next_level.lev_score))
                });

                //显示最新经验值及奖品信息
                if (res.new_inventory > 0 || res.new_xp > 0) {
                    setTimeout(function () {
                        that.pop(res.new_xp, res.new_inventory);
                    }, 1500);
                }
                wx.hideLoading();
            },
            fail(res) {
                console.log(res);
                wx.hideLoading();
            }
        });
    },
    onShow() {
        var tm = new Date().getTime();
        if (tm - this.lastUpdate > 60 * 5 * 1000 || app.globalData.check) { //每5分钟更新次
            console.log("calling onStart");
            this.lastUpdate = tm;
            this.onStart();
        }
    },
    changeSwiper(e) {
        this.mis_tag = this._swiperList[e.detail.index].tag;
    },
    link(e) {
        const url = e.currentTarget.dataset.url;
        wx.navigateTo({
            url
        });
    },
    viewMission() {
        wx.navigateTo({
            url: 'mission/detail?tag=' + this.mis_tag,
        });
    },
    pop(new_xp, new_inventory) {
        var msg = '';
        if (new_xp > 0 && new_inventory == 0) {
            msg = '恭喜您获得' + new_xp + '点经验值！';
        } else if (new_xp == 0 && new_inventory > 0) {
            msg = '恭喜您获得' + new_inventory + '个奖品/勋章！';
        } else {
            msg = '恭喜您获得' + new_xp + '点经验值和' + new_inventory + '个奖品/勋章！';
        }
        wx.showToast({
            title: msg,
            icon: 'none',
        });
    },
    onViewBadge() {
        this.setData({
            show_xp: true
        })
    },
    onBack() {
        wx.navigateBack();
    },
    onHome() {
        wx.redirectTo({
            url: app.globalData.gmshome,
        })
    },
    //如果是第三方平台验证机制，分享首页
    onShareAppMessage() {
        var shareObj = {
            title: '前滩太古里：WellMap',
            path: 'gmservice/wellmap'
          };
          return shareObj;
    },
});