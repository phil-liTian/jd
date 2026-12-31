<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>

    <template v-if="isShow">
      <view class="park-body">
        <view class="carmage-list" v-if="bindCarList.length">
          <template v-for="(item, index) in bindCarList">
            <view v-if="item.CarInputType === 1" class="carmage-item" :key="index">
              <view class="tit">
                <view>
                  <view class="num">{{ item.PlateNo }}</view>
                  <view class="hm-tag">港澳地区车牌</view>
                </view>
                <text @click.stop="gotoPayFee" :data-index="index" class="topaybtn" v-if="!isSupportNoPwdPay">去缴费</text>
                <view @click.stop="unBindCarTip" :data-index="index" class="untiedbtn">解绑</view>
              </view>
            </view>
            <view v-else class="carmage-item open" :key="index" :data-open="item.isOpen ? 0 : 1" :data-index="index" @click.stop="openItem">
              <view :class="'tit ' + (isSupportNoPwdPay && authList.length ? (item.isOpen ? '' : 'jc') : '')">
                <view class="num">
                  <text>{{ item.PlateNo | getPlateNoSplite(0) }}</text>
                  <text class="splite">·</text>
                  <text>{{ item.PlateNo | getPlateNoSplite(1) }}</text>
                </view>
                <text @click.stop="gotoPayFee" :data-index="index" class="topaybtn" v-if="!isSupportNoPwdPay">去缴费</text>
                <text @click.stop="unBindCarTip" :data-index="index" class="untiedbtn" v-if="isSupportNoPwdPay && authList.length ? item.isOpen : true">解绑</text>
                <view class="arrow-b-wrap" v-else>
                  <view class="arrow-b"></view>
                </view>
              </view>

              <view v-if="isSupportNoPwdPay && authList.length" :class="'con animated ' + (firstIn ? (item.isOpen ? 'slideInDown1' : 'hide') : item.isOpen ? 'slideInDown1 ' : 'slideInDown2')">
                <view class="parkstyle">
                  <text class="name">无感停车支付方式</text>
                  <view class="equaitybox">
                    <view class="item df-ic" v-if="isSupportRightsPay"><view class="paricon eicon1"></view><view>支持优惠自动使用</view></view>
                    <view class="item df-ic"><view class="paricon eicon2"></view><view>免缴费极速离场</view></view>
                  </view>
                </view>

                <!--支付方式 无感支付 -->
                <view class="spay">
                  <view v-for="(aItem, aindex) in authList" :key="aindex" :class="'bar ' + (aItem.isFinish == 2 ? '' : 'nocur')">
                    <view class="btext">
                      <view>
                        <view :class="'paricon ' + aItem.className"></view>
                        <text class="name">{{ aItem.name }}</text>
                      </view>
                      <text class="tipbox" v-if="aItem.desc != ''">{{ aItem.desc }}</text>
                    </view>
                    <view class="load_s_btn" v-if="aItem.isFinish == 0">
                      <view class="la-ball-clip-rotate la-2x">
                        <view class="rotate-leaf"></view>
                      </view>
                      <view>查询中</view>
                    </view>
                    <template v-else-if="aItem.isFinish == 1">
                      <view v-if="aItem.weappHtml" :class="'spay-open-btn ' + aItem.openBtnClassName">
                        去开启
                        <view class="launch-weapp-wrap" v-html="aItem.weappHtml"></view>
                      </view>
                      <view v-else @click.stop="gotoOpen" :data-auth="aItem.auth" :class="aItem.openBtnClassName">去开启</view>
                    </template>
                    <template v-else-if="(aItem.isFinish == 2 || aItem.isFinish == 7) && aItem.auth != 1 && aItem.auth != 4">
                      <view v-if="aItem.weappHtml" class="spay-open-btn cancelbtn">
                        取消授权
                        <view class="launch-weapp-wrap" v-html="aItem.weappHtml"></view>
                      </view>
                      <view v-else @click.stop="gotoUnauthTap" :data-auth="aItem.auth" class="cancelbtn">取消授权</view>
                    </template>
                  </view>
                </view>
              </view>
            </view>
          </template>

          <!--添加车辆-->
          <view class="addcarbox">
            <view class="addbar disabled" v-if="((countLimited > 0 || numberLimited > 0) && surplusTimesOfMonth <= 0) || bindCarCount >= bindCarNumber"></view>
            <view :data-url="pageLinkConfig.addBindCar" @click="gotoPage" class="addbar df-ic" v-else><text class="plusicon_n df-ic"></text><text class="tit">添加车辆</text></view>
            <template v-if="bindCarCount < bindCarNumber">
              <view class="tipword" v-if="countLimited > 0 || numberLimited > 0">
                <template v-if="surplusTimesOfMonth > 0">
                  <template v-if="bindLimitType === 1"> 最近{{ dayCountLimited }}天已绑定{{ bindCarCountOfDay }}次，还可添加{{ surplusTimesOfMonth }}次 </template>
                  <tempalte v-else> 本月还可添加{{ surplusTimesOfMonth }}次 </tempalte>
                </template>
                <template v-else>
                  <template v-if="bindLimitType === 1"> 最近{{ dayCountLimited }}天可添加车辆次数已达上限 </template>
                  <template v-else>本月可添加车辆次数已达上限</template>
                </template>
              </view>
            </template>
            <view class="tipword" v-else>绑定的车辆数已达上限</view>
          </view>
        </view>
        <!--未绑定车辆-->
        <view class="nobindcar" v-else>
          <view class="hd">
            <image src="https://i1.mallcoo.cn/sp_mall/76u4r342-96a4-43bf-b48a-a53d9abd05f8.png" class="pic"></image>
            <text>尚未绑定车辆</text>
          </view>
          <view class="con">
            <template v-if="bindCarCount < bindCarNumber">
              <view class="f_color999" v-if="countLimited > 0 || numberLimited > 0">
                <template v-if="surplusTimesOfMonth > 0">
                  <template v-if="bindLimitType === 1"> 最近{{ dayCountLimited }}天已绑定{{ bindCarCountOfDay }}次，还可添加{{ surplusTimesOfMonth }}次 </template>
                  <tempalte v-else> 本月还可添加{{ surplusTimesOfMonth }}次 </tempalte>
                </template>
                <template v-else>
                  <template v-if="bindLimitType === 1"> 最近{{ dayCountLimited }}天可添加车辆次数已达上限 </template>
                  <template v-else>本月可添加车辆次数已达上限</template>
                </template>
              </view>
            </template>
            <view class="f_color999" v-else>绑定的车辆数已达上限</view>
            <view v-if="((countLimited > 0 || numberLimited > 0) && surplusTimesOfMonth <= 0) || bindCarCount >= bindCarNumber" class="s_btn_lg btn_disabled">
              <template v-if="isSupportNoPwdPay && authList.length"> <text class="plusicon">+</text>添加车辆 体验无感停车</template>
              <template v-else><text class="plusicon">+</text>添加车辆</template>
            </view>
            <view v-else :data-url="pageLinkConfig.addBindCar" @click.stop="gotoPage" class="s_btn_lg">
              <template v-if="isSupportNoPwdPay && authList.length"> <text class="plusicon">+</text>添加车辆 体验无感停车</template>
              <template v-else><text class="plusicon">+</text>添加车辆</template>
            </view>
            <view v-if="isSupportNoPwdPay && authList.length" class="equitybox">
              <view class="item df-ic">
                <view class="paricon eicon1"></view>
                出场免缴费极速离场
              </view>
              <view class="item df-ic">
                <view class="paricon eicon2"></view>
                支持优惠自动使用
              </view>
            </view>
          </view>
        </view>
      </view>
      <!--固底无感停车优惠-->
      <view class="carfee" v-if="isSupportNoPwdPay && isSupportRightsPay && authList.length && deductionList.length" @click.stop="showDis">
        <image class="carfee-dc-img" src="https://i1.mallcoo.cn/sp_mall/7c24vd02-c3b7-432e-a1d9-af1fd69b0856.png"></image>
        <view class="font16 box_flex">我的无感停车优惠设置</view>
        <view class="arrow-r"></view>
      </view>
    </template>

    <!--弹框-->
    <view v-if="isShowDis" :class="'pop_wrap animated ' + (isShowDisMove ? 'fadeIn' : 'fadeOut')" @click.stop="setDis" @touchmove.stop.prevent="preventTouchMove">
      <view v-if="isShowDis_M" :class="'popcount discount_wrap animated ' + (isShowDisMove_M ? 'slideInUp' : 'slideOutDown')" @click.stop>
        <view class="ptit">无感停车使用的优惠</view>
        <scroll-view scroll-y style="max-height: 560rpx">
          <view class="discount_box">
            <view v-for="(item, index) in deductionList" :key="index" :class="'discount_item ' + (item.isSelect ? 'active' : '')" :data-index="index" @click.stop="selectDiscount">
              <text class="box_flex">{{ item.deductionTypeString }}</text>
              <view class="checkbar"></view>
            </view>
          </view>
          <view class="discount_memo">{{ deduContent }}</view>
        </scroll-view>
        <view @click.stop="bindUserDeductionTypes" class="s_btn_lg">确认</view>
      </view>
    </view>

    <!-- 底部菜单 -->
    <mc-park-tab-bar :parkId="pid" highBtnId="54"></mc-park-tab-bar>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!-- 弹框 -->
    <mc-modal ref="mcModal1">
      <view class="modal-slot-text">
        <view class="rd_tip_t font16">将解除您在本商场下绑定的<text class="fc_default">所有车辆</text>在无感停车中，使用<text class="fc_default">白条无感</text>支付的权限</view>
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
        pid: -1,
        bindCarList: [],
        bindLimitType: 0,
        bindCarNumber: 0,
        bindCarCount: 0,
        dayCountLimited: 0,
        countLimited: 0,
        numberLimited: 0,
        surplusTimesOfMonth: 0,
        bindCarCountOfDay: 0,
        isSupportNoPwdPay: false,
        isSupportRightsPay: false,
        isShow: false,
        weixinPath: '',
        weixinPathPass: '',
        weixinPointPathPass: '',
        mCOpendID: '',
        oMCOpendID: '',
        authList: [],
        curBCIndex: 0,
        isShowDis: false,
        deductionList: [],
        deduContent: '',
        firstIn: true,
        getUseRights: false,
        isShowDisValue: 0,
        isShowDis_M: false,
        isShowDisMove_M: false,
        isShowDisMove: false,
        loading: false,
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      const { pid, MCOpendID, isShowDis } = this.$Route.query

      this.pid = pid || 0
      this.isShowDisValue = isShowDis || 0
      this.oMCOpendID = MCOpendID || ''

      if (this.openMcOpenID) {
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
          addBindCar: '/v/park/bindCar/addBindCar',
        }
      },
      ...mapGetters(['mid', 'systemInfo', 'appId', 'isvAppId', 'miniOpenId', 'wxOpenId', 'domain', 'platform', 'isInsideWechat']),
    },
    methods: {
      openItem(e) {
        const { index, open } = e.currentTarget.dataset
        if (open == 0 || this.authList.length === 0) return

        this.firstIn = false
        this.bindCarList[this.curBCIndex].isOpen = false

        this.curBCIndex = index
        setTimeout(() => {
          this.bindCarList[index].isOpen = true
          this.getAuth()
        }, 200)
      },
      getClassNameAndName(auth, sname) {
        let className = ''
        let name = ''

        switch (auth) {
          case 1:
            className = 'zfbicon'
            name = sname || '支付宝'
            break

          case 2: // 微信
          case 7: // 微信支付分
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
      //查询列表
      async getBindCarList() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarInfo_min',
          data: {
            MallID: this.mid,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            const bindCarSetting = result.BindCarSetting
            let authList = []

            if (result.BindCarInfo != null) {
              this.curBCIndex = 0
              result.BindCarInfo.forEach((item) => {
                item.isOpen = false
              })
            }

            const IsSupportRightsPay = result.IsSupportRightsPay || false

            if (!(result.AuthInfos.length === 1 && result.AuthInfos[0].Auth === 3 && !IsSupportRightsPay)) {
              let wxPayPointPath = ''
              if (result.AuthInfos.some((item) => item.Auth == 7 && this.isInsideWechat)) {
                const path = await this.getWxPayPointPath()
                if (path) {
                  wxPayPointPath = path
                }
              }

              authList = result.AuthInfos.map((item) => {
                const { className, name } = this.getClassNameAndName(item.Auth, item.Name)
                return {
                  auth: item.Auth,
                  desc: item.DiscountDesc,
                  isFinish: 0,
                  className,
                  name,
                  openBtnClassName: this.getOpenBtnClassName(item.Auth),
                  wxPayPointPath: item.Auth == 7 && this.isInsideWechat ? wxPayPointPath : '',
                  weappHtml: '',
                }
              })
            }

            // 获取商场权益
            this.getOfflineDeductionTypes()

            this.bindLimitType = bindCarSetting != null ? bindCarSetting.LimitType : 0
            this.bindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 0
            this.bindCarCount = bindCarSetting != null ? bindCarSetting.BindCarCount : 0
            this.dayCountLimited = bindCarSetting != null ? bindCarSetting.DayCountLimited : 0
            this.numberLimited = bindCarSetting != null ? bindCarSetting.NumberLimited : 0
            this.countLimited = bindCarSetting != null ? bindCarSetting.CountLimited : 0
            this.surplusTimesOfMonth = bindCarSetting != null ? bindCarSetting.SurplusTimesOfMonth : 0
            this.bindCarCountOfDay = bindCarSetting != null ? bindCarSetting.CountLimited - bindCarSetting.SurplusTimesOfMonth : 0
            this.bindCarList = (result.BindCarInfo != null && result.BindCarInfo) || []
            this.isSupportNoPwdPay = result.IsSupportNoPwdPay || false
            this.isSupportRightsPay = result.IsSupportRightsPay || false
            this.isShow = true
            this.authList = authList
            this.curBCIndex = 0

            if (this.bindCarList?.length) {
              if (this.isIos) {
                this.bindCarList[0].isOpen = true
              } else {
                setTimeout(() => {
                  this.bindCarList[0].isOpen = true
                }, 350)
              }
              this.getAuth()
            }
          }
        } else {
          this.$common.showToast('加载失败')
        }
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
      gotoOpen(e) {
        const auth = e.currentTarget.dataset.auth
        const plateNo = this.bindCarList[this.curBCIndex].PlateNo
        const url = `/v/park/bindCar/bindPayer?authorDefault=${auth}&plateno=${encodeURIComponent(plateNo)}`

        switch (auth) {
          case 1:
            if (this.platform === 'mp-alipay') {
              util.gotoAliPayMiniPark({
                plateNo,
                isvAppId: this.isvAppId,
                isvCreditUrl: this.shareUrl,
              })
            } else {
              this.$common.goRoutePage({ url })
            }
            break

          case 2:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixin(true)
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
            this.showDis()
            break

          case 4:
          case 6:
            this.$common.goRoutePage({ url })
            break

          case 7:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixinPoint(true)
            } else {
              // H5非云闪付或者app环境直接跳微信小程序，通过wx-open-launch-weapp
              this.$common.goRoutePage({ url })
            }
            break

          default:
        }
      },
      getAuth() {
        if (this.authList.length === 1 && this.authList[0] == 3 && !this.isSupportRightsPay) return
        this.authList.forEach((item, index) => {
          item.isFinish = 0
          if (item.auth == 3) {
            this.getDisAuth(index)
          } else {
            this.getAuthInfo(item.auth, index)
          }
        })
      },
      getDisAuth(index) {
        // 权益停车，需要进行处理
        let isFinish = 0
        if (this.getUseRights) {
          isFinish = this.deductionList.some((item) => item.isSelect) ? 2 : 1
        }

        this.setIsFinishData(index, isFinish)
      },
      async getAuthInfo(auth, index) {
        let isFinish = 0
        const palteNo = this.bindCarList[this.curBCIndex].PlateNo

        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarAuthInfo',
          data: {
            MallID: this.mid,
            PlateNo: palteNo,
            auth: auth,
            isWxApp: this.platform === 'mp-weixin',
            OpenId: auth == 7 ? this.miniOpenId || this.wxOpenId : this.mCOpendID,
            wxappID: auth == 7 ? this.appId : '',
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d) && res.d.BindCarInfo?.length) {
            const first = res.d.BindCarInfo[0]

            if (first.PlateNo == palteNo) {
              if (first.AuthChannel == auth) {
                //查询的开通权益有返回
                isFinish = 2
              } else {
                isFinish = 1
              }
            }
          }
        } else {
          isFinish = 1
        }

        this.setIsFinishData(index, isFinish)
      },
      setIsFinishData(index, isFinish) {
        this.authList[index].isFinish = isFinish
        this.setWeappHtml(index)
      },
      setWeappHtml(index) {
        if (!this.authList[index].wxPayPointPath) {
          this.authList[index].weappHtml = ''
        } else {
          const plate_number = this.bindCarList[this.curBCIndex].PlateNo
          const plate_color = plate_number.length === 8 ? 'GREEN' : 'BLUE'
          const trade_scene = 'PARKING'
          const wxPayPointPathBase = this.authList[index].wxPayPointPath.replace('mch_id', 'mchid').replace('sub_mch_id', 'sub_mchid')
          const wxPointWeappPath = `${wxPayPointPathBase}&openid=${this.miniOpenId || this.wxOpenId}&plate_number=${plate_number}&plate_color=${plate_color}&trade_scene=${trade_scene}`
          this.authList[index].weappHtml = `
                        <wx-open-launch-weapp style="width: 100%;height: 100%; display: block;" id="launch-btn" username="gh_518c42c65952" path="${wxPointWeappPath}">
                            <script type="text/wxtag-template">
                              <button class="btn" style="width: 100%;height: 28px;padding: 30px;"></button>
                            <\/script>
                        </wx-open-launch-weapp>
                      `
        }
      },
      async gotoWeixinH5() {
        const palteNo = this.bindCarList[this.curBCIndex].PlateNo

        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixin',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            PlateNo: palteNo,
            needQueryState: true,
            isWXApp: false,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          window.location.href = res.d.WeixinPath
        }
      },
      async gotoWeixin(needQueryState) {
        const palteNo = this.bindCarList[this.curBCIndex].PlateNo

        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixin',
          data: {
            MallID: this.mid,
            OpenId: this.mCOpendID,
            PlateNo: palteNo,
            isWXApp: this.platform === 'mp-weixin',
            needQueryState,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const pathRes = res.d.WeixinPath
          const length = pathRes.split('?').length
          const wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
          this.weixinPathPass = length > 1 ? pathRes.split('?')[0] : this.wxPathDefault
          this.weixinPath = wxPath
          this.openWeixinAuth(needQueryState)
        }
      },
      openWeixinAuth(needQueryState) {
        util.gotoWxMiniPark({
          plateNo: this.bindCarList[this.curBCIndex].PlateNo,
          path: needQueryState ? this.weixinPathPass : this.wxUnAuthDefault,
          wxPath: this.weixinPath,
        })
      },
      async gotoWeixinPoint(needQueryState) {
        const palteNo = this.bindCarList[this.curBCIndex].PlateNo

        const res = await this.$axios({
          url: 'api/park/BindCar/GetBindCarWeixinPoint',
          data: {
            MallID: this.mid,
            OpenId: this.miniOpenId || this.wxOpenId,
            PlateNo: palteNo,
            isWXApp: this.platform === 'mp-weixin',
            wxappID: this.appId,
            needQueryState,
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
          plateNo: this.bindCarList[this.curBCIndex].PlateNo,
          openId: this.miniOpenId || this.wxOpenId,
          path: this.weixinPointPathPass,
          wxPath: this.weixinPath,
        })
      },
      showDis() {
        this.isShowDis = true
        this.isShowDisMove = true
        this.isShowDis_M = true
        this.isShowDisMove_M = true
      },
      setDis() {
        if (this.authList.length === 1 && this.authList[0].auth == 3) {
          const indexT = 0
          this.getDisAuth(indexT)
        }

        this.isShowDisMove_M = false
        this.isShowDisMove = false

        setTimeout(() => {
          this.isShowDis = false
          this.isShowDis_M = false
        }, 250)
      },
      //获取车场配置的权益
      async getOfflineDeductionTypes() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetOfflineOrderRecordV3',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          this.getUserDeductionTypes(res.d)
        } else {
          this.$common.showToast('获取车场权益失败')
        }
      },
      //获取用户选择的权益
      async getUserDeductionTypes(offlineDeduTypes) {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetUserDeductionTypes',
          data: {
            MallID: this.mid,
          },
        })

        if (res.m === 1) {
          const result = res.d

          if (offlineDeduTypes != null) {
            let list = []
            const { OfflineOrderRecord, OrderRecordName, DeduContent } = offlineDeduTypes

            if (OfflineOrderRecord?.length) {
              list = OfflineOrderRecord.map((item) => {
                let isSelect = false
                if (!this.$common.isNullOrEmpty(result) && result.AllowOrderRecord?.length) {
                  isSelect = result.AllowOrderRecord.some((item2) => item2 == item)
                }
                return {
                  deductionType: item,
                  deductionTypeString: OrderRecordName[item],
                  isSelect,
                }
              })
            }

            this.deductionList = list
            this.deduContent = DeduContent
          }

          this.getUseRights = true // 只有权益停车，需要进行处理

          if (this.authList.length === 1 && this.authList[0].auth == 3) {
            this.getDisAuth(0)
          }

          if (this.authList.length > 0 && this.isShowDisValue == 1) {
            this.showDis()
          }
        } else {
          this.$common.showToast('获取用户权益失败')
        }
      },
      //保存用户权益
      async bindUserDeductionTypes() {
        if (this.loading) return
        this.loading = true

        const deduTypes = this.deductionList.filter((item) => item.isSelect).map((item) => item.deductionType)

        const res = await this.$axios({
          url: 'api/park/BindCar/BindUserDeductionTypesV3',
          data: {
            MallID: this.mid,
            AllowDeductionTypes: JSON.stringify(deduTypes),
          },
        })

        this.loading = false

        if (res.m === 1) {
          this.setDis()
        }
      },
      selectDiscount(e) {
        const index = e.currentTarget.dataset.index
        this.deductionList[index].isSelect = !this.deductionList[index].isSelect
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

        const { CarInputType, PlateNo } = this.bindCarList[this.curBCIndex]

        const res = await this.$axios({
          url: 'api/park/BindCar/UnBindCar',
          data: {
            MallID: this.mid,
            CarInputType,
            PlateNo,
          },
        })

        this.loading = false

        if (res.m === 1) {
          //检查开启无感权益
          this.authList.forEach((item) => {
            // 排除3, 6，不需要进行授权取消
            if (item.isFinish == 2 && item.auth != 6 && item.auth != 3) {
              this.gotoUnauth(item.auth)
              return
            }
          })
          this.$common.goRoutePage({
            url: '/v/park/bindCar/bindCarManage',
            routeType: 'replace',
          })
        } else if (res.m === 1168) {
          this.$common.showToast('此车牌号有误，请联系管理员进行解绑')
        }
      },
      // 缴费
      gotoPayFee(e) {
        const { index } = e.currentTarget.dataset
        const { CarInputType, PlateNo } = this.bindCarList[index]
        this.$common.goRoutePage({
          url: `/v/park/index/index?plate=${encodeURIComponent(PlateNo)}&carInputType=${CarInputType}`,
          routeType: 'replaceAll',
        })
      },
      gotoUnauthTap(e) {
        const auth = e.currentTarget.dataset.auth
        this.gotoUnauth(auth)
      },
      gotoUnauth(auth) {
        switch (auth) {
          case 1:
            if (this.platform === 'mp-alipay') {
              util.gotoAliPayMiniPark({
                bindCar: false,
              })
            } else {
              this.$common.showToast('如需关闭，请在支付宝服务中设置')
            }
            break

          case 2:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixin(false)
            } else {
              this.$common.showToast('如需关闭，请在微信服务中设置')
            }
            break

          case 3:
            this.showDis()
            break

          case 4:
            this.unbindCMB()
            break

          case 6:
            this.unbindJD()
            break

          case 7:
            if (this.platform === 'mp-weixin') {
              this.gotoWeixinPoint(false)
            } else {
              this.$common.showToast('如需关闭，请在微信服务中设置')
            }
            break

          default:
        }
      },
      unbindJD() {
        //弹框提示，将解除您在本商场下绑定的所有车辆在无感停车中，使用京东免密支付的权限
        this.$showModal({
          name: 'mcModal1',
          title: '解除授权提示',
          success: (res) => {
            if (res.confirm) {
              this.cancelJdPay()
            }
          },
        })
      },
      async cancelJdPay() {
        if (this.loading) return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/BindCar/GetJDPayCancelPayment',
          data: {
            MallID: this.mid,
          },
        })

        this.loading = false

        if (res.m === 1) {
          if (res.d.Msg === 'Y') {
            this.$common.goRoutePage({
              url: '/v/park/bindCar/bindCarManage',
              routeType: 'replace',
            })
          }
        } else {
          this.$common.showToast('操作失败，请重新再试')
        }
      },
      async unbindCMB() {
        if (this.loading) return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/BindCar/UnBindCarCMB',
          data: {
            MallID: this.mid,
            PlateNo: this.bindCarList[this.curBCIndex].PlateNo,
          },
        })

        this.loading = false
        if (res.m === 1) {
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
    },
  }
