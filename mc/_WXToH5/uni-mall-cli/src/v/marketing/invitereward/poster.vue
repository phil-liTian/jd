<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view class="inviteposter" :style="[wrapStyle, { backgroundImage: 'url(' + frienddata.bgImg + ')' }]" v-if="isShow">
      <view class="inner">
        <view class="hd">
          <image :src="inviteUserData.Avatar" class="pic"></image>
          <view class="sname">{{ inviteUserData.NickName }}</view>
          <view class="stit">
            <view class="stxt">{{ frienddata.Title }}<view class="sbg"></view></view>
          </view>
          <!--邀请注册-->
          <template v-if="utype == 1">
            <image src="https://i1.mallcoo.cn/sp_mall/60j1faee-661f-4bc2-9bbf-94773d3d31a7.png" class="giftpic"></image>
            <view class="sword">邀您注册{{ mallTitle }}会员</view>
            <view class="userrole" v-if="frienddata.isMember"><view class="iconfont iconhuiyuan"></view>您已经是会员了</view>
            <button class="getgift" @click="recievegift" v-if="!inviteUserData.IsOver">
              <view class="iconfont icondianji"></view>{{ frienddata.Desc }}
            </button>
            <button class="getgift disabled" v-else>活动已结束，感谢您的参与</button>
          </template>
          <!--邀请关注企微-->
          <template v-else>
            <view class="qwbox">
              <view class="qbox"><mc-qycode ref="mcQyCode"></mc-qycode></view>
              <view class="qwtext">长按二维码关注企微领取好礼</view>
            </view>
          </template>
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
        inviteUid: '', //邀请人的UID
        inviteUserData: {}, //邀请人的信息
        isShow: false,
        mallTitle: '',
        utype: '', //邀新配置类型 1=邀请注册 2=邀请关注企微
        itself: '', //本人是否可打开
        isPopShow: false, //关注企微成功弹框
        isPopShow1: false, //已加过企微弹框
        isPopShow2: false, //无有效活动弹框
        frienddata: {}, //落地页配置 {Title,Desc,bgImg,isMember}
        qrCodeConfig: null, //企微二维码组件配置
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
      this.inviteUid = options.uid
      this.utype = options.type
      this.itself = options.ItSelf
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      //邀请人打开发出的邀请链接且没打开邀请人本人关注计算名额选项则跳转邀请首页，打开这选项则本人也可以打开发出的邀请卡片
      if (this.inviteUid == this.$common.getUid() && !this.itself) {
        this.$common.goRoutePage({
          url: `${this.domain}a/custom/${this.mid}/invite/index`,
          routeType: 'reLaunch',
        })
        return
      }
      this.checkIfClearCacheNeeded()
      Promise.all([this.getInvitedUser(), this.getInvitingActivity(), this.getMallLogo()])
        .then(() => {
          this.isShow = true
          if (this.utype == 2) {
            this.$refs.mcQyCode.init(this.qrCodeConfig)
            if (!this.$common.isLogin()) {
              //未登录则跳去登录之后回到当前页
              var redirect =
                this.domain + 'a/custom/' + this.mid + '/invite/poster?type=' + this.utype + '&uid=' + this.inviteUid + '&from=singlemessage'
              let Url = this.domain + 'a/user/' + this.mid + '/login?redirectUrl=' + encodeURIComponent(redirect)
              this.$common.goRoutePage({ url: Url, routeType: 'redirectTo' })
              return
            } else {
              //必须登录后再调用
              this.isAddedQw()
            }
          }
        })
        .catch((error) => {
          if (typeof error == 'undefined') {
            this.$common.showToast('网络异常,请重试')
          } else {
            this.isPopShow2 = true
            this.showPop('isPopShow2')
          }
        })

      //用户已登录，查询用户是否是会员
      if (this.$common.isLogin()) {
        this.getUserAndMallCard()
      }
    },

    methods: {
      //判断企微配置的活动查询是否已加过企微
      isAddedQw() {
        this.$axios({
          url: 'api/invite/invite/WeChatInviteSuccess',
          data: {
            MallID: this.mid,
            InvitedUID: this.inviteUid || this.$common.getCookie('_inviterid'),
          },
        })
          .then((res) => {
            //如果是企微配置则先去查询该用户是否已经加过企微，没加企微显示企微码，如果已经加过企微，则跳去奖励列表
            if (res.m === 1) {
              //弹框出现过以后就不用再显示了
              if (this.isPopShow) return
              this.isPopShow = true
              this.showPop('isPopShow')
            }
          })
          .catch((res) => {
            this.$refs.mcQyCode.init(this.qrCodeConfig)
            if (res && res.m == 999) {
              this.isPopShow1 = true
              this.showPop('isPopShow1')
            }
          })
      },

      //弹框统一用 uni.showModal 替代原生 mc-confirm
      showPop(type) {
        const configMap = {
          isPopShow: {
            title: '提示',
            content: '恭喜您已成功关注企微',
            showCancel: true,
            confirmText: '我的奖励',
            confirmCallBack: () => this.confirmOrder(),
          },
          isPopShow1: {
            title: '提示',
            content: '您已在其他活动中添加过企微，无法重复参与哦',
            showCancel: false,
            confirmText: '关闭',
            confirmCallBack: () => this.confirmOrder(),
          },
          isPopShow2: {
            title: '提示',
            content: '当前无有效的邀请活动',
            showCancel: false,
            confirmText: '关闭',
            confirmCallBack: () => this.confirmOrder2(),
          },
        }
        const config = configMap[type] || {}
        uni.showModal({
          title: config.title,
          content: config.content,
          showCancel: config.showCancel,
          confirmText: config.confirmText,
          success: (res) => {
            if (res.confirm && config.confirmCallBack) {
              config.confirmCallBack()
            }
          },
        })
      },

      //跳去奖励列表页
      confirmOrder() {
        this.$common.goRoutePage({ url: `${this.domain}a/custom/${this.mid}/invite/reward` })
      },

      //跳去首页
      confirmOrder2() {
        this.$common.goHomePage('reLaunch')
      },

      getInvitingActivity() {
        return new Promise((resolve, reject) => {
          this.$axios({
            url: 'api/invite/Invite/GetInvitingActivityByOnLine',
            data: {
              MallID: this.mid,
            },
          })
            .then((res) => {
              const data = res.d
              //落地页数据
              let result = (data && data.FriendShareContent) || {}
              result.Title = !this.$common.isNullOrEmpty(result.Title) ? result.Title : '给您赠送了一份好礼'
              result.Desc = !this.$common.isNullOrEmpty(result.Desc) ? result.Desc : '立即点击免费领好礼'
              result.bgImg = !this.$common.isNullOrEmpty(result.Poster)
                ? this.$common.formatImgUrl(result.Poster, 750, 1624, 3, 80, 'jpg')
                : 'https://i1.mallcoo.cn/sp_mall/7fy1d185-88fe-4074-86a3-760cf37500b6.png'
              this.frienddata = result
              resolve()
            })
            .catch((res) => {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: (res && (res.e || res.errMsg)) || '网络异常,请重试',
              })
              setTimeout(() => {
                uni.navigateBack({ delta: 1 })
              }, 1500)
              reject(res)
            })
        })
      },

      getUserAndMallCard() {
        this.$axios({
          url: 'api/custom/common/GetUserAndMallCard',
          data: {
            MallID: this.mid,
          },
        })
          .then((res) => {
            const data = res.d
            const frienddata = { ...this.frienddata }
            if (!this.$common.isNullOrEmpty(data.CardNo)) {
              frienddata.isMember = true
              frienddata.Desc = '立即邀新得奖励'
            } else {
              frienddata.isMember = false
            }
            this.frienddata = frienddata
          })
          .catch(() => {
            console.log('GetUserAndMallCard----获取用户信息失败')
          })
      },

      getInvitedUser() {
        return new Promise((resolve, reject) => {
          this.$axios({
            url: 'api/invite/invite/GetActivityAndInvitedUser',
            data: {
              MallID: this.mid,
              InvitedUID: this.inviteUid || this.$common.getCookie('_inviterid'),
            },
          })
            .then((res) => {
              const data = res.d
              const avatar = data.Avatar
              if (!this.$common.isNullOrEmpty(avatar)) {
                data.Avatar = this.$common.formatImgUrl(avatar, 130, 130, 1, 80)
              } else {
                data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
              }
              this.inviteUserData = data
              this.utype = data && data.BusinessConfigId !== 0 ? 2 : 1
              if (!this.$common.isNullOrEmpty(data.BusinessConfigId)) {
                this.qrCodeConfig = {
                  businessConfigId: data.BusinessConfigId,
                  extend: {
                    codeType: 4,
                    width: 324,
                    height: 324,
                  },
                }
              }
              resolve()
            })
            .catch((res) => {
              reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            })
        })
      },

      //点击领取按钮
      recievegift() {
        //只有点击按钮时才记录cookie
        this.$common.setCookie('_inviterid', this.inviteUid)
        var redirect = this.domain + 'a/custom/' + this.mid + '/invite/index?type=' + this.utype + '&uid=' + this.inviteUid
        let Url = this.domain + 'a/user/' + this.mid + '/login?redirectUrl=' + encodeURIComponent(redirect)
        this.$common.goRoutePage({ url: Url, routeType: 'redirectTo' })
      },

      //得到商场名称
      getMallLogo() {
        return new Promise((resolve, reject) => {
          this.$axios({
            url: 'api/home/Mall/Get',
            data: {
              ID: this.mid,
            },
          })
            .then((res) => {
              if (res != null && res.d != null) {
                this.mallTitle = res.d.Name || ''
              }
              resolve()
            })
            .catch((res) => {
              reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            })
        })
      },

      // 打开小程序时检查是否超过7天
      checkIfClearCacheNeeded() {
        uni.getStorage({
          key: 'Cookie_InviterID',
          success: (res) => {
            const firstUseDate = new Date(res.data)
            const currentDate = new Date()
            const diffTime = Math.abs(currentDate - firstUseDate)
            const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24))

            if (diffDays > 7) {
              // 超过7天，清除缓存
              this.clearCache()
            }
          },
          fail: () => {
            // 首次使用，设置当前日期为首次使用日期
            const currentDate = new Date()
            uni.setStorage({
              key: 'Cookie_InviterID',
              data: currentDate.toISOString(),
            })
          },
        })
      },

      // 清除缓存
      clearCache() {
        uni.clearStorage() // 清除所有本地数据
      },
    },
  }
