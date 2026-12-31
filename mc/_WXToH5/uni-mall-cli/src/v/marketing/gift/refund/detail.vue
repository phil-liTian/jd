<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="退款详情"></mc-head>
    <view class="grp" :style="wrapStyle">
      <view class="grp-item">
        <view class="flm-inner pd">
          <view class="con-box">
            <view class="disflex">
              <text :class="['state', recordInfo.Status == 30 ? 'red' : '']">{{recordInfo.stateStr}}</text>
              <text class="txt grey">{{recordInfo.UpdateTime}}</text>
            </view>
            <view class="txt red" v-if="recordInfo.Status == 30 && recordInfo.RejectReason">
              {{recordInfo.RejectReason}}
            </view>
            <view class="txt" v-if="recordInfo.Status == 10 || recordInfo.Status == 50 || recordInfo.Status == 70">
              我们将在3个工作日（少量商品需要额外3个工作日）内，审核您的退款申请。
            </view>
            <view class="txt" v-if="recordInfo.Status == 60">
              退款已退至您的账户，请注意查收，若还未收到该笔款，请联系您的原支付平台进行核实。
            </view>
            <view class="bt" v-if="recordInfo.Status == 30" @click="reApply">重新申请退款</view>
          </view>
          <view class="progress">
            <view :class="['step', recordInfo.Status == 10 ? '' : 'nobg']">
              <view class="item">1</view>
            </view>
            <view :class="['line', recordInfo.Status == 10 ? 'dis' : '']"></view>
            <view :class="['step', (recordInfo.Status == 30 || recordInfo.Status == 50 || recordInfo.Status == 70) ? '' : 'nobg']">
              <view :class="['item', recordInfo.Status == 10 ? 'dis' : '']">2</view>
            </view>
            <view :class="['line', recordInfo.Status == 60 ? '' : 'dis']"></view>
            <view :class="['step', recordInfo.Status == 60 ? '' : 'nobg']">
              <view :class="['item', recordInfo.Status == 60 ? '' : 'dis']">3</view>
            </view>
          </view>
          <view class="progress">
            <view class="txt">申请</view>
            <view :class="['txt', recordInfo.Status == 10 ? 'grey' : '']">审核</view>
            <view :class="['txt', recordInfo.Status == 60 ? '' : 'grey']">退款</view>
          </view>
        </view>
      </view>
      <view class="groupcodebox mart10">
        <view class="gitem">
          <text class="font16 marr10">退还总计</text>
          <view class="fc_default font16 fr">
            {{ recordInfo.refundPrice }}
          </view>
        </view>
      </view>
      <!--订单明细-->
      <view class="flm-con">
        <view class="tit">退款信息</view>
        <view class="flm-detaillist font14">
          <view class="item" v-for="(item, index) in items" :key="index">
            <text class="f_color999">{{item.name}}</text>
            <text class="con">{{item.con}}</text>
          </view>
        </view>
      </view>
      <view class="customTel" @click="contact">联系客服</view>
      <!--固底按钮-->
      <view class="dis_flex flm-footer" v-if="recordInfo.Status == 10 || recordInfo.Status == 30">
        <button class="cancel" @click="cancelOrder">取消退款</button>
      </view>
    </view>

    <mc-phonemodal :isShow="isShowPhoneModal" :phone="tel" @close="closePhoneModal"></mc-phonemodal>
    <!-- <mc-statistics curentpage="wsk_gift/refunddetail" class="mc-statistics"
      :title="recordInfo.GiftName" :signid="id" hasRef /> -->

    <!-- 刷新重试 -->
    <mc-confirm modalType="customCon" @cancelCallBack="confirmfunction"
      @confirmCallBack="cancelfunction" :isShow="isComfirm" :title="modal.title"
      :confirmText="modal.confirmText" :cancelText="modal.cancelText">
    </mc-confirm>
  </view>
</template>

<script>
import { mapGetters } from 'vuex'

