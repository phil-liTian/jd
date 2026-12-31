import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getQueueActivityDetail, getQueueDetail, confirmQueue } from '../detail/apis'
import getDoubleMemberUrl from '../../../extra/extraUtils/getDoubleMemberUrl'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { reservationTime } from '../../../extra/extraUtils/queueReservation'
import { reservationSessions, reservationPoints } from './reservation.util'
function getWeek (date) {
  const week = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
  return week[new Date(date).getDay()]
}

Page(master.build({
  data: {
    scrollIndicatorPosition: 0, // 滚动指示器位置百分比
    jifen: getApp().globalData.jifen,
    selectedCount: 1,
    reservationEnabled: false,
    reservationCanSubmit: false,
    reservationButtonText: '免费预约',
    showBlacklistPopup: false, // 是否显示黑名单弹窗
    countdown: null, // 倒计时对象
    nextSessionStartTime: null, // 下一场开始时间
    countdownText: '', // 倒计时显示文本
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'queueRule',
        name: 'rule',
      },
      {
        pre: 'custom',
        next: 'queueResult',
        name: 'result',
      },
      {
        pre: 'custom',
        next: 'wxhj/myOrder?tab=1',
        name: 'order',
      },
    ]),
  },
  onShow () {
    const now = new Date()
    this.getQueueActivityDetail()
    this.getQueueDetail()
    this.setData({
      mobile: common.getCookie('_mobile'),
      today: common.dateFormat(now, 'MM月dd日'),
      todayWeek: `${common.dateFormat(now, 'MM月dd日')} ${getWeek(now)}`,
    })
  },
  getQueueDetail () {
    getQueueDetail().then(res => {
      if (res.bizCode === 1) {
        const { sessionInfoDTOList: list, ...rest } = res.data
        if (Number(rest.participationMode) === 1) {
          this.applyReservationDetail(list, rest)
          return
        }
        if (this.data.reservationEnabled) {
          this.stopReservationRefresh()
          this.setData({ reservationEnabled: false, reservationCanSubmit: false, hasStarted: !rest.endQueue, hasQueue: rest.openQueue })
        }
        if(!rest.feeSetting.enableMemberCard && rest.feeSetting.nowBonusConfig) {
          rest.feeSetting.nowBonusConfig.forEach(item => {
            item.bonus = rest.feeSetting.bonus
          })
        }
        if(rest.feeSetting.nowBonusConfig.every(n => n.bonus === 0)) {
          rest.feeSetting.enablePayBonus = false
        }
        if(!rest.feeSetting.enablePayBonus && rest.feeSetting.nowBonusConfig) {
          rest.feeSetting.nowBonusConfig.forEach(item => {
            item.bonus = 0
          })
        }
      

        const now = common.dateFormat(new Date(), 'HH:mm:ss')
        let currentSessionIndex = -1
        let todayEnd = false
        // 处理场次列表，设置当前场次
        const sessionInfoDTOList = list?.map((n, i) => {
          const isActive = n.startTime <= now && n.endTime > now
          todayEnd = i === (list.length - 1) && now > n.endTime
          if (isActive) {
            currentSessionIndex = i
          }
          return {
            ...n,
            isActive: isActive,
            statusText: isActive ? '可排队' : n.endTime <= now ? '已结束' : '未开始',
            preStart: n.startTime > now,
          }
        }) || []
        const { feeSetting, cardLevel } = rest
        const { nowBonusConfig } = feeSetting || {}
        const currentLevel = nowBonusConfig?.find(n => n.cardLevel === cardLevel)
        this.setCountList(1, res.data.limitNumber)
        
        // 计算下一场开始时间并启动倒计时
        const nextSession = this.calculateNextSessionStartTime(sessionInfoDTOList)
        if (nextSession && currentSessionIndex === -1) {
          this.startCountdown(nextSession)
        }
        
        this.setData({
          todayEnd,
          currentLevel,
          currentSession: sessionInfoDTOList[currentSessionIndex],
          currentSessionIndex: currentSessionIndex,
          scrollLeft: 24 + (currentSessionIndex * 192),
          queueDetail: {
            sessionInfoDTOList,
            ...rest,
          },
        })

      } else if (this.data.reservationEnabled) {
        this.setData({ todayEnd: true, reservationCanSubmit: false, currentSession: null, 'queueDetail.sessionInfoDTOList': [] })
      }
    })
  },
  applyReservationDetail (list, rest) {
    const { currentSession, selectedCount } = this.data
    const feeSetting = { ...rest.feeSetting }
    feeSetting.nowBonusConfig = (feeSetting.nowBonusConfig || []).map(level => ({
      ...level,
      bonus: !feeSetting.enablePayBonus ? 0 : feeSetting.enableMemberCard ? level.bonus : feeSetting.bonus,
    }))
    const currentLevel = feeSetting.nowBonusConfig.find(level => level.cardLevel === rest.cardLevel) || {
      cardLevel: rest.cardLevel, title: rest.cardTitle, bonus: feeSetting.bonus || 0,
    }
    const sessions = reservationSessions(list, rest.serverTime)
    let index = sessions.findIndex(session => currentSession && session.id === currentSession.id)
    if (index < 0) index = sessions.findIndex(session => session.canQueue && session.canSelect)
    if (index < 0) index = sessions.findIndex(session => session.canSelect)
    if (index < 0 && sessions.length) index = 0
    this.stopCountdown()
    this.setCountList(1, Math.max(1, Number(rest.limitNumber) || 1))
    this.setData({
      reservationEnabled: true,
      currentLevel,
      todayEnd: !sessions.length,
      hasStarted: !rest.endQueue,
      hasQueue: rest.openQueue,
      queueDetail: { ...rest, feeSetting, sessionInfoDTOList: sessions },
      selectedCount,
    })
    this.selectReservationSession(index, !currentSession || sessions[index]?.id !== currentSession.id)
    const now = reservationTime(rest.serverTime)
    this.setData({ today: common.dateFormat(now, 'MM月dd日') })
    if (!this._reservationRefresh) {
      this._reservationRefresh = setInterval(() => this.getQueueDetail(), 15000)
    }
  },
  selectReservationSession (index, scroll = true) {
    const { queueDetail } = this.data
    const sessions = queueDetail.sessionInfoDTOList.map((session, position) => ({ ...session, isActive: position === index }))
    this.setData({
      'queueDetail.sessionInfoDTOList': sessions,
      currentSession: sessions[index],
      currentSessionIndex: index,
      ...(scroll ? { scrollLeft: Math.max(0, 24 + index * 192) } : {}),
    })
    this.updateReservationButton()
  },
  sessionSelectHandler (event) {
    const { reservationEnabled, queueDetail } = this.data
    const index = Number(event.currentTarget.dataset.index)
    if (!reservationEnabled || !queueDetail.sessionInfoDTOList[index]?.canSelect) return
    // 用户手动点击场次时不改变滚动条位置，仅更新选中态
    this.selectReservationSession(index, false)
  },
  updateReservationButton () {
    const { queueDetail, currentLevel, selectedCount, currentSession } = this.data
    const points = reservationPoints(queueDetail, currentLevel, selectedCount)
    this.setData({
      reservationCanSubmit: !!currentSession && currentSession.canSelect && queueDetail.openQueue && !queueDetail.endQueue
        && selectedCount > 0 && selectedCount <= currentSession.remainingQuota,
      reservationButtonText: points > 0 ? `${points}积分预约` : '免费预约',
      reservationTotalPoints: points,
    })
  },
  stopReservationRefresh () {
    clearInterval(this._reservationRefresh)
    this._reservationRefresh = null
  },
  setCountList (min, max) {
    this.setData({
      countList: new Array(max - min + 1).fill('')?.map((n, i) => i + min),
    })
  },
  countSelectHandler ({
    currentTarget: { dataset: { count } },
  }) {
    this.setData({
      selectedCount: count,
    })
    if (this.data.reservationEnabled) this.updateReservationButton()
  },
  getQueueActivityDetail () {
    getQueueActivityDetail().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { detail } = this.data
      const {openQueue, endQueue} = res.data
      this.setData({
        detail: {
          ...detail,
          ...res.data,

        },
        hasStarted: !endQueue,
        hasQueue: openQueue,
        queueDes: res.data.queueDes,
      })
    })
  },
  selectPeople (e) {
    this.setData({
      selectedPeople: e.currentTarget.dataset.count,
    })
  },

  upLevel ({currentTarget: {dataset: {item}}}) {
    if(item.cardLevel === 1 || this.data.currentLevel.cardLevel === 2) {
      return
    }
    const url = getDoubleMemberUrl({
      opsId: 20060,
      routeType: 'back',
      origin: '8d0c28',
      appName: '排队',
    })
    common.goRoutePage(url)
  },

  // 滚动事件处理函数
  onSessionScroll (e) {
    const { scrollLeft, scrollWidth } = e.detail
    const screenWidth = wx.getWindowInfo().windowWidth
    const containerWidth = 702 * screenWidth / 750
    
    // 计算滚动百分比
    const maxScrollLeft = scrollWidth - containerWidth
    let scrollPercentage = 0
    
    if (maxScrollLeft > 0) {
      scrollPercentage = (scrollLeft / maxScrollLeft) * 100
      // 限制在 0-80% 范围内，因为指示器宽度是 20%
      scrollPercentage = 0.8 * scrollPercentage
    }
    
    this.setData({
      scrollIndicatorPosition: scrollPercentage,
    })
  },
  submitHandler () {
    const { reservationEnabled, reservationCanSubmit, currentSession } = this.data
    if (reservationEnabled && !reservationCanSubmit) {
      common.showToast('请选择有剩余名额且开放报名的场次')
      return
    }
    this._confirmedSessionID = reservationEnabled ? currentSession.id : null
    this.setData({
      showConfirm: true,
    })
  },
  cancelHandler () {
    this.setData({
      showConfirm: false,
    })
  },
  submit () {
    const { selectedCount, reservationEnabled, reservationCanSubmit, currentSession } = this.data
    if (reservationEnabled && (!reservationCanSubmit || currentSession.id !== this._confirmedSessionID)) {
      common.showToast('场次信息已变化，请重新确认')
      this.setData({ showConfirm: false })
      return
    }
    if (this.data.loading) {
      return
    }
    this.data.loading = true
    confirmQueue({
      count: selectedCount,
      ...(reservationEnabled ? { sessionID: currentSession.id } : {}),
    }).then(res => {
      common.goRoutePage(`${this.data.resultUrl}?id=${res.data.id}`, 'redirectTo')
      
      this.data.loading = false
    }).catch((res) => {
      this.data.loading = false
      if (reservationEnabled) {
        this.setData({ showConfirm: false })
      }
      if(res.bizCode === 10001){
        // 显示黑名单弹窗
        this.setData({
          showBlacklistPopup: true,
          showConfirm: false,
        })
      }else{
        // 延迟显示，避免被 confirmQueue 请求结束时的 hideLoading 一并清除导致提示一闪而过
        setTimeout(() => {
          common.showToast(res.msg)
        }, 100)
      }
      if (reservationEnabled) {
        this.getQueueDetail()
      }
    })
  },

  // 计算下一场开始时间
  calculateNextSessionStartTime (sessionInfoDTOList) {
    if (!sessionInfoDTOList || sessionInfoDTOList.length === 0) {
      return null
    }

    const now = new Date()
    const currentTime = common.dateFormat(now, 'HH:mm:ss')
    
    // 查找当前时间之后的场次
    const futureSessions = sessionInfoDTOList.filter(session => {
      return session.startTime > currentTime
    })

    // 如果还有未来的场次，返回最近的下一场
    if (futureSessions.length > 0) {
      return futureSessions[0].startTime
    }

    // 如果今天没有更多场次了，返回null
    return null
  },

  // 开始倒计时
  startCountdown (targetSession) {
    if (!targetSession) {
      this.setData({
        countdownText: '',
        nextSessionStartTime: null,
      })
      return
    }

    // 清除之前的定时器
    if (this.data.countdown) {
      clearInterval(this.data.countdown)
    }

    const updateCountdown = () => {
      const now = new Date()
      const [startHour, startMinute, startSecond] = targetSession.split(':').map(Number)
      
      // 创建今天的目标时间
      const targetTime = new Date(now)
      targetTime.setHours(startHour, startMinute, startSecond, 0)
      
      // 如果目标时间已经过了，计算明天的同一时间
      if (targetTime <= now) {
        this.stopCountdown()
        return
      }
      
      const timeDiff = targetTime - now 
      
      
      if (timeDiff <= 0) {
        this.stopCountdown()
        this.getQueueDetail()
        return
      }

      const hours = Math.floor(timeDiff / (1000 * 60 * 60))
      const minutes = Math.floor((timeDiff % (1000 * 60 * 60)) / (1000 * 60))
      const seconds = Math.floor((timeDiff % (1000 * 60)) / 1000)

      let countdownText = ''
      if (hours > 0) {
        countdownText = `${hours}小时${minutes}分`
      } else if (minutes > 0) {
        countdownText = `${minutes}分${seconds}秒`
      } else {
        countdownText = `${seconds}秒`
      }

      this.setData({
        countdownText,
        nextSessionStartTime: targetSession,
      })
    }

    // 立即更新一次
    updateCountdown()
    
    // 每秒更新一次
    const countdown = setInterval(updateCountdown, 1000)
    this.setData({ countdown })
  },

  // 停止倒计时
  stopCountdown () {
    if (this.data.countdown) {
      clearInterval(this.data.countdown)
      this.setData({
        countdown: null,
        countdownText: '',
        nextSessionStartTime: null,
      })
    }
  },

  // 黑名单弹窗事件处理
  onBlacklistPopupClose () {
    this.setData({
      showBlacklistPopup: false,
    })
  },
  
  onHide () {
    this.stopReservationRefresh()
    this.stopCountdown()
  },
  
  onUnload () {
    this.stopReservationRefresh()
    this.stopCountdown()
  },
  
}))

