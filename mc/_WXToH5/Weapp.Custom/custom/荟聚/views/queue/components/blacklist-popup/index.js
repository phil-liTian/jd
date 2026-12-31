import commonBehaviors from '../../../../extra/components/commonBehavior'
import common from '../../../../utils/common'
import { getBlackInfo } from '../../detail/apis'
import { getPageUrl } from '../../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehaviors],
  /**
   * 组件的属性列表
   */
  properties: {
    // 是否显示黑名单弹窗
    showBlacklistPopup: {
      type: Boolean,
      value: false,
      observer: 'onShowBlacklistPopupChange',
    },
    // 是否显示联系客服按钮
    showContactBtn: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    // 黑名单信息
    blacklistInfo: {
      reason: '',
      duration: '',
      expireTime: '',
      contactInfo: '',
    },
    loading: false,
    // 联系方式弹窗显示状态
    showContactPopup: false,
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'queueRule',
        name: 'rule',
      },
      {
        pre: 'customerservice',
        next: '',
        name: 'customerservice',
      },
      
    ]),
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 监听显示状态变化
     */
    onShowBlacklistPopupChange (newVal) {
      if (newVal) {
        // 弹窗显示时获取黑名单信息
        this.fetchBlackInfo()
      }
    },

    /**
     * 获取黑名单信息
     */
    async fetchBlackInfo () {
      try {
        this.setData({ loading: true })
        
        const res = await getBlackInfo({})
        if (res && res.data) {
        
          // 根据实际API响应字段更新黑名单信息
          const data = res.data
          
          // 处理受限期间显示
          let durationText = ''
          if (data.restrictionPeriod) {
            durationText = `${data.restrictionPeriod}月`
          }
          
          // 处理解除时间显示
          let expireTimeText = data.releaseTime  && common.dateFormat(data.releaseTime, 'yyyy年MM月dd日') || ''
          
          this.setData({
            blacklistInfo: {
              reason: data.remarks || '',
              duration: durationText,
              expireTime: expireTimeText,
              contactInfo: data.customerService || '',
            },
          })
          return true
        } else {
          console.warn('获取黑名单信息失败:', res)
          return false
        }
      } catch (error) {
        console.error('获取黑名单信息异常:', error)
        // 使用默认数据，不影响弹窗显示
        return false
      } finally {
        this.setData({ loading: false })
      }
      return false
    },

    /**
     * 关闭弹窗
     */
    closeHandler () {
      this.triggerEvent('close')
    },
    /**
     * 联系客服按钮点击 - 显示联系方式选择弹窗
     */
    contactService () {
      console.log('用户选择联系客服')
      this.setData({
        showContactPopup: true,
      })
    },

    /**
     * 关闭联系方式弹窗
     */
    closeContactPopup () {
      this.setData({
        showContactPopup: false,
      })
    },

    /**
     * 选择在线客服
     */
    selectOnlineService () {
      console.log('选择在线客服')
      // 这里可以添加跳转到在线客服的逻辑
      wx.showToast({
        title: '正在为您转接在线客服...',
        icon: 'none',
      })
      this.closeContactPopup()
    },

    /**
     * 选择电话联系
     */
    selectPhoneContact () {
      console.log('选择电话联系')
      
      // 使用黑名单信息中的联系电话，如果没有则使用默认客服电话
      const phoneNumber = this.data.blacklistInfo.contactInfo
      
      wx.makePhoneCall({
        phoneNumber: phoneNumber,
        success: () => {
          console.log('拨打电话成功')
        },
        fail: (err) => {
          console.error('拨打电话失败:', err)
          wx.showToast({
            title: '拨打电话失败',
            icon: 'none',
          })
        },
      })
      this.closeContactPopup()
    },
  },
})