</script>
<style>
  page {
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .inviteposter {
    padding: 0 32rpx 82rpx;
    background-repeat: no-repeat;
    background-attachment: fixed;
    background-size: 100% 100%;
    min-height: 100vh;
    .inner {
      background-color: $white;
      border-radius: 32rpx;
      text-align: center;
      padding-bottom: 62rpx;
      margin-top: 280rpx;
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
          background: url(https://i1.mallcoo.cn/sp_mall/6fjdf33b-5493-41c2-9c40-30a17f58ef42.png) no-repeat;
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
          padding: 0 30rpx;
          .stxt {
            position: relative;
            z-index: 1;
            display: inline-block;
            .sbg {
              background: $btn-bg;
              height: 24rpx;
              z-index: -1;
              margin-top: -15rpx;
            }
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
          margin-bottom: 64rpx;
        }
        .userrole {
          color: $theme-color;
          border-radius: 16rpx;
          background: rgba($theme-color, 0.1);
          font-size: $h4-font-size;
          padding: 0 24rpx;
          line-height: 64rpx;
          display: inline-block;
          margin-bottom: 24rpx;
          .iconfont {
            display: inline-block;
            font-size: 36rpx;
            margin-right: 8rpx;
            vertical-align: top;
          }
        }
        .getgift {
          margin: 0 32rpx;
          background-image: $btn-bg;
          border-radius: 48rpx;
          color: #fff;
          font-size: $h2-font-size;
          text-align: center;
          padding: 30rpx 0;
          font-weight: $font-weight-bold;
          box-shadow: 0 20rpx 30rpx 5rpx rgba(196, 156, 85, 0.5);
          position: relative;
          z-index: 1;
          .iconfont {
            display: inline-block;
            font-size: 40rpx;
            margin-right: 16rpx;
          }
          &.disabled {
            background-image: none;
            background: #ddd;
            box-shadow: none;
          }
        }
        .qwbox {
          padding: 50rpx 20rpx;
          .qbox {
            width: 324rpx;
            height: 324rpx;
            margin: 0 auto;
          }
          .qwtext {
            font-size: $h4-font-size;
            color: $level2-font-color;
            text-align: center;
            margin-top: 40rpx;
          }
        }
      }
    }
  }
</style>
