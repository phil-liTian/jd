import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {cancelQueueInfo, getQueueInfo} from '../detail/apis'
import {goBack} from '../../../extra/extraUtils/extraUtils'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import { canCancelQueueOrder } from '../../../extra/extraUtils/queueReservation'
Page(master.build({
  data: {
    currentSwiperIndex: 1,
    confirmShow: false,
    statusList: ['', '已叫号', '排队中', '已过号', '已入场', '已取消', '已关闭', '已预约'],
    list: [{
      title: '活动主题',
      key: 'activityTitle',
    }, {
      title: '排队号码',
      key: 'signNo',
      unit: '号',
      pre: '第',
    }, {
      title: '还需等待',
      key: 'waitCount',
      unit: '号',
    }, {
      title: '已等待',
      key: 'waitTime',
      unit: 'min',
    }, {
      title: '排队状态',
      key: 'statusName',
    }, {
      title: '排队时间',
      key: 'queueTime',
    }, {
      title: '温馨提示',
      key: 'info',
    }],
    detail: {
      title: '荟聚宝贝',
    },
  },
  onLoad: function () {
    this._queueDetailRows = this.data.list
    this._isPageActive = true
    this.getQueueInfo()
    getDataByTemplate( 'queueConfig', 'banner', ['image'] ).then( res => {
      if (res.show) {
        this.setData( {
          bannerList: res.list,
        })
      }
    })
  },
  onShow () {
    this._isPageActive = true
    if (this.data.detail.activityDate) this.getQueueInfo()
  },
  onHide () { this._isPageActive = false; clearInterval(this._queueStatusRefresh); this._queueStatusRefresh = null },
  onUnload () { this._isPageActive = false; clearInterval(this._queueStatusRefresh); this._queueStatusRefresh = null },
  getQueueInfo () {
    getQueueInfo({
      id: this.options.id,
    }).then(res => {
      // 页面已不可见/已销毁，丢弃响应，避免对已隐藏页面 setData 或重建轮询
      if (!this._isPageActive) return
      if (res.bizCode !== 1) {
        return
      }
      const {statusList} = this.data
      const original = this._queueDetailRows || this.data.list
      const list = res.data.activityDate ? [original[0], { title: '场次信息', key: 'sessionTime' }, ...original.slice(1)] : original

      // * 1: 已叫号  * 2：排队中 * 3：已过号 * 4：已入场  * 5：已取消
      function getList (status, list) {
        if (status === 7) {
          return list.filter(n => !['waitCount', 'waitTime'].includes(n.key))
        }
        if (status === 2) {
          return list.filter(n => n.key !== 'info')
        } else if (status === 3) {
          return list.filter(n => !['waitCount', 'waitTime'].includes(n.key))
        } else if (status === 1) {
          return list.filter(n => !['waitCount'].includes(n.key))
        } else {
          return list.filter(n => !['waitCount', 'waitTime', 'info'].includes(n.key))
        }
      }

      function getInfo (status, data) {
        if (status === 7) return '预约成功，场次开始后将自动排队，请留意叫号信息。'
        if (status === 1) {
          return `已叫号，请在${data.callAheadTime}分钟内前往荟聚宝贝开始活动。`
        }
        if (status === 3) {
          // const {noShowLimit,noShowPenaltyMoths,noShowPenaltyDurationMonths} = data
          return '您已过号，请重新取号。 '
          // 如您${noShowPenaltyDurationMonths}个月内若累计过号超过${noShowLimit}次，您将被禁止排队活动资格${noShowPenaltyMoths}个月。
        }
        return data

      }

      const {status} = res.data
      this.setData({
        detail: {
          ...res.data,
          sessionTime: res.data.sessionTime || (res.data.sessionStartAt ? `${res.data.sessionStartAt.slice(11, 16)}-${res.data.sessionEndAt.slice(11, 16)}` : ''),
          info: getInfo(status, res.data),
          // status: '已叫号',//'排队中','已过号' , '已入场', '已取消
          statusName: statusList[status],
          canCancel: canCancelQueueOrder(res.data),
        },
        list: getList(status, list),
      })
      if (res.data.activityDate && [1, 2, 7].includes(status) && !this._queueStatusRefresh) {
        this._queueStatusRefresh = setInterval(() => this.getQueueInfo(), 15000)
      }
      if ([3, 4, 5, 6].includes(status)) {
        clearInterval(this._queueStatusRefresh)
        this._queueStatusRefresh = null
      }
    })
  },
  cancelQueue () {
    cancelQueueInfo({
      id: this.options.id,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      common.showToast(this.data.detail.queueType === 2 ? '预约已取消' : '排队已取消')
      goBack()
    })
  },
  cancelHandler () {
    this.setData({
      confirmShow: false,
    })
  },
  showCancelModal () {
    if (!canCancelQueueOrder(this.data.detail)) return
    this.setData({
      confirmShow: true,
    })
  },
  confirmHandler () {
    this.cancelQueue()
  },
  // 处理swiper切换事件
  swiperChange (e) {
    this.setData({
      currentSwiperIndex: e.detail.current,
    })
  },
}))
