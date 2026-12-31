<template>
  <view>
    <mc-head :title="title"></mc-head>

    <view :style="wrapStyle">
      <view class="select-open-btn" @tap="showSelect">
        <view>{{ selectObj.name }}</view>
        <image class="img" src="/@sources_i1/sp_mall/62o4ce19-7b57-42f1-b58a-ff4a5d87b756.png"></image>
      </view>
      <view class="winning-ul" style="padding-top: 90rpx">
        <view v-for="(item, index) in dataList" :key="index" class="winning-li">
          <view class="winning-top">
            <view class="winning-left"><image class="img" :src="item.Photo" mode="widthFix"></image></view>
            <view class="winning-right">
              <view class="right-title">
                <view class="title-left">{{ item.LotteryName }}</view>
                <view class="title-right" v-if="item.ReceiveStatus == 1 || item.ReceiveStatus == 2 || item.ReceiveStatus == 4">已发放</view>
                <view class="title-right" v-if="item.ReceiveStatus == 5">已过期</view>
                <view class="title-right" v-if="item.ReceiveStatus == 3">已回库</view>
              </view>
              <view class="sub-title">
                <view class="sub-left">{{ item.PrizeName }}</view>
                <view class="sub-right" v-if="item.Price">{{ item.Price }}<text class="f1">元</text></view>
              </view>
              <view class="time-start">中奖时间：{{ item.WinTime }}</view>
              <view v-if="item.ExpiredTime && item.PrizeType != 3 && item.PrizeType != 4" :class="'time-end ' + (item.ReceiveStatus == 0 ? 'active' : 'unactive')">兑换截止时间：{{ item.ExpiredTime }}</view>
            </view>
          </view>
          <!-- 底下按钮 在物流中的-->
          <view class="winning-bottom" style v-if="item.ReceiveStatus == 2 && item.PrizeType == 1">
            <view class="left-model"> <lottery-countdown :startDate="item.CurrentTime" :endDate="item.ConfirmCountdown" :data-index="index" @end="handleCountDownEnd"></lottery-countdown>后自动确认收货</view>
            <view class="right-model">
              <view class="btn1" @tap="checkExp" :data-index="index">查看物流</view>
              <view class="btn2" @tap="showGoods" :data-id="item.WinRecordId">确认收货</view>
            </view>
          </view>
          <!-- 尚未兑换的 -->
          <view class="winning-bottom-status2" v-if="item.ReceiveStatus == 0">
            <view class="btn" @tap="goToExchange" :data-index="index">去兑换</view>
          </view>
          <!-- 需要充值的 -->
          <view class="winning--bottom-status3" @tap="checkStatus" :data-index="index" v-if="(item.ReceiveStatus == 4 || item.ReceiveStatus == 1) && item.PrizeType == 2">
            <view class="btn">查看充值</view>
          </view>
          <!-- 实物奖品已领取 代发货 -->
          <view class="winning--bottom-status3" v-if="item.ReceiveStatus == 1 && item.PrizeType == 1">
            <view class="btn">待发货</view>
          </view>
          <!-- 已经收货 -->
          <view class="winning--bottom-status4" v-if="item.ReceiveStatus == 4 && item.PrizeType == 1">
            <view class="btn-left"><image class="img" src="/@sources_i1/sp_mall/6bm7271c-90b3-4a6e-8853-2c136ec7b2bd.png"></image></view>
            <view class="btn-right" @tap="checkExp" :data-index="index">查看物流</view>
          </view>
          <!-- 券 -->
          <view class="winning--bottom-status5" v-if="item.ReceiveStatus == 4 && item.PrizeType == 3">
            <view class="btn-right" @tap="gotoPage" :data-url="quanUrl">查看</view>
          </view>
        </view>
        <view class="no-data" v-if="dataList.length == 0">暂无数据</view>
      </view>
    </view>
    <!-- 客服 -->
    <view class="service" @tap="findService" v-if="IsTag">
      <image class="service-img" src="/@sources_i1/sp_mall/6em0d264-07f0-4f97-8fc6-e923027ba457.png"></image>
      <view class="service-text">客服</view>
    </view>
    <mc-modal ref="mcModal2">
      <view class="textfont">确认已收到奖品了？</view>
    </mc-modal>
    <!-- 选择弹窗 -->
    <view class="select-pop">
      <view class="select-pop-bg" v-if="selectStatus"></view>
      <view class="content" :style="'bottom: ' + (selectStatus ? '0' : '-100%')">
        <picker-view indicator-style="height: 50px;" style="width: 100%; height: 300px" :value="[selectObj.index > 2 ? selectObj.index - 1 : selectObj.index]" @change="bindChange">
          <picker-view-column>
            <view v-for="(item, index) in selectArr" :key="index" class="pop-select-font" style="line-height: 50px; text-align: center">{{ item.name }}</view>
          </picker-view-column>
        </picker-view>
        <view class="btn-list">
          <view class="btn btn1" @tap="closeSelect">取消</view>
          <view class="btn btn2" @tap="selectSure">确定</view>
        </view>
      </view>
    </view>
    <!-- 地址弹窗 -->
    <view class="body" v-show="addressStatus">
      <adress @success="webAdressSave" />
    </view>
    <!-- 物流弹窗 -->
    <mc-alert :isShow='showExpInfo'>
      <view class="content">
        <view class="company">
          <view class="left">快递公司:</view>
          <view class="right">{{expObj.ExpCompany}}</view>
        </view>
        <view class='company'>
          <view class="left">快递单号:</view>
          <view class="right">{{expObj.ExpNo}}</view>
        </view>
        <view class="expList">
          <view class="cancel" @tap='closeExp'>关闭</view>
          <view class='btn' @tap='copyInfo'>复制</view>
        </view>
      </view>
    </mc-alert>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'
  import mcAlert from '../../../components/mc-alert/mc-alert'
  import lotteryCountdown from '../components/lottery-countdown/lottery-countdown'
  import adress from './adress.vue'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        title: '我的中奖',
        isShowModal: false,
        addressStatus: false,
        pageSize: 10,
        pageIndex: 1,
        isAll: false,
        dataList: [],
        sureId: '',
        //确认收货的id
        showExpInfo: false,
        IsTag: false,
        expObj: {
          ExpCompany: '',
          ExpNo: '',
        },
        serviceConfig: {},
        //客服的配置
        jifen: this.$store.state.base.ext.jifen,
        options: {},
        selectArr: [
          {
            val: '',
            name: '全部',
            index: 0,
          },
          {
            val: 1,
            name: '实物',
            index: 1,
          },
          // {
          //   val: 2,
          //   name: '虚拟',
          //   index: 2,
          // },
          {
            val: 3,
            name: '券',
            index: 3,
          },
          {
            val: 4,
            name: '积分',
            index: 4,
          },
        ],
        selectObj: {
          val: '',
          name: '全部',
          index: 0,
        },
        selectStatus: false,
        selectIndex: 0,
        selectType: 1,
        quanUrl: '/v/coupon/mycoupon/index',
      }
    },

    components: {
      mcHead,
      lotteryCountdown,
      adress,
      mcAlert
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getConfig()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // #ifdef H5
      console.log(this.dataList.length)
      if (this.dataList.length > 0) {
        window.location.reload()
      }
      // #endif
      this.dataList = []
      this.pageIndex = 1
      this.options = this.$Route.query
      this.getList()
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
    onPullDownRefresh: function () {
      this.pageIndex = 1
      this.getList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.loading && !this.isAll) {
        this.pageIndex++
        this.getList()
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    methods: {
      showGoods(e) {
        if (e.currentTarget.dataset.id) {
          this.sureId = e.currentTarget.dataset.id
        }
        this.sureGoods()
      },

      closeSelect() {
        this.selectStatus = false
      },

      //展示弹窗
      showSelect() {
        this.selectStatus = true
      },

      //改变值
      bindChange(e) {
        this.selectIndex = e.detail.value[0]
      },

      //确定选择
      selectSure() {
        this.selectObj = this.selectArr[this.selectIndex]
        this.selectStatus = false
        this.pageIndex = 1
        this.dataList = []
        this.getList()
      },

      cancelCallBack() {},

      confirmCallBack() {},

      getList() {
        if (!this.$common.isLogin()) {
          const url = `${this.domain}a/lipstickmachine/${this.mid}/winninglist/index?LotteryType=${this.options.LotteryType}`
          this.$common.goAuthPage({ url })
          return
        }
        const that = this
        that.loading = true
        uni.showLoading({
          title: '加载中',
        })
        const postData = {
          MallId: this.$store.state.base.mid,
          UserID: this.$store.state.user.uid ? this.$store.state.user.uid : '',
          PrizeType: this.selectObj.val,
          LotteryType: this.options.LotteryType ? this.options.LotteryType : '',
          pageIndex: this.pageIndex,
          pageSize: this.pageSize,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/GetUserWinRecord',
          data: postData,
        })
          .then((res) => {
            that.loading = false

            if (res.d.DataList.length < 10) {
              that.isAll = true
            }

            if (res.d) {
              that.dataList = [...that.dataList, ...that.handleData(res.d.DataList)]
              that.IsTag = res.d.IsTag
            }

            uni.hideLoading()
          })
          .catch(() => {
            that.loading = false
            uni.hideLoading()
          })
      },

      handleData(data) {
        if (data.length > 0) {
          data = data.map((item) => {
            item.Photo = this.$common.formatImgUrl(item.PrizePhoto)
            return item
          })
        }

        return data
      },

      //确认收货
      sureGoods() {
        const data = {
          WinRecordID: this.sureId,
          UserID: this.$store.state.user.uid,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Confirm',
          data,
        }).then((res) => {
          if (res.m === 1) {
            this.dataList = this.dataList.map((item) => {
              if (item.WinRecordId === this.sureId) {
                item.ReceiveStatus = 4
              }
              return item
            })
          }
        })
      },

      //查看物流
      checkExp(e) {
        // const index = e.currentTarget.dataset.index
        // this.$common.goRoutePage({
        //   url: '/v/lipstickmachine/logistics/index',
        //   query: {
        //     num: this.dataList[index].ExpNo,
        //     company: this.dataList[index].ExpComany,
        //     companyCode: this.dataList[index].CompanyCode,
        //     type: '10',
        //   },
        // })
        uni.showLoading()
        var that = this
        let index = e.currentTarget.dataset.index
        let data = {
          WinRecordID: this.dataList[index].WinRecordId,
          UserID: this.$common.getCookie('_uid')
        }
        // common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Express/User/GetExp', data, {
        //   successCallback(res) {
        //     wx.hideLoading()
        //     if(res.d) {
        //       that.setData({
        //         expObj: {
        //           ExpCompany: res.d.ExpCompany,
        //           ExpNo: res.d.ExpNo
        //         },
        //         showExpInfo: true
        //       })
        //     }
        //   },
        //   errorCallback() {
        //     wx.hideLoading()
        //   }
        // })
        this.$axios({
          url: 'api/fun/Lottery/V1/Express/User/GetExp',
          data,
        })
          .then((res) => {
            uni.hideLoading()
            if(res.d) {
              this.expObj =  {
                  ExpCompany: res.d.ExpCompany,
                  ExpNo: res.d.ExpNo
                }
              this.showExpInfo = true
            }
          })
          .catch(() => {
            uni.hideLoading()
            uni.showToast({
              title: '查看失败',
              icon: 'none',
            })
          })
      },

      handler() {},

      // 添加地址界面
      addAdress(index) {
        // #ifdef H5
        this.addressStatus = true
        this.addressindex = index
        return
        // #endif
        var that = this
        uni.chooseAddress({
          success(res) {
            that.getPrize(res, index)
          },

          fail(res) {
            uni.getSetting({
              success(res) {
                if (!res.authSetting['scope.address']) {
                  that.openConfirm()
                }
              },
            })
          },
        })
      },

      openConfirm: function () {
        uni.showModal({
          content: '检测到您没打开地址权限，是否去设置打开？',
          confirmText: '确认',
          cancelText: '取消',
          success: function (res) {
            if (res.confirm) {
              uni.openSetting({
                success: (res) => {}, //打开设置面板
              })
            }
          },
        })
      },
      //云闪付地址保存
      webAdressSave(info) {
        this.addressStatus = false
        this.getPrize(
          {
            userName: info.ShippingName,
            detailInfo: info.Address,
            provinceName: info.ProvincialAreas,
            cityName: '',
            countyName: '',
            telNumber: info.Mobile,
          },
          this.addressindex
        )
      },

      getPrize(address, index) {
        uni.showLoading()
        const obj = this.dataList[index]
        const data = {
          WinRecordID: obj.WinRecordId,
          UserID: this.$store.getters.uid,
          Receiver: address.userName,
          Phone: address.telNumber,
          Address: address.provinceName + address.cityName + address.countyName + address.detailInfo,
          AddressRemark: '',
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Receive',
          data,
        })
          .then((res) => {
            uni.hideLoading()

            if (res.m === 1) {
              uni.showToast({
                icon: 'success',
                title: '兑换成功',
              })
              this.pageIndex = 1
              this.dataList = []
              this.getList()
            }
          })
          .catch(() => {
            uni.hideLoading()
            uni.showToast({
              title: '兑换失败',
              icon: 'none',
            })
          })
      },

      copyInfo() {
        var that = this
        uni.setClipboardData({
          data: this.expObj.ExpCompany + ' ' + this.expObj.ExpNo,

          success(res) {
            that.showExpInfo = false
          },
        })
      },

      closeExp() {
        this.showExpInfo = false
      },

      showMark(e) {
        var index = e.currentTarget.dataset.index
        var obj = this.dataList[index]
        uni.showToast({
          title: obj.RemarkBack,
          icon: 'none',
          duration: 2000,
        })
      },

      //兑换奖品
      goToExchange(e) {
        var obj = this.dataList[e.currentTarget.dataset.index]
        if (obj.PrizeType === 2) {
          this.$common.goRoutePage({
            url: '/v/lipstickmachine/winningrecord/index',
            query: {
              PrizeName: obj.PrizeName,
              JoinTime: obj.WinTime,
              WinRecordId: obj.WinRecordId,
              LotteryType: this.options.LotteryType ? this.options.LotteryType : '0',
            },
          })
        } else if (obj.PrizeType === 1) {
          this.addAdress(e.currentTarget.dataset.index)
        }
      },

      //查看虚拟奖品充值状态
      checkStatus(e) {
        var obj = this.dataList[e.currentTarget.dataset.index]
        this.$common.goRoutePage({
          url: '/v/lottery/rechargeInfo/index',
          query: {
            WinRecordID: obj.WinRecordId,
          },
        })
      },

      getConfig() {
        var that = this
        const data = {
          MallId: this.$store.state.base.mid,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Lipstic/GetLSConfig',
          data,
        }).then((res) => {
          if (res.d) {
            that.serviceConfig = res.d
          }
        })
      },

      findService() {
        this.$common.goRoutePage({
          url: '/v/home/Feedback/List',
        })
      },

      handleCountDownEnd() {},
    },
  }
