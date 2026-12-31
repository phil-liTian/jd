import master from '../../../utils/app/master'
import {getGreenActive, checkPoint, clickCarbonated, clickAllCarbonated} from './apis'
import '../../../extra/extraUtils/polyfill'
// import common from '../../../utils/common'
// const URLSearchParams = require('@ungap/url-search-params')
const taskType = ['', '绿色消费', '绿动有礼', '低碳出行']
const defaultCoupt = 7


function getItemData (data, name, type) {
  if (!data) {
    return null
  }
  const {linkUrl, imgUrl, explain, rewardTotalBonus, rewardTotal, brandLinkUrl} = data
  const {url} = linkUrl || {}
  return {
    url,
    imgUrl,
    remain: explain,
    rewardTotalBonus,
    rewardTotal,
    name,
    type,
    brandLinkUrl: brandLinkUrl?.url,
  }
}

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        recordUrl: `${domain}a/custom/${mallId}/greenEnergyRecord`,
        showPopup: false,
        type: 'shopTask',
        moreUrl: `${domain}a/custom/${mallId}/activity/index`,
        bindPlateNoUrl: `${domain}a/parking/${mallId}/BindCar/BindCarManage`,
      }
    }()),
  },
  closePopup () {
    this.setData({
      showPopup: false,
    })
  },
  async onLoad ({clockInId}) {
    this.toast = this.selectComponent('#toast')
    await this.getDetail()
    if (clockInId) {
      this.clockInRequest(clockInId)
    }
  },
  gotoPage2 (e) {
    const {url, item} = e.currentTarget.dataset
    if (!url) {
      return
    }
    if (url.includes('shopTask')) {
      this.shopTask(item)
      return
    }
    if (url.includes('greenCar')) {
      this.greenCar(item)
      return
    }
    if (url.includes('clockIn')) {
      this.clockIn(e, item)
      return
    }
    this.gotoPage(e)
  },
  shopTask (item) {
    this.setData({
      showPopup: true,
      type: 'shopTask',
      item: item,
    })

  },
  greenCar (item) {
    this.setData({
      showPopup: true,
      type: 'greenCar',
      item: item,
    })
  },
  clockIn (e, item) {
    if (!item) {
      item = this.data.taskList.find(n => n.type === 'clockIn')
    }
    this.setData({
      showPopup: true,
      type: 'clockIn',
      item: item,
    })
  },
  scanClockIn () {
    this.toast.showToast('请使用微信扫指定活动二维码')
    // common.scanQRCode((res) => {
    //   const params = new URLSearchParams(res.result?.split('?')[1]) || {}
    //   const clockInId = params.get('clockInId')
    //   if (clockInId) {
    //     this.clockInRequest(clockInId)
    //   }else {
    //     this.toast.showToast('扫码失败\n请在指定地点扫描二维码')
    //   }
    // })
  },
  clockInRequest (id) {
    checkPoint({
      pointId: id,
    }).then(res => {
      const item = this.data.taskList.find(n => n.type === 'clockIn') || {}
      const data = res.d?.data || {}
      this.setData({
        showPopup: true,
        type: res.d.bizCode === 1 ? 'clockInSuccess' : 'clockInError',
        item: {
          ...item,
          pointName: data.pointName,
          allSuccess: data.allSuccess,
          errorMsg: res.d.msg,
        },
      })
      if (res.d.bizCode === 1) {
        const index = this.data.nowClockInTask.findIndex(n => id.includes(n.pointId))
        this.setData({
          [`nowClockInTask[${index}].checked`]: true,
        })
      }
    })
  },
  setClockInTask (data) {
    if (!data) {
      return
    }
    const {checkPointSteps} = data
    const allList = checkPointSteps?.flatMap(({points, begin}) => {
      const now = new Date()
      const beginTime = new Date(begin?.replace(/-/g, '/'))
      if (beginTime > now) {
        return []
      }
      return points?.length > 0 ? [points] : []
    })
    this.setData({
      nowClockInTask: allList.at(-1),
      historyClockInTask: allList.at(-2),
    })
  },
  getDetail () {
    return getGreenActive().then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      const {
        linkUrl: {url: remainUrl},
        spendConfig,
        oldProperty,
        checkPointConfig,
        cupOffer,
        lowCarbon,
        tramsConfig,
        toBeClickeds,
        id,
      } = res.d.data
      this.setClockInTask(checkPointConfig)
      const titles = ['绿色消费', '旧物新生', '绿动有礼', '自带杯优惠', '低碳出行', '低碳好礼']
      const types = ['shopTask', '', 'clockIn', '', 'greenCar', '']
      const energyList = toBeClickeds?.map(n => ({
        ...n,
        typeName: taskType[n.taskType],
      }))

      this.setData({
        activityId: id,
        remainUrl,
        toBeClickeds: energyList?.splice(0, defaultCoupt),
        restEnergyList: energyList,
        taskList: [
          spendConfig,
          oldProperty,
          checkPointConfig,
          cupOffer,
          tramsConfig,
          lowCarbon,
        ].flatMap((n, i) => n ? [getItemData(n, titles[i], types[i])] : []),
      })
    })
  },
  energyAnimate (index) {
    return new Promise(resolve => {
      const itemClass = `.energy-${index} .energy-item`
      const contentClass = `.energy-${index} .energy-content`
      this.animate(itemClass, [{opacity: 1}, {opacity: 0}], 300)
      this.animate(contentClass, [
        {
          translateY: '0',
          translateX: '-50%',
          opacity: 1,
        }, {
          translateY: '-300%',
          translateX: '-50%',
          opacity: 0,
        },
      ], 1000, () => {
        resolve()
      })
    })
  },
  clearAnim (index) {
    const itemClass = `.energy-${index} .energy-item`
    const contentClass = `.energy-${index} .energy-content`
    this.clearAnimation(itemClass)
    this.clearAnimation(contentClass)
  },
  async getEnergy (e) {
    const {id} = e.currentTarget.dataset
    const {restEnergyList, toBeClickeds} = this.data
    const index = toBeClickeds.findIndex(n => n.greenActiveRewardId === id)
    const res = await clickCarbonated({
      id,
    })
    if (res.d.bizCode !== 1) {
      return
    }
    await this.energyAnimate(index)
    toBeClickeds[index].isGet = true
    const addItemIndex = restEnergyList.findIndex(n => !n.isShow)
    if (addItemIndex !== -1) {
      toBeClickeds.splice(index, 1, {
        ...restEnergyList[addItemIndex],
      })
      restEnergyList[addItemIndex].isShow = true
    }
    this.setData({
      toBeClickeds,
      restEnergyList,
    }, () => {
      this.clearAnim(index)
    })
  },
  async getAllEnergy () {
    this.setData({
      isGetAll: true,
    })
    try{
      const res = await clickAllCarbonated({
        id: this.data.activityId,
      })
      if (res.d.bizCode !== 1) {
        return
      }
      await Promise.all(this.data.toBeClickeds.map((n, i) => this.energyAnimate(i)))
      this.setData({
        toBeClickeds: [],
        restEnergyList: [],
        isGetAll: false,
      })
    }catch (e) {
      this.setData({
        isGetAll: false,
      })
    }
  },
  onShareAppMessage: function () {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.shareUrl)
    return {
      imageUrl: 'https://i1.mallcoo.cn/sp_mall/74o6ie7c-fccd-4808-8349-77c96ca88932.jpg',
      title: '绿动天环',
      path: this.shareUrl,
    }
  },
}))
