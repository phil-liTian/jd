<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="领取券"></mc-head>
    <!-- 主体内容 -->
    <view class="padb60 pagebottom190" :style="wrapStyle + ';'">
      <view v-if="quanListLength > 0">
        <image src="/@sources_i1/sp_mall/7046tf4a-80c1-45f1-b7c3-07c8db8697b6.png" mode="widthFix" class="apic"></image>
        <view class="quan-body">
          <mc-quan :customQuanData="customQuanData"></mc-quan>
        </view>
        <view class="fixb_btn">
          <button class="btn2" @click="gotoPage" :data-url="allHerf">全部领取</button>
        </view>
      </view>
      <view class="result" v-if="isShowNodata">
        <view class="infoendMain">
          <view class="infoend-top infoend-fail">
            <view class="infoend-top-img"></view>
            <view class="infoend-statu">{{ nodataText }}</view>
            <view class="infoend-tips">请联系商场工作人员</view>
          </view>
          <view class="result-foot">
            <button class="s_btn_lg font16" data-url="v/coupon/mycoupon/index" @click="gotoPage">去券包查看</button>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    components: {},
    data() {
      return {
        // 查询参数
        frozenID: '',
        guid: '',
        shopId: 0,

        // 领取结果页面路径
        allHerf: '',

        // 券组件数据对象
        customQuanData: {},
        // 券组件数据数量
        quanListLength: 0,
        // 无数据UI显示隐藏控制
        isShowNodata: false,
        // 无数据UI文案
        nodataText: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      const options = this.$Route.query
      this.frozenID = decodeURIComponent(options.id || 4208)
      this.guid = decodeURIComponent(options.guid || '951981e8f42a6f3c')
      this.shopId = this.$common.isNullOrEmpty(options.shopId) ? 0 : options.shopId
      this.allHerf = `v/coupon/mycoupon/getCouponListResult?id=${encodeURIComponent(this.frozenID)}&guid=${encodeURIComponent(this.guid)}&shopId=${this.shopId}`

      this.getListData()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    methods: {
      // 获取领取券列表
      async getListData() {
        const res = await this.$axios({
          url: 'a/catcoupon/API/mycoupon/ReceiveCouponList',
          data: {
            MallID: this.mid,
            ID: this.frozenID,
            GUID: this.guid,
          },
        })
        if (res.d) {
          var result = res.d
          if (result != null && result.RefCouponRecordList.length > 0) {
            const quanList = []
            const arr = []
            const curArr = result.RefCouponRecordList
            for (let j = 0, len = curArr.length; j < len; j++) {
              if (!arr.includes(curArr[j].PICMID)) {
                const TotalPutCount = curArr.filter((item) => item.PICMID === curArr[j].PICMID).reduce((accumulator, currentValue) => accumulator + currentValue.PutCount, 0)
                quanList.push({
                  ID: curArr[j].PICMID,
                  quanText: 'X' + TotalPutCount,
                })
                arr.push(curArr[j].PICMID)
              } else {
                continue
              }
            }

            this.quanListLength = result.RefCouponRecordList.length
            this.customQuanData = {
              quanList,
            }
          } else {
            this.isShowNodata = true
            this.nodataText = '优惠券已被领取！'
          }
        } else {
          this.isShowNodata = true
          this.nodataText = '哎呀，暂时没有可以领取的的券哦！'
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .apic {
    width: 750rpx;
  }
  .infoendMain {
    .infoend-top {
      padding-top: 150rpx;
      text-align: center;
      &.infoend-fail {
        .infoend-top-img {
          background: url('/@sources_res/mobile/css/1.0.0/images/handlefail-v3.png');
          background-size: 100% 100%;
        }
        .infoend-statu {
          color: $redtip-color;
        }
      }
      .infoend-top-img {
        width: 128rpx;
        height: 128rpx;
        border-radius: 70rpx;
        background: url('/@sources_res/mobile/css/1.0.0/images/handlesuc-v3.png');
        background-size: 100% 100%;
        margin: 0 auto;
        font-size: 100rpx;
      }
      .infoend-statu,
      .infoend-tips {
        text-align: center;
        width: 80%;
        margin: 30rpx auto 0;
      }
      .infoend-statu {
        font-size: $h3-font-size;
        color: $common-color;
      }
      .infoend-tips {
        margin-top: 20rpx;
        font-size: $h4-font-size;
        color: $gray-300;
        line-height: 40rpx;
      }
    }
  }
  .result-foot {
    .s_btn_lg {
      width: 310rpx;
      margin-top: 104rpx;
    }
  }

  .quan-body {
    padding: 24rpx $padlr_normal;
  }
</style>
