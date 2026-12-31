/* eslint-disable vue/no-use-v-if-with-v-for */
<template>
  <view>
    <mc-head :title="memberData.Title" backgroundValue="transparent"></mc-head>
    <view class="vipright" :style="wrapStyle">
      <view>
        <!--提示条-->
        <view class="acmarquee" ref="loop" v-if="showMrquee">
          <mc-marquee @closeMarqueen="closeMarqueen" color="#ff6054" :showCloseIcon="showCloseIcon" size="24" backgroundColor="#2d333e" :hideMessageIcon="hideMessageIcon" marqueeType="4" :notice="memberData.looptext"> </mc-marquee>
        </view>
        <view class="pinner">
          <!--hd 隐藏三个按钮时加nonav-->
          <view :class="'envelope_box  ' + (memberData.PageMenuList == null || memberData.PageMenuList.length < 1 ? 'notabmenus' : '')">
            <view class="datahd">
              <view v-if="memberData.MemberPlusStatus != 1" @click="gotoPage" :data-url="memberData.privilegeurl" class="ptag">权益记录</view>
              <view class="inner dis_flex">
                <view class="hdpic">
                  <image :src="memberData.Avatar"></image>
                  <view v-if="memberData.MemberPlusStatus != 1" class="crownicon"></view>
                </view>
                <!-- 未加入时候 -->
                <view class="infor box_flex">
                  <view class="tit marb10">
                    <text class="font16 name">{{ memberData.NickName }}</text>
                    <image v-if="memberData.Icon != '' && memberData.MemberPlusStatus != 4" :src="memberData.Icon"></image>
                    <text v-if="memberData.MemberPlusStatus != 2 && memberData.MemberPlusStatus != 1" class="ctype marr10">{{ memberData.CardLevelName }}</text>
                  </view>
                  <view>
                    <text v-if="memberData.MemberPlusStatus == 2" class="ctype marr10">{{ memberData.CardLevelName }}</text>
                    <text v-if="memberData.MemberPlusStatus == 2" :class="memberData.memberClass">{{ memberData.memberStatus }}</text>
                    <text v-if="memberData.MemberPlusStatus == 1" @click="gotoPage" :data-url="memberData.joinMemberurl" class="vstate">马上加入超级会员</text>
                  </view>
                  <!--即将到期-->
                  <view v-if="memberData.MemberPlusStatus != 2" :class="memberData.memberClass">{{ memberData.memberStatus }}</view>
                </view>
                <view v-if="memberData.MemberPlusStatus == 1" @click="gotoPage" :data-url="memberData.joinMemberurl" class="fullbtn">立即加入</view>
                <!--立即续费-->
                <view class="hollowbtn" v-if="memberData.MemberPlusStatus == 2 && memberData.RebuyDayBeforeExpired > 0" @click="gotoPage" :data-url="memberData.joinMemberurl">立即续费</view>
                <view class="hollowbtn" v-if="memberData.MemberPlusStatus == 3" @click="gotoPage" :data-url="memberData.joinMemberurl">去激活</view>
              </view>
            </view>
            <!--配置按钮-->
            <view class="pnavbar">
              <view class="inner dis_flex" v-if="!!memberData.PageMenuList && memberData.PageMenuList.length">
                <view v-for="(item, index) in memberData.PageMenuList" :key="index" class="item" @click="gotoPage" :data-url="item.Url">
                  <image :src="item.PhotoUrl"></image>
                  <view class="name">{{ item.Name }}</view>
                </view>
              </view>
            </view>
            <view class="grandtotal" v-if="memberData.MemberPlusStatus == 2 && memberData.IncomeVisible" @click="gotoPage" :data-url="memberData.privilegeurl">
              已累计为您节省
              <text class="f_brown font12">¥{{ memberData.TotalCost }}</text>
              <text class="uiconfont uicon-tips"></text>
            </view>
            <!--斜坡样式-->
            <view class="emask"></view>
          </view>
          <view class="mpboxes">
            <!--大图滚动-->
            <swiper :indicator-dots="true" indicator-color="#ccc" indicator-active-color="#f5a623" :autoplay="autoplay" :circular="true" :interval="interval2" v-if="memberData.SlideShowList != null && memberData.SlideShowList.length > 0">
              <swiper-item class="swiper-item" v-for="(item, index) in memberData.SlideShowList" :key="index">
                <view class="slide-image">
                  <image :src="item.PhotoUrl" alt="banner" mode="widthFix" @click="gotoPage" :data-url="item.Url"></image>
                </view>
              </swiper-item>
            </swiper>

            <view class="mpquality" v-if="memberData.MemberPlusPrivilegeList != null && memberData.MemberPlusPrivilegeList.length > 0">
              <view class="tit">会员权益</view>
              <!--会员权益-->
              <view class="mequitys font14">
                <view class="list dis_flex">
                  <view v-for="(item, index) in memberData.MemberPlusPrivilegeList" :key="index" class="bar" @tap="gotoPage" :data-url="item.mppDetailUrl">
                    <image :src="item.Photo"></image>
                    <view class="name">{{ item.Name }}</view>
                  </view>
                </view>
                <view class="morerights">
                  <text>更多权益正在路上</text>
                </view>
              </view>
              <!--兑换码-->
              <!--详细介绍-->
            </view>
          </view>
          <!--兑换码-->
          <view v-if="memberData.IsShowRedeemIndex" @tap="gotoPage" :data-url="memberData.redeemCode" class="redembar">
            <view class="redemicon"></view>兑换码
            <view class="arrow-r"></view>
          </view>
          <!--详细介绍-->
          <view v-if="memberData.DetailUrl != ''" @tap="gotoPage" :data-url="memberData.DetailUrl" class="detwords">
            <view>详细介绍</view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        //滚动方向
        interval: 20,
        // 时间间隔
        memberData: {
          Title: '',
          looptext: '',
          MemberPlusStatus: 0,
          privilegeurl: '',
          Avatar: '',
          NickName: '',
          Icon: '',
          CardLevelName: '',
          memberStatus: '',
          memberClass: '',
          joinMemberurl: '',
          RebuyDayBeforeExpired: 0,
          PageMenuList: [],
          TotalCost: '',
          IncomeVisible: false,
          SlideShowList: [],
          MemberPlusPrivilegeList: [],
          redeemCode: '',
          IsShowRedeemIndex: false,
          DetailUrl: '',
        },
        autoplay: true,
        //是否自动切换
        interval2: 2000,
        hideMessageIcon: true,
        showMrquee: false,
        //切换间隔
      }
    },
    onLoad: function (options) {
      this.getdata()
    },
    methods: {
      closeMarqueen() {
        this.showMrquee = false
      },
      async getdata() {
        const postData = {
          MallID: this.$store.getters.mid,
        }
        uni.showLoading({
          title: '加载中',
        })
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/Get`,
          data: postData,
        })
        uni.hideLoading()
        if (res.m === 1) {
          if (res?.d) {
            const it = res.d
            const mpStatus = it.MemberPlusStatus
            const avatar = !this.$common.isNullOrEmpty(it.Avatar) && it.Avatar.indexOf('http://') == 0 ? it.Avatar : this.$common.formatImgUrl(it.Avatar, 100, 100, 3, 80, '_raw')
            it.Avatar = avatar
            it.privilegeurl = `/v/user/payvip/privilegerecordlist`
            it.userCenterUrl = `${this.$store.getters.domain}a/user/${it.MallID}/center`
            it.joinMemberurl = `/v/user/payvip/order`
            it.redeemCode = `/v/user/payvip/redeemcode` // 付费会员状态，1: 从未；2: 生效中；3: 已过期；4: 已冻结
            it.Icon = !this.$common.isNullOrEmpty(it.Icon) ? this.$common.formatImgUrl(it.Icon, 40, 40, 3, 80, 'jpg') : ''
            let memberStatus = ''
            let memberClass = ''
            this.showMrquee = false
            if (mpStatus == 2) {
              memberStatus = it.ExpiryTime + '到期'
              memberClass = 'vstate f_brown'
            } else if (mpStatus == 3) {
              memberStatus = it.ExpiryTime + '已过期'
              memberClass = 'vstate ctheme'
            } else if (mpStatus == 4) {
              memberStatus = it.ExpiryTime + '被冻结'
              memberClass = 'vstate ctheme'
              this.showMrquee = true
            }
            it.memberStatus = memberStatus
            it.memberClass = memberClass
            it.TotalCost = parseFloat(it.TotalCost).toFixed(2) //广告位
            if (it?.SlideShowList?.length) {
              it.SlideShowList.forEach((item) => {
                item.Url = !this.$common.isNullOrEmpty(item.Url) ? item.Url : ''
                item.PhotoUrl = this.$common.formatImgUrl(item.PhotoUrl, 750, 196, 4, 80, 'jpg')
              })
            } // 付费会员首页菜单
            if (it?.PageMenuList?.length) {
              it.PageMenuList.forEach((item) => {
                item.Url = !this.$common.isNullOrEmpty(item.Url) ? item.Url : ''
                item.PhotoUrl = this.$common.formatImgUrl(item.PhotoUrl, 40, 40, 1, 80, 'jpg')
              })
            } // 会员权益
            if (it?.MemberPlusPrivilegeList?.length) {
              it.MemberPlusPrivilegeList.forEach((item) => {
                item.Url = !this.$common.isNullOrEmpty(item.Url) ? item.Url : ''
                item.Photo = this.$common.formatImgUrl(item.Photo, 60, 60, 0, 80, 'jpg')
                let mppDetailUrl = ''
                if (mpStatus != 4) {
                  mppDetailUrl = this.$store.getters.domain + 'a/vip/' + this.$store.getters.mid + '/Privilege/Detail?id=' + item.ID

                  if (item.PageType == 2) {
                    mppDetailUrl = item.ThirdPageUrl
                  }
                }
                item.mppDetailUrl = mppDetailUrl
              })
            }
            it.DetailUrl = !this.$common.isNullOrEmpty(it.DetailUrl) ? it.DetailUrl : ''
            let looptext = ''
            if (mpStatus == 4) {
              looptext = `您的${it.Title}已被冻结，暂不可享受相关权益。如有疑问请联系商场客服人员!`
            }
            it.looptext = looptext
            this.memberData = it
          }
        } else {
          this.$common.showToast(res?.e)
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: url(https://i1.mallcoo.cn/sp_mall/72u0rb35-e0ed-4905-96f9-9f82d2597e32.jpg) no-repeat;
    background-color: #000 !important;
    background-size: 100% auto;
    background-attachment: fixed;
    min-height: 100vh;
  }
</style>
<style lang="scss">
  .navbar .mc-head-title {
    color: $white;
  }
  .capsule .img,
  .capsule-single .img {
    opacity: 0.6;
  }
  .acmarquee {
    margin: 0 24rpx;
    z-index: 100;
    width: calc(100% - 24px);
    background: #2d333e; // rgba(0, 0, 0, 0.1);
    box-shadow: 0 4px 16rpx 0 rgba(0, 0, 0, 0.04);
    border-radius: 16rpx;
    padding: 0rpx 24rpx;
  }
  .vipright .flm-prot .inner {
    width: 100%;
    overflow: hidden;
  }
  .vipright .flm-prot .uiconfont {
    vertical-align: top;
    margin-top: -6rpx;
    color: #ff6054;
    font-size: 30rpx;
    margin-right: 16rpx;
  }
  .vipright .flm-prot .inner,
  .vipright .flm-prot .inner text {
    display: inline-block;
  }

  .vipright .datahd .inner {
    padding: 48rpx 24rpx 120rpx !important;
    position: relative;
  }
  .vipright .hdpic {
    border: 1rpx #cba472 solid;
    width: 76rpx;
    height: 76rpx;
    position: relative;
    border-radius: 100%;
  }
  .vipright .hdpic image {
    width: 74rpx;
    height: 74rpx;
    overflow: hidden;
    border-radius: 100%;
  }
  .vipright .hdpic .crownicon {
    position: absolute;
    top: -12rpx;
    left: -12rpx;
    z-index: 1;
    width: 30rpx;
    height: 30rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/75ufred0-d913-4576-9cf6-c2adeb0f5b36.png) no-repeat 0 -68rpx;
    background-size: 130rpx auto;
  }
  .vipright .pinner {
    padding: 24rpx 32rpx;
  }
  .vipright .flm-prot {
    opacity: 0.8;
    background-color: #2d333e;
    padding: 24rpx 0 24rpx 24rpx;
    width: 100%;
    overflow: hidden;
    white-space: nowrap;
  }
  .vipright .datahd {
    z-index: 1;
    margin: 0 20rpx;
    height: auto;
    background-image: linear-gradient(44deg, #0b0e10 0%, #1e252a 72%, #182229 100%);
    border-radius: 16rpx;
    position: relative;
    bottom: -40rpx;
  }
  .vipright .datahd:before {
    content: '';
    position: absolute;
    right: 0;
    top: 0;
    width: 350rpx;
    height: 240rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/7bu6ra56-eb2d-42c7-a950-b9384dfbd519.png) no-repeat 100% 0;
    background-size: 100% auto;
  }
  .vipright .infor .ctype {
    border-radius: 16rpx;
    color: #cfab7d;
    text-align: center;
    padding: 4rpx 10rpx;
    font-weight: bold;
    display: inline-block;
    min-width: 80rpx;
    border: 1rpx #cfab7d solid;
    font-size: 20rpx;
  }
  .vipright .infor .tit {
    width: 90%;
    word-break: break-all;
    margin-bottom: 6rpx;
  }
  .vipright .infor .tit image {
    width: 28rpx;
    height: 28rpx;
  }
  .vipright .datahd .vstate {
    color: #f76a49;
    margin-top: 10rpx;
    font-size: 20rpx;
  }
  .vipright .datahd .ptag {
    z-index: 10;
    display: block;
    text-indent: 20rpx;
    color: #e7bd89;
    border-top-right-radius: 8rpx;
    position: absolute;
    top: 0;
    right: 0;
    width: 130rpx;
    line-height: 48rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/75ufred0-d913-4576-9cf6-c2adeb0f5b36.png) no-repeat;
    background-position: 0 0;
    background-size: 100% auto;
  }
  .vipright .infor {
    margin-left: 18rpx;
    max-width: 60%;
  }
  .vipright .infor .name {
    margin-right: 12rpx;
    color: #cba472;
    display: inline-block;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
    max-width: 73%;
  }
  .marquee_text {
    position: relative;
  }

  .vipright .datahd .inner .flag {
    content: '';
    position: absolute;
    right: 0;
    top: 40rpx;
    width: 162rpx;
    height: 58rpx;
    line-height: 58rpx;
    color: #afa496;
    padding-left: 16rpx;
    font-size: 28rpx;
    text-align: center;
    background: url(https://i1.mallcoo.cn/sp_mall/72u2rd09-7a60-460c-9f19-8e2729cc8a57.png) no-repeat 0 -152rpx;
    background-size: 162px auto;
  }
  .vipright .datahd .time {
    margin-top: 10rpx;
  }
  .vipright .datahd .hollowbtn,
  .vipright .datahd .fullbtn {
    display: flex;
    justify-content: center;
    align-items: center;
    font-size: 20rpx;
    border-radius: 100rpx;
    font-weight: bold;
    width: 120rpx;
    padding: 10rpx 0;
    border: 2rpx solid;
    text-align: center;
  }
  .vipright .datahd .hollowbtn {
    color: #cba472;
    border-color: #cba472;
  }
  .vipright .datahd .fullbtn {
    color: #ff6054;
    border-color: #ff6054;
  }
  .vipright .datahd .savebox {
    position: absolute;
    left: 50%;
    bottom: 0;
    background: url(https://i1.mallcoo.cn/sp_mall/74u2r3fe-027d-4e02-91cf-a585c6a659bb.png) no-repeat;
    background-size: 100% auto;
    width: 622rpx;
    height: 78rpx;
    line-height: 84rpx;
    font-size: 28rpx;
    transform: translate(-50%, 0);
    text-align: center;
    color: #afa496;
  }
  .vipright .datahd .savebox em {
    color: #cba472;
    font-weight: bold;
    font-size: 32rpx;
    margin-left: 10rpx;
  }
  .vipright .datahd .savebox i:before {
    font-size: 24rpx;
    color: #afa496;
    margin-left: 10rpx;
    vertical-align: top;
  }

  .envelope_box {
    position: relative;
    margin-bottom: 172rpx;
    margin-top: -40rpx;
  }
  .envelope_box:before {
    display: block;
    content: '';
    width: 100%;
    height: 160rpx;
    position: absolute;
    bottom: -92rpx;
    background: #21252e;
    border-radius: 16rpx;
  }
  .envelope_box .emask {
    z-index: 2;
    display: block;
    content: '';
    position: absolute;
    right: 0;
    left: 0;
    bottom: -172rpx;
    border-radius: 0 0 16rpx 16rpx;
    width: 100%;
    height: 160rpx;
    background: #2d333e;
  }
  .envelope_box .emask:after {
    content: '';
    display: block;
    position: absolute;
    top: -76rpx;
    left: 0;
    width: 100%;
    height: 80rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/7cu3r38f-d631-429d-93da-60591d3427ea.png) no-repeat;
    background-size: 100% 100%;
  }
  .pnavbar {
    position: absolute;
    bottom: -146rpx;
    left: 0;
    right: 0;
    z-index: 3;
  }
  .pnavbar .inner {
    height: 120rpx;
    overflow-x: scroll;
    overflow-y: hidden;
    -webkit-overflow-scrolling: touch;
    width: 100%;
  }
  .pnavbar .item {
    flex: 1;
    color: #cba472;
    text-align: center;
    padding: 0 16rpx;
  }
  .pnavbar .item .name {
    margin-top: 12rpx;
    font-size: 20rpx;
    white-space: nowrap;
  }
  .pnavbar image {
    width: 80rpx;
    height: 80rpx;
  }
  .envelope_box.nonav {
    margin-bottom: 40rpx;
  }
  .envelope_box.nonav:before {
    bottom: -18rpx;
    height: 100rpx;
  }
  .envelope_box.nonav .emask {
    height: 0;
    bottom: -90rpx;
  }
  .envelope_box.nonav .emask:after {
    top: -150rpx;
  }
  .envelope_box.nonav .datahd .inner {
    padding-bottom: 106rpx !important;
  }
  .envelope_box.nonav .pnavbar {
    display: none;
  }
  .notabmenus {
    margin-bottom: 92rpx;
  }
  .notabmenus .emask {
    height: 80rpx;
    bottom: -92rpx;
  }

  .mpboxes {
    text-align: center;
    color: #cfab7d;
    font-size: 32rpx;
    padding-top: 12rpx;
    .mpboxswiper {
      position: relative;
      width: 100%;
      height: 200rpx;
      margin: 0 auto;
    }
  }
  .mpboxes .tit {
    padding: 26rpx 0;
    font-weight: bold;
  }
  .mpboxes .tit:before,
  .mpboxes .tit:after {
    content: '';
    width: 56rpx;
    height: 30rpx;
    display: inline-block;
    background: url(https://i1.mallcoo.cn/sp_mall/75ufred0-d913-4576-9cf6-c2adeb0f5b36.png) no-repeat -76rpx -66rpx;
    background-size: 130rpx auto;
  }
  .mpboxes .swiper-container {
    padding-top: 24rpx;
  }
  .mpboxes .swiper-slide image {
    height: 196rpx;
  }
  .morerights {
    top: 20rpx;
    padding: 0 24rpx;
    position: relative;
    text-align: center;
    color: #999;
    font-size: 20rpx;
  }
  .morerights > text {
    background: #2d333e;
    color: #000;
    padding: 0 20rpx;
    position: relative;
    z-index: 1;
  }
  .morerights:before {
    content: '';
    position: relative;
    top: 14rpx;
    left: 0;
    right: 0;
    display: block;
    width: 100%;
    height: 2rpx;
    background-color: #000;
  }

  .redembar {
    background-color: #2d333e;
    border-radius: 16rpx;
    padding: 34rpx 24rpx;
    margin-top: 30rpx;
    color: #cfab7d;
    font-size: 28rpx;
  }
  .redembar .arrow-r {
    float: right;
    // display: inline-block;
    border-color: #cfab7d;
    margin-top: 6rpx;
  }
  .detwords {
    text-align: center;
    margin: 100rpx 0;
    padding: 0 100rpx;
  }
  .detwords > view {
    display: inline-block;
    background-color: #000;
    position: relative;
    z-index: 1;
    padding: 0 20rpx;
    color: #cfab7d;
  }
  .detwords:before {
    display: block;
    content: '';
    z-index: 0;
    width: 100%;
    height: 2rpx;
    background-color: #2d333e;
    font-size: 24rpx;
    position: relative;
    top: 16rpx;
  }
  .redemicon {
    display: inline-block;
    width: 24rpx;
    height: 24rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/75ufred0-d913-4576-9cf6-c2adeb0f5b36.png) no-repeat -42rpx -76rpx;
    background-size: 130rpx auto;
    margin-right: 20rpx;
  }
  .grandtotal {
    color: #afa496;
    position: absolute;
    left: 48rpx;
    bottom: 30rpx;
    font-size: 20rpx;
    z-index: 3;
    .uiconfont {
      color: #afa496;
      font-size: 24rpx;
      margin-left: 10rpx;
      vertical-align: top;
    }
  }

  .mequitys {
    background-color: #2d333e;
    border-radius: 16rpx;
    padding: 0 24rpx 60rpx;
  }
  .mequitys .list {
    padding: 36rpx 0 12rpx;
    flex-wrap: wrap;
  }
  .mequitys .list .bar {
    text-align: center;
    width: 33.333%;
    padding: 20rpx 0;
  }
  .mequitys .list image {
    width: 60rpx;
    height: 60rpx;
  }
  .mequitys .list .name {
    display: block;
    margin-top: 16rpx;
    color: #cfab7d;
  }
  .mequitys.disabled image {
    filter: opacity(30%);
  }
  .mequitys.disabled .name,
  .mequitys.disabled .morerights text {
    color: #c4c4c4;
  }
  .f_brown {
    color: #cba472 !important;
  }
  .f-redtip {
    color: #ff6054;
    display: flex;
  }

  swiper {
    padding-top: 24rpx;
    .swiper-item {
      .slide-image {
        width: 100%;
        height: 196rpx;
        image {
          width: 100%;
          height: 100%;
        }
      }
    }
  }
</style>
