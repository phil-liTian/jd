<template>
  <view>
    <mc-head :title="title"></mc-head>
    <view class="wrap padb60" :style="wrapStyle">
      <view class="carditems">
        <view v-for="(item, index) in thirdCardList" :key="index" class="item" :class="selCardNo === item.CardNO ? 'cur' : ''" :data-cardno="item.CardNO" :data-index="index" @click="bindChooseCard">
          <view class="cinner">
            <view class="cardtype">{{ item.CardTitle }}</view>
            <view class="inner">
              <image class="img" :src="item.CardPhoto"></image>
              <view class="uiconfont uicon-duihao"></view>
            </view>
            <view class="cardno">{{ item.CardNO }}</view>
          </view>
        </view>
      </view>
      <view class="fixb_btn">
        <button class="btn2" @tap="submit">提交</button>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        selCardNo: '',
        List: [],
        thirdCardList: [],
        cardSelectedIndex: 0,
        refID: 0,
      }
    },

    computed: {
      ...mapGetters(['mobile']),
    },
    async onLoad() {
      this.getMallCardSetting()
      this.getCardList()
    },
    methods: {
      async submit() {
        const cardList = this.List[this.cardSelectedIndex]
        const mcSetting = JSON.stringify(cardList)
        const res = await this.$axios({
          url: 'api/user/user/ChangeCard',
          data: {
            MallID: this.mid,
            Mobile: this.mobile,
            SNSType: this.$store.state.base.snsType,
            mcSetting,
            RefID: this.refID,
            DataSource: this.$store.state.base.userDataSource,
          },
        })
        if (res.m === 1) {
          this.$common.goRoutePage({ url: '/v/home/user/index', routeType: 'replaceAll' })
        } else {
          this.$common.showToast(res.e)
        }
      },
      // 获取线下卡列表
      async getCardList() {
        const res = await this.$axios({
          url: 'api/user/MallCard/GetThirdList',
          data: {
            MallID: this.mid,
            Mobile: this.mobile,
            BindSearchType: 1,
          },
        })
        //存在,显示卡相关信息
        if (res.m === 1) {
          const cardList = res.d?.ThirdCardList
          const List = (this.List = JSON.parse(res.d.OVList))
          var thirdList = []
          for (const card of cardList) {
            card.CardPhoto = this.$common.formatImgUrl(card.CardPhoto, 750, 0, 3)
            thirdList.push(card)
          }
          this.selCardNo = List[0].CardNo
          this.refID = List[0].RefID
          this.thirdCardList = thirdList
        } else {
          this.$common.showToast('没有找到会员卡，请联系商场客服人员处理~')
        }
      },
      // 获取配置
      async getMallCardSetting() {
        const res = await this.$axios({
          url: 'api/user/mallcardsetting/GetForOpenCard',
          data: {
            MallID: this.mid,
            BindSearchType: 1,
          },
        })
        if (res.m === 1) {
          const { IsChangeMallCard } = res.d
          if (!IsChangeMallCard) {
            this.$common.showToast('会员卡换卡按钮未打开')
          }
        } else {
          this.$common.showToast(res.e)
        }
      },

      //选择卡
      bindChooseCard: function (e) {
        this.cardSelectedIndex = e.currentTarget.dataset.index
        this.selCardNo = e.currentTarget.dataset.cardno
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .fixb_btn {
    background: #fff;
  }
  // 卡列表
  .carditems {
    padding: 32rpx $padlr_normal 0;
    .item {
      position: relative;
      margin-bottom: 32rpx;
      box-shadow: 0 4rpx 64rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx;

      .inner {
        position: relative;
        margin: 32rpx 0 16rpx;
      }
      .img {
        width: 432rpx;
        height: 256rpx;
        border-radius: 16rpx;
      }
      .uicon-duihao {
        display: none;
        position: absolute;
        right: 54rpx;
        top: 50%;
        transform: translate(0, -50%);
        &::before {
          font-size: 48rpx;
          color: $theme-color;
        }
      }
      .cardtype {
        font-size: 36rpx;
        color: #444;
      }
      .cardno {
        width: 432rpx;
        text-align: center;
        font-size: 24rpx;
        color: #666;
      }
      .cinner {
        position: relative;
        z-index: 1;
        background: $white;
        padding: 32rpx;
        border-radius: 16rpx;
      }
      &.cur {
        box-shadow: none;
        border-radius: 12rpx;
        &::after {
          content: '';
          position: absolute;
          top: -4rpx;
          left: -4rpx;
          right: -4rpx;
          bottom: -4rpx;
          background: $btn-bg;
          border-radius: 16rpx;
          z-index: 0;
        }
        .uicon-duihao {
          display: block;
        }
      }
    }
  }
</style>
