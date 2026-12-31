<template name="userInfoCCode">
  <!-- 用户头部 风格1 || 3： mine-topB-->
  <!-- 用户头部 风格2： mine-topB mine-topA -->
  <!-- 阴影：mine-hd-mask / 背景：mine-hd-bg1 -->
  <view>
    <block v-if="datas.UserInfoStyle == 1 || datas.UserInfoStyle == 2">
      <view
        :class="'mine-topB ' + datas.mCssUserTopA + ' ' + datas.mCssUserBG + ' ' + datas.mCssMineHead"
        :style="{
          marginTop: datas.MarginTop + 'px',
          backgroundColor: datas.BgColor ? datas.BgColor + '!important' : '',
          color: datas.FontColor,
          backgroundImage: datas.mUserBG ?  'url(' + datas.mUserBG + ')' : '',
          height: userShowTag.photo ? '450rpx' : ''
        }"
      >
        <view class="circlebg"></view>
        <view class="innercon">
          <view class="head-icon">
            <!-- 头像 -->
            <view @click="gotoUserInfo">
              <view :style="userInfo && userInfo.mAvatar ? userInfo.mAvatar : ''" class="pic pic-default"></view>
            </view>

            <!-- 用户信息 -->
            <view class="infor">
              <view class="inner">
                <!-- 已登录 -->
                <block v-if="isLogin && userInfo">
                  <view class="infor-dt">
                    <text class="font16" :style="'color:' + datas.FontColor">{{ userInfo.NickName }}</text>
                    <text class="nicksex font20" :style="'color:' + datas.FontColor">{{ userInfo.Sex }}</text>
                    <text class="infor-tit" v-if="userInfo.CardTitle" :style="'color:' + datas.FontColor">
                      {{ userInfo.CardTitle }}
                    </text>
                  </view>
                  <view class="infor-dd cor-66 font14" v-if="userInfo && userInfo.CardNo">
                    <view class="inner-inte f_lh_color1" :style="'color:' + datas.FontColor" @click="pointList">
                      <block v-if="userInfo && userInfo.CardNo">
                        <block v-if="userInfo.Bonus">
                          <text>{{ userInfo.Bonus }} </text>
                          {{ datas.jifen }}
                        </block>
                        <block v-else>
                          <text>0</text>
                          {{ datas.jifen }}
                        </block>
                      </block>
                    </view>
                    <view v-if="userInfo && userInfo.CardNo" class="uiconfont uicon-refresh icon-refresh2" @click="refreshMember"></view>
                  </view>
                  <view class="user-show-tag" v-if="userShowTag.photo" @click="gotoPage" :data-url="userShowTag.url">
                    <image class="user-show-tag-image" mode="heightFix" :src="userShowTag.photo" />
                  </view>
                </block>
                <!-- 未登录 -->
                <block v-else>
                  <view class="infor-dt">
                    <!-- 风格1,3 -->
                    <block v-if="!datas.mCssUserTopA">
                      <text class="font20" style>游客</text>
                      <view class="not-online has-arrow" @click="gotoLogin">去登录</view>
                    </block>
                    <!-- 风格2 -->
                    <block v-else>
                      <view class="not-online has-arrow" @click="gotoLogin">立即登录</view>
                    </block>
                  </view>
                </block>
              </view>
            </view>
          </view>
        </view>
        <!-- 用户关注信息 -->
        <view class="slef-card" :style="(datas.BgColor ? 'background-color:' + datas.BgColor + '!important;' : '') + 'color:' + datas.FontColor + ';'">
          <view class="mine-hd">
            <view class="mine-hd-item" v-if="datas.mBtn1.Display" :data-url="urlJson ? urlJson.favourlistUrl : ''" @click="gotoPage" style>
              <view v-if="noticeInfo && noticeInfo.BrandFavoriteCount != null && noticeInfo.BrandFavoriteCount >= 0">
                <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">
                  {{ noticeInfo ? noticeInfo.BrandFavoriteCount : '0' }}
                </view>
              </view>
              <view v-else>
                <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">--</view>
              </view>
              <view class="mine-title font14" :style="'color:' + datas.FontColor">收藏店铺</view>
            </view>
            <view class="mine-hd-item" v-if="datas.mBtn2.Display" :data-url="urlJson ? urlJson.noticelistUrl : ''" @click="gotoPage" style>
              <view v-if="noticeInfo && noticeInfo.UnReadNoticeCount != null && noticeInfo.UnReadNoticeCount >= 0">
                <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">
                  {{ noticeInfo && noticeInfo.UnReadNoticeCount ? noticeInfo.UnReadNoticeCount : '0' }}
                </view>
              </view>
              <view v-else>
                <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">--</view>
              </view>
              <view class="mine-title font14" :style="'color:' + datas.FontColor"
                >新消息
                <view class="newtip"></view>
              </view>
            </view>
            <view class="mine-hd-item" v-if="datas.mBtn3.Display" data-theme-hide @click="checkIn" style>
              <view v-if="noticeInfo && noticeInfo.IsOpenCheckin">
                <view v-if="noticeInfo && noticeInfo.IsCheckInToday">
                  <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">
                    {{ noticeInfo.checkinCount }}
                  </view>
                  <view class="mine-title font14" :style="'color:' + datas.FontColor"> 已{{ noticeInfo.CheckinRewardRuleType == 2 ? '累计' : '连续' }}签到 </view>
                </view>
                <view v-else>
                  <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">+1天 </view>
                  <view class="mine-title font14" :style="'color:' + datas.FontColor">签到</view>
                </view>
              </view>
              <view v-else>
                <view class="mine-value font20 fc_default" :style="'color:' + datas.FontColor + ' !important'">--</view>
                <view class="mine-title font14" :style="'color:' + datas.FontColor">签到</view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </block>
    <block v-else-if="datas.UserInfoStyle == 3">
      <!--用户头部 风格3-->
      <view class="mine-topC">
        <!-- 用户信息 -->
        <view class="inforstap dis_flex">
          <view class="pic">
            <!-- 头像 -->
            <view :data-url="isLogin && userInfo ? userInfo.userinfoUrl : userInfo ? userInfo.loginUrl : ''" @click="gotoPage">
              <view :style="userInfo && userInfo.mAvatar ? userInfo.mAvatar : ''" class="pic-default"></view>
            </view>
          </view>
          <view class="con box_flex" v-if="isLogin && userInfo">
            <text class="font20" :style="'color:' + datas.FontColor">{{ userInfo.NickName }}</text>
            <view class="fc_default cstyle" v-if="userInfo.CardTitle">{{ userInfo.CardTitle }}</view>
          </view>
          <view class="con box_flex" v-else>
            <view class="font16">注册/登录</view>
          </view>
          <!--立即开卡-->
          <view class="arrlink" v-if="userInfo.SyncState == 0" :data-url="isLogin && urlJson ? urlJson.obcUrl : urlJson.openCardUrl" @click="gotoPage">
            <text class="font14 fc_default">立即开卡</text>
            <icon class="arrow-r"></icon>
          </view>
          <view class="arrlink" v-else @click="getMallCard" data-type="1">
            <!--二维码-->
            <icon class="Sicon-code"></icon>
          </view>
        </view>
        <!-- 用户关注信息 -->
        <view class="stateitems dis_flex">
          <view class="item" v-if="datas.mBtn2.Display" :data-url="urlJson ? urlJson.noticelistUrl : ''" @click="gotoPage">
            <block v-if="noticeInfo && noticeInfo.UnReadNoticeCount != null && noticeInfo.UnReadNoticeCount >= 0">
              <view class="font16">{{ noticeInfo && noticeInfo.UnReadNoticeCount ? noticeInfo.UnReadNoticeCount : '0' }} </view>
            </block>
            <block v-else>
              <view class="font16">--</view>
            </block>
            <view class="name">新消息</view>
          </view>
          <view class="item" v-if="datas.mBtn3.Display" @click="checkIn">
            <block v-if="noticeInfo && noticeInfo.IsOpenCheckin">
              <block v-if="noticeInfo && noticeInfo.IsCheckInToday">
                <view class="font16">{{ noticeInfo.checkinCount }}</view>
                <view class="name">已{{ noticeInfo.CheckinRewardRuleType == 2 ? '累计' : '连续' }}签到</view>
              </block>
              <block v-else>
                <view class="font16">+1天</view>
                <view class="name">签到</view>
              </block>
            </block>
            <block v-else>
              <view class="font16">--</view>
              <view class="name">签到</view>
            </block>
          </view>
          <view class="item" v-if="datas.mBtn1.Display" :data-url="urlJson ? urlJson.favourlistUrl : ''" @click="gotoPage">
            <view class="font16" v-if="noticeInfo && noticeInfo.UnReadNoticeCount != null && noticeInfo.BrandFavoriteCount >= 0">
              {{ noticeInfo && noticeInfo.BrandFavoriteCount ? noticeInfo.BrandFavoriteCount : '0' }}
            </view>
            <view v-else class="font16">--</view>
            <view class="name">收藏店铺</view>
          </view>
          <view class="item" @click="pointList" v-if="userInfo && userInfo.CardNo">
            <view class="font16">{{ userInfo.Bonus ? userInfo.Bonus : 0 }}</view>
            <view class="name">{{ datas.jifen }}</view>
          </view>
          <view v-else>
            <view class="font16">--</view>
            <view class="name">{{ datas.jifen }}</view>
          </view>
        </view>
        <!--超级会员-->
        <view class="superboxs" v-if="MemberPlusInfo">
          <view class="inner dis_flex" v-if="MemberPlusInfo.MemberPlusStatus == 2" :data-url="MemberPlusInfo.rightUrl" @click="gotoPage">
            <image src="https://res.mallcoo.net/2.0.0/smc_user/images/crown.png" mode="widthFix" class="pic1"></image>
            <view class="con box_flex">
              <view class="font14">尊敬的{{ MemberPlusInfo.Title }}</view>
              <view class="word">{{ MemberPlusInfo.Desc }}</view>
            </view>
            <image src="https://res.mallcoo.net/2.0.0/smc_user/images/viewr.png" mode="widthFix" class="pic2"></image>
          </view>
          <view class="inner dis_flex" v-else :data-url="MemberPlusInfo.DescUrl" @click="gotoPage">
            <image src="https://res.mallcoo.net/2.0.0/smc_user/images/crown.png" mode="widthFix" class="pic1"></image>
            <view class="con box_flex">
              <view class="font14">快来加入{{ MemberPlusInfo.Title }}</view>
              <view class="word">{{ MemberPlusInfo.Desc }}</view>
            </view>
            <image src="https://res.mallcoo.net/2.0.0/smc_user/images/viewg.gif" mode="widthFix" class="pic2"></image>
          </view>
        </view>
      </view>
    </block>
    <block v-else-if="datas.UserInfoStyle == 4">
      <!--用户头部 风格4-->
      <view class="mine-topD">
        <!--滚动屏-->
        <swiper class="swiperboxes" :indicator-dots="false" :autoplay="true" :interval="5000" :duration="1000">
          <block v-for="(item, index) in datas.ButtonListExt" :key="index">
            <swiper-item>
              <image :src="item.PhotoFullSrc" class="slide-image" mode="widthFix" @click="gotoPage" :data-url="item.Url"></image>
            </swiper-item>
          </block>
        </swiper>
        <!--登录后信息-->
        <view class="inforboxs dis_flex" v-if="isLogin">
          <view class="pic">
            <view :data-url="isLogin && userInfo ? userInfo.userinfoUrl : urlJson ? urlJson.loginUrl : ''" @click="gotoPage">
              <view :style="userInfo && userInfo.mAvatar ? userInfo.mAvatar : ''" class="pic-default"></view>
            </view>
          </view>
          <view class="con box_flex" v-if="userInfo">
            <view class="ibox">
              <text class="font20" :style="'color:' + datas.FontColor">{{ userInfo.NickName }}</text>
              <text class="ctype fc_default" v-if="userInfo.CardTitle">{{ userInfo.CardTitle }}</text>
            </view>
            <block v-if="userInfo && userInfo.CardNo">
              <view class="fc_default font14" @click="pointList">{{ userInfo.Bonus ? userInfo.Bonus : 0 }}{{ datas.jifen }} </view>
            </block>
          </view>
          <block v-if="userInfo && userInfo.CardNo">
            <block v-if="MemberPlusInfo && MemberPlusInfo.MemberPlusStatus == 2">
              <!--超级会员卡样-->
              <image src="https://res.mallcoo.net/2.0.0/smc_user/images/viewr.png" :data-url="MemberPlusInfo.rightUrl" @click="gotoPage" mode="widthFix" class="inpic"></image>
            </block>
            <block v-else>
              <!--二维码-->
              <icon class="Sicon-code" @click="getMallCard" data-type="1"></icon>
            </block>
          </block>
          <block v-else>
            <view class="arrlink" :data-url="isLogin && urlJson ? urlJson.obcUrl : urlJson.openCardUrl" @click="gotoPage">
              <text class="font14 fc_default">立即开卡</text>
              <icon class="arrow-r"></icon>
            </view>
          </block>
        </view>
        <!--未登录信息-->
        <view class="inforboxs dis_flex" v-else>
          <view class="pic">
            <image src="http://temp.im/51x51/ffc62d/000" mode="widthFix"></image>
          </view>
          <view class="con box_flex">
            <view class="font16">注册/登录</view>
          </view>
          <!--立即开卡-->
          <view class="arrlink" :data-url="isLogin && urlJson ? urlJson.obcUrl : urlJson.openCardUrl" @click="gotoPage">
            <text class="font14 fc_default">立即开卡</text>
            <icon class="arrow-r"></icon>
          </view>
        </view>
      </view>
    </block>
    <block v-else-if="datas.UserInfoStyle == 5">
      <!-- 未登录状态 -->
      <view class="css5" v-if="!isLogin" :style="datas.unbg5 + '; background-size:cover; color:' + datas.FontColor + '; margin-top: ' + datas.MarginTop + 'px; ' + (datas.ButtonList.length > 0 ? '' : 'padding-bottom: 0rpx')">
        <!-- 上边 -->
        <view class="top">
          <view class="img" @click="gotoLogin">
            <image src="https://i1.mallcoo.cn/sp_mall/6bfc20fa-e4e1-466c-ab38-57fe438b3f88.png"></image>
          </view>
          <view class="top-text" @click="gotoLogin">注册/登录</view>
        </view>
        <view class="bottom">
          <block v-for="(item, index) in datas.ButtonList" :key="index">
            <view v-if="item.Display" class="bottom-item" :style="'width:' + datas.btnWidth + '; padding-bottom: 45rpx'">
              <view class="font1">--</view>
              <view class="font2" :style="'color: ' + datas.SubFontColor">{{ item.ButtonType == 1 ? '收藏店铺' : item.ButtonType == 2 ? '新消息' : item.ButtonType == 3 ? '签到' : datas.jifen }} </view>
            </view>
          </block>
        </view>
      </view>
      <!-- 登录状态 -->
      <view class="css5-login" v-if="isLogin" :style="'color: ' + datas.FontColor + '; ' + datas.bg5 + '; margin-top: ' + datas.MarginTop + 'px;' + (datas.ButtonList.length > 0 ? '' : 'padding-bottom: 0rpx')">
        <view class="top">
          <view class="img imgborder" :style="userInfo && userInfo.mAvatar ? userInfo.mAvatar : ''" :data-url="isLogin && userInfo ? userInfo.userinfoUrl : userInfo ? userInfo.loginUrl : ''" @click="gotoPage"></view>
          <view class="userInfo">
            <view class="title" v-if="userInfo">{{ userInfo.NickName }}</view>
            <view class="card-main" v-if="userInfo && userInfo.CardNo">
              <view class="card" :style="'background: ' + datas.GradeBgColor">{{ userInfo.CardTitle }}</view>
              <view class="card-f5" v-if="datas.refreshStatus" @click="refresh">
                <text style="font-size: 26rpx" class="iconfont iconicon-refresh"></text>
              </view>
            </view>
            <view class="open-card" v-else :data-url="isLogin && urlJson ? urlJson.obcUrl : urlJson.openCardUrl" @click="gotoPage">开通会员卡> </view>
          </view>
          <view class="top-right">
            <view class="top-main">
              <view class="iconfont-blockimg" v-if="datas.SetUpIcon" :data-url="isLogin && userInfo ? userInfo.userinfoUrl : userInfo ? userInfo.loginUrl : ''" @click="gotoPage">
                <view class="iconfont-img">
                  <image :src="datas.SetUpIcon"></image>
                </view>
              </view>
              <view class="iconfont-block" @click="getMallCard" data-type="1" v-if="userInfo && userInfo.CardNo && datas.CardIcon">
                <view class="iconfont-img">
                  <image :src="datas.CardIcon"></image>
                </view>
              </view>
            </view>
            <view class="top-blank"></view>
          </view>
        </view>
        <view class="bottom">
          <block v-for="(item, index) in datas.ButtonList" :key="index">
            <view v-if="item.Display" class="bottom-item" :style="{ width: datas.btnWidth, 'padding-bottom': item.Display ? '45rpx' : '0' }">
              <view class="font1" v-if="item.ButtonType == 2" :data-url="urlJson ? urlJson.noticelistUrl : ''" @click="gotoPage"
                >{{ noticeInfo && noticeInfo.UnReadNoticeCount ? (noticeInfo.UnReadNoticeCount > 100 ? '100+' : noticeInfo.UnReadNoticeCount) : '0' }}
              </view>
              <view class="font2" v-if="item.ButtonType == 2" :data-url="urlJson ? urlJson.noticelistUrl : ''" @click="gotoPage" :style="'color: ' + datas.SubFontColor">新消息 </view>
              <view class="font1" v-if="item.ButtonType == 3" @click="checkIn">
                <text v-if="noticeInfo && noticeInfo.IsCheckInToday" style>{{ noticeInfo.checkinCount ? (noticeInfo.checkinCount > 100 ? '100+' : noticeInfo.checkinCount) : '0' }} </text>
                <text v-else>+1天</text>
              </view>
              <view class="font2" v-if="item.ButtonType == 3" @click="checkIn">
                <text v-if="noticeInfo && noticeInfo.IsCheckInToday" :style="'color: ' + datas.SubFontColor"> 已{{ noticeInfo.CheckinRewardRuleType == 2 ? '累计' : '连续' }}签到 </text>
                <text v-else :style="'color: ' + datas.SubFontColor">签到</text>
              </view>
              <view class="font1" v-if="item.ButtonType == 1" :data-url="urlJson ? urlJson.favourlistUrl : ''" @click="gotoPage"
                >{{ noticeInfo && noticeInfo.BrandFavoriteCount ? (noticeInfo.BrandFavoriteCount > 100 ? '100+' : noticeInfo.BrandFavoriteCount) : '0' }}
              </view>
              <view class="font2" v-if="item.ButtonType == 1" :data-url="urlJson ? urlJson.favourlistUrl : ''" @click="gotoPage" :style="'color: ' + datas.SubFontColor">收藏店铺 </view>
              <view class="font1" v-if="item.ButtonType == 4" @click="pointList">
                {{ userInfo && userInfo.Bonus2 ? userInfo.Bonus2 : 0 }}
              </view>
              <view class="font2" v-if="item.ButtonType == 4" @click="pointList" :style="'color: ' + datas.SubFontColor">{{ datas.jifen }} </view>
            </view>
          </block>
        </view>
      </view>
      <view class="vip" v-if="MemberPlusInfo && datas.IsSeniorMember" @click="gotoPage" :data-url="userInfo && userInfo.CardNo && urlJson && SeniorMember ? SeniorMember.linkUrl : urlJson.obcUrl">
        <view class="padding-top" :style="SeniorMember.bgStyle"></view>
        <view class="vip-main" :style="SeniorMember.bgStyle + ';'">
          <view class="vip-left">
            <view class="img" :style="'width: ' + SeniorMember.leftSize.w + 'rpx; height: ' + SeniorMember.leftSize.h + 'rpx'">
              <image v-if="SeniorMember.LeftIcon" mode="widthFix" :src="SeniorMember.LeftIcon"></image>
            </view>
            <!-- 不是超级会员 -->
            <view class="title" v-if="MemberPlusInfo.MemberPlusStatus != 2">
              <view class="main-title" :style="SeniorMember.Content[0].attr + '; width: ' + (750 - SeniorMember.Content[1].size.w - SeniorMember.leftSize.w - 95) + 'rpx'">
                {{ SeniorMember.Content[0].Title }}
              </view>
              <view class="subtitle" :style="SeniorMember.Content[0].subAttr + '; width: ' + (750 - SeniorMember.Content[1].size.w - SeniorMember.leftSize.w - 95) + 'rpx'">
                {{ SeniorMember.Content[0].SubTitle }}
              </view>
            </view>
            <!-- 超级会员 -->
            <view class="title" v-if="MemberPlusInfo.MemberPlusStatus == 2">
              <view class="main-title" :style="SeniorMember.Content[1].attr + '; width: ' + (750 - SeniorMember.Content[1].size.w - SeniorMember.leftSize.w - 95) + 'rpx'">
                {{ SeniorMember.Content[1].Title }}
              </view>
              <view class="subtitle" :style="SeniorMember.Content[1].subAttr + '; width: ' + (750 - SeniorMember.Content[1].size.w - SeniorMember.leftSize.w - 95) + 'rpx'">
                {{ SeniorMember.Content[1].SubTitle }}
              </view>
            </view>
          </view>
          <view class="vip-right" v-if="MemberPlusInfo.MemberPlusStatus != 2" :style="'width: ' + SeniorMember.Content[0].size.w + 'rpx; height: ' + SeniorMember.Content[0].size.h + 'rpx'">
            <view class="btn">
              <image v-if="SeniorMember.Content[0].Icon" mode="widthFix" :src="SeniorMember.Content[0].Icon" :style="'width: ' + SeniorMember.Content[0].size.w + 'rpx'"></image>
            </view>
          </view>
          <view class="vip-right" v-if="MemberPlusInfo.MemberPlusStatus == 2" :style="'width: ' + SeniorMember.Content[1].size.w + 'rpx; height: ' + SeniorMember.Content[1].size.h + 'rpx'">
            <view class="btn">
              <image v-if="SeniorMember.Content[1].Icon" mode="widthFix" :src="SeniorMember.Content[1].Icon" :style="'width: ' + SeniorMember.Content[1].size.w + 'rpx'"></image>
            </view>
          </view>
        </view>
      </view>
    </block>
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
      ...mapGetters(['userInfo', 'MemberPlusInfo', 'urlJson', 'SeniorMember', 'noticeInfo']),
    },
    data() {
      return {
        ref: true,
        intervalStarted: false,
        setTimeInterval: null,
        hideCode: true,
        countdown: '刷新',
        isLogin: false,
        userShowTag: {},
      }
    },
    components: {
      userQrcode,
    },
    created() {
      this.isLogin = !!this.token
      this.resetDatas()
    },
    watch: {
      userInfo(val) {
        if (val) {
          this.resetDatas()
          this.isLogin = true
        } else {
          this.isLogin = false
        }
      },
      isLogin(value) {
        if(value){
          this.getUserTag()
        }
      }
    },
    methods: {
      getUserTagList() {
        return this.$axios({
          url: 'api/paas-custom/Common/GetUserTags',
          data: {
            group: false,
            MallID: this.mid,
          },
        })
      },
      getModulesByName() {
        return this.$axios({
          url: 'api/paas-custom/CustomPage/getModulsByName',
          data: {
            configNo: 'userCenter',
            MallID: this.mid,
          },
        })
      },
      parseTemplate(item, keyList) {
        return keyList.reduce(
          (res, key) => {
            res[key] = item?.property?.[key]?.value
            return res
          },
          {
            name: item?.name,
            url: item?.linkConfig?.url,
          }
        )
      },
      getUserTag() {
        if (this.isLogin) {
          Promise.all([this.getUserTagList(), this.getModulesByName()]).then(([tagRes, configRes]) => {
            if (tagRes.d.bizCode !== 1 || configRes.d.bizCode !== 1) {
              return
            }
            const { data: tagList } = tagRes.d
            const { data: configList } = configRes.d
            const configItemList = configList?.find((n) => n.name === '标签')?.elementList?.map((n) => this.parseTemplate(n, ['photo']))
            const userShowTag = configItemList.find((n) => tagList.some((m) => n.name === m.tag_name))
            if (userShowTag) {
              this.userShowTag = {
                ...userShowTag,
                photo: this.$common.formatImgUrl(userShowTag?.photo, null, null, null,1,'png'),
              }
            }
          })
        }
      },
      gotoUserInfo() {
        if (!this.urlJson) return
        const userinfoUrl = this.urlJson.userinfoUrl

        if (this.token) {
          this.$common.goRoutePage({ url: userinfoUrl })
        } else {
          this.$common.goAuthPage({ url: userinfoUrl })
        }
      },
      pointList() {
        const _this = this
        const cardNo = _this.userInfo.CardNo

        if (cardNo) {
          this.$common.goRoutePage({ url: _this.urlJson.pointListUrl })
        } else {
          uni.showModal({
            content: '未开通会员卡，是否去开通？',
            success: function (res) {
              if (res.confirm) {
                this.$common.goRoutePage({ url: _this.urlJson.obcUrl })
              }
            },
          })
        }
      },
      async refreshMember() {
        const ref = this.ref
        const _this = this

        if (ref) {
          this.ref = false
          const postData = {
            MallId: _this.$store.getters.mid,
            ISRealBonus: true,
          }
          const res = await _this.$axios({
            url: 'api/user/user/GetMallCard',
            data: postData,
          })
          if (res && res.d) {
            const title = res.d.CardTitle
            const bonus = res.d.Bonus

            const userinfo = JSON.parse(JSON.stringify(_this.userInfo))
            userinfo.Bonus = bonus
            userinfo.CardTitle = title
            _this.$store.dispatch('userCard/setUserInfo', userinfo)

            _this.getUserAndMallCard(true)
          }
        } else {
          uni.showModal({
            content: '请稍后再试',
          })
        }

        setTimeout(function () {
          _this.ref = true
        }, 10000)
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

          const userinfoUrl = 'v/user/info/index' //跳转链接

          const noticelistUrl = 'v/user/message/index/index' //跳转链接

          const favourlistUrl = 'v/shop/FavouriteList/FavouriteList' //跳转链接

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

          const userInfoStyle = _this.datas.UserInfoStyle

          if (userInfoStyle == 2 && !_this.$common.isNullOrEmpty(avatar) && _this.token) {
            info.mAvatar = 'background-image:url(' + _this.$common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw') + ')'
          }

          if (isRefresh && _this.datas.UserInfo) {
            info.CardTitle = _this.datas.UserInfo.CardTitle
            info.Bonus = _this.datas.UserInfo.Bonus
          }

          _this.$store.dispatch('userCard/setUserInfo', info)

          if (_this.datas.mUserStyle == 3 || _this.datas.mUserStyle == 4 || _this.datas.mUserStyle == 5) {
            this.getMemberPlus()
          }

          this.resetDatas()
        }
      },
      resetDatas() {
        const _this = this

        let mUserBG = ''

        if (!_this.$common.isNullOrEmpty(_this.datas._UserInfoBgPhotoUrl)) {
          mUserBG = _this.$common.formatImgUrl(_this.datas._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw')
        }

        const info = this.userInfo
        if (info && _this.datas.HasCardBg && info.CardNo) {
          mUserBG = info.CardPhoto
        }
        _this.datas.mUserBG = mUserBG

        if (!_this.$common.isNullOrEmpty(mUserBG)) {
          _this.datas.mCssUserBG = 'mine-hd-bg1 mine-hd-mask'

          if (_this.datas.mUserStyle == 2) {
            _this.datas.mCssUserBG = 'mine-hd-bg1'
          }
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
      },

      //付费会员
      async getMemberPlus() {
        if (!this.token) return
        const postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: 'a/vip/API/MemberPlus/Get',
          data: postData,
        })
        if (res && res.m === 1 && res.d) {
          const data = res.d

          if (data != null) {
            const currentDate = this.$common.dateFormat(new Date(), 'yyyy-MM-dd')
            const icon = data.Icon
            let isHaveIcon = true
            const url = data.DescUrl
            const rightUrl = 'v/user/payvip/index'
            const rightConfirmUrl = 'a/user/payvip/order'

            if (this.$common.isNullOrEmpty(icon)) {
              isHaveIcon = false
            }

            data.DescUrl = url
            data.CurrentDate = currentDate
            data.rightUrl = rightUrl
            data.rightConfirmUrl = rightConfirmUrl
            data.isHaveIcon = isHaveIcon
            this.$store.dispatch('userCard/setMemberPlusInfo', data)
            const SeniorMember = this.$store.getters.SeniorMember
            if (SeniorMember && SeniorMember.Content && SeniorMember.Content[1] && SeniorMember.Content[1].LinkType !== 2) {
              SeniorMember.linkUrl = rightUrl
            }
            this.$store.dispatch('userCard/setSeniorMember', SeniorMember)
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      checkIn() {
        const _this = this
        if (!_this.token) {
          if (!_this.urlJson) return
          _this.$common.goAuthPage({ url: _this.urlJson.checkInUrl })
          return
        }
        const cardNo = _this.userInfo.CardNo

        if (cardNo) {
          _this.$common.goRoutePage({ url: _this.urlJson.checkInUrl })
        } else {
          uni.showModal({
            content: '未开通会员卡，是否去开通？',
            success: function (res) {
              if (res.confirm) {
                _this.$common.goRoutePage({ url: _this.urlJson.obcUrl })
              }
            },
          })
        }
      },
      getMallCard() {
        this.hideCode = false
      },
      closeCode() {
        this.hideCode = true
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
    },
  }
</script>

<style lang="scss">
  @import '@/v/home/assets/css/home.scss';
  @import '@/v/home/assets/css/user.scss';
  .icon-refresh2 {
    color: #999;
    font-size: 28rpx;
    display: inline-block;
    vertical-align: top;
  }

  .bottom {
    overflow: hidden;
  }
  .user-show-tag{
    margin-top: 20rpx;
    padding-bottom: 12rpx;
  }
  .user-show-tag-image{
    height: 52rpx;
    width: fit-content;
  }
</style>
