<template>
  <view class="user-view">

    <view class="user-top-view"></view>

    <view class="head-view" :style="{paddingTop:(height*2)+'rpx'} ">
      <view class="gradient-circle">
        <image :src="avatar" class="img-head" mode="aspectFill" @tap="editUserInfo" />
      </view>
      <view class="n-view">
        <view class="name-view" @tap="editUserInfo">{{ nickname }}</view>
        <!-- <view class="tag-vip" v-if="ifVip"></view> -->
      </view>

      <!-- <view class="edit-view" v-if="ifLogin" @tap="editUserInfo"></view> -->
    </view>

    <!-- <view class="to-vip-view" v-if="!ifVip" @tap="editUserInfo"></view>
    <view class="to-level-view" v-if="ifVip" @tap="toLevelInfo"></view> -->

    <view class="info-view" v-if="ifLogin">
      <image class="card-bg" mode="widthFix" src="https://jtminio.chudaoyi.com/hbjt-prod/6gfvxzwexku26ujv8fpo.png" />
<!--      <image class="level"  src="https://jtminio.chudaoyi.com/hbjt-prod/7aiilub56sza26y4er4n.png" />-->
      <view class="level">
        <view class="level-container">
          <image class="level-image"  src="https://jtminio.chudaoyi.com/hbjt-prod/yl4digu1rca973lezf1z.png"></image>
          <text class="level-text">{{mallCardName}}</text>
        </view>
      </view>
      <view class="code" @tap="openMemberCode">
        <image src="https://jtminio.chudaoyi.com/hbjt-prod/6cjbhcn5jup562mxu9qv.png" />
        <text>会员码</text>
      </view>
      <view class="red-bg">
        <view class="wd">权益中心</view>
        <view class="customer" @tap="toMyEquity">
          <text>点击领取会员专属福利</text>
          <view class="triangle"></view>
        </view>
      </view>
    </view>

    <view v-if="!ifLogin" class="login-view"></view>

    <view class="line-view">
      <view class="line" @tap="toPage('/pages/coupon/couponList?tabIndex=2', 1)">
        <view class="val">{{couponNums}}</view>
        <view>卡券</view>
      </view>
      <view @tap="toPointsList">
        <view class="val">{{scores}}</view>
        <view>积分</view>
      </view>
    </view>

    <view class="module-view" v-for="(item0,index0) in moduleList" :key="index0">
      <view class="mode-name">{{ item0.modeName }}</view>
      <view class="item-list">
        <view class="item-module" v-for="(item,index) in item0.itemList" :key="index"
              @tap="toPage(item.url,item0.needLogin)">
          <image class="item-img" :src="item.img" mode="scaleToFill" />
          <view class="item-name">{{ item.name }}</view>
        </view>
        <uni-badge class="num-view" :text="num" v-if="index0==0"/>
      </view>

    </view>

     <view class="bottom-hint-no-more">
          <view class="hint-line"></view>
          <view class="hint-text">湖北高速出行服务平台</view>
          <view class="hint-line"></view>
        </view>

    <view v-if="propShowFlag">
      <page-container
          :show="propShowFlag"
          position="center"
          round="true"
          custom-style="background: rgba(0, 0, 0, 0.5);"
          class="code-container"
      >
        <view class="code-panel">
          <view class="code-title margin-bottom-view">{{"No." + crmId}} {{levelName}}</view>
          <view class="margin-bottom-view" style="width: 200px;">
            <tki-barcode
              ref="barcode"
              :opations="{
                displayValue: false,
                height: 70
              }"
              :val="crmId" unit="px"
            />
          </view>
          <!-- <view class="margin-bottom-view" > -->
            <uv-qrcode ref="qrcode" size="120px" :value="crmId"></uv-qrcode>
          <!-- </view> -->
          <view class="code-desc">使用时请将此页面出示给工作人员</view>
        </view>
        <view class="cross-circle" @tap="propShowFlag = false"></view>
        <view class="bottom-hint-no-more">
          <view class="hint-line"></view>
          <view class="hint-text">湖北高速出行服务平台</view>
          <view class="hint-line"></view>
        </view>
      </page-container>
    </view>
    <my-tabbar currentIndex="3"></my-tabbar>
  </view>
