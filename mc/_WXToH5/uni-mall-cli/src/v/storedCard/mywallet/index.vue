<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="我的钱包" backgroundValue="transparent"></mc-head>
    <view class="mywallet gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="stored-swiper">
          <image :src="baseInfo.myWalletPostPic"></image>
        </view>

        <!--个人信息-->
        <view class="myInfo">
          <view class="info">
            <view class="lcon">
              <view class="pic">
                <image :src="userinfo.avatar"></image>
              </view>
              <view class="con">
                <view class="tit">{{ userinfo.userName }}</view>
                <view class="stit" v-if="userinfo.balance"
                  ><text class="t1">当前余额</text><text class="t2">{{ userinfo.balance }}元</text>
                  <view class="uiconfont uicon-refresh" @click="refreshMember"></view>
                </view>
              </view>
            </view>
          </view>
          <view class="btns">
            <view class="item" @click="gotoPage" data-url="v/storedCard/index/index">储值卡商店</view>
            <view class="item" @click="gotoPage" data-url="v/storedCard/storedlist/index">我的卡包</view>
          </view>
        </view>

        <!--跳转链接-->
        <view class="linkbars">
          <view class="bar" @click="cardbind">
            <label>实体卡绑定</label>
            <text class="tags" v-if="userinfo.entityCardCount > 0">已绑定{{ userinfo.entityCardCount }}张</text>
          </view>
          <view class="bar" @click="gotoPage" :data-url="orderUrl">
            <label>我的订单</label>
            <text class="tags" v-if="userinfo.unPayOrderCount > 0">待支付{{ userinfo.unPayOrderCount }}</text>
          </view>
          <view class="bar" @click="gotoPage" data-url="v/storedCard/consumeRecord/index">
            <label>消费记录</label>
          </view>
          <view class="bar" @click="gotoPage" data-url="v/storedCard/transferRecord/index">
            <label>转赠记录</label>
          </view>
        </view>

        <!--客服-->
        <view class="conservice" @click="openPhoneModal"><i class="uiconfont uicon-tel"></i>联系客服</view>
        <mc-phonemodal :isShow="isShowPhoneModal" :phone="baseInfo.phone" @close="closePhoneModal"> </mc-phonemodal>

        <!--协议-->
        <view class="dealbox">
          <view class="item" @click="useRule" v-if="baseInfo.notice">使用须知</view>
          <view class="item" @click="gotoPage" data-url="v/general/customeagreement?agreementType=storecard" v-if="baseInfo.grantNeed">隐私协议</view>
        </view>
      </view>
    </view>

    <!-- 使用须知弹窗 -->
    <mc-modal ref="agreeContent">
      <view class="usecon">{{ baseInfo.notice }}</view>
    </mc-modal>

    <!--实体卡绑定弹框-->
    <mc-dialog @HandleConfirm="HandleConfirm" @HandleCanle="hidecardpop" :isShow="isCardBind" :content="DialogContent">
      <view class="cardcontent">
        <view class="item">
          <view class="tit">实体卡卡号</view>
          <input type="text" placeholder="请输入实体卡卡号" class="cinput" maxlength="30" @input="bindNo" :value="binddata.cardNo" />
        </view>
        <view class="item">
          <view class="tit">实体卡密码</view>
          <input type="password" placeholder="请输入实体卡密码" class="cinput" maxlength="30" @input="bindPwd" :value="binddata.cardPwd" />
        </view>
        <view class="item">
          <view class="tit">挑选卡样</view>
          <scroll-view class="buyswiper" scroll-x="true">
            <view class="procards">
              <view v-for="(item, index) in cardStyleList" :key="index" :class="'pbar ' + (curindex == index ? 'cur' : '')" @click="chosecard" :data-index="index" :data-current="curindex">
                <image :src="item.pic" class="img"></image>
              </view>
            </view>
          </scroll-view>
        </view>
      </view>
    </mc-dialog>

    <!--绑定卡失败-->
    <mc-modal ref="bindcardfail"></mc-modal>

    <!-- 授权弹窗 -->
    <mc-modal ref="authDialog">
      <view class="authcontent">
        <view class="closeico" @click="closepop"></view>
        <view class="t1"
          >感谢您选择储值卡服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text class="fc_default" @click="gotoPage" data-url="v/general/customeagreement?agreementType=storecard"
            >《服务协议和隐私政策》</text
          >，以便我们向您提供更优质的服务！ 为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view
        >
        <view class="t2">*根据法律规定，您若不同意将无法使用储值卡相关功能</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  import mcDialog from '../components/mc-dialog/mc-dialog'
  export default {
    data() {
      return {
        baseInfo: {
          myWalletPostPic: '',
          phone: '',
          notice: false,
          grantNeed: false,
        },
        //基础信息
        userinfo: {
          avatar: '',
          userName: '',
          balance: '',
          entityCardCount: '',
          unPayOrderCount: '',
        },
        //个人信息
        orderUrl: `v/storedCard/order/index`,
        //我的订单
        isShowPhoneModal: false,
        //电话弹框
        isCardBind: false,
        //实体卡绑定
        DialogContent: {
          tit: '实体卡绑定',
          cancleBtn: '',
          //为空时候不显示
          confirmBtn: '立即绑定',
          isShowBottomBtn: true,
          //显示底部按钮
          isShowClose: true, //是否展示X 关闭
        },
        cardStyleList: [],
        //卡样
        curindex: 0,
        ref: true,
        //是否可以刷新会员卡信息
        binddata: {
          cardNo: '',
          cardPwd: '',
          cardStyleId: '',
        },
        //用于卡绑定调接口
        authdata: '',
      }
    },

    components: { mcDialog },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.getbaseinfo()
      this.getcardStyleList()
      this.getAuthState()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      console.log('是否登录', this.$common.isLogin())
      if (!this.$common.isLogin()) {
        //判断是否登录
        const pageUrl = this.pageUrl
        this.$common.goAuthPage({ url: pageUrl })
        return
      }
      this.getmywallet()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    methods: {
      checkauth() {
        const baseInfo = this.baseInfo
        const authdata = this.authdata
        if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                this.confirmAuth()
              } else {
                this.cancelAuth()
              }
            },
          })
        }
      },

      //获取海报
      async getbaseinfo() {
        const res = await this.$axios({
          url: `api/prevaluecard/baseConfig/get`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          let result = res.d.data

          if (!this.$common.isNullOrEmpty(result)) {
            result.myWalletPostPic = this.$common.formatImgUrl(result.myWalletPostPic, 686, 320)
          }

          this.baseInfo = result
          this.checkauth()
        }
      },

      //我的钱包
      async getmywallet() {
        const res = await this.$axios({
          url: `api/prevaluecard/member/myWallet`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          let result = res.d.data

          result.avatar = this.$common.formatImgUrl(result.avatar, 180, 180)

          if (!this.$common.isNullOrEmpty(result.balance)) {
            result.balance = this.$common.numFormat(result.balance)
          }

          if (result.unPayOrderCount > 0) {
            this.orderUrl += '?orderType=3'
          }

          this.userinfo = result
        }
      },

      //使用须知
      useRule() {
        this.$showModal({
          name: 'agreeContent',
          title: '使用须知',
          showCancel: false,
          confirmText: '确定',
        })
      },

      //联系电话
      openPhoneModal() {
        this.isShowPhoneModal = true
      },
      closePhoneModal() {
        this.isShowPhoneModal = false
      },

      //实体卡绑定
      cardbind() {
        this.isCardBind = true
      },

      //关闭实体卡绑定
      hidecardpop() {
        this.isCardBind = false
      },

      //立即绑定
      async HandleConfirm() {
        const cardStyleList = this.cardStyleList
        const binddata = this.binddata

        if (this.$common.isNullOrEmpty(binddata.cardNo)) {
          this.$common.showToast('请输入卡号')
          return
        }

        if (this.$common.isNullOrEmpty(binddata.cardPwd)) {
          this.$common.showToast('请输入密码')
          return
        }

        uni.showLoading({
          title: '绑定中...',
        })

        const res = await this.$axios({
          url: `api/prevaluecard/card/bindEntityCard`,
          data: {
            mallId: this.$store.getters.mid,
            cardNo: binddata.cardNo,
            cardPwd: binddata.cardPwd,
            cardStyleId: binddata.cardStyleId ? binddata.cardStyleId : cardStyleList[0].id,
          },
        })
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.$common.showToast('绑定成功！')
            this.isCardBind = false //绑定成功后跳转到我的卡包页

            setTimeout(() => {
              this.$common.goRoutePage({ url: `v/storedCard/storedlist/index?index=1` })
            }, 500)
          } else {
            binddata.cardNo = ''
            binddata.cardPwd = ''
            this.rBindCard()
            this.isCardBind = false
            this.binddata = binddata
          }
        } else {
          uni.hideLoading()
          binddata.cardNo = ''
          binddata.cardPwd = ''
          this.rBindCard()
          this.isCardBind = false
          this.binddata = binddata
        }
      },

      //绑卡失败弹框
      rBindCard() {
        this.$showModal({
          name: 'bindcardfail',
          title: '绑卡失败',
          showCancel: false,
          confirmText: '重新绑卡',
          content: '实体卡绑定失败，请重试',
          success: (res) => {
            if (res.confirm) {
              this.isCardBind = true
            }
          },
        })
      },

      //获取卡样列表
      async getcardStyleList() {
        const res = await this.$axios({
          url: `api/prevaluecard/cardStyle/getStyleList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
          let result = res.d.data.cardStyleList

          if (!this.$common.isNullOrEmpty(result)) {
            result.forEach((item) => {
              item.pic = this.$common.formatImgUrl(item.pic, 316, 190)
            })
            this.cardStyleList = result
          }
        }
      },

      //选择卡样
      chosecard(e) {
        const idx = e.currentTarget.dataset.index
        const cardStyleList = this.cardStyleList
        const binddata = this.binddata
        binddata.cardStyleId = cardStyleList[idx].id
        this.curindex = idx
        this.binddata = binddata
      },

      //刷新会员卡信息
      async refreshMember() {
        const ref = this.ref

        if (ref) {
          this.ref = false
          const res = await this.$axios({
            url: `api/prevaluecard/member/myWallet`,
            data: {
              MallId: this.$store.getters.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d.data)) {
            let result = res.d.data

            if (!this.$common.isNullOrEmpty(result)) {
              if (!this.$common.isNullOrEmpty(result.balance)) {
                result.balance = this.$common.numFormat(result.balance)
              }
            }

            this.userinfo = result //刷新成功提示

            this.$common.showToast('刷新成功')
          }
        } else {
          uni.showModal({
            content: '请稍后再试',
          })
        }

        setTimeout(() => (this.ref = true), 10000)
      },

      //输入卡号
      bindNo(e) {
        const cardno = e.detail.value
        const binddata = this.binddata
        binddata.cardNo = cardno
        this.binddata = binddata
      },
      //输入密码
      bindPwd(e) {
        const pwd = e.detail.value
        const binddata = this.binddata
        binddata.cardPwd = pwd
        this.binddata = binddata
      },

      //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
      async getAuthState() {
        const res = await this.$axios({
          url: `api/prevaluecard/grantRecord/getByUser`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.authdata = res.d.data
          this.checkauth()
        }
      },

      //关闭授权弹框
      closepop() {
        this.$hideModal({ name: 'authDialog' }) //强制返回
        this.cancelAuth()
      },

      //不同意授权
      cancelAuth() {
        if (getCurrentPages().length === 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          //返回上一页
          uni.navigateBack({
            delta: 1,
          })
        }
      },

      //同意授权
      async confirmAuth() {
        const res = await this.$axios({
          url: `api/prevaluecard/GrantRecord/Confirm`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (!(res.m === 1 && res.d.bizCode === 1)) {
          this.cancelAuth()
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import '../assets/common';
  .mywallet {
    .stored-swiper {
      padding: 0 $padlr_normal;
      image {
        width: 686rpx;
        height: 320rpx;
        border-radius: 16rpx;
        margin-bottom: 30rpx;
      }
    }
    .myInfo {
      padding: 0 24rpx 30rpx;
      background: $white;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx;
      margin: 0 $padlr_normal 24rpx;
      .info {
        display: flex;
        justify-content: space-between;
        padding: 30rpx 0;
        .lcon {
          display: flex;
          align-items: center;
          .pic {
            margin-right: 20rpx;
            image {
              width: 90rpx;
              height: 90rpx;
              border-radius: 100%;
            }
          }
          .con {
            .tit {
              color: #333;
              font-weight: $font-weight-medium;
              font-size: 28rpx;
            }
            .stit {
              margin-top: 12rpx;
              .t1 {
                color: $level2-font-color;
                font-size: 22rpx;
                margin-right: 10rpx;
              }
              .t2 {
                color: $theme-color;
                font-size: 28rpx;
              }
              .uicon-refresh {
                font-size: 26rpx;
                display: inline-block;
                margin-left: 10rpx;
                color: $theme-color;
              }
            }
          }
        }
      }
      .btns {
        display: flex;
        .item {
          background-color: $theme-opacity-color;
          text-align: center;
          color: $theme-color;
          font-size: 28rpx;
          flex: 1;
          border-radius: 40rpx;
          padding: 20rpx 0;
          font-weight: $font-weight-bold;
          &:nth-child(1) {
            margin-right: 32rpx;
          }
        }
      }
    }

    .linkbars {
      background: $white;
      box-shadow: 0 0 16rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx;
      padding: 0 36rpx;
      margin: 0 $padlr_normal;
      .bar {
        padding: 28rpx 0;
        padding-right: 30rpx;
        position: relative;
        display: flex;
        justify-content: space-between;
        align-items: center;
        &:not(:last-child) {
          border-bottom: 1rpx $border-gray-color solid;
        }
        &:after {
          content: '';
          display: inline-block;
          width: 14rpx;
          height: 14rpx;
          border: #999 solid;
          border-width: 1rpx 1rpx 0 0;
          position: absolute;
          right: 12rpx;
          top: 50%;
          transform: translate(0, -50%) rotate(45deg);
        }
        label {
          font-size: 28rpx;
          color: $black;
        }
        .tags {
          background-color: $theme-opacity-color;
          color: $theme-color;
          font-weight: $font-weight-bold;
          padding: 10rpx 20rpx;
          border-radius: 20rpx;
        }
      }
    }

    .conservice {
      margin: 48rpx auto 30rpx;
      background: #f0f0f0;
      border-radius: 32rpx;
      width: 206rpx;
      line-height: 64rpx;
      text-align: center;
      .uicon-tel {
        font-size: 24rpx;
        margin-right: 10rpx;
        display: inline-block;
      }
    }

    .dealbox {
      text-align: center;
      display: flex;
      justify-content: center;
      .item {
        color: #56b9f2;
        padding: 20rpx 40rpx;
      }
    }
  }

  //协议弹框
  .usecon {
    padding: 30rpx 16rpx 20rpx;
    text-align: center;
    font-size: 28rpx;
  }

  //实体卡绑定
  .cardcontent {
    .item {
      font-size: 28rpx;
      margin-bottom: 24rpx;
      .tit {
        color: $gray-400;
        margin-bottom: 20rpx;
      }
      .cinput {
        background: rgba(0, 0, 0, 0.04);
        border-radius: 48rpx;
        text-align: center;
        padding: 10rpx 0;
        height: 80rpx;
        font-size: 28rpx;
      }
    }
    .buyswiper {
      height: 128rpx;
      width: 100%;
    }
    .procards {
      padding: 10rpx 0;
      white-space: nowrap;
      .pbar {
        margin-right: 24rpx;
        display: inline-block;
        .img {
          width: 180rpx;
          height: 108rpx;
          border-radius: 16rpx;
        }
        &.cur {
          border: 5rpx $theme-color solid;
          border-radius: 22rpx;
          position: relative;
          &:after {
            content: '';
            width: 32rpx;
            height: 32rpx;
            background: $theme-color;
            border-radius: 100%;
            position: absolute;
            right: -14rpx;
            top: -14rpx;
          }
          &:before {
            content: '\e604';
            font-family: 'uiconfont';
            position: absolute;
            right: -8rpx;
            top: -8rpx;
            color: #fff;
            z-index: 1;
            font-size: 20rpx;
          }
        }
      }
    }
  }
</style>
