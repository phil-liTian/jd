//index.js
const locator = require('../../extra/mapUtils/locator');
var siteCommon = require('../../utils/config/site.js');
var common = require("../../utils/common.js");
const master = require("../../utils/app/master.js");
//获取应用实例
const app = getApp()

Page(master.build({
  // 分享页面
  onShareAppMessage() {
    return {
      title: getApp().shareTitle || 'Ai室内导航',
      path: common.isNullOrEmpty(this.data.page_url) ?'/custom/map/index':"/pages/index/index?q=" + this.data.page_url,
      imageUrl: agetApp().shareImageUrl,
      success: function (res) {
        wx.showToast({
          title: '分享成功'
        });
      },
      fail: function (res) {
        wx.showToast({
          title: '分享失败'
        });
      }
    };
  },
  data: {
    initnumber: 0,
    webviewSrc: '',
    member_id: '',
    charge: true,
    no_car: false,
    open_sensor: 1, // 是否上报sensor，默认上报
    serve_env: '',
    info: {},
    uuid: [],
    h5_url: '',
    access_token: '',
    qrcode_id: '',
    id: '',
    type: '0', // -1 反寻 0 寻店 1 正寻
    idx: '', // 索引
    candinateList: [],
    floor_data: null
  },
  onUnload() {
    locator.onUnload();
    locator.stopAll();
  },
  onReady() {
    if (this.data.initnumber != 0) {
      locator.startAll();
    }
  },
  getQueryParam(scene, key) {
    const reg = new RegExp('(^|&)' + key + '=([^&]*)(&|$)', 'i');
    const r = scene.match(reg);
    if (r != null) {
      return decodeURI(r[2]);
    }
    return '';
  },
  handleTapCandinateCar(e) {
    const info = e.currentTarget.dataset.info;
    const idx = e.currentTarget.dataset.idx;
    if (info.car_no) {
      this.info = info;
      this.setData({
        idx
      })
    }
  },
  handleBack() {
    wx.navigateBack();
  },
  handleConfirm() {
    this.setData({
      candinateList: []
    })
    this.handleFetchLot({type: 1, car_num: this.info.car_no});
  },
  onLoad(query) {
    let version = wx.getAccountInfoSync();
    let scene = query.scene;
    // 保持屏幕常量
    /*
     box_id 宝箱id
     car_num 车牌
     group_id 龚龙车位查询
     member_id 用于唯一标识
     access_token 用户token 每一次进入页面应该不一样
     place_id 场ID
    */
    let {
      end_position = '', // 目的地位置
      end_name = '',
      start_position = '', // 开始定位的位置
      floor_id = '',
      token = '',
      car_num = '', // 车牌号
      car_poi = '', 
      member_id = '', // 第三方用户标识 唯一
      third_id = '', // 第三方ID
      nav_type = '0', // -1 反寻 0 寻店 1 正寻暂时没有
      project_id = '', // 项目ID
      group_id = '',
      place_id = '',
      group = '', // 后端导航场地所在的组 @ycao
      type = '-1', // 1 正寻 -1 反寻
      floor = '', // 目的地楼层
      box_id,
    } = query;
    if (query.scene && (query.scene.type !== undefined)) {
      type = query.scene.type;
    };
    end_position = end_position || car_poi;
    // 导航
    // if (!member_id) {
    //   return wx.showToast({
    //     icon: 'none',
    //     title: '缺少会员ID参数',
    //   })
    // }
    member_id= common.getCookie(siteCommon.Cookie_UidName);
    this.data.member_id = member_id;
    this.data.end_name = end_name;
    if (type) {
      this.data.type = type;
    }
    wx.setKeepScreenOn({
      keepScreenOn: true
    });
    console.log(123123, place_id);
    // 获取场景值
    wx.request({
      method: 'GET',
      url: `https://guide-admin.aibee.cn/guide/jump?project_id=${place_id || project_id || group || app.group}&qid=${this.getQueryParam(decodeURIComponent(scene), 'qid') || ''}`,
      success: (res) => {
        if (version && version.miniProgram && version.miniProgram.envVersion != 'release') {
          // 体验版与开发版
          res.data.data.filter(ele => {
            if (ele.env && (type == '1' || (type == '-1')) && !car_num) {
              this.setData({
                ...ele,
                app_id: version.miniProgram.appId,
                group: ele.group,
                h5_url: `${(this.data.type == '-1' && !end_position) ? ele.h5_url_omap_shop : ele.h5_url}?place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&end_position=${end_position}&group_id=${ele.group_id}&third_id=${third_id}&member_id=${member_id}&car_num=${car_num}&token=${token}&box_id=${box_id}&from=${type}&dest_floor=${floor}`,
                place_id: ele.place_id
              }, () => {
                console.log(123123, this.data.h5_url);
                this.getMallData();
              })
            } else if (ele.env && car_num && type == '-1') {
              // 只传入车牌，需解析车位和楼层 寻车模式 反寻
              console.log(1123120000, type, car_num);
              wx.request({
                method: 'POST',
                url: `https://robot-vr.aibee.cn/navigation/car-location`,
                data: {
                  group_id: ele.group_id || app.group_id,
                  car_plate: car_num,
                  image_upload_cloud: 2
                },
                header: {
                  "group-id": ele.group_id || app.group_id
                },
                success: (resp) => {
                  if (resp.data.error_no == 0 && resp.data.data.floor) {
                    this.setData({
                      ...ele,
                      app_id: version.miniProgram.appId,
                      group: ele.group,
                      h5_url: `${ ele.h5_url }?place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&dest_floor=${resp.data.data.floor}&member_id=${member_id}&end_position=${resp.data.data.lot}&group_id=${ele.group_id}&car_num=${car_num}&token=${token}&box_id=${box_id}&from=${type}`,
                      place_id: ele.place_id
                    }, () => {
                      this.getMallData();
                    })
                  } else {
                    wx.showToast({
                      title: '车辆不存在',
                      icon: 'none'
                    })              
                  }
                },
                fail: () => {

                }
              })
            } else if (ele.env) {
              this.setData({
                ...ele,
                app_id: version.miniProgram.appId,
                group: ele.group,
                h5_url: `${this.data.type == '-1' && !end_position ? ele.h5_url_omap_shop : ele.h5_url }?place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&end_position=${end_position}&group_id=${ele.group_id}&dest_floor=${floor}&third_id=${third_id}&car_num=${car_num}&token=${token}&member_id=${member_id}&box_id=${box_id}&from=${ele.navi_model || type || 'sdk_shop'}`,
                place_id: ele.place_id
              }, () => {
                this.getMallData();
              })
            }
          });
        } else {
          // 正式颁布
          res.data.data.filter(ele => {
            if (!ele.env || ele.env === 'release') {
              if (scene) {
                // 扫码进入
                this.setData({
                  ...ele,
                  app_id: version.miniProgram.appId,
                  h5_url: `${this.data.type == '-1' ? ele.h5_url_omap_shop : ele.h5_url }?new=1&place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&end_position=${end_position}&group_id=${ele.group_id}&member_id=${member_id}&car_num=${car_num}&token=${token}&box_id=${box_id}&from=${ele.navi_model || type || 'sdk_shop'}`,
                  place_id: ele.place_id,
                  qrcode_id: this.getQueryParam(decodeURIComponent(scene), 'qid'),
                }, () => {
                  this.getMallData();
                })
              } else {
                // 非扫码进入
                if (type == '-1' && car_num) {
                  // 只传入车牌，需解析车位和楼层 寻车模式 反寻
                  wx.request({
                    method: 'POST',
                    url: `https://robot-vr.aibee.cn/navigation/car-location`,
                    data: {
                      group_id: ele.group_id || app.group_id,
                      car_plate: car_num,
                      image_upload_cloud: 2
                    },
                    header: {
                      "group-id": ele.group_id || app.group_id
                    },
                    success: (resp) => {
                      if (resp.data.error_no == 0 && resp.data.data.floor) {
                        this.setData({
                          ...ele,
                          app_id: version.miniProgram.appId,
                          group: ele.group,
                          h5_url: `${ ele.h5_url }?place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&dest_floor=${resp.data.data.floor}&member_id=${member_id}&end_position=${resp.data.data.lot}&group_id=${ele.group_id}&car_num=${car_num}&token=${token}&box_id=${box_id}&from=${type}`,
                          place_id: ele.place_id
                        }, () => {
                          this.getMallData();
                        })
                      } else {
                        wx.showToast({
                          title: '车辆不存在',
                          icon: 'none'
                        })              
                      }
                    },
                    fail: () => {

                    }
                  })
                } else {
                  this.setData({
                    ...ele,
                    app_id: version.miniProgram.appId,
                    group: ele.group,
                    h5_url: `${this.data.type == '-1' && !end_position ? ele.h5_url_omap_shop : ele.h5_url }?place_id=${ele.place_id}&start_position=${start_position}&group=${ele.group}&end_position=${end_position}&group_id=${ele.group_id}&dest_floor=${floor}&third_id=${third_id}&car_num=${car_num}&token=${token}&member_id=${member_id}&box_id=${box_id}&from=${ele.navi_model || type || 'sdk_shop'}`,
                    place_id: ele.place_id
                  }, () => {
                    this.getMallData();
                  })
                }
              }
            }
          })
        }
      }
    });
  },
  onHide() {
    locator.onHide();
  },
  getMallData() {
    if (app.track) {
      app.track.registerApp({
        product: 'GUIDE',
        platform_type: 'mobile-guide-wechat',
        env: 'production',
        MOBILE_GUIDE_WECHAT__place_id: this.data.place_id
      });
      app.track.init();
      if (this.data.member_id) {
        app.track.login(this.data.member_id);
      }
    }
    let miniListUrl = 'https://vrnav.aibee.cn/locate/mini/list?group=';
    wx.request({
      method: 'GET',
      url: miniListUrl + this.data.group + '&qid=' + (this.data.qrcode_id || '') + `&env=${this.data.serve_env}`,
      success: res => {
        this.setData({
          floor_data: res.data.data[0]
        }, () => {
          this.startWar(this.data.floor_data);
        });
      },
      fail: () => {
        wx.showToast({
          title: '网络异常，请检查网络设置',
          icon: 'none'
        })
      }
    });
  },
  startWar(query) {
    const { uuid } = query;
    this.setData({
      uuid: typeof uuid === 'string' ? [uuid] : uuid,
    });
    locator.onLoad(this, query);
    wx.login({
      success: (res) => {
        // 获取access-token
        const { store_id, ...json } = this.data.floor_data;
        const access_token = Date.now() + Math.floor(Math.random() * 100);
        if (this.data.member_id) {
          app.track && app.track.login(this.data.member_id || access_token);
        }
        this.setData({
          webviewSrc: `${this.data.h5_url || this.data.url}&access_token=${access_token}&qid=${this.data.qrcode_id}&user_id=${access_token}&env=${this.data.serve_env}&end_name=${this.data.end_name}`,
          initnumber: 1
        }, () => {
          console.log('res.data.data.access_token:  -------' + this.data.webviewSrc);
          if (this.data.open_sensor) {
            // 开启上报sensor
            locator.onInputChange(access_token, this.data.charge);
            locator.onShow(null);
            this.startAll();
          }
        })
        // wx.request({
        //   method: 'POST',
        //   url: 'https://guide-admin.aibee.cn/api/auth/login',
        //   data: JSON.stringify({
        //     js_code: res.code,
        //     app_id: this.data.app_id
        //   }),
        //   success: res => {
        //     if (res.data.error_no == 200) {
        //       const { store_id, ...json } = this.data.floor_data;
        //       this.setData({
        //         webviewSrc: `${this.data.h5_url || this.data.url}&access_token=${res.data.data.access_token}&qid=${this.data.qrcode_id}&user_id=${res.data.data.user_id}&env=${this.data.serve_env}`,
        //         initnumber: 1
        //       }, () => {
        //         console.log('res.data.data.access_token:  -------' + this.data.webviewSrc);
        //         if (this.data.open_sensor) {
        //           // 开启上报sensor
        //           locator.onInputChange(res.data.data.access_token);
        //           locator.onShow(null);
        //           this.startAll();
        //         }
        //       })
        //     }
        //   },
        //   fail: () => {
        //     wx.showToast({
        //       title: '获取accesstoken异常'
        //     })
        //   }
        // });
      }
    })
  },
  onShow(query) {
    if (this.data.initnumber != 0) {
      locator.startAll();
    }
  },
  onUpdateAccelerometer(res) {
    locator.onUpdateAccelerometer(res);
  },
  onUpdateGyroscope(res) {
    locator.onUpdateGyroscope(res);
  },
  onUpdateCompass(res) {
    locator.onUpdateCompass(res);
  },
  startAll() {
    locator.startAll();
  },
  stopAll() {
    locator.stopAll();
  },
}))
