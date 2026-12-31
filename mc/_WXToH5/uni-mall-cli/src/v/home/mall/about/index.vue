<template>
  <view>
    <page-meta :page-style="'overflow:' + (isdialogShow ? 'hidden' : 'visible')"></page-meta>
    <mc-head title="关于"></mc-head>
    <view class="aboutus" :style="wrapStyle">
      <view class="hd">
        <image :src="pageData.Logo" class="pic"></image>
        <view class="name">{{ pageData.Name }}</view>
      </view>
      <view class="bd">
        <view class="bar" v-for="(item, index) in userAgreementList" :key="index" @tap="showAgreement" :data-index="index" :data-type="item.Type" :data-disabled="!item.HasLink">
          <mc-richtext :text="item.AgreementName"></mc-richtext>
          <view class="arrow-r" v-if="item.HasLink"></view>
        </view>
        <view class="bar" v-if="isshowpament" @tap="gotoPage" :data-url="paymemberurl">
          {{ payname }}
          <view class="arrow-r"></view>
        </view>
      </view>
      <view class="ft">
        <view class="delebtn" v-if="isUserAccountLogout" @tap="deletap">删除当前账号</view>
        <text>猫酷科技提供技术支持</text>
        <text>Ver {{ currentVersion }}</text>
      </view>
    </view>

    <view :class="'mask ' + (isdialogShow ? 'dis_block' : 'dis_none')" disable-scroll @touchmove.stop.prevent="preventTouchMove"></view>
    <view :class="'mcc-dialog ' + (isdialogShow ? 'dis_block' : 'dis_none')">
      <view class="tit">确认删除当前账号？</view>
      <view class="con">当前账号、会员卡及所有用户数据将被永久删除，账号中的券、{{ jifen }}等相关权益以及待退款项也将被清空且无法恢复和找回。确认要删除当前账号吗？</view>
      <view class="btns">
        <button @tap="confirmdele" :class="'btn1 ' + (isShowSecond ? 'cdown' : '')">{{ isShowSecond ? '同意以上内容并删除此账号(' + second + ')' : '同意以上内容并删除此账号' }}</button>
        <button @tap="confirmcancel" class="btn2">取消</button>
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
        pageData: '',
        //页面数据
        currentVersion: '0.0.0',
        paymemberurl: '',
        isshowpament: false,
        payname: '付费会员开通协议',
        isdialogShow: false,
        //删除弹框显示隐藏
        second: 10,
        //倒计时秒数
        isShowSecond: true,
        isUserAccountLogout: false,
        jifen: '',
        setTimeInterval: '',
        userAgreementList: [],
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'ext', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getMallConfig()
      this.getdata()
      this.getpaymemberdata()
      this.getAgreement()
      this.jifen = this.ext.jifen
      this.currentVersion = this.ext.currentVersion
      this.paymemberurl = this.$store.getters.domain + 'a/vip/' + this.mid + '/order/Agreement?name=&agreementType=payviporder'
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.second > 0 && this.isdialogShow) {
        this.setTimeInterval = setInterval(() => {
          this.countDown()
        }, 1000)
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      preventTouchMove() {},
      async getdata() {
        const res = await this.$axios({
          url: 'api/home/Mall/Get',
          data: {
            ID: this.mid,
          },
        })
        if (res.m === 1) {
          var pageData = ''
          if (res != null && res.d != null) {
            res.d.Logo = this.$common.formatImgUrl(res.d.Logo, 230, 230)
            res.d.dataurl = this.$store.getters.domain + '/a/home/' + this.mid + '/Feedback/List'
            pageData = res.d
          }
          this.pageData = pageData
        }
      },
      async getMallConfig() {
        const res = await this.$axios({
          url: 'api/user/MallCardSetting/GetMallCardSettingAndMallConfig',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          this.isUserAccountLogout = res.d.IsUserAccountLogout
        }
      },
      async getAgreement() {
        const res = await this.$axios({
          url: 'api/user/Agreement/GetNewUserAgreementConfig',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (!res.d.IsOpenUserAgreement) return
          if (res.d.UserAgreement) {
            let userAgreementList = []
            const Type = res.d.Type
            const { ID, AgreementShowType, AgreementName, PrivacyAgreementName, AgreementDiyContent } = res.d.UserAgreement
            if (AgreementShowType === 0) {
              userAgreementList = [
                {
                  AgreementName,
                  Type: 'agre',
                  HasLink: true,
                  IsShow: !!AgreementName,
                  Config: {
                    Title: AgreementName,
                    ID,
                    Type,
                    AgreementShowType,
                  },
                },
                {
                  AgreementName: PrivacyAgreementName,
                  Type: 'private',
                  HasLink: true,
                  IsShow: !!PrivacyAgreementName,
                  Config: {
                    Title: PrivacyAgreementName,
                    ID,
                    Type,
                    AgreementShowType,
                  },
                },
              ]
            } else if (AgreementShowType === 1) {
              userAgreementList = [
                {
                  AgreementName: AgreementDiyContent,
                  Type: 'agre',
                  HasLink: false,
                  IsShow: !!AgreementDiyContent,
                  Config: '',
                },
              ]
            } else if (AgreementShowType === 2) {
              if (res.d.CustomUserAgreementList?.length) {
                userAgreementList = res.d.CustomUserAgreementList.map((item) => {
                  return {
                    AgreementName: item.AgreementName,
                    Type: 'agre',
                    HasLink: true,
                    IsShow: !!item.AgreementName && item.IsAgreementContent,
                    Config: {
                      Title: item.AgreementName,
                      ID: item.ID,
                      Type,
                      AgreementShowType,
                    },
                  }
                })
              }
            }
            this.userAgreementList = userAgreementList.filter((item) => item.IsShow)
          }
        }
      },
      async getpaymemberdata() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/MemberPro/MemberProCheck`,
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.IsGranted) {
          this.isshowpament = true
          if (!this.$common.isNullOrEmpty(res.d.Name)) {
            this.payname = res.d.Name + '开通协议'
          }
        }
      },
      showAgreement: function (e) {
        const { type, index, disabled } = e.currentTarget.dataset
        const config = this.userAgreementList[index].Config
        if (disabled) return
        this.$common.goRoutePage({
          url: '/v/general/customeagreement',
          query: {
            agreementType: type,
            config: encodeURIComponent(encodeURIComponent(JSON.stringify(config))), // 编两次码，解决goPage跳转问题，后续处理了此处只需编一次码
          },
        })
      },
      deletap: function () {
        this.isdialogShow = true
        this.isShowSecond = true
        this.second = 10

        var setTimeInterval = setInterval(() => {
          this.countDown()
        }, 1000)
        this.setTimeInterval = setTimeInterval
      },
      countDown: function () {
        let second = this.second
        if (second > 0) {
          second--
          this.second = second
        } else {
          this.isShowSecond = false
          clearInterval(this.setTimeInterval)
        }
      },
      confirmcancel: function () {
        this.isdialogShow = false
        clearInterval(this.setTimeInterval)
      },
      async confirmdele() {
        const isShowSecond = this.isShowSecond

        if (!isShowSecond) {
          const requestData = {
            UserID: this.$store.getters.uid,
            OpenID: this.appId,
            MiniOpenID: this.$store.getters.miniOpenId,
            MallID: this.mid,
            SNSType: this.$store.state.base.snsType,
          }
          const res = await this.$axios({
            url: 'api/user/user/UserAccountLoginOff',
            data: requestData,
          })
          if (res.m === 1) {
            //清除本地保存的uid token phone
            this.$store.commit('user/cleanStorage')
            this.$common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            // #ifdef H5
            this.$common.goHomePage()
            // #endif
            // #ifndef H5
            this.$common.goRoutePage({ url: `${this.$store.getters.domain}a/user/${this.$store.getters.mid}/center`, routeType: 'replaceAll' })
            // #endif
          } else {
            this.$common.showToast(res.e)
          }
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: $block-bg-white;
  }
  .aboutus {
    height: 100%;
    .hd {
      .pic {
        display: block;
        width: 102rpx;
        height: 102rpx;
        margin: 80rpx auto 16rpx;
      }
      .name {
        color: $gray-500;
        font-size: $h3-font-size;
        text-align: center;
      }
    }
    .bd {
      padding: 0 80rpx 270rpx;
      margin-top: 160rpx;
      .bar {
        display: flex;
        justify-content: space-between;
        padding: 42rpx 0;
        font-size: $h4-font-size;
        color: $gray-500;
        word-break: break-all;
        align-items: center;
        &:not(:last-child) {
          border-bottom: 1rpx $border-gray-color solid;
        }
      }
    }
    .ft {
      color: $gray-300;
      position: fixed;
      bottom: 80rpx;
      left: 0;
      right: 0;
      text-align: center;
      .delebtn {
        background: #eee;
        width: 240rpx;
        line-height: 70rpx;
        margin: 0 auto 46rpx;
        text-align: center;
        border-radius: 35rpx;
        color: #444;
      }
      text {
        display: block;
        line-height: 34rpx;
      }
    }
  }

  /*删除账号弹框*/
  .mcc-dialog {
    width: 590rpx;
    background: #fff;
    border-radius: 10rpx;
    padding: 43rpx 28rpx 48rpx;
    z-index: 100;
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    .tit {
      font-size: 32rpx;
      text-align: center;
      margin-bottom: 28rpx;
    }
    .con {
      font-size: 28rpx;
      color: #999;
      line-height: 40rpx;
    }
    .btns button {
      font-size: 28rpx;
      border-radius: 48rpx;
      border-radius: 48rpx;
      display: flex;
      height: 80rpx;
      align-items: center;
      justify-content: center;
    }
    .btn1 {
      background: #f9f9f9;
      border: 1rpx #e1e1e1 solid;
      margin-top: 36rpx;
      margin-bottom: 14rpx;
      color: #444;
      &.cdown {
        background: #ddd;
        border: 0;
        color: #fff;
      }
    }
    .btn2 {
      background-image: $btn-bg;
      color: #fff;
    }
  }
</style>