</script>
<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-body {
    padding-bottom: calc(var(--safe-bottom) + 290rpx);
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
    background: $theme-color;
    color: #fff;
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
    & + .carmage-item {
      margin-top: 24rpx;
    }
    .arrow-b-wrap {
      width: 30rpx;
      height: 30rpx;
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

      .hm-tag {
        display: inline-block;
        vertical-align: top;
        font-size: 22rpx;
        color: #666;
        padding: 5rpx 10rpx;
        background: #eee;
        border-radius: 8rpx;
        margin-top: 8rpx;
      }

      .splite {
        display: inline-block;
        color: #cecece;
        transform: scale(0.8);
        margin: 0 10rpx;
      }
      .topaybtn {
        border-radius: 28rpx;
        width: 120rpx;
        height: 48rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 22rpx;
        color: $theme-color;
        background: rgba-theme-color(0.2);
        margin-left: auto;
        margin-right: 16rpx;
        & + .untiedbtn {
          margin-left: 0;
        }
      }
      .untiedbtn {
        border: 2rpx #ccc solid;
        border-radius: 28rpx;
        width: 120rpx;
        height: 48rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 22rpx;
        color: #999;
        margin-left: auto;
      }
    }
    .arrow-b {
      display: block;
      transform: translate(0, -50%);
      width: 20rpx;
      height: 20rpx;
      border: 0;
      border-top: 1rpx #999 solid;
      border-right: 1rpx #999 solid;
      transform: rotate(135deg);
    }
    .con {
      position: relative;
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
        .nocur .btext {
          opacity: 0.3;
          filter: grayscale(100%);
        }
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
          color: $level1-font-color;
          font-size: 32rpx;
          font-weight: bold;
        }
        .equaitybox {
          display: flex;
          align-items: center;
          .item {
            font-size: 20rpx;
            color: $level2-font-color;
            &:not(:first-child) {
              margin-left: 32rpx;
            }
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
        line-height: 53rpx;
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
    position: fixed;
    left: 24rpx;
    right: 24rpx;
    bottom: calc(122rpx + var(--safe-bottom));
    z-index: 2;
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 40rpx 24rpx;
    background-color: #fff;
    border: 1rpx #f4f4f4 solid;
    border-radius: 16rpx;
    .carfee-dc-img {
      width: 30rpx;
      height: 32rpx;
      margin-right: 16rpx;
    }
    .arrow-r {
      border-color: #999;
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
      font-size: 22rpx;
      &:nth-child(1) {
        margin-right: 48rpx;
      }
    }
  }

  .nobindcar {
    .hd {
      overflow: hidden;
      text-align: center;
      color: $level2-font-color;
      .pic {
        display: block;
        width: 127rpx;
        height: 104rpx;
        margin: 240rpx auto 32rpx;
      }
    }
    .con {
      margin-top: 120rpx;
      padding: 0 32rpx;
      text-align: center;
      .s_btn_lg {
        margin: 24rpx auto 44rpx;
        font-weight: bold;
        .plusicon {
          display: inline-block;
          vertical-align: top;
          margin-right: 16rpx;
          font-size: 60rpx;
          line-height: 1.5;
        }
      }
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
</style>
