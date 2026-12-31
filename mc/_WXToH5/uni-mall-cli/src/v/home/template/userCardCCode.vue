<template name="userCardCCode">
  <!-- 会员卡 -->
  <view :style="'display:' + (datas == null ? 'none' : '') + ';margin-top:' + datas.MarginTop + 'px;'">
    <!-- 新人礼包 -->
    <view class="giftentry-line" v-if="(giftList && giftList.length) || (giftMemerberList && giftMemerberList.length)" :hidden="giftHide && giftMemerberHide"></view>
    <view v-if="giftList && giftList.length" :hidden="giftHide">
      <view class="giftentry dis_flex taL font14" :style="'background-color:' + datas.BgColor">
        <view class="uiconfont uicon-jiangli marr10" style="color: #f5a623"></view>
        <swiper class="giftentry-swiper box_flex" vertical="true" autoplay="true" circular="true" interval="6000" duration="3000">
          <block v-for="(item, idx) in giftList" :key="idx">
            <swiper-item class="giftentry-swiper-item" :catchtouchmove="true">
              <view class="giftentry-swiper-text" :data-url="item.url" @click="gotoPage" :style="'color:' + datas.FontColor">{{ item.GiftPackageName }}</view>
            </swiper-item>
          </block>
        </swiper>
        <view class="delbtn" :style="'color:' + datas.FontColor" @click="giftDel">×</view>
      </view>
    </view>
    <view v-if="giftMemerberList && giftMemerberList.length" :hidden="giftMemerberHide">
      <view class="giftentry dis_flex taL font14" :style="'background-color:' + datas.BgColor">
        <view class="uiconfont uicon-jiangli marr10" style="color: #f5a623"></view>
        <swiper class="giftentry-swiper box_flex" vertical="true" autoplay="true" circular="true" interval="6000" duration="3000">
          <block v-for="(item, idx) in giftMemerberList" :key="idx">
            <swiper-item class="giftentry-swiper-item" catchtouchmove="true">
              <view class="giftentry-swiper-text" :data-url="item.url" @click="gotoPage" :style="'color:' + datas.FontColor">{{ item.GiftPackageName }}</view>
            </swiper-item>
          </block>
        </swiper>
        <view class="delbtn" :style="'color:' + datas.FontColor" @click="giftMemerberDel">×</view>
      </view>
    </view>

    <!-- 开卡状态 -->
    <view>
      <!-- 已开通 -->
      <block v-if="userInfo && userInfo.SyncState == 2">
        <!-- 已开通，大卡模式 -->
        <block v-if="datas.UserCardStyle == 1 || datas.UserCardStyle == 3">
          <view class="viptips" :style="'background-color:' + datas.BgColor">
            <text class="font18" :style="'color:' + datas.FontColor">会员卡</text>
            <block v-if="datas.radiersUrl">
              <text class="viptips-em fr cor-99 font12" v-if="IsCardAutoUpgrade" :style="'color:' + datas.FontColor" :data-url="urlJson.raidersUrl" @click="gotoPage">查看升级攻略</text>
              <view class="icon-arrow-r"></view>
            </block>
          </view>
          <view class="vipcard-item" :style="'background-color:' + datas.BgColor">
            <view class="card-img" v-if="datas.UserCardStyle == 1 || datas.UserCardStyle == 3">
              <view style="background: url('https://i1.mallcoo.cn/sp_mall/71ucr34b-8619-438d-9dd5-94024c32d9ee.gif') 50% 50% / 80px no-repeat; padding: 32%; display: none"></view>
              <image class="img" :src="userInfo.CardPhoto" @click="getMallCard" data-type="1"></image>
            </view>
            <view class="card-inner" v-if="datas.UserCardStyle == 1">
              <view class="card-infor" :style="'color:' + datas.FontColor">No.{{ userInfo.CardNo }}</view>
              <view class="card-btns-group">
                <view v-if="userInfo.IsChangeMallCard" class="card-btns" :data-url="urlJson.ccUrl" @click="gotoPage">换卡</view>
                <view class="card-btns card-btns_active" @click="getMallCard" data-type="1"><view class="uiconfont uicon-erweima erweima"></view>会员码</view>
              </view>
            </view>
            <view class="card-hint cor-99" v-if="userInfo.CardUseDesc != null && datas.UserCardStyle == 1">{{ userInfo.CardUseDesc }}</view>
          </view>
        </block>
        <block v-else-if="datas.UserCardStyle == 2">
          <!-- 已开通，小卡模式 -->
          <view class="viptips" :style="'background-color:' + datas.BgColor">
            <text class="font18" :style="'color:' + datas.FontColor">会员卡</text>
            <block v-if="datas.radiersUrl">
              <text class="viptips-em fr cor-99 font12" :style="'color:' + datas.FontColor" :data-url="urlJson.raidersUrl" @click="gotoPage">等级数据每天早上8点更新</text>
              <view class="icon-arrow-r"></view>
            </block>
          </view>

          <view class="vipcard-item" :style="'background-color:' + datas.BgColor">
            <view class="card-inner">
              <view class="card-infor" :style="'color:' + datas.FontColor">No.{{ userInfo.CardNo }}</view>
              <view class="card-btns-group">
                <view v-if="userInfo.IsChangeMallCard" class="card-btns" :data-url="urlJson.ccUrl" @click="gotoPage">换卡</view>
                <view class="card-btns card-btns_active" @click="getMallCard" data-type="1"><view class="uiconfont uicon-erweima erweima"></view>会员码</view>
              </view>
            </view>
          </view>
        </block>
      </block>
      <block v-else-if="userInfo && userInfo.SyncState == 0">
        <!-- 用户信息卡（未开通0） -->
        <view class="viptips" :style="'background-color:' + datas.BgColor">
          <text class="font18" :style="'color:' + datas.FontColor">会员卡</text>
        </view>
        <view class="vipcard-item" :style="'background-color:' + datas.BgColor">
          <view class="card-inner">
            <view class="card-infor" :style="'color:' + datas.FontColor">未开通/关联会员卡</view>
            <view class="card-btns-group">
              <view v-if="userInfo && userInfo.IsChangeMallCard" class="card-btns" :data-url="urlJson.obcUrl" @click="gotoPage">关联</view>
              <view class="card-btns card-btns_active" :data-url="userInfo ? urlJson.obcUrl : urlJson.openCardUrl" @click="gotoPage">开通</view>
            </view>
          </view>
        </view>
      </block>
      <block v-else-if="userInfo && userInfo.SyncState == 1">
        <!-- 用户信息卡（开通中1） -->
        <view class="viptips" :style="'background-color:' + datas.BgColor">
          <text class="font18" :style="'color:' + datas.FontColor">会员卡</text>
          <text class="viptips-em fr fc_default font14" :style="'color:' + datas.FontColor">关联中</text>
        </view>
        <view class="vipcard-item" :style="'background-color:' + datas.BgColor">
          <view class="card-inner">
            <view class="card-infor" :style="'color:' + datas.FontColor">申请正在为您排队开通会员卡，预计十分钟后开卡成功，请稍后…</view>
            <view class="card-btns-group">
              <view class="card-btns card-btns_active" @click="refresh">{{ countdown }}</view>
            </view>
          </view>
        </view>
      </block>
      <block v-else-if="userInfo && userInfo.SyncState == 3">
        <!-- 用户信息卡（开通失败） -->
        <view class="viptips" :style="'background-color:' + datas.BgColor">
          <text class="font18" :style="'color:' + datas.FontColor">会员卡</text>
          <text class="viptips-em fr fc_default font14" :style="'color:' + datas.FontColor">开卡失败</text>
        </view>

        <view class="vipcard-item" :style="'background-color:' + datas.BgColor" v-if="userInfo.SyncMsg != null">
          <view class="card-inner">
            <view class="card-infor" :style="'color:' + datas.FontColor">很抱歉开卡失败，失败原因{{ userInfo.SyncMsg }}，请联系商场管理人员为您人工开卡，感谢理解</view>
            <view class="card-btns-group" hidden="true">
              <view class="card-btns card-btns_active" @click="reOpenCard">重试</view>
            </view>
          </view>
        </view>
      </block>
    </view>
    <userQrcode :hideCode="hideCode" @closeCode="closeCode"></userQrcode>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  import userQrcode from './userQRCCode.vue'
  export default {
    mixins: [mixinTemplate],
    computed: {
      ...mapGetters(['userInfo', 'urlJson', 'giftList', 'giftMemerberList']),
    },
    components: {
      userQrcode,
    },
    data() {
      return {
        intervalStarted: false,
        setTimeInterval: null,
        hideCode: true,
        giftHide: false,
        giftMemerberHide: false,
        countdown: '刷新',
        IsCardAutoUpgrade: false,
      }
    },
    created() {
      if (this.token) {
        this.getMemberGradeSetting()
      }
    },
    watch: {
      userInfo(val) {
        console.log(val)
      }
    },
    methods: {
      async getMemberGradeSetting() {
        const res = await this.$axios({
          url: 'api/user/user/GetMemberGradeSetting',
          data: {
            MallId: this.$store.getters.mid,
          },
        })
        if (res && res.m === 1 && res.d) {
          this.IsCardAutoUpgrade = res.d.IsCardAutoUpgrade
        }
      },
      giftDel() {
        this.giftHide = true
      },
      giftMemerberDel() {
        this.giftMemerberHide = true
      },
      getMallCard() {
        this.hideCode = false
      },
      closeCode() {
        this.hideCode = true
      },
      //重新绑卡
      reOpenCard() {
        const syncErrCode = this.userInfo.syncErrCode
        const isNotFillFieldForReCreateMallCard = this.userInfo.isNotFillFieldForReCreateMallCard

        if (syncErrCode == 7) {
          //开卡超时
        } else {
          if (isNotFillFieldForReCreateMallCard) {
            //如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面
          } else {
            const redirect = this.$store.getters.domain + 'v/user/' + this.$store.getters.mid + '/center'
            const reOpenCardUrl = this.$store.getters.domain + 'a/user/' + this.$store.getters.mid + '/reopencard?redirectUrl=' + encodeURIComponent(redirect)
            this.$common.goRoutePage({ url: reOpenCardUrl })
          }
        }
      },

      //刷新会员卡
      refresh() {
        const intervalStarted = this.intervalStarted

        if (intervalStarted) {
          return
        }

        this.intervalStarted = true
        this.getUserAndMallCard()
        let time = 30
        const setTimeInterval = setInterval(() => {
          this.countdown = time + 's'
          time--

          if (time <= 0) {
            clearInterval(this.setTimeInterval)
            this.countdown = '刷新'
            this.intervalStarted = false
          }
        }, 1000)
        this.setTimeInterval = setTimeInterval
      },
      async getUserAndMallCard(isRefresh) {
        const _this = this
        const res = await _this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data: {
            MallId: _this.$store.getters.mid,
          },
        })
        if (res && res.d) {
          const info = res.d

          if (info.Bonus > 9999) {
            info.Bonus2 = info.Bonus > 1000000 ? '100w+' : parseInt((info.Bonus / 10000) * 10) / 10 + 'w'
          } else {
            info.Bonus2 = info.Bonus
          }

          let sex = ''

          if (info.Gender == 1) {
            sex = '男士'
          } else if (info.Gender == 2) {
            sex = '女士'
          }

          const userinfoUrl = 'v/user/info/index'

          const noticelistUrl = 'v/user/message/index/index'

          const favourlistUrl = 'v/shop/FavouriteList/FavouriteList'

          const avatar = info.Avatar
          info.Sex = sex

          if (!_this.$common.isNullOrEmpty(avatar) && _this.token) {
            info.mAvatar = 'background-image:url(' + _this.$common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')
            ;+')'
          } else {
            info.mAvatar = 'background-image:url(https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg)'
          }

          info.userinfoUrl = userinfoUrl
          info.noticelistUrl = noticelistUrl
          info.favourlistUrl = favourlistUrl

          if (info.SyncState == 2) {
            //会员卡图片
            let imgUserCard = info.CardPhoto

            if (!_this.$common.isNullOrEmpty(imgUserCard)) {
              imgUserCard = _this.$common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
            } else {
              imgUserCard = _this.$common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
            }

            info.CardPhoto = imgUserCard //会员卡号

            const cardNo = info.CardNo
            const cardnoArr = cardNo.split('')
            let cardnoformat = ''

            for (let i = 0; i < cardnoArr.length; i++) {
              if ((i + 1) % 4 != 0) {
                if (cardnoArr.length > i) {
                  cardnoformat += cardnoArr[i]
                }
              } else {
                if (cardnoArr.length > i) {
                  cardnoformat += cardnoArr[i] + ' '
                }
              }
            }

            info.CardNo = cardnoformat
            var redirect = 'v/home/user/index'
            _this.$store.dispatch('userCard/setUrlJson', {
              ccUrl: `/v/user/obc/changecard?redirectUrl=${encodeURIComponent(redirect)}`,
            })
          }

          if (isRefresh && _this.datas.UserInfo) {
            info.CardTitle = _this.datas.UserInfo.CardTitle
            info.Bonus = _this.datas.UserInfo.Bonus
          }

          if (_this.datas.UserInfoStyle == 5) {
            if (_this.datas.HasCardBg && _this.datas.UserInfo.CardPhoto) {
              //使用卡片的背景
              _this.datas.bg5 = 'background-image:url(' + _this.datas.UserInfo.CardPhoto + ')'
            } else if (_this.datas._UserInfoBgPhotoUrl) {
              _this.datas.bg5 = 'background-image:url(' + _this.datas._UserInfoBgPhotoUrl + ')'
            } else if (_this.datas.BgColor) {
              _this.datas.bg5 = 'background-color:' + _this.datas.BgColor
            } else {
              _this.datas.bg5 = ''
            }
          }

          _this.$store.dispatch('userCard/setUserInfo', info)
        }
      },
    },
  }
</script>

<style lang="scss">
  @import '@/v/home/assets/css/user.scss';

  .erweima {
    font-size: 22rpx !important;
    display: inline-block;
    line-height: 62rpx;
    vertical-align: bottom;
  }
</style>
