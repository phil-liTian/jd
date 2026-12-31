import behavior from '../commonBehavior.js'
import { getUserAndMallCard2 } from '../../apis/common'
import { getZhuguangHomeConfig } from '../../apis/config'
import { getPageUrl } from '../../extraUtils/extraUtils.js'
const common = require('../../../utils/common.js')

Component({
  behaviors: [behavior],

  properties: {
    // 是否已登录
    isLogin: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    bgImage: '',
    userInfo: {},
    arrowIcon: 'https://i1.mallcoo.cn/sp_mall/8fa5b1fb-aee9-456b-9ff4-c794889d9bf7.png',
    userCenterUrl: '',
  },

  lifetimes: {
    attached () {
      // 读取后台配置:会员卡背景图
      this._loadBgImage()
      // 生成用户中心URL
      const urls = getPageUrl([
        { name: 'userCenter', pre: 'user', next: 'center' },
      ])
      this.setData({ userCenterUrl: urls.userCenterUrl })
    },
    show () {
      // 组件挂载时，如果已登录则获取用户信
      if (this.data.isLogin) {
        this.fetchUserInfo()
      }
    },
  },

  observers: {
    // 监听 isLogin 变化，登录后自动获取用户信息
    isLogin (val) {
      if (val) {
        this.fetchUserInfo()
      }
    },
  },

  methods: {
    /**
     * 读取配置中心 bgImage,失败/为空时保留默认背景
     */
    _loadBgImage () {
      getZhuguangHomeConfig().then(cfg => {
        const bg = cfg && cfg['bgImage']
        if (bg) {
          // 配置值形如 sp_mall/xxx.png|700|130，需剥离 |宽|高 后缀
          const src = bg.split('|')?.[0] || bg
          this.setData({ bgImage: common.formatImgUrl(src) })
        }
      }).catch(err => {
        console.warn('[memberCard] bgImage 配置读取失败,使用默认背景', err)
      })
    },

    // 获取用户信息
    fetchUserInfo () {
      getUserAndMallCard2().then(res => {
        if (res && res.d) {
          const data = res.d
          this.setData({
            userInfo: {
              avatar: data.Avatar || '',
              nickname: data.NickName || '',
              levelName: data.CardTitle,
            },
          })
        }
      }).catch(err => {
        console.log('getUserAndMallCard2 error:', err)
      })
    },

    // 点击卡片：未登录跳转登录页，已登录跳转a/user/mallId/info
    onCardTap () {
      if (this.data.isLogin) {
        // 已登录跳转a/user/mallId/info页面（使用goRoutePage推荐方式）
        common.goRoutePage(
          this.data.userCenterUrl,
          'navigateTo'
        )
      } else {
        // 未登录跳转登录页
        common.goAuthPage()
      }
    },
  },
})