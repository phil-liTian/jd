<template>
  <view>
    <view class="pm-c-content" v-if="!hideComponent">
      <view class="pm-c-inner" v-if="MemberPlusStatus === 2 || MemberPlusStatus === 3 || MemberPlusStatus === 5 || MemberPlusStatus === 6">
        <template v-if="style === 1">
          <view class="pm-c-card card1" :style="{ color: FontColor, backgroundImage: `url(${CardLevelPhoto})` }">
            <image class="right-icon" :src="InterestsImg" mode="widthFix" @tap="gotoPage" :data-url="privilegeurl" />
            <view class="c-t">
              <view class="c-t-l">
                <view class="ctl-a">
                  <image class="_avatar-icon" :src="avatarIcon" mode="widthFix" v-if="MemberPlusStatus === 2 || MemberPlusStatus === 5" />
                  <image class="_avatar" :src="Avatar" />
                </view>
              </view>
              <view class="c-t-r" :style="{ color: FontColor }" v-if="MemberPlusStatus === 5">
                <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
                <view class="ctr-t">{{ CardLevelName }} {{ EnableTime }}生效</view>
              </view>
              <view class="c-t-r" :style="{ color: FontColor }" v-else-if="MemberPlusStatus === 2">
                <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
                <view class="ctr-t">{{ CardLevelName }} {{ ExpiryTime }}过期</view>
              </view>
              <view class="c-t-r overtime-color" :style="{ color: FontColor }" v-else-if="MemberPlusStatus === 3">
                <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
                <view class="ctr-t">已过期</view>
              </view>
              <view class="c-t-r overtime-color" :style="{ color: FontColor }" v-else>
                <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
                <view class="ctr-t">已失效</view>
              </view>
            </view>
            <view class="c-b">
              <view class="c-b-l" :class="{ _hidden: (MemberPlusStatus !== 2 && MemberPlusStatus !== 3 && MemberPlusStatus !== 6) || !IncomeVisible }">
                <view class="cbl-t">累计已省（元）<view class="r-sw" :style="{ 'border-left-color': FontColor }"></view></view>
                <view class="cbl-b" :style="{ color: PriceColor }">{{ TotalCost }}</view>
              </view>
              <view class="c-b-r">
                <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">{{ MemberPlusStatus === 2 || MemberPlusStatus === 5 ? '立即续费' : '立即激活' }}</view>
              </view>
            </view>
          </view>
        </template>
        <template v-if="style === 2">
          <view class="c-t c-head">
            <view class="c-t-l">
              <view class="ctl-a">
                <image class="_avatar-icon" :src="avatarIcon" mode="widthFix" v-if="MemberPlusStatus === 2 || MemberPlusStatus === 5" />
                <image class="_avatar" :src="Avatar" />
              </view>
            </view>
            <view class="c-t-r" :style="{ color: FontColor }" v-if="MemberPlusStatus === 5">
              <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
              <view class="ctr-t">{{ CardLevelName }} {{ EnableTime }}生效</view>
            </view>
            <view class="c-t-r" :style="{ color: MemberFontColor }" v-else-if="MemberPlusStatus === 2">
              <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
              <view class="ctr-t">{{ CardLevelName }} {{ ExpiryTime }}过期</view>
            </view>
            <view class="c-t-r overtime-color" :style="{ color: MemberFontColor }" v-else-if="MemberPlusStatus === 3">
              <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
              <view class="ctr-t">已过期</view>
            </view>
            <view class="c-t-r overtime-color" :style="{ color: MemberFontColor }" v-else>
              <view class="ctr-n">{{ NickName }} <image class="_icon" :src="Icon" /></view>
              <view class="ctr-t">已失效</view>
            </view>
          </view>
          <view class="pm-c-card card2" :style="{ color: FontColor, 'background-image': `url(${CardLevelPhoto})` }">
            <view class="c-t">{{ CardLevelName }}</view>
            <view class="c-m" :class="{ _hidden: (MemberPlusStatus !== 2 && MemberPlusStatus !== 3 && MemberPlusStatus !== 6) || !IncomeVisible }"
              >已累计为您节省<view class="cm-b" :style="{ color: PriceColor }">￥{{ TotalCost }}</view></view
            >
            <view class="c-b">
              <view class="c-b-l">
                <view class="cbl-t with_img" @tap="gotoPage" :data-url="privilegeurl">查看权益记录 <view class="r-sw" :style="{ 'border-left-color': FontColor, 'margin-left': '5px' }"></view> </view>
              </view>
              <view class="c-b-r">
                <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">{{ MemberPlusStatus === 2 || MemberPlusStatus === 5 ? '立即续费' : '立即激活' }}</view>
              </view>
            </view>
          </view>
        </template>
      </view>
      <view class="pm-c-inner" v-if="MemberPlusStatus === 1 && CardLevelShortList.length > 1">
        <template v-if="style === 1">
          <swiper class="pm-c-s" next-margin="50rpx" @change="changeHandle">
            <swiper-item class="pm-c-si" v-for="item in CardLevelShortList" :item-id="item.ID" :key="item.ID">
              <view class="pm-c-card card2" :style="{ color: FontColor, 'background-image': `url(${item.photo})` }">
                <view>
                  <view class="c-t">{{ item.CardLevelName }}</view>
                  <view class="c-m">开通{{ item.CardLevelName }}专享权益</view>
                </view>
                <view class="c-b">
                  <view class="c-b-l" :class="{ _hidden: item.EstSavedMoney <= 0 }">
                    <view class="cbl-t">一年预计可省</view>
                    <view class="cbl-b" :style="{ color: PriceColor, 'font-size': '48rpx', 'ling-height': '66rpx' }">￥{{ item.EstSavedMoney }}</view>
                  </view>
                  <view class="c-b-r">
                    <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">立即开通</view>
                  </view>
                </view>
              </view>
            </swiper-item>
          </swiper>
        </template>
        <template v-if="style === 2">
          <view class="c-t c-head" style="margin-bottom: 0">
            <view class="c-t-l">
              <view class="ctl-a">
                <image class="_avatar-icon" :src="avatarIcon" mode="widthFix" />
                <image class="_avatar" :src="Avatar" />
              </view>
            </view>
            <view class="c-t-r" :style="{ color: MemberFontColor }">
              <view class="ctr-n">{{ NickName }}</view>
            </view>
          </view>
          <swiper class="pm-c-s" next-margin="50rpx" @change="changeHandle">
            <swiper-item class="pm-c-si" v-for="item in CardLevelShortList" :item-id="item.ID" :key="item.ID">
              <view class="pm-c-card card2" :style="{ color: FontColor, 'background-image': `url(${item.photo})` }">
                <view>
                  <view class="c-t">{{ item.CardLevelName }}</view>
                  <view class="c-m">开通{{ item.CardLevelName }}专享权益</view>
                </view>
                <view class="c-b">
                  <view class="c-b-l" :class="{ _hidden: item.EstSavedMoney <= 0 }">
                    <view class="cbl-t">一年预计可省</view>
                    <view class="cbl-b" :style="{ color: PriceColor, 'font-size': '48rpx' }">￥{{ item.EstSavedMoney }}</view>
                  </view>
                  <view class="c-b-r">
                    <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">立即开通</view>
                  </view>
                </view>
              </view>
            </swiper-item>
          </swiper>
        </template>
      </view>
      <view class="pm-c-inner" v-if="MemberPlusStatus === 1 && CardLevelShortList.length === 1">
        <template v-if="style === 1">
          <view class="pm-c-s">
            <view class="pm-c-si" v-for="(item, index) in CardLevelShortList" :key="index">
              <view class="pm-c-card card2 card3" :style="{ color: FontColor, 'background-image': `url(${item.photo})` }">
                <view>
                  <view class="c-t">{{ item.CardLevelName }}</view>
                  <view class="c-m">开通{{ item.CardLevelName }}专享权益</view>
                </view>
                <view class="c-b">
                  <view class="c-b-l" :class="{ _hidden: item.EstSavedMoney <= 0 }">
                    <view class="cbl-t">一年预计可省</view>
                    <view class="cbl-b" :style="{ color: PriceColor }">￥{{ item.EstSavedMoney }}</view>
                  </view>
                  <view class="c-b-r">
                    <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">立即开通</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </template>
        <template v-if="style === 2">
          <view class="c-t c-head" style="margin-bottom: 0">
            <view class="c-t-l">
              <view class="ctl-a">
                <image class="_avatar-icon" :src="avatarIcon" mode="widthFix" />
                <image class="_avatar" :src="Avatar" />
              </view>
            </view>
            <view class="c-t-r" :style="{ color: MemberFontColor }">
              <view class="ctr-n">{{ NickName }}</view>
            </view>
          </view>
          <view class="pm-c-s">
            <view class="pm-c-si" v-for="item in CardLevelShortList" :item-id="item.ID" :key="item.ID">
              <view class="pm-c-card card2 card3" :style="{ color: FontColor, 'background-image': `url(${item.photo})` }">
                <view>
                  <view class="c-t">{{ item.CardLevelName }}</view>
                  <view class="c-m">开通{{ item.CardLevelName }}专享权益</view>
                </view>
                <view class="c-b">
                  <view class="c-b-l" :class="{ _hidden: item.EstSavedMoney <= 0 }">
                    <view class="cbl-t">一年预计可省</view>
                    <view class="cbl-b" :style="{ color: PriceColor }">￥{{ item.EstSavedMoney }}</view>
                  </view>
                  <view class="c-b-r">
                    <view class="cbr-btn" :style="{ color: BtnFontColor, 'background-color': BtnBgColor }" @tap="gotoPage" :data-url="joinMemberurl">立即开通</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </template>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapState, mapGetters } from 'vuex'
  export default {
    data() {
      return {
        style: 1,
        MemberPlusStatus: '',
        avatarIcon: '',
        InterestsImg: '',
        BtnFontColor: '',
        FontColor: '',
        TitleColor: '',
        PriceColor: '',
        MemberFontColor: '',
        BtnBgColor: '',
        NickName: '',
        Avatar: 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
        CardLevelShortList: [],
        joinMemberurl: '',
        redeemCode: '',
        CardLevelName: '',
        ExpiryTime: '',
        EnableTime: '',
        EstSavedMoney: '',
        privilegeurl: '',
        TotalCost: 0,
        Icon: '',
        CardLevelPhoto: '',
        cardBg: '',
        r_icon: '',
        IncomeVisible: true,
        hideComponent: false,
        CanBuy: true,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
      ...mapState({}),
    },
    watch: {
      messages: {
        handler(val) {
          if (!val) return
          const datas = val.datas
          if (datas.InterestsImg) {
            datas.InterestsImg = this.$common.formatImgUrl(datas.InterestsImg, 130, 48, 1, 100, '_raw')
          }
          datas.style = datas.ChoiseStyle
          datas.cardBg =
          datas.ChoiseStyle === 1
              ? this.$common.formatImgUrl('sp_mall/7b/78/m1/f5-8e1b-4f37-ae4b-7d193869f131.png', 710, 420, 1, 80, '_row')
              : this.$common.formatImgUrl('sp_mall/71/77/ma/e8-3d90-40f5-9a8c-ed8c26336707.png', 710, 420, 1, 80, '_row')
          Object.assign(this.$data, datas)
          // this.triggerEvent('setTitleColor', val.TitleColorStyle)
        },
        immediate: true,
      },
    },
    mounted() {
      this.getInfo()
      this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm'
      this.redeemCode = this.domain + 'a/vip/' + this.mid + '/RedeemCode'
      this.privilegeurl = this.domain + 'a/vip/' + this.mid + '/Privilege/RecordList'
      this.avatarIcon = this.$common.formatImgUrl('sp_mall/795fm6c5-2e33-45a8-877a-dc1b17ac7cbc.png', 36, 36, 1, 100, '_raw')
      this.r_icon = this.$common.formatImgUrl('sp_mall/75/7d/tb/b3-3ee4-4a89-a3fe-b3fac19a3b8f.png', 12, 15, 1, 100, '_raw')
    },
    methods: {
      async getInfo() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/Get`,
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          const { NickName, Avatar, MemberPlusStatus, CardLevelShortList, CardLevelName = '', ExpiryTime, EstSavedMoney, TotalCost, Icon, CardLevelPhoto, CardLevelID, EnableTime, IncomeVisible, CanBuy } = res.d

          this.NickName = NickName
          this.Avatar = Avatar ? this.$common.formatImgUrl(Avatar, 40, 40, 1, 80) : 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          this.MemberPlusStatus = MemberPlusStatus
          this.CardLevelShortList =
            CardLevelShortList && CardLevelShortList.length
              ? CardLevelShortList.map((m) => {
                  if (m.Photo) {
                    m.photo = this.$common.formatImgUrl(m.Photo, 710, 420, 1, 80, '_row')
                  } else {
                    m.photo = this.cardBg
                  }
                  return m
                })
              : []
          this.CardLevelName = CardLevelName
          this.ExpiryTime = ExpiryTime
          this.EstSavedMoney = EstSavedMoney
          this.TotalCost = TotalCost
          this.Icon = Icon ? this.$common.formatImgUrl(Icon, 28, 28, 1, 80, '_row') : ''
          this.CardLevelPhoto = CardLevelPhoto ? this.$common.formatImgUrl(CardLevelPhoto, 710, 420, 1, 80, '_row') : this.cardBg
          this.EnableTime = EnableTime
          this.IncomeVisible = IncomeVisible
          this.hideComponent = false
          this.CanBuy = CanBuy
          if (CardLevelID) {
            this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm?paymemberID=' + CardLevelID
            this.$store.dispatch('headSideBar/setPayVipCardSwiper', { CardLevelID, CardLevelName })
          } else if (CardLevelShortList && CardLevelShortList.length) {
            this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm?paymemberID=' + CardLevelShortList[0].ID
            this.$store.dispatch('headSideBar/setPayVipCardSwiper', { CardLevelID: CardLevelShortList[0].ID, CardLevelName: CardLevelShortList[0].CardLevelName })
          } else if (MemberPlusStatus === 1 && (!CardLevelShortList || !CardLevelShortList.length)) {
            this.hideComponent = true
            this.$store.dispatch('headSideBar/setPayVipCardSwiper', { hideComponent: true })
          }
        }
      },
      gotoPage(e) {
        if (!this.CanBuy) {
          uni.showToast({
            title: '当前有退款正在处理，无法切换卡级',
            icon: 'none',
          })
          return
        }
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },
      changeHandle(e) {
        const item = this.CardLevelShortList[e.detail.current]
        this.joinMemberurl = this.domain + 'a/vip/' + this.mid + '/order/confirm?paymemberID=' + item.ID
        this.$store.dispatch('headSideBar/setPayVipCardSwiper', { CardLevelID: item.ID, CardLevelName: item.CardLevelName })
      },
    },
  }
</script>
<style lang="scss">
  .pm-c-content {
    padding: 32rpx 0;
    .pm-c-inner {
      ._hidden {
        visibility: hidden;
      }
      image {
        height: auto;
      }
      .c-t {
        display: flex;
        align-items: center;
        &.c-head {
          padding: 0 -150rpx;
          margin-bottom: 32rpx;
        }
        .ctl-a {
          width: 84rpx;
          height: 84rpx;
          position: relative;
          ._avatar {
            width: 84rpx;
            height: 84rpx;
            border-radius: 50%;
            border: 2rpx solid #e3c092;
            z-index: 1;
            position: relative;
          }
          ._avatar-icon {
            position: absolute;
            left: -8rpx;
            top: -8rpx;
            width: 36rpx;
          }
        }
        .c-t-r {
          padding-left: 20rpx;
          &.overtime-color {
            opacity: 0.7;
          }
        }
        .ctr-n {
          font-size: 32rpx;
          line-height: 36rpx;
          font-weight: 500;
        }
        ._icon {
          width: 28rpx;
          height: 28rpx;
        }
        .ctr-t {
          line-height: 28rpx;
          font-size: 20rpx;
          font-weight: 400;
          margin-top: 8rpx;
        }
      }
      .pm-c-card {
        width: 686rpx;
        height: 414rpx;
        border-radius: 30rpx;
        overflow: hidden;
        background-color: black;
        margin: 0 auto;
        position: relative;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        color: #e3c092;
        background-repeat: no-repeat;
        background-position: center;
        background-size: 100% 100%;
        &.card1 {
          padding: 78rpx 35rpx 78rpx 48rpx;
        }
        &.card2 {
          padding: 46rpx 35rpx 69rpx 48rpx;
          .c-t {
            font-size: 60rpx;
            font-weight: 600;
            line-height: 100rpx;
          }
          .c-m {
            line-height: 40rpx;
            font-weight: 400;
            font-size: 28rpx;
            margin-top: 10rpx;
          }
          .cm-b {
            display: inline-block;
            font-size: 32rpx;
            font-weight: 600;
            margin-left: 10rpx;
            font-family: DINAlternate-Bold;
          }
          .c-b {
            align-items: center;
          }
        }
        .right-icon {
          position: absolute;
          right: 0;
          top: 0;
          width: 130rpx;
        }
        .c-b {
          display: flex;
          justify-content: space-between;
          align-items: flex-end;
        }
        .cbl-t {
          font-size: 20rpx;
          line-height: 32rpx;
          &.with_img {
            display: flex;
            align-items: center;
          }
          .r-sw {
            display: inline-block;
            border-left: 10rpx solid #ffc798;
            height: 0;
            border-top: 6rpx solid transparent;
            border-bottom: 6rpx solid transparent;
          }
        }
        .cbl-b {
          line-height: 74rpx;
          font-size: 72rpx;
          font-weight: 700;
          font-family: DINAlternate-Bold;
        }
        .cbr-btn {
          width: 210rpx;
          height: 80rpx;
          background-color: #ffc798;
          border-radius: 40rpx;
          font-size: 32rpx;
          color: #222022;
          font-weight: 600;
          text-align: center;
          line-height: 80rpx;
        }
      }
      .pm-c-s {
        height: 414rpx;
        width: 100%;
        .pm-c-card {
          width: 617rpx;
          height: 373rpx;
          margin-left: 32rpx;
          margin-top: 32rpx;
          background-repeat: no-repeat;
          background-position: center;
          background-size: cover;
          &.card2 {
            padding: 39rpx 34rpx 67rpx 47rpx;
            .c-t {
              line-height: 60rpx;
              font-size: 48rpx;
            }
            .c-m {
              line-height: 33rpx;
              font-size: 24rpx;
            }
          }
          &.card3 {
            width: 686rpx;
            height: 414rpx;
          }
        }
      }
    }
  }
</style>
