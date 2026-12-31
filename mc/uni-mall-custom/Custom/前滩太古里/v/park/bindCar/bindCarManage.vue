<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>

    <template v-if="isShow">
      <view :class="'park-body ' + (!isSupportNoPwdPayOptions && isShow && bindCarList.length > 0 ? 'default-parking' : '')">
        <view class="carmage-list" v-if="bindCarList.length">
          <view class="carmage-item open" v-for="(item, index) in bindCarList" :key="index" :data-open="item.isOpen ? 0 : 1" :data-index="index" @click.stop="openItem">
            <view :class="'tit ' + (isSupportNoPwdPayOptions && isSupportNoPwdPay && authList.length ? (item.isOpen ? '' : 'bt-radius jc') : '')">
              <view class="num">
                <text>{{ item.plateNo | getPlateNoSplite(0) }}</text>
                <text class="splite">·</text>
                <text>{{ item.plateNo | getPlateNoSplite(1) }}</text>
              </view>
              <text class="untiedbtn" @click.stop="unBindCarTip" :data-index="index">解绑</text>
            </view>

            <view v-if="isSupportNoPwdPayOptions && item.isSupportNoPwdPay" :class="'con animated ' + (firstIn ? (item.isSupportNoPwdPay ? 'slideInDown1' : 'hide') : item.isSupportNoPwdPay ? 'slideInDown1 ' : 'slideInDown2')">
              <view class="parkstyle">
                <text class="name">无感停车支付方式</text>
                <view class="equaitybox">
                  <view class="item df-ic" v-if="item.isSupportRightsPay"><view class="equaity-icon icon1"></view><view>享受停车优惠</view></view>
                  <view class="item df-ic"><view class="equaity-icon icon2"></view><view>免缴费极速离场</view></view>
                </view>
              </view>

              <!--支付方式 无感支付 -->
              <view class="spay">
                <view v-for="(aItem, aindex) in item.noPwdList" :key="aindex" :class="'bar ' + (aItem.isFinish == 2 ? '' : 'nocur')">
                  <view>
                    <view>
                      <view :class="'paricon ' + aItem.className"></view>
                      <text class="name">{{ aItem.name }}</text>
                    </view>
                    <text class="tipbox" v-if="aItem.desc && aItem.desc != ''">{{ aItem.desc }}</text>
                  </view>
                  <view class="load_s_btn" v-if="aItem.isFinish == 0">
                    <view class="la-ball-clip-rotate la-2x">
                      <view class="rotate-leaf"></view>
                    </view>
                    <view>查询中</view>
                  </view>
                  <template v-else-if="!aItem.noPwdPayUseStatus">
                    <view class="bg_no" @click.stop="gotoOpen(aItem)" :class="aItem.openBtnClassName">去开启</view>
                  </template>
                  <view @click.stop="gotoUnauthTap(aItem)" class="cancelbtn" v-else-if="aItem.noPwdPayUseStatus">取消授权</view>
                </view>
              </view>
            </view>
          </view>

          <!--添加车辆-->
          <view class="addcarbox">
            <view :data-url="pageLinkConfig.addBindCar" @click="gotoPage" class="addbar df-ic"><text class="plusicon_n df-ic"></text><text class="tit">添加车辆</text></view>
          </view>
        </view>

        <!--未绑定车辆-->
        <view class="nobindcar" v-else>
          <view class="hd">
            <image src="https://i1.mallcoo.cn/sp_mall/68ubz319-9331-4f9f-ac46-e30918a604aa.png" class="pic"></image>
            <text>尚未绑定车辆</text>
          </view>
          <view class="con">
            <view :data-url="pageLinkConfig.addBindCar" @click.stop="gotoPage" class="bind-button">
              <template v-if="isSupportNoPwdPay && authList.length"> <text class="plusicon">+</text>添加车辆 体验无感停车</template>
              <template v-else><text class="plusicon">+</text>添加车辆</template>
            </view>

            <view v-if="isSupportNoPwdPay && authList.length" class="equitybox">
              <view class="item df-ic">
                <view class="newiconfont icon-qttgl-lightning"></view>
                出场免缴费极速离场
              </view>
              <view class="item df-ic">
                <view class="newiconfont icon-qttgl-no-sense"></view>
                支持优惠自动使用
              </view>
            </view>
          </view>
        </view>
      </view>

      <!-- 底部背景图片 -->
      <view class="park-bottom-bg"></view>
    </template>

    <!-- 底部菜单 -->
    <mc-park-tab-bar :parkId="pid" highBtnId="2"></mc-park-tab-bar>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!-- 弹框 -->
    <mc-modal ref="mcModal2">
      <view class="confirm-open-modal">
        <view class="modal-title">{{ platform === 'mp-weixin' ? '微信' : '支付宝' }}无感停车缴费顺序</view>
        <view class="tips">
          <view class="icon">
            <image class="image" src="https://i1.mallcoo.cn/sp_mall/7c0c66fc-b679-4b15-9297-212ab5299659.png"></image>
          </view>
          免缴费极速离场
        </view>
        <view class="pay-step-image">
          <image v-if="platform === 'mp-weixin'" class="image" src="https://i1.mallcoo.cn/sp_mall/7f076a56-56bb-4282-864f-0654b7faa43b.png"></image>
          <image v-if="platform === 'mp-alipay'" class="image" src="https://i1.mallcoo.cn/sp_mall/748fd837-9880-4ba4-ade2-4df9772193d7.png"></image>
          <view class="pay-step-tips"> 无感停车缴费不支持积分抵扣 </view>
        </view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '车辆管理',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        pid: -1, //车场id
        bindCarList: [], //绑定的车牌列表
        isSupportNoPwdPay: false,
        isSupportRightsPay: false,
        isShow: false,
        weixinPath: '',
        weixinPathPass: '',
        weixinPointPathPass: '',
        mCOpendID: '',
        oMCOpendID: '',
        authList: [{}],
        curBCIndex: 0,
        firstIn: true,
        getUseRights: false,
        loading: false,
        parkType: 0,
        isSupportNoPwdPayOptions: false,
        currentItem: {},
        shareUrl: ''
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      const { pid, MCOpendID, parkType, isSupportNoPwdPayOptions, isSupportNoPwdPay } = this.$Route.query

      this.pid = pid || 0
      this.oMCOpendID = MCOpendID || ''
      this.parkType = parkType || 0
      this.isSupportNoPwdPayOptions = isSupportNoPwdPayOptions === 'true' || isSupportNoPwdPay === 'true'
      if (this.platform === 'mp-weixin') {
        this.getMcOpendID((mCOpendID) => {
          this.mCOpendID = mCOpendID
        }, false)
      }
      this.shareUrl = this.$common.getShareUrl({
        isSupportNoPwdPayOptions: isSupportNoPwdPayOptions,
        isSupportNoPwdPay: isSupportNoPwdPay,
        parkType: parkType,
        MCOpendID: MCOpendID,
        pid: pid,
      })
    },
    onShow() {
      if (!this.isLogin) {
        this.gotoLogin()
        return
      }
      this.getBindCarList()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '车辆管理',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          addBindCar: `/v/park/bindCar/addBindCar?pid=${this.pid}&parkType=${this.parkType}&isSupportNoPwdPayOptions=${this.isSupportNoPwdPayOptions}`,
        }
      },
      ...mapGetters(['mid', 'lightUid', 'appId', 'isvAppId', 'miniOpenId', 'wxOpenId', 'domain', 'platform']),
    },
    methods: {
      openItem(e) {
        const { index } = e.currentTarget.dataset
        this.firstIn = false
        this.bindCarList[index].isOpen = !this.bindCarList[index].isOpen
      },
      //查询列表
      async getBindCarList() {
        const res = await this.$axios({
          url: 'api/taikooli/Park/UserPlateNoList',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })
        if (res.m === 1 && res.d) {
          res.d.forEach((item) => {
            item.noPwdList = [
              {
                className: 'wxicon',
                // className = 'zfbicon'
                name: item.noPwdPayTypeStr,
                noPwdPayType: item.noPwdPayType,
                ...item,
              },
            ]
          })
          this.bindCarList = res.d || []
          this.isShow = true
        } else {
          this.$common.showToast(res?.e || '网络异常,请重试')
        }
      },
      gotoOpen(item) {
        this.$showModal({
          name: 'mcModal2',
          confirmText: '确定开启',
          modalClass: 'modal-container-class',
          success: (res) => {
            if (res.confirm) {
              this.gotoAuth(item, '/pages/auth-creditpay/auth-creditpay', true)
            }
          },
        })
      },
      async gotoAuth(item, weixinPathDefault, needQueryState) {
        const res = await this.$axios({
          url: 'api/taikooli/BindCar/GetBindCarWeixinPoint',
          data: {
            plateNo: item.plateNo,
            needQueryState,
            plateBindID: item.id,
            openId: this.miniOpenId || this.wxOpenId,
            uuid: this.lightUid,
            mallID: this.mid,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
            returnUrl: this.shareUrl
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const pathRes = res.d
          if (this.platform === 'mp-weixin') {
            const length = pathRes.split('?').length
            const wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
            this.weixinPointPathPass = length > 1 ? pathRes.split('?')[0] : weixinPathDefault
            this.weixinPath = wxPath
            this.openWeixinPointAuth(item)
          } else if (this.platform === 'mp-alipay') {
            util.gotoAliPayMiniPark({
              plateNo: item.plateNo,
              isvAppId: this.isvAppId,
              isvCreditUrl: this.shareUrl,
            })
          }
        } else {
          this.$common.showToast(res?.e || '获取配置失败')
        }
      },
      openWeixinPointAuth(item) {
        util.gotoWxMiniPointPark({
          plateNo: item.plateNo,
          openId: this.miniOpenId || this.wxOpenId,
          path: this.weixinPointPathPass,
          wxPath: this.weixinPath,
        })
      },
      unBindCarTip(e) {
        const { index } = e.currentTarget.dataset
        this.curBCIndex = index
        this.$showModal({
          content: '确定解绑此车辆？',
          success: (res) => {
            if (res.confirm) {
              this.unBindCar()
            }
          },
        })
      },
      //解绑
      async unBindCar() {
        if (this.loading) return
        this.loading = true
        const res = await this.$axios({
          url: 'api/taikooli/Park/DeleteUserPlateNo',
          data: {
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
            mallID: this.mid,
            id: this.bindCarList[this.curBCIndex].id,
            uuid: this.lightUid,
            parkType: this.parkType,
          },
        })
        this.loading = false
        if (res.m === 1) {
          this.getBindCarList()
        } else {
          this.$common.showToast(res?.e || '网络异常,请重试')
        }
      },
      gotoUnauthTap(item) {
        const { noPwdPayType } = item
        switch (noPwdPayType) {
          case 1:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixinPoint(item, '/pages/auth-creditpay/auth-creditpay', false)
            } else {
              this.$common.showToast(`如需关闭，请在${this.platform === 'mp-weixin' ? '微信' : '支付宝'}服务中设置`)
            }
            break

          case 2:
            if (this.platform === 'mp-alipay') {
              util.gotoAliPayMiniPark({
                bindCar: false,
              })
            } else {
              this.$common.showToast('如需关闭，请在支付宝服务中设置')
            }
            break

          default:
        }
      },
    },
  }
