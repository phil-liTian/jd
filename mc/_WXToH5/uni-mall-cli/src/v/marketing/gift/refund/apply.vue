<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="申请退款"></mc-head>
    <view class="grp" :style="wrapStyle">
      <view class="grp-item">
        <view class="flm-inner dis_flex">
          <view class="pic">
            <image :src="recordInfo.Thumbnail||recordInfo.Photo" mode="widthFix"></image>
          </view>
          <view class="flm-box box_flex">
            <view class="tit font16">{{recordInfo.GiftName}}</view>
            <view class="spgrp-pirce">
              <text class="fc_default font18" v-if="recordInfo.GiftPayType==0 || recordInfo.UnitBonus > 0">{{recordInfo.UnitBonus}}</text> <text class="fc_default font18" v-if="recordInfo.GiftPayType==0 || recordInfo.UnitBonus > 0">{{jifen}}</text>
              <block v-if="recordInfo.GiftPayType==1">
                <text class="fc_default font18" v-if="recordInfo.UnitBonus > 0"> + </text>
                <text class="fc_default font18">{{recordInfo.UnitPrice}}</text><text class="fc_default font18">元</text>
              </block>
              <text class="type font14">×{{recordInfo.RealCount}}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="flm-con mart10">
        <view class="flm-list flm-pay-type">
          <view class="sbar">
            <view class="numchose">
              退款数量
              <view class="fr">
                <!-- <text class="type font14">{{recordInfo.RealCount}}</text> -->
                <mc-count :v="recordInfo.RealCount" :min="recordInfo.RealCount" :max="recordInfo.RealCount" @callback="callbackA" v-if="recordInfo.IsWholeRefund"></mc-count>
                <mc-count v="1" :min="1" :max="recordInfo.RefundableCount" @callback="callbackA" v-else></mc-count>
              </view>
            </view>
          </view>
          <view class="sitem">退款金额<view class="fr fc_default font18">{{ refundPrice }}</view>
          </view>
        </view>
        <view class="flm-con">
          <view class="tit">退款说明</view>
          <view class="grp-mardo">
            <textarea @input="textarea" placeholder-class="place-holder" class="txt font16" placeholder="选填"></textarea>
          </view>
        </view>
        <view class="fixb_btn">
          <button v-if="canrefundCount == 0" class="disabled" disabled="true">提交申请
          </button>
          <button v-else class="btn2" @click="poparch">提交申请
          </button>
        </view>
      </view>
    </view>
    <!-- <mc-statistics curentpage="wsk_gift/Refund/Apply" class="mc-statistics" /> -->
  </view>
</template>

<script>
import { mapGetters } from 'vuex'

export default {
  data() {
    return {
      recordInfo: {}, //订单数据
      refundPrice: '', //总价
      buyerMsg: '',
      jifen: '',
      count: 1,
      canrefundCount: 1,
      wrapStyle: '',
      options: {}
    }
  },
  
  computed: {
    ...mapGetters(['domain', 'mid', 'ext']),
  },
  
  methods: {
    //获取数据
    async getdata() {
      try {
        const postData = {
          mid: this.mid,
          id: this.options.id,
          m: this.$common.getUid(),
        }
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GiftOrderDetail',
          data: postData,
        })
        
        if (res && res.d) {
          let recordInfo = res.d
          if (recordInfo.Thumbnail) {
            recordInfo.Thumbnail = this.$common.formatImgUrl(recordInfo.Thumbnail, 160, 160)
          } else if (recordInfo.Photo) {
            recordInfo.Photo = this.$common.formatImgUrl(recordInfo.Photo, 160, 160, 1)
          }

          this.calculate(1)
          this.recordInfo = recordInfo
        }
      } catch (error) {
        console.error('获取礼品订单详情失败:', error)
      }
    },
    
    //输入框内容获取
    textarea(e) {
      this.buyerMsg = e.detail.value
    },
    
    //数量获取
    callbackA(e) {
      const count = e.detail.count
      this.calculate(count)
    },
    
    async calculate(count) {
      try {
        const postData = {
          MallID: this.mid,
          OrderId: this.options.id,
          Count: count,
        }
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetRefundAmont',
          data: postData,
        })
        
        console.log('res', res);
        
        if (res && res.d) {
          let refundPrice = ''
          if (res.d.GiftPayType == 0) {
            refundPrice = res.d.RefundBonus + this.jifen
          }
          if (res.d.GiftPayType == 1) {
            refundPrice = res.d.RefundBonus > 0 ? res.d.RefundBonus + this.jifen : ''
            refundPrice += res.d.RefundBonus > 0 && res.d.RefundAmount > 0 ? ' + ' : ''
            refundPrice += res.d.RefundAmount > 0 ? res.d.RefundAmount + '元' : ''
          }
          
          this.refundPrice = refundPrice
          this.count = count
        }
      } catch (error) {
        console.error('计算退款金额失败:', error)
      }
    },
    
    async poparch() {
      if (this.count.toString().includes('.')) {
        uni.showToast({
          icon: 'none',
          duration: 2000,
          title: '退款数量必须为整数',
        })
        return
      }
      
      try {
        const postData = {
          MallID: this.mid,
          OrderId: this.recordInfo.ID,
          Count: this.count,
          Reason: this.buyerMsg,
          DataSource: 11,
        }
        
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        
        const res = await this.$axios({
          url: 'api/gift/GiftManager/RefundOrder',
          data: postData,
        })
        
        uni.hideLoading()
        
        if (res && res.d) {
          //跳转退款详情页
          this.$common.goRoutePage({ url: `/v/marketing/gift/refund/detail?id=${res.d.ID}` })
        } else {
          uni.showToast({ 
            icon: 'none',
            title: res.e || '网络异常,请重试',
          })
        }
      } catch (error) {
        uni.hideLoading()
        console.error('提交退款申请失败:', error)
        uni.showToast({
          icon: 'none',
          title: error.e || '网络异常,请重试',
        })
      }
    }
  },
  
  onLoad(options) {
    this.options = options
    this.jifen = this.ext.jifen
    this.getdata()
  },
  
  onShow() {
    this.getdata()
  }
}
</script>

