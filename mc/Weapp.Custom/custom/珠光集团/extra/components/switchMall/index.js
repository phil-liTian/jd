import behavior from '../commonBehavior.js'
import { getZhuguangHomeConfig } from '../../apis/config'

Component({
  behaviors: [behavior],
  
  properties: {
  },

  data: {
    currentMallId:  getApp().globalData.mallId,
    showMallList: false,
    statusBarHeight: 0,
    navBarHeight: 0,
    // 商场列表(与 mc-navbar 统一使用 mallInfoList)
    mallInfoList: [],
    mallTotal: 0,
    currentMallName: '',
    mallLogo: '',
  },
  ready () {
    const { statusBarHeight, mallId, mallName } = getApp().globalData
    const { top, height } = wx.getMenuButtonBoundingClientRect()
    const navBarHeight = height + (top - statusBarHeight) * 2
    this.setData({
      statusBarHeight,
      navBarHeight,
      currentMallId: String(mallId || ''),
      currentMallName: mallName || '',
    })
    this._getMallLogo()
    this._getMallInfoList()
  },
  methods: {
    /** 从配置中心获取 mallLogo */
    _getMallLogo () {
      getZhuguangHomeConfig().then(cfg => {
      
        const logoList = cfg.logoList || []
        // 匹配当前商场的 logo
        const currentMallId = this.data.currentMallId
        const currentLogo = logoList.find(item => String(item.mallId) === String(currentMallId))
       
        
        if (currentLogo && currentLogo.logo) {
          this.setData({ mallLogo: currentLogo.logo })
        }
        console.log('%c ===>', 'font-size:20px;color:#5c5c;',this.data.mallLogo )
   
      }).catch(err => {
        console.warn('[switchMall] mallLogo 配置读取失败,使用默认 logo', err)
      })
    },

    /** 获取商场列表,并合并配置中心 logoList */
    _getMallInfoList () {
      const globalData = getApp().globalData
      const rawList = (globalData.mallInfoList && globalData.mallInfoList.length > 0)
        ? globalData.mallInfoList
        : []
      // 先把基础列表渲染出来,再异步合并 logo,避免空列表
      const mallTotal = rawList.reduce((total, group) => total + (group.Mall ? group.Mall.length : 0), 0)
      this.setData({ mallInfoList: rawList, mallTotal })
      if (rawList.length === 0) return

      getZhuguangHomeConfig().then(cfg => {
        const cfgList = (cfg && cfg['logoList']) || []
        if (!Array.isArray(cfgList) || cfgList.length === 0) return

        // 构建 mallId -> logo 映射(mallId 转字符串后比对)
        const logoMap = {}
        cfgList.forEach(it => {
          if (it && it.mallId && it.logo) {
            logoMap[String(it.mallId)] = it.logo
          }
        })
        if (Object.keys(logoMap).length === 0) return

        // 按"城市分组 → Mall 数组"结构合并 logo 到 Image 字段
        const merged = rawList.map(group => {
          const mallArr = (group && group.Mall) || []
          const newMall = mallArr.map(mall => {
            const customLogo = logoMap[String(mall.MallId)]
            return customLogo
              ? Object.assign({}, mall, { Image: customLogo })
              : mall
          })
          return Object.assign({}, group, { Mall: newMall })
        })
        const mallTotal = merged.reduce((total, group) => total + (group.Mall ? group.Mall.length : 0), 0)
        this.setData({ mallInfoList: merged, mallTotal })
      }).catch(err => {
        console.warn('[switchMall] logoList 配置读取失败,保留默认 logo', err)
      })
    },

    // 点击切换商场
    onSwitchTap () {
      if (this.data.mallTotal > 0) {
        this.setData({
          showMallList: !this.data.showMallList,
        })
      }
      this.triggerEvent('switch')
    },

    // 选择商场
    onMallSelect (e) {
      var mall = e.currentTarget.dataset.mall
      var mallId = mall.MallId
      var common = require('../../../utils/common.js')
      this.setData({
        showMallList: false,
        currentMallName: mall.MallName,
        currentMallId: String(mallId),
      })
      // 设置当前商场
      getApp().setMallId(mallId)
      common.setCookie('selectMallId', mallId)
      // 执行切换商场
      common.switchMall(() => {
        common.goHomePage('reLaunch')
      })
      
      this.triggerEvent('change', { mall: mall })
    },

    // 关闭弹窗
    onClosePopup () {
      this.setData({
        showMallList: false,
      })
    },
  },
})