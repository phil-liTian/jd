<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="我的钱包" backgroundValue="transparent"></mc-head>
    <!-- #ifdef MP-ALIPAY -->
    <!-- 扫码直登首屏(pageStack===1)时，iOS原生胶囊不显示"返回首页"，此处可拖动兜底 -->
    <view v-if="showAlipayHome" class="alipay-home-btn" :style="homeBtnStyle"
      @touchstart="onHomeTouchStart"
      @touchmove.stop.prevent="onHomeTouchMove"
      @touchend.stop="onHomeTouchEnd">
      <text class="uiconfont uicon-home"></text>
    </view>
    <!-- #endif -->
    <view class="mywallet gl_hd" :style="wrapStyle">
      <view class="storedinner" v-show="showpage">
        <view class="stored-swiper" @click="gotoPage" :data-url="baseInfo.walletSysfunctionResUrl">
          <image :src="baseInfo.myWalletPostPic"></image>
        </view>
        <!--个人信息-->
        <view class="myInfo">
          <view class="info_name"> {{ userinfo.nickName }}的钱包 </view>
          <view class="info_mid">
            <view class="mid_one" @click="showMoney = !showMoney">通用账户余额（元）<view
                :class="showMoney ? 'uiconfont uicon-visible' : 'uiconfont uicon-mimayincang'"></view>
            </view>
            <view class="mid_two">
              <view class="mtleft">{{ showMoney ? userinfo.totalGeneralAmount : '****' }}</view>
              <view @click="gotoPage" data-url="v/alipayfund/fundlist" class="mtright">钱包列表</view>
            </view>
            <view v-if="userinfo.totalGeneralAmount > 0" class="mid_three" @click="gotoPage"
              data-url="v/alipayfund/fundlist?pgtype=mywallet"> 查看明细<view class="uiconfont uicon-arrow-right-copy">
              </view>
            </view>
          </view>
          <view class="info_three">
            <view class="thitem" v-for="(item, index) in urlList" :key="index" @click="gotoPage" :data-url="item.url">
              <image class="thitem_img" :src="item.img"></image>
              <view class="thitem_sub">{{ item.sub }}</view>
            </view>
          </view>
        </view>
        <!--跳转链接-->
        <view class="linkbars">
          <view class="link_item" @click="gotoPage" :data-url="item.sysFunctionUrl"
            v-for="(item, index) in baseInfo.sysFunctionModelList" :key="index">
            <image class="linkimg" :src="item.image"></image>
            <!-- <view class="linkbtm">{{ item.title }}</view> -->
          </view>
        </view>
        <!-- 钱包宣传页 -->
        <view class="richveiw" v-if="!!baseInfo.myWalletPublicize">
          <mc-richtext :text="baseInfo.myWalletPublicize"></mc-richtext>
        </view>
        <!--客服-->
        <view class="conservice" @click="openPhoneModal"><i class="uiconfont uicon-tel"></i>联系客服</view>
        <mc-phonemodal :isShow="isShowPhoneModal" :phone="baseInfo.serviceTel" @close="closePhoneModal">
        </mc-phonemodal>

        <!--协议-->
        <view class="dealbox">
          <view class="item" @click="useRule" v-if="baseInfo.useDesc">使用须知</view>
          <view class="item" @click="gotoPage" data-url="v/general/customeagreement?agreementType=alipayfund"
            v-if="baseInfo.comLicen">隐私协议</view>
        </view>
      </view>
    </view>

    <!-- 使用须知弹窗 -->
    <mc-modal ref="agreeContent">
      <view class="usecon">{{ baseInfo.useDesc }}</view>
    </mc-modal>

    <!-- 授权弹窗 -->
    <mc-modal ref="authDialog">
      <view class="authcontent">
        <view class="closeico" @click="closepop"></view>
        <view class="t1">感谢您选择{{ baseInfo.name }}服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text
            class="fc_default" @click="gotoPage"
            data-url="v/general/customeagreement?agreementType=alipayfund">《服务协议和隐私政策》</text>，以便我们向您提供更优质的服务！
          为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view>
        <view class="t2">*根据法律规定，您若不同意将无法使用{{ baseInfo.name }}相关功能</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
