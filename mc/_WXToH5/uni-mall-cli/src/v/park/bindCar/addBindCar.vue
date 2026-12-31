<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view id="bindCardBodyId" :class="'park-body ' + (hasBtn ? 'park-body--pb' : '')">
      <view class="park-body-inner">
        <!-- 未添加车牌 -->
        <view v-if="!stepData.isShowCardHide" :class="'addBindcar animated ' + (stepData.isShowCard ? 'fadeOut' : '')">
          <!-- 输入车牌 -->
          <view :class="'hd ' + (stepData.isStep == 0 ? 'filling' : '')" v-if="stepData.isPlate == 1">
            <view class="plate_title">
              <view class="f-bold-600 font20"
                >输入车牌
                <view class="plate-switch-btn-wrap" v-if="isSupportSpecailRegion">
                  <view class="plate-switch-btn" @click="handleSwitchRegion">
                    <view class="uiconfont uicon-switch"></view>
                    <view class="plate-switch-text" v-if="isUseHM">内地 (大陆) 车牌</view>
                    <view class="plate-switch-text" v-else>港澳地区车牌</view>
                  </view>
                </view>
              </view>
              <text class="num" v-if="isWG">1/3</text>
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
                <view class="plate-submit-wrap">
                  <view class="park_history" v-if="plateListHM.length">
                    <view v-for="(item, index) in plateListHM" :key="index" class="history_item df-ic" @click="handleClickHistoryItem" :data-plateno="item">
                      <text>{{ item }}</text>
                    </view>
                    <view class="history_del" @click="delPlate">
                      <text class="uiconfont uicon-trash"></text>
                    </view>
                  </view>
                </view>
              </template>
              <template v-else>
                <view class="plate_control">
                  <mc-platekeyboard ref="plateKB" :pop-up="keyboardPopUp" :plate="dfPlateNo" @input="handleParkKeyboardInput"></mc-platekeyboard>
                </view>
                <view class="park_history" v-if="showWxBtn || plateList.length">
                  <mc-wxplatebtn v-if="showWxBtn" style="margin-top: 16rpx" @select="handleChooseWxPlate"></mc-wxplatebtn>
                  <view v-if="showWxBtn && plateList.length" class="park_history_line"></view>
                  <template v-if="plateList.length">
                    <view v-for="(item, index) in plateList" :key="index" class="history_item df-ic" @click.stop="handleClickHistoryItem" :data-plateno="item">
                      {{ item | getPlateNoSplite(0) }}
                      <text class="black_point">·</text>
                      {{ item | getPlateNoSplite(1) }}
                    </view>
                    <view class="history_del" @click="delPlate">
                      <text class="uiconfont uicon-trash"></text>
                    </view>
                  </template>
                </view>
              </template>
            </view>
          </view>

          <!-- 无感停车使用优惠 -->
          <view :class="'discount_wrap animated fadeInUpBigNew' + (stepData.isStep == 1 ? 'filling' : '')" v-if="stepData.isDedu == 1">
            <view class="tit">
              <text class="font20 f-bold-600">无感停车使用优惠确认</text>
              <text class="num">2/3</text>
            </view>
            <view class="discount_box">
              <view v-for="(item, index) in deductionList" :key="index" :class="'discount_item ' + (item.isSelect ? 'active' : '')" :data-index="index" @click="selectDiscount">
                <text class="box_flex">{{ item.deductionTypeString }}</text>
                <view class="checkbar"></view>
              </view>
            </view>
            <view class="discount_memo">{{ deduContent }}</view>
          </view>
        </view>

        <!-- 展示已添加车牌 -->
        <view v-if="stepData.isShowCard" :class="'addBindcar animated ' + (stepData.isShowCardHide ? 'fadeIn' : '')">
          <!-- 添加的车牌 -->
          <view class="hd abar" v-if="stepData.isPlate == 2">
            <view class="stit">添加的车牌</view>
            <view class="num">
              <text>{{ stepData.plateNo | getPlateNoSplite(0) }}</text>
              <text class="splite">•</text>
              <text>{{ stepData.plateNo | getPlateNoSplite(1) }}</text>
            </view>
          </view>

          <!-- 无感停车使用的优惠= -->
          <view class="hd abar" v-if="stepData.isDedu == 2 && stepData.deduList.length">
            <view class="stit">无感停车使用的优惠</view>
            <view class="sitems">
              <view v-for="(item, index) in stepData.deduList" :key="index" :class="'item ' + (item.isCheck ? '' : 'uncheck')">
                {{ item.name }}
                <text class="uiconfont uicon-duihao"></text>
              </view>
            </view>
          </view>

          <!-- 无感停车支付方式 -->
          <view v-if="stepData.isShowDWrap" :class="'discount_wrap animated fadeInUpBigNew ' + (stepData.isStep == 2 ? 'filling' : '')">
            <view class="tit">
              <text class="font20 f-bold-600">无感停车支付方式</text>
              <text class="num">{{ stepData.deduList.length ? 3 : 2 }}/3</text>
            </view>
            <view class="equitybox">
              <view class="item df-ic">
                <view class="paricon eicon1"></view>
                出场免缴费极速离场
              </view>
              <view class="item df-ic">
                <view class="paricon eicon2"></view>
                支持优惠自动使用
              </view>
            </view>
            <view class="spay">
              <template v-for="(item, index) in configAuthList">
                <view :key="index" class="bar" v-if="item.isShow">
                  <view class="btext">
                    <view>
                      <view :class="'paricon ' + item.className"></view>
                      {{ item.name }}
                    </view>
                    <view class="tipbox" v-if="item.desc != ''">{{ item.desc }}</view>
                  </view>
                  <view v-if="item.isFinish == 0" class="load_s_btn">
                    <view class="la-ball-clip-rotate la-2x">
                      <view class="rotate-leaf"></view>
                    </view>
                    查询中
                  </view>
                  <template v-else-if="item.isFinish == 1">
                    <view v-if="item.weappHtml" :class="'spay-open-btn ' + item.openBtnClassName">
                      去开启
                      <view class="launch-weapp-wrap" v-html="item.weappHtml"></view>
                    </view>
                    <view v-else @click.stop="gotoOpen" :data-auth="item.auth" :class="'spay-open-btn ' + item.openBtnClassName">去开启</view>
                  </template>
                  <view class="font12" v-else-if="item.isFinish == 2">
                    已开启
                    <text class="uiconfont uicon-duihao"></text>
                  </view>
                </view>
              </template>
            </view>
          </view>

          <!-- 提示成功开启 -->
          <view v-if="stepData.isShowSuc" class="opensucbox animated fadeInUpBigNew">
            <view class="inner">
              <view class="tit">
                <text class="uiconfont uicon-solidcheck"></text>
                成功开启无感支付
              </view>
              <view class="state">现在就可以开车离场了</view>
              <view class="memo"> <text class="paricon tagicon"></text><text decode="true">将优先使用商场优惠抵扣停车费\n不足部分从授权的无感支付方式中支付</text> </view>
              <button class="confimbtn" @click.stop="bindFinish">好的</button>
            </view>
          </view>

          <!-- 开通支付宝出入停车场消息(暂时不上) -->
          <!-- #ifdef MP-ALIPAY -->
          <!-- <view v-if="stepData.isShowSuc" class="openalipay-tips df-ic-ai" @click="openParkMsg">
            <text class="uiconfont uicon-message"></text>
            <view class="openalipay-text ellipsis">去开启支付宝停车状态提醒</view>
            <text class="arrow-r"></text>
          </view> -->
          <!-- #endif -->
        </view>
      </view>

      <!-- 确认按钮 -->
      <view class="fixb_btn" v-if="hasBtn">
        <button @click="bindCar" :class="'btn2' + ((isUseHM ? isDisableHM : isDisabled) || isOpre ? ' disabled' : '')">{{ btnText }}</button>
      </view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!-- 弹框 -->
    <mc-modal ref="mcModal1">
      <view class="custom-modal-content">
        <view
          >车牌已被手机号为 <text class="fc_default f-bold-600">{{ hasBindMobile }}</text></view
        >
        <view>的会员绑定，需先解绑</view>
        <view>如有疑问请前往服务台或电话咨询</view>
      </view>
      <view class="custom-modal-footer">
        <view class="confirm-btn" @click="handleCloseModal">知道了</view>
        <view v-if="serviceTel" @click="handleCallPhone" class="call-btn"><text class="uiconfont uicon-linetel"></text>客服电话</view>
      </view>
    </mc-modal>

    <!-- #ifdef MP-ALIPAY -->
    <subscribe-msg />
    <parking-message onHandle="onHandle" />
    <!-- #endif -->
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '添加车辆',
        dfPlateNoT: '',
        dfPlateNo: '',
        plateList: [],
        userDeductionTypes: null,
        deduContent: '',
        deductionList: [],
        isDisabled: true,
        btnText: '确 认',
        hasBtn: true,
        stepData: {
          isStep: 0,
          isPlate: 1,
          isDedu: 0,
          plateNo: '',
          deduList: [],
          isShowCardHide: false,
          isShowCard: false,
          isShowDWrap: false,
          isShowSuc: false,
        },
        isWG: false,
        configAuthList: [], //商场开启无感权益信息
        checkInterval: null,
        weixinPath: '',
        weixinPathPass: '',
        weixinPointPathPass: '',
        isBack: false,
        mCOpendID: '',
        oMCOpendID: '',
        config: null,
        keyboardPopUp: true,
        subscribeMessageConfig: [
          {
            msgkey: 301,
            template: null,
          },
        ],
        showWxBtn: false,
        plateNo: '',
        isWx: false,
        isOpre: false,
        isUseHM: false,
        isActivePlate: false,
        plateListHM: [],
        isSupportSpecailRegion: false,
        isDisableHM: true,
        plateNoHM: '',
        carInputType: 0,
        defaultPlate: '',
        isFirst: true,
        hasBindMobile: '',
        serviceTel: '',
      }
    },
    onLoad() {
      const { plate, weixinPath, MCOpendID, carInputType } = this.$Route.query

      this.defaultPlate = decodeURIComponent(plate || '')
      this.weixinPath = weixinPath || ''
      this.oMCOpendID = MCOpendID || ''
      this.carInputType = carInputType || 0

      if (this.carInputType == 0) {
        this.dfPlateNoT = decodeURIComponent(plate || '')
      }

      if (this.openMcOpenID) {
        this.showWxBtn = true
        this.getMcOpendID((mCOpendID) => {
          this.mCOpendID = mCOpendID
        })
      }
    },
    onShow() {
      if (!this.isLogin) {
        this.gotoLogin()
        return
      }

      if (this.checkInterval != null) return

      if (this.isWx || this.isBack) {
        //跳去其他授权页，返回时候为true
        this.isWx = false
        this.isBack = false
        this.configAuthList.forEach((item, index) => {
          this.configAuthList[index].isFinish = 0
          this.getAuthInfo(item.auth, index)
        })
        this.taskCheck()
        return
      }

      this.getAuthConfig()
    },
    onHide() {
      this.isBack = true
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '添加车辆',
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'uid', 'miniOpenId', 'wxOpenId', 'appId', 'isvAppId', 'platform', 'isInsideWechat']),
    },
    methods: {
      handleErrorFn() {
        this.$common.showToast('error')
      },
      handleLaunchFn() {
        this.$common.showToast('lauch')
      },
      openParkMsg() {
        if (this.platform === 'mp-alipay') {
          // eslint-disable-next-line no-undef
          // const parkingPlugin = requirePlugin('parkingMsg')
          // parkingPlugin.parkingMessageAuth()
        }
      },
      onHandle(event) {
        // TODO
        // const {action, result, carNumber} = event;   // action指操作状态，open开启，closed关闭   // result指操作的结果，success成功，fail失败   // carNumber指的是车牌号
      },
      handleChooseWxPlate(e) {
        this.dfPlateNo = e.plateNumber
      },
      inArray(array, obj) {
        return array.some((item) => item == obj)
      },
      // 获取容器高度，使页面滚动到容器底部
      pageScrollToBottom() {
        setTimeout(async () => {
          const res = await this.$common.queryElementInfoSync('#bindCardBodyId')
          if (res != null) {
            // 使页面滚动到底部
            uni.pageScrollTo({
              scrollTop: res.bottom,
            })
          }
        }, 800)
      },
      async getCommonPlates() {
        const res = await this.$axios({
          url: 'api/park/ParkFee/GetCommonPlateListV2',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            UUID: await this.$store.dispatch('user/getLightUid'),
            CarInputType: this.isUseHM ? 1 : 0,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            if (this.isUseHM) {
              this.plateListHM = result.PlateNoList?.length ? result.PlateNoList.slice(0, 2) : []
            } else {
              this.plateList = result.PlateNoList?.length ? result.PlateNoList.slice(0, 2) : []
              if (this.dfPlateNoT.length < 7) {
                this.dfPlateNo = this.dfPlateNoT || result.DefaultPlateNo || result.DefaultProvince || this.dProvice
              }
            }
          }
          this.getUserDeductionTypes()
        }
      },
      getClassNameAndName(auth, sname) {
        let className = ''
        let name = ''

        switch (auth) {
          case 1:
            className = 'zfbicon'
            name = sname || '支付宝'
            break

          case 2:
          case 7:
            className = 'wxicon'
            name = sname || '微信'
            break

          case 4:
            className = 'zsicon'
            name = sname || '招商'
            break

          case 5:
            className = 'yhkicon'
            name = sname || '银联'
            break

          case 6:
            className = 'jdicon'
            name = sname || '京东'
            break

          default:
            className = ''
            name = sname
        }

        return {
          className,
          name,
        }
      },
      async getAuthConfig() {
        try {
          const res = await this.$axios({
            url: 'api/park/BindCar/GetAuthConfig_min',
            data: {
              MallID: this.mid,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            const result = res.d

            let tempAuth = [] //设置无感停车支付方式
            if (result.AuthChannels?.length) {
              let wxPayPointPath = ''
              if (result.AuthInfos.some((item) => item.Auth == 7) && this.isInsideWechat) {
                const path = await this.getWxPayPointPath()
                if (path) {
                  wxPayPointPath = path
                }
              }

              tempAuth = result.AuthInfos.map((item) => {
                const { name, className } = this.getClassNameAndName(item.Auth, item.Name)
                return {
                  auth: item.Auth,
                  desc: item.DiscountDesc,
                  isFinish: 0,
                  isShow: true,
                  name,
                  className,
                  openBtnClassName: this.getOpenBtnClassName(item.Auth),
                  wxPayPointPath: item.Auth == 7 && this.isInsideWechat ? wxPayPointPath : '',
                  weappHtml: '',
                }
              })
            }

            if (result.IsSupportSpecailRegion) {
              if (this.carInputType == 1 && this.isFirst) {
                this.isUseHM = true
                this.plateNoHM = this.defaultPlate
                this.isDisableHM = this.defaultPlate === ''
              }
            } else {
              this.isUseHM = false
              this.plateNoHM = ''
              this.isDisableHM = true
              this.plateListHM = []
            }

            this.config = result
            this.configAuthList = tempAuth
            this.isSupportSpecailRegion = result.IsSupportSpecailRegion
            this.isWG = this.checkUserDeductionTypes_No(result)
            this.btnText = this.checkUserDeductionTypes_No(result) ? '确 认' : '确 认'
            this.isFirst = false
          }
        } catch (e) {}

        this.getCommonPlates()
      },
      getWxPayPointPath() {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/park/BindCar/GetWXPayPointPath',
            data: {
              MallID: this.mid,
            },
          })
          resolve(res || '')
        })
      },
      setWeappHtml(index) {
        if (!this.configAuthList[index].wxPayPointPath) {
          this.configAuthList[index].weappHtml = ''
        } else {
          const plate_number = this.plateNo
          const plate_color = plate_number.length === 8 ? 'GREEN' : 'BLUE'
          const trade_scene = 'PARKING'
          const wxPayPointPathBase = this.configAuthList[index].wxPayPointPath.replace('mch_id', 'mchid').replace('sub_mch_id', 'sub_mchid')
          const wxPointWeappPath = `${wxPayPointPathBase}&openid=${this.miniOpenId || this.wxOpenId}&plate_number=${plate_number}&plate_color=${plate_color}&trade_scene=${trade_scene}`
          this.configAuthList[index].weappHtml = `
            <wx-open-launch-weapp style="width: 100%;height: 100%; display: block;" id="launch-btn" username="gh_518c42c65952" path="${wxPointWeappPath}">
                <script type="text/wxtag-template">
                  <button class="btn" style="width: 100%;height: 28px;padding: 30px;"></button>
                <\/script>
            </wx-open-launch-weapp>
          `
        }
      },
      async getOfflineOrderRecord() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetOfflineOrderRecordV3',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          let deductionList = []

          if (result.OfflineOrderRecord != null && result.OrderRecordName != null) {
            deductionList = result.OfflineOrderRecord.filter((item) => result.OrderRecordName[item]).map((item) => {
              return {
                deductionType: item,
                deductionTypeString: result.OrderRecordName[item],
                isSelect: this.userDeductionTypes == null || this.inArray(this.userDeductionTypes, item),
              }
            })
          }

          if (this.dfPlateNoT.length >= 7) {
            this.dfPlateNo = this.dfPlateNoT
          }

          this.deductionList = deductionList
          this.deduContent = result.DeduContent || '出场时将自动使用以上权益抵扣停车费，如已抵扣停车费至0元不会继续使用下一项权益'
        }
      },
      async getUserDeductionTypes() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetUserDeductionTypes',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            this.userDeductionTypes = (result.AllowOrderRecord != null && result.AllowOrderRecord) || []
          }

          this.getOfflineOrderRecord()
        }
      },
      handleParkKeyboardInput(e) {
        const { plateNo, disabled } = e
        this.plateNo = plateNo
        this.isDisabled = disabled
        if (!disabled && this.checkUserDeductionTypes() && this.deductionList.length) {
          this.stepData.isDedu = 1
          this.stepData.isStep = 1
        }
      },
      selectDiscount(e) {
        const { index } = e.currentTarget.dataset
        this.deductionList[index].isSelect = !this.deductionList[index].isSelect
      },
      checkWGAuth(arr, data) {
        return arr != null && arr.length && !(arr.length === 1 && this.inArray(arr, 0)) && arr.length === 1 && this.inArray(arr, 3) && data.IsSupportRightsPay
      },
      checkUserDeductionTypes_No(dfConfig) {
        const data = dfConfig || this.config || null
        return data != null && data.IsSupportNoPwdPay && this.checkWGAuth(data.AuthChannels, data)
      },
      checkUserDeductionTypes() {
        const data = this.config || null
        return data != null && data.IsSupportNoPwdPay && !(data.AuthChannels.length === 1 && data.AuthChannels.includes(0)) && data.IsSupportRightsPay
      },
      async bindCar_Suc() {
        if (this.checkUserDeductionTypes() && this.deductionList.length) {
          await this.bindUserDeductionTypes()
          this.isOpre = false
        } else if (this.checkUserDeductionTypes_No()) {
          const deductionTypeStrings = [] //绑车绑权益成功后卡片切换
          this.stepData.isShowCard = true
          this.stepData.isStep = 2
          this.hasBtn = false
          this.isOpre = false
          setTimeout(() => {
            this.stepData.isShowCardHide = true
            this.stepData.isPlate = 2
            this.stepData.isDedu = 2
            this.stepData.plateNo = this.plateNo
            this.stepData.deduList = deductionTypeStrings
            this.getWG()
          }, 1000)
        } else {
          setTimeout(() => {
            this.isOpre = false
          }, 200)
          this.$common.goRoutePage({
            url: '/v/park/bindCar/bindCarManage',
            routeType: 'replace',
          })
        }
      },
      async getAuthInfo(auth, index) {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarAuthInfo',
          data: {
            MallID: this.mid,
            PlateNo: this.plateNo,
            auth: auth,
            isWxApp: this.platform === 'mp-weixin',
            OpenId: auth == 7 ? this.miniOpenId || this.wxOpenId : this.mCOpendID,
            wxappID: auth == 7 ? this.appId : '',
          },
        })
        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d) && res.d.BindCarInfo?.length) {
            const first = res.d.BindCarInfo[0]
            if (first.PlateNo == this.plateNo) {
              if (first.AuthChannel == auth) {
                //查询的开通权益有返回
                this.configAuthList[index].isFinish = 2
              } else {
                this.configAuthList[index].isFinish = 1
                this.setWeappHtml(index)
              }
            }
          }
        } else {
          this.configAuthList[index].isFinish = 1
          this.setWeappHtml(index)
        }
      },
      gotoOpen(e) {
        const { auth } = e.currentTarget.dataset
        const url = `/v/park/bindCar/bindPayer?authorDefault=${auth}&plateno=${encodeURIComponent(this.plateNo)}`

        switch (auth) {
          case 1:
            this.isWx = true
            if (this.platform === 'mp-alipay') {
              util.gotoAliPayMiniPark({
                plateNo: this.plateNo,
                isvAppId: this.isvAppId,
                isvCreditUrl: this.shareUrl,
              })
            } else {
              this.$common.goRoutePage({ url })
            }
            break

          case 2:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixin()
            } else {
              if (this.isInsideWechat) {
                // 微信H5
                this.gotoWeixinH5()
              } else {
                // 浏览器或其他环境
                this.$common.goRoutePage({ url })
              }
            }
            break

          case 3:
            this.$common.goRoutePage({
              url: '/v/park/bindCar/bindCarManage?isShowDis=1',
              routeType: 'replace',
            })
            break

          case 4:
          case 6:
            this.$common.goRoutePage({ url })
            break

          case 7:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixinPoint()
            } else {
              // H5非云闪付或者app环境直接跳微信小程序，通过wx-open-launch-weapp
              this.$common.goRoutePage({ url })
            }
            break

          default:
            break
        }
      },
      taskCheck() {
        if (this.checkInterval != null) return

        let isAllFinish = false
        this.checkInterval = setInterval(() => {
          isAllFinish = this.configAuthList.every((item) => item.isFinish != 0)

          if (isAllFinish) {
            clearInterval(this.checkInterval)
            this.checkInterval = null
            isAllFinish = false
            const isShowSuc = this.configAuthList.some((item) => item.isFinish == 2)

            this.stepData.isShowSuc = isShowSuc

            this.configAuthList.forEach((item) => {
              if (isShowSuc && item.isFinish != 2) {
                item.isShow = false
              }
            })

            if (isShowSuc) {
              this.pageScrollToBottom()
            }
          }
        }, 300)
      },
      getDisAuth(index) {
        // 权益停车，需要进行处理
        const isFinish = this.stepData.deduList.some((item) => item.isCheck) ? 2 : 1
        this.setIsFinishData(index, isFinish)
      },
      setIsFinishData(index, isFinish) {
        this.configAuthList[index].isFinish = isFinish
      },
      // 无感支付方式卡片
      getWG() {
        this.configAuthList.forEach((item, index) => {
          // 只有权益停车，需要进行处理
          if (item.auth == 3) {
            this.getDisAuth(index)
          } else {
            this.getAuthInfo(item.auth, index)
          }
        })
        this.stepData.isShowDWrap = true
        this.taskCheck()
      },
      bindCar() {
        if (this.isOpre) return
        if (this.isUseHM) {
          if (this.isDisableHM) return
          const plate = this.plateNoHM
            .replace(/[^a-zA-Z0-9]/g, '')
            .toUpperCase()
            .slice(0, 10) // 港澳车牌数字+大写字母，最多10位
          if (plate) {
            this.handleBindCar({
              plateNo: plate,
              success: () => {
                setTimeout(() => {
                  this.isOpre = false
                }, 200)
                this.$common.goRoutePage({ url: '/v/park/bindCar/bindCarManage', routeType: 'replace' })
              },
            })
          } else {
            this.$common.showToast('车牌号输入有误')
          }
        } else {
          if (this.isDisabled || this.plateNo == '' || this.plateNo.length < 7) return
          this.handleBindCar({
            plateNo: this.plateNo,
            success: () => {
              this.bindCar_Suc()
            },
          })
        }
      },
      async handleBindCar(options) {
        this.isOpre = true
        let authApplyId = ''

        // #ifdef MP-WEIXIN
        const { applyId } = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 301 })
        authApplyId = applyId
        // #endif

        const res = await this.$axios({
          url: 'api/park/BindCar/BindCarV3',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            CarInputType: this.isUseHM ? 1 : 0,
            PlateNo: options.plateNo,
            AuthApplyId: authApplyId || '',
          },
        })

        if (res.m === 1) {
          options.success && options.success()
        } else if (res.m === 1155 || res.m === 1162 || res.m === 1156) {
          this.isOpre = false
          let content = ''
          if (res.m === 1155) {
            this.hasBindMobile = res.d.Mobile || ''
            this.serviceTel = res.d.Tel || ''
            this.$showModal({
              name: 'mcModal1',
              title: '绑定失败',
              showCancel: false,
              showConfirm: false,
            })
            return
          } else if (res.m === 1162) {
            content = res.d?.LimitType === 1 ? `您最近${res.d.DayCountLimited}天绑定车辆次数已达上限` : '本月可添加车辆次数已达上限'
          } else if (res.m === 1156) {
            content = '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'
          }
          this.$showModal({
            content,
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.$common.goRoutePage({ url: '/v/park/bindCar/bindCarManage', routeType: 'replace' })
              }
            },
          })
        } else {
          setTimeout(() => {
            this.isOpre = false
          }, 200)
          this.gotoParkErrorPage({
            msg: res.e || '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌',
          })
        }
      },
      async gotoWeixinH5() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixin',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            PlateNo: this.plateNo,
            needQueryState: true,
            isWXApp: false,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          window.location.href = res.d.WeixinPath
        }
      },
      async gotoWeixin() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixin',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            PlateNo: this.plateNo,
            isWXApp: this.platform === 'mp-weixin',
            needQueryState: true,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const pathRes = res.d.WeixinPath
          const length = pathRes.split('?').length
          const wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          this.weixinPathPass = length > 1 ? pathRes.split('?')[0] : this.wxPathDefault
          this.weixinPath = wxPath
          this.openWeixinAuth()
        }
      },
      openWeixinAuth() {
        util.gotoWxMiniPark({
          plateNo: this.plateNo,
          path: this.weixinPathPass,
          wxPath: this.weixinPath,
          success: () => {
            this.isWx = true
          },
        })
      },
      async gotoWeixinPoint() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixinPoint',
          data: {
            MallID: this.mid,
            OpenId: this.miniOpenId || this.wxOpenId,
            PlateNo: this.plateNo,
            isWXApp: this.platform === 'mp-weixin',
            wxappID: this.appId,
            needQueryState: false,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const pathRes = res.d.WeixinPath
          const length = pathRes.split('?').length
          const wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          this.weixinPointPathPass = length > 1 ? pathRes.split('?')[0] : this.wxPathDefault
          this.weixinPath = wxPath
          this.openWeixinPointAuth()
        }
      },
      openWeixinPointAuth() {
        util.gotoWxMiniPointPark({
          plateNo: this.plateNo,
          openId: this.miniOpenId || this.wxOpenId,
          path: this.weixinPointPathPass,
          wxPath: this.weixinPath,
        })
      },
      bindUserDeductionTypes() {
        return new Promise(async (resolve) => {
          const deductionTypes = this.deductionList.filter((item) => item.isSelect).map((item) => item.deductionType)

          const deductionTypeStrings = this.deductionList.map((item) => {
            return {
              name: item.deductionTypeString,
              isCheck: item.isSelect,
            }
          })

          try {
            const res = await this.$axios({
              url: 'api/park/BindCar/BindUserDeductionTypesV3',
              data: {
                MallID: this.mid,
                AllowDeductionTypes: JSON.stringify(deductionTypes),
              },
            })
            if (res.m === 1) {
              //绑车绑权益成功后卡片切换
              this.stepData.isShowCard = true
              this.stepData.isStep = 2
              this.hasBtn = false
              this.$nextTick(() => {
                setTimeout(() => {
                  this.stepData.isShowCardHide = true
                  this.stepData.isPlate = 2
                  this.stepData.isDedu = 2
                  this.stepData.plateNo = this.plateNo
                  this.stepData.deduList = deductionTypeStrings
                  this.getWG()
                }, 200)
              })
            }
          } catch (e) {
            console.error(e)
          }
          resolve()
        })
      },
      handleClickHistoryItem(e) {
        const { plateno } = e.currentTarget.dataset
        if (this.isUseHM) {
          this.plateNoHM = plateno
          this.isDisableHM = false
        } else {
          this.dfPlateNo = plateno
        }
      },
      async delPlate() {
        await this.$axios({
          url: 'api/park/ParkFee/DelCommonPlates',
          data: {
            MallID: this.mid,
            UID: this.uid,
            OpenID: this.miniOpenId || this.wxOpenId,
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
      bindFinish() {
        const pages = getCurrentPages()
        if (pages.length >= 2) {
          this.$common.goBack()
        } else {
          this.$common.goRoutePage({
            url: '/v/park/bindCar/bindCarManage',
            routeType: 'replace',
          })
        }
      },
      getOpenBtnClassName(auth) {
        let btnClasssName = ''
        if (auth === 2 || auth === 7) {
          btnClasssName = 'bg_green'
        } else if (auth === 1) {
          btnClasssName = 'bg_blue'
        } else if (auth === 4 || auth === 5 || auth === 6) {
          btnClasssName = 'bg_red'
        } else if (auth === 3) {
          btnClasssName = 'bg_no'
        }
        return btnClasssName
      },
      handleFocusPlate() {
        this.isActivePlate = true
      },
      handleBlurPlate() {
        this.isActivePlate = false
      },
      handlePlateInput(e) {
        this.plateNoHM = e.detail.value.toUpperCase()
        this.isDisableHM = e.detail.value === ''
      },
      handleSwitchRegion() {
        this.isUseHM = !this.isUseHM
        if (this.isUseHM) {
          this.plateNoHM = ''
          this.isDisableHM = true
        }
        this.getCommonPlates()
      },
      handleCloseModal() {
        this.$hideModal({ name: 'mcModal1' })
      },
      handleCallPhone() {
        uni.makePhoneCall({
          phoneNumber: this.serviceTel,
        })
      },
    },
  }
</script>

<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .fixb_btn {
    z-index: 0;
  }

  .animated {
    animation-duration: 2s;
  }

  @keyframes fadeInUpBigNew {
    0%,
    50%,
    60%,
    75%,
    90%,
    to {
      animation-timing-function: cubic-bezier(0.25, 0.1, 0.25, 1);
    }
    0% {
      opacity: 0;
      transform: translate3d(0, 2000px, 0);
    }
    to {
      opacity: 1;
      transform: translate3d(0, 0, 0);
    }
  }

  .fadeInUpBigNew {
    animation-name: fadeInUpBigNew;
  }

  .park-body {
    &--pb {
      padding-bottom: calc(var(--safe-bottom) + 128rpx);
    }
  }

  .park-body-inner {
    padding: 16rpx 24rpx;
  }

  .filling {
    box-shadow: 0 0 50rpx 0 rgba(244, 164, 107, 0.24) !important;
  }

  .addBindcar {
    animation-duration: 0.35s;
  }

  .addBindcar .hd,
  .discount_wrap {
    border-radius: 16rpx;
    box-shadow: 0 0 50rpx 0 #eee;
    margin-top: 16rpx;
    padding: 46rpx 24rpx;
    background: #fff;
  }

  .plate_title {
    height: 40rpx;
    display: flex;
    justify-content: space-between;

    .num {
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 2.5;
    }

    .bindcar_nav {
      font-size: 28rpx;
      color: $level2-font-color;
      width: 130rpx;
      height: 28rpx;
    }
  }

  .plate_group {
    margin-top: 32rpx;
  }

  .plate_control {
    height: 80rpx;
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
      margin-right: 16rpx;
      margin-top: 16rpx;
      padding: 0 16rpx;
      height: 56rpx;
      border: 1px solid #ddd;
      border-radius: 40rpx;
      font-size: 24rpx;
      background-color: #fff;
      .black_point {
        width: 14rpx;
        text-align: center;
        color: #ddd;
      }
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

  .discount_wrap {
    animation-duration: 0.35s !important;

    .tit {
      display: flex;
      justify-content: space-between;

      .num {
        font-size: 24rpx;
        color: $level2-font-color;
        line-height: 2.5;
      }
    }

    .discount_box {
      display: flex;
      flex-direction: row;
      flex-wrap: wrap;
      background-color: #fff;

      .discount_item {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: calc(50% - 12rpx);
        height: 120rpx;
        padding: 44rpx 24rpx;
        margin-bottom: 24rpx;
        border-radius: 16rpx;
        background-color: #f8f8f8;

        &:nth-child(2n + 1) {
          margin-right: 22rpx;
        }

        &:last-child {
          border-bottom: none;
        }

        text {
          font-size: 32rpx;
          color: #444444;
          line-height: 32rpx;
        }
      }
    }

    .discount_memo {
      font-size: 24rpx;
      color: #999999;
      line-height: 32rpx;
    }
  }

  .addBindcar .abar {
    .stit {
      color: $level2-font-color;
      font-size: 24rpx;
      margin-bottom: 20rpx;
    }

    .num {
      font-weight: bold;
      color: $level1-font-color;
      font-size: 40rpx;
    }

    .splite {
      font-size: 28rpx;
      color: $level2-font-color;
      margin: 5rpx 10rpx 0;
      display: inline-block;
      vertical-align: top;
    }

    .sitems {
      display: flex;
      flex-wrap: wrap;

      .item {
        .uiconfont {
          margin-left: 4rpx;

          &:before {
            color: #1aad19;
            font-size: 22rpx;
          }
        }

        &:not(:last-child) {
          margin-right: 36rpx;
          margin-bottom: 16rpx;
        }
      }

      .uncheck {
        color: #ddd !important;
        .uiconfont {
          &:before {
            color: #ddd !important;
          }
        }
      }
    }
  }

  .spay {
    .bar {
      display: flex;
      justify-content: space-between;
      align-items: center;

      &:not(:nth-child(1)) {
        margin-top: 60rpx;
      }

      .uiconfont {
        margin-left: 4rpx;
        &:before {
          color: #45bb44;
          font-size: 22rpx;
        }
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

    .tipbox {
      color: #f76a49;
      border: 1rpx #edbeb7 solid;
      font-size: 20rpx;
      padding: 4rpx 6rpx;
      border-radius: 8rpx;
      display: inline-block;
      position: relative;
      left: 50rpx;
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

  .opensucbox {
    background-color: #34a853;
    border-radius: 16rpx;
    color: #fff;
    margin-top: 24rpx;
    padding: 56rpx 0 48rpx;
    text-align: center;
    position: relative;
    animation-duration: 0.35s;

    &:before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      border: 200rpx solid;
      border-color: #44af61 transparent transparent #44af61;
      border-radius: 16rpx;
      z-index: -1;
    }

    .inner {
      position: relative;
      .tit {
        display: flex;
        align-items: center;
        justify-content: center;
        .uiconfont {
          margin-right: 12rpx;
          font-size: 28rpx;
          &:before {
            color: #fff;
          }
        }
      }

      .state {
        font-weight: bold;
        font-size: 44rpx;
        margin: 44rpx 0;
      }

      .memo {
        line-height: 30rpx;
      }

      .confimbtn {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 240rpx;
        height: 80rpx;
        margin: 48rpx auto 0;
        border: 1px #fff solid;
        border-radius: 40rpx;
        font-size: 32rpx;
        color: #fff;
      }
    }
  }

  .openalipay-tips {
    padding: 34rpx 24rpx;
    margin-top: 16rpx;
    border-radius: 16rpx;
    font-size: 28rpx;
    background: #fff8ee;
    color: $theme-color;
    .uiconfont {
      font-size: 32rpx;
      color: currentColor;
      margin-right: 16rpx;
    }
    .openalipay-text {
      flex: 1;
    }
    .arrow-r {
      border-color: $theme-color;
    }
  }

  .equitybox {
    display: flex;
    margin-bottom: 60rpx;
    color: $level2-font-color;

    .item {
      margin-right: 48rpx;
      font-size: 22rpx;
    }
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
    background: rgba(218, 81, 81, 0.2);
    color: #da5151;
  }

  .bg_no {
    background: $theme-color;
    color: #fff;
  }

  .load_s_btn {
    font-size: 22rpx;
    color: #666;
  }

  .plate-submit-wrap {
    overflow: hidden;
  }

  .plate-switch-btn-wrap {
    display: inline-block;
    vertical-align: top;
    margin-left: 8rpx;
  }

  .plate-switch-btn {
    border: 1px solid rgba(#999, 0.5);
    border-radius: 24rpx;
    height: 48rpx;
    padding: 0 16rpx;
    font-size: 20rpx;
    color: #666666;
    font-weight: normal;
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

  .custom-modal-content {
    font-size: 32rpx;
    color: #666666;
    text-align: center;
    line-height: 44rpx;
    padding-bottom: 32rpx;
  }

  .custom-modal-footer {
    padding: 32rpx 32rpx 0;
    .confirm-btn {
      background: $btn-bg;
      height: 80rpx;
      font-size: 32rpx;
      color: #fff;
      display: flex;
      align-items: center;
      justify-content: center;
      border-radius: 40rpx;
      font-weight: 600;
    }
    .call-btn {
      width: 160rpx;
      margin: 32rpx auto 0;
      font-size: 28rpx;
      color: #999999;
      .uiconfont {
        margin-right: 8rpx;
        font-size: 26rpx;
      }
    }
  }
</style>
