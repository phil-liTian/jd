import Storage from '@/libs/utils/util/storage'
import store from '../index'
import $common from '@/libs/utils/common.js'
import axios from '@/libs/utils/util/request.js'
import _baseConfig from '@/libs/utils/config/base'

/**
 * systemInfo 系统信息
 */
const state = {
  mid: 0,
  ext: {
    jifen: '积分',
    appId: '',
    currentVersion: '1.0.0',
  },
  skin: '',
  platform: process.env.VUE_APP_PLATFORM,
  systemInfo: {},
  homePageUrl: '',
  envConfig: {},
  cancelToken: [],
  snsType: '',
  bussinessSrc: {},
  payDataSource: '',
  userDataSource: 3,
  tuanDataSource: 10,
  unionpay: {},
  redirectPageUrl: {},
  hasConfirmAgreement: false,
}
const mutations = {
  init(state) {
    state.skin = Storage.getCookie('skin') || ''
    state.bussinessSrc = JSON.parse(Storage.getCookie('_bussinessSrc') || '{}')
    state.redirectPageUrl = JSON.parse(Storage.getStorage('_v_redirectPageUrl') || '{}')
  },
  /**
   *
   * @param {*} state
   * @param {*} mid
   * 切换商场，删除本地_token，redis中依然保留登录状态
   */
  setMid(state, mid) {
    if (mid) {
      state.mid = mid
      Storage.setCookie('_mid', mid)
    }
  },
  setExt(state, ext) {
    state.ext = { ...state.ext, ...ext }
  },
  setSkin(state, skin) {
    state.skin = skin
    Storage.setCookie('skin', skin)
  },
  setCancelToken(state, { index, cancelToken }) {
    if (index !== '') {
      if (index === -1) {
        cancelToken.forEach((item) => item.cancel())
        cancelToken = []
      } else {
        cancelToken[index].cancel()
        cancelToken.splice(index, 1)
      }
    }
    state.cancelToken = cancelToken
  },
  getSystemInfo(state, info) {
    state.systemInfo = info
  },
  setHomePageUrl(state, url) {
    state.homePageUrl = url
  },
  setEnvConfig(state) {
    const enumIsvAppId = { develop: '2021002170686218', production: '2021002170698014' }
    const enumComponentAppid = { develop: 'wxea54e8395637e7f2', production: 'wxa31ead93994d2e1c' }
    const { domain, env, img_domain } = _baseConfig.getEnvConfig()
    const { payDataSource } = _baseConfig.getSourceConfig()

    // 设置环境变量
    state.envConfig = {
      img: img_domain,
      domain,
      env,
      baseURL: state.platform === 'h5' ? '/' : domain,
      isvAppId: enumIsvAppId[env], // 第三方应用appid
      componentAppid: enumComponentAppid[env], // 微信公众号授权第三方平台id
    }

    // 设置支付渠道
    state.payDataSource = payDataSource
  },
  setBussinessSrc(state, data) {
    Storage.setCookie('_bussinessSrc', JSON.stringify(data))
    state.bussinessSrc = {
      ...data,
    }
  },
  // 游戏H5业务来源
  setRegBussinessSrc(state, url) {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', url)
    let flag = false
    // 被跳过的业务页
    const item_route = $common.find_reg_path(url) || {}
    let id = item_route?.meta?.bussinessSrc
    let id_key = item_route?.meta?.bussinessSrcKey || 'id'
    if (id) {
      flag = true
    }
    // 游戏
    if (url.indexOf('/lipstickmachine') > -1 || url.indexOf('/a/game') > -1) {
      if (url.indexOf('dan') > -1) {
        //砸金蛋
        id = 102
      } else if (url.indexOf('eggTwisting') > -1) {
        //扭蛋机
        id = 103
      } else if (url.indexOf('wheel') > -1) {
        //大转盘
        id = 104
      } else if (url.indexOf('blindboxdetial') > -1) {
        //盲合
        id = 105
      } else if (url.indexOf('shake') > -1) {
        //摇一摇
        id = 106
      } else if (url.indexOf('scratch') > -1) {
        //刮刮乐
        id = 107
      } else if (url.indexOf('slotmachine') > -1) {
        //滚滚乐
        id = 108
      } else if (url.indexOf('task') > -1) {
        //任务抽奖
        id = 109
      } else if (url.indexOf('command') > -1) {
        //口令抽奖
        id = 110
      } else if (url.indexOf('guessing') > -1) {
        //竞猜抽奖
        id = 111
      } else if (url.indexOf('sample') > -1 || url.indexOf('pyj') > -1) {
        id = 112
        id_key = 'machineChannelId'
      } else {
        //口红机
        id = 100
        id_key = 'ID'
      }
      flag = true
    }
    const refid = $common.getQueryString(url, id_key)
    const opsId = $common.getQueryString(url, '_ops_id')
    if (flag) {
      store.commit('base/setBussinessSrc', { BusinessSourceID: opsId || id, BusinessSourceData: refid })
    }
  },
  // 云闪付ID-初始化
  setUnionpayId(state, data) {
    state.unionpay.miniAppid = data.MiniAppID
    state.ext.appId = data.AppID
  },
  // 根据平台设置snsType, datasource开卡来源，埋点相关参数
  setSnsDs(state) {
    state.csrc = 3 // 事件来源 / 当前系统所处容器环境（默认H5）
    state.src = 3 // 数据来源 / 当前系统运行环境（默认H5）
    state.psrc = 3 // 上个数据来源 / 上个系统运行环境（暂时不用考虑，写死和src一样的值）
    const pf = store.getters.platform
    if (pf === 'mp-alipay') {
      state.snsType = 6
      state.userDataSource = 21
      state.csrc = 21
      state.src = 21
      state.psrc = 21
    }
    if (pf === 'mp-weixin') {
      state.snsType = 3
      state.userDataSource = 11
      state.csrc = 11
      state.src = 11
      state.psrc = 11
    }
    if (store.getters.isInsideWallet) {
      state.snsType = 11
      state.userDataSource = 22
      state.csrc = 22
      state.src = 22
      state.psrc = 22
    }
    if (store.getters.isInsideWechat) {
      // 微信公众号H5
      state.snsType = 3
      state.userDataSource = 5
      state.csrc = 5
      state.src = 5
      state.psrc = 5
    }
    if (store.getters.isInsideAlipay) {
      // 支付宝口碑H5
      state.csrc = 7
      state.src = 7
      state.psrc = 7
    }
    if (store.getters.isWxMPH5) {
      // 微信小程序H5
      state.csrc = 11
      state.src = 3
      state.psrc = 3
    }
    if (store.getters.isAliMPH5) {
      // 支付宝小程序H5
      state.csrc = 21
      state.src = 3
      state.psrc = 3
    }
    if (store.getters.isInsideMcApp_Android) {
      // 猫酷APP android H5
      state.csrc = 1
      state.src = 3
      state.psrc = 3
    }
    if (store.getters.isInsideMcApp_IOS) {
      // 猫酷APP IOS H5
      state.csrc = 2
      state.src = 3
      state.psrc = 3
    }
  },
  // 设置跳转老版H5的业务板块
  setRedirectPageUrl(state, redirectPageUrl) {
    state.redirectPageUrl = redirectPageUrl
    Storage.setStorage('_v_redirectPageUrl', JSON.stringify(redirectPageUrl), 10 / 60 / 60 / 24)
  },
  // 标记全局用户协议弹窗是否确认过，如果确认过不再请求
  setHasConfirmAgreement(state, hasConfirmAgreement) {
    state.hasConfirmAgreement = hasConfirmAgreement
  },
}