import mcRichtext from '@/components/mc-richtext/mc-richtext'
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
      orderUrl: `v/alipayfund/orderList`,
      //我的订单
      isShowPhoneModal: false,
      //电话弹框
      isCardBind: false,

      cardStyleList: [],
      //用于卡绑定调接口
      authdata: '',
      showMoney: false,
      urlList: [
        { img: 'https://i1.mallcoo.cn/sp_mall/74u7zb96-aa62-489e-b19c-0cc81c7f8571.png', sub: '附赠权益', url: 'v/alipayfund/rewardlist' },
        { img: 'https://i1.mallcoo.cn/sp_mall/7du0z3ae-52c6-4747-a914-b8aa71fcde8d.png', sub: '卡密绑定', url: 'v/alipayfund/getCardList' },
        { img: 'https://i1.mallcoo.cn/sp_mall/7fu9z266-e52d-4256-9b4c-bb54835fb347.png', sub: '消费记录', url: 'v/alipayfund/consumeRecord' },
        { img: 'https://i1.mallcoo.cn/sp_mall/70u7z4f6-0ee3-40a7-bcb1-a505307318af.png', sub: '转入记录', url: 'v/alipayfund/orderList' },
      ],
      showpage: false,
      // 可拖动兜底首页按钮状态
      homeBtnX: -1, // -1 表示未拖动，使用默认左上角位置
      homeBtnY: -1,
      homeBtnTouchStartX: 0, // touchstart 时的触摸点
      homeBtnTouchStartY: 0,
      homeBtnHasMoved: false, // 本次触摸是否发生过拖动
    }
  },

  components: { mcRichtext },
  props: {},

  computed: {
    // 扫码直登首屏(pageStack===1)时，iOS原生胶囊不显示"返回首页"，需兜底
    showAlipayHome() {
      return getCurrentPages().length === 1
    },
    // 状态栏高度，用于初始位置对齐原生胶囊
    alipayStatusBarHeight() {
      return this.$store.getters.systemInfo?.statusBarHeight || 0
    },
    // 按钮位置：未拖动时用默认位置(左上角，对齐原生胶囊)，拖动后用记录的坐标
    homeBtnStyle() {
      const defaultTop = this.alipayStatusBarHeight + 6
      const top = this.homeBtnY >= 0 ? this.homeBtnY : defaultTop
      const left = this.homeBtnX >= 0 ? this.homeBtnX : 16
      return `left:${left}px;top:${top}px;`
    },
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad() {
    this.getbaseinfo()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {
    this.getmywallet()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },
  methods: {
    // 兜底首页按钮：触摸开始，记录触摸起点，置为未拖动
    onHomeTouchStart(e) {
      this.homeBtnHasMoved = false
      const touch = e.touches[0]
      this.homeBtnTouchStartX = touch.clientX
      this.homeBtnTouchStartY = touch.clientY
    },
    // 兜底首页按钮：拖动
    onHomeTouchMove(e) {
      const touch = e.touches[0]
      const sys = this.$store.getters.systemInfo || {}
      const winW = sys.windowWidth || 375
      const winH = sys.windowHeight || 667
      const btnW = 32
      const btnH = 32
      const margin = 8
      // 触摸点相对起点的偏移即为按钮左上角的位移
      let x = touch.clientX - this.homeBtnTouchStartX + (this.homeBtnX >= 0 ? this.homeBtnX : 16)
      let y = touch.clientY - this.homeBtnTouchStartY + (this.homeBtnY >= 0 ? this.homeBtnY : this.alipayStatusBarHeight + 6)
      // 边界约束
      x = Math.max(margin, Math.min(x, winW - btnW - margin))
      y = Math.max(margin, Math.min(y, winH - btnH - margin))
      this.homeBtnX = x
      this.homeBtnY = y
      this.homeBtnHasMoved = true
    },
    // 兜底首页按钮：触摸结束，未拖动则触发点击回首页
    onHomeTouchEnd() {
      if (!this.homeBtnHasMoved) {
        this.goHome()
      }
    },
    // 返回首页
    goHome() {
      this.$common.goHomePage()
    },
    checkauth() {
      const baseInfo = this.baseInfo
      const authdata = this.authdata
      if (baseInfo.comLicen && !authdata?.grant) {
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

    //获取基础配置
    async getbaseinfo() {
      const res = await this.$axios({
        url: `api/alipaypvc/mallConfig/getByMallId`,
        data: {
          mallId: this.$store.getters.mid,
        },
      })
      if (res.d?.bizCode === 1 && res.d?.data) {
        const result = res.d.data
        this.$common.setCookie(`${this.$store.getters.mid}_fundname`, result.name)
        if (!this.$common.isNullOrEmpty(result)) {
          result.myWalletPostPic = this.$common.formatImgUrl(result.myWalletPoster, 686, 320)
        }
        // result.sysFunctionModelList.forEach((item) => {
        //   item.image = item.image.replace('i1-t', 'i1') // 'https://i1.mallcoo.cn/sp_mall/71ucz869-13d5-4ebc-8bf7-a4a8bca31481.png'
        // })
        if(this.$common.isNullOrEmpty(result.myWalletPublicize) || result.myWalletPublicize === '<p><br></p>'){
          result.myWalletPublicize = ''
        }
        this.baseInfo = result
        this.getAuthState()
      }
    },

    //我的钱包
    async getmywallet() {
      uni.showLoading({ mask: true })
      const res = await this.$axios({
        url: `api/alipaypvc/wallet/get`,
        data: {
          mallId: this.$store.getters.mid,
        },
      })
      uni.hideLoading()
      if (res.d?.bizCode === 1 && res.d?.data) {
        const result = res.d.data
        const str = result.nickName
        result.nickName = str.slice(0, -1).replace(/./g, '*') + str.slice(-1)
        result.avatar = this.$common.formatImgUrl(result.avatar, 180, 180)
        if (!this.$common.isNullOrEmpty(result.balance)) {
          result.balance = this.$common.numFormat(result.balance)
        }
        if (result.unpayOrders > 0) {
          this.orderUrl += '?orderType=2'
        }
        result.totalGeneralAmount = this.$common.isNullOrEmpty(result.totalGeneralAmount) ? 0 : result.totalGeneralAmount
        result.totalGeneralAmountDesc = this.$common.numSeparateFormat(result.totalGeneralAmount)
        this.userinfo = result
        this.showpage = true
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

    //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
    async getAuthState() {
      const res = await this.$axios({
        url: `api/alipaypvc/grantRecord/getByUser`,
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
        url: `api/alipaypvc/GrantRecord/Confirm`,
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
@import './assets/common';

// 扫码直登首屏兜底的"返回首页"按钮(仅支付宝小程序，可拖动)
// 初始置于左上角避开右上角原生胶囊，可拖到屏幕任意位置
.alipay-home-btn {
  position: fixed;
  left: 16px;
  top: 50px;
  z-index: 2001;
  width: 64rpx;
  height: 64rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(255, 255, 255, 0.6);
  border-radius: 50%;

  .uicon-home {
    font-size: 37rpx;
    font-weight: bold;
    color: #333;
  }
}

.mywallet {
  padding-bottom: var(--safe-bottom);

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
    padding: 12rpx 24rpx 48rpx;
    background-repeat: no-repeat;
    background-size: cover;
    background-image: url('https://i1.mallcoo.cn/sp_mall/7bu9zf52-63df-4135-92cb-4cb99ac5e099.png');
    border-radius: 16rpx;
    margin: $padlr_normal 24rpx;

    .info_name {
      font-size: 40rpx;
      color: #000;
      letter-spacing: 0;
      text-align: left;
      line-height: 40rpx;
      font-weight: 600;
    }

    .info_mid {
      margin-top: 72rpx;
      padding: 0 24rpx 32rpx;
      margin-bottom: 48rpx;
      border-bottom: 1px solid rgba(0, 0, 0, 0.1);

      .mid_one {
        display: flex;
        font-size: 26rpx;
        color: #444;

        .uiconfont {
          font-size: 24rpx;
          color: #ccc;
        }
      }

      .mid_two {
        display: flex;
        align-items: center;
        justify-content: space-between;

        .mtleft {
          font-size: 56rpx;
          color: #444;
          font-size: 700;
        }

        .mtright {
          color: $theme-color;
          border: 1px solid $theme-color;
          border-radius: 32rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          padding: 16rpx 32rpx;
        }
      }

      .mid_three {
        font-size: 24rpx;
        color: #666;
        display: flex;

        .uiconfont {
          font-size: 22rpx;
          color: #999;
          // margin-top: 4rpx;
        }
      }
    }

    .info_three {
      display: flex;
      align-items: center;
      justify-content: space-around;

      .thitem {
        display: flex;
        flex-direction: column;
        align-items: center;

        .thitem_img {
          width: 48rpx;
          height: 48rpx;
          margin-bottom: 16rpx;
        }

        .thitem_sub {
          font-size: 24rpx;
          color: #444;
        }
      }
    }
  }

  .linkbars {
    padding: 0 24rpx;
    width: 100%;
    overflow: scroll;
    display: flex;

    .link_item {
      border-radius: 16rpx;
      position: relative;
      margin-right: 24rpx;

      .linkimg {
        width: 212rpx;
        height: 280rpx;
        border-radius: 16rpx;
      }

      .linkbtm {
        position: absolute;
        bottom: 24rpx;
        left: 18rpx;
        background: #fff;
        width: 184rpx;
        height: 70rpx;
        border-radius: 12rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 26rpx;
        color: #444;
        font-weight: 500;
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

  .richveiw {
    background: $white;
    box-shadow: 0 0 16rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 16rpx;
    // padding: 0 36rpx;
    margin: 24rpx;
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

:deep(.mc_p) {
  padding: 0;
}

::v-deep .mc_p {
  padding: 0
}
</style>
