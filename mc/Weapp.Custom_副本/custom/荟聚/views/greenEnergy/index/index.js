import master from '../../../utils/app/master'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'
import styleBehavior from '../behavirs/style'
import { render } from '../utils/drawProcessCircle'
import { taskCategory } from '../utils/options'
import getShareData from '../utils/getShareData'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getTaskList, getConsumptionTaskList, getAvailableEnergy, receiveEnergyV2, completeTask,getOfficeMember } from '../apis/index'
import { queryUserAuthStatus} from '../../../extra/apis/businesscircle'
import { isDoubleMember } from '../../../extra/apis/user/index'

Page(master.build({
  behaviors: [styleBehavior],
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'greenEnergyRank', name: 'rank' },
      { pre: 'custom', next: 'greenEnergyLevelGuide', name: 'levelGuide' },
      { pre: 'custom', next: 'greenEnergyShare', name: 'share' },
      { pre: 'custom', next: 'greenEnergyGuide', name: 'guide' },
      { pre: 'custom', next: 'greenEnergyTask', name: 'taskDetail' },
      { pre: 'custom', next: 'greenEnergyTaskRecord', name: 'greenEnergyTaskRecord' },
      { pre: 'custom', name: 'greenUser', next: 'greenEnergyUser' },
      { pre: 'parking', next: 'BindCar/AddBindCar', name: 'addBindCar' },
      { pre: 'parking', next: '', name: 'parkingIndex' },
      { pre: 'custom', next: 'Lease/Index', name: 'leaseIndex' },
      { pre: 'home', next: 'general/businessCircle', name: 'businessCircle' },
    ]),
    ...(function () {
      return {
        showSearchPopup: false,
        taskCategory,
        showGuide: false,
        level: 1,
        currentTaskType: 0,
        isLogin: true,
        skinTypePop: false,
      }
    }()),
  },
  autologinCallback () {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (isLogin) {
      this.checkBlackList()
      this.isDoubleMember()
      this.getQueryUserAuthStatus()
      this.getOfficeMember()
    }
  },
  // 清零提示「去使用」跳转礼品兑换
  onClearTipUse () {
    const { greenEnergyConfig } = this.data
    common.goRoutePage(greenEnergyConfig?.pointUrl)
  },
  getOfficeMember () {
    getOfficeMember().then(res => {
      if(res.bizCode !== 1) {
        return
      }
      if(res.data) {
        this.data.taskCategory.push({
          label: '办公',
          value: 9,
        })
      }
      this.setData({
        taskCategory: this.data.taskCategory,
        isOfficeMember: res.data,
      })
    })
  },
  isDoubleMember () {
    isDoubleMember().then(res => {
      this.setData({
        isDoubleMember: !!res.d,
      })
      if (!res.d) { 
        const today = common.dateFormat(new Date(), 'yyyy-MM-dd')
        if(wx.getStorageSync('doubleMemberPopupShow') !== today) {
          this.selectComponent('#upDoubleMember').show()
          wx.setStorageSync('doubleMemberPopupShow',  today)
        }
      }
    })
  },
  onLoad () {
    this.getTemplateConfig()
    const { taskCategory } = this.options

    if (taskCategory) {
      this.setData({
        currentTaskType: +taskCategory || 0,
      })
    }
    this.getConfig().then(res => {
      const { adBanners, homeBanners,shareImage,shareTitle } = res
      this.setData({
        bannerList: homeBanners,
        adBanners: adBanners?.map(n => ({
          ...n,
          image: common.formatImgUrl(n.image || '', null, null, 1, 100, '_raw'),
        })),
        shareData: {
          shareImage,shareTitle,
        },
      })
    })
    this.completeCheckIn()
    this.data.getThemeConfigPromise = this.initThemeConfig()
  },
  initThemeConfig () {
    return this.getThemeConfig().then(() => {
      const { energySkinType } = this.data
      if(+wx.getStorageSync('energySkinType') !== +energySkinType) {
        this.setData({
          skinTypePop: true,
        })
        wx.setStorageSync('energySkinType', energySkinType)
      }
    })
  },
  async onPullDownRefresh () {
    const isLogin = common.isLogin()
    if (isLogin) {
      await Promise.all([this.initProcess(),this.getTaskList(),this.getAvailableEnergy()])
    }
    setTimeout(() => {
      wx.stopPullDownRefresh()
    }, 300)
  },
  async initProcess () {
    await this.setCurrentLevel()
    const { currentTreeConfig, themeConfig, energySkinType } = this.data
    if (energySkinType === 1) { 
      this.setData({
        themeConfig: {
          ...themeConfig,
          bgTree1: common.formatImgUrl(currentTreeConfig.saplingImage, null, null, 1, 100, '_raw'),
          bgTree2: common.formatImgUrl(currentTreeConfig.youngTreeImage,null, null, 1, 100, '_raw'),
          bgTree3: common.formatImgUrl(currentTreeConfig.treeImage, null, null, 1, 100, '_raw'),
        },
      })
    }
    this.setProcess()
  },
  async onShow () {
    await this.data.getThemeConfigPromise
    const isLogin = common.isLogin()
    if (isLogin) {
      this.getAvailableEnergy()
      this.initProcess()
    }
    this.getTaskList()
    this.getConsumptionTaskList()
  },
  completeCheckIn (options = {
    noShowLoading: true,
    noShowError: true,
  }) {
    if (!common.isLogin()) {
      return
    }
    completeTask({
      taskForm: 11,
    }, options).catch(console.log)
  },

  getAvailableEnergy () {
    return getAvailableEnergy().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { data } = res
      function formatItem (n) {
        const { systemTime, expirationTime } = n
        const endTime = new Date(expirationTime.replace(/-/g, '/'))
        const startTime = new Date(systemTime.replace(/-/g, '/'))
        /* 写一个 endTime - startTime 倒计时 并且格式化为 xxhxxmin */
        const time = endTime - startTime
        const hour = Math.floor(time / 1000 / 60 / 60)
        /* hour需要补0 */
        const hourStr = hour < 10 ? `0${hour}` : hour
        const min = Math.floor((time - hour * 1000 * 60 * 60) / 1000 / 60)
        /* min需要补0 */
        const minStr = min < 10 ? `0${min}` : min
        /* 如果小时小于24小时，则显示倒计时 */
        return {
          ...n,
          hasCountDown: hour < 24,
          countDown: `${hourStr}:${minStr}`,
        }
      }
      this.setData({
        originAvailableEnergyLength: data.length,
      })
      if (data.length <= 3) {
        this.setData({
          availableEnergy: data?.map(formatItem),
        })
      } else {
        this.setData({
          hasMore: true,
          availableEnergy: [
            ...data.slice(0, 2)?.map(formatItem),
            { taskName: `...(${data.length - 2})`, type: 'surplus' },
          ],
        })
      }

    })
  },

  getConsumptionTaskList () {
    getConsumptionTaskList().then(res => {
      if (res.bizCode !== 1) {
        this.hideConsumptionTask()
        return
      }
      const { listPromptText, id, shopInfoDtoList } = res.data || {}
      if (!shopInfoDtoList?.length) {
        this.hideConsumptionTask()
      }
      this.setData({
        listPromptText,
        consumptionId: id,
      })
    })

  },
  hideConsumptionTask () {
    const { taskCategory } = this.data
    this.setData({ taskCategory: taskCategory.filter(n => n.value !== 4) })
  },
  getTaskList () {
    const { currentTaskType } = this.data
    return getTaskList({
      pageIndex: 1,
      pageSize: 20,
      taskClassification: currentTaskType,
    }).then(res => {
      const { data: { data } } = res
      this.setData({
        taskList: data,
      })
    })
  },
  goAuthPage () {
    common.goAuthPage(this.pageUrl)
  },
  /* 设置进度 */
  setProcess () {
    const {progress} = this.data
    this.initCanvas(progress)
    this.setData({
      processValue: Math.floor(progress*100),
    })
  },
  initCanvas (progress) {
    wx.createSelectorQuery()
      .in(this)
      .select('#processCanvas')
      .fields({ node: true, size: true }, res => {
        const { width, height, node: canvas } = res || {}
        if (!canvas) {
          return
        }
        const ctx = canvas.getContext('2d')
        const dpr = wx.getSystemInfoSync().pixelRatio
        canvas.width = width * dpr
        canvas.height = height * dpr
        ctx.scale(dpr, dpr)
        render.call(this, progress, ctx, width / 60)
      })
      .exec()
  },
  selectTaskType ({ detail }) {
    this.setData({
      currentTaskType: detail,
    })
    this.setData({
      taskList: [],
    })
    /* 非消费 */
    if (detail !== 4) {
      this.getTaskList()
    }
  },
  changeShow ({ detail, currentTarget: { dataset: { type } } }) {
    this.setData({
      [`show${type}`]: detail,
    })
  },

  closeHandler () {
    this.setData({
      showSearchPopup: false,
      skinTypePop: false,
    })
  },
  showShopPopupHandler () {
    this.setData({
      showSearchPopup: true,
    })
  },
  inputHandler (e) {
    this.setData({
      showSearchKey: e.detail.value,
    })
  },

  taskHandler ({ currentTarget: { dataset: { item } } }) {
    const { taskForm: type, id, received, url } = item
    if (url) { 
      this.gotoPage({
        currentTarget: {
          dataset: {
            url,
          },
        },
      })
      return
    }
    /* 1 升级联名会员 */
    if (type === 1) {
      this.selectComponent('#upDoubleMember').show()
    }
    /* 2 邀请 */
    else if (type === 2) {
      common.goRoutePage(this.data.shareUrl)
    }
    /* 3步行 6 计时阅读 7参与活动 8拍照上传 9扫码打卡 12自带杯 */
    else if ([3, 6, 7, 8, 9, 12].includes(type)) {
      common.goRoutePage(`${this.data.taskDetailUrl}?type=${type}&id=${id}`)
    }
    /* 4 绑定新能源车 */
    else if (type === 4) {
      common.goRoutePage(this.data.addBindCarUrl)
    }
    /* 5 车辆缴费 */
    else if (type === 5) {
      common.goRoutePage(this.data.parkingIndexUrl)
    }
    /* 5 循环使用 */
    else if (type === 13) {
      common.goRoutePage(this.data.leaseIndexUrl)
    }
    /* 绿色消费 */
    else if (type === 10) {
      this.selectTaskType({
        detail: 4,
      })
    }
    /* 签到 */
    else if (type === 11 && !received) {
      this.completeCheckIn({})
    }

  },
  getAllEnergy () {
    this.receiveEnergy({
      receiveAll: true,
    })
  },
  getEnergy ({ currentTarget: { dataset: { item } } }) {
    this.receiveEnergy({
      recordNo: item.recordNo,
    })
  },
  receiveEnergy (params) {
    receiveEnergyV2(params).then(async res => {
      if (res.bizCode === 1) {
        this.getAvailableEnergy()
        await this.initProcess()
     
        const { energyMessage, hasPop } = res.data || {}
        if (hasPop) { 
          setTimeout(() => { 
            this.selectComponent('#upPopup').checkUp()
          }, 2000)
        }
        common.showToast(energyMessage)
      }
    })
  },
  onShareAppMessage () {
    common.saAddEventArg({
      eventarg: 'ae90f8',
    })

    const { shareImage, shareTitle } = this.data.shareData || {}

    return getShareData({ shareTitle, shareImage })
  },
  upDoubleMemberSuccess () {
    this.isDoubleMember()
  },
  // 查询是否开通支付即积分
  getQueryUserAuthStatus () {
    if (!common.isLogin()) {
      return
    }
    
    queryUserAuthStatus({
      AppID: getApp().globalData.appId,
      ChannelUserId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      OffLinePayChannel: 2,
    }).then(res => { 
      this.setData({
        isAuthorized: res.d.AuthorizeState === 2,
      })
    }).catch(console.log)
  },
}))