const actions = {
  setSkin({ commit, state }) {
    return new Promise(async (resolve) => {
      const res = await axios({
        url: '/a/liteapp/api/lapp/GetPageThemeJson',
        data: {
          MallID: state.mid,
        },
      })
      if (res.m === 1 && res.d) {
        let result = '' // result = '--aaa: #ff0000;'
        const data = JSON.parse(res.d)
        delete data.ID
        delete data.MallId
        Object.keys(data).forEach((key) => {
          if (/.*(Image|Position|Repeat)$/.test(key)) {
            if (/.*Image$/.test(key) && data[key]) {
              const prefix = key.substring(0, key.indexOf('Image'))
              result += `--${key}: url(${data[key]}) ${data[`${prefix}Repeat`]} ${data[`${prefix}Position`]};`
            }
          } else {
            result += `--${key}: ${data[key]};`
          }
        })
        commit('setSkin', result)
      }
      resolve(res)
    })
  },
  setRedirectPageUrl({ commit, state }) {
    return new Promise(async (resolve) => {
      if (Object.keys(state.redirectPageUrl).length) {
        resolve()
        return
      }
      const res = await axios({
        url: '/api/home/PageSetting/GetDefaultConfig',
        data: {
          APPID: '',
        },
      })
      if (res.m === 1 && res.d) {
        const redirectPageUrl = res.d
        commit('setRedirectPageUrl', redirectPageUrl)
      }
      resolve()
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