</script>
<style>
  page {
    background-color: #f4f4f4;
  }
  .body {
    width: 100%;
    height: 100vh;
    position: fixed;
    left: 0;
    top: 0;
    background: #fff;
    z-index: 98;
  }

  .winning-ul {
    overflow: auto;
    position: relative;
  }
  .winning-ul .winning-li {
    width: 702rpx;
    margin-top: 16rpx;
    margin-right: auto;
    margin-left: auto;
    padding: 40rpx 24rpx;
    padding-bottom: 25rpx;
    background: #fff;
    border-radius: 16rpx;
  }
  .winning-ul .winning-li .winning-top {
    display: flex;
  }
  .winning-ul .winning-li .winning-top .winning-left {
    width: 160rpx;
    height: 160rpx;
    margin-right: 24rpx;
    border-radius: 21rpx;
    flex: 0 0 auto;
    overflow: hidden;
  }
  .winning-ul .winning-li .winning-top .winning-left .img {
    width: 100%;
    height: 100%;
  }
  .winning-ul .winning-li .winning-top .winning-right {
    position: relative;
    padding-bottom: 48rpx;
    margin-top: 8rpx;
    flex: 1;
  }
  .winning-ul .winning-li .winning-top .winning-right .right-title {
    display: flex;
    justify-content: space-between;
  }
  .winning-ul .winning-li .winning-top .winning-right .right-title .title-left {
    padding: 0 15rpx;
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #666666;
    letter-spacing: 0;
    line-height: 22rpx;
    border-radius: 8rpx;
    position: relative;
    text-align: center;
  }
  .winning-ul .winning-li .winning-top .winning-right .right-title .title-left::after {
    content: '';
    position: absolute;
    left: 0;
    top: 50%;
    transform: translateY(-50%);
    width: 5rpx;
    height: 5rpx;
    background: #666;
    border-radius: 50%;
  }
  .winning-ul .winning-li .winning-top .winning-right .right-title .title-left::before {
    content: '';
    position: absolute;
    right: 0;
    top: 50%;
    transform: translateY(-50%);
    background: #666;
    width: 5rpx;
    height: 5rpx;
    border-radius: 50%;
  }
  .winning-ul .winning-li .winning-top .winning-right .right-title .title-right {
    font-family: PingFangSC-Regular;
    font-size: 26rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 26rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .sub-title {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 18rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .sub-title .sub-left {
    font-family: PingFangSC-Regular;
    font-size: 30rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 30rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    width: 370rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .sub-title .sub-right {
    font-family: DINAlternate-Bold;
    font-size: 34rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 34rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .sub-title .sub-right .f1 {
    font-family: PingFangSC-Semibold;
    font-size: 22rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 22rpx;
    letter-spacing: 2rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .time-start {
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 20rpx;
    margin-top: 8rpx;
  }
  .winning-ul .winning-li .winning-top .winning-right .time-end {
    opacity: 0.96;
    font-size: 24rpx;
    color: #f76a49;
    letter-spacing: 0;
    line-height: 24rpx;
    margin-top: 16rpx;
    font-weight: 400;
  }
  .winning-ul .winning-li .winning-top .winning-right .time-end.unactive {
    color: #444444;
  }
  .winning-ul .winning-li .winning-top .winning-right .status-tag {
    width: 124rpx;
    height: 40rpx;
    background: #f76a49;
    border-radius: 4rpx 20rpx 20rpx 20rpx;
    position: absolute;
    left: 0;
    bottom: 0;
    color: #fff;
    text-align: center;
    font-family: PingFangSC-Semibold;
    font-size: 22rpx;
    color: #ffffff;
    line-height: 40rpx;
  }
  .winning-ul .winning-li .winning-bottom {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }
  .winning-ul .winning-li .winning-bottom .left-model {
    font-family: PingFangSC-Regular;
    font-size: 18rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 22rpx;
  }
  .winning-ul .winning-li .winning-bottom .right-model {
    display: flex;
    justify-content: space-between;
  }
  .winning-ul .winning-li .winning-bottom .right-model .btn1 {
    opacity: 0.5;
    width: 160rpx;
    height: 56rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    line-height: 56rpx;
    text-align: center;
    border: 1px solid #444444;
    border-radius: 200rpx;
    margin-right: 24rpx;
  }
  .winning-ul .winning-li .winning-bottom .right-model .btn2 {
    width: 160rpx;
    height: 56rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #f5a623;
    line-height: 56rpx;
    text-align: center;
    border: 1px solid #f5a623;
    border-radius: 200rpx;
  }
  .winning-ul .winning-li .winning-bottom-status2 {
    display: flex;
    justify-content: flex-end;
  }
  .winning-ul .winning-li .winning-bottom-status2 .btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 200rpx;
    width: 160rpx;
    height: 56rpx;
    line-height: 56rpx;
    text-align: center;
    color: #fff;
  }
  .winning-ul .winning-li .winning--bottom-status3 {
    display: flex;
    justify-content: flex-end;
  }
  .winning-ul .winning-li .winning--bottom-status3 .btn {
    width: 160rpx;
    height: 56rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    line-height: 56rpx;
    text-align: center;
    border: 1px solid #cccccc;
    border-radius: 200rpx;
  }
  .winning-ul .winning-li .winning--bottom-status4 {
    display: flex;
    justify-content: flex-end;
    align-items: center;
  }
  .winning-ul .winning-li .winning--bottom-status4 .btn-left {
    width: 95rpx;
    height: 92rpx;
    margin-right: 20rpx;
  }
  .winning-ul .winning-li .winning--bottom-status4 .btn-left .img {
    width: 100%;
    height: 100%;
  }
  .winning-ul .winning-li .winning--bottom-status4 .btn-right {
    width: 160rpx;
    height: 56rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    line-height: 56rpx;
    text-align: center;
    border: 2rpx solid #cccccc;
    border-radius: 200rpx;
  }
  .winning-ul .winning-li .winning--bottom-status5 {
    margin-top: -10rpx;
  }
  .winning-ul .winning-li .winning--bottom-status5 .time-font {
    opacity: 0.96;
    font-family: PingFangSC-Semibold;
    font-size: 24rpx;
    color: #f5a623;
    letter-spacing: 0;
    line-height: 24rpx;
  }
  .winning-ul .winning-li .winning--bottom-status5 .btn-right {
    margin-top: 18rpx;
    width: 160rpx;
    height: 56rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    line-height: 56rpx;
    text-align: center;
    border: 1px solid #cccccc;
    border-radius: 200rpx;
    margin-left: auto;
    margin-right: 0;
  }

  .textfont {
    font-family: PingFangSC-Semibold;
    font-size: 36rpx;
    color: #333333;
    letter-spacing: 1.12rpx;
    text-align: center;
    line-height: 36rpx;
  }

  .content {
    background: #fff;
    width: 590rpx;
    border-radius: 28rpx;
    padding: 30rpx;
  }
  .content .company {
    text-align: center;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    margin-top: 10rpx;
    display: flex;
    justify-content: center;
    align-items: center;
  }
  .content .company .left {
    width: 150rpx;
  }
  .content .num {
    text-align: center;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    margin-top: 10rpx;
  }
  .content .btn {
    width: 242rpx;
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 40rpx;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    height: 80rpx;
    line-height: 80rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    margin: 20rpx auto;
  }

  .expList {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 40rpx;
  }
  .expList .cancel {
    background: #f9f9f9;
    border: 2rpx solid rgba(5, 5, 5, 0.1);
    border-radius: 40rpx;
    width: 252rpx;
    height: 80rpx;
    line-height: 80rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #444444;
    letter-spacing: 0;
    text-align: center;
  }

  .service {
    position: fixed;
    left: 36rpx;
    bottom: 64rpx;
    width: 104rpx;
    height: 104rpx;
    border-radius: 50%;
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    background: #fff;
    box-shadow: 0 8rpx 26rpx 0 rgba(0, 0, 0, 0.1);
  }
  .service .service-img {
    width: 40rpx;
    height: 40rpx;
    margin-bottom: 8rpx;
  }
  .service .service-text {
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 20rpx;
  }

  .no-data {
    position: fixed;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
  }

  .select-open-btn {
    font-family: PingFangSC-Semibold;
    font-size: 28rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 28rpx;
    text-align: center;
    padding: 32rpx 0;
    padding-bottom: 26rpx;
    display: flex;
    justify-content: center;
    align-items: center;
    position: fixed;
    left: 0;
    width: 100%;
    background: #f4f4f4;
    z-index: 30;
  }
  .select-open-btn .img {
    width: 32rpx;
    height: 32rpx;
  }

  .select-pop .select-pop-bg {
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.5);
    position: fixed;
    left: 0;
    top: 0;
    /*   #ifdef  H5   */
    top: calc(88rpx + constant(safe-area-inset-top));
    top: calc(88rpx + env(safe-area-inset-top));
    /*   #endif   */
  }

  .select-pop .pop-select-font {
    font-family: PingFangSC-Regular;
    font-size: 34rpx;
  }

  .select-pop .content {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    background: #fff;
    border-radius: 15rpx 15rpx 0 0;
    transition: bottom 0.4s;
  }
  .select-pop .content .btn {
    border-radius: 10rpx;
  }
  .select-pop .content .btn1 {
    background: #f1f2f3;
    color: #06c160;
  }
  .select-pop .content .btn2 {
    background: #06c160;
    color: #f1f2f3;
  }
  .select-pop .content .btn-list {
    display: flex;
    justify-content: space-between;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwdUVlM3dxJTNFIiwiPG5vIHNvdXJjZT4iXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsMENBQTBDO0FBQzFDO0VBQ0UseUJBQXlCLEVBQUU7O0FBRTdCO0VBQ0UsY0FBYyxFQUFFO0VBQ2hCO0lBQ0UsYUFBYTtJQUNiLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsaUJBQWlCO0lBQ2pCLG9CQUFvQjtJQUNwQixxQkFBcUI7SUFDckIsZ0JBQWdCO0lBQ2hCLG9CQUFvQixFQUFFO0lBQ3RCO01BQ0UsYUFBYSxFQUFFO01BQ2Y7UUFDRSxhQUFhO1FBQ2IsY0FBYztRQUNkLG1CQUFtQjtRQUNuQixvQkFBb0I7UUFDcEIsY0FBYztRQUNkLGdCQUFnQixFQUFFO1FBQ2xCO1VBQ0UsV0FBVztVQUNYLFlBQVksRUFBRTtNQUNsQjtRQUNFLGtCQUFrQjtRQUNsQixxQkFBcUI7UUFDckIsZ0JBQWdCO1FBQ2hCLE9BQU8sRUFBRTtRQUNUO1VBQ0UsYUFBYTtVQUNiLDhCQUE4QixFQUFFO1VBQ2hDO1lBQ0UsZ0JBQWdCO1lBQ2hCLCtCQUErQjtZQUMvQixnQkFBZ0I7WUFDaEIsY0FBYztZQUNkLGlCQUFpQjtZQUNqQixrQkFBa0I7WUFDbEIsbUJBQW1CO1lBQ25CLGtCQUFrQjtZQUNsQixrQkFBa0IsRUFBRTtZQUNwQjtjQUNFLFdBQVc7Y0FDWCxrQkFBa0I7Y0FDbEIsT0FBTztjQUNQLFFBQVE7Y0FDUiwyQkFBMkI7Y0FDM0IsV0FBVztjQUNYLFlBQVk7Y0FDWixnQkFBZ0I7Y0FDaEIsa0JBQWtCLEVBQUU7WUFDdEI7Y0FDRSxXQUFXO2NBQ1gsa0JBQWtCO2NBQ2xCLFFBQVE7Y0FDUixRQUFRO2NBQ1IsMkJBQTJCO2NBQzNCLGdCQUFnQjtjQUNoQixXQUFXO2NBQ1gsWUFBWTtjQUNaLGtCQUFrQixFQUFFO1VBQ3hCO1lBQ0UsK0JBQStCO1lBQy9CLGdCQUFnQjtZQUNoQixjQUFjO1lBQ2QsaUJBQWlCO1lBQ2pCLGtCQUFrQixFQUFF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NkMsRUFBRTtFQUMvQztJQUNFLFlBQVk7SUFDWixhQUFhO0lBQ2IsbUJBQW1CLEVBQUU7RUFDdkI7SUFDRSwrQkFBK0I7SUFDL0IsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxpQkFBaUI7SUFDakIsa0JBQWtCLEVBQUU7O0FBRXhCO0VBQ0UsZUFBZTtFQUNmLFNBQVM7RUFDVCxRQUFRO0VBQ1IsZ0NBQWdDLEVBQUU7O0FBRXBDO0VBQ0UsZ0NBQWdDO0VBQ2hDLGdCQUFnQjtFQUNoQixjQUFjO0VBQ2QsaUJBQWlCO0VBQ2pCLGtCQUFrQjtFQUNsQixrQkFBa0I7RUFDbEIsZ0JBQWdCO0VBQ2hCLHFCQUFxQjtFQUNyQixhQUFhO0VBQ2IsdUJBQXVCO0VBQ3ZCLG1CQUFtQjtFQUNuQixlQUFlO0VBQ2YsT0FBTztFQUNQLFdBQVc7RUFDWCxtQkFBbUI7RUFDbkIsV0FBVyxFQUFFO0VBQ2I7SUFDRSxZQUFZO0lBQ1osYUFBYSxFQUFFOztBQUVuQjtFQUNFLFdBQVc7RUFDWCxZQUFZO0VBQ1osOEJBQThCO0VBQzlCLGVBQWU7RUFDZixPQUFPO0VBQ1AsTUFBTTtFQzdWUixvQkFBQTtFQUFBLGlEQUFBO0VBQUEsNENBQUE7RUFBQSxnQkFBQSxDRDZWVTs7QUFFVjtFQUNFLCtCQUErQjtFQUMvQixnQkFBZ0IsRUFBRTs7QUFFcEI7RUFDRSxlQUFlO0VBQ2YsT0FBTztFQUNQLFNBQVM7RUFDVCxXQUFXO0VBQ1gsZ0JBQWdCO0VBQ2hCLDhCQUE4QjtFQUM5QixzQkFBc0IsRUFBRTtFQUN4QjtJQUNFLG9CQUFvQixFQUFFO0VBQ3hCO0lBQ0UsbUJBQW1CO0lBQ25CLGNBQWMsRUFBRTtFQUNsQjtJQUNFLG1CQUFtQjtJQUNuQixjQUFjLEVBQUU7RUFDbEI7SUFDRSxhQUFhO0lBQ2IsOEJBQThCLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGltcG9ydCBcIi4uLy4uLy4uL3N0YXRpYy9hc3NldC9zbWNmb250X3YyXCI7XG5wYWdlIHtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2Y0ZjRmNDsgfVxuXG4ud2lubmluZy11bCB7XG4gIG92ZXJmbG93OiBhdXRvOyB9XG4gIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIHtcbiAgICB3aWR0aDogNzAycnB4O1xuICAgIG1hcmdpbi10b3A6IDE2cnB4O1xuICAgIG1hcmdpbi1yaWdodDogYXV0bztcbiAgICBtYXJnaW4tbGVmdDogYXV0bztcbiAgICBwYWRkaW5nOiA0MHJweCAyNHJweDtcbiAgICBwYWRkaW5nLWJvdHRvbTogMjVycHg7XG4gICAgYmFja2dyb3VuZDogI2ZmZjtcbiAgICBib3JkZXItcmFkaXVzOiAxNnJweDsgfVxuICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCB7XG4gICAgICBkaXNwbGF5OiBmbGV4OyB9XG4gICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy10b3AgLndpbm5pbmctbGVmdCB7XG4gICAgICAgIHdpZHRoOiAxNjBycHg7XG4gICAgICAgIGhlaWdodDogMTYwcnB4O1xuICAgICAgICBtYXJnaW4tcmlnaHQ6IDI0cnB4O1xuICAgICAgICBib3JkZXItcmFkaXVzOiAyMXJweDtcbiAgICAgICAgZmxleDogMCAwIGF1dG87XG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47IH1cbiAgICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctdG9wIC53aW5uaW5nLWxlZnQgLmltZyB7XG4gICAgICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICAgICAgaGVpZ2h0OiAxMDAlOyB9XG4gICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy10b3AgLndpbm5pbmctcmlnaHQge1xuICAgICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gICAgICAgIHBhZGRpbmctYm90dG9tOiA0OHJweDtcbiAgICAgICAgbWFyZ2luLXRvcDogOHJweDtcbiAgICAgICAgZmxleDogMTsgfVxuICAgICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy10b3AgLndpbm5pbmctcmlnaHQgLnJpZ2h0LXRpdGxlIHtcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xuICAgICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjsgfVxuICAgICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAucmlnaHQtdGl0bGUgLnRpdGxlLWxlZnQge1xuICAgICAgICAgICAgcGFkZGluZzogMCAxNXJweDtcbiAgICAgICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICAgICAgY29sb3I6ICM2NjY2NjY7XG4gICAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgICAgIGxpbmUtaGVpZ2h0OiAyMnJweDtcbiAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDhycHg7XG4gICAgICAgICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gICAgICAgICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7IH1cbiAgICAgICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAucmlnaHQtdGl0bGUgLnRpdGxlLWxlZnQ6OmFmdGVyIHtcbiAgICAgICAgICAgICAgY29udGVudDogJyc7XG4gICAgICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICAgICAgICAgICAgbGVmdDogMDtcbiAgICAgICAgICAgICAgdG9wOiA1MCU7XG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogdHJhbnNsYXRlWSgtNTAlKTtcbiAgICAgICAgICAgICAgd2lkdGg6IDVycHg7XG4gICAgICAgICAgICAgIGhlaWdodDogNXJweDtcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogIzY2NjtcbiAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogNTAlOyB9XG4gICAgICAgICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy10b3AgLndpbm5pbmctcmlnaHQgLnJpZ2h0LXRpdGxlIC50aXRsZS1sZWZ0OjpiZWZvcmUge1xuICAgICAgICAgICAgICBjb250ZW50OiAnJztcbiAgICAgICAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgICAgICAgICByaWdodDogMDtcbiAgICAgICAgICAgICAgdG9wOiA1MCU7XG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogdHJhbnNsYXRlWSgtNTAlKTtcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogIzY2NjtcbiAgICAgICAgICAgICAgd2lkdGg6IDVycHg7XG4gICAgICAgICAgICAgIGhlaWdodDogNXJweDtcbiAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogNTAlOyB9XG4gICAgICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctdG9wIC53aW5uaW5nLXJpZ2h0IC5yaWdodC10aXRsZSAudGl0bGUtcmlnaHQge1xuICAgICAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMjZycHg7XG4gICAgICAgICAgICBjb2xvcjogIzk5OTk5OTtcbiAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgICAgICAgbGluZS1oZWlnaHQ6IDI2cnB4OyB9XG4gICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAuc3ViLXRpdGxlIHtcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xuICAgICAgICAgIG1hcmdpbi10b3A6IDE4cnB4OyB9XG4gICAgICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctdG9wIC53aW5uaW5nLXJpZ2h0IC5zdWItdGl0bGUgLnN1Yi1sZWZ0IHtcbiAgICAgICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgICAgICAgICBmb250LXNpemU6IDMwcnB4O1xuICAgICAgICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgICAgIGxpbmUtaGVpZ2h0OiAzMHJweDtcbiAgICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XG4gICAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcbiAgICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3dyYXA7XG4gICAgICAgICAgICB3aWR0aDogMzcwcnB4OyB9XG4gICAgICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctdG9wIC53aW5uaW5nLXJpZ2h0IC5zdWItdGl0bGUgLnN1Yi1yaWdodCB7XG4gICAgICAgICAgICBmb250LWZhbWlseTogRElOQWx0ZXJuYXRlLUJvbGQ7XG4gICAgICAgICAgICBmb250LXNpemU6IDM0cnB4O1xuICAgICAgICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgICAgIGxpbmUtaGVpZ2h0OiAzNHJweDsgfVxuICAgICAgICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctdG9wIC53aW5uaW5nLXJpZ2h0IC5zdWItdGl0bGUgLnN1Yi1yaWdodCAuZjEge1xuICAgICAgICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1TZW1pYm9sZDtcbiAgICAgICAgICAgICAgZm9udC1zaXplOiAyMnJweDtcbiAgICAgICAgICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgICAgICAgICBsaW5lLWhlaWdodDogMjJycHg7XG4gICAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAycnB4OyB9XG4gICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAudGltZS1zdGFydCB7XG4gICAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgICAgIGxpbmUtaGVpZ2h0OiAyMHJweDtcbiAgICAgICAgICBtYXJnaW4tdG9wOiA4cnB4OyB9XG4gICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAudGltZS1lbmQge1xuICAgICAgICAgIG9wYWNpdHk6IDAuOTY7XG4gICAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgICBjb2xvcjogI0Y3NkE0OTtcbiAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgICBsaW5lLWhlaWdodDogMjRycHg7XG4gICAgICAgICAgbWFyZ2luLXRvcDogMTZycHg7IH1cbiAgICAgICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy10b3AgLndpbm5pbmctcmlnaHQgLnRpbWUtZW5kLnVuYWN0aXZlIHtcbiAgICAgICAgICAgIGNvbG9yOiAjNDQ0NDQ0OyB9XG4gICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLXRvcCAud2lubmluZy1yaWdodCAuc3RhdHVzLXRhZyB7XG4gICAgICAgICAgd2lkdGg6IDEyNHJweDtcbiAgICAgICAgICBoZWlnaHQ6IDQwcnB4O1xuICAgICAgICAgIGJhY2tncm91bmQ6ICNGNzZBNDk7XG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogNHJweCAyMHJweCAyMHJweCAyMHJweDtcbiAgICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgICAgICAgbGVmdDogMDtcbiAgICAgICAgICBib3R0b206IDA7XG4gICAgICAgICAgY29sb3I6ICNmZmY7XG4gICAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgICAgICAgIGZvbnQtc2l6ZTogMjJycHg7XG4gICAgICAgICAgY29sb3I6ICNGRkZGRkY7XG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDQwcnB4OyB9XG4gICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctYm90dG9tIHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuOyB9XG4gICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy1ib3R0b20gLmxlZnQtbW9kZWwge1xuICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgICBmb250LXNpemU6IDE4cnB4O1xuICAgICAgICBjb2xvcjogIzk5OTk5OTtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAyMnJweDsgfVxuICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctYm90dG9tIC5yaWdodC1tb2RlbCB7XG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjsgfVxuICAgICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy1ib3R0b20gLnJpZ2h0LW1vZGVsIC5idG4xIHtcbiAgICAgICAgICBvcGFjaXR5OiAwLjU7XG4gICAgICAgICAgd2lkdGg6IDE2MHJweDtcbiAgICAgICAgICBoZWlnaHQ6IDU2cnB4O1xuICAgICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICAgICAgICBsaW5lLWhlaWdodDogNTZycHg7XG4gICAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgICAgIGJvcmRlcjogMXJweCBzb2xpZCAjNDQ0NDQ0O1xuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDIwMHJweDtcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDI0cnB4OyB9XG4gICAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLWJvdHRvbSAucmlnaHQtbW9kZWwgLmJ0bjIge1xuICAgICAgICAgIHdpZHRoOiAxNjBycHg7XG4gICAgICAgICAgaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgICAgY29sb3I6ICNmNWE2MjM7XG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDU2cnB4O1xuICAgICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICAgICAgICBib3JkZXI6IDFycHggc29saWQgI2Y1YTYyMztcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiAyMDBycHg7IH1cbiAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy1ib3R0b20tc3RhdHVzMiB7XG4gICAgICBkaXNwbGF5OiBmbGV4O1xuICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDsgfVxuICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctYm90dG9tLXN0YXR1czIgLmJ0biB7XG4gICAgICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCg5MGRlZywgI0Y1QTYyMyAwJSwgI0ZGNzIyQiAxMDAlKTtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMjAwcnB4O1xuICAgICAgICB3aWR0aDogMTYwcnB4O1xuICAgICAgICBoZWlnaHQ6IDU2cnB4O1xuICAgICAgICBsaW5lLWhlaWdodDogNTZycHg7XG4gICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICAgICAgY29sb3I6ICNmZmY7IH1cbiAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy0tYm90dG9tLXN0YXR1czMge1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7IH1cbiAgICAgIC53aW5uaW5nLXVsIC53aW5uaW5nLWxpIC53aW5uaW5nLS1ib3R0b20tc3RhdHVzMyAuYnRuIHtcbiAgICAgICAgd2lkdGg6IDE2MHJweDtcbiAgICAgICAgaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgICBib3JkZXI6IDFycHggc29saWQgI2NjY2NjYztcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMjAwcnB4OyB9XG4gICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctLWJvdHRvbS1zdGF0dXM0IHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctLWJvdHRvbS1zdGF0dXM0IC5idG4tbGVmdCB7XG4gICAgICAgIHdpZHRoOiA5NXJweDtcbiAgICAgICAgaGVpZ2h0OiA5MnJweDtcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAyMHJweDsgfVxuICAgICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy0tYm90dG9tLXN0YXR1czQgLmJ0bi1sZWZ0IC5pbWcge1xuICAgICAgICAgIHdpZHRoOiAxMDAlO1xuICAgICAgICAgIGhlaWdodDogMTAwJTsgfVxuICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctLWJvdHRvbS1zdGF0dXM0IC5idG4tcmlnaHQge1xuICAgICAgICB3aWR0aDogMTYwcnB4O1xuICAgICAgICBoZWlnaHQ6IDU2cnB4O1xuICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICAgICAgbGluZS1oZWlnaHQ6IDU2cnB4O1xuICAgICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgICAgIGJvcmRlcjogMXJweCBzb2xpZCAjY2NjY2NjO1xuICAgICAgICBib3JkZXItcmFkaXVzOiAyMDBycHg7IH1cbiAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy0tYm90dG9tLXN0YXR1czUge1xuICAgICAgbWFyZ2luLXRvcDogLTEwcnB4OyB9XG4gICAgICAud2lubmluZy11bCAud2lubmluZy1saSAud2lubmluZy0tYm90dG9tLXN0YXR1czUgLnRpbWUtZm9udCB7XG4gICAgICAgIG9wYWNpdHk6IDAuOTY7XG4gICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgICBjb2xvcjogI2Y1YTYyMztcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAyNHJweDsgfVxuICAgICAgLndpbm5pbmctdWwgLndpbm5pbmctbGkgLndpbm5pbmctLWJvdHRvbS1zdGF0dXM1IC5idG4tcmlnaHQge1xuICAgICAgICBtYXJnaW4tdG9wOiAxOHJweDtcbiAgICAgICAgd2lkdGg6IDE2MHJweDtcbiAgICAgICAgaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgICBib3JkZXI6IDFycHggc29saWQgI2NjY2NjYztcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMjAwcnB4O1xuICAgICAgICBtYXJnaW4tbGVmdDogYXV0bztcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAwOyB9XG5cbi50ZXh0Zm9udCB7XG4gIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICBmb250LXNpemU6IDM2cnB4O1xuICBjb2xvcjogIzMzMzMzMztcbiAgbGV0dGVyLXNwYWNpbmc6IDEuMTJycHg7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgbGluZS1oZWlnaHQ6IDM2cnB4OyB9XG5cbi5jb250ZW50IHtcbiAgYmFja2dyb3VuZDogI2ZmZjtcbiAgd2lkdGg6IDU5MHJweDtcbiAgYm9yZGVyLXJhZGl1czogMjhycHg7XG4gIHBhZGRpbmc6IDMwcnB4OyB9XG4gIC5jb250ZW50IC5jb21wYW55IHtcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgZm9udC1zaXplOiAzMnJweDtcbiAgICBtYXJnaW4tdG9wOiAxMHJweDtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7IH1cbiAgICAuY29udGVudCAuY29tcGFueSAubGVmdCB7XG4gICAgICB3aWR0aDogMTUwcnB4OyB9XG4gIC5jb250ZW50IC5udW0ge1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1TZW1pYm9sZDtcbiAgICBmb250LXNpemU6IDMycnB4O1xuICAgIG1hcmdpbi10b3A6IDEwcnB4OyB9XG4gIC5jb250ZW50IC5idG4ge1xuICAgIHdpZHRoOiAyNDJycHg7XG4gICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDkwZGVnLCAjRjVBNjIzIDAlLCAjRkY3MjJCIDEwMCUpO1xuICAgIGJvcmRlci1yYWRpdXM6IDQwcnB4O1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgaGVpZ2h0OiA4MHJweDtcbiAgICBsaW5lLWhlaWdodDogODBycHg7XG4gICAgY29sb3I6ICNGRkZGRkY7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIG1hcmdpbjogMjBycHggYXV0bzsgfVxuXG4uZXhwTGlzdCB7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgbWFyZ2luLXRvcDogNDBycHg7IH1cbiAgLmV4cExpc3QgLmNhbmNlbCB7XG4gICAgYmFja2dyb3VuZDogI0Y5RjlGOTtcbiAgICBib3JkZXI6IDJycHggc29saWQgcmdiYSg1LCA1LCA1LCAwLjEpO1xuICAgIGJvcmRlci1yYWRpdXM6IDQwcnB4O1xuICAgIHdpZHRoOiAyNTJycHg7XG4gICAgaGVpZ2h0OiA4MHJweDtcbiAgICBsaW5lLWhlaWdodDogODBycHg7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDMycnB4O1xuICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuXG4uc2VydmljZSB7XG4gIHBvc2l0aW9uOiBmaXhlZDtcbiAgbGVmdDogMzZycHg7XG4gIGJvdHRvbTogNjRycHg7XG4gIHdpZHRoOiAxMDRycHg7XG4gIGhlaWdodDogMTA0cnB4O1xuICBib3JkZXItcmFkaXVzOiA1MCU7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XG4gIGp1c3RpZnktY29udGVudDogY2VudGVyO1xuICBhbGlnbi1pdGVtczogY2VudGVyO1xuICBiYWNrZ3JvdW5kOiAjZmZmO1xuICBib3gtc2hhZG93OiAwIDhycHggMjZycHggMCByZ2JhKDAsIDAsIDAsIDAuMSk7IH1cbiAgLnNlcnZpY2UgLnNlcnZpY2UtaW1nIHtcbiAgICB3aWR0aDogNDBycHg7XG4gICAgaGVpZ2h0OiA0MHJweDtcbiAgICBtYXJnaW4tYm90dG9tOiA4cnB4OyB9XG4gIC5zZXJ2aWNlIC5zZXJ2aWNlLXRleHQge1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgZm9udC1zaXplOiAyMHJweDtcbiAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICBsaW5lLWhlaWdodDogMjBycHg7IH1cblxuLm5vLWRhdGEge1xuICBwb3NpdGlvbjogZml4ZWQ7XG4gIGxlZnQ6IDUwJTtcbiAgdG9wOiA1MCU7XG4gIHRyYW5zZm9ybTogdHJhbnNsYXRlKC01MCUsIC01MCUpOyB9XG5cbi5zZWxlY3Qtb3Blbi1idG4ge1xuICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1TZW1pYm9sZDtcbiAgZm9udC1zaXplOiAyOHJweDtcbiAgY29sb3I6ICM0NDQ0NDQ7XG4gIGxldHRlci1zcGFjaW5nOiAwO1xuICBsaW5lLWhlaWdodDogMjhycHg7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgcGFkZGluZzogMzJycHggMDtcbiAgcGFkZGluZy1ib3R0b206IDI2cnB4O1xuICBkaXNwbGF5OiBmbGV4O1xuICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgcG9zaXRpb246IGZpeGVkO1xuICBsZWZ0OiAwO1xuICB3aWR0aDogMTAwJTtcbiAgYmFja2dyb3VuZDogI2Y0ZjRmNDtcbiAgei1pbmRleDogOTk7IH1cbiAgLnNlbGVjdC1vcGVuLWJ0biAuaW1nIHtcbiAgICB3aWR0aDogMzJycHg7XG4gICAgaGVpZ2h0OiAzMnJweDsgfVxuXG4uc2VsZWN0LXBvcCAuc2VsZWN0LXBvcC1iZyB7XG4gIHdpZHRoOiAxMDAlO1xuICBoZWlnaHQ6IDEwMCU7XG4gIGJhY2tncm91bmQ6IHJnYmEoMCwgMCwgMCwgMC41KTtcbiAgcG9zaXRpb246IGZpeGVkO1xuICBsZWZ0OiAwO1xuICB0b3A6IDA7IH1cblxuLnNlbGVjdC1wb3AgLnBvcC1zZWxlY3QtZm9udCB7XG4gIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gIGZvbnQtc2l6ZTogMzRycHg7IH1cblxuLnNlbGVjdC1wb3AgLmNvbnRlbnQge1xuICBwb3NpdGlvbjogZml4ZWQ7XG4gIGxlZnQ6IDA7XG4gIGJvdHRvbTogMDtcbiAgd2lkdGg6IDEwMCU7XG4gIGJhY2tncm91bmQ6ICNmZmY7XG4gIGJvcmRlci1yYWRpdXM6IDE1cnB4IDE1cnB4IDAgMDtcbiAgdHJhbnNpdGlvbjogYm90dG9tIC40czsgfVxuICAuc2VsZWN0LXBvcCAuY29udGVudCAuYnRuIHtcbiAgICBib3JkZXItcmFkaXVzOiAxMHJweDsgfVxuICAuc2VsZWN0LXBvcCAuY29udGVudCAuYnRuMSB7XG4gICAgYmFja2dyb3VuZDogI2YxZjJmMztcbiAgICBjb2xvcjogIzA2YzE2MDsgfVxuICAuc2VsZWN0LXBvcCAuY29udGVudCAuYnRuMiB7XG4gICAgYmFja2dyb3VuZDogIzA2YzE2MDtcbiAgICBjb2xvcjogI2YxZjJmMzsgfVxuICAuc2VsZWN0LXBvcCAuY29udGVudCAuYnRuLWxpc3Qge1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuOyB9XG4iLG51bGxdfQ== */
</style>
