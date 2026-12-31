import { resolveURLQuery, transToURLParam } from '../../utils/index'
import crypto from '../../utils/crypto.js';
import { Locator } from './utils/locator/locator'
Page({
  data: {
    pageUrl: '',
    beaconData:'',
    token:'',
    charge: true,
    collectSensors: ['ibeacon'],
    useHttps: false,
    stageUrl: 'https://ar-activities.aibee.cn',
    prodUrl: 'https://ar-activitys-version.aibee.cn',
    arEnv: 'version' // '' | 'version'
  },
  // 线上 arEnv: 'version'
  onUnload() {
    if (this.data.locator) {
      this.data.locator.stop();
    }
  },
  onLoad (options) {
    const { stageUrl, prodUrl, arEnv } = this.data;
    let url = ''
    const domainUrl = arEnv === 'version' ? prodUrl : stageUrl
    wx.setKeepScreenOn({
      keepScreenOn: true
    });
    if(options.url) {
      url = decodeURIComponent(options.url);
      const { beacon, group } = resolveURLQuery(url);
      options.beacon = beacon;
      options.group = group;
    } else if(options.q){
      url =  `${domainUrl}/#/ar?`+decodeURIComponent(options.q).split('?')[1];
    }else{
      const param = [];
      for(let key in options){
        param.push(key +'='+ options[key])
      }
      url =  `${domainUrl}/#/ar?`+param.join("&");
    }
    const { end_name } = resolveURLQuery(url);
    const navQuery = transToURLParam(options)
    this.shareOptions = {
      navQuery,
      destName: end_name
    }
    this.setShareData();
    const sys = wx.getSystemInfoSync();
    if(options.beacon && options.group){
      const token = crypto.getToken();
      console.error('token----', token)
      this.setData({token:token})
      this.startBeacon(options.group, token)
      if((sys.bluetoothEnabled && sys.locationEnabled)) {
        this.setData({
          pageUrl: `${url}&socketToken=${token}`
        });
      } else {
        this.setData({
          pageUrl: url
        });
      }
    } else {
      this.setData({
        pageUrl: url
      });
    }
  },
  startBeacon(group, token) {
    wx.request({
      url: `https://vrnav.aibee.cn/locate/mini/list?group=${group}&env=`,
      method: 'GET',
      success: (res) => {
        const { sensors_socket } = res.data.data[0];
        this.data.locator = new Locator()
        const { platform } = wx.getSystemInfoSync()
        const socketUrl = `${sensors_socket}?type=11&group=${group.toLocaleUpperCase()}&access_token=${token}`;
        console.log(socketUrl);
        // 开启上报sensor
        const uuids = ['FDA50693-A4E2-4FB1-AFCF-C6EB07647825', 'AB8190D5-D11E-4941-ACC4-42F30510B408','fda50693-a4e2-4fb1-afcf-c6eb07647825','ab8190d5-d11e-4941-acc4-42f30510b408']
        const { charge, collectSensors, useHttps } = this.data;
        this.data.locator.start({
          platform,
          socketUrl,
          isChargeVersion: charge,
          collectSensors: collectSensors,
          uploadInterval: 1000,
          uuids,
          useHttps
        });
      },
      fail: (res) => {
        console.log('失败', res);
        wx.showToast({
          title: '网络异常，请检查网络设置',
          icon: 'none'
        })
      },
    })
  },
  setShareData() {
    this.shareOptions.title = `AR导航去${this.shareOptions.destName || '目的地'}`
    this.shareOptions.path = `svo-entry/pages/subWebview/subWebview${this.shareOptions.navQuery}`
    console.log('setShareData---', this.shareOptions.title, this.shareOptions.path)
  },
  onShareAppMessage() {
    console.log('onShareAppMessage---', this.shareOptions.title, this.shareOptions.path)
    return {
      title: this.shareOptions.title,
      path: this.shareOptions.path,
      success: function (res) {
        wx.showToast({
          title: '分享成功'
        })
      },
      fail: function (res) {
        wx.showToast({
          title: '分享失败'
        })
      }
    }
  },
  onReady() {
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
  detached(){
  }
});