<style lang='scss' scoped>
 @import '../assets/css/smc_group.scss';

 .grp-mardo {
  textarea {
    height: 100%;
  }
 }
// .grp {
//   padding: 20rpx;
// }

// .grp-item {
//   background: #fff;
//   border-radius: 10rpx;
//   padding: 20rpx;
//   margin-bottom: 20rpx;
// }

// .flm-inner {
//   align-items: center;
// }

// .pic {
//   width: 120rpx;
//   height: 120rpx;
//   margin-right: 20rpx;
  
//   image {
//     width: 100%;
//     height: 100%;
//     border-radius: 8rpx;
//   }
// }

// .flm-box {
//   .tit {
//     font-weight: bold;
//     margin-bottom: 10rpx;
//   }
// }

// .spgrp-pirce {
//   display: flex;
//   align-items: center;
//   flex-wrap: wrap;
// }

// .fc_default {
//   color: #ff5000;
// }

// .font18 {
//   font-size: 36rpx;
// }

// .font16 {
//   font-size: 32rpx;
// }

// .font14 {
//   font-size: 28rpx;
// }

// .mart10 {
//   margin-top: 20rpx;
// }

// .flm-list {
//   background: #fff;
//   border-radius: 10rpx;
//   padding: 20rpx;
  
//   .sbar {
//     padding: 20rpx 0;
//     border-bottom: 1rpx solid #eee;
    
//     &:last-child {
//       border-bottom: none;
//     }
//   }
  
//   .numchose {
//     display: flex;
//     justify-content: space-between;
//     align-items: center;
//   }
  
//   .sitem {
//     display: flex;
//     justify-content: space-between;
//     align-items: center;
//     padding: 20rpx 0;
//   }
// }

// .fr {
//   display: flex;
//   align-items: center;
// }

// .flm-con {
//   background: #fff;
//   border-radius: 10rpx;
//   padding: 20rpx;
//   margin-top: 20rpx;
  
//   .tit {
//     font-weight: bold;
//     margin-bottom: 20rpx;
//   }
// }

// .grp-mardo {
//   .txt {
//     width: 100%;
//     height: 200rpx;
//     border: 1rpx solid #eee;
//     border-radius: 8rpx;
//     padding: 20rpx;
//     box-sizing: border-box;
//   }
  
//   .place-holder {
//     color: #999;
//   }
// }

// .fixb_btn {
//   position: fixed;
//   bottom: 0;
//   left: 0;
//   right: 0;
//   padding: 20rpx;
//   background: #fff;
//   box-shadow: 0 -2rpx 10rpx rgba(0,0,0,0.1);
  
//   button {
//     width: 100%;
//     height: 80rpx;
//     line-height: 80rpx;
//     border-radius: 40rpx;
//     font-size: 32rpx;
    
//     &.btn2 {
//       background: linear-gradient(90deg, #ff9000 0%, #ff5000 100%);
//       color: #fff;
//     }
    
//     &.disabled {
//       background: #ccc;
//       color: #999;
//     }
//   }
// }

// .dis_flex {
//   display: flex;
// }

// .box_flex {
//   flex: 1;
// }
</style>
