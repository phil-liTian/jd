import { cancelReservation } from '@/api/sltTaikoo/vicReservation'

/**
 * 预约取消功能 Mixin
 * 提供统一的取消预约逻辑，可在多个组件中复用
 */
export default {

  methods: {
    /**
     * 执行取消预约操作
     * @param {Object} options 取消参数
     * @param {string|number} options.reservationId 预约ID
     * @param {string} options.cancelReason 取消原因
     * @param {Function} options.onSuccess 成功回调函数
     * @param {Function} options.onError 错误回调函数
     * @returns {Promise<boolean>} 返回操作是否成功
     */
    async handleCancelReservation(options = {}) {
      const {
        reservationId,
        cancelReason = '用户取消预约',
        onSuccess,
        onError
      } = options

      // 验证必要参数
      if (!reservationId) {
        console.error('取消预约失败: 缺少预约ID')
        this.$message.error('取消预约失败：缺少预约信息')
        return false
      }

      try {
        // 调用取消预约API
        const response = await cancelReservation({
          reservationId: reservationId,
          cancelReason
        })

        // 检查响应结果
        if (response.d && response.d.bizCode === 1) {
          this.$message.success('预约已成功取消')
          
          // 执行成功回调
          if (typeof onSuccess === 'function') {
            onSuccess(response)
          }
          
          // 触发刷新事件
          this.$emit('refresh')
          
          return true
        } else {
          const errorMsg = response.d?.bizMsg || '取消预约失败，请重试'
          this.$message.error(errorMsg)
          
          // 执行错误回调
          if (typeof onError === 'function') {
            onError(new Error(errorMsg))
          }
          
          return false
        }
      } catch (error) {
        console.error('取消预约失败:', error)
        const errorMsg = `取消预约失败：${error.message || '网络错误'}`
        this.$message.error(errorMsg)
        
        // 执行错误回调
        if (typeof onError === 'function') {
          onError(error)
        }
        
        return false
      }
    },

    /**
     * 显示取消预约确认对话框
     * @param {Object} reservation 预约对象
     * @param {string} title 确认对话框标题
     * @param {string} message 确认对话框消息
     * @param {string} cancelReason 取消原因
     * @returns {Promise<boolean>} 用户确认结果
     */
    showCancelConfirmDialog(
      reservation,
      title = '取消预约',
      message = '确定要取消当前预约吗？',
      cancelReason = '客服台取消预约'
    ) {
      return new Promise((resolve) => {
        this.$confirm(message, title, {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(async () => {
            // 用户确认取消
            const success = await this.handleCancelReservation({
              reservationId: reservation.id,
              cancelReason,
              onSuccess: () => {
                resolve(true)
              },
              onError: () => {
                resolve(false)
              }
            })
            
            if (!success) {
              resolve(false)
            }
          })
          .catch(() => {
            // 用户取消操作
            resolve(false)
          })
      })
    }
  }
}