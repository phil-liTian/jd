import {isUploadUserInfo, registerPosTicket} from '../../../extra/apis/user'
import common from '../../../utils/common'
import { getCustomConfig} from '../../../extra/apis/common'
export default Behavior({
  data: {
    step: 1,
    currentIndex: 0, // 当前编辑的订单索引
    orderList: [
    ],
  },
  methods: {
    getBanner () {
      getCustomConfig({
        key: 'bdjd_selfintegral',
      }).then(res => {
        if(res.d.bizCode === 1) {
          const data = JSON.parse(res.d.data.configValuesJson || '{}')
          const list = data.banner
          this.setData({
            banner: list.map(n => ({
              ...n,
            })),
          })
        }
      })
    },
    showUploadPopup () {
      this.setData({
        isShowUploadPopup: true,
      })
    },
    closeUploadPopupHandler () {
      this.setData({
        isShowUploadPopup: false,
      })
    },
    // 初始化订单列表
    initOrderList () {
      this.setData({
        orderList: [],
        currentIndex: 0,
      })
    },
    cancelHandler () {
      const {orderList} = this.data
      if(orderList.length > 1) {
        orderList.splice(orderList.length - 1, 1)
        this.setData({
          orderList,
          currentIndex: orderList.length - 1,
        })
      }
     
    },
    onAddOrder2 () {
      const newOrder = {
        uploadList1: [],
        uploadList2: [],
        result: null,
      }
      
      const orderList = [newOrder]
      this.setData({
        step: 1,
        orderList,
        currentIndex: orderList.length - 1,
      })
      this.initModalData()
    },
    // 添加新订单
    onAddOrder () {
      const newOrder = {
        uploadList1: [],
        uploadList2: [],
        result: null,
      }
      
      const orderList = [...(this.data.orderList || []), newOrder]
      this.setData({
        orderList,
        currentIndex: orderList.length - 1,
      })
      this.initModalData()
    },

    // 编辑订单
    onEditOrder (e) {
      const { index } = e.detail
      this.setData({
        currentIndex: index,
      })
      
      // 初始化upload-modal的数据
      this.initModalData()
     
    },
    initModalData () {
      const {currentIndex: index, orderList} = this.data
      const order = orderList[index]
      const uploadModal = this.selectComponent('#uploadModal')
      if (uploadModal && uploadModal.initOrderData) {
        uploadModal.initOrderData(order)
      }
      
      this.showUploadPopup()
    },
    // 删除订单
    onDeleteOrder (e) {
      const { index } = e.detail
      const orderList = [...this.data.orderList]
      orderList.splice(index, 1)
      
      this.setData({
        orderList,
        currentIndex: Math.max(0, index - 1),
      })
    },

    // 上传列表变更
    uploadListChange (e) {
      const currentIndex = this.data.currentIndex || 0
      this.setData({
        [`orderList[${currentIndex}]`]: e.detail,
      })
      this.setData({
        step: 2,
      })
    },
    getImgList ({uploadList1, uploadList2}) {
      return [...uploadList1.map(n => `${n.filePath}&type=1`), ...uploadList2.map(n => `${n.filePath}&type=2`)]
    },
    // 提交订单
    async onSubmitOrders () {
      const {orderList} = this.data || {}
      
      if (orderList.length === 0) {
        wx.showToast({
          title: '请至少上传一笔订单的图片',
          icon: 'none',
        })
        return
      }
      wx.showLoading({
        title: '正在上传订单...',
        mask: true,
      })

      const uploadPromises = orderList.map((order, index) => {
        return this.uploadSingleOrder(this.getImgList(order), index)
      })

      try {
        const results = await Promise.all(uploadPromises)
        
        // 更新订单状态
        const updatedOrders = [...this.data.orderList]
        
        results.forEach((result, index) => {
          updatedOrders[index] = {
            ...updatedOrders[index],
            ...result,
          }
        })

        this.setData({ orderList: updatedOrders })
        wx.hideLoading()
        this.handleUploadResults()
        
      } catch (error) {
        wx.hideLoading()
        common.showToast(error)
        console.error('Upload error:', error)
      }
    },

    // 上传单个订单
    async uploadSingleOrder (bonusImgList, orderIndex, isRetry) {
      if(!isRetry && this.data.orderList[orderIndex].uploadStatus === 'success') {
        const {  uploadStatusm, result } = this.data.orderList[orderIndex]
        return {  uploadStatusm, result }
      }
      try {
        const res = await isUploadUserInfo()
        if (res.m === 1) {
          if (res.d) { // 需要补充用户信息
            return {
              uploadStatus: 'failed',
              result: 'needUserInfo',
            }
          } else { // 直接上传
            const registerRes = await registerPosTicket({
              PosTicketPhotoList: bonusImgList,
            })
            if (registerRes.m === 1) {
              return {
                uploadStatus: 'success',
                result: registerRes,
              }
            } else {
              return {
                uploadStatus: 'failed',
                result: registerRes,
              }
            }
          }
        } else {
          return {
            uploadStatus: 'failed',
            result: res,
          }
        }
      } catch (error) {
        return {
          uploadStatus: 'failed',
          result: error,
        }
      }
    },

    // 处理上传结果
    handleUploadResults () {
      this.setData({
        step: 3,
      })
    },
    async onRetryUpload (e) {
      const { index } = e.detail
      const res = await this.uploadSingleOrder(this.getImgList(this.data.orderList[index]), index, true)
      this.setData({
        [`orderList[${index}].uploadStatus`]: res.uploadStatus,
        [`orderList[${index}].result`]: res.result,
      })
    },

    onViewRecords () {
      // 跳转到申请记录页面
      const {domain, mallId} = getApp().globalData
      common.goRoutePage(`${domain}a/user/${mallId}/ApplyRecord`)
    },
  },
})