//index.js
import jumpUtil from '../../utils/jump';
//获取应用实例
import config from '../../utils/config'
import {
  init,
  addDistinctIdToUrl
} from '../../utils/sensors/sensors'
import {
  Locator
} from '../../utils/locator/locator-v2'

// TODO 鉴权 神策埋点

Page({
  // 分享页面
  onShareAppMessage() {
    return {
      title: config.shareTitle || 'Ai室内导航',
      path: config.sharePath || '/aibee-vr/pages/guide/subview?project_id=' + config.project_id,
      imageUrl: config.shareImageUrl,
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
    webviewSrc: '',
    guide: {
      sensor_source: 'integratedMP'
    },
    member_id: '',
    charge: true,
    open_sensor: 1, // 是否上报sensor，默认上报
    serve_env: '',
    access_token: '',
    id: '',
    floor_data: null,
    nav_base_url: '',
    room_id: '',
    car_num: "",
    collectSensors: ['ibeacon'],
    useHttps: false, // sensor是否使用https协议上报

    openAuthor: false,
    jumpAuthor: false,
  },
  onUnload() {
    if (this.data.locator) {
      this.data.locator.stop();
    }
    // 组件销毁的时候调用一下离开房间的接口
    if (this.data.room_id) {
      wx.request({
        url: `${this.data.navDomain}/aether-walker/indoor-conf/room/leave`,
        method: 'POST',
        data: {
          place_id: config.place_id,
          user_token: this.data.access_token,
        }
      })
    }
    this.data.access_token = null;
  },
  getQueryParam(scene, key) {
    const reg = new RegExp('(^|&)' + key + '=([^&]*)(&|$)', 'i');
    const r = scene.match(reg);
    if (r != null) {
      return decodeURI(r[2]);
    }
    return '';
  },
  async onLoad(query) {
    console.log(this.data)
    let scene = query.scene;
    // 保持屏幕常量
    wx.setKeepScreenOn({
      keepScreenOn: true
    });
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
      id = '', // 店铺名称
      car_poi = '',
      car_num = '',
      car_plate = '',
      member_id = '', // 第三方用户标识 唯一
      third_id = '', // 第三方ID
      project_id = config.project_id, // 项目ID
      type = '0', // 1 正寻 -1 反寻
      floor = '', // 目的地楼层
      access_token = Date.now() + Math.floor(Math.random() * 100),
      room_id,
      qid,
      source = '0', // source 为1表示qid来自万物扫码
      sensorFrequency = 2, // sensor 频率
    } = query;
    if (query.project_id) {
      config.project_id = query.project_id;
    }
    if (scene && (scene.type !== undefined)) {
      type = scene.type;
    };
    end_position = end_position || car_poi;
    this.data.type = type;
    this.data.access_token = access_token;
    this.data.room_id = room_id;
    this.data.member_id = member_id;
    this.data.car_num = car_num || car_plate;
    this.data.sensorFrequency = sensorFrequency;
    console.log(999, query);
    if (+query.is_simulation_model === 1) {
      this.setData({
        jumpAuthor: true
      })
    }
    // 导航
    qid = qid || this.getQueryParam(decodeURIComponent(scene), 'qid') || '';
    jumpUtil.getJumpInfo({
      project_id: project_id,
      qid,
      source
    })
      .then(({
        id: $id,
        ...ele
      }) => {
        // 调用 mini/list 上报传感器数据
        this.setData({
          serve_env: ele.serve_env,
          nav_base_url: ele.nav_base_url,
          group: ele.group,
          place_id: ele.place_id,
          useHttps: !!(ele.guide && ele.guide.useHttps)
        }, () => {
          this.getMallData();
        })
        let h5Url = this.getH5Url({
          ...ele,
          type,
          access_token,
          source,
        })
        // 拼接h5地址
        h5Url = addDistinctIdToUrl(h5Url, h5Url.indexOf("#") !== -1)
        if (qid) { 
          // 扫码进入
          this.setData({
            ...ele,
            webviewSrc: `${h5Url}&qid=${qid}`,
          }, () => {
            console.log('res.data.data.access_token:  -------' + this.data.webviewSrc);
          })
        } else {
          this.setData({
            ...ele,
            webviewSrc: `${h5Url}&end_floor=${floor}&dest_floor=${floor}&third_id=${third_id}&end_position=${end_position}&end_name=${end_name}&id=${id}`,
          }, () => {
            console.log('res.data.data.access_token:  -------' + this.data.webviewSrc);
          })
        }
      })
  },
  getH5Url({
    h5_url,
    place_id,
    group,
    group_id,
    nav_base_url,
    serve_env,
    guide,
    source,

    type,
    access_token,
  }) {
    const pages = getCurrentPages()
    const {
      options
    } = pages.slice(-1)[0];
    const {
      shared = 0, leader = 0, room_id = '', token = '', start_position = '', car_num = '', member_id = '', box_id = '', facility = '', place_id: placeId,
      ...otherArgs
    } = options;

    // 这些参数不在这里添加
    const not_pass_key = ["third_id", "end_position", "end_name", "id", "project_id", "type", "floor", "access_token", "qid", "source", "group"]

    const sensor_source = guide && guide.sensor_source || this.data.guide.sensor_source;
    const ar_h5 = guide && guide.ar_h5 || config.ar_h5;
    const base_url = type === 'ar' ? `${ar_h5}&` : `${h5_url}?`
    // 是否是小程序的第一个页面,是第一个页面的话，退出导航的时候要返回到小程序的首页
    const is_mini_first_page = pages.length > 1 ? 0 : 1;

    const otherArgsStr = Object.keys(otherArgs)
      .filter(key => otherArgs[key] !== null && otherArgs[key] !== undefined && !not_pass_key.includes(key))
      .reduce((arr, cur) => (arr.push(`${cur}=${otherArgs[cur]}`), arr), [])
      .join("&")
    // const version = wx.getAccountInfoSync();
    // const isDebug = version.miniProgram.envVersion !== 'release' ? '0' : ''

    return `${base_url}${otherArgsStr}${otherArgsStr ? "&" : ""}place_id=${place_id}&start_position=${start_position}&group=${group}&group_id=${group_id}&car_num=${car_num}&from=${type}&nav_base_url=${nav_base_url}&member_id=${member_id}&box_id=${box_id}&token=${token}&access_token=${access_token}&user_id=${access_token}&env=${serve_env}&sensor_source=${sensor_source}&shared=${shared}&leader=${leader}&room_id=${room_id}&qid_source=${source}&facility=${facility}&is_mini_first_page=${is_mini_first_page}${type === 'ar' ? '&socketToken=' + access_token : ''}`
  },
  getMallData() {
    init({
      product: 'GUIDE',
      platform_type: 'mobile-guide-wechat',
      env: 'production',
      MOBILE_GUIDE_WECHAT__place_id: this.data.place_id
    });
    const {
      serve_env,
      access_token,
      place_id,
      charge,
      collectSensors,
      useHttps,
      car_num,
      sensorFrequency,
      type
    } = this.data;
    const wssDomain = serve_env === "" ? config.nav_prod_domain : config.nav_test_domain;
    this.data.navDomain = (serve_env === "" ? config.nav_prod_domain : config.nav_test_domain).replace("wss://", "https://");
    const wssUrl = `${wssDomain}/aether-walker/indoor/sensor?token=${access_token}&place_id=${place_id}&record_sensor=1&car_plate=${+type === 1 ? car_num : ''}`
    if (this.data.open_sensor) {
      this.data.locator = new Locator()
      const {
        platform
      } = wx.getDeviceInfo()
      this.data.locator.start({
        platform,
        socketUrl: wssUrl,
        isChargeVersion: charge,
        collectSensors: collectSensors,
        uploadInterval: this.data.type === '1' ? 1000 / sensorFrequency : 1000, // 正寻1s两帧，其他模式1s1帧
        useHttps,
        place_id: config.place_id,
        token: access_token
      });
    }
  },
  onShow() {
    if (this.data.locator) {
      this.data.locator.continue()
    }
  },
  onHide() {
    if (this.data.locator) {
      this.data.locator.pause()
    }
  },
  handleOpenAuthor() {
    this.setData({
      openAuthor: true
    })
  },
  handleJumpAuthor() {
    if (this.data.webviewSrc) {
      this.setData({
        webviewSrc: this.data.webviewSrc + "&is_simulation_model=1"
      })
    }
    this.setData({
      jumpAuthor: true
    })
  }
})