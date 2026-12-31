//index.js
import jumpUtil from '../../utils/jump';
//获取应用实例
import config from '../../utils/config'
import {
  init,
  addDistinctIdToUrl
} from '../../utils/sensors/sensors'
import { Locator } from '../../utils/locator/locator'
import { getCellphoneMarketName } from '../../utils/locator/device'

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
    collectSensors: ['ibeacon', 'deviceMotion', 'gps', 'accelerometer', 'compass'],
    useHttps: false, // sensor是否使用https协议上报
  },
  onUnload() {
    if (this.data.locator) {
      this.data.locator.stop();
    }
    // 组件销毁的时候调用一下离开房间的接口
    if (this.data.room_id) {
      wx.request({
        url: `${config.request_domain}/proxy`,
        header: {
          proxy: `${config.vrnav_domain}/${this.data.nav_base_url}/locate/room?access_token=${this.data.access_token}&room_id=${this.data.room_id}&action=leave`,
        },
        method: "POST"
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
  onLoad(query) {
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
      member_id = '', // 第三方用户标识 唯一
      third_id = '', // 第三方ID
      project_id = config.project_id, // 项目ID
      type = '0', // 1 正寻 -1 反寻
      floor = '', // 目的地楼层
      access_token = Date.now() + Math.floor(Math.random() * 100),
      room_id,
      qid,
      source = '0', // source 为1表示qid来自万物扫码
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
    this.data.car_num = car_num;
    console.log(999, query);
    // 导航
    qid = qid || this.getQueryParam(decodeURIComponent(scene), 'qid') || ''
    jumpUtil.getJumpInfo({
      project_id: project_id,
      qid,
      source
    })
      .then(({id: $id, ...ele}) => {
        if (ele.guide.version === "v2") {
          const str = Object.keys(query).map(key => `${key}=${query[key]}`).join("&")
          return wx.redirectTo({
            url: `/aibee-vr/pages/map-v2/index?${str}`,
          })
        }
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

        // 拼接h5地址
        const h5Url = addDistinctIdToUrl(this.getH5Url({
          ...ele, 
          type,
          access_token,
          source,
        }), false)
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
            webviewSrc: `${h5Url}&dest_floor=${floor}&third_id=${third_id}&end_position=${end_position}&end_name=${end_name}&id=${id}`,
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
    const { options } = pages.slice(-1)[0];
    const { 
      shared = 0, leader = 0, room_id = '', token = '', start_position = '', car_num = '', member_id = '', box_id = '', facility = '', place_id: placeId,
      ...otherArgs
    } = options;

    // 这些参数不在这里添加
    const not_pass_key = ["third_id", "end_position", "end_name", "id", "project_id", "type", "floor", "access_token", "qid", "source", "group"]

    const sensor_source = guide && guide.sensor_source || this.data.guide.sensor_source
    // 是否是小程序的第一个页面,是第一个页面的话，退出导航的时候要返回到小程序的首页
    const is_mini_first_page = pages.length > 1 ? 0 : 1;

    const otherArgsStr = Object.keys(otherArgs)
      .filter(key => otherArgs[key] !== null && otherArgs[key] !== undefined && !not_pass_key.includes(key))
      .reduce((arr, cur) => (arr.push(`${cur}=${otherArgs[cur]}`), arr),[])
      .join("&")

    return `${h5_url}?${otherArgsStr}${otherArgsStr ? "&" : ""}place_id=${place_id}&start_position=${start_position}&group=${group}&group_id=${group_id}&car_num=${car_num}&from=${type}&nav_base_url=${nav_base_url}&member_id=${member_id}&box_id=${box_id}&token=${token}&access_token=${access_token}&user_id=${access_token}&env=${serve_env}&sensor_source=${sensor_source}&shared=${shared}&leader=${leader}&room_id=${room_id}&qid_source=${source}&facility=${facility}&is_mini_first_page=${is_mini_first_page}`
  },
  getMallData() {
    init({
      product: 'GUIDE',
      platform_type: 'mobile-guide-wechat',
      env: 'production',
      MOBILE_GUIDE_WECHAT__place_id: this.data.place_id
    });
    const { group, serve_env } = this.data;
    wx.request({
      method: 'GET',
      url: `${config.request_domain}/proxy`,
      header: {
        proxy: `${config.vrnav_domain}/locate/mini/list?group=${group}&env=${serve_env}&type=vr`
      },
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
    const { uuid, sensors_socket, type } = query;
    // 获取access-token
    const access_token = this.data.access_token;
    if (this.data.open_sensor) {
      this.data.locator = new Locator()
      const { platform, model } = wx.getSystemInfoSync()
      const socketUrl = `${sensors_socket}?type=${type}&group=${this.data.group.toLocaleUpperCase()}&access_token=${access_token}&platform=${platform}&device=${getCellphoneMarketName(model)}&car_plate=${this.data.car_num}`;
      // 开启上报sensor
      this.data.platform = platform;
      this.data.socketUrl = socketUrl;
      const uuids = this.data.uuids = typeof uuid === 'string' ? [uuid] : uuid
      const { charge, collectSensors, useHttps } = this.data;
      this.data.locator.start({ 
        platform,
        socketUrl,
        isChargeVersion: charge,
        collectSensors: collectSensors,
        uploadInterval: this.data.type === '1' ? 500 : 1000, // 正寻1s两帧，其他模式1s1帧
        uuids,
        useHttps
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
  }
})
