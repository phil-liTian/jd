import commonBehavior from '../commonBehavior'
import {getList} from '../../apis/article.js'
import {getPageUrl} from '../../extraUtils/extraUtils'
const finderUserName = 'sphwQ39Q32RjmF7'

const LIVE_CACHE_TTL = 5 * 60 * 1000
const liveCache = {
  NOTICE_KEY: 'live_notice_cache',
  LIVE_KEY: 'live_info_cache',
  get (key) {
    try {
      const raw = wx.getStorageSync(key)
      if (raw && Date.now() - raw.ts < LIVE_CACHE_TTL) return raw.data
    } catch (e) {}
    return null
  },
  set (key, data) {
    try {
      wx.setStorageSync(key, { ts: Date.now(), data })
    } catch (e) {}
  },
  remove (key) {
    try { wx.removeStorageSync(key) } catch (e) {}
  },
}
Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer () {
        this.getList()
      },
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'content', next: 'article/detail?id=', name: 'articleDetail',
    }]),
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      return {
        navHeight: statusBarHeight + 44,
      }
    })(),
    tabIndex: 0,
    pageIndex: 1,
    pageSize: 6,
    list: [],
    liveNoticeInfo: null,
    finderUserName,
  },

  methods: {
    stopPropagation () {},
    changeTab ({
      currentTarget: {
        dataset: {
          index,
        },
      },
    }){
      const {customConfig: {contentFlow, feedTokens} } = this.data
      const item = contentFlow[index]
      this.setData({
        tabIndex: index,
        isVideo: item.isVideo === '1',
      })
      if(item.isVideo !== '1') {
        this.data.list = []
        this.data.pageIndex = 1
        this.data.isAll = false
        this.getList()
      }else {
        this.setData({
          feedTokens,
          liveNoticeInfo: null,
          liveInfo: null,
        })
        this.fetchLiveInfo()
      }
    },
    // 缓存有效期 5 分钟
    fetchLiveInfo () {
      // 直播预告：优先读缓存，若缓存的开始时间已过则视为失效
      const cachedNotice = liveCache.get(liveCache.NOTICE_KEY)
      const noticeExpired = cachedNotice && cachedNotice.startTime && Date.now() >= cachedNotice.startTime * 1000
     
      if (cachedNotice && !noticeExpired) {
        this.setData({ liveNoticeInfo: cachedNotice })
      } else {
        if (noticeExpired) liveCache.remove(liveCache.NOTICE_KEY)
        wx.getChannelsLiveNoticeInfo({
          finderUserName,
          success: (res) => {
            const liveNoticeInfo = {
              noticeId: res.noticeId,
              headUrl: res.headUrl,
              nickname: res.nickname || '',
              avatar: res.headUri || '',
              startTime: res.startTime || '',
              isReserved: res.reserveStatus === 1,
              finderUserName,
            }
            liveCache.set(liveCache.NOTICE_KEY, liveNoticeInfo)
            this.setData({ liveNoticeInfo })
          },
          fail: (res) => {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', res, finderUserName)

            this.setData({ liveNoticeInfo: null })
          },
        })
      }

      // 正在直播：优先读缓存
      const cachedLive = liveCache.get(liveCache.LIVE_KEY)
      if (cachedLive) {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', cachedLive)
        this.setData({ liveInfo: cachedLive })
      } else {
        wx.getChannelsLiveInfo({
          finderUserName,
          success: (res) => {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
            const liveInfo = {
              feedId: res.feedId,
              nonceId: res.nonceId,
              finderUserName,
              status: res.status, // 1:不存在 2:直播中 3:已结束 4:准备中
            }
            liveCache.set(liveCache.LIVE_KEY, liveInfo)
            this.setData({ liveInfo })
          },
          fail: (res) => {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', res, finderUserName)
            this.setData({ liveInfo: null })
          },
        })
      }
    },
    getMore () {
      if(this.data.isAll) {
        return
      }
      this.data.pageIndex++
      this.getList()
    },
    contentListLoaded () {
      this.setData({
        loading: false,
      })
    },
    openLiveNotice () {
      const {liveNoticeInfo} = this.data
   
      if (!liveNoticeInfo) return
      wx.reserveChannelsLive({
        noticeId: liveNoticeInfo.noticeId,
        finderUserName: liveNoticeInfo.finderUserName,
        complete: (res) => {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
          const {state} = res
          switch (state) {
          case 2:
            // 正在直播，用户点击"允许"前往直播间
            wx.openChannelsLive({
              finderUserName: liveNoticeInfo.finderUserName,
              feedId: res.feedId,
              nonceId: res.nonceId,
            })
            break
          case 6:
            // 用户此前未预约，在弹窗中预约了直播
            this.setData({ 'liveNoticeInfo.isReserved': true })
            liveCache.set(liveCache.NOTICE_KEY, { ...liveNoticeInfo, isReserved: true })
            break
          case 7:
            // 用户此前已预约，在弹窗中取消了预约
            this.setData({ 'liveNoticeInfo.isReserved': false })
            liveCache.set(liveCache.NOTICE_KEY, { ...liveNoticeInfo, isReserved: false })
            break
          case 3:
          case 4:
          case 10:
            // 预告已取消 / 直播已结束 / 预约已过期，移除预告卡片并清除缓存
            this.setData({ liveNoticeInfo: null })
            liveCache.remove(liveCache.NOTICE_KEY)
            break
            // case 1: 正在直播，用户点击"取消"拒绝前往，不做处理
            // case 5: 未预约直接收起弹窗，不做处理
            // case 8: 已预约直接收起弹窗，状态不变
            // case 9: 弹窗唤起前用户取消，不做处理
          default:
            break
          }
        },
      })
    },
    openLive () {
      const {liveInfo, finderUserName} = this.data
      if (liveInfo && liveInfo.status === 2) {
        // 状态2: 直播中，打开直播间
        wx.openChannelsLive({
          finderUserName: liveInfo.finderUserName,
          feedId: liveInfo.feedId,
          nonceId: liveInfo.nonceId,
          success () {
            console.log('打开直播间成功')
          },
          fail (err) {
            console.log('跳转直播间失败', err)
          },
        })
      } else {
        // 其他状态（1:不存在 3:已结束 4:准备中）或没有liveInfo，打开视频号主页
        wx.openChannelsLive({
          finderUserName,
          feedId: liveInfo.feedId,
          nonceId: liveInfo.nonceId,
          success () {
            console.log('打开视频号主页成功')
          },
          fail (err) {
            console.log('打开视频号主页失败', err)
          },
        })
      }
    },
    getList () {
  
      const {tabIndex,customConfig: {contentFlow: contentFlow} ,pageIndex, pageSize, list} = this.data
      if(!contentFlow) {
        return
      }
      this.setData({
        loading: true,
      })
      const item = contentFlow[tabIndex]
      if(item.isVideo !== '1') {
        const idArr = item.id.split('|') || []
        getList({
          cid: idArr[0],
          scid: idArr[1] || 0,
          pi: pageIndex,
          ps: pageSize,
          showArt: '',
        }).then(res => {
          this.setData({
            list: list.concat(res.d.l),
            isAll: res.d.l.length !== pageSize,
          })
        })
      }
    },
    
  },
})
