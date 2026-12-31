<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="礼品单列表"></mc-head>
    <view class="prokind" style="position: static" >
      <view class="inner">
        <view v-for="(item, index) in (recordInfo.ExpressType==0?items:exItems)" :key="index" :class="currentTab == index?'cur':''" @click="selectedtab(index)">{{item.name}}</view>
      </view>
    </view>
    <!--列表-->
    <view >
      <view class="grp fixedpadt">
        <view v-for="(item, index) in giftData.d" :key="index">
          <view class="oitembar mart10 font14 itembox">
            <text>
              <text class="oitemstit">礼品单<text v-if="item.IsRefundOrder">({{item.count}})</text></text>
            </text>
            <view class="gitem dis_flex mar">
              <view class="box_flex">
                <text class="f_color999 no_text">({{item.OrderItemNo}})</text>
              </view>
              <view @click="codeBtnClicked(item.OrderItemNo)" v-if="item.Status==0&&giftData.ExpressType!=1" class="status">
                <view class="box check">
                  <image class="img" src="https://i1.mallcoo.cn/sp_mall/72f4j0a8-162c-49bc-99c3-19e15c495ab3.png"></image>
                  <text class="txt">查看券码</text>
                </view>
              </view>
              <view class="status" v-if="item.Status!=0">
                <view :class="item.refundStatusClass + ' box'" @click="gotoPage(item.href)">{{item.refundStatusText}}
                  <icon class="arrow-r"></icon>
                </view>
              </view>
            </view>
          </view>
        </view>
        <view v-if="giftData.d && giftData.d.length==0">
          <view class='nodata'>暂无数据</view>
        </view>
      </view>
    </view>
    <!--固底按钮-->
    <view v-if="giftData.Status==1&&giftData.IsAnyTimeRefund&&giftData.RefundCount<giftData.RealCount&&recordInfo.RefundableCount">
      <view class="fixb_btn" v-if="!giftData.IsWholeRefund||(giftData.IsWholeRefund&&recordInfo.RefundableCount==recordInfo.RealCount)">
        <button @click="gotoPage(bottonUrl)" class="btn2">申请退款</button>
      </view>
    </view>

    <!-- 兑换券弹窗 -->
    <mc-confirm modalType="customQuan1" @confirmCallBack="confirm" :isShowTitle="false" :isShow="isShowCoupoonCode" confirmText="关闭">
      <view class="quanpop">
        <view class="infortitle">可直接点击以下券进行核销</view>
        <scroll-view :scroll-y="quanListScroll" style="height: 90%">
          <mc-quan :customQuanData="quanData" @quanModalClose="quanModalClose" @quanModalOpen="quanModalOpen">
          </mc-quan>
        </scroll-view>
      </view>
    </mc-confirm>
  </view>
</template>

