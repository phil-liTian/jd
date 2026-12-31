
import { transToURLParam } from '../../utils/index';
import crypto from '../../utils/crypto';

const app = getApp()
if (!app.sensors) {
  var sensors = require('../../utils/sensorsdata.min.js')
  sensors.setPara({
    name: 'sensors',
    server_url: 'https://sensor-data.aibee.cn/sa?project=default',
    autoTrack: {
      appLaunch: true,
      appShow: true,
      appHide: true
    },
    source_channel: [],
    show_log: false,
    allow_amend_share_path: true
  })
  app.sensors = sensors
}

Page({
  onShareAppMessage() {
    console.log('onShareAppMessage---', this.appCount.shareTitle, this.appCount.sharePath)
    return {
      title: this.appCount.shareTitle,
      path: this.appCount.sharePath,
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
  bindMessage(e) {
    console.log(e)
  },
  data: {
    sdk_version: 'v4',
    debug: 'true',
    beacon: 'false',
    domainUrl: 'https://ar-activitys-version.aibee.cn',
    arEnv: 'version', // '' | 'version',
    homePage: '/pages/index/index' // 需要根据客户的首页来配置
  },
  // 线上环境 arEnv:'version' debug: ''
  getQrType(url) {
    const lastIndex = url.lastIndexOf('/')
    const type = url.slice(lastIndex + 1)
    const projectIdIndex = url.lastIndexOf('/', lastIndex - 1)
    const projectId = url.slice(projectIdIndex + 1, lastIndex)
    return { type, project_id: projectId }
  },

  getSearchQuery(query) {
    const kvs = query.split('&')
    return kvs.reduce((res, cur) => {
      const [k, v] = cur.split('=')
      res[k] = v
      return res
    }, {})
  },
  onLoad: async function (query) {
    wx.setKeepScreenOn({
      keepScreenOn: true
    })

    const appId = wx.getAccountInfoSync().miniProgram.appId
    const navQuery = transToURLParam(query)
    if (query.q) {
      const q = decodeURIComponent(query.q) // 获取到二维码原始链接内容
      const [ path, searchQuery ] = q.split('?')
      const { project_id: group} = this.getQrType(path)
      const { qid, qrSource = 'Screen' } = this.getSearchQuery(searchQuery)
     
      this.appCount = {
        qid,
        group,
        qrSource,
        appId,
        navQuery
      }
    } else if (query.scene) {
      this.appCount = {
        qid: decodeURIComponent(query.scene).split('=')[1],
        group: '',
        qrSource: 'Screen',
        appId,
        navQuery
      }
    } else if (query.qid) {
      this.appCount = {
        qid: query.qid,
        group: '',
        qrSource: 'Admin',
        appId,
        navQuery
      }
    }

    this.init()
  },

  setShareData() {
    let destName = ''
    if (this.appCount.qrSource === 'Screen') {
      destName = this.appCount.destInfo.dest_name
    } else if (this.appCount.qrSource === 'Admin') {
      destName = this.appCount.destInfo.destination_name
    }
    this.appCount.shareTitle = `AR导航去${destName}`
    this.appCount.sharePath = `svo-entry/pages/parse-qrcode/index${this.appCount.navQuery}`
    console.log('setShareData---', this.appCount.shareTitle, this.appCount.sharePath)
  },

  async init() {
    // sensors 初始化
    const token = crypto.getToken();
    app.sensors.setOpenid(token);
    app.sensors.init()
    if (this.appCount.qrSource === 'Screen') {
      const data = await this.decodeScreenQId(`qid=${this.appCount.qid}`)
      this.appCount.destInfo = data
      this.setShareData()
      this.startNavFromScreenQR(data)
    } else if (this.appCount.qrSource === 'Admin') {
      const data = await this.decodeAdminQId(`qid=${this.appCount.qid}`)
      this.appCount.destInfo = data
      this.setShareData()
      this.startNavFromAdminQR(data)
    }
  },

  login() {
    return new Promise((resolve, reject) => {
      wx.login({
        success(res) {
          const { code: js_code } = res
          const { app_id } = app
          wx.request({
            url: 'https://guide-admin.aibee.cn/api/auth/login',
            method: 'POST',
            data: JSON.stringify({
              js_code,
              app_id
            }),
            success: res => {
              if (res.data.error_no !== 200) {
                wx.showToast({
                  title: '获取accessToken异常',
                  icon: 'none'
                })
                return reject()
              }
              const {
                user_id: userId,
                access_token: accessToken,
                openid: openId,
                session_key: sessionKey
              } = res.data.data
              return resolve({
                userId,
                openId,
                accessToken,
                sessionKey
              })
            },
            fail: () => {
              wx.showToast({
                title: '获取accessToken异常',
                icon: 'none'
              })
              return reject()
            }
          })
        }
      })
    })
  },

  async decodeScreenQId(scene) {
    return new Promise((resolve, reject) => {
      wx.request({
        url: `https://vrapi.aibee.cn/locate/mini/qrcode?${scene}`,
        success: ({ data }) => {
          resolve(data.data)
        },
        fail: () => {
          wx.showToast({
            title: '获取导航信息异常',
            icon: 'none'
          })
          reject()
        }
      })
    })
  },

  async decodeAdminQId(scene) {
    return new Promise((resolve, reject) => {
      wx.request({
        url: `https://guide-admin.aibee.cn/ar-ui/open/getNavQRParams?${scene}`,
        success: ({ data }) => {
          resolve(data.data)
        },
        fail: () => {
          wx.showToast({
            title: '获取导航信息异常',
            icon: 'none'
          })
          reject()
        }
      })
    })
  },
  startNavFromScreenQR(payload) {
    const source = 'bigScreen'
    const { debug, beacon, domainUrl, homePage } = this.data
    const extra = payload.extra instanceof Object ? payload.extra : JSON.parse(payload.extra || '{}')
    const { sdk_version = 'v4', isH5 = 'true', place_id = '802' } = extra
    const { group, destination, dest_name, dest_floor, end_position_type } = payload
    const returnPage = encodeURIComponent(homePage)
    const pageUrl = `${domainUrl}/universal/#/ar_v4?place_id=${place_id}&group=${group}&beacon=${beacon}&sensor_source=${source}&isH5=${isH5}&navi_env=&sdk_version=${sdk_version}&image_channel=1&end_position=${destination}&end_name=${dest_name}&end_floor=${dest_floor}&h5_env=&return_page=${returnPage}&debug=${debug}&end_position_type=${end_position_type}`
    return wx.redirectTo({
      url: `/svo-entry/pages/subWebview/subWebview?url=${encodeURIComponent(pageUrl)}`,
    })
  },
  startNavFromAdminQR(payload) {
    const source = 'integratedMP'
    const { debug, beacon, domainUrl, homePage } = this.data
    const { place_id, destination_id, destination_name, floor, end_position_type } = payload
    const { group } = this.appCount;
    const returnPage = encodeURIComponent(homePage)
    const pageUrl = `${domainUrl}/universal/#/ar_v4?place_id=${place_id}&group=${group}&beacon=${beacon}&sensor_source=${source}&isH5=true&navi_env=&sdk_version=${sdk_version}&image_channel=1&end_position=${destination_id}&end_name=${destination_name}&end_floor=${floor}&h5_env=&return_page=${returnPage}&debug=${debug}&end_position_type=${end_position_type}`
    return wx.redirectTo({
      url: `/svo-entry/pages/subWebview/subWebview?url=${encodeURIComponent(pageUrl)}`,
    })
  }
})
