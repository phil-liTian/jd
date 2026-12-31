<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body" :style="keybordPaddingBottom">
      <!-- 切换车场 -->
      <view class="park-selector park-selector--fixedtop" :style="'top:' + (navigationBarHeight + 12) + 'px'">
        <view v-if="parklist[parkIndex]" class="pickerView" @click.stop="handleShowPicker">
          <view class="pickerView-inner">
            <view class="selected-park">
              {{ parklist[parkIndex].ParkName }}
              <text v-if="!isHideVacancy">(剩余车位{{ remainCount }}个)</text>
            </view>
            <view v-if="parklist.length > 1" class="bottom_arrow"></view>
          </view>
        </view>
        <view v-if="parklist.length" class="feedetail-nav" :data-url="pageLinkConfig.feeDetail" @click="gotoPage">缴费说明</view>
      </view>

      <!-- 气泡广告 -->
      <!-- <mc-bubble :custom-style="{ top: navigationBarHeight + 44 + 'px', right: '32rpx' }" :parkId="pid"></mc-bubble> -->

      <view :class="'ps_inner' + (showKeyboardEnum == 1 ? ' ps_inner_e1' : '') + (showKeyboardEnum == 2 ? ' ps_inner_e2' : '') + (hasTabBar ? ' ps_inner_tb' : '')">
        <view :class="'park-top-banner' + (!hasLogoLoad ? ' normal-banner skeleton' : '')">
          <image v-if="parkIndexLogo" class="img" :data-url="parkIndexLogo ? parkIndexLogoHref : ''" @click="gotoPage" mode="widthFix" :src="parkIndexLogo" @load="handleLogoImageLoad"></image>
        </view>
        <view class="plate_wrapper">
          <template v-if="showKeyboardEnum == 1">
            <view class="plate_title">
              <text class="label-name f-bold-600">选择缴费车牌</text>
              <view v-if="isSupportNoPwdPay" :data-url="pageLinkConfig.bindCardManage" @click="gotoPage" class="right_arrow bindcar_nav">绑定车牌</view>
            </view>

            <!-- 显示已入场车牌 -->
            <view class="plate_bind_list" v-if="bindList.length">
              <view v-for="(item, index) in bindList" :key="index" @click.stop="handleClickPlate(item.PlateNo, item.CarInputType)" :class="'bind_item ' + (item.IsShowCarSpace ? 'bind_item--space' : '')">
                <view class="bind_left">
                  <view class="bind_plate df-ic" v-if="item.CarInputType === 1">
                    {{ item.PlateNo }}
                  </view>
                  <view class="bind_plate df-ic" v-else>
                    <text>{{ item.PlateNo | getPlateNoSplite(0) }}</text>
                    <text class="black_point df-ic">·</text>
                    <text>{{ item.PlateNo | getPlateNoSplite(1) }}</text>
                  </view>
                  <view v-if="item.IsShowCarSpace" @click.stop="gotoCarSpacePage" :data-plateNo="item.PlateNo" class="bind_plate_place df-is animated fadeIn">
                    <text>车位号：</text>
                    <text class="bind_plate_num">{{ item.CarSpace }}</text>
                  </view>
                </view>
                <view class="bind_right">
                  <view v-if="item.IsShowPrice" class="bind_price_wrap df-col animated fadeIn">
                    <view class="bind_price">
                      <text class="bind_price_text">{{ item.Price }}</text
                      >元</view
                    >
                    <text class="bind_time">{{ item.Minutes }}</text>
                  </view>
                  <view class="right_arrow"></view>
                </view>
              </view>
            </view>

            <view class="other_car">
              <view class="other_car-inner">
                <text class="right_arrow" @click="switchKB">为其他车辆缴费</text>
              </view>
            </view>

            <view class="park_memo" v-if="isSupportNoPwdPay && authChannels.length">
              <text class="support-way-label">停车场支持</text>
              <template v-for="(item, index) in authChannels">
                <text :key="index" class="paricon wxicon" v-if="item == 2"></text>
                <text :key="index" class="paricon wxicon" v-else-if="item == 7"></text>
                <text :key="index" class="paricon zfbicon" v-else-if="item == 1"></text>
                <text :key="index" class="paricon zsicon" v-else-if="item == 4"></text>
                <text :key="index" class="paricon yhkicon" v-else-if="item == 5"></text>
                <text :key="index" class="paricon jdicon" v-else-if="item == 6"></text>
              </template>
              <text>无感停车</text>
            </view>
          </template>
          <template v-if="showKeyboardEnum == 2">
            <view :class="isShowKeyboard ? 'showKBAnimate' : ''">
              <view class="plate_title">
                <text class="label-name f-bold-600">输入车牌</text>
                <view v-if="isSupportSpecailRegion" class="plate-switch-btn" @click="handleSwitchRegion">
                  <view class="uiconfont uicon-switch"></view>
                  <view class="plate-switch-text" v-if="isUseHM">内地 (大陆) 车牌</view>
                  <view class="plate-switch-text" v-else>港澳地区车牌</view>
                </view>
              </view>
              <view class="plate_group">
                <template v-if="isUseHM">
                  <view class="plate-input-control" :class="{ active: isActivePlate }">
                    <input
                      type="text"
                      v-model="plateNoHM"
                      :cursor-spacing="cursorSpacingHM"
                      @focus="handleFocusPlate"
                      @blur="handleBlurPlate"
                      @input="handlePlateInput"
                      class="plate-input-box"
                      placeholder="请输入港澳地区车牌"
                      placeholder-class="place-holder"
                    />
                  </view>
                  <view class="plate-submit-wrap" id="plateWrapHMID">
                    <view class="park_history" v-if="plateListHM.length">
                      <view v-for="(item, index) in plateListHM" :key="index" class="history_item df-ic" @click="handleClickHistoryPlate(item)">
                        <text>{{ item }}</text>
                      </view>
                      <view class="history_del" @click="handleDelHistoryPlate">
                        <text class="uiconfont uicon-trash"></text>
                      </view>
                    </view>
                    <view id="payBtnID" @click="handlePayFeeHM" :class="'df-ic getfeebtn f-bold-600 ' + (isLoading ? 'btn_disabled ' : '') + (isDisabledHM ? 'btnDis' : 'btnHigh')">
                      <view class="dis-flex">
                        <view class="load-container df-ic">
                          <view class="loadbtn">
                            <view class="loader"></view>
                          </view>
                        </view>
                        <text class="loadtxt">{{ isLoading ? '正在查询中' : '查缴停车费' }}</text>
                      </view>
                    </view>
                  </view>
                </template>
                <template v-else>
                  <view class="plate_control">
                    <mc-platekeyboard ref="plateKB" :scrollTop="scrollTop" :plate="dfPlateNo" @show="handleParkKeyboardShow" @hide="handleParkKeyboardHide" @input="handleParkKeyboardInput"></mc-platekeyboard>
                  </view>
                  <view class="plate-submit-wrap">
                    <view v-if="showWxBtn || plateList.length" class="park_history">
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
                    <view id="payBtnID" @click="handlePayFee" :class="'df-ic getfeebtn f-bold-600 ' + (isLoading ? 'btn_disabled ' : '') + (isDisabled ? 'btnDis' : 'btnHigh')">
                      <view class="dis-flex">
                        <view class="load-container df-ic">
                          <view class="loadbtn">
                            <view class="loader"></view>
                          </view>
                        </view>
                        <text class="loadtxt">{{ isLoading ? '正在查询中' : '查缴停车费' }}</text>
                      </view>
                    </view>
                  </view>
                </template>
              </view>
            </view>
            <view class="login_group" v-if="isLogin && isSupportNoPwdPay && !isPeaceMode">
              <text class="label-text">使用无感停车开车即走 同享优惠</text>
              <view class="loginBtn btnHigh f-bold-600 right_arrow df-ic" :data-url="pageLinkConfig.addBindCar" @click="gotoPage">立即体验</view>
            </view>
            <view class="login_group" v-if="!isLogin && !isPeaceMode">
              <text class="label-text">登录即享优惠</text>
              <view class="loginBtn btnHigh f-bold-600 right_arrow df-ic" @click="gotoLogin">立即登录</view>
            </view>
          </template>
        </view>
      </view>

      <!-- 底部菜单 -->
      <mc-park-tab-bar :parkId="pid" highBtnId="6" @load="parkMenuLoad"></mc-park-tab-bar>
    </view>

    <!-- 开通微信免密,引导绑车弹框 -->
    <mc-modal ref="mcModal1">
      <mc-park-wx :authList="authChannels"></mc-park-wx>
    </mc-modal>

    <!-- 接口熔断提示弹框 -->
    <mc-modal ref="mcModal2">
      <view class="modal-slot-text">
        <view class="rd_tip_t font16 df-ic">请至停车场现场缴费，或咨询商场服务台。</view>
        <view class="rd_tip df-ic">(停车场缴费接口异常)</view>
      </view>
    </mc-modal>

    <!-- 轮询查询车牌号弹窗 -->
    <mc-park-polling :isShow.sync="isShowPolling" :title="pollingTitle" :current="currentNum" :total="totalNum" @cancel="handleCancelPolling"></mc-park-polling>

    <!-- 拨打电话弹窗 -->
    <mc-phonemodal :isShow.sync="isShowPhone" @close="handleClosePhoneModal" :phone="parkTel"></mc-phonemodal>

    <!-- 切换车场弹窗 -->
    <mc-park-picker :isShow.sync="isShowPicker" :list="parklist" @confirm="handleConfirmPicker"></mc-park-picker>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  import mcParkPolling from '../components/mc-park-polling/mc-park-polling'
  import mcParkWx from '../components/mc-park-wx/mc-park-wx'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'
  import mcParkPicker from '../components/mc-park-picker/mc-park-picker'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '停车缴费首页',
        pid: -1,
        parkIndex: 0,
        parkIndex_polling: -1,
        parklist: [],
        isDisabled: true,
        plateNo: '',
        isHideVacancy: true,
        remainCount: 0,
        plateList: [],
        plateListHM: [],
        showKeyboardEnum: 0, //0:都不显示，1:显示绑定车辆，2:显示输入车牌
        dfPlateNo: '',
        bindList: [],
        authChannel: 0,
        authChannels: [],
        isSupportNoPwdPay: false,
        isShowCardBind: false,
        start_interval: null,
        curCount: 1,
        isShowPolling: false,
        pollingTitle: '',
        currentNum: 0,
        totalNum: 0,
        hasFee: false,
        isSeach: false,
        firstMessage: '',
        intervalTaskUrl: null,
        end_interval: null,
        delayParkIndex: -1,
        isLoading: false,
        bindCarList: [],
        isShowPhone: false,
        parkTel: '',
        isShowPicker: false,
        isShowKeyboard: false,
        carLocationUrl: '',
        parkIndexLogo: '',
        parkIndexLogoHref: '',
        oMCOpendID: '',
        isShowParkLocation: false,
        scrollTop: 0,
        keybordPaddingBottom: '',
        hasTabBar: false,
        showWxBtn: false,
        isSupportSpecailRegion: false,
        isUseHM: false,
        isActivePlate: false,
        isDisabledHM: true,
        hasLogoLoad: false,
        plateNoHM: '',
        carInputType: 0,
        cursorSpacingHM: 0,
        distanceBottom: 0,
        isPeaceMode: false,
        fromPlateNo: '',
        fromCarInputType: 0,
        isConfirmPicker: false,
      }
    },
    components: {
      mcParkWx,
      mcParkTabBar,
      mcParkPolling,
      mcParkPicker,
    },
    onLoad() {
      const { pid, MCOpendID, mode, plate, carInputType } = this.$Route.query
      this.pid = pid || this.pidD
      this.oMCOpendID = MCOpendID || ''
      this.isPeaceMode = mode === 'peace'
      if (this.platform === 'mp-weixin') {
        this.showWxBtn = true
      }
      const fromPlateNo = decodeURIComponent(plate || '')
      if (fromPlateNo) {
        this.fromPlateNo = +carInputType === 1 ? fromPlateNo : fromPlateNo.slice(0, 8)
      }
      if (carInputType) {
        this.fromCarInputType = +carInputType
      }
    },
    onShow() {
      this.isLoading = false
      this.isShowKeyboard = false
      this.getIndexList()
      this.$store.dispatch('user/addUuidInfo', { busiType: 1 })
    },
    onPageScroll(e) {
      this.scrollTop = e.scrollTop
    },
    onPullDownRefresh() {
      this.getSwitchPark(true)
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
        }
      },
      ...mapGetters(['mid', 'uid', 'miniOpenId', 'wxOpenId', 'platform']),
    },
    methods: {
      handleChooseWxPlate(e) {
        this.dfPlateNo = e.plateNumber
      },
      parkMenuLoad(e) {
        if (e.bottom > 0) {
          this.hasTabBar = true
        } else {
          this.hasTabBar = false
        }
        // 如果是通过选择切换车场切换的
        if (this.isConfirmPicker) {
          this.isConfirmPicker = false
          if (e.menus?.length) {
            /// 如果没有缴费功能，则直接切换到第一个配置页面
            if (!e.menus.map((item) => item.id).includes(6)) {
              this.$common.goRoutePage({
                url: e.menus[0].url,
                routeType: 'replace',
              })
            }
          }
        }
      },
      handleParkKeyboardShow(e) {
        this.delFocus(e.keyboardHeight)
      },
      handleParkKeyboardHide() {
        this.delBlur()
      },
      async delFocus(keyboardHeight) {
        const ele = await this.$common.queryElementInfoSync('#payBtnID')
        if (ele) {
          const distance = this.windowHeight - (ele.top + ele.height + 20)
          const bottom = keyboardHeight - distance
          this.distanceBottom = bottom
          if (bottom > 0) {
            this.keybordPaddingBottom = `padding-bottom: ${bottom}px;min-height: ${this.windowScrollHeight}px;box-sizing: content-box;`
          }
          const scrollTop = this.scrollTop + bottom
          this.$nextTick(() => {
            uni.pageScrollTo({
              duration: 300,
              scrollTop,
            })
          })
        }
      },
      delBlur() {
        uni.pageScrollTo({
          duration: 0,
          scrollTop: this.scrollTop + this.distanceBottom,
          complete: () => {
            this.keybordPaddingBottom = ''
            this.distanceBottom = 0
          },
        })
      },
      gotoCarSpacePage(e) {
        if (this.carLocationUrl === '') return
        const { plateno } = e.currentTarget.dataset
        const url = this.carLocationUrl.replace('{0}', plateno)
        this.$common.goRoutePage({ url })
      },
      async getIndexList() {
        const res = await this.$axios({
          url: 'api/park/Park/IndexList',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          const index = result.findIndex((item) => item.ID == this.pid)
          if (index !== -1) {
            this.setIndexListData(index, result[index])
          } else {
            const { ID } = result[0]
            this.pid = ID
            this.setIndexListData(0, result[0])
          }
          result.forEach((item) => {
            item.name = item.ParkName
          })
          this.parklist = result
          this.getSwitchPark()
          this.getInterfaceStatus()
        }
      },
      setIndexListData(index, item) {
        const { IsHideVacancy, RemainCount, MallName } = item
        this.parkIndex = index
        this.parkIndex_polling = index
        this.isHideVacancy = IsHideVacancy
        this.remainCount = RemainCount
        this.headTitle = this.$common.toNullTrim(MallName)
        this.$common.setNavigationBarTitle({
          title: this.headTitle,
        })
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, {
          title: this.$common.toNullTrim(MallName),
        })
      },
      async getInterfaceStatus() {
        const res = await this.$axios({
          url: 'api/park/Park/GetInterfaceStatus',
          data: {
            MallID: this.mid,
            parkid: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.isNormal) return
          this.isShowPhone = false
          this.parkTel = this.$common.toNullTrim(res.d.parkTel)
          this.showFusingModal()
        }
      },
      async getSwitchPark(refresh = false) {
        const res = await this.$axios({
          url: 'api/park/Park/SwitchPark',
          data: {
            MallID: this.mid,
            PID: this.pid,
            UID: this.isLogin ? this.uid : 0,
            OpenID: this.miniOpenId || this.wxOpenId,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        if (refresh) {
          uni.stopPullDownRefresh()
        }

        if (res.m === 1) {
          const result = res.d

          // 服务商授权
          if (result.IsSupportNoPwdPay && result.AuthChannels?.length && (result.AuthChannels.includes(2) || result.AuthChannels.includes(7))) {
            if (this.openMcOpenID && !this.canSetMcOpendID()) {
              this.$common.goRoutePage({
                url: this.mFWSUrl,
                routeType: 'replace',
                isH5: true,
              })
              return
            }
          }

          result.CarList = result.CarList || []

          const parkList = result.PlateNoList?.length ? result.PlateNoList.slice(1, 4) : []
          let dfPlateNo = (result.PlateNoList?.length && result.PlateNoList.slice(0, 1)[0]) || result.DefaultProvince || this.dProvice
          const bindList = !(result.IsSupportNoPwdPay && result.AuthChannels?.length)
            ? result.CarList
            : result.CarList.filter((item) => {
                return item.CarStatus === 1
              })

          let showKeyboardEnum = bindList?.length ? 1 : 2
          const authChannel = result.AuthChannels?.length && result.AuthChannels[0]
          const AuthChannelsTemp = result.AuthChannels || []
          const indexTemp = AuthChannelsTemp.indexOf(3)
          if (indexTemp > -1) {
            // 去除:权益抵扣3
            AuthChannelsTemp.splice(indexTemp, 1)
          }

          // 如果有带入车牌号则直接展示该车牌号
          if (this.fromPlateNo) {
            if (this.fromCarInputType === 1) {
              this.isUseHM = true
              this.isDisabledHM = false
              this.plateNoHM = this.fromPlateNo
              this.fromCarInputType = 0
            } else {
              dfPlateNo = this.fromPlateNo
              this.isUseHM = false
              this.carInputType = 0
            }
            this.fromPlateNo = ''
            this.isShowKeyboard = true
            showKeyboardEnum = 2
          } else {
            this.isUseHM = false
            this.carInputType = 0
          }

          this.carLocationUrl = result.CarLocationUrl || ''
          this.parkIndexLogo = result.ParkIndexLogo !== '' ? this.$common.formatImgUrl(result.ParkIndexLogo, 750, 420, 3, 80, '_raw') : '/@sources_i1/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png'
          this.parkIndexLogoHref = result.ParkIndexLogoHref
          this.isShowCardBind = result.isShowCardBind
          this.isSupportNoPwdPay = result.IsSupportNoPwdPay
          this.isShowParkLocation = result.IsShowParkLocation || false
          this.dfPlateNo = dfPlateNo
          this.plateList = parkList
          this.bindList = bindList || []
          this.bindCarList = result.CarList || []
          this.authChannel = authChannel
          this.authChannels = AuthChannelsTemp
          this.isSupportSpecailRegion = result.IsSupportSpecailRegion

          // 加延迟避免banner图片未加载完，底部元素顶上去
          setTimeout(() => {
            this.showKeyboardEnum = showKeyboardEnum
          }, 30)

          if (result.CarList?.length) {
            this.getBindCarInfo()
          }
        }
      },
      getBindCarInfo() {
        this.bindList.forEach((item, index) => {
          if (item.CarStatus === 1) {
            this.getCarLocationNotCheck(index, item.PlateNo)
            this.getOnlyFee(index, item.PlateNo, item.ParkID)
          }
        })
      },
      async getCarLocationNotCheck(curIndex, plateNo) {
        if (!this.isShowParkLocation) return

        const res = await this.$axios({
          url: 'api/park/Park/GetCarLocationNotCheck',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
            PlateNo: plateNo,
            pageIndex: 1,
            pageSize: 1,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.length) {
          const result = res.d[0]

          if (result.SpaceNo != null && result.SpaceNo !== '') {
            const sText = this.$common.toNullTrim(result.FloorName) + ' ' + this.$common.toNullTrim(result.Area) + ' ' + this.$common.toNullTrim(result.SpaceNo)
            const bindList = JSON.parse(JSON.stringify(this.bindList))
            bindList[curIndex].CarSpace = sText
            bindList[curIndex].IsShowCarSpace = true
            this.bindList = bindList
          }
        }
      },
      async getOnlyFee(curIndex, plateNo, parkID) {
        const res = await this.$axios({
          url: 'api/park/ParkFee/GetOnlyFee',
          data: {
            MallID: this.mid,
            ParkID: parkID,
            PlateNo: plateNo,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          const bindList = JSON.parse(JSON.stringify(this.bindList))
          bindList[curIndex].Price = this.$common.priceToYuan(result.ParkingTotalFee)
          bindList[curIndex].Minutes = this.$common.formatMinutesToDay(result.ParkingMinutes)
          bindList[curIndex].IsShowPrice = true
          this.bindList = bindList
        }
      },
      handleParkKeyboardInput(e) {
        const { plateNo, disabled } = e
        this.plateNo = plateNo
        this.isDisabled = disabled
      },
      handlePayFee() {
        if (this.isDisabled || this.isLoading) return

        // 关闭键盘
        this.$refs.plateKB.handleFinish()

        // 是否有绑定的车牌号
        const isBindCarNo = this.bindCarList.some((item) => item !== '' && item.PlateNo == this.plateNo)

        // 是否开启微信无感引导绑车提示
        const isOpen = this.isShowCardBind && this.isLogin && this.uid > 0 && !isBindCarNo && this.isSupportNoPwdPay && (this.authChannels.includes(2) || this.authChannels.includes(7)) && !this.isPeaceMode

        if (isOpen) {
          this.$showModal({
            name: 'mcModal1',
            confirmText: '立即开启',
            cancelText: '继续缴费',
            success: (res) => {
              if (res.confirm) {
                this.$common.goRoutePage({
                  url: `/v/park/bindCar/addBindCar?plate=${encodeURIComponent(this.plateNo)}`,
                })
              } else if (res.cancel) {
                this.getPlateInfo(this.plateNo)
              }
            },
          })
        } else {
          this.getPlateInfo(this.plateNo)
        }
      },
      handlePayFeeHM() {
        if (this.isDisabledHM || this.isLoading) return
        const plate = this.plateNoHM
          .replace(/[^a-zA-Z0-9]/g, '')
          .toUpperCase()
          .slice(0, 10) // 港澳车牌数字+大写字母，最多10位
        if (plate) {
          this.getPlateInfo(plate)
        } else {
          this.$common.showToast('车牌号输入有误')
        }
      },
      getPlateInfo(plate, carInputType = '') {
        if (this.parklist.length === 1) {
          this.isLoading = true
          // 点击loading500ms后loading关闭
          setTimeout(() => {
            this.isLoading = false
          }, 500)
          this.$common.goRoutePage({
            url: `/v/park/parkFee/feeDetails?pid=${this.parklist[0].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : this.carInputType}`,
          })
        } else {
          // 轮询查找车牌
          this.handleStartPolling(plate)
          this.getParkFeeByPolling(plate, carInputType)
          this.handleEndPolling()
        }
      },
      resetOptionData() {
        this.start_interval = null
        this.end_interval = null
        this.hasFee = false
        this.isSeach = false
        this.isShowPolling = false
        this.currentNum = 0
        this.totalNum = 0
        this.curCount = 1
        this.delayParkIndex = -1
        this.parkIndex_polling = this.parkIndex
      },
      handleStartPolling(plate) {
        this.isShowPolling = true
        this.pollingTitle = this.parklist[this.parkIndex_polling]?.ParkName
        this.currentNum = this.curCount
        this.totalNum = this.parklist.length
        this.getParkFee(plate)
      },
      getParkFeeByPolling(plate, carInputType = '') {
        this.start_interval = setInterval(() => {
          if (!this.hasFee && !this.isSeach) {
            if (this.curCount > this.parklist.length) {
              //有超时的去超时车场，没有超时的去错误页
              if (this.delayParkIndex > -1) {
                const url = `/v/park/parkFee/feeDetails?pid=${this.parklist[this.delayParkIndex].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : this.carInputType}`
                this.handleCancelPolling()
                this.$common.goRoutePage({
                  url,
                })
              } else {
                const curParkName = this.parklist[this.parkIndex_polling].ParkName || ''
                this.handleCancelPolling()
                let msg = this.firstMessage || '查询结果：未查询到该车牌的停车信息'
                if (msg.indexOf('查询结果：') === -1) {
                  msg = '查询结果：' + msg
                }
                this.gotoParkErrorPage({
                  pid: this.parklist[this.parkIndex].ID,
                  msg: curParkName + msg,
                })
              }
              return
            }

            this.handleStartPolling(plate)
          }

          if (this.hasFee) {
            const pid = this.parklist[this.parkIndex_polling].ID
            this.handleCancelPolling()
            this.$common.goRoutePage({
              url: `/v/park/parkFee/feeDetails?pid=${pid}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : this.carInputType}`,
            })
            return
          }
        }, 100)
      },
      async getParkFee(plate) {
        this.isSeach = true

        const url = 'api/park/ParkFee/GetParkFeeV3'
        this.intervalTaskUrl = url

        const res = await this.$axios({
          url,
          data: {
            MallID: this.mid,
            ParkID: this.parklist[this.parkIndex_polling].ID,
            PlateNo: plate,
          },
        })

        if (res.m === 1) {
          this.hasFee = true
        } else {
          if (res?.errMsg?.indexOf('abort') > -1) {
            this.delayParkIndex = this.parkIndex_polling
          }
          this.hasFee = false
          this.parkIndex_polling = (this.parkIndex_polling + 1) % this.parklist.length
        }

        this.curCount++
        this.isSeach = false
      },
      handleEndPolling() {
        this.end_interval = setInterval(() => {
          if (this.isSeach) {
            if (this.intervalTaskUrl != '') {
              this.$common.cancelToken({ url: this.intervalTaskUrl })
            }
            clearInterval(this.end_interval)
            this.handleEndPolling()
          }
        }, 5000)
      },
      handleCancelPolling() {
        clearInterval(this.start_interval)
        clearInterval(this.end_interval)
        this.resetOptionData()
      },
      handleClickHistoryPlate(plateno) {
        if (this.isUseHM) {
          this.plateNoHM = plateno
          this.isDisabledHM = false
        } else {
          this.dfPlateNo = plateno
        }
      },
      async handleDelHistoryPlate() {
        await this.$axios({
          url: 'api/park/ParkFee/DelCommonPlates',
          data: {
            MallID: this.mid,
            UID: this.isLogin ? this.uid : 0,
            OpenID: this.miniOpenId,
            UUID: await this.$store.dispatch('user/getLightUid'),
            CarInputType: this.isUseHM ? 1 : 0,
          },
        })
        if (this.isUseHM) {
          this.plateListHM = []
        } else {
          this.plateList = []
        }
      },
      switchKB() {
        this.showKeyboardEnum = 2
        this.isShowKeyboard = true
      },
      handleClickPlate(plateno, carInputType) {
        this.getPlateInfo(plateno, carInputType)
      },
      handleClosePhoneModal() {
        this.showFusingModal()
      },
      handleShowPicker() {
        if (this.parklist.length <= 1) return
        this.isShowPicker = true
      },
      handleConfirmPicker(e) {
        const { pickItem, indexVal } = e.detail
        const { ID, RemainCount, IsHideVacancy } = pickItem

        this.pid = ID
        this.parkIndex = indexVal
        this.parkIndex_polling = indexVal
        this.isHideVacancy = IsHideVacancy
        this.remainCount = RemainCount
        this.isConfirmPicker = true

        this.getSwitchPark()
      },
      showFusingModal() {
        const isTrue = this.parkTel != ''
        this.$showModal({
          name: 'mcModal2',
          title: '暂无法提供停车缴费服务',
          showCancel: isTrue,
          confirmText: isTrue ? '拨打客服电话' : '返回首页',
          success: (res) => {
            if (res.confirm) {
              if (this.parkTel === '') {
                this.$common.goHomePage()
              } else {
                this.isShowPhone = true
              }
            } else if (res.cancel) {
              this.isShowPhone = false
              this.$common.goHomePage()
            }
          },
        })
      },
      handleSwitchRegion() {
        this.isUseHM = !this.isUseHM
        if (this.isUseHM) {
          this.carInputType = 1
          if (this.keybordPaddingBottom) {
            this.handleParkKeyboardHide()
          }
          this.getCommonPlates()
        } else {
          this.carInputType = 0
        }
      },
      handleFocusPlate() {
        this.isActivePlate = true
        if (this.platform === 'mp-alipay') {
          this.keybordPaddingBottom = `min-height: 100vh;`
        }
      },
      handleBlurPlate() {
        this.isActivePlate = false
        if (this.platform === 'mp-alipay') {
          this.keybordPaddingBottom = ''
        }
      },
      handlePlateInput(e) {
        this.plateNoHM = e.detail.value.toUpperCase()
        this.isDisabledHM = e.detail.value === ''
      },
      async getCommonPlates() {
        const res = await this.$axios({
          url: 'api/park/ParkFee/GetCommonPlateListV2',
          data: {
            MallID: this.mid,
            OpenId: this.oMCOpendID,
            UUID: await this.$store.dispatch('user/getLightUid'),
            CarInputType: 1,
          },
        })
        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            this.plateListHM = result.PlateNoList?.length ? result.PlateNoList.slice(0, 2) : []
            if (result.PlateNoList?.length) {
              this.plateNoHM = result.PlateNoList[0]
            }
            this.isDisabledHM = this.plateNoHM === ''
            this.$nextTick(() => {
              this.getCursorSpacingHM()
            })
          } else {
            this.getCursorSpacingHM()
          }
        }
      },
      async getCursorSpacingHM() {
        const ele = await this.$common.queryElementInfoSync('#plateWrapHMID')
        if (ele) {
          this.cursorSpacingHM = ele.height + 20
        }
      },
      handleLogoImageLoad() {
        this.hasLogoLoad = true
      },
    },
  }
</script>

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
      .selected-park {
        padding-right: 8rpx;
      }
    }
    .feedetail-nav {
      width: 128rpx;
      height: 100%;
      border-radius: 25rpx;
      background-color: #fff;
      font-size: 22rpx;
      color: $theme-color;
      text-align: center;
      line-height: 48rpx;
      box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.06);
      position: absolute;
      right: 32rpx;
    }
  }

  .animated {
    animation-duration: 2s;
  }

  .park-top-banner {
    .img {
      width: 100%;
      height: auto;
    }
  }

  .plate_title {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 64rpx 32rpx 0;
    .label-name {
      color: $level1-font-color;
      font-size: 40rpx;
    }
    .bindcar_nav {
      color: $level2-font-color;
      font-size: 28rpx;
      width: 130rpx;
      height: 28rpx;
    }
  }

  .plate_group {
    padding: 0 32rpx;
    margin-top: 52rpx;
    .getfeebtn {
      height: 96rpx;
      border-radius: 48rpx;
      margin-top: 50rpx;
      font-size: 36rpx;
    }
  }

  .login_group {
    position: fixed;
    left: 32rpx;
    right: 32rpx;
    bottom: 32rpx;
    height: 112rpx;
    padding: 0 32rpx;
    box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
    border-radius: 16rpx;
    background: #fff;
    display: flex;
    align-items: center;
    justify-content: space-between;
    z-index: 2;
    font-size: 28rpx;
    .label-text {
      color: $theme-color;
    }
    .loginBtn {
      width: 194rpx;
      height: 64rpx;
      border-radius: 32rpx;
      text-align: center;
      padding: 0 32rpx;
      &::after {
        border-top: solid 2rpx #fff;
        border-right: solid 2rpx #fff;
      }
    }
  }

  .park_history {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    padding-top: 24rpx;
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
      border: 1px solid #ddd;
      border-radius: 40rpx;
      padding: 0 16rpx;
      height: 56rpx;
      font-size: 24rpx;
      color: $level1-font-color;
      letter-spacing: 0.66rpx;
      background-color: #fff;
      .black_point {
        width: 14rpx;
        text-align: center;
        color: #ddd;
      }
    }
    .history_del {
      width: 48rpx;
      height: 48rpx;
      margin-left: 10rpx;
      margin-top: 16rpx;
      border: 1px solid #ddd;
      border-radius: 50%;
      @include flexform();
      .uiconfont {
        font-size: 24rpx;
        color: #ddd;
      }
    }
  }

  .plate_bind_list {
    margin-top: 52rpx;
    padding: 0 32rpx;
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
        text-align: left;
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

  .ps_inner {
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

  .plate-submit-wrap {
    overflow: hidden;
  }

  .plate-switch-btn {
    border: 1px solid rgba(#999, 0.5);
    border-radius: 24rpx;
    height: 48rpx;
    padding: 0 16rpx;
    font-size: 24rpx;
    color: #666666;
    display: flex;
    align-items: center;
    justify-content: center;
    .uiconfont {
      font-size: 24rpx;
      margin-right: 4rpx;
    }
  }

  .plate-input-control {
    background: #ffffff;
    border: 2px solid #ddd;
    border-radius: 48rpx;
    height: 80rpx;
    &.active {
      border-color: $theme-color;
    }
    .plate-input-box {
      height: 100%;
      width: 100%;
      background: none;
      text-align: center;
      font-size: 32rpx;
      color: #444;
      font-weight: 600;
    }
  }

  .normal-banner {
    height: 420rpx;
  }

  .skeleton {
    background-color: #e2e5e7;
    background-image: linear-gradient(90deg, rgba(#fff, 0), rgba(#fff, 0.5), rgba(#fff, 0));
    background-size: 40px 100%;
    background-repeat: no-repeat;
    background-position: left -40px top 0;
    animation: shine 1s ease infinite;
  }

  @keyframes shine {
    to {
      background-position: right -40px top 0;
    }
  }
</style>