<script>
import { mapGetters } from 'vuex'
export default {
  data() {
    return {
      orderId: '', //订单id
      navigationBarHeight: 0,
      giftData: {},
      couponfilterstatus: '',
      currentTab: 0,
      items: [
        {
          id: '',
          name: '全部',
          isSelected: true,
        },
        {
          id: '1',
          name: '未使用',
          isSelected: false,
        },
        {
          id: '2',
          name: '已使用',
          isSelected: false,
        },
        {
          id: '3',
          name: '退款',
          isSelected: false,
        },
      ],
      exItems: [
        {
          id: '',
          name: '全部',
          isSelected: true,
        },
        {
          id: '3',
          name: '退款',
          isSelected: false,
        },
      ],
      quanData: {},
      quanListScroll: true,
      isShowCoupoonCode: false,
      recordInfo: {},
      bottonUrl: '',
      windowHeight: 0,
    }
  },

  computed: {
    ...mapGetters(['domain', 'mid']),
  },
  methods: {
    async giftOrderDetail() {
      try {
        const postData = {
          mid: this.mid,
          id: this.orderId,
          m: this.$common.getUid(),
        }
        

        const res =  await this.$axios({
          url: 'api/gift/giftmanager/GiftOrderDetail',
          data: postData,
        })
        console.log('res', res);
        
        if (res.m == 1) {
          this.recordInfo = res.d
        }
      } catch (error) {
        console.error('获取礼品订单详情失败:', error)
      }
    },
    
    async getdata() {
      try {
        const postData = {
          MallID: this.mid,
          OrderId: this.orderId,
          QueryType: this.couponfilterstatus,
        }
        
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetOrderItem',
          data: postData,
        })
        console.log('res-------', res);
        
        if (res && res.d) {
          let giftData = res
          giftData.d.forEach(ele => {
            switch (ele.Status) {
              case 0:
                //正常
                break
              case 10:
                //退款审核中
                ele.refundStatusClass = 'blue'
                ele.refundStatusText = '退款审核中'
                break
              case 50:
                //退款中
                ele.refundStatusClass = 'blue'
                ele.refundStatusText = '退款中'
                break
              case 30:
                //退款审核驳回
                ele.refundStatusClass = 'red'
                ele.refundStatusText = '退款审核驳回'
                break
              case 60:
                //已退款
                ele.refundStatusClass = 'green'
                ele.refundStatusText = '退款成功'
                break
              case 70:
                //退款失败
                ele.refundStatusClass = 'red'
                ele.refundStatusText = '退款失败'
                break
            }
            // ${this.domain}a/gift/${this.$store.state.mallId}/refund/detail?id=${ele.RefundId}
            ele.href = `/v/marketing/gift/refund/detail?id=${ele.RefundId}`
          })
          
          this.giftData = giftData
          // a/gift/refund/apply?id=${res.OrderId}
          this.bottonUrl = `/v/marketing/gift/refund/apply?id=${res.OrderId}`
        }
      } catch (error) {
        console.error('获取订单项数据失败:', error)
      }
    },
    
    //券码展示
    codeBtnClicked(id) {
      let BusinessIDList = []
      BusinessIDList.push(id)
      this.isShowCoupoonCode = true
      this.quanData = {
        BusinessIDList,
        showCustomCode: true,
        // pageRef: this,
        // pageUrl: '',
      }
    },
    
    confirm() {
      console.log('confirm');
      
      this.isShowCoupoonCode = false
      this.getdata() //确定后刷新界面
    },
    
    quanModalClose() {
      this.quanListScroll = true
    },
    
    quanModalOpen() {
      this.quanListScroll = false
    },

    //tab切换
    selectedtab(index) {
      if (this.currentTab != index) {
        const status = this.giftData.ExpressType==1 ? this.exItems[index].id : this.items[index].id
        this.currentTab = index
        this.couponfilterstatus = status
        this.giftData = {} //清空列表

        this.getdata()
      }
    },
    
    gotoPage(url) {
      if (url) {
        console.log('url', url);
        
        this.$common.goRoutePage({ url })
        // uni.navigateTo({
        //   url: url
        // })
      }
    }
  },
  
  onLoad(options) {
    this.orderId = options.oid
    this.navigationBarHeight = uni.getSystemInfoSync().statusBarHeight + 44
    this.windowHeight = uni.getSystemInfoSync().windowHeight - this.navigationBarHeight
    
    
    this.getdata()
    this.giftOrderDetail()
  },

  onShow() {
    this.getdata()
    this.giftOrderDetail()
  }
}
</script>

<style lang='scss' scoped>
 @import '../assets/css/_gift.scss';

 .prokind1 {

 }

 .itembox {
  position: relative;
}

.itembox .mar {
  margin-top: 20rpx;
}

.status {
  position: absolute;
  right: 20rpx;
  top: 50%;
  transform: translateY(-50%);
}

.status .box {
  border: 1rpx solid #cccccc;
  border-radius: 200rpx;
  padding: 10rpx 20rpx;
  min-width: 188rpx;
  min-height: 64rpx;
  display: flex;
  justify-content: center;
  align-items: center;
}

.status .box.check {
  border: 1rpx solid $theme-color;
}

.status .img {
  width: 28rpx;
  height: 28rpx;
  margin-right: 8rpx;
}

.status .txt {
  font-size: 28rpx;
  color: $theme-color;
  font-weight: 500;
}

.status .green {
  color: $common-color;
  icon {
    border-color: $common-color;
    height: 15rpx;
    width: 15rpx;
  }
}

.status .blue {
  color: $bluetip-color;
  icon {
    border-color: $bluetip-color;
    height: 15rpx;
    width: 15rpx;
  }
}

.status .red {
  color: $redtip-color;
  icon {
    border-color: $redtip-color;
    height: 15rpx;
    width: 15rpx;
  }
}

.status .tip {
  text-align: center;
  margin-top: 5rpx;
  font-size: 25rpx;
}

.quanpop {
  height: 85%;
}

.quanpop .infortitle {
  background: rgba(247, 106, 73, 0.12);
  color: $redtip-color;
  font-weight: bold;
  font-size: 24rpx;
  text-align: center;
  height: 64rpx;
  line-height: 64rpx;
}

.quanpop .quanlist {
  background: #ffff;
  padding: 24rpx;
}
.arrow-r {
  margin-left: 5rpx !important;
}
.no_text {
  font-size: 26rpx;
}
.nodata {
  margin-top: 250rpx;
}

.oitembar {
  padding: 38rpx $padlr_normal; //32rpx
  background-color: $bg-preblock;
  color: $text-lv4;

  .arrow-r {
    display: inline-block;
    margin-left: 10rpx;
    border-color: $text-lv4;
  }
}

</style>
