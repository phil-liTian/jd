import { getGreenEnergyConfig, getUserEnergyInfo, getGreenEnergyThemeConfig,getEnergyTreeConfig } from '../apis/index'
import { getUserAndMallCard } from '../../../extra/apis/common'
import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
import themeConfig from './themeConfig'
import { goBack } from '../../../extra/extraUtils/extraUtils'
import common from '../../../utils/common'
const getBaseVar = (colors) => {
  return Object.keys(colors).reduce((res, n) => `${res}--${n}:${colors[n]};`, '')
}
export default Behavior({
  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      return {
        treeTypes: ['', '种子', '树苗', '大树'],
        level: 1,
        themeConfig: {
          colors: {
            brandGrey2: '',
          },
        },
        userInfo: {
          totalDay: 0,
        },

        navigationBarHeight: statusBarHeight + 44,
      }
    }()),
  },
  methods: {
    getEnergyTreeConfig () {
      return getEnergyTreeConfig().then(res => { 
        this.setData({
          treeSaplingModelList: res.data.treeSaplingModelList || [],
        })
      })
    },
    goBack () {
      goBack()
    },
    checkBlackList () {
      getUserAndMallCard().catch(() => {
        this.setData({
          showBlackListTip: true,
        })
      })
    },
    getTemplateConfig () {
      getDataByTemplate2('greenEnergyConfig', 'config', ['pointUrl', 'isOpenDonation']).then(res => {
        this.setData({
          greenEnergyConfig: res.list[0],
        })
      }).catch(console.log)
    },
    setLevel () {
      return Promise.all([this.getConfig(), this.getUserEnergyInfo(true)]).then(() => {
        const { saplingEnergy, treeEnergy, userInfo: { totalEnergyValue } } = this.data
        if (totalEnergyValue >= saplingEnergy && totalEnergyValue < treeEnergy) {
          this.setData({
            level: 2,
          })
        }
        if (totalEnergyValue >= treeEnergy) {
          this.setData({
            level: 3,
          })
        }
      })
    },

    async setCurrentLevel () {
      if (!common.isLogin()) {
        return
      }
      await Promise.all([this.getEnergyTreeConfig(), this.getUserEnergyInfo()])
      let { userInfo: { totalEnergyValue }, treeSaplingModelList } = this.data
      let currentLevel = treeSaplingModelList.length - 1
      let currentStep = 2
      let nextLevelEnergy = 0
      let currentLevelEnergy = 0
      const stepNameList = ['树苗', '幼树', '大树']
      for (let i = 0; i < treeSaplingModelList.length; i++) {
        const tree = treeSaplingModelList[i]
        const prevTree = i > 0 ? treeSaplingModelList[i - 1] : null

        if (totalEnergyValue < tree.saplingEnergy) {
          currentLevel = Math.max(0, i - 1)
          currentStep = i === 0 ? 0 : 2
          nextLevelEnergy = tree.saplingEnergy
          currentLevelEnergy = prevTree ? prevTree.treeEnergy : 0
          break
        } else if (totalEnergyValue < tree.youngTreeEnergy) {
          currentLevel = i
          currentStep = 0
          nextLevelEnergy = tree.youngTreeEnergy
          currentLevelEnergy = tree.saplingEnergy
          break
        } else if (totalEnergyValue < tree.treeEnergy) {
          currentLevel = i
          currentStep = 1
          nextLevelEnergy = tree.treeEnergy
          currentLevelEnergy = tree.youngTreeEnergy
          break
        }
      }
      const progress = nextLevelEnergy ? (totalEnergyValue - currentLevelEnergy) / (nextLevelEnergy - currentLevelEnergy) : 1
      const currentTreeConfig = treeSaplingModelList[currentLevel]
      const stepList = stepNameList.map((n,i) => ({
        name: n,
        icon: i === 0 ? currentTreeConfig.saplingImage : i === 1 ? currentTreeConfig.youngTreeImage : currentTreeConfig.treeImage,
        value: i === 0 ? currentTreeConfig.saplingEnergy : i === 1 ? currentTreeConfig.youngTreeEnergy : currentTreeConfig.treeEnergy,
      }))
      const { name: currentStepName, icon: currentTreeIcon } = stepList[currentStep] || {}
      this.setData({
        needEnergy: nextLevelEnergy - totalEnergyValue,
        currentLevelConfig: {
          currentLevel,
          currentLevelEnergy,
          currentStepName,
          currentTreeIcon,
        },
        progress,
        currentStep,
        level: currentStep + 1,
        stepList,
        currentStepName,
        currentTreeIcon,
        currentLevel,
        currentLevelEnergy,
        currentTreeConfig,
        nextLevelTreeConfig: treeSaplingModelList[currentLevel + 1],
        isMax: currentLevel === treeSaplingModelList.length - 1,
        isMaxMax: currentLevel === treeSaplingModelList.length - 1 && currentStep === 2,
      })
    },
    getUserEnergyInfo (noCache, createNew = true) {
      return getUserEnergyInfo({
        createNew: createNew,
      }, { noShowLoading: true, noCache}).then(res => {
        if (res.bizCode !== 1) {
          return
        }
        this.setData({
          userInfo: res.data,
        })
      })
    },
    async getThemeConfig (type, isPage, key) {
      const res = await getGreenEnergyThemeConfig()
      if (res.bizCode !== 1) {
        return
      }
      const energySkinType =  type || res.data.energySkinType || 1
      const config = themeConfig[`config${energySkinType}`]

      if (key || (this?.is?.includes('components') && !isPage)) {
        this.setData({
          [key || 'baseVar']: getBaseVar(config.colors),
        })
      }else {
        try {
          wx.setPageStyle({
            style: {
              cssText: getBaseVar(config.colors),
            },
            success: (e) => {
              console.log(e)
            },
            fail: (e) => {
              this.setData({
                baseVar: getBaseVar(config.colors),
              })
              console.log(e)
            },
          })
        } catch (e) { 
          this.setData({
            baseVar: getBaseVar(config.colors),
          })
        }
      }
      if (!key) { 
        this.data.themeConfig = config
        this.setData({
          themeConfig: config,
          isGetConfig: true,
          energySkinType,
        })
      }
      return res.data
    },
    async getConfig () {
      const res = await getGreenEnergyConfig()
      if (res.bizCode !== 1) {
        return
      }
      const { treeEnergy, saplingEnergy, ...otherConfig } = res.data
      this.setData({
        treeEnergy,
        saplingEnergy,
        otherConfig: otherConfig,
      })
      return res.data
    },
    closePopup (e) {
      const { currentTarget: { dataset: { name ,after} } } = e
      this.setData({
        [name]: false,
      })
      this[after]?.(e)
    },
    showPopup (e) {
      const { currentTarget: { dataset: { name, before } } } = e
      const handler = this[before]
      if (handler) {
        const res = handler(e)
        if (res?.then) {
          res.then((canShow) => {
            if (!canShow) {
              return
            }
            this.setData({
              [name]: true,
            })
          })
        } else {
          this.setData({
            [name]: true,
          })
        }
      }else{
        this.setData({
          [name]: true,
        })
      }
    },
  },
})
