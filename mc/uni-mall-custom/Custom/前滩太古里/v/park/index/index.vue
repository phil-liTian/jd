<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view v-if="isShowPage" class="park-body custom-qttgl" :style="keybordPaddingBottom">
      <!-- 切换车场 -->
      <view class="park-selector park-selector--fixedtop park_selector" :style="'top:' + (navigationBarHeight + 12) + 'px'">
        <view v-if="parkName" class="pickerView" @click.stop="handleShowPicker">
          <view class="pickerView-inner">
            <view class="selected-park">
              {{ parkName }}
            </view>
          </view>
        </view>
      </view>

      <view :class="'ps_inner' + (showKeyboardEnum == 1 ? ' ps_inner_e1' : '') + (showKeyboardEnum == 2 ? ' ps_inner_e2' : '') + (hasTabBar ? ' ps_inner_tb' : '')">
        <view class="park-top-banner" v-if="parkIndexLogo">
          <image class="img" :data-url="parkIndexLogo ? parkIndexLogoHref : ''" mode="widthFix" :src="parkIndexLogo"></image>
        </view>

        <view class="plate_title">
          <view class="nav-list">
            <text :class="'nav-item ' + (navIndex === 1 ? 'fontBold' : '')" :data-index="1" @click="navChange"> 手动缴费 </text>
            <text v-if="isSupportNoPwdPay" :class="'nav-item ' + (navIndex === 2 ? 'fontBold' : '')" :data-index="2" @click="navChange">无感停车 </text>
          </view>
        </view>

        <view v-if="navIndex === 1">
          <!-- 显示已入场车牌 -->
          <template v-if="showKeyboardEnum == 1">
            <!--            <view class="tips-content">-->
            <!--              <view class="tips">手动扫码入场的车辆不支持停车优惠减免，请至出口闸机处使用微信扫码缴费，谢谢配合</view>-->
            <!--            </view>-->

            <view class="plate_group" style="padding-bottom: 128rpx">
              <view class="plate_bind_list" v-if="bindList.length">
                <view v-for="(item, index) in bindList" :key="index" @click.stop="handleClickPlate(index)" :class="'bind_item ' + (item.IsShowCarSpace ? 'bind_item--space' : '')">
                  <view class="bind_left">
                    <view class="bind_plate df-ic">
                      <text>{{ item.plateNo | getPlateNoSplite(0) }}</text>
                      <text class="black_point df-ic">·</text>
                      <text>{{ item.plateNo | getPlateNoSplite(1) }}</text>
                    </view>
                  </view>
                  <view class="bind_right">
                    <view class="right_arrow"></view>
                  </view>
                </view>
              </view>

              <view class="row-btn-group">
                <view class="row-btn-item fee-remark-btn" :data-url="pageLinkConfig.feeDetail" @click="gotoPage"> 缴费说明 </view>
                <view class="row-btn-item" :data-url="pageLinkConfig.bindCardManage" @tap="gotoPage">我的车辆</view>
              </view>
            </view>

            <view class="other_car">
              <view class="other_car-inner">
                <text class="right_arrow" @click="switchKB">为其他车辆缴费</text>
              </view>
            </view>
          </template>

          <!-- 输入车牌号查询费用 -->
          <template v-if="showKeyboardEnum == 2">
            <view :class="isShowKeyboard ? 'showKBAnimate' : ''">
              <!--              <view class="tips-content">-->
              <!--                <view class="tips">手动扫码入场的车辆不支持停车优惠减免，请至出口闸机处使用微信扫码缴费，谢谢配合</view>-->
              <!--              </view>-->

              <view class="plate_group">
                <view class="plate_control">
                  <c-mc-platekeyboard ref="plateKB" :scrollTop="scrollTop" :plate="dfPlateNo" @show="handleParkKeyboardShow" @hide="handleParkKeyboardHide" @input="handleParkKeyboardInput"></c-mc-platekeyboard>
                </view>

                <view v-if="isLogin && (showWxBtn || plateList.length)" class="park_history">
                  <mc-wxplatebtn style="margin-top: 16rpx" v-if="showWxBtn" @select="handleChooseWxPlate"></mc-wxplatebtn>
                  <view v-if="showWxBtn && plateList.length" class="park_history_line"></view>
                  <template v-if="plateList.length">
                    <view v-for="(item, index) in plateList" :key="index" class="history_item df-ic" @click="handleClickHistoryPlate(item)">
                      <text>{{ item | getPlateNoSplite(0) }}</text>
                      <text class="black_point df-ic">·</text>
                      <text>{{ item | getPlateNoSplite(1) }}</text>
                    </view>
                    <view class="history_del" @click="handleDelHistoryPlate">
                      <text class="uiconfont uicon-trash"></text>
                    </view>
                  </template>
                </view>

                <view @click="handlePayFee" :class="'df-ic getfeebtn f-bold-600 ' + (isLoading ? 'btn_disabled ' : '') + (isDisabled ? 'btnDis' : 'btnHigh')">
                  <view class="dis-flex">
                    <view class="load-container df-ic">
                      <view class="loadbtn">
                        <view class="loader"></view>
                      </view>
                    </view>
                    <text class="loadtxt">{{ isLoading ? '正在查询中' : '查缴停车费' }}</text>
                  </view>
                </view>

                <view class="row-btn-group">
                  <view class="row-btn-item fee-remark-btn" :data-url="pageLinkConfig.feeDetail" @click="gotoPage"> 缴费说明 </view>
                  <view class="row-btn-item" :data-url="pageLinkConfig.bindCardManage" @tap="gotoPage">我的车辆</view>
                </view>
              </view>
            </view>
          </template>
        </view>

        <view v-else class="no-pwd-pay-container">
          <view class="plate_bind_list bind_list-no_pwd" v-if="bindListNoPwdPay.length">
            <view v-for="(item, index) in bindListNoPwdPay" :key="index" class="bind_item">
              <view class="bind_left">
                <view class="bind_plate df-ic f-bold">
                  <text>{{ item.plateNo | getPlateNoSplite(0) }}</text>
                  <text class="black_point df-ic">·</text>
                  <text>{{ item.plateNo | getPlateNoSplite(1) }}</text>
                </view>
                <view class="bind-pwd-tag"> 已开启无感停车</view>
              </view>
              <view class="close-pwd-btn" @click.stop="gotoUnauthTap(item)"> 关闭无感</view>
            </view>
          </view>
          <view class="icon-list" v-else>
            <view v-for="(item, index) in noPwdPayIconList" :key="index" class="icon-item">
              <view class="icon">
                <image class="image" :src="item.photo"></image>
              </view>
              <view class="desc">
                <text>{{ item.desc }}</text>
              </view>
            </view>
          </view>
          <view class="no-pay-button" :data-url="pageLinkConfig.bindCardManage + '&isSupportNoPwdPay=' + isSupportNoPwdPay" @tap="gotoPage"> 绑定并开启 </view>
          <view class="pay-button-discount-detail" :data-url="pageLinkConfig.noPwdPayDiscountInfo" @tap="gotoPage"> 查看无感支付减免明细 </view>
        </view>
      </view>

      <template v-if="showKeyboardEnum == 2">
        <view class="login_group" v-if="!isLogin">
          <view class="box">
            <text class="label-text">登录即享优惠</text>
            <view class="loginBtn f-bold-600 right_arrow" @click="gotoLogin">立即登录</view>
          </view>
        </view>
      </template>

      <!-- 底部背景图片 -->
      <view class="park-bottom-bg"></view>

      <!-- 底部菜单 -->
      <mc-park-tab-bar :parkId="pid" highBtnId="0" @load="getTabBarDomInfo"></mc-park-tab-bar>
    </view>

    <!-- 待支付弹框 -->
    <mc-modal ref="mcModal1">
      <view class="ml-list">
        <view class="ml-item">
          <text class="tit">订单车辆</text>
          <text class="val font-bold">{{ waitPayOrder.plateNo }}</text>
        </view>
        <view :class="'ml-item ' + (waitPayOrder.discount > 0 ? '' : 'hide')">
          <text class="tit">已优惠</text>
          <text class="val font-bold">{{ waitPayOrder.discount }}元</text>
        </view>
        <view class="ml-item">
          <text class="tit">待支付</text>
          <text class="val font-bold">{{ waitPayOrder.needPay }}元</text>
        </view>
      </view>
    </mc-modal>
    <view class="no-login-modal">
      <mc-confirm modalType="customCon" :isShow="showNoLoginModal && isShowLoginModalConfig" :isShowTitle="false" :hasBtn="false">
        <view class="modal-content">
          <view class="loginBtn f-bold-600" data-tap="gotoLogin" @click="tapProxy" data-eventarg="391e4a">立即登录 </view>
          <view class="modal-cancel-btn" data-tap="hideNoLoginModalHandler" @click="tapProxy" data-eventarg="18f496"> 再想想 </view>
        </view>
      </mc-confirm>
    </view>

    <!-- 拨打电话弹窗 -->
    <mc-phonemodal :isShow.sync="isShowPhone" @close="handleClosePhoneModal" :phone="parkTel"></mc-phonemodal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'
  import util from '../utils/index'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'
  import storage from '@/libs/utils/util/storage'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        isShowLoginModalConfig: false,
        showNoLoginModal: false,
        navigationBarHeight: 0,
        headTitle: '停车缴费首页',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        pid: -1,
        parkName: '',
        isDisabled: true,
        plateNo: '',
        remainCount: 0,
        plateList: [],
        showKeyboardEnum: 0, //0:都不显示，1:显示绑定车辆，2:显示输入车牌
        dfPlateNo: '',
        bindList: [],
        isSupportNoPwdPay: false,
        isLoading: false,
        bindCarList: [],
        isShowPhone: false,
        parkTel: '',
        isShowKeyboard: false,
        parkIndexLogo: '',
        parkIndexLogoHref: '',
        oMCOpendID: '',
        isShowParkLocation: false,
        scrollTop: 0,
        keybordPaddingBottom: '',
        hasTabBar: false,
        showWxBtn: false,
        parkType: 0,
        navIndex: 1,
        noPwdPayIconList: [
          {
            photo: 'https://i1.mallcoo.cn/sp_mall/7547w878-4dc2-4c6e-a7bf-c1eabe68a1a1.png',
            desc: '无感支付\n优惠更多',
          },
          {
            photo: 'https://i1.mallcoo.cn/sp_mall/704ew3f2-4152-40af-963d-a74bca51e1c7.png',
            desc: '出场免缴费\n极速离场',
          },
        ],
        bindListNoPwdPay: [],
        waitPayOrder: {},
        isShowPage: false,
        weixinPointPathPass: '',
        weixinPath: '',
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      this.loginModalConfig()
      const { pid, MCOpendID, parkType } = this.$Route.query
      this.pid = pid ? parseInt(pid) || 0 : 0
      this.oMCOpendID = MCOpendID || ''
      this.parkType = parkType || 0
      if (this.platform === 'mp-weixin') {
        this.showWxBtn = true
      }
      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }
      this.updateUid()
    },

    onPullDownRefresh() {
      this.loadHandler(true)
    },

    onShow() {
      this.isLoading = false
      this.isShowKeyboard = false
      this.$store.dispatch('user/addUuidInfo', { busiType: 1, query: { parkType: this.parkType } })
      this.loadHandler()
    },
    onPageScroll(e) {
      this.scrollTop = e.scrollTop
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '停车缴费首页',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          feeDetail: `/v/park/home/feeDetails?pid=${this.pid}`,
          bindCardManage: `/v/park/bindCar/bindCarManage?pid=${this.pid}`,
          addBindCar: `/v/park/bindCar/addBindCar?isSupportNoPwdPay=${this.isSupportNoPwdPay}`,
          noPwdPayDiscountInfo: '/c-v/park/noPwdPayDiscountInfo/index',
        }
      },
      ...mapGetters(['mid', 'uid', 'uuid', 'miniOpenId', 'wxOpenId', 'platform', 'lightUid', 'isvAppId']),
    },
    methods: {
      loginModalConfig () {
        this.$axios({
          url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
          data: {
            mallID: this.mid,
            ConfigKey: 'QTTGL_PARK_LOGIN_MODAL',
          },
        }).then(res => {
          if(res.d) {
            this.isShowLoginModalConfig = +res.d.ConfigValue
          }
        })
      },
      updateUid() {
        try {
          if (storage.getCookie('isUpdateUid')) {
            return
          }
          this.$axios({
            url: 'api/taikooli/ParkOrder/ChangeUUID',
            data: {
              mallID: this.mid,
              UUID: this.lightUid,
              parkType: this.parkType,
              OldUUID: this.uuid,
            },
          }).then((res) => {
            if (res.m === 1) {
              storage.setCookie('isUpdateUid', 1)
            }
          })
        } catch (e) {
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
        }
      },
      async getWaitPayOrder() {
        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/ParkOrderWaitPay',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })
        if (res.m === 1 && res.d) {
          this.waitPayOrder = res.d
          this.$showModal({
            name: 'mcModal1',
            title: '您有一笔待支付缴费订单',
            confirmText: '查看订单',
            cancelText: '取消订单',
            cancelAutoClose: false,
            success: (res) => {
              if (res.confirm) {
                this.$hideModal({ name: 'mcModal1' })
                this.$common.goRoutePage({
                  url: '/v/park/parkFee/feeSnapShot',
                  query: {
                    parkType: this.parkType,
                    orderid: this.waitPayOrder.orderID,
                    pid: this.pid,
                  },
                  routeType: 'replace',
                })
              } else if (res.cancel) {
                this.cancelOrder()
              }
            },
          })
        }
      },
      async cancelOrder() {
        try {
          const res = await this.$axios({
            url: 'api/taikooli/ParkOrder/CancelOrder',
            data: {
              mallID: this.mid,
              uuid: this.lightUid,
              orderID: this.waitPayOrder.orderID,
              parkType: this.parkType,
              isWXApp: false,
              source: this.platform === 'mp-weixin' ? 0 : 1,
            },
          })
          if (res.m === 1) {
            this.$common.showToast('订单取消成功，请重新下单')
            this.$hideModal({ name: 'mcModal1' })
          } else {
            this.$common.showToast(res.e)
            this.$hideModal({ name: 'mcModal1' })
          }
        } catch (e) {
          this.$hideModal({ name: 'mcModal1' })
        }
      },
      handleChooseWxPlate(e) {
        this.dfPlateNo = e.plateNumber
      },
      getTabBarDomInfo(e) {
        if (e.bottom > 0) {
          this.hasTabBar = true
        } else {
          this.hasTabBar = false
        }
      },
      handleParkKeyboardShow(e) {
        this.keybordPaddingBottom = `padding-bottom:${e.bottom}px;`
        this.$nextTick(() => {
          uni.pageScrollTo({
            duration: 0,
            scrollTop: e.scrollTop,
          })
        })
      },
      handleParkKeyboardHide(e) {
        this.keybordPaddingBottom = ''
      },
      handleParkKeyboardInput(e) {
        const { plateNo, disabled } = e
        this.plateNo = plateNo
        this.isDisabled = disabled
      },
      loadHandler(refresh = false) {
        uni.showLoading({
          title: '数据加载中',
        })
        if (!this.pid) {
          this.getParkId()
        } else {
          this.getParkData(refresh)
        }
        if (this.isLogin) {
          this.getWaitPayOrder()
          this.getPlateNoList()
          this.hideNoLoginModalHandler()
        } else {
          this.showNoLoginModalHandler()
          this.showKeyboardEnum = 2
        }
        this.getHistoryPlate()
      },
      showNoLoginModalHandler() {
        this.showNoLoginModal = true
        setTimeout(() => {
          this.tapProxy(
            {
              currentTarget: {
                dataset: {
                  eventarg: '423704',
                  tap: 'loop',
                },
              },
            },
            4000
          )
        })
      },
      loop() {},
      hideNoLoginModalHandler() {
        this.showNoLoginModal = false
      },
      async getParkId() {
        const res = await this.$axios({
          url: 'api/taikooli/Park/ParkInfoList',
          data: {
            mallID: this.mid,
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })
        if (res.m === 1 && res.d) {
          this.pid = res.d[0]?.parkID
          this.getParkData()
        }
      },
      async getParkData(refresh = false) {
        try {
          const res = await this.$axios({
            url: 'api/taikooli/Park/ParkInfo',
            data: {
              mallID: this.mid,
              parkID: this.pid,
              parkType: this.parkType,
              isWXApp: false,
              source: this.platform === 'mp-weixin' ? 0 : 1,
            },
          })

          if (refresh) {
            uni.stopPullDownRefresh()
          }

          if (res.m === 1 && res.d) {
            this.headTitle = res.d.parkName
            this.parkIndexLogo = res.d.logo !== '' ? this.$common.formatImgUrl(res.d.logo, 750, 240, 3, 80, '_raw') : 'https://i1.mallcoo.cn/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png'
            this.parkIndexLogoHref = res.d.logoUrl
            this.parkName = res.d.parkName
            this.isSupportNoPwdPay = res.d.isSupportNoPwdPay
            this.isShowPage = true

            this.$common.setNavigationBarTitle({
              title: this.headTitle,
            })
            this.shareData = Object.assign({}, this.shareData, {
              title: this.$common.toNullTrim(this.parkName),
            })
          }
        } catch (e) {
          console.error(e)
        }

        uni.hideLoading()
      },
      async getPlateNoList() {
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
          this.bindList = res.d || []
          this.bindListNoPwdPay = res.d.filter((item) => item.isSupportNoPwdPay && item.noPwdPayUseStatus)
          this.showKeyboardEnum = res.d.length > 0 ? 1 : 2
        } else {
          this.showKeyboardEnum = 2
        }
      },
      async getHistoryPlate() {
        const list = JSON.parse(storage.getCookie('history_plates') || '[]')
        this.plateList = list.slice(1)
        this.dfPlateNo = list.length > 0 ? list[0] : '沪'
      },
      saveHistoryPlates(plate) {
        const list = JSON.parse(storage.getCookie('history_plates') || '[]')
        const index = list.indexOf(plate)

        if (index > -1) {
          list.splice(index, 1)
        }

        if (list.length === 3) {
          list.shift()
        }

        list.unshift(plate)
        storage.setCookie('history_plates', JSON.stringify(list))
      },

      handlePayFee() {
        if (this.isDisabled || this.isLoading) return
        // 关闭键盘
        this.$refs.plateKB.handleFinish()
        this.saveHistoryPlates(this.plateNo)
        this.goPayFee(this.plateNo)
      },
      goPayFee(plateNo) {
        this.isLoading = true
        // 点击loading500ms后loading关闭
        setTimeout(() => {
          this.isLoading = false
        }, 500)
        this.$common.goRoutePage({
          url: `/v/park/parkFee/feeDetails?parkType=${this.parkType}&pid=${this.pid}&plate=${encodeURIComponent(plateNo)}&barcode=`,
        })
      },
      handleClickHistoryPlate(plateno) {
        this.dfPlateNo = plateno
      },
      handleDelHistoryPlate() {
        this.plateList = []
        storage.removeCookie('history_plates')
      },
      switchKB() {
        this.showKeyboardEnum = 2
        this.isShowKeyboard = true
      },
      handleClickPlate(index) {
        this.goPayFee(this.bindList[index]?.plateNo)
      },

      navChange(e) {
        const { index } = e.currentTarget.dataset
        this.navIndex = index
      },

      gotoUnauthTap(item) {
        const { noPwdPayType, plateNo } = item

        switch (noPwdPayType) {
          case 1:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixinPoint(item, '/pages/auth-creditpay/auth-creditpay', false)
            }
            break

          // case 1:
          //   if (this.platform === 'mp-alipay') {
          //     util.gotoAliPayMiniPark({
          //       plateNo,
          //       isvAppId: this.isvAppId,
          //       isvCreditUrl: this.shareUrl,
          //     })
          //   }
          //   break

          default:
        }
        util.gotoWxMiniPointPark({
          plateNo,
          path: '/pages/auth-creditpay/auth-creditpay',
          openId: this.miniOpenId || this.wxOpenId,
          wxPath: '',
        })
      },
      async gotoWeixinPoint(item, weixinPathDefault, needQueryState) {
        const res = await this.$axios({
          url: 'api/taikooli/BindCar/GetBindCarWeixinPoint',
          data: {
            plateNo: item.plateNo,
            isWXApp: false,
            needQueryState,
            plateBindID: item.id,
            openId: this.miniOpenId || this.wxOpenId,
            uuid: this.lightUid,
            mallID: this.mid,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const pathRes = res.d
          const length = pathRes.split('?').length
          const wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          this.weixinPointPathPass = length > 1 ? pathRes.split('?')[0] : weixinPathDefault
          this.weixinPath = wxPath
          this.openWeixinPointAuth(item)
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
    },
  }
</script>

<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/css/reset';

  .park-page {
    position: relative;
    min-height: 100vh;
  }

  .park-selector {
    position: relative;
    display: flex;
    justify-content: space-between;
    height: 48rpx;
    padding: 0 32rpx;

    &--fixedtop {
      position: fixed;
      top: 180rpx;
      left: 0;
      width: 100%;
      z-index: 2;
    }

    .pickerView {
      .pickerView-inner {
        display: flex;
        align-items: center;
        height: 48rpx;
        padding-left: 40rpx;
        padding-right: 20rpx;
        font-size: 22rpx;
        color: $level1-font-color;
        background: #fff
          url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABAAAAAUCAYAAACEYr13AAAAAXNSR0IArs4c6QAAAnpJREFUOBGNk8trE1EUxjOTiYggMQii0UVV6saVKxEktBuFoEhtTaHaIh2TgHEjWgtSfCBKpSC6cJEEmyaWgiVZCOLCP0BEQa0L7UrcuNBN8AHGJE38fW3vkKa+Lpw5537nO4977h3L17ZyuVxHrVZLAR9oNpsdaAf5gDyxbTsTj8ffYXvLMhZkK5PJXGZ/EXmLlJB5xEdgZ6PR6LEsaw+826FQaDQWiy3Ip+yLK5vNzmBEIQ9S5cEy3KpuwDkCMFkul3eSqJeEDVsMHCMAhxzHifwheDERvocY+wjsotsrAq1CobCpUqm8BzwNoSDwXyudTh+DP03RTp17DON4IpHYrZYUzCDXMsjr4P1ga9CqfD6ZTH4xyYl7Bf7Y5qNzl0ywCNVqNYuKgV1CX0C6kftI65rFf1Az2MWE54xHR8I+IaGrSWSKAkfZH2ZW2w0P/ZriO2yyrPf7/d+Mg+pbZQcCAS9pMBich9cE3mZ47L9jr1MHn+lgs3GEw2G9ga/1ev2kwbi2Iar9gPfGYOy3YH9yMJ5jRJApxBeNRn/Sagpyjmn3AC1QLYLolrwhEtcF9ozj2UWMvnw+v1EJtCBOo/YiT/G9QPaDZeTT4pY2oAZIUnQ43ywtjvEWJgCHRdDiyl6iJKsWc7oF+JEBl2y9aV7gAEA/LZ9dxW4D4JwDEn+Qzpaesuu6c2z0aMY5f6ItxtvKB+cmMrTcoc/7G8WC0MfwZiC4tLfi4VBZVfPMzG198rpGb+EoQhhmOPeUzDiw9RfqQaVag+Vf0YEJoNopurjLvhepkPAR+1G6umM4Rv82gZwkOUPQBMH6wa5x5nET9N+a1kf4667+LeAXQEIdyMdRZwQAAAAASUVORK5CYII=')
          no-repeat 17rpx center;
        background-size: 16rpx 20rpx;
        border-radius: 25rpx;
        box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.06);
      }
    }
  }

  .animated {
    animation-duration: 2s;
  }

  .park-top-banner {
    position: relative;

    &::after {
      content: '';
      position: absolute;
      right: 0;
      bottom: 0;
      background: url(https://i1.mallcoo.cn/sp_mall/62uad3cc-8cd9-41be-8cf0-73d3daf5d2ab.png) no-repeat center center / 100% auto;
      width: 116rpx;
      height: 116rpx;
    }

    .img {
      width: 100%;
      height: auto;
    }
  }

  .plate_title {
    // height: 40rpx;
    padding: 50rpx 32rpx 0;
    // margin-top: 64rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;

    text {
      font-size: 40rpx;
      color: #292825;
    }

    .nav-list {
      display: flex;

      .nav-item {
        color: #292825;
        opacity: 0.5;
        position: relative;
        padding-bottom: 20rpx;
      }

      .nav-item:first-child {
        margin-right: 64rpx;
      }

      .fontBold {
        font-weight: bold;
        opacity: 1;

        &:after {
          position: absolute;
          width: 64rpx;
          height: 4rpx;
          content: '';
          bottom: 0;
          left: 0;
          right: 0;
          margin: auto;
          display: inline-block;
          background: #68c1b8;
          border-radius: 2rpx;
        }
      }
    }
  }

  .plate_group {
    padding: 0 32rpx;
    // margin-top: 52rpx;
    margin-top: 48rpx;

    .getfeebtn {
      // height: 96rpx;
      // border-radius: 48rpx;
      // margin-top: 50rpx;
      // font-size: 36rpx;
      // width: 100%;
      height: 80rpx;
      border-radius: 40rpx;
      font-size: 32rpx;
      margin: 88rpx auto 0;
    }
  }

  .login_group {
    position: fixed;
    left: 0;
    bottom: calc(24rpx + var(--safe-bottom));
    width: 100%;
    padding: 0 48rpx;
    height: 184rpx;
    box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
    border-radius: 64rpx 64rpx 0 0;
    background: #a2927a;
    z-index: 2;

    .box {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 80rpx;
    }

    .label-text {
      font-size: 28rpx;
      color: #fff;
    }

    .loginBtn {
      background-color: rgba(255, 255, 255, 0.9);
      font-size: 24rpx;
      color: #a2927a;
      width: 176rpx;
      height: 56rpx;
      padding: 0;
      display: flex;
      justify-content: center;
      align-items: center;
      border-radius: 32rpx;

      .right_arrow::after {
        border-color: rgba(162, 146, 122, 0.6);
        margin-left: 2rpx;
      }
    }
  }

  .park_history {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    // padding-top: 24rpx;
    padding-top: 32rpx;

    .park_history_line {
      width: 2rpx;
      height: 36rpx;
      background: #ddd;
      margin: 0 14rpx;
      margin-top: 16rpx;
    }

    .history_item {
      margin-top: 16rpx;
      margin-right: 16rpx;
      // border: 1rpx solid #ddd;
      border-radius: 40rpx;
      padding: 0 16rpx;
      height: 56rpx;
      font-size: 24rpx;
      color: $level1-font-color;
      letter-spacing: 0.66rpx;
      background-color: #f1efee;
      color: #292825;
      // border: none;
      .black_point {
        width: 14rpx;
        text-align: center;
        // color: #ddd;
        color: #292825;
      }
    }

    .history_del {
      width: 48rpx;
      height: 48rpx;
      margin-left: 10rpx;
      margin-top: 16rpx;
      // border: 1px solid #ddd;
      border-radius: 50%;
      background-color: #f1efee;
      @include flexform();

      .uiconfont {
        font-size: 24rpx;
        color: #ddd;
      }
    }
  }

  .plate_bind_list {
    margin-top: 52rpx;
    // padding: 0 32rpx;
    .right_arrow::after {
      width: 16rpx !important;
      height: 16rpx !important;
    }

    .bind_item {
      height: 144rpx;
      background: #fff;
      box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
      border-radius: 16rpx;
      padding: 0 32rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;

      & + .bind_item {
        margin-top: 24rpx;
      }

      &--space {
        height: 176rpx;
      }

      .bind_plate {
        color: $level1-font-color;
        font-size: 44rpx;
        line-height: 44rpx;
        letter-spacing: 1.2rpx;
        font-weight: bold;

        .black_point {
          color: #ddd;
          width: 24rpx;
        }
      }

      .bind_right {
        display: flex;

        .bind_price_wrap {
          margin-right: 20rpx;
          align-items: flex-end;
          color: $level2-font-color;
        }

        .bind_price {
          font-size: 24rpx;

          .bind_price_text {
            font-size: 44rpx;
            color: $theme-color;
            margin-right: 4rpx;
          }
        }

        .bind_time {
          font-size: 20rpx;
        }
      }
    }
  }

  .bind_plate_place {
    font-size: 24rpx;
    color: $level2-font-color;
    margin-top: 24rpx;
  }

  .bind_plate_num {
    position: relative;
    padding: 4rpx 16rpx;
    font-size: 24rpx;
    color: $theme-color;
    border-radius: 20rpx;
    background-color: #f8f8f8;

    &::before {
      content: '\e610';
      font-family: 'uiconfont';
      font-size: 16rpx;
      color: currentColor;
      margin-right: 4rpx;
    }
  }

  .other_car {
    margin-top: 24rpx;
    padding: 20rpx 0;
    font-size: 28rpx;
    color: #5970a0;
    text-align: center;

    .other_car-inner {
      display: inline-block;
      vertical-align: top;
    }

    .right_arrow::after {
      border-color: #5970a0;
    }
  }

  .park_memo {
    position: absolute;
    left: 50%;
    bottom: 0;
    width: 100%;
    transform: translateX(-50%);
    padding: 0 32rpx 32rpx;
    line-height: 24rpx;
    font-size: 24rpx;
    color: #aeaeae;
    text-align: center;
    padding-bottom: calc(184rpx + var(--safe-bottom) + 44rpx);
  }

  .showKBAnimate {
    animation: fadeIn 500ms ease;
  }

  .modal-slot-text {
    padding: 64rpx $padlr_normal;
  }

  .rd_tip_t {
    color: #666;
    padding: 0 16rpx;
    text-align: center;
  }

  .rd_tip {
    color: $level2-font-color;
    margin-top: 30rpx;
  }

  // .ps_inner {
  //   overflow: auto;
  //   padding-bottom: 40rpx;
  // }

  .ps_inner {
    padding-bottom: 40rpx;

    &.ps_inner_e1 {
      padding-bottom: 162rpx;

      &.ps_inner_tb {
        padding-bottom: calc(260rpx + var(--safe-bottom));

        .park_memo {
          bottom: calc(98rpx + var(--safe-bottom));
        }
      }
    }

    &.ps_inner_e2 {
      padding-bottom: calc(212rpx);

      &.ps_inner_tb {
        padding-bottom: calc(310rpx + var(--safe-bottom));

        .login_group {
          bottom: calc(130rpx + var(--safe-bottom));
        }
      }
    }
  }

  .support-way-label {
    margin-right: 8rpx;
  }

  // 新增覆盖样式
  .plate_bind_list {
    margin-top: 28rpx;

    .bind_item {
      background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center / 100% 100%;

      .black_point {
        color: #444;
      }

      .bind_right {
        .arrow {
          display: flex;

          &::after {
            content: '';
            border-top: solid 4rpx #444;
            border-right: solid 4rpx #444;
            border-left: none;
            border-bottom: none;
            transform: rotate(45deg);
            width: 16rpx;
            height: 16rpx;
            border-color: #444;
          }
        }
      }
    }
  }

  .bind_list-no_pwd {
    padding-bottom: 0;
    padding-left: 32rpx;
    padding-right: 32rpx;

    .bind_item {
      height: 164rpx;
    }

    .bind-pwd-tag {
      &:before {
        content: '';
        display: inline-block;
        width: 16rpx;
        height: 14rpx;
        background: url('https://i1.mallcoo.cn/sp_mall/7c54g2bb-4696-4ead-9dc1-58823e94b863.png') no-repeat center center / 100% 100%;
        margin-right: 8rpx;
      }

      margin-top: 8rpx;
      padding-left: 14rpx;
      display: flex;
      align-items: center;
      width: 192rpx;
      height: 32rpx;
      opacity: 0.84;
      background: #ffffff;
      border-radius: 9rpx;
      font-family: PingFangSC-Regular;
      font-size: 20rpx;
      color: #af947a;
      letter-spacing: 0;
      line-height: 20rpx;
      font-weight: 400;
    }
  }

  .close-pwd-btn {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 144rpx;
    height: 48rpx;
    border: 1px solid #444444;
    border-radius: 28rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    text-align: center;
    line-height: 24rpx;
    font-weight: 400;
  }

  .other_car {
    padding: 20rpx 0;
  }

  .custom-qttgl .plate_group {
    margin-top: 28rpx;
  }

  .no-pwd-pay-container {
    margin: 40rpx auto 0;

    .icon-list {
      margin: auto;
      width: 686rpx;
      height: 284rpx;
      background: url('https://i1.mallcoo.cn/sp_mall/7442wdac-101b-4125-b26b-7e90ad792835.png') no-repeat 100% 100%;
      border-radius: 10rpx;
      box-shadow: 0 0 36rpx 0 rgba(0, 0, 0, 0.06);
      padding: 101rpx 32rpx 96rpx;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .icon-item {
      width: 160rpx;
      display: flex;
      align-items: center;
      flex-direction: column;

      &:first-child {
        margin-right: 80rpx;
      }
    }

    .icon {
      width: 52rpx;
      height: 52rpx;
      margin: 0 auto 26rpx;
    }

    .desc {
      font-family: PingFangSC-Regular;
      font-size: 28rpx;
      color: #292825;
      text-align: center;
      line-height: 40rpx;
      font-weight: 400;
    }

    .image {
      width: 100%;
      height: 100%;
    }

    .no-pay-button {
      margin: 40rpx auto 0;
      width: 686rpx;

      height: 88rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      background: $theme-color;
      border-radius: 44rpx;
      font-family: PingFangSC-Semibold;
      font-size: 32rpx;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
      font-weight: 600;
    }
  }

  .row-btn-group {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 40rpx;

    .row-btn-item:last-child {
      width: 330rpx;
      height: 80rpx;
      background: #f9f9f9;
      border: 2rpx solid rgba(5, 5, 5, 0.1);
      border-radius: 40px;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .pay-button-discount-detail {
    width: 408rpx;
    height: 88rpx;
    background: #f9f9f9;
    border: 2rpx solid rgba(5, 5, 5, 0.1);
    border-radius: 44rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 40rpx auto 100rpx;
  }

  .ml-list {
    text-align: center;
    padding-bottom: 68rpx;

    .ml-item {
      display: flex;
      font-size: 32rpx;

      &:not(:last-child) {
        margin-bottom: 32rpx;
      }
    }

    .tit {
      color: #999;
      text-align: right;
      flex: 1;
      margin-left: -24rpx;
    }

    .val {
      padding-left: 32rpx;
      color: #a2927a;
      text-align: left;
      flex: 1;
      box-sizing: border-box;
      min-width: 0;
      word-break: break-all;
    }
  }

  .fee-remark-btn {
    border-radius: 40rpx;
    width: 330rpx;
    height: 80rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #252627;
    letter-spacing: 0;
    font-weight: 400;
    background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center/100% 100%;
  }

  .tips-content {
    margin-top: 40rpx;
    padding: 0 32rpx 0;

    .tips {
      padding: 12rpx 16rpx;
      background: rgba(247, 106, 73, 0.11);
      border-radius: 10rpx;
      font-family: PingFangSC-Regular;
      font-size: 22rpx;
      color: #f76a49;
      line-height: 26rpx;
      font-weight: 400;
      position: relative;

      &:after {
        left: 24rpx;
        bottom: -24rpx;
        position: absolute;
        content: '';
        width: 0;
        height: 0;
        border-width: 12rpx;
        border-style: solid dashed dashed dashed;
        border-color: rgba(247, 106, 73, 0.11) transparent transparent transparent;
        line-height: 0;
        font-size: 0;
      }
    }
  }

  // .btnHigh {
  //   background: $theme-color;
  //   box-shadow: none;
  // }

  .btnDis {
    background-color: #ece9e4;
  }

  // .loadbtn {
  //   .loader {
  //     &::before,
  //     &::after {
  //       background: #ece9e4 !important;
  //     }
  //   }
  // }
  .modal-content {
    width: 549rpx;
    height: 517rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/74a7i680-dec5-4c24-977c-2c6fd46c32fd.png) no-repeat 0 0/100%;
    padding-top: 320rpx;
    display: flex;
    align-items: center;
    flex-direction: column;
    padding-right: 22rpx;

    .loginBtn {
      background-color: $theme-color;
      font-size: 24rpx;
      color: #fff;
      width: 420rpx;
      height: 72rpx;
      display: flex;
      justify-content: center;
      align-items: center;
      border-radius: 36rpx;
    }

    .modal-cancel-btn {
      color: $theme-color;
      margin-top: 32rpx;
      text-align: center;
      font-size: 24rpx;
    }
  }

  .no-login-modal {
    /deep/ .modal-dialog {
      padding-left: 22rpx;
      margin-top: -100rpx;
      background: unset;
      width: unset;
      padding-top: 0;
      padding-bottom: 0;
    }
  }
</style>