</script>

<style>
  page {
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/css/reset';

  .park-body {
    padding-bottom: calc(var(--safe-bottom) + 290rpx);
    padding-top: 0.24rem !important;
  }

  .animated {
    animation-duration: 2s;
  }

  @keyframes slideInDown1 {
    from {
      max-height: 0;
      opacity: 0;
    }

    to {
      max-height: 500px;
      opacity: 1;
    }
  }

  @keyframes slideInDown2 {
    from {
      max-height: 500px;
      opacity: 1;
    }
    to {
      opacity: 0;
      max-height: 0;
      padding-bottom: 0;
    }
  }

  .slideInDown1 {
    animation-name: slideInDown1;
    animation-duration: 0.32s !important;
  }

  .slideInDown2 {
    animation-name: slideInDown2;
    animation-duration: 0.32s !important;
  }

  .bg_green,
  .bg_blue,
  .bg_red,
  .bg_no {
    border-radius: 28rpx;
    font-weight: bold;
    font-size: 24rpx;
    width: 120rpx;
    height: 56rpx;
    line-height: 56rpx;
    text-align: center;
  }
  .bg_green {
    background: rgba(26, 173, 25, 0.2);
    color: #1aad19;
  }
  .bg_blue {
    background: rgba(35, 151, 235, 0.2);
    color: #2397eb;
  }
  .bg_red {
    background: rgba(227, 29, 26, 0.2);
    color: #e31d1a;
  }
  .bg_no {
    background: rgba(var(--theme-color-rgb), 0.12);
    color: $theme-color;
  }
  .jc {
    justify-content: space-between;
  }

  .hide {
    display: none !important;
  }

  .disabled {
    opacity: 0.3 !important;
  }

  .carmage-list {
    padding: 24rpx;
  }
  .carmage-item {
    transition: height 2s linear;
    border-radius: 16rpx;
    border: 1rpx #eee solid;
    overflow: hidden;
    background-color: #fff;
    box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.06);
    &:first-child {
      margin-top: 0 !important;
    }
    & + .carmage-item {
      margin-top: 24rpx;
    }
    .arrow-b-wrap {
      width: 30rpx;
      height: 30rpx;
      position: absolute;
      right: 28rpx;
      color: #dddddd;
    }
    .bt-radius {
      border-bottom-left-radius: 16rpx;
      border-bottom-right-radius: 16rpx;
    }
    .tit {
      position: relative;
      display: flex;
      align-items: center;
      padding: 42rpx 24rpx;
      background-color: #fff;
      .num {
        color: #000;
        font-size: 44rpx;
        font-weight: bold;
      }
      .splite {
        display: inline-block;
        // color: #cecece;
        // transform: scale(0.8);
        // margin: 0 10rpx;
        color: #292825;
      }
      .untiedbtn {
        border: 1px #ddd solid;
        border-radius: 28rpx;
        width: 80rpx;
        height: 40rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 20rpx;
        color: #999;
        margin-left: 10rpx;
      }
    }
    .arrow-b {
      display: block;
      transform: translate(0, -50%);
      width: 20rpx;
      height: 20rpx;
      border: 0;
      border-top: 4rpx #ddd solid;
      border-right: 4rpx #ddd solid;
      transform: rotate(135deg);
    }
    .con {
      position: relative;
      z-index: 45;
      border-bottom-left-radius: 16rpx;
      border-bottom-right-radius: 16rpx;
      padding: 0 24rpx 60rpx;
      background-color: #fff;
      .spay {
        .bar {
          display: flex;
          justify-content: space-between;
          align-items: center;
          &:not(:nth-child(1)) {
            margin-top: 48rpx;
          }
          .uiconfont {
            margin-left: 4rpx;
            vertical-align: top;
            &:before {
              color: #45bb44;
              font-size: 22rpx;
            }
          }
          .btext {
            font-size: 32rpx;
            .name {
              display: inline-block;
              margin-bottom: 8rpx;
            }
          }
          .tagtype {
            display: inline-block;
            background-color: #fe6161;
            border-radius: 16rpx 0 16rpx 0;
            font-size: 20rpx;
            color: #fff;
            padding: 6rpx 5rpx;
            vertical-align: top;
            margin-left: 8rpx;
          }
        }
        .spay-open-btn {
          position: relative;
          .launch-weapp-wrap {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            opacity: 0;
            overflow: hidden;
          }
        }
        // .nocur .btext {
        //   opacity: 0.3;
        //   filter: grayscale(100%);
        // }
        .tipbox {
          color: #f76a49;
          border: 1rpx #edbeb7 solid;
          font-size: 20rpx;
          padding: 4rpx 6rpx;
          border-radius: 8rpx;
          max-width: 260rpx;
          position: relative;
          left: 40rpx;
          margin-top: 14rpx;
          &:before {
            content: '';
            position: absolute;
            top: -6rpx;
            left: 16rpx;
            width: 10rpx;
            height: 10rpx;
            border: #edbeb7 solid;
            border-width: 1rpx 1rpx 0 0;
            transform: rotate(-45deg);
            background-color: #fff;
          }
        }
      }
      .parkstyle {
        border-top: 1rpx #eee solid;
        display: flex;
        justify-content: space-between;
        padding: 40rpx 0 48rpx;
        .name {
          color: #292825;
          font-size: 32rpx;
          font-weight: bold;
        }
        .equaitybox {
          display: flex;
          align-items: center;

          .equaity-icon {
            background: url(https://i1.mallcoo.cn/sp_mall/61u7m253-54fc-4558-ba7a-7106d733e6a7.png) no-repeat center center / 100% auto;
            width: 18rpx;
            height: 18rpx;
            margin-right: 8rpx;

            &.icon1 {
              background: url(https://i1.mallcoo.cn/sp_mall/61u7m253-54fc-4558-ba7a-7106d733e6a7.png) no-repeat center center / 100% auto;
            }

            &.icon2 {
              background: url(https://i1.mallcoo.cn/sp_mall/60ucmf98-0407-4497-9bac-2290beab0c61.png) no-repeat center center / 100% auto;
            }
          }

          .item {
            font-size: 20rpx;
            color: $level2-font-color;
            margin-left: 32rpx;
          }
          .eicon1 {
            background-position: -38px -17px;
          }
          .eicon2 {
            background-position: -38px 0;
          }
        }
      }
      .cancelbtn {
        border: 1rpx #ddd solid;
        border-radius: 28rpx;
        font-size: 20rpx;
        color: $level2-font-color;
        width: 120rpx;
        line-height: 56rpx;
        text-align: center;
      }
    }
  }
  .tipword {
    font-size: 24rpx;
    color: $level2-font-color;
    text-align: center;
  }
  .carfee {
    // position: fixed;
    // left: 24rpx;
    // right: 24rpx;
    // bottom: calc(122rpx + var(--safe-bottom));
    // z-index: 2;
    // display: flex;
    // align-items: center;
    // justify-content: space-between;
    // padding: 40rpx 24rpx;
    // background-color: #fff;
    // border: 1rpx #f4f4f4 solid;
    // border-radius: 16rpx;
    z-index: 99;
    position: fixed;
    bottom: calc(80rpx + var(--safe-bottom));
    left: 0;
    width: 100%;
    height: 128rpx;
    background-color: #ebeae9;
    border-radius: 64rpx 64rpx 0 0;
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    padding: 0 40rpx;

    .carfee-content {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 100%;
      height: 80rpx;
    }
    .arrow-r {
      border-color: #c4c3c1;
      width: 16rpx;
      height: 16rpx;
      border-width: 4rpx 4rpx 0 0;
      margin-right: 12rpx;
    }
  }
  .load_s_btn {
    display: flex;
    align-items: center;
    height: 56rpx;
    font-size: 22rpx;
    color: #666;
  }
  .addcarbox {
    margin-top: 40rpx;
    padding-bottom: 20rpx;
    font-size: 20rpx;
    color: $level2-font-color;
    text-align: center;
    .addbar {
      margin-bottom: 10rpx;
      font-size: 28rpx;
      color: #5970a0;
      .plusicon {
        display: inline-block;
        font-size: 40rpx;
        font-weight: bold;
        vertical-align: bottom;
        line-height: 1;
      }
      .plusicon_n {
        width: 0;
        height: 0;
        position: relative;
        &:before,
        &:after {
          content: '';
          position: absolute;
          background: #5970a0;
          top: 50%;
          left: 50%;
          transform: translate(-50%, -50%);
        }
        &:before {
          width: 20rpx;
          height: 2px;
        }
        &:after {
          width: 2px;
          height: 20rpx;
        }
      }
      .tit {
        margin-left: 24rpx;
      }
    }
  }
  .equitybox {
    display: flex;
    justify-content: center;
    margin-bottom: 60rpx;
    color: $level2-font-color;
    .item {
      font-size: 24rpx;
      color: #999;

      &:nth-child(1) {
        margin-right: 48rpx;
      }

      .newiconfont {
        color: #a2927a;
        font-size: 24rpx;
        margin-right: 8rpx;
      }
    }
  }

  .nobindcar {
    .hd {
      overflow: hidden;
      text-align: center;
      color: #999;
      font-size: 24rpx;
      .pic {
        display: block;
        width: 120rpx;
        height: 108rpx;
        margin: 230rpx auto 32rpx;
      }
    }
    .con {
      position: relative;
      margin-top: 40rpx;
      // padding: 0 32rpx;
      text-align: center;
      .f_color999 {
        font-size: 24rpx;
        position: absolute;
        left: 0;
        top: 58rpx;
        width: 100%;
      }

      .equitybox {
        position: absolute;
        width: 100%;
        left: 0;
        bottom: 48rpx;
      }
      // .s_btn_lg {
      //   margin: 24rpx auto 44rpx;
      //   font-weight: bold;
      //   .plusicon {
      //     display: inline-block;
      //     vertical-align: top;
      //     margin-right: 16rpx;
      //     font-size: 60rpx;
      //     line-height: 1.5;
      //   }
      // }
    }
  }
  .discount_wrap {
    background-color: #f9f9f9;
    .ptit {
      font-size: 32rpx;
      color: $level1-font-color;
      text-align: center;
      padding: 32rpx 0;
      border-bottom: 1rpx #f4f4f4 solid;
    }
    .discount_box {
      display: flex;
      flex-wrap: wrap;
      flex-direction: row;
      padding: 32rpx 32rpx 0;
      .discount_item {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 330rpx;
        height: 120rpx;
        padding: 44rpx 32rpx;
        margin-bottom: 24rpx;
        border-radius: 16rpx;
        background-color: #fff;
        &:nth-child(2n + 1) {
          margin-right: 24rpx;
        }
        text {
          font-size: 32rpx;
          color: #444444;
        }
      }
    }
    .discount_memo {
      font-size: 24rpx;
      color: #999999;
      line-height: 32rpx;
      padding: 0 32rpx;
    }
    .s_btn_lg {
      width: 686rpx;
      margin: 48rpx auto 16rpx;
    }
  }
  .popcount {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 2;
    padding-bottom: var(--safe-bottom);
    max-height: 900rpx;
    animation-duration: 0.25s;
    transition: bottom 0.5s ease;
    border-radius: 24rpx 24rpx 0 0;
  }

  .pop_wrap {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    width: 100%;
    height: 100%;
    z-index: 900;
    animation-duration: 0.25s;
    background-color: rgba(#000, 0.6);
  }
  .modal-slot-text {
    padding: 64rpx $padlr_normal;
  }
  .rd_tip_t {
    font-size: 32rpx;
    color: #666;
    line-height: 1.5;
  }

  .bind-button {
    background: url(https://i1.mallcoo.cn/sp_mall/6bueb658-ac34-43ca-88dd-491befb073d0.png) no-repeat center center / 100% auto;
    width: 750rpx;
    height: 366rpx;
    font-size: 36rpx;
    font-weight: 700;
    color: #fff;
    display: flex;
    align-items: center;
    justify-content: center;

    .plus-icon {
      background: url(data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiPz4KPHN2ZyB3aWR0aD0iMzBweCIgaGVpZ2h0PSIzMHB4IiB2aWV3Qm94PSIwIDAgMzAgMzAiIHZlcnNpb249IjEuMSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayI+CiAgICA8dGl0bGU+U2hhcGU8L3RpdGxlPgogICAgPGcgaWQ9Iui9puWcuiIgc3Ryb2tlPSJub25lIiBzdHJva2Utd2lkdGg9IjEiIGZpbGw9Im5vbmUiIGZpbGwtcnVsZT0iZXZlbm9kZCI+CiAgICAgICAgPGcgaWQ9Iui9pui+hueuoeeQhiIgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoLTE2Ni4wMDAwMDAsIC03MzUuMDAwMDAwKSIgZmlsbD0iI0ZGRkZGRiIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9IiNGRkZGRkYiIHN0cm9rZS13aWR0aD0iMS4yIj4KICAgICAgICAgICAgPHBhdGggZD0iTTE4Mi44MjY0NjksNzUxLjgyNTU5NyBMMTgyLjgyNjQ2OSw3NjIuMTc0NDAzIEMxODIuODI2NDY5LDc2My4xODI4OTEgMTgyLjAwODU1LDc2NCAxODEuMDAwMDMxLDc2NCBDMTc5Ljk5MTU0NCw3NjQgMTc5LjE3MzYyNSw3NjMuMTgyODkxIDE3OS4xNzM2MjUsNzYyLjE3NDQwMyBMMTc5LjE3MzYyNSw3NTEuODI1NTk3IEwxNjguODI2NDA2LDc1MS44MjU1OTcgQzE2Ny44MTcwNzgsNzUxLjgyNTU5NyAxNjcsNzUxLjAwODQ4OCAxNjcsNzUwIEMxNjcsNzQ4Ljk5MTg4NiAxNjcuODE3MTcyLDc0OC4xNzQ0MDMgMTY4LjgyNjQwNiw3NDguMTc0NDAzIEwxNzkuMTczNTYyLDc0OC4xNzQ0MDMgTDE3OS4xNzM1NjIsNzM3LjgyNTU5NyBDMTc5LjE3MzU2Miw3MzYuODE3NDgzIDE3OS45OTE0ODEsNzM2IDE4MC45OTk5NjksNzM2IEMxODIuMDA4NDg4LDczNiAxODIuODI2NDA2LDczNi44MTc1MTQgMTgyLjgyNjQwNiw3MzcuODI1NTk3IEwxODIuODI2NDA2LDc0OC4xNzQ0MzQgTDE5My4xNzM1NjIsNzQ4LjE3NDQzNCBDMTk0LjE4Mjg5MSw3NDguMTc0NDM0IDE5NSw3NDguOTkxODg2IDE5NSw3NDkuOTk5OTY5IEMxOTUsNzUxLjAwODQ1NiAxOTQuMTgyODkxLDc1MS44MjU1MDMgMTkzLjE3MzU2Miw3NTEuODI1NTAzIEwxODIuODI2NDY5LDc1MS44MjU1OTcgWiIgaWQ9IlNoYXBlIj48L3BhdGg+CiAgICAgICAgPC9nPgogICAgPC9nPgo8L3N2Zz4=)
        no-repeat center center / 100% auto;
      width: 30rpx;
      height: 30rpx;
      margin-right: 16rpx;
    }
  }

  // 默认展示
  .default-parking {
    padding: 0 32rpx;
    .addbar {
      padding-left: 32rpx;
      width: 100%;
      height: 144rpx;
      display: flex;
      align-items: center;
      border: 2rpx solid #dddddd;
      border-radius: 16rpx;
      justify-content: flex-start;
      .tit {
        font-size: 32rpx;
        color: #292825;
      }
    }
    .plusicon_n {
      &:after {
        background: #292825 !important;
        height: 28rpx !important;
      }
      &:before {
        background: #292825 !important;
        width: 28rpx !important;
      }
    }
    .carmage-list {
      padding: 0;
    }
    .carmage-item {
      margin: 24rpx 0;
      .tit {
        display: flex;
        justify-content: space-between;
        padding: 0 32rpx;
        width: 100%;
        height: 144rpx;
        background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center/100% auto;
      }
      .untiedbtn {
        width: 96rpx;
        height: 48rpx;
        border: 1px solid #444444;
        border-radius: 28rpx;
        font-size: 24rpx;
        color: #444444;
      }
    }
  }

  // 弹窗
  /deep/ .modal-container-class {
    .mc-modal-mask {
      background-color: rgba(var(--theme-color-rgb), 0.8);
    }
    .mc-modal-dialog {
      background: linear-gradient(180deg, #efece7 0%, #d2c4b0 100%);
    }
  }

  .confirm-open-modal {
    padding: 70rpx 32rpx 20rpx;
    .modal-title {
      font-family: PingFangSC-Semibold;
      font-size: 40rpx;
      color: #292825;
      line-height: 40rpx;
      font-weight: 600;
    }
    .image {
      width: 100%;
      height: 100%;
    }
    .icon {
      width: 15rpx;
      height: 20rpx;
      margin-right: 8rpx;
    }
    .tips {
      display: flex;
      align-items: center;
      margin: 16rpx 0 32rpx;
      font-family: PingFangSC-Regular;
      font-size: 22rpx;
      color: #666666;
      letter-spacing: 0;
      line-height: 22rpx;
      font-weight: 400;
    }
    .pay-step-image {
      width: 526rpx;
      height: 344rpx;
      margin: 0 auto 110rpx;
      position: relative;
    }
    .pay-step-tips {
      width: 100%;
      font-family: PingFangSC-Semibold;
      font-size: 24rpx;
      color: #d3714f;
      letter-spacing: 0;
      line-height: 56rpx;
      height: 56rpx;
      text-align: center;
      font-weight: 600;
      background: #f8efea;
      position: absolute;
      bottom: -44rpx;
      border-radius: 0 0 12rpx 12rpx;
      left: 0;
    }
  }
</style>