export default {
  data() {
    return {
      id: '',
      ispopshow: false,
      items: [],
      recordInfo: {},
      tel: '',
      isComfirm: false,
      isShowPhoneModal: false,
      modal: {},
      jifen: '积分'
    }
  },

  computed: {
    ...mapGetters(['domain', 'mid', 'ext']),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    this.id = options.id
    this.jifen = this.ext.jifen
    this.getMallData()
    this.giftOrderDetail()
  },

  methods: {
    /**
     * 获取兑换详情
     */
    async giftOrderDetail() {
      try {
        const postData = {
          MallID: this.mid,
          id: this.id,
        }
        
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetRefundOrder',
          data: postData,
        })
        
        uni.hideLoading()
        
        if (res && res.d) {
          const recordInfo = res.d
          const data = [
            {
              name: '兑换编号',
              con: recordInfo.OrderNo,
            },
            {
              name: '礼品名称',
              con: recordInfo.GiftName,
            },
            {
              name: '申请时间',
              con: recordInfo.CreateTime,
            },
            {
              name: '申请数量',
              con: recordInfo.Count,
            },
            {
              name: '申请说明',
              con: recordInfo.RefundReason || '--',
            },
          ]
          
          recordInfo.refundPrice = ''
          if (recordInfo.GiftPayType == 0 || recordInfo.RefundBonus > 0) {
            recordInfo.refundPrice = recordInfo.RefundBonus + this.jifen
          }
          if (recordInfo.GiftPayType == 1) {
            recordInfo.refundPrice += recordInfo.RefundBonus > 0 && recordInfo.RefundAmount > 0 ? ' + ' : ''
            recordInfo.refundPrice += recordInfo.RefundAmount > 0 ? recordInfo.RefundAmount + '元' : ''
            if (recordInfo.RefundBonus == 0 && recordInfo.RefundAmount == 0) {
              recordInfo.refundPrice = recordInfo.RefundBonus + this.jifen
            }
          }

          switch (recordInfo.Status) {
            case 10:
              recordInfo.stateStr = '提交退款申请'
              break
            case 30:
              recordInfo.stateStr = '退款审核驳回'
              break
            case 50:
            case 70:
              recordInfo.stateStr = '退款中'
              break
            case 60:
              recordInfo.stateStr = '已退款'
              break
          }
          
          this.items = data
          this.recordInfo = recordInfo
        }
      } catch (error) {
        uni.hideLoading()
        console.error('获取退款详情失败:', error)
        if (error.Code == 320) {
          this.$common.goAuthPage({ url: this.$route.fullPath })
          return
        }
        uni.showToast({
          icon: 'none',
          title: error.e || '网络异常,请重试',
        })
      }
    },

    async reApply() {
      try {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        
        const postData = {
          MallID: this.mid,
          ID: this.id,
        }
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/ReapplyRefundOrder',
          data: postData,
        })
        
        uni.hideLoading()
        this.giftOrderDetail()
      } catch (error) {
        uni.hideLoading()
        uni.showToast({
          icon: 'none',
          title: error.e || '网络异常,请重试',
        })
      }
    },

    async getMallData() {
      try {
        const res = await this.$axios({
          url: 'api/home/mall/Get',
          data: { ID: this.mid },
        })
        
        if (res && res.d) {
          this.tel = res.d.Telphone
        }
      } catch (error) {
        console.error('获取商场数据失败:', error)
      }
    },

    /**
     * 取消订单
     */
    cancelOrder() {
      const modal_info = {
        title: '确认取消退款申请吗？',
        cancel: this.confirmfunction,
        confirm: this.cancelfunction,
        confirmText: '取消退款',
        cancelText: '再想想',
      }
      this.isComfirm = true
      this.modal = modal_info
    },

    async cancelfunction() {
      this.isComfirm = false
      try {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        
        const postData = {
          MallID: this.mid,
          id: this.id,
        }
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/CancelRefund',
          data: postData,
        })
        
        uni.hideLoading()
        uni.showToast({
          title: '退款已取消！',
          icon: 'success',
          complete: () => {
            uni.navigateBack()
          }
        })
      } catch (error) {
        uni.hideLoading()
        uni.showToast({
          icon: 'none',
          title: error.e || '网络异常,请重试',
        })
      }
    },

    confirmfunction() {
      this.isComfirm = false
    },

    gotoCouponList() {
      const url = `${this.domain}a/coupon/${this.mid}/MyCoupon/index`
      this.$common.goRoutePage({ url })
    },

    gotoDetail() {
      const url = `${this.domain}a/gift/${this.mid}/detail?gid=${this.recordInfo.GiftID}`
      this.$common.goRoutePage({ url })
    },

    refundDetail() {
      const url = `${this.domain}a/gift/${this.mid}/refund/apply?gid=${this.recordInfo.ID}`
      this.$common.goRoutePage({ url })
    },

    contact() {
      this.isShowPhoneModal = true
    },

    // 关闭电话弹窗
    closePhoneModal() {
      this.isShowPhoneModal = false
    }
  }
}
</script>

<style lang='scss' scoped>
 @import '../assets/css/smc_integral.scss';
</style>
