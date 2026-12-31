<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="czkName + '商店'" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="stored-swiper" v-if="baseInfo">
          <image :src="baseInfo.cardStorePostPic"></image>
        </view>

        <!--卡样-->
        <view class="cardlist">
          <view class="tit"> <view class="ico"></view>请先选择心仪的卡样 </view>
          <view class="list" v-if="cardStyleList && cardStyleList.length > 0">
            <view v-for="(item, index) in cardStyleList" :key="index" class="item" :data-url="item.buyhref" @click="gotoPage">
              <image :src="item.pic" class="img"></image>
              <view class="name">{{ item.name }}</view>
            </view>
          </view>
          <!-- 加载中，加载完毕，暂无数据 -->
          <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
          <view class="nodataimg" v-if="hasNoDataText">
            <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"></image>
            <view class="tit">暂无数据</view>
          </view>
        </view>

        <!--协议-->
        <view class="dealbox">
          <view class="item" @click="useRule" v-if="baseInfo.notice">使用须知</view>
          <view class="item" @click="gotoPage" data-url="v/general/customeagreement?agreementType=storecard" v-if="baseInfo.grantNeed">隐私协议</view>
        </view>
      </view>

      <!--我的钱包-->
      <view class="walletmenu" @click="gotoPage" data-url="v/storedCard/mywallet/index">我的钱包</view>
    </view>

    <!-- 使用须知弹窗 -->
    <mc-modal ref="agreeContent">
      <view class="usecon">{{ baseInfo.notice }}</view>
    </mc-modal>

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
  export default {
    data() {
      return {
        cardStyleList: [],
        pageIndex: 1,
        pageSize: 10,
        over: false,
        loading: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        baseInfo: {
          cardStorePostPic: '',
          notice: false,
          grantNeed: false,
        },
        //基础信息
        czkName: '',
        //储值卡标题读接口可配置
        authdata: '',
      }
    },
    props: {},
    onLoad() {
      this.getbaseinfo()
      this.getcardStyleList()
      this.getAuthState()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (e) {
      return {
        title: `${this.czkName}商店`,
        path: this.shareUrl,
        imageUrl: '', //后期需要完善
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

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

        if (baseInfo.grantNeed && (authdata == null || authdata.grant === false)) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                // 点击确定
                this.confirmAuth()
              } else if (res.cancel) {
                // 点击取消
                this.cancelAuth()
              }
            },
          })
        }
      },

      //获取卡样列表
      async getcardStyleList() {
        let over = this.over

        if (over) {
          return
        }

        this.loading = true

        let pageIndex = this.pageIndex
        let pageSize = this.pageSize
        let loadText = this.loadText
        let hasLoadingText = this.hasLoadingText
        let hasNoDataText = this.hasNoDataText

        const res = await this.$axios({
          url: `api/prevaluecard/cardStyle/getStyleList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d.data)) {
            var result = res.d.data.cardStyleList
            if (result.length < pageSize) {
              over = true
              loadText = '以上为全部'
              hasLoadingText = true
              this.over = over
              this.loadText = loadText
              this.hasLoadingText = hasLoadingText
              this.hasNoDataText = false

              if (result.length === 0) {
                if (pageIndex === 1) {
                  hasLoadingText = false
                  hasNoDataText = true
                  this.hasNoDataText = hasNoDataText
                  this.hasLoadingText = hasLoadingText
                }

                return
              }
            }

            pageIndex += 1
            result.forEach((item) => {
              item.pic = this.$common.formatImgUrl(item.pic, 316, 190)
              item.buyhref = `/v/storedCard/buy/index?id=${item.id}&name=${this.czkName}&cname=${item.name}`
            })
            this.cardStyleList = result
            this.loading = false
            this.pageIndex = pageIndex
          } else {
            hasLoadingText = false
            hasNoDataText = true
            this.hasNoDataText = hasNoDataText
            this.hasLoadingText = hasLoadingText
            return
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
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
          const result = res.d.data

          result.cardStorePostPic = this.$common.formatImgUrl(result.cardStorePostPic, 686, 320)

          this.czkName = result.name ? result.name : '储值卡'
          this.baseInfo = result
          this.checkauth()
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
  .storedlist {
    padding-bottom: 20rpx;
    .stored-swiper {
      padding: 0 $padlr_normal;
      margin-bottom: 30rpx;
      image {
        width: 686rpx;
        height: 320rpx;
        border-radius: 16rpx;
      }
    }

    .cardlist {
      padding: 0 $padlr_normal;
      .tit {
        font-size: 28rpx;
        color: $black;
        font-weight: $font-weight-medium;
        padding-bottom: 20rpx;
        .ico {
          display: inline-block;
          width: 36rpx;
          height: 36rpx;
          background: url(https://i1.mallcoo.cn/sp_mall/69v7v678-7e7b-4ce1-92d7-1b917435f65c.png) no-repeat;
          background-size: 100% auto;
          vertical-align: top;
          margin-right: 5rpx;
        }
      }
      .list {
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        .item {
          box-shadow: 0 0 14rpx 0 rgba(0, 0, 0, 0.08);
          border-radius: 8rpx;
          width: 316rpx;
          margin-bottom: 28rpx;
          .img {
            width: 316rpx;
            height: 190rpx;
            border-radius: 8rpx;
          }
          .name {
            text-align: center;
            padding: 20rpx 0;
            color: $black;
          }
        }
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
</style>