</template>

<script>

import {getUserInfo, getCouponCount, getReadyForUseCount} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      num: 0,
      nickname: '未登录/注册',
      mallCardName:'',
      levelName:'',
      avatar: 'https://jtminio.chudaoyi.com/hbjt-prod/n70m5obpp54p3ilfnhyh.png',
      ifVip: false,
      ifLogin: true,
      couponNums: 0,
      scores: 0,
      crmId: '21312541',
      propShowFlag: false,
      codeUrl: '',
      height: 0,
      recallsNum: 3,
      moduleList: [
        {
          needLogin: 1,
          modeName: '我的优惠券',
          itemList: [
            {
              url: '/pages/coupon/couponList?tabIndex=1',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/4jz2sz4rc72t6ggbva0t.png',
              name: '待领取'
            },
            {
              url: '/pages/coupon/couponList?tabIndex=2',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/w0d2ffbw2mp695m018lc.png',
              name: '待使用'
            },
            {
              url: '/pages/coupon/couponList?tabIndex=3',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/clncc6sxvt7ovayhqkyi.png',
              name: '已使用'
            },
            {
              url: '/pages/coupon/couponList?tabIndex=4',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/pi3dyn30j3618o6o9zhh.png',
              name: '已过期'
            },
          ]
        },
        // {
        //   needLogin: 1,
        //   modeName: '我的订单',
        //   itemList: [
        //     {
        //       url: '/pages/order/myOrder?tabIndex=0',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/m24z4o0scvk11wi4qri7.png',
        //       name: '全部'
        //     },
        //     {
        //       url: '/pages/order/myOrder?tabIndex=1',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/s6px7e0a3bb23cgzv6v7.png',
        //       name: '待使用'
        //     },
        //     {
        //       url: '/pages/order/myOrder?tabIndex=3',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/7nxckgbqqp1ukkir3vzg.png',
        //       name: '售后退款'
        //     }
        //
        //   ]
        // },
        {
          needLogin: 1,
          modeName: '我的服务',
          itemList: [
            {
              url: '/pages/myPage/myCar',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/ulxn1hkckny391uew9ti.png',
              name: '我的爱车'
            },
            // {
            //   url: '/pages/myPage/myCollection',
            //   img: 'https://jtminio.chudaoyi.com/hbjt-prod/gfkfjm2w5v0iwivvn42h.png',
            //   name: '我的收藏'
            // },
            {
              url: '/pages/myPage/claim',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/nrgz2rre9ck04xemsdij.png',
              name: '理赔申请'
            },
            {
              url: '/pages/myPage/feedback',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/wokmgygs5v5iwz2140ql.png',
              name: '意见反馈'
            },
            {
              url: '/pages/myPage/lostAndFoundList',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/tsha665ginr7jbzs3tyx.png',
              name: '失物认领'
            },
            {
              url: '/pages/myPage/agreement?type=privacy_agreement',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/vv62wofixnoz90cbrfg7.png',
              name: '隐私政策'
            },
            {
              url: '/pages/myPage/agreement?type=user_agreement',
              img: 'https://jtminio.chudaoyi.com/hbjt-prod/52zrcjx8qif5jq91qj0r.png',
              name: '用户协议'
            }
          ]
        },
        // {
        //   needLogin: 0,
        //   modeName: '',
        //   itemList: [
        //     {
        //       url: '/pages/myPage/aboutUs',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/7q2qdmgpvuuogswv5wss.png',
        //       name: '关于我们'
        //     },
        //     {
        //       url: '/pages/myPage/agreement?type=user_agreement',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/zksd2z76v4bz6zm8bs0k.png',
        //       name: '用户协议'
        //     },
        //     {
        //       url: '/pages/myPage/agreement?type=privacy_agreement',
        //       img: 'https://jtminio.chudaoyi.com/hbjt-prod/824kdy3ej8ky366ixfys.png',
        //       name: '隐私政策'
        //     }
        //   ]
        // }
      ]
    };
  },
  // components: {
  //   LQrcode
  // },
  computed: {
    couponNum() {
      return this.$store.state.ifLogin
    }
  },

  watch: {
    couponNum(newVal, oldVal) {
      if (newVal) {
        this.getCount()
        this.getInfo();

      }
    }
  },
  onLoad() {
  },
  onShow() {
    if (this.$store.state.ifLogin) {
      this.getCount()
    }

    this.ifLogin = this.$store.state.ifLogin
    this.recallsNum = 3;
    this.getInfo();
  },
  onHide(){
    this.propShowFlag = false;
  },
  onUnload(){
    this.propShowFlag = false;
  },
  methods: {
    getHeight() {
      this.height = wx.getWindowInfo().statusBarHeight + 20;
    },
    getInfo() {
      if (this.recallsNum<=0){
        return;
      }
      let data = {}
      getUserInfo(data).then(res => {
        if (res.errno == 0) {
          this.recallsNum = 3
          uni.setStorageSync("userInfo", res.data)
          this.ifLogin = true
          this.nickname = res.data.nickname ? res.data.nickname : this.hideMobile(res.data.mobile)
          this.avatar = res.data.avatar ? res.data.avatar : this.avatar
          this.levelName = res.data.mallCardName || ''
          if (res.data.mallCardName.length > 6){
            // 截取前六位
            this.mallCardName = res.data.mallCardName.substring(0,6) + '...'
          }else{
            this.mallCardName = res.data.mallCardName || ''
          }
          this.ifVip = res.data.userLevel == 1 ? true : false
          this.scores = Number(res.data.score)
          this.crmId = res.data.crmId
          uni.setStorageSync('ifVip', this.ifVip)
        }else{
           this.recallsNum = this.recallsNum - 1;
           setTimeout(() => {
             this.getInfo();
           }, 1000)
        }
      });
      getReadyForUseCount().then(res => {
        if (res.errno == 0) {
          this.couponNums = res.data
        }
      })
    },

    hideMobile(tel) {
      return tel.substring(0, 3) + '****' + tel.substring(7, 11)
    },

    editUserInfo() {
      this.toPage('/pages/myPage/editUserInfo', 1)
    },

    toLevelInfo() {
      this.toPage('/pages/myPage/myEquity', 1)
    },

    toLoginPage() {
      if (!this.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
      }
    },

    toPage(pageUrl, needLogin) {
      if (pageUrl) {
        if (needLogin == 1 && !this.ifLogin) {
          this.toLoginPage()
        } else {
          uni.navigateTo({
            url: pageUrl
          })
        }

      } else {
        uni.showToast({
          title: '敬请期待',
          icon: 'none'
        });
      }
    },

    toMyEquity() {
      this.toPage('/pages/myPage/myEquity', 1)
    },

    toPointsList() {
      this.toPage('/pages/myPage/pointsList', 1)
    },

    getCount() {
      getCouponCount().then(res => {
        this.num = res.data
      });
    },

    // 打开会员码
    openMemberCode() {
      let that = this;
      that.propShowFlag = true;
    }
  },
  created() {
    this.getHeight();
  }
};
</script>

