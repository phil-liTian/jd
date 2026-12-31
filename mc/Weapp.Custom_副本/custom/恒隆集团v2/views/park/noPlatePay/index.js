const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const { getMiniOpenIdSync } = require('../../../utils/app/basicData.js')
import { entryScan, leaveScan, entryResult } from '../../../extra/apis/park.js'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ...getPageUrl([{
        pre: 'parking',
        name: 'parking',
        next: '',
      }]),
      mallName: '恒隆广场停车场',
      noPlateIcon:
        'https://i1.mallcoo.cn/sp_mall/8488ecae-c141-4a7b-88e5-b84d3b31ce41.png',
      scanIcon:
        'https://i1.mallcoo.cn/sp_mall/8888e0b7-9ee5-4cbe-a188-1f3f5bd35b80.png',
      // 页面状态：0-默认无显示，1-已查询到无牌车信息/缴费信息，3-出场成功，4-入场成功，5-入场失败
      pageStatus: null,
      // 虚拟车牌号(OpenID 去除 -_),在 onLoad 中异步获取后赋值
      virtualPlateNo: '',
      // 页面类型：enter-入场, outer-出场, query-查询
      pageType: '',
      // 通道ID
      channelId: '',
      // 缴费信息
      paymentInfo: null,
      // 错误信息
      errorMsg: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      // 获取页面类型
      this.setData({
        pid: options.pid || '',
        isLogin: common.isLogin(),
      })
      if (options && options.type) {
        this.setData({
          pageType: options.type,
        })

        // 接收通道号
        if (options.channelId) {
          this.setData({
            channelId: parseInt(options.channelId),
          })
        }

        // 先确保小程序 OpenID 就绪(冷启动扫码直进时 cookie 可能尚未异步写入),再执行业务
        getMiniOpenIdSync()
          .then(openId => {
            const virtualPlateNo = (openId || '').replace(/[-_]/g, '')
            this.setData({ virtualPlateNo }, () => {
              // 根据类型执行不同逻辑
              if (options.type === 'enter') {
                // 入场场景
                this.handleEntry()
              } else if (options.type === 'outer') {
                // 出场场景
                this.handleExit()
              } else if (options.type === 'query') {
                // 查询场景
                this.queryPaymentInfo()
              }
            })
          })
          .catch(() => {
            wx.showToast({
              title: '获取用户信息失败',
              icon: 'none',
            })
          })
      }
    },

    /**
     * 处理入场
     */
    handleEntry () {
      const { channelId,virtualPlateNo } = this.data

      entryScan({
        openId: virtualPlateNo,
        channelId: channelId,
      })
        .then(res => {
          if (res.d && res.d.bizCode === 1 && res.d.data) {
            // 入场成功，显示入场成功状态
            this.setData({
              pageStatus: 4,
            })
          } else {
            // 入场失败，显示失败状态和错误信息
            this.setData({
              pageStatus: 5,
              errorMsg: res.d.msg || '入场失败',
            })
          }
        })
        .catch(err => {
          console.error('入场接口调用失败', err)
          wx.showToast({
            title: '网络错误',
            icon: 'none',
          })
        })
    },

    /**
     * 处理出场
     */
    handleExit () {
      const { channelId,virtualPlateNo } = this.data
      this.setData({
        carCode: '',
      })
      leaveScan({
        openId: virtualPlateNo,
        channelId: channelId,
      })
        .then(res => {
          if (res.d && res.d.bizCode === 1) {
            if(res.d.data) {
              this.setData({
                pageStatus: 1,
                carCode: res.d.data.carCode,
              })
            } else {
              this.setData({
                pageStatus: 3,
                errorMsg: '',
              })
            }
            
          } else {
            this.setData({
              pageStatus: 5,
              errorMsg: res.d.msg || '出场失败',
            })
          }
        })
        .catch(err => {
          console.error('出场接口调用失败', err)
          wx.showToast({
            title: '网络错误',
            icon: 'none',
          })
        })
    },

    /**
     * 查询缴费信息
     */
    queryPaymentInfo () {
      const { channelId,virtualPlateNo } = this.data

      entryResult({
        openId: virtualPlateNo,
        channelId: channelId || null,
      })
        .then(res => {
          if(res.d && res.d.bizCode === 1) {
            if(res.d.data) {
              this.setData({
                pageStatus: 1,
              })
            }else{
              this.setData({
                pageStatus: 0,
              })
            }
          }else{
            wx.showToast({
              title: res.d.msg || '查询失败',
              icon: 'none',
            })
          }
        })
        .catch(err => {
          console.error('缴费信息查询失败', err)
          wx.showToast({
            title: '查询失败',
            icon: 'none',
          })
        })
    },

    /**
     * 扫描进场二维码
     */
    handleScan () {
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },

    /**
     * 查缴停车费
     */
    handlePayment (e) {
      const { domain, mallId } = getApp().globalData
      const { channelId } = this.data
      const {needlogin} = e.currentTarget.dataset
      console.log('%c ===>', 'font-size:20px;color:#5c5c;',  `${domain}a/parking/${mallId}/ParkFee/FeeDetails?&pid=${this.options.pid}&barcode=${this.data.virtualPlateNo}_${channelId || ''}&_needLogin=${!!needlogin}`)
      if(this.data.carCode) {
        common.goRoutePage(
          `${domain}a/parking/${mallId}/ParkFee/FeeDetails?&pid=${this.options.pid}&plate=${encodeURIComponent(this.data.carCode)}&_needLogin=${needlogin}`,
          'redirectTo'
        )
      }else{
        common.goRoutePage(
          `${domain}a/parking/${mallId}/ParkFee/FeeDetails?&pid=${this.options.pid}&barcode=${this.data.virtualPlateNo}_${channelId || ''}&_needLogin=${needlogin}`,
          'redirectTo'
        )
      }
    
    },
  })
)
