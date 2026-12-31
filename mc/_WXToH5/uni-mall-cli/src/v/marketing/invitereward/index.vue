<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>

    <view class="inviteindex" v-if="isShow">
      <view class="invitebd">
        <view class="bg" :style="'background-image:url(' + inviteData.Photo + ');'"></view>
        <button class="sharebtn hasend" v-if="inviteData.IsOver || inviteData.btnType == 3"> 活动已结束，感谢您的参与 </button>
        <block v-else>
          <button class="sharebtn notstart" v-if="inviteData.btnType == 1"> <image src="https://i1.mallcoo.cn/sp_mall/68z9te79-ca26-4942-8e66-c4026531f856.png"></image>即将开始 敬请期待 </button>
          <button class="sharebtn" @click="sharepop" v-else-if="inviteData.btnType == 2"> <image src="https://i1.mallcoo.cn/sp_mall/7379s44c-da36-4f7e-9a44-70455dd53b9e.png" class="pic"></image>立即邀请好友得好礼 </button>
        </block>
      </view>
      <view class="hd">
        <view class="invitebtn" @click="gotoRewardPage"> <view class="uiconfont uicon-giftIcon"></view>我的奖励 </view>
        <view class="invitebtn" @click="gotoRecordPage"> <view class="uiconfont uicon-yaoqingjilu"></view>邀请记录 </view>
      </view>
      <view class="inviteword">
        <text class="title">邀新奖励</text>
        <text class="tips" v-if="inviteData.partsCouponEmpty">非常抱歉，由于活动过于火爆，部分券已发放完毕</text>
        <view class="time">活动时间: {{ inviteData.TimeShow }}</view>
        <view class="container">
          <swiper previous-margin="25px" next-margin="35px" @change="onSwiperChange" style="height: 127px">
            <block v-for="(item, index) in inviteData.InviteRewardRuleList" :key="index">
              <swiper-item v-if="item.showType == 0">
                <view :class="'swiper-item ' + item.colorStyle + (item.IsOver ? ' swiperend' : '')" @click="getRewardDetail" :data-index="index">
                  <text class="swiper-title">连续邀请{{ item.InvitingCount }}人</text>
                  <image class="swiper-time-limit" src="https://i1.mallcoo.cn/sp_mall/6eo94413-5d12-4f6a-83e0-677aaee4f002.png"></image>
                  <view class="swiper-rewards">
                    <view class="swiper-rewards-item" v-if="item.IsRewardBonus">
                      <view class="swiper-rewards-Img">
                        <image class="swiper-rewards-img1" src="https://i1.mallcoo.cn/sp_mall/6fo14f55-6d4d-4594-80c3-3192ff1a585c.png"></image>
                      </view>
                      <text class="swiper-rewards-tit">{{ item.RewardBonus }}{{ jifen }}</text>
                    </view>
                    <view class="swiper-rewards-item" v-if="item.IsRewardCoupon">
                      <view class="swiper-rewards-Img">
                        <image class="swiper-rewards-img2" src="https://i1.mallcoo.cn/sp_mall/64oe43c5-751c-4ce9-893c-3968efe01a62.png"></image>
                      </view>
                      <text class="swiper-rewards-tit">优惠券{{ item.couponCount }}张</text>
                      <text class="swiper-rewards-tip" v-if="item.partsCouponEmpty">库存不足</text>
                    </view>
                    <view class="swiper-rewards-item" v-if="item.IsRewardGame">
                      <view class="swiper-rewards-Img">
                        <image class="swiper-rewards-img1" src="https://i1.mallcoo.cn/sp_mall/6dod473f-9f83-4cc2-96b2-48d4b49c4d09.png"></image>
                      </view>
                      <text class="swiper-rewards-tit">抽奖机会{{ item.gameCount }}次</text>
                    </view>
                    <view class="swiper-rewards-item" v-if="item.IsShowTuan < 3 && item.IsRewardTuan">
                      <view class="swiper-rewards-Img">
                        <image class="swiper-rewards-img1" src="https://i1.mallcoo.cn/sp_mall/70128f38-5189-4eb9-b445-3ca30861652a.png"></image>
                      </view>
                      <text class="swiper-rewards-tit">团购机会{{ item.tuanCount }}次</text>
                    </view>
                    <view class="swiper-rewards-item" v-if="item.IsShowManzeng < 3 && item.IsRewardManZeng">
                      <view class="swiper-rewards-Img">
                        <image class="swiper-rewards-img2" src="https://i1.mallcoo.cn/sp_mall/761586eb-5884-4504-a1ff-0879d9b50041.png"></image>
                      </view>
                      <text class="swiper-rewards-tit">满赠机会{{ item.manZengCount }}次</text>
                    </view>
                    <view class="swiper-rewards-detail">奖励详情<view class="swiper-arrow"></view></view>
                  </view>
                  <view class="swiper-line"></view>
                  <view class="swiper-tip">以上奖励最多可享受{{ item.RewardUpperLimit }}次</view>
                </view>
              </swiper-item>
              <swiper-item v-else>
                <view class="swiper-item-more">
                  <view class="tit">更多邀请奖励</view>
                  <view class="tit">敬请期待</view>
                  <image class="img" src="https://i1.mallcoo.cn/sp_mall/67o3h2ae-79e5-43d6-9824-2e2832714519.png"></image>
                </view>
              </swiper-item>
            </block>
          </swiper>
          <!--重置小圆点的样式  -->
          <view class="dots">
            <block v-for="(item, index) in inviteData.InviteRewardRuleList" :key="index">
              <view :class="'dot' + (index == currentSwiper ? ' active' : '')"></view>
            </block>
          </view>
        </view>
      </view>
    </view>
    <view class="rewardDetail" v-if="isShow">
      <view class="rewardTit">详情介绍</view>
      <view class="rewardInfo">
        <mc-richtext class="xheditorReset" :text="inviteData.InviteDetail"></mc-richtext>
      </view>
    </view>

    <!--分享-->
    <mc-share :isShow="beginShare" @closeCB="closepal" btntype="2" :shareDataGlobal="posterdata" v-if="beginShare"><view></view></mc-share>
    <!-- 奖励弹框 -->
    <view :class="'mask ' + (isRewardShow ? 'dis_block' : 'dis_none')" catchtouchmove="true"></view>
    <view :class="'rewardpop ' + (isRewardShow ? 'dis_block' : 'dis_none')" catchtouchmove="true">
      <view class="rewardpop-layout">
        <view class="rewardpop-tit">连续邀请{{ rewardDetail.InvitingCount }}人，送以下奖励</view>
        <scroll-view class="rewardpop-list" scroll-y="true" style="height: 90%">
          <block v-if="rewardDetail.IsRewardBonus">
            <view class="rewardpop-list-txt1 rewardpop-listpad">{{ jifen }}</view>
            <view class="rewardpop-list-item">
              <image src="https://i1.mallcoo.cn/sp_mall/64ob4485-4f3e-457b-b90e-bc79da510715.png" class="rewardpop-list-img"></image>
              <view>
                <view class="rewardpop-list-txt2">送{{ rewardDetail.RewardBonus }}{{ jifen }}</view>
              </view>
            </view>
          </block>
          <block v-if="rewardDetail.IsRewardGame">
            <view class="rewardpop-list-txt1 rewardpop-listpad">抽奖机会</view>
            <view v-for="(item, index) in rewardDetail.RewardGameList" :key="index" class="rewardpop-list-item">
              <image src="https://i1.mallcoo.cn/sp_mall/67of541e-a3fd-434b-b646-65f555776b5d.png" class="rewardpop-list-img"></image>
              <view>
                <view class="rewardpop-list-txt2">{{ item.Name }}</view>
                <text class="rewardpop-list-txt1 rewardpop-style1">×{{ item.RewardCount }}</text>
                <view class="rewardpop-list-txt1 rewardpop-style2">{{ item.showTime }}</view>
              </view>
            </view>
          </block>
          <block v-if="rewardDetail.IsRewardCoupon">
            <view class="rewardpop-list-txt1 rewardpop-listpad">优惠券</view>
            <view v-for="(item, index) in rewardDetail.CouponRuleList" :key="index" class="rewardpop-list-item">
              <image src="https://i1.mallcoo.cn/sp_mall/66o75719-9fbc-43fc-97e6-6d9bf9a92b8b.png" :class="'rewardpop-list-img ' + (item.RemainCount == 0 ? 'img-gray' : '')"></image>
              <view>
                <view class="rewardpop-list-txt2">{{ item.Name }}</view>
                <text class="rewardpop-list-txt1 rewardpop-style1">×{{ item.RewardCount }}</text>
                <view class="rewardpop-list-txt1 rewardpop-style2" v-if="item.YXQ">{{ item.YXQ }}</view>
              </view>
              <image src="https://i1.mallcoo.cn/sp_mall/6do852d3-dab7-49fe-9ee4-31094612bd42.png" v-if="item.RemainCount == 0" class="rewardpop-list-img2"></image>
            </view>
          </block>
          <block v-if="rewardDetail.IsRewardTuan">
            <view class="rewardpop-list-txt1 rewardpop-listpad">团购机会</view>
            <view v-for="(item, index) in rewardDetail.RewardTuanList" :key="index" class="rewardpop-list-item">
              <image src="https://i1.mallcoo.cn/sp_mall/79177936-5cc9-4581-ab1d-11b7593512eb.png" :class="'rewardpop-list-img ' + (item.RemainCount == 0 ? 'img-gray' : '')"></image>
              <view>
                <view class="rewardpop-list-txt2">{{ item.Name }}</view>
                <text class="rewardpop-list-txt1 rewardpop-style1">×{{ item.Count }}</text>
                <view class="rewardpop-list-txt1 rewardpop-style2" v-if="item.txtType">{{ item.TagName }}</view>
              </view>
            </view>
          </block>
          <block v-if="rewardDetail.IsRewardManZeng">
            <view class="rewardpop-list-txt1 rewardpop-listpad">满赠机会</view>
            <view v-for="(item, index) in rewardDetail.RewardManZengList" :key="index" class="rewardpop-list-item">
              <image src="https://i1.mallcoo.cn/sp_mall/761674dd-8330-44c2-a891-92b56de09c10.png" :class="'rewardpop-list-img ' + (item.RemainCount == 0 ? 'img-gray' : '')"></image>
              <view>
                <view class="rewardpop-list-txt2">{{ item.IBRName }}</view>
                <text class="rewardpop-list-txt1 rewardpop-style1">×{{ item.Count }}</text>
                <view class="rewardpop-list-txt1 rewardpop-style2" v-if="item.txtEnableTime">{{ item.txtEnableTimeFormat }}</view>
              </view>
            </view>
          </block>
        </scroll-view>
      </view>
      <view class="tipbox">
        <view class="uiconfont uicon-close" @click="closeRewardPop"></view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        inviteData: {},
        isShow: false,
        //分享弹框
        isQrShow: false,
        tuanName: '',
        cancelOrderShow: false,
        miniQrcode: '',
        billUrl: '',
        mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
        userAvatar: '',
        userNickName: '',
        mallTitle: '',
        showtab: false,
        shopName: '',
        shopLogo: 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png',
        shopFloor: '',
        shopTelphone: '',
        delivertypeName: '',
        isMember: false,
        currentSwiper: 0,
        isRewardShow: false,
        subscribeMessageConfig: [
          {
            msgkey: 900,
            // key值根据msg.js中的来
            template: null,
          },
        ],
        jifen: '',
        rewardDetail: {},
        posterdata: {}, //海报分享数据
        shareData: {},
        beginShare: false,
      }
    },

    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      this.getInvitingActivity()
      this.getUserAndMallCard()
      this.id = option.id ?? ''
      this.jifen = this.$store.getters.ext.jifen
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(res) {
      if (!this.isMember) {
        this.$common.goRoutePage({ url: this.domain + 'a/user/' + this.mid + '/obc?_ops_id=23&redirectUrl=' + encodeURIComponent(this.pageUrl) })
        return false
      }

      if (!this.isShow) {
        return
      }

      if (this.beginShare) {
        this.beginShare = false
      }

      return this.shareData
    },
    methods: {
      async AuthApply() {
        const res = await this.$axios({
          url: 'api/invite/invite/AuthApply',
          data: {
            ActivityID: this.inviteData.ID,
            AuthApplyId: '', // await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 900 }),
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          console.log('订阅兑换通知成功')
        } else {
          console.log('订阅兑换通知失败')
        }
      },

      //分享
      sharepop() {
        // this.AuthApply()

        if (this.isMember) {
          this.beginShare = true
        } else {
          this.$common.goRoutePage({ url: this.domain + 'a/user/' + this.mid + '/obc?_ops_id=23&redirectUrl=' + encodeURIComponent(this.pageUrl) })
        }
      },

      closepal() {
        this.beginShare = false
      },

      onShareTimeline() {
        return {
          title: this.inviteData.UserShareContent.Title,
          query: 'id=' + this.id + '&changeMid=' + this.mid,
        }
      },

      async getInvitingActivity() {
        const res = await this.$axios({
          url: 'api/invite/Invite/GetInvitingActivityByOnLine',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          var data = res.d

          if (data.Photo) {
            data.Photo = this.$common.formatImgUrl(data.Photo, 750, 548, 3, 100)
          } else {
            data.Photo = 'https://i1.mallcoo.cn/sp_mall/65jecf0b-c1bc-438d-89e2-a6c36c2ad9f2.png'
          }

          const startTime = new Date(data.StartTime.replace(new RegExp('-', 'gm'), '/')).getTime()
          const endTime = new Date(data.EndTime.replace(new RegExp('-', 'gm'), '/')).getTime()
          const nowTime = new Date().getTime()

          if (nowTime < startTime) {
            data.btnType = 1 //活动未开始
          } else if (nowTime > endTime) {
            data.btnType = 3 //活动已结束
          } else {
            data.btnType = 2 //活动进行中
          }

          data.TimeShow = this.$common.dateFormat(data.StartTime, 'yyyy.MM.dd') + ' - ' + this.$common.dateFormat(data.EndTime, 'yyyy.MM.dd')
          const ruleList = data.InviteRewardRuleList
          data.partsCouponEmpty = false

          for (const i in ruleList) {
            const num = i % 5

            switch (num) {
              case 0:
                ruleList[i].colorStyle = 'swiper-red'
                break

              case 1:
                ruleList[i].colorStyle = 'swiper-brown'
                break

              case 2:
                ruleList[i].colorStyle = 'swiper-yellow'
                break

              case 3:
                ruleList[i].colorStyle = 'swiper-blue'
                break

              case 4:
                ruleList[i].colorStyle = 'swiper-pink'
                break
            }

            ruleList[i].couponCount = 0
            ruleList[i].showType = 0

            for (const n in ruleList[i].CouponRuleList) {
              ruleList[i].couponCount += ruleList[i].CouponRuleList[n].RewardCount

              if (ruleList[i].CouponRuleList[n].RemainCount == 0) {
                data.partsCouponEmpty = true
                ruleList[i].partsCouponEmpty = true
              }
            }

            ruleList[i].gameCount = 0

            for (const m in ruleList[i].RewardGameList) {
              ruleList[i].gameCount += ruleList[i].RewardGameList[m].RewardCount
              ruleList[i].RewardGameList[m].showTime = this.$common.dateFormat(ruleList[i].RewardGameList[m].EStartTime, 'yyyy.MM.dd HH:mm') + ' - ' + this.$common.dateFormat(ruleList[i].RewardGameList[m].EEndTime, 'yyyy.MM.dd HH:mm')
            }

            ruleList[i].tuanCount = 0

            for (const m in ruleList[i].RewardTuanList) {
              ruleList[i].tuanCount += ruleList[i].RewardTuanList[m].Count
            }

            ruleList[i].manZengCount = 0

            for (const m in ruleList[i].RewardManZengList) {
              ruleList[i].manZengCount += ruleList[i].RewardManZengList[m].Count
            }

            const IsRewardBonus = ruleList[i].IsRewardBonus ? 1 : 0
            const IsRewardCoupon = ruleList[i].IsRewardCoupon ? 1 : 0
            const IsRewardGame = ruleList[i].IsRewardGame ? 1 : 0
            const IsRewardTuan = ruleList[i].IsRewardTuan ? 1 : 0
            const IsRewardManZeng = ruleList[i].IsRewardManZeng ? 1 : 0
            const IsShowTuan = IsRewardBonus + IsRewardCoupon + IsRewardGame
            ruleList[i].IsShowTuan = IsShowTuan
            const IsShowManzeng = IsRewardBonus + IsRewardCoupon + IsRewardGame + IsRewardTuan
            ruleList[i].IsShowManzeng = IsShowManzeng
          }

          const nodata = {}
          nodata.showType = 1
          ruleList.push(nodata)

          this.inviteData = data
          this.isShow = true

          const miniurl = `/${this.mid}/ivt/pst?uid=${this.$common.getUid()}`
          const surl = `/v/marketing/invitereward/poster?id=${data.ID}&uid=${this.$common.getUid()}&mid=${this.mid}`
          const shareUrl = `/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(surl)}`
          console.log('shareUrl', shareUrl)
          this.posterdata = {
            titType: 8,
            Bonus: 0,
            SkuPrice: 0,
            MarketPrice: 0,
            Name: data.UserShareContent.Title,
            goodsImg: this.$common.formatImgUrl(data.UserShareContent.Poster, 582, 316, 1, 100, '_raw'),
            miniQrcode: `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=` + this.appId + '&path=' + encodeURIComponent(miniurl) + '&mallId=' + this.mid, //分享链接地址
            title: data.UserShareContent.Title,
            path: shareUrl,
            imageUrl: this.$common.formatImgUrl(data.UserShareContent.Poster, 582, 316, 1, 100, '_raw'),
            bImg: 'https://i1.mallcoo.cn/sp_mall/7c10zceb-8f0c-483c-a669-251a251f7294.png', //爆款图标
          }
          // 动态设置分享数据
          this.shareData = Object.assign({}, this.shareData, this.posterdata)
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          setTimeout(() => {
            uni.navigateBack({
              delta: 1,
            })
          }, 1500)
        }
      },
      async getUserAndMallCard() {
        const res = await this.$axios({
          url: 'api/custom/common/GetUserAndMallCard',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          const data = res.d

          this.TotalBonus = data.TotalBonus
          this.isMember = !this.$common.isNullOrEmpty(data.CardNo)

          if (this.$common.isNullOrEmpty(data.CardNo)) {
            uni.hideShareMenu()
          }
        } else {
          console.log('GetUserAndMallCard----获取用户信息失败')
        }
      },
      gotoRecordPage() {
        if (this.isMember) {
          this.$common.goRoutePage({ url: `${this.domain}a/custom/${this.mid}/invite/record?btntype=${this.inviteData.btnType}` })
        } else {
          this.$common.goRoutePage({ url: `${this.domain}a/user/${this.mid}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}` })
        }
      },
      gotoRewardPage() {
        if (this.isMember) {
          this.$common.goRoutePage({ url: `${this.domain}a/custom/${this.mid}/invite/reward?btntype=${this.inviteData.btnType}` })
        } else {
          this.$common.goRoutePage({ url: `${this.domain}a/user/${this.mid}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}` })
        }
      },
      onSwiperChange(e) {
        this.currentSwiper = e.detail.current
      },
      getRewardDetail(e) {
        const index = e.currentTarget.dataset.index
        const rewardDetail = this.inviteData.InviteRewardRuleList[index]

        if (!this.$common.isNullOrEmpty(rewardDetail.RewardManZengList) && rewardDetail.RewardManZengList.length > 0) {
          rewardDetail.RewardManZengList.forEach((item) => {
            const startTime = item.txtEnableTime.split('~')[0]
            const s = this.$common.dateFormat(startTime, 'yyyy.MM.dd HH:mm')
            const endTime = item.txtEnableTime.split('~')[1]
            const e = this.$common.dateFormat(endTime, 'yyyy.MM.dd HH:mm')
            item.txtEnableTimeFormat = s + ' - ' + e
          })
        }

        this.rewardDetail = rewardDetail
        this.isRewardShow = true
      },

      //关闭奖励弹框
      closeRewardPop() {
        this.isRewardShow = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .inviteindex {
    .bg {
      width: 100%;
      height: 511rpx;
      position: absolute;
      left: 0;
      top: 0;
      border-radius: 0 0 100% 100%/40% !important;
      background-repeat: no-repeat;
      background-size: 100% auto;
      background-position: 0 0;
    }
    .hd {
      padding: 48rpx 36rpx 64rpx;
      font-size: $h4-font-size;
      display: flex;
      align-items: center;
      background: white;
      .invitebtn {
        background: #f9f9f9;
        border: 1px solid rgba(5, 5, 5, 0.1);
        border-radius: 48px;
        color: $level1-font-color;
        padding: 24rpx 0;
        font-size: $h3-font-size;
        text-align: center;
        flex: 1;
        margin: 0 12rpx;
        .uiconfont {
          display: inline-block;
          color: rgba(0, 0, 0, 0.699);
          margin-right: 12rpx;
        }
      }
    }
    .invitebd {
      padding: 0 48rpx;
      padding-top: 370rpx;
      position: relative;
      background: white;
      .sharebtn {
        background: $btn-bg;
        border-radius: 56rpx;
        color: white;
        font-size: $h2-font-size;
        text-align: center;
        font-weight: $font-weight-bold;
        margin-top: 200rpx;
        padding: 30rpx 0;
        display: flex;
        align-items: center;
        justify-content: center;
        image {
          width: 40rpx;
          height: 33rpx;
          margin-right: 16rpx;
          vertical-align: middle;
        }
        .pic {
          width: 32rpx;
          height: 40rpx;
        }
      }
      .notstart {
        background: linear-gradient(to right, rgba(245, 166, 35, 0.5), rgba(255, 114, 43, 0.5));
        image {
          width: 40rpx;
          height: 40rpx;
          vertical-align: middle;
        }
      }
      .hasend {
        background: #ddd;
      }
    }
    .inviteword {
      position: relative;
      padding: 64rpx 0rpx;
      background: white;
      border-radius: 0 0 32rpx 32rpx;
      &:before {
        content: '';
        display: inline-block;
        height: 1rpx;
        background: #eee;
        position: absolute;
        top: 0;
        left: 48rpx;
        right: 48rpx;
      }
      .title {
        font-size: $h3-font-size;
        color: $level1-font-color;
        line-height: 32rpx;
        font-weight: $font-weight-bold;
        margin-left: 48rpx;
      }
      .tips {
        background: rgba(247, 106, 73, 0.12);
        border-radius: 18px 18px 18px 2px;
        font-size: 22rpx;
        margin-left: 20rpx;
        margin-right: 48rpx;
        position: absolute;
        top: 55rpx;
        color: #f76a49;
        letter-spacing: 0;
        padding: 6rpx 10rpx 6rpx 10rpx;
      }
      .time {
        margin-top: 15rpx;
        margin-left: 48rpx;
        font-size: 22rpx;
        color: $level2-font-color;
        line-height: 22rpx;
      }
      .item {
        padding-top: 64rpx;
        .tit {
          font-size: 30rpx;
          font-weight: bold;
          margin-bottom: 16rpx;
        }
        .con {
          font-size: 26rpx;
          color: $level2-font-color;
          line-height: 34rpx;
        }
      }
    }
    .container {
      width: 100%;
      margin-top: 24rpx;
      overflow: hidden;
      .swiper-item {
        width: 600rpx;
        height: 255rpx;
        border-radius: 25rpx;
        padding: 40rpx 25rpx 25rpx 32rpx;
        position: relative;
        z-index: 10;
        .swiper-title {
          font-size: 30rpx;
          color: white;
          line-height: 30rpx;
          margin-right: 10rpx;
        }
        .swiper-time-limit {
          width: 75rpx;
          height: 30rpx;
          margin-bottom: 2rpx;
        }
        .swiper-rewards {
          display: flex;
          flex-direction: column;
          position: relative;
          height: 90rpx;
          margin-top: 24rpx;
          flex-wrap: wrap;
          .swiper-rewards-item {
            display: flex;
            align-items: center;
            margin-bottom: 14rpx;
          }
          .swiper-rewards-item:nth-child(n + 3) {
            justify-content: flex-end;
          }
          .atright {
            position: absolute;
            right: 0;
          }
          .swiper-rewards-Img {
            width: 26rpx;
            height: 27rpx;
            display: flex;
            align-items: center;
            justify-content: center;
          }
          @each $idx, $width, $height in (1, 24rpx, 24rpx), (2, 22rpx, 18rpx), (3, 22rpx, 27rpx), (4, 26rpx, 18rpx) {
            .swiper-rewards-img#{$idx} {
              width: $width;
              height: $height;
            }
          }

          .swiper-rewards-tit {
            font-size: 24rpx;
            color: #fff;
            line-height: 24rpx;
            margin-left: 10rpx;
          }
          .swiper-rewards-tip {
            background: #fff2bd;
            margin-left: 10rpx;
            margin-bottom: 2rpx;
            padding: 2rpx 8rpx;
            border-radius: 8rpx;
            font-size: 20rpx;
            color: #966b1f;
            letter-spacing: 0;
            line-height: 20rpx;
          }
          .swiper-rewards-detail {
            font-size: 22rpx;
            color: #fff;
            line-height: 22rpx;
            opacity: 0.8;
            position: absolute;
            right: 0;
            bottom: 24rpx;
            .swiper-arrow {
              width: 6px;
              height: 6px;
              border: $border-gray-color solid;
              border-width: 1rpx 1rpx 0 0;
              transform: rotate(45deg);
              display: inline-block;
            }
          }
        }
        .swiper-line {
          width: 100%;
          height: 1rpx;
          opacity: 0.2;
          background: #fff;
        }
        .swiper-tip {
          font-size: 22rpx;
          color: #ffffff;
          line-height: 22rpx;
          opacity: 0.8;
          padding-top: 20rpx;
          width: fit-content;
          margin: 0 auto;
        }
        &.swiperend:after {
          content: '已结束';
          border-radius: 25rpx;
          font-size: 32rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          color: #fff;
          position: absolute;
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          background: rgba(0, 0, 0, 0.6);
        }
      }
      .swiper-item-more {
        width: 600rpx;
        height: 255rpx;
        border-radius: 25rpx;
        padding: 24rpx 40rpx 0rpx 32rpx;
        background-image: linear-gradient(134deg, #e2e2e2 0%, #b0b0b0 100%);
        position: relative;
        .tit {
          font-size: 30rpx;
          color: $level1-font-color;
          line-height: 30rpx;
          margin-top: 16rpx;
        }
        .img {
          width: 120rpx;
          height: 96rpx;
          position: absolute;
          bottom: 0;
          right: 40rpx;
        }
      }

      @each $type, $bgimg in (red, 'https://i1.mallcoo.cn/sp_mall/64z4tb42-ac45-4a00-9542-b877a7b65cfc.png'), (brown, 'https://i1.mallcoo.cn/sp_mall/6dz6tdb9-e290-4ebd-ba37-aaf1f0415974.png'),
        (yellow, 'https://i1.mallcoo.cn/sp_mall/6czatfff-9df3-41da-a5ec-8c28f3ba0544.png'), (blue, 'https://i1.mallcoo.cn/sp_mall/69zate6d-4622-4f9b-acd1-3ec3e9d87161.png'),
        (pink, 'https://i1.mallcoo.cn/sp_mall/6cz4t383-f854-4646-a130-778be77a3c89.png')
      {
        .swiper-#{$type} {
          background: url($bgimg) no-repeat left top;
          background-size: 100% auto;
          background-color: transparent;
        }
      }

      .dots {
        width: fit-content;
        height: 20rpx;
        display: flex;
        flex-direction: row;
        margin: 24rpx auto 0;
        /*未选中时的小圆点样式 */
        .dot {
          width: 10rpx;
          height: 10rpx;
          border-radius: 50%;
          margin-right: 12rpx;
          background-color: #ccc;
          /*选中以后的小圆点样式  */
          &.active {
            width: 10rpx;
            height: 10rpx;
            background-color: #666;
          }
        }
      }
    }
  }

  .rewardDetail {
    padding: 56rpx 48rpx;
  }

  .rewardTit {
    font-size: 32rpx;
    color: $level1-font-color;
    letter-spacing: 0;
    line-height: 32rpx;
    font-weight: $font-weight-bold;
    margin-bottom: 10rpx;
  }
  .rewardInfo {
    padding-bottom: 60rpx;
  }
  .rewardpop {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    z-index: 100;
    .rewardpop-layout {
      background: #f4f4f4;
      width: 654rpx;
      height: 804rpx;
      border-radius: 32rpx;
      padding: 60rpx 32rpx 0 32rpx;
      .rewardpop-tit {
        font-size: 32rpx;
        color: $level1-font-color;
        letter-spacing: 0;
        text-align: center;
        line-height: 32rpx;
        font-weight: 600;
        padding-bottom: 10rpx;
      }
      .rewardpop-list {
        height: 92%;
      }
      .rewardpop-list-txt1 {
        font-size: 24rpx;
        color: $level2-font-color;
        &.rewardpop-listpad {
          padding-top: 35rpx;
        }
        &.rewardpop-style1 {
          padding-left: 10rpx;
          position: relative;
          bottom: 6rpx;
        }
        &.rewardpop-style2 {
          padding-top: 12rpx;
        }
      }
      .rewardpop-list-item {
        height: 128rpx;
        background: white;
        border-radius: 16rpx;
        margin-top: 15rpx;
        display: flex;
        flex-direction: row;
        align-items: center;
        padding-left: 32rpx;
        position: relative;
      }
      .rewardpop-list-img {
        width: 64rpx;
        height: 64rpx;
        flex-shrink: 0;
        margin-right: 24rpx;
      }
      .img-gray {
        -webkit-filter: grayscale(100%);
      }
      .rewardpop-list-txt2 {
        max-width: 380rpx;
        font-size: 32rpx;
        color: $level1-font-color;
        letter-spacing: 0;
        line-height: 32rpx;
        display: inline-block;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }
      .rewardpop-list-img2 {
        width: 88rpx;
        height: 78rpx;
        position: absolute;
        right: 0;
        bottom: 0;
      }
    }
  }
  .tipbox {
    position: absolute;
    left: 50%;
    bottom: -200rpx;
    transform: translateX(-50%);
    width: 100%;
    .tip {
      color: #fff;
      text-align: center;
      font-size: 32rpx;
    }
    .uicon-close {
      display: block;
      margin: 50rpx auto 0;
      text-align: center;
      font-size: 80rpx;
      &:before {
        color: #fff;
      }
    }
  }
  ::v-deep .sharebar1 {
    padding: 0;
  }
</style>