<style lang="scss" scoped>
.user-view {
  background: #f6f6f7;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;


  .user-top-view {
    width: 100%;
    height: 375rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/d10o74st2nyslgrrv6gc.png");
    background-repeat: no-repeat;
    background-size: 100% 100%;
    padding: 30rpx 20rpx;
    position: absolute;
  }

  .head-view {
    display: flex;
    align-items: center;
    width: 100%;
    padding: 30rpx 60rpx;
    z-index: 100;
    position: relative;

    .gradient-circle {
      display: flex;
      justify-content: center;
      align-items: center;
      width: 100rpx;
      height: 100rpx;
      border-radius: 50%;
      background: #fdfdfd;
      // background-image: linear-gradient(to bottom right, #FFFFFF,#7c1d23,#FFFFFF,#7c1d23,#FFFFFF,#7c1d23,#FFFFFF,#7c1d23);
      // background-size: cover;
    }

    //.img-head {
    //  height: 96rpx;
    //  width: 96rpx;
    //  border-radius: 50%;
    //}

    .n-view {
    }

    .img-head {
      height: 96rpx;
      width: 96rpx;
      border-radius: 50%;
    }

    .n-view {
      display: flex;

      .name-view {
        color: #FFFFFF;
        font-weight: bold;
        font-size: 36rpx;
        margin-left: 22rpx;
      }

      // .tag-vip {
      //   width: 30rpx;
      //   height: 30rpx;
      //   background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/101822/37/30153/921/64af55b9F027c5119/81ff490e7668045b.png");
      //   background-repeat: no-repeat;
      //   background-size: 100% 100%;
      //   margin-left: 10rpx;
      // }
    }

    //.edit-view {
    //  width: 46rpx;
    //  height: 47rpx;
    //  background-image: url("//img10.360buyimg.com/imgzone/jfs/t1/101450/11/30930/1004/64af5688F230ad88e/39a603c161938292.png");
    //   background-repeat: no-repeat;
    //   background-size: 100% 100%;
    //   position: absolute;
    //   right: 20rpx;
    // }

  }
  .login-view {
    height: 250rpx;
  }

  .line-view {
    background-color: #FFFFFF;
    box-shadow: 2rpx 5rpx 8rpx 8rpx rgba(0, 181, 214, 0.3);
    margin: 40rpx 0;
    width: 640rpx;
    border-radius: 10rpx;
    padding: 20rpx 0;
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    text-align: center;
    color: #bdbbbc;

    .line {
      border-right: 3rpx solid #c2c2c2;
    }
    .val {
      font-weight: bold;
      font-size: 36rpx;
      color: #000000;
    }
  }

  .info-view {
    // background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/b8egc2ld4gav5gjjujjf.png");
    // background-repeat: no-repeat;
    // background-size: 100% 100%;
    // z-index: 2;
    position: relative;
    width: 640rpx;
    box-shadow: 2rpx 5rpx 8rpx 8rpx rgba(0, 181, 214, 0.3);
    border-radius: 15px 15px 15px 25rpx;
    .card-bg {
      width: 640rpx;
      border-radius: 25rpx;
    }
    .level {
      position: absolute;
      top: 30rpx;
      left: 40rpx;
      width: fit-content;
      //height: 40rpx;
      background-color: #d1def2;
      color: #5d7fbf;
      border-radius: 20rpx;
      .level-container{
        padding: 5rpx 10rpx;
        display: flex;
        gap: 10rpx;
        align-items: center;
      }
      .level-image{
        width: 28rpx;
        height: 28rpx;
      }
    }
    .code {
      position: absolute;
      right: 0;
      top: 0;
      background: #00b5d6;
      width: 180rpx;
      height: 50rpx;
      border-radius: 0 25rpx;
      color: #FFFFFF;
      display: flex;
      align-items: center;
      justify-content: center;
      image {
        width: 30rpx;
        height: 30rpx;
        margin-right: 10rpx;
      }
    }
    .red-bg {
      position: absolute;
      bottom: 0;
      background: #00b5d6;
      width: 100%;
      border-radius: 0 0 25rpx 25rpx;
      padding: 10rpx 20rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;
      color: #FFFFFF;
      .wd {
        font-weight: bold;
      }
      .customer {
        display: flex;
        align-items: center;
        .triangle {
          margin-left: 8rpx;
          width: 0;
          height: 0;
          border-top: 10rpx solid transparent;
          border-bottom: 10rpx solid transparent;
          border-left: 10rpx solid white;
        }
      }
    }
  }

  // .to-vip-view {
  //   width: 710rpx;
  //   height: 110rpx;
  //   background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/q8046fesg71is6n0llc2.png");
  //   background-repeat: no-repeat;
  //   background-size: 100% 100%;
  //   margin-bottom: 30rpx;
  //   z-index: 100;
  // }

  // .to-level-view {
  //   width: 710rpx;
  //   height: 110rpx;
  //   background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/iovi08ze60ztyvips9rs.png");
  //   background-repeat: no-repeat;
  //   background-size: 100% 100%;
  //   margin-bottom: 30rpx;
  //   z-index: 100;
  // }

  .module-view {
    width: 640rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    padding: 20rpx 0;
    display: flex;
    flex-direction: column;
    margin-bottom: 30rpx;
    margin-top: 10rpx;
    z-index: 100;

    .mode-name {
      font-size: 36rpx;
      font-weight: bold;
      margin-left: 30rpx;
      margin-bottom: 10rpx;
    }

    .item-list {
      // display: flex;
      position: relative;
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 30rpx 0;

      .item-module {
        // width: 177.5rpx;
        text-align: center;
        margin: 10rpx 0 10rpx;
        display: flex;
        flex-direction: column;
        align-items: center;

        .item-img {
          width: 60rpx;
          height: 60rpx;
        }

        .item-name {
          font-size: 24rpx;
          color: #111111;
          margin-top: 5rpx;
        }
      }

      .num-view {
        position: absolute;
        top: -5rpx;
        left: 95rpx;
      }
    }

  }

  .code-container {
    width: 100vw;
    height: calc(100vh - 192rpx);
    position: absolute;
    .code-panel {
      background-color: #FFFFFF;
      border-radius: 10rpx;
      width: 75%;
      height: 44%;
      min-width: 280rpx;
      min-height: 310rpx;
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      margin-left: 12.5%;
      margin-top: 25%;
      padding: 75rpx 30rpx;
      display: flex;
      flex-direction: column;
      align-items: center;
      .code-title, .code-desc {
        font-size: 26rpx;
        color: #000000;
        font-weight: bold;
      }

      .margin-bottom-view {
        margin-bottom: 25rpx;
      }

      .code-desc {
        margin-top: 35rpx;
      }
    }

    .cross-circle {
      width: 70rpx;
      height: 70rpx;
      border-radius: 50%;
      border: 1px solid #FFFFFF;
      position: absolute;
      left: 45%;
      bottom: 38%;
      z-index: 999;
    }
    .cross-circle::before,
    .cross-circle::after {
      content: '';
      position: absolute;
      top: 50%;
      left: 50%;
      width: 50%;
      height: 2px;
      background-color: #FFFFFF;
    }
    .cross-circle::before {
      transform: translate(-50%, -50%) rotate(45deg);
    }
    .cross-circle::after {
      transform: translate(-50%, -50%) rotate(-45deg);
    }


    .bottom-hint-no-more{
      position: absolute;
      bottom: 18%;
      display: flex;
      justify-content: center;
      align-items: center;
      width: 100%;
      .hint-line {
        width: 96rpx;
        height: 1rpx;
        background: #C7C7C7;
      }
      .hint-text {
        margin: 20rpx 15rpx;
        font-size: 24rpx;
        color: #C7C7C7;
        line-height: 23rpx;
      }
    }
  }
  .bottom-hint-no-more{
      display: flex;
      justify-content: center;
      align-items: center;
      gap: 10rpx;
      width: 100%;
      padding: 0 90rpx;
     padding-bottom: calc(160rpx + env(safe-area-inset-bottom));
      .hint-line {
        flex: 1;
        height: 1rpx;
        background: rgba(187,187,187,1);
      }
      .hint-text {
        flex: 1;
        white-space: nowrap;
        flex-shrink: 0;
        margin: 20rpx 15rpx;
        font-size: 24rpx;
        color: rgba(187,187,187,1);
        line-height: 23rpx;
      }
    }
}
</style>
