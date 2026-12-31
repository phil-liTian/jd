const master = require('../../utils/app/master.js')
const { getActivityDetail, claimExperienceCard } = require('./api.js')
const common = require('../../utils/common.js')
const formatTime = timeStr => {
  if (!timeStr) return ''
  const date = new Date(timeStr)
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')

  return `${year}-${month}-${day}`
}
Page(
  master.build({
    data: {
      defaultUrl:
        'https://i1.mallcoo.cn/sp_mall/8330y54d-ee01-4c25-997a-345ad23a5ae3.png',
      show: false,
      showRules: false,
      password: '',
      safeAreaBottom: 0,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      statusMap: {
        1: {
          url:
            'https://i1.mallcoo.cn/sp_mall/883cy4ae-f187-4734-931c-2d4ed07a687b.png',
          text1: '已兑换',
          text2: '本期体验卡有效期至:',
          time: '',
          subFontSize: '24rpx',
        },
        2: {
          url:
            'https://i1.mallcoo.cn/sp_mall/874ef273-05cd-4bb9-99cf-f01df0b01762.png',
          text1: '已兑换过',
          text2: '本期体验卡有效期至:',
          subFontSize: '24rpx',
        },
        '-1': {
          text1: '您尚未加入大悦城会员',
          text2: '成为会员后即可领取体验卡',
          subFontSize: '34rpx',
        },
        '-2': {
          url:
            'https://i1.mallcoo.cn/sp_mall/874ef273-05cd-4bb9-99cf-f01df0b01762.png',
          text1: '当前有未到期的会员',
          text2: '不能重复领取',
          subFontSize: '34rpx',
        },
        '-3': {
          url:
            'https://i1.mallcoo.cn/sp_mall/874ef273-05cd-4bb9-99cf-f01df0b01762.png',
          text1: '体验卡活动不存在',
          text2: '',
          subFontSize: '34rpx',
        },
        '-4': {
          url:
            'https://i1.mallcoo.cn/sp_mall/8935y98d-3046-4714-be93-4f340d7807ce.png',
          text1: '本期活动已结束',
          text2: '下期敬请期待',
          subFontSize: '34rpx',
        },
        '-5': {
          url:
            'https://i1.mallcoo.cn/sp_mall/8148aa4e-011d-4fa7-8394-a1b01c8fbc41.png',
          text1: '本期活动尚未开始',
          text2: '敬请期待',
          subFontSize: '34rpx',
        },
        '-6': {
          url:
            'https://i1.mallcoo.cn/sp_mall/8732y79c-706f-4662-9ec0-fba1ec7c7d41.png',
          text1: '本期体验卡已兑罄',
          text2: '下期敬请期待',
          subFontSize: '34rpx',
        },
        '-7': {
          url: '',
          text1: '口令无效 请重新输入',
          text2: '',
          subFontSize: '34rpx',
        },
        '-8': {
          url: '',
          text1: '口令尚未生效 请耐心等候',
          text2: '',
          subFontSize: '34rpx',
        },
        '-10': {
          url:
            'https://i1.mallcoo.cn/sp_mall/8d4fabed-6a1e-4234-be1c-ebde661e3787.png',
          text1: '当前等级已达或超过体验卡等级',
          text2: '无法领取',
          subFontSize: '34rpx',
        },
        '-9': {
          text1: '口令已过期',
          text2: '',
          subFontSize: '34rpx',
        },
        '-11': {
          text1:
            '抱歉，您还不是大悦城住宅业主，无法领取业主璀璨卡哦~ 您也可通过在大悦城商场单日消费满5000元或一年内累计消费满1.5万元升级至璀璨卡，享专属好礼积分权益！',
          text2: '',
          subFontSize: '34rpx',
        },
        '-12': {
          text1:
            '无导出兑换码可使用',
          text2: '',
          subFontSize: '34rpx',
        },
        '-13': {
          text1:'该兑换码已被使用',
          text2: '',
          subFontSize: '34rpx',
        },
        '-14': {
          text1:'兑换码输入错误，请核对',
          text2: '',
          subFontSize: '34rpx',
        },
      },
      showIcon: false,
      activityDetail: {},
      mallList: [],
      id: '',
      showSubmitBtn:false,
      exchange: false, //是否兑换
      mallId: '',
      currentMall: {
        deployProjectId:'',
        deployProjectName:'请选择',
      },
      submitRes: {},
    },
    onLoad ({ id, mallId }) {
      this.setData({
        id,
        mallId,
      })
      this.init()
      this.computedBottom()
    },
    async init () {
      await this.getActivity()
      this.formatMallData()
    },
    onReady () {
      setTimeout(() => {
        this.toast = this.selectComponent('#toast')
      }, 1000)
    },
    computedBottom () {
      const systemInfo = wx.getSystemInfoSync()
      const safeArea = systemInfo.safeArea
      const screenHeight = systemInfo.screenHeight
      const bottomSafeArea = screenHeight - safeArea.bottom
      this.setData({
        safeAreaBottom: bottomSafeArea,
      })
    },
    showMall () {
      this.setData({
        show: true,
      })
    },
    //选择商场
    selectMall (e) {
      const { item } = e.currentTarget.dataset
      this.setData({
        currentMall: item,
        // mallId:
      })
    },
    onClose (e) {
      const { key } = e.currentTarget.dataset
      this.setData({
        [key]: false,
      })
    },
    inputChange (e) {
      const { value } = e.detail
      this.setData({
        password: value,
        showIcon: !!value,
      })
    },
    onClear () {
      this.setData({
        password: '',
        showIcon: false,
      })
    },
    async getActivity () {
      try {
        const { d: activityDetail, m } = await getActivityDetail({
          activityId: this.data.id,
          mallId: this.data.mallId,
        })
        if (m === 1) {
          if(!activityDetail.shareEnabled){
            wx.hideShareMenu({
              menus: ['shareAppMessage', 'shareTimeline'],
            })
          }
          const arr = activityDetail.deployProjects?.map(item => {
            const {
              deployProjectName,
              deployProjectId,
              address,
              location,
            } = item
            return {
              deployProjectName,
              deployProjectId,
              address,
              location,
            }
          })
          activityDetail.activityImage &&
            (activityDetail.activityImage = common.formatImgUrl(
              activityDetail.activityImage
            ))
          activityDetail.displayImage &&
            (activityDetail.displayImage = common.formatImgUrl(
              activityDetail.displayImage
            ))
          activityDetail.cardPhoto &&
            (activityDetail.cardPhoto = common.formatImgUrl(
              activityDetail.cardPhoto
            ))
          this.setData({
            activityDetail,
            mallList: arr,
          })
        }
      }catch(e){
        console.log(e,'ee')
      }
    },
    //获取位置
    getLocation () {
      return new Promise(resolve => {
        // 先检查当前授权状态
        wx.getSetting({
          success: res => {
            const has = res.authSetting && res.authSetting['scope.userLocation']
            console.log('has location auth:', has)
            if (has) {
              // 已授权，直接获取位置
              wx.getLocation({
                success: r => resolve({ lat: r.latitude, lng: r.longitude }),
                fail: () => resolve(null),
              })
              return
            }
            // 尝试请求授权（首次请求会弹系统授权框）
            wx.authorize({
              scope: 'scope.userLocation',
              success: () => {
                wx.getLocation({
                  success: r => resolve({ lat: r.latitude, lng: r.longitude }),
                  fail: () => resolve(null),
                })
              },
              fail: () => {
                // 授权被拒绝（或用户之前拒绝过），提示并引导到设置页打开权限
                wx.showModal({
                  title: '需要定位权限',
                  content: '获取附近门店需要定位权限，请去设置中开启定位权限。',
                  confirmText: '去设置',
                  cancelText: '取消',
                  success: sm => {
                    if (sm.confirm) {
                      wx.openSetting({
                        success: settingRes => {
                          if (
                            settingRes.authSetting &&
                            settingRes.authSetting['scope.userLocation']
                          ) {
                            // 用户在设置页打开了权限，重新获取位置
                            wx.getLocation({
                              success: r =>
                                resolve({ lat: r.latitude, lng: r.longitude }),
                              fail: () => resolve(null),
                            })
                          } else {
                            resolve(null)
                          }
                        },
                        fail: () => resolve(null),
                      })
                    } else {
                      resolve(null)
                    }
                  },
                })
              },
            })
          },
          fail: () => {
            // 无法获取设置，直接尝试获取位置或返回 null
            wx.getLocation({
              success: r => resolve({ lat: r.latitude, lng: r.longitude }),
              fail: () => resolve(null),
            })
          },
        })
      })
    },
    //处理数据
    async formatMallData () {
      const r = await this.getLocation()
      if (r) {
        this.computedDistance(r.lat, r.lng)
      } else {
        const mallList = this.data.activityDetail?.deployProjects?.map(i => {
          const { deployProjectName, deployProjectId, address, location } = i
          return {
            deployProjectName,
            deployProjectId,
            address,
            location,
          }
        })
        const data = mallList?.find(i => i.deployProjectId == this.data.mallId)
        this.setData({
          mallList,
          currentMall: data || {},
          show:true,
        })
      }
    },
    //计算距离
    computedDistance (lat, lng) {
      let obj
      const arr = this.data.mallList.map(item => {
        let distance = common.getDistance(
          lat,
          lng,
          item.location?.latitude,
          item.location?.longitude
        )
        const num = Math.round(distance * 1000)
        item.distance = num
        item.distanceKM = Math.round(num / 1000)
        if (item.deployProjectId == this.data.mallId) {
          obj = item
        }
        return item
      })
      arr.sort((a, b) => a.distance - b.distance)
      this.setData({
        mallList: arr,
        currentMall: obj || {},
        show:true,
      })
    },
    //立即兑换
    async onSubmit () {
      if (!this.data.id) {
        wx.showToast({
          title: '请选择活动商城',
          icon: 'none',
        })
        return
      }
      if (!this.data.password) {
        wx.showToast({
          title: '请输入兑换口令',
          icon: 'none',
        })
        return
      }
      const { d, m } = await claimExperienceCard({
        activityId: this.data.id,
        password: this.data.password,
        mallId: this.data.currentMall.deployProjectId,
      })
      const toastTypes = [-7, -8, -9, -11,-14] // 提示框的状态
      if (m === 1) {
        if (toastTypes.includes(d.businessStatus)) {
          // common.showToast(this.data.statusMap[d.businessStatus].text1)
          this.toast.show({
            message: this.data.statusMap[d.businessStatus].text1,
            duration: 2000,
          })
          return
        }
        const obj = this.data.statusMap[d.businessStatus] || {}

        obj.text1 = this.replaceText(
          this.data.activityDetail.industryList,
          obj.text1,
          d.businessStatus
        )
        obj.text2 = this.replaceText(
          this.data.activityDetail.industryList,
          obj.text2,
          d.businessStatus
        )
        if (d.cardExpiryDate) {
          d.cardExpiryDate = formatTime(d.cardExpiryDate)
        }
        this.setData({
          submitRes: { ...d, ...obj },
          exchange: true,
        })
      }
    },
    //处理text1 显示文案 如果是业主 去掉体验卡 || 本期体验卡文字
    replaceText (industryList, text, status) {
      if (!industryList) return text
      if (status == -10) {
        return text.replace(/体验卡/g, '领取')
      }
      const r = text.replace(/本期体验卡|体验卡/g, '')
      return r
    },
    onShowRule () {
      this.setData({
        showRules: true,
      })
    },
    toRoute (){
      const url = this.data.activityDetail.jumpConfig?.jumpUrl || ''
      common.goRoutePage(url)
    },
    onShareAppMessage () {
      //转发
      return {
        title: this.data.activityDetail?.shareTitle || '',
        path: `/newPackage/memberExperienceCard/index?id=${this.data.id}&mallId=${this.data.mallId}`, // 分享路径（可带参数）
        imageUrl: this.data.activityDetail?.displayImage, // 分享图（建议比例 5:4）
        success: res => {
          console.log('分享成功', res)
        },
        fail: err => {
          console.error('分享失败', err)
        },
      }
    },
    onShareTimeline () {
      //分享
      const title = this.data.activityDetail?.shareTitle || ''
      const query = `id=${this.data.id}&mallId=${this.data.mallId}`
      return {
        title,
        query,
      }
    },
    openCard () {
      // views/user/obc/index/index
      // common.goRoutePage('views/user/obc/index/index')   /a\\/user\\/\\d*\\/obc
      //`${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/index`
      common.goRoutePage(
        `${getApp().globalData.domain}a/user/${
          this.data.currentMall.deployProjectId
        }/obc`
      )
    },
  })
)
