<template>
  <view>
    <!-- 券码弹窗 -->
    <view @click.stop="cancelCopy" class="quan-modal" :style="marginTop ? 'margin-top:' + marginTop + 'px' : ''" v-if="!hiddenQuanModal" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="quan-modal-inner">
        <!-- 内容部分 -->
        <view class="modal-swiper-container">
          <view :class="'swiper-tips ' + (hiddenTip ? 'swiper-tips-opacity0' : '')" v-if="quanCodeData.GetInfoGroupCouponList.length > 1">
            <view class="icon-switch"></view>
            向左滑动使用更多券
          </view>
          <view class="swipder-paging" v-if="quanCodeData.GetInfoGroupCouponList.length > 1">
            <text>{{ currentItemIdx + 1 }}</text>
            /
            <text>{{ quanCodeData.GetInfoGroupCouponList.length }}</text>
          </view>

          <swiper
            :current="currentIdx"
            class="modal-swiper"
            @change="swiperChange"
            :circular="true"
            :previous-margin="platform === 'mp-alipay' ? '53rpx' : '106rpx'"
            :next-margin="platform === 'mp-alipay' ? '53rpx' : '106rpx'"
            duration="300"
            easing-function="easeOutCubic"
          >
            <swiper-item v-for="(item, index) in quanCodeData.GetInfoGroupCouponList" :key="index" :class="'modal-swiper-item ' + (currentItemIdx == index ? 'modal-swiper-item--active' : '')">
              <view :class="'modal-content ' + (quanCodeData.isShowVCode ? '' : 'nV-modal-content')">
                <!-- title -->
                <view :class="'modal-title  ' + (quanCodeData.isShowRight || quanCodeData.isSupportMulti ? 'pdr-c' : '')">
                  <view class="cinner">
                    <view class="cinner-con">
                      <view class="left_inner">
                        <view class="pics">
                          <view
                            v-for="(itemImg, index2) in quanCodeData.LogoList"
                            :key="index2"
                            style="width: 60rpx; height: 60rpx"
                            :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (quanCodeData.LogoList.length == 1 ? 'pics-only' : '')"
                          >
                            <image :src="itemImg.url"></image>
                          </view>
                        </view>
                      </view>
                      <view class="inner">
                        <view class="event_title" v-if="quanCodeData.Name">{{ quanCodeData.Name }}</view>
                        <view class="event_sub" v-if="quanCodeData.Subtitle">{{ quanCodeData.Subtitle }}</view>
                      </view>
                      <view class="right_inner_wrap" v-if="quanCodeData.isShowRight || quanCodeData.isSupportMulti">
                        <view class="right_inner" v-if="quanCodeData.isShowRight">
                          <view class="tit">{{ quanCodeData.text }}</view>
                          <view class="val">{{ quanCodeData.unit }}</view>
                        </view>
                        <view class="right_inner_txt" v-if="quanCodeData.isSupportMulti">多商户适用</view>
                      </view>
                    </view>
                  </view>
                </view>
                <!-- body -->
                <view :class="'modal-body ' + (quanCodeData.isShowVCode ? '' : 'nV-modal-body')">
                  <!-- 未绑定手机号 -->
                  <view v-if="!isBindPhone" class="no-login">
                    <view class="status">
                      <view class="icon icon-phone"></view>
                      <view class="txt-no">
                        <view>尚未绑定手机号</view>
                        <view>绑定后用券</view>
                      </view>
                    </view>
                    <view class="bindtel-btn" @click.stop="bindPhone">绑定手机号</view>
                  </view>
                  <!-- 已绑定手机号 -->
                  <template v-else>
                    <!-- 该券开启了券核销依据定位限制核销范围功能 并且 用户未授权获取地理位置 -->
                    <view v-if="quanCodeData.IsUseDist && showTypeLimit === 1" class="no-login">
                      <view class="status">
                        <view class="icon icon-location"></view>
                        <view class="txt-no">
                          <view>尚未开启手机定位</view>
                          <view>请开启后使用券</view>
                        </view>
                      </view>
                      <!-- #ifdef MP-WEIXIN -->
                      <button class="bindtel-btn" open-type="openSetting">去开启定位</button>
                      <!-- #endif -->
                      <!-- #ifndef MP-WEIXIN -->
                      <view class="bindtel-btn" @click.stop="limitUseByLocation">去开启定位</view>
                      <!-- #endif -->
                    </view>
                    <!-- 该券开启了券核销依据定位限制核销范围功能 并且 距离校验不通过 -->
                    <view v-if="quanCodeData.IsUseDist && showTypeLimit === 2 && !item.checkPass" class="no-login">
                      <view class="status">
                        <view class="icon icon-location"></view>
                        <view class="txt-no">
                          <view>您当前未在商场内，无法使用</view>
                          <view>请到场后使用</view>
                        </view>
                      </view>
                    </view>
                    <!-- 该券未开启券核销依据定位限制核销范围功能 或者 开启了限制功能但是距离校验通过 -->
                    <template v-if="!quanCodeData.IsUseDist || (quanCodeData.IsUseDist && showTypeLimit === 2 && item.checkPass)">
                      <!-- 二维码/一维码使用方式 -->
                      <view v-if="quanCodeData.isShowVCode" :class="'ercode-inner ' + (item.IsPwdForVerify || item.IsParkCoupon ? 'has-command' : '')">
                        <!-- 二维码 -->
                        <view class="ercode-type1" v-if="quanCodeData.ShowType == 1 || quanCodeData.ShowType == 4">
                          <image class="img" :src="item.ercodeUrl"></image>
                        </view>
                        <!-- 一维码 -->
                        <view class="ercode-type2" v-else-if="quanCodeData.ShowType == 2 || quanCodeData.ShowType == 3">
                          <image class="img" :src="item.ercodeUrl"></image>
                        </view>
                        <view class="status-mask" v-if="item.showStatusMask">
                          <view class="status" v-if="item.showStatus == 1">
                            <icon type="success" size="65" color="#45bb44"></icon>
                            <view class="txt c_suc">使用成功</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 9">
                            <icon type="success" size="65" color="#45bb44"></icon>
                            <view class="txt c_suc">已使用</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 2">
                            <view class="icon icon-time"></view>
                            <view class="txt c_normal">已过期</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 3">
                            <view class="icon icon-time"></view>
                            <view class="txt c_normal" style="color: #444">当前不在该券可用时间段</view>
                            <view class="detail" style="font-size: 24rpx">
                              {{ item.PartTimeWeek }}<text v-if="!(item.PartTimeDate && item.PartTimeDate.length)">时间段可用</text>
                            </view>
                            <view class="part-time">
                              <text class="time-item" v-for="(t, i) in item.PartTimeDate" :key="i">{{ t }}</text>
                            </view>
                          </view>
                          <view class="status" v-if="item.showStatus == 5">
                            <view class="icon icon-void"></view>
                            <view class="txt c_normal">已作废</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 4">
                            <view class="icon icon-frozen"></view>
                            <view class="txt c_normal">已冻结</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 6">
                            <view class="icon icon-noeffect"></view>
                            <view class="txt c_normal">尚未生效</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 7">
                            <icon type="warn" size="65" color="#fe6161"></icon>
                            <view class="txt c_fail">验证失败</view>
                            <view class="detail">{{ item.failReson }}</view>
                            <view class="count-time">{{ sec }}s 关闭</view>
                          </view>
                          <view class="status" v-if="item.showStatus == 8">
                            <view class="icon icon-verify"></view>
                            <view class="txt cur">正在验证中…</view>
                          </view>
                        </view>
                      </view>
                      <!-- 券唯一ID - 可使用展示 -->
                      <view v-if="quanCodeData.isShowVCode && item.UseState == 3 && item.State == 3" @click.stop="preventTouchMove" class="card-no" @longtap="showCopyBtn">
                        {{ item.VCodeShow }}
                        <view v-if="!item.hiddenCopyBtn" class="card-copy-btn" @click="copyVcode" :data-code="item.VCode"> 复制券码 </view>
                      </view>
                      <!-- 券唯一ID - 不可使用展示 -->
                      <view class="card-no del-line disabled" v-if="quanCodeData.isShowVCode && (item.UseState == 2 || item.UseState == 1 || item.UseState == 5 || (item.UseState == 3 && item.State != 3))">
                        {{ item.VCodeShow }}
                      </view>
                      <!-- 口令核销 -->
                      <view v-if="item.IsPwdForVerify && !item.IsParkCoupon" :class="'command-frame ' + (item.active ? 'active' : '')">
                        <input type="text" class="command-input" placeholder-class="place-holder" :value="item.commandVal" :data-index="index" placeholder="请向商场服务人员询问口令" @input="commandInput" />
                        <button :data-index="index" @click.stop="cfCode" class="command-btn" v-if="item.active" hover-class="none">确认</button>
                      </view>
                      <!-- 按钮跳转去相应页面核销 -->
                      <template v-if="item.UseState == 3 && item.State == 3">
                        <view class="btn-wrap">
                          <view v-if="item.JumpButton && item.JumpButton.Show" class="gopark-btn" @click.stop="gotoPage" :data-url="item.JumpButton.Url">
                            {{ item.JumpButton.Name }}
                          </view>
                          <view class="tip-btn" v-if="quanCodeData.OperationTips != null">
                            <mc-richtext :text="quanCodeData.OperationTips"></mc-richtext>
                          </view>
                        </view>
                      </template>
                    </template>
                  </template>
                </view>
                <!-- footer -->
                <view class="modal-footer">
                  <view class="useful-date" v-if="item.ValidityPeriod">有效期 {{ item.ValidityPeriod }}</view>
                  <view class="expire-date" v-if="item.State == 3 && item.UseState == 1">
                    <view>已于{{ item.OperatorTime }}使用</view>
                  </view>
                  <view class="expire-date" v-if="item.UseState == 2">
                    <view>已于{{ item.OverdueTime }}过期</view>
                  </view>
                  <view class="expire-date cur" v-if="item.State == 3 && item.UseState == 3 && (item.ValidityPeriodNear || item.IsPartTimeUse)">{{ item.ValidityPeriodNear }} {{ item.IsPartTimeUse ? '部分时段可用' : '' }}</view>
                </view>
              </view>
            </swiper-item>
          </swiper>
        </view>
        <!-- 关闭按钮 -->
        <view class="uiconfont uicon-close" @click.stop="closePop"></view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapState, mapGetters } from 'vuex'
  export default {
    components: {},
    props: {},
    data() {
      return {
        // 验证蒙层相关
        timer_i: null, // 定时器
        secDef: 3, // 定时器默认关闭秒数
        sec: 3, // 倒计时秒数

        // 是否绑定了手机号
        isBindPhone: false,
        couponBindMobileShowDataContent: {},

        // 券码弹窗数据
        quanCodeData: {
          GetInfoGroupCouponList: [],
          LogoList: [],
          Name: '',
          Subtitle: '',
          text: '',
          unit: '',
          isShowRight: false,
          isSupportMulti: false,
          ShowType: 0,
          isShowVCode: false,
          UseButton: '',
          OperationTips: '',
        },
        // 是否隐藏券码弹窗
        hiddenQuanModal: true,
        // 券码弹窗中当前处理的数据的索引
        currentItemIdx: 0,
        // 券码弹窗中当前处理的滚动屏幕的索引
        currentIdx: 0,
        // 是否隐藏券码弹窗tips
        hiddenTip: false,
        // 券显示类型控制 1：显示用户未授权获取地理位置 2：显示用户授权了获取地理位置
        showTypeLimit: null,

        //是否点击了口令核销确定按钮 防止点击过快连续触发
        isClick: false,
        // 口令核销参数
        type: 3,
      }
    },
    computed: {
      ...mapGetters(['platform', 'mid', 'domain']),
      ...mapState({
        // 首页基础路径
        home_mDomain: (state) => `${state.base.envConfig.domain}a/home`,
      }),
      // 券码弹窗样式控制
      marginTop() {
        return this.navigationBarHeight / 2
      },
      // 是否显示了券码弹窗
      isShowModal() {
        return !this.hiddenQuanModal
      },
    },
    watch: {
      isShowModal: {
        handler(val) {
          this.$emit('handleIsShowModal', val)
        },
        immediate: true,
        deep: true,
      },
    },
    created() {
      this.CheckMobileAuth()
    },
    beforeMount() {
      if (this.timer_i) {
        clearInterval(this.timer_i)
      }
    },
    mounted() {
      if (this.timer_i) {
        clearInterval(this.timer_i)
      }
    },
    destroyed() {
      if (this.timer_i) {
        clearInterval(this.timer_i)
      }
    },
    methods: {
      /**
       * 检查当前登录用户是否绑定了手机号
       */
      async CheckMobileAuth() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/CheckMobileAuth`,
          data: {
            MallID: this.mid,
          },
        })
        if (res) {
          this.isBindPhone = res.d
        }
      },

      // 获取券码弹窗信息
      async GetPopInfo(ruleno, businessIDList) {
        if (this.isShowCodePop) {
          return
        }
        this.isShowCodePop = true
        uni.showLoading({
          title: '',
          mask: true,
        })
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponInfo/GetInfoGroup`,
          data: {
            MallID: this.mid,
            RuleNo: ruleno,
            BusinessIDList: businessIDList,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          let result = {}

          if (res.d) {
            const list = res.d
            result = list.length > 0 ? list[0] : {}
          }

          this.openCodePop(result)
        }
        if (err) {
          this.openCodePop()
        }
      },

      // 打开券码弹窗
      openCodePop(res) {
        uni.hideLoading()
        this.isShowCodePop = false

        if (res == undefined) {
          return
        }

        const isEchoss = res.IsAllApplyBusiness || (res.ApplyChannelList != null && res.ApplyChannelList.length > 0 && this.inArray(res.ApplyChannelList, 25))
        res.isEchoss = isEchoss

        // 是否显示二维码/一维码&码唯一ID
        res.isShowVCode = res.ShowType == 1 || res.ShowType == 2 || res.ShowType == 3 || res.ShowType == 4

        // 商户logo处理
        res.LogoList = this.GetLogo(res)

        // 码数组数据集中处理
        res.GetInfoGroupCouponList.forEach((item) => {
          if (res.ShowType == 1 || res.ShowType == 4) {
            // 生成二维码
            const size = this.$common.rpx2px(372)
            item.ercodeUrl = `${this.home_mDomain}/service/CreateQrCode?code=${item.VCode}&w=${size}&h=${size}`
          } else if (res.ShowType == 2 || res.ShowType == 3) {
            // 生成一维码
            if (item.VCode > 29) {
              item.ercodeUrl = `${this.home_mDomain}/service/CreateBarCode?code=${item.VCode}&w=540&h=178`
            } else {
              item.ercodeUrl = `${this.home_mDomain}/service/CreateBarCode?code=${item.VCode}&w=460&h=152`
            }
          }
          // 码唯一ID格式化
          item.VCodeShow = this.formatVCode(item.VCode)
          // 默认隐藏复制券码按钮
          item.hiddenCopyBtn = true
          // 是否支持口令核销
          item.IsPwdForVerify = res.IsPwdForVerify || false
          // 是否是部分时段使用
          item.IsPartTimeUse = res.IsPartTimeUse || false
          // 是否是车场券
          item.IsParkCoupon = res.Type == 5
          if (item.State == 3) {
            // 尚未生效
            var now = new Date(item.ServerTime)
            var enableTime = new Date(item.EnableTime)
            if (now < enableTime) {
              item.showStatus = 6
              item.showStatusMask = true
              item.IsPwdForVerify = false
              item.IsParkCoupon = false
            } else {
              // 不在可用时段
              // 非入场券下逻辑 PartTimeList为空一定是入场券
              if (item.PartTimeList && item.PartTimeList.length) {
                let isEnableTime = true
                const week = now.getDay() || 7
                const isExistEnableWeek = item.PartTimeList.some((jtem) => {
                  return jtem === week
                })
                if (!isExistEnableWeek) {
                  // 不在可用星期内
                  isEnableTime = false
                } else {
                  const currDayIsExsitTimeControl = item.DPTList.filter((jtem) => {
                    return jtem.Week === week
                  })
                  // 在可用星期内看看当天是否有具体时间段控制
                  if (currDayIsExsitTimeControl.length) {
                    // 判断当前时间是否不在任何一个时间段内
                    const isNotInAllTimeRange = currDayIsExsitTimeControl.reduce((acc, current) => {
                      return acc && !this.isTimeInRange(item.ServerTime, current.TimeBegin, current.TimeEnd)
                    }, true)
                    if (isNotInAllTimeRange) {
                      isEnableTime = false
                    }
                  }
                }
                if (!isEnableTime) {
                  item.showStatus = 3
                  item.showStatusMask = true
                  item.IsPwdForVerify = false
                  item.IsParkCoupon = false
                  // 格式化接口返回的可用时间段字段为UI设计格式
                  try {
                    const arr = item.PartTimeDesc.split('  ')
                    item.PartTimeWeek = arr[0]
                    item.PartTimeDate =
                      arr.slice(1).map((part) => {
                        return part.replace(/、/g, '').replace(/ /g, '')
                      }) || []
                  } catch (error) {}
                }
              }
            }
          } else if (item.State == 2 && item.UseState == 3) {
            // 已冻结
            item.showStatus = 4
            item.showStatusMask = true
            item.IsPwdForVerify = false
            item.IsParkCoupon = false
          }
          if (item.UseState == 1) {
            // 已使用
            item.IsPwdForVerify = false
            item.IsParkCoupon = false
            if (item.State == 3) {
              item.showStatus = 9
              item.showStatusMask = true
            }
          } else if (item.UseState == 2) {
            // 已过期
            item.showStatus = 2
            item.showStatusMask = true
            item.IsPwdForVerify = false
            item.IsParkCoupon = false
          } else if (item.UseState == 5) {
            // 已作废
            item.showStatus = 5
            item.showStatusMask = true
            item.IsPwdForVerify = false
            item.IsParkCoupon = false
          }
        })

        // 特定券类型添加描述字段
        const descObj = this.GetRightDesc(res)
        res.isSupportMulti = descObj.isSupportMulti
        res.isShowRight = descObj.isShowRight
        res.text = descObj.text
        res.unit = descObj.unit
        res.toastType = 2

        this.quanCodeData = res
        this.hiddenQuanModal = false
        this.currentItemIdx = 0
        this.hiddenTip = false
        // 券核销依据定位限制核销范围
        if (res.IsUseDist) {
          // showTypeLimit置为null
          this.showTypeLimit = null
          this.limitUseByLocation()
        }
      },

      // 判断数组中是否包含某个值
      inArray(array, obj) {
        for (let i = 0; i < array.length; i++) {
          if (array[i] == obj) {
            //如果要求数据类型也一致，这里可使用恒等号===
            return true
          }
        }

        return false
      },

      /**
       * 判断指定日期时间是否在某个时间段内
       * @param {string} dateString 日期时间字符串，如 '2019-04-30 15:38:27'
       * @param {string} startTime 开始时间，如 '15:38:26'
       * @param {string} endTime 结束时间，如 '15:38:28'
       * @returns {boolean}
       */
      isTimeInRange(dateString, startTime, endTime) {
        const date = new Date(dateString)
        const dateStart = new Date(date)
        const dateEnd = new Date(date)

        const [startHours, startMinutes, startSeconds] = startTime.split(':').map(Number)
        const [endHours, endMinutes, endSeconds] = endTime.split(':').map(Number)

        dateStart.setHours(startHours, startMinutes, startSeconds)
        dateEnd.setHours(endHours, endMinutes, endSeconds)

        return date >= dateStart && date <= dateEnd
      },

      // 获取商户logo
      GetLogo(item) {
        item.JoinShopList = item.JoinShopList || []
        const w = 72
        const h = w
        const LogoList = []
        const defImg = item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png'
        if (item.Type != 5) {
          if (item.Verification == 2 || (item.Verification == 3 && (item.JoinShopList == undefined || item.JoinShopList == null || item.JoinShopList.length > 1))) {
            const imgUrl = item.MallLogo || defImg
            LogoList[0] = {
              url: this.$common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
              isDefaultPics: true,
            }
          } else {
            const imgUrl = (item.JoinShopList.length > 0 && item.JoinShopList[0].Logo) || defImg
            LogoList[0] = {
              url: this.$common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
              isDefaultPics: true,
            }
          }
        } else {
          LogoList[0] = {
            url: defImg,
            isDefaultPics: true,
          }
        }

        return LogoList
      },

      // 码格式化
      formatVCode(str) {
        return str.replace(/\s/g, '').replace(/(.{4})/g, '$1 ')
      },

      // 特定券类型添加描述字段
      GetRightDesc(item) {
        let text = ''
        let unit = ''

        if (item.Type === 1 || item.Type === 2 || item.Type === 5) {
          switch (item.Type) {
            case 1:
              text = item.ReduceMoney
              unit = '元'
              break

            case 2:
              text = item.DiscountAmount
              unit = '折'
              break

            case 5:
              if (item.InsteadMoney > 0) {
                unit = '元'
                text = item.InsteadMoney
              } else if (item.InsteadTime > 0) {
                text = item.InsteadTime % 30 === 0 ? (item.InsteadTime % 60 === 0 ? (item.InsteadTime / 60.0).toFixed(0) : (item.InsteadTime / 60.0).toFixed(1)) : item.InsteadTime
                unit = item.InsteadTime % 30 === 0 ? '小时' : '分钟'
              }

              break
          }
        }

        return {
          isSupportMulti: item.Verification == 3 && item.JoinShopList !== undefined && item.JoinShopList !== null && item.JoinShopList.length > 1,
          isShowRight: !this.$common.isNullOrEmpty(text),
          text: text,
          unit: unit,
        }
      },

      // 券核销依据定位限制核销范围
      limitUseByLocation() {
        this.$common.getLocation({
          compFunc: (res) => {
            console.log('getLocation  1', res)
            if (res.longitude && res.latitude) {
              this.limitUseByLocationCheck(res)
            } else {
              this.showTypeLimit = 1 // 显示用户未授权获取地理位置
              uni.showToast({
                title: '请开启定位，并于一分钟后重试',
                icon: 'none',
                duration: 2000,
              })
            }
          },
        })
      },

      // 券核销依据定位限制核销范围 - 根据距离校验逻辑
      async limitUseByLocationCheck(userLocation) {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponCheck/CheckUseDist`,
          data: {
            MallID: this.mid,
            Loc: {
              Longitude: userLocation.longitude,
              Latitude: userLocation.latitude,
            },
            VCodeList: this.quanCodeData.GetInfoGroupCouponList.map((item) => {
              return item.VCode
            }),
          },
        })
        if (res.d) {
          this.showTypeLimit = 2 // 显示用户授权了获取地理位置
          this.quanCodeData.GetInfoGroupCouponList.forEach((item) => {
            res.d.CheckUseDistList.forEach((jtem) => {
              if (item.VCode === jtem.VCode) {
                item.checkPass = jtem.CheckOK
              }
            })
          })
          this.quanCodeData = Object.assign({}, this.quanCodeData)
        }
      },

      // 券码弹窗swiper切换
      swiperChange(e) {
        if (!this.hiddenTip) {
          this.hiddenTip = true
        }
        this.currentItemIdx = e.detail.current
      },

      // 关闭券码弹窗
      closePop() {
        this.quanCodeData = {}
        this.hiddenQuanModal = true
        this.currentItemIdx = 0
        this.currentIdx = 0
      },

      // 长按券码显示复制券码按钮
      showCopyBtn() {
        this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx].hiddenCopyBtn = false
        this.quanCodeData = Object.assign({}, this.quanCodeData)
      },

      // 点击复制券码按钮
      copyVcode(e) {
        this.$common.setClipboardData(e.currentTarget.dataset.code).then(() => {
          this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx].hiddenCopyBtn = true
          this.quanCodeData = Object.assign({}, this.quanCodeData)
        })
      },

      // 点击其他区域隐藏复制券码按钮
      cancelCopy(e) {
        this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx].hiddenCopyBtn = true
        this.quanCodeData = Object.assign({}, this.quanCodeData)
      },

      // 口令核销输入框输入
      commandInput(e) {
        const idx = e.currentTarget.dataset.index
        const Tempdata = this.quanCodeData
        const val = e.detail.value
        Tempdata.GetInfoGroupCouponList.forEach((item, index) => {
          if (index == idx) {
            if (val != '') {
              Tempdata.GetInfoGroupCouponList[index].active = true
            } else {
              Tempdata.GetInfoGroupCouponList[index].active = false
            }
            Tempdata.GetInfoGroupCouponList[index].commandVal = val
          }
        })
        this.quanCodeData = Object.assign({}, Tempdata)
      },

      // 点击口令核销确定按钮
      cfCode(e) {
        const index = e.currentTarget.dataset.index
        const Tempdata = this.quanCodeData
        const commandVal = Tempdata.GetInfoGroupCouponList[index].commandVal
        const active = Tempdata.GetInfoGroupCouponList[index].active

        if (commandVal == '' || !active) {
          return
        }

        const vcode = Tempdata.GetInfoGroupCouponList[index].VCode
        this.PwdForVerify(vcode, commandVal)
      },

      // 口令核销执行逻辑
      async PwdForVerify(vcode, commandVal) {
        if (this.isClick) {
          return
        }
        this.isClick = true
        this.maskStatusChage(true, 8)

        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/PasswordVerification`,
          data: {
            vcode: vcode,
            pwd: commandVal,
            mallID: this.mid,
            ChangeChannel: this.type,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          this.isClick = false

          if (res != null) {
            //核销成功
            this.maskStatusChage(true, 1)
            this.$common.showToast('核销成功')
          }
        }
        if (err) {
          this.isClick = false
          let failReson = ''

          if (err == undefined && err.m == undefined) {
            failReson = '核销失败'
            this.maskStatusChage(true, 7, failReson)
            return
          }

          const pageUrl = encodeURIComponent(this.$Route.fullPath)

          switch (err.m) {
            //判断是否启用啦口令核销功能，而手机没有通过验证
            case 29:
              //跳转到登录页面
              this.$common.goAuthPage({ url: pageUrl })
              return

            case 634:
              failReson = '口令核销功能已关闭'
              break

            default:
              failReson = err.e
              break
          }

          this.maskStatusChage(true, 7, failReson)
        }
      },

      // 验证蒙层状态控制
      maskStatusChage(showStatusMask, showStatus, failReson) {
        this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx]['showStatusMask'] = showStatusMask || false
        this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx]['showStatus'] = showStatus || 0
        this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx]['failReson'] = failReson || ''

        if (showStatus == 1) {
          this.quanCodeData.GetInfoGroupCouponList[this.currentItemIdx]['IsPwdForVerify'] = false
        }

        this.quanCodeData = Object.assign({}, this.quanCodeData)

        if (showStatusMask && showStatus == 7) {
          if (this.timer_i) {
            clearInterval(this.timer_i)
          }

          let i = this.secDef - 1
          this.timer_i = setInterval(() => {
            if (i == 0) {
              clearInterval(this.timer_i)
              this.maskStatusChage(false)

              this.sec = this.secDef
              return
            }

            this.sec = i
            i -= 1
          }, 1000)
        }
      },

      // 点击绑定手机号按钮
      bindPhone(e) {
        this.closePop()
        const pages = getCurrentPages() // 获取当前页面栈
        const currentPage = pages[pages.length - 1] // 获取当前页面实例
        const url = currentPage.route
        this.$common.goRoutePage({
          url: this.domain + 'a/user/' + this.mid + '/bindmobile?isCouponBindMobile=true&redirectUrl=' + encodeURIComponent(url),
        })
      },

      // 关闭绑定手机号弹框并更新手机号绑定状态
      closeBindMobile() {
        this.CheckMobileAuth()
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import 'coupon.scss';
  .place-holder {
    color: $placeholder-color;
    font-weight: normal;
  }

  .uicon-close {
    display: block;
    width: 80rpx;
    margin: 70rpx auto 0;
    font-size: 80rpx;
    color: $white;
  }

  .cur {
    color: $theme-color !important;
  }
  .c_fail {
    color: #fe6161;
  }
  .c_suc {
    color: #45bb44;
  }
  .c_normal {
    color: $gray-300;
  }

  // 券码弹窗
  @keyframes rotation_animate {
    from {
      transform: rotate(0deg);
    }
    to {
      transform: rotate(360deg);
    }
  }
  .quan-modal {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    width: 100%;
    height: 100%;
    z-index: 88881;
    background-color: rgba(0, 0, 0, 0.6);
    @at-root .quan-modal-inner {
      position: absolute;
      top: 50%;
      left: 50%;
      transform: translate(-50%, -50%);
      width: 100%;
      .swiper-tips {
        opacity: 1;
        transition: all 0.5s ease-out;
        &.swiper-tips-opacity0 {
          opacity: 0;
        }
        .icon-switch {
          display: inline-block;
          vertical-align: middle;
          width: 34rpx;
          height: 20rpx;
          margin-right: 10rpx;
          background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADUAAAAgCAMAAACFI8BqAAAAM1BMVEUAAAD///////////////////////////////////////////////////////////////+3leKCAAAAEHRSTlMAP/Aw0BBgoJ/g38CQb1AgrwnN6gAAAHdJREFUOMu91DkOwDAIBEACvnI5/P+1UUzhIo2h2O1HSAiWFtIOIXeaKrvZpRpgRQfrIaYFwzYe7HYyMdZALIVYNpYyhp2TPdt6bNp3y6zusJAGwjjFQuLexi6hzbtQQiExVJ2fgkGzAUJtg0LcEY1N1ZCb/e71BQG6FvIlKkCjAAAAAElFTkSuQmCC');
          background-repeat: no-repeat;
          background-size: 34rpx;
        }
      }
      .swiper-tips {
        display: flex;
        align-items: center;
        justify-content: center;
        top: 23rpx;
      }
      .swipder-paging {
        bottom: 30rpx;
      }
      .swiper-tips,
      .swipder-paging {
        position: absolute;
        left: 0;
        width: 100%;
        font-size: $h4-font-size;
        color: $white;
        text-align: center;
      }
      .modal-swiper-container {
        position: relative;
      }
      .modal-swiper {
        position: relative;
        width: 100%;
        height: 930rpx;
        margin: 0 auto;
        .modal-swiper-item {
          display: flex;
          align-items: center;
          // padding-top: 90rpx;
          // padding-bottom: 102rpx;
          box-sizing: border-box;
          &:not(.modal-swiper-item--active) {
            .modal-content {
              transform: scale(0.93);
              opacity: 0.6;
              transition: all 0.1s ease-in;
            }
          }
          &.modal-swiper-item--active {
            .modal-content {
              transform: scale(1);
              transition: all 0.3s ease-in;
            }
          }
        }
        .modal-content {
          position: relative;
          width: 536rpx;
          background-color: $block-bg-white;
          border-radius: 32rpx;
          overflow: hidden;
        }
      }
      .modal-title {
        position: relative;
        padding: 0 $padlr_normal;
        .event_title {
          font-size: $h5-font-size !important;
          padding-right: 0 !important;
          font-weight: bold;
        }
        .event_sub {
          line-height: unset;
          font-size: $font-size-base !important;
        }
      }
      .pdr-c {
        padding-right: 0 !important;
      }
      .modal-body {
        padding: 0 $padlr_normal;
      }
      .modal-footer {
        padding-top: 38rpx;
        padding-bottom: 32rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        flex-direction: column;
        .useful-date {
          font-size: 20rpx;
          color: $gray-300;
        }
        .expire-date {
          font-size: 20rpx;
          color: $gray-300;
          margin-top: 16rpx;
        }
      }
      .card-no {
        position: relative;
        padding: 24rpx 0;
        font-size: $h1-font-size;
        text-align: center;
        color: $gray-500;
        word-break: break-all;
        &.del-line {
          text-decoration: line-through;
        }
        &.disabled {
          color: $gray-300;
        }
        &.card-no--long {
          font-size: $h5-font-size;
        }
        .card-copy-btn {
          position: absolute;
          bottom: 100%;
          left: 50%;
          transform: translateX(-50%);
          font-size: 29rpx;
          color: $white;
          background: rgba(0, 0, 0, 0.8);
          padding: 10rpx 20rpx;
          border-radius: 30rpx;
          &::after {
            content: '';
            width: 0;
            height: 0;
            position: absolute;
            left: 50%;
            top: 100%;
            transform: translateX(-50%);
            border-style: solid;
            border-width: 8rpx;
            border-top-color: rgba(0, 0, 0, 0.8);
            border-left-color: transparent;
            border-right-color: transparent;
          }
        }
      }
      .status {
        text-align: center;
        .txt-no {
          font-size: $h4-font-size;
          color: $gray-500;
          margin-top: 16rpx;
          line-height: 1.4;
        }
        .txt {
          margin-top: 16rpx;
          font-size: $h4-font-size;
          word-break: break-all;
        }
        .detail {
          margin-top: 12rpx;
          font-size: $h4-font-size;
          color: $gray-400;
          word-break: break-all;
          line-height: 32rpx;
          max-height: 64rpx;
          overflow: hidden;
          text-overflow: ellipsis;
          display: -webkit-box;
          -webkit-box-orient: vertical;
          -webkit-line-clamp: 2;
        }
        .count-time {
          font-size: $h4-font-size;
          color: $gray-300;
          padding: 10rpx 0 20rpx;
        }
        .part-time {
          margin-top: 12rpx;
          font-size: 24rpx;
          color: #666;
          display: flex;
          flex-wrap: wrap;
          justify-content: center;
          padding: 0 18rpx;
          .time-item:not(:last-child)::after {
            content: '；';
          }
          .time-item:last-child::after {
            content: ' 时间段内可用';
          }
        }
        .icon {
          display: inline-block;
          vertical-align: middle;
          width: 130rpx;
          height: 130rpx;
          background-repeat: no-repeat;
          background-size: 130rpx;
          &.icon-phone {
            background-image: url('https://i1.mallcoo.cn/sp_mall/75u3r6c6-5351-4968-8f58-5e6643e64a5f.png');
          }
          &.icon-location {
            background-image: url('https://i1.mallcoo.cn/sp_mall/67z7s387-55fe-4e8d-ad1a-682b390ee20a.png');
          }
          &.icon-verify {
            background-image: url('https://i1.mallcoo.cn/sp_mall/78u6r62b-6a34-42a0-881c-1dcbcffa2abb.png');
            width: 110rpx;
            height: 120rpx;
            background-size: 110rpx;
            transform: rotate(360deg);
            animation: rotation_animate 1.2s linear infinite;
          }
          &.icon-time {
            background-image: url('https://i1.mallcoo.cn/sp_mall/75uer96b-0b86-47b0-85d9-afb05ff3fd76.png');
          }
          &.icon-void {
            background-image: url('https://i1.mallcoo.cn/sp_mall/77u9r69c-d27f-446f-8715-069a17381e31.png');
          }
          &.icon-frozen {
            background-image: url('https://i1.mallcoo.cn/sp_mall/71u7r893-1954-4218-97fd-f0be644557a7.png');
          }
          &.icon-noeffect {
            background-image: url('https://i1.mallcoo.cn/sp_mall/7cu3rbdb-af65-4dde-848d-91050b6e76b4.png');
          }
        }
      }
      .no-login {
        padding: 44rpx 0;
        text-align: center;
        .bindtel-btn {
          display: inline-block;
          min-width: 247rpx;
          max-width: 100%;
          @extend %ellipsis;
          height: 80rpx;
          line-height: 80rpx;
          text-align: center;
          border-radius: 40rpx;
          font-size: $h3-font-size;
          color: $white;
          background: $btn-bg;
          margin-top: 57rpx;
        }
      }
      .ercode-inner {
        position: relative;
        display: flex;
        align-items: center;
        height: 372rpx;
        justify-content: center;
        .img {
          width: 100%;
          height: 100%;
        }
        .ercode-type1 {
          display: inline-block;
          width: 372rpx;
          height: 372rpx;
        }
        .ercode-type2 {
          display: inline-block;
          width: 100%;
          height: 120rpx;
        }
        &.has-command {
          height: 270rpx;
          .ercode-type1 {
            width: 304rpx;
            height: 304rpx;
          }
        }
        .status-mask {
          position: absolute;
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          width: 100%;
          height: 100%;
          display: flex;
          align-items: center;
          justify-content: center;
          background: rgba(255, 255, 255, 0.95);
        }
      }
    }
    .right_inner_wrap {
      .right_inner {
        .tit {
          font-size: 40rpx;
        }
      }
    }
  }

  .command-frame {
    display: flex;
    align-items: center;
    border-radius: 44rpx;
    border: 2rpx solid #ddd;
    height: 88rpx;
    padding: 0 10rpx;
    font-size: $h4-font-size;
    &.active {
      border-color: $theme-color;
    }
    .command-input {
      flex: 1;
      height: 100%;
      border: 0;
      color: $gray-500;
      font-weight: bold;
      padding: 0 20rpx;
    }
    .command-btn {
      min-width: 128rpx;
      height: 64rpx;
      line-height: 64rpx;
      border-radius: 48rpx;
      background: $btn-bg;
      color: $white;
      text-align: center;
      font-size: $h4-font-size;
    }
  }
  .btn-wrap {
    display: flex;
    justify-content: center;
    .gopark-btn {
      min-width: 200rpx;
      padding: 0 32rpx;
      height: 80rpx;
      margin: 6rpx auto 0;
      line-height: 80rpx;
      font-size: $h3-font-size;
      font-weight: bold;
      color: $white;
      text-align: center;
      background: $btn-bg;
      border-radius: 48rpx;
      @extend %ellipsis;
    }
    .tip-btn {
      color: #444;
      font-size: 28rpx;
      // margin: 24rpx 0 10rpx 0;
      display: flex;
      justify-content: center;
      text-align: center;
    }
  }
  .nV-modal-content {
    // height: 442rpx !important;
  }
  .nV-modal-body {
    min-height: 252rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }
</style>
