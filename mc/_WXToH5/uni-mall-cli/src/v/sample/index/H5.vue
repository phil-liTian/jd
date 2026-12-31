<template>
  <view style="height: 100%">
    <mc-head backdelta="1" homeurl="123123" :title="details.title || title"></mc-head>
    <view :style="'padding-top:' + navigationBarHeight + 'px;'">
      <view class="main" :style="'height: calc(100vh - ' + navigationBarHeight + 'px); ' + (details.pic ? 'background-image: url(+ details.pic + ) ' : '')">
        <view class="join-btn" v-if="!details.hasJoined" data-tap="join" @tap="tapProxy" data-ua_type="2" data-eventarg="pyjxmfhdlbclickljlq" data-iconname="点击活动卡片"> 领取好礼 </view>
        <view class="join-btn2" v-if="details.hasJoined" data-tap="join" @tap="tapProxy" data-eventarg="pyjxmfhdlbclickljlq" data-iconname="点击活动卡片">查看领取</view>
        <view class="rule" @tap="showRule">
          <image src="https://i1.mallcoo.cn/sp_mall/68xam2d2-ed75-4c72-b433-4673ef5faa6e.png" />
        </view>
      </view>
    </view>
    <mc-alert :isShow="ruleStatus">
      <view class="rule-content">
        <view class="rule-title">规则</view>
        <view class="rule-text">
          <mc-richtext class="xheditorReset" :text="details.desc"></mc-richtext>
        </view>
        <view class="rule-btn" @tap="showRule">知道了</view>
      </view>
    </mc-alert>
    <mc-confirm modalType="customCon" :isShow="isShowModal" :isShowTitle="true" title="提示" @cancelCallBack="cancel" @confirmCallBack="joinActivity">
      <view class="font1">
        本次兑换需要
        <span class="color1">{{ details.point }}</span>
        积分
      </view>
      <view class="font1">积分兑换成功后将跳转至APP领码</view>
    </mc-confirm>
    <!-- 中心化小程序弹窗 -->
    <view
      class="pop_main"
      :style="touchObj.x || touchObj.y ? 'top:' + touchObj.y + 'px;left:' + touchObj.x + 'px' : ''"
      v-if="targetMallId"
      @touchstart.stop.prevent="touchstart"
      @touchmove.stop.prevent="touchmove"
      @touchend.stop.prevent="touchend"
    >
      <view class="title">{{ targetUserInfo.mallName }}</view>
      <view class="bottom">
        <view class="left">
          <image src="https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_300x300_0_0_80.jpg" mode="scaleToFill" />
        </view>
        <view class="center">
          <view class="name">{{ targetUserInfo.nickName }}</view>
          <view class="point">
            <view>积分</view>
            <view class="num">{{ targetUserInfo.bonus }}</view>
          </view>
        </view>
        <view class="right" v-if="targetUserInfo.cardTitle">{{ targetUserInfo.cardTitle }}</view>
      </view>
    </view>
    <!-- <mc-statistics :title="details.title" :signid="machineChannelId" curentpage="wsk_listickmachine/jdxmf" hasRef class="mc-statistics" /> -->
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'
  import mcConfirm from '../../../components/mc-confirm/mc-confirm'
  import mcRichtext from '../../../components/mc-richtext/mc-richtext'
  export default {
    components: {
      mcHead,
      mcConfirm,
      mcRichtext,
    },
    /**
     * 页面的初始数据
     */
    data: function () {
      return {
        navigationBarHeight: getApp().globalData.statusBarHeight + 44,
        title: 'App派发',
        domain: this.$store.state.base.envConfig.domain,
        ruleStatus: false,
        details: {
          desc: '',
        },
        isShowModal: false,
        isDis: false,
        machineId: '',
        dis: '0',
        la: '',
        noclick: false,
        jdState: '',
        targetUserInfo: {},
        targetMallId: 0,
        touchObj: {
          x: 0,
          y: 0,
          currentX: 0,
          currentY: 0,
        },
        subscribeMessageConfig: [
          {
            msgkey: 1200,
            template: null,
          },
        ],
        location: {
          latitude: 0,
        }, //地理位置
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.machineId = options.machineId
      this.machineChannelId = options.machineChannelId
      this.targetMallId = options.targetMallId
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: async function () {
      if (this.targetMallId) {
        const d = await this.getBindInfo()
        if (d) {
          this.getList()
          this.getDetails()
        }
      } else {
        this.getList()
        this.getDetails()
      }
    },
    methods: {
      cancel() {
        //取消积分兑换
        this.isShowModal = false
      },
      showRule() {
        this.ruleStatus = !this.ruleStatus
      },
      getBindInfo() {
        return new Promise((resolve, _reject) => {
          const that = this
          const data = {
            dataSource: '112',
            mallId: this.$store.state.base.mid,
            specialId: this.specialId,
            targetMallId: this.targetMallId,
          }
          this.$axios({
            url: 'api/smartvend/userBind/getBindInfo',
            data,
          })
            .then((res) => {
              if (res.m == 1 && res.d && res.d.data) {
                that.targetUserInfo = res.d.data
                resolve(true)
              } else {
                uni.showToast({
                  title: res.d.msg,
                })
                resolve(false)
              }
            })
            .catch((_err) => {
              uni.hideLoading()
              resolve(false)
            })
        })
      },
      getDetails() {
        var that = this
        const postData = {
          mallId: this.$store.state.base.mid,
          machineChannelId: this.machineChannelId,
        }
        if (this.targetMallId) {
          postData.centralizationRequest = {
            isCentralization: true,
            mallId: this.targetMallId,
          }
        }
        this.$axios({
          url: 'api/smartvend/machine/getByMachineChannelId',
          data: postData,
        })
          .then((res) => {
            if (res.m == 1 && res.d && res.d.data) {
              that.details = res.d.data
            } else {
              uni.showToast({
                title: res.d.msg,
                duration: 2000,
                icon: 'none',
              })
              that.noclick = true
            }
            uni.hideLoading()
          })
          .catch((_err) => {
            uni.hideLoading()
          })
      },
      getList() {
        uni.showLoading({
          title: '加载中',
        })
        var that = this
        const postData = {
          mallId: this.$store.state.base.mid,
          machineId: this.machineId,
        }
        if (this.targetMallId) {
          postData.centralizationRequest = {
            isCentralization: true,
            mallId: this.targetMallId,
          }
        }
        this.$axios({
          url: 'api/smartvend/machine/getById',
          data: postData,
        })
          .then((res) => {
            if (res.m == 1 && res.d && res.d.data) {
              that.details = res.d.data
            } else {
              uni.showToast({
                title: res.d.msg,
                duration: 2000,
                icon: 'none',
              })
              this.noclick = true
            }
            uni.hideLoading()
          })
          .catch((_err) => {
            uni.hideLoading()
          })
      },
      async join() {
        var that = this
        //判断是否可以点击
        if (this.noclick) {
          return
        }
        if (this.location && this.location.latitude) {
          this.joinFn()
        } else {
          uni.getLocation({
            type: 'wgs84',
            success(res) {
              that.location = res
              that.joinFn()
            },
            fail(_res) {
              uni.showModal({
                title: '提示',
                content: '请您打开地理位置授权',
                success(res) {},
              })
            },
          })
        }
      },
      async joinFn() {
        var lo = this.location
        var data = this.details
        var dis = this.$common.getDistance(lo.latitude, lo.longitude, data.lat ? data.lat : data.latitude, data.lon ? data.lon : data.longitude)
        this.dis = dis
        //判断是否登录
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage(this.pageUrl)
          return
        }
        if (this.details.hasJoined) {
          this.gotoJD()
          return
        }
        if (dis > this.details.scopeLimit) {
          uni.showToast({
            title: '超出设备领码区',
            icon: 'error',
            duration: 2000,
          })
        } else {
          if (this.details.point == 0) {
            this.joinActivity()
          } else {
            this.isShowModal = true
          }
        }
      },
      joinActivity() {
        uni.showLoading({
          title: '加载中',
        })
        var that = this
        //参与积分兑换
        const postData = {
          mallId: this.$store.state.base.mid,
          channelType: 5,
          machineChannelId: this.machineChannelId,
        }
        if (this.targetMallId) {
          postData.centralizationRequest = {
            isCentralization: true,
            mallId: this.targetMallId,
          }
        }
        this.$axios({
          url: 'api/smartvend/machine/join',
          data: postData,
        })
          .then((res) => {
            uni.hideLoading()
            this.cancel()
            if (res.m == 1 && res?.d?.bizCode == 1) {
              uni.showToast({
                title: '兑换成功',
                duration: 1500,
              })
              that.noclick = true
              that.jdState = res.d.data
              var timer = setTimeout(function () {
                //跳转
                clearTimeout(timer)
                that.gotoJD()
              }, 1500)
            } else {
              this.cancel()
              uni.showToast({
                icon: 'error',
                title: res.d.msg,
              })
            }
          })
          .catch((_err) => {
            uni.hideLoading()
            this.cancel()
          })
      },
      gotoJD() {
        const obj = this.details
        const ua = this.uaType()
        if (obj.unity) {
          window.location.href = obj.unityLink
          return
        }
        if (ua.android) {
          window.location.href = obj.androidLink
        } else {
          window.location.href = obj.iosLink
        }
      },
      uaType() {
        var u = navigator.userAgent
        var isAndroid = u.indexOf('Android') > -1 || u.indexOf('Adr') > -1 //android终端
        var isiOS = !!u.match(/\(i[^;]+;( U;)? CPU.+Mac OS X/) //ios终端
        return {
          ios: isiOS,
          android: isAndroid,
        }
      },
      touchstart(e) {
        this.touchObj = {
          x: e.currentTarget.offsetLeft,
          y: e.currentTarget.offsetTop,
          currentX: e.touches[0].pageX,
          currentY: e.touches[0].pageY,
        }
        this.isClick = true
      },
      touchmove(e) {
        if (!this.isClick) {
          return
        }
        this.touchObj = {
          x: this.touchObj.x + (e.touches[0].pageX - this.touchObj.currentX),
          y: this.touchObj.y + (e.touches[0].pageY - this.touchObj.currentY),
          currentX: e.touches[0].pageX,
          currentY: e.touches[0].pageY,
        }
      },
      touchend(e) {
        this.touchObj = {
          x: 0,
          y: e.currentTarget.offsetTop,
          currentX: 0,
          currentY: 0,
        }
        this.isClick = false
      },
    },

    onShareAppMessage: function () {
      return {
        title: this.details.shareTitle,
        imageUrl: this.details.sharePic,
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  }
</script>
<style>
  .main {
    width: 100vw;
    height: 100vh;
    background-image: url('https://i1.mallcoo.cn/sp_mall/62x0m3e7-afeb-4085-9ca1-609ae8fca8c2.png');
    background-color: #ffebc1;
    background-size: 100% 100%;
    position: relative;
    background-clip: content-box;
    background-repeat: no-repeat;
    background-color: #ffdae3;
  }

  .join-btn {
    width: 386rpx;
    height: 100rpx;
    line-height: 100rpx;
    text-align: center;
    background: #ffffff;
    box-shadow: 0px 4rpx 32rpx 0px rgba(68, 76, 86, 0.2);
    border-radius: 54rpx;
    font-size: 40rpx;
    color: #f56c6c;
    letter-spacing: 0;
    font-weight: 600;
    position: absolute;
    left: 50%;
    top: 768rpx;
    transform: translateX(-50%);
  }

  .join-btn2 {
    width: 386rpx;
    height: 100rpx;
    line-height: 100rpx;
    text-align: center;
    background: #ffffff;
    box-shadow: 0px 4rpx 32rpx 0px rgba(68, 76, 86, 0.2);
    border-radius: 54rpx;
    font-size: 40rpx;
    color: #909399;
    letter-spacing: 0;
    font-weight: 400;
    position: absolute;
    left: 50%;
    top: 768rpx;
    transform: translateX(-50%);
  }

  .rule {
    width: 48rpx;
    height: 136rpx;
    position: absolute;
    right: 0;
    top: 60rpx;
  }
  .rule image {
    width: 100%;
    height: 100%;
  }

  .rule-content {
    width: 654rpx;
    min-height: 400rpx;
    background: #ffffff;
    border-radius: 32rpx;
    padding: 47rpx;
  }
  .rule-content .rule-title {
    font-family: PingFangSC-Medium;
    font-size: 32rpx;
    color: #444444;
    text-align: center;
  }
  .rule-content .rule-btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 40rpx;
    width: 588rpx;
    height: 80rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    margin: 32rpx auto;
    margin-bottom: 0;
    line-height: 80rpx;
  }
  .rule-content .rule-text {
    min-height: 200rpx;
  }

  .font1 {
    text-align: center;
    font-size: 32rpx;
    color: #999999;
    line-height: 40rpx;
  }

  .color1 {
    color: #f5a623;
  }

  .pop_main {
    position: fixed;
    top: 246rpx;
    left: 0;
    padding: 16rpx 18rpx;
    background: rgba(0, 0, 0, 0.6);
    border-radius: 0px 67rpx 67rpx 0px;
    color: #fff;
  }
  .pop_main .title {
    font-size: 20rpx;
    line-height: 26rpx;
  }
  .pop_main .bottom {
    display: flex;
    margin-top: 8rpx;
  }
  .pop_main .bottom .left {
    width: 52rpx;
    height: 52rpx;
  }
  .pop_main .bottom .left image {
    width: 100%;
    height: 100%;
    border-radius: 50%;
  }
  .pop_main .bottom .center {
    margin-left: 6rpx;
    margin-right: 2rpx;
  }
  .pop_main .bottom .center .name {
    font-size: 24rpx;
    color: #ffffff;
    letter-spacing: 1.07rpx;
    font-weight: 500;
    line-height: 33rpx;
    max-width: 200rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .pop_main .bottom .center .point {
    display: flex;
    align-items: center;
    font-size: 18rpx;
  }
  .pop_main .bottom .center .point .num {
    line-height: 28rpx;
    font-size: 24rpx;
    color: #f5a623;
    letter-spacing: 1.07px;
    margin-left: 3.5rpx;
  }
  .pop_main .bottom .right {
    font-size: 18rpx;
    color: #f5a623;
    letter-spacing: 0.8rpx;
    text-align: center;
    font-weight: 500;
    height: 30rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 0 7rpx;
    border: 1rpx solid #f5a623;
    border-radius: 13.5rpx;
  }
</style>
