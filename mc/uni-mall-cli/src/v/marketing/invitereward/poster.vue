<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view class="inviteposter" :style="wrapStyle" v-if="isShow">
      <image src="/@sources_i1/sp_mall/7c150712-a415-4b39-a4e8-86904ebbf317.png" class="intopbg" mode="widthFix"> </image>
      <view class="inner">
        <view class="hd">
          <image :src="inviteUserData.Avatar" class="pic"></image>
          <view class="sname">{{ inviteUserData.NickName }}</view>
          <view class="stit">
            <text>给您赠送了一份好礼</text>
          </view>
          <image src="/@sources_i1/sp_mall/60j1faee-661f-4bc2-9bbf-94773d3d31a7.png" class="giftpic"></image>
          <view class="sword">邀您注册{{ mallTitle }}会员</view>
          <button class="getgift" @click="gotoPage" :data-url="url">
            <image src="/@sources_i1/sp_mall//6cgdzf1d-f7ea-44f0-9aa0-6704b5ae245c.png"></image>
            立即点击免费领好礼
          </button>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import siteCommon from '@/libs/utils/config/site.js'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        inviteUid: '',
        inviteUserData: {
          Avatar: '',
          NickName: '',
        },
        //邀请人的信息
        isShow: false,
        url: '',
        //二维码链接
        mallTitle: '',
      }
    },

    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      if (this.$common.isNullOrEmpty(options.uid)) {
        uni.showToast({
          icon: 'none',
          duration: 2000,
          title: '网络异常,请重试',
        })
        return
      }

      if (options.uid == this.$common.getUid()) {
        this.$nextTick(() => {
          this.goRoutePage({ url: `${this.domain}a/custom/${this.mid}/invite/index`, routeType: 'replaceAll' })
        })

        return
      }

      this.inviteUid = this.options.uid

      Promise.all([this.getInvitedUser(), this.getMallLogo()])
        .then((result) => {
          this.isShow = true
        })
        .catch((error) => {
          this.$common.showToast(typeof error == 'undefined' ? '网络异常,请重试' : error)
        })
    },

    methods: {
      getInvitedUser() {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: 'api/invite/invite/GetInvitedUser',
            data: {
              MallID: this.mid,
              InvitedUID: this.inviteUid,
            },
          })
          if (res.m === 1) {
            const data = res.d
            const url = this.domain + 'a/custom/' + this.mid + '/invite/index'
            const avatar = data.Avatar

            if (!this.$common.isNullOrEmpty(avatar)) {
              data.Avatar = this.$common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')
            } else {
              data.Avatar = '/@sources_i1/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            }

            this.inviteUserData = data
            this.url = url

            this.$common.setCookie('_inviterid', this.inviteUid)
            resolve()
          } else {
            reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          }
        })
      },
      //得到商场名称
      getMallLogo() {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: 'api/home/Mall/Get',
            data: {
              ID: this.mid,
            },
          })
          if (res.m === 1) {
            if (res != null && res.d != null) {
              this.mallTitle = res.d.Name || ''
            }

            resolve()
          } else {
            reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          }
        })
      },
      previewImage(e) {
        var current = e.target.dataset.src
        uni.previewImage({
          current: current,
          urls: [current],
        })
      },
    },
  }
</script>
<style>
  page {
    background: url("/@sources_i1/sp_mall/731f02cb-d430-4a2a-9abb-e0a5ca086307.png") no-repeat;
    background-attachment: fixed;
    background-size: 100% 100%;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .inviteposter {
    margin: 0 32rpx 82rpx;
    .intopbg {
      width: 100%;
    }
    .inner {
      background-color: $white;
      border-radius: 32rpx;
      text-align: center;
      padding-bottom: 62rpx;
      margin-top: -60rpx;
      position: relative;
      .hd {
        position: relative;
        top: -60rpx;
        &:after {
          content: '';
          display: block;
          position: absolute;
          right: 0;
          top: 75%;
          transform: translate(0, -50%);
          width: 160rpx;
          height: 260rpx;
          background: url("/@sources_i1/sp_mall/6fjdf33b-5493-41c2-9c40-30a17f58ef42.png") no-repeat;
          background-size: 100% auto;
        }
        .pic {
          width: 128rpx;
          height: 128rpx;
          border-radius: 100%;
          border: 6rpx solid #fff;
          box-shadow: 0 20rpx 30rpx 5rpx rgba(196, 156, 85, 0.3);
        }
        .sname {
          font-size: 32rpx;
          margin: 24rpx 0 32rpx;
        }
        .stit {
          font-size: 40rpx;
          font-weight: $font-weight-bold;
          position: relative;
          text {
            position: relative;
            z-index: 1;
          }
          &:after {
            content: '';
            background: $btn-bg;
            height: 24rpx;
            display: block;
            position: absolute;
            left: 50%;
            transform: translate(-50%, 0);
            bottom: -10rpx;
            width: 386rpx;
          }
        }
        .giftpic {
          width: 318rpx;
          height: 208rpx;
          margin: 60rpx auto 20rpx;
        }
        .sword {
          color: $level2-font-color;
          font-size: $h4-font-size;
        }
        .getgift {
          margin: 64rpx 32rpx 0;
          background-image: $btn-bg;
          border-radius: 48rpx;
          color: #fff;
          font-size: $h2-font-size;
          text-align: center;
          height: 88rpx;
          line-height: 88rpx;
          font-weight: $font-weight-bold;
          box-shadow: 0 20rpx 30rpx 5rpx rgba(196, 156, 85, 0.5);
          position: relative;
          z-index: 1;
          display: flex;
          align-items: center;
          justify-content: center;
          image {
            width: 30rpx;
            height: 40rpx;
            margin-right: 16rpx;
          }
        }
      }
    }
  }
</style>
