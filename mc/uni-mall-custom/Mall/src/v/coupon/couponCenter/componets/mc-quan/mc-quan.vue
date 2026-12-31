<template>
  <view>
    <!-- 券列表 -->
    <view v-if="!(singleQuanShowToast && quanListData.length === 1)" class="purchaselist purchaselist_plr0">
      <template v-for="(item, index) in quanListData">
        <view class="event_bar" :key="index" :data-index="index" :data-id="item.id" :data-quanextdata="item.quanExtData" :data-ruleno="item.id" :data-tapname="item.tapName" @click="handleClickEventBar">
          <!-- 券基础信息 -->
          <view class="cinner">
            <view class="cinner-con">
              <view class="left_inner">
                <view class="pics">
                  <view v-for="(itemImg, index2) in item.LogoList" :key="index2" :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '')">
                    <image :src="itemImg.url"></image>
                  </view>
                </view>
              </view>
              <view class="inner">
                <view class="event_title" v-if="item.Name">{{ item.Name }}</view>
                <view class="right_inner" v-if="item.isShowRight && !item.showCustomCode">
                  <view class="tit">{{ item.text }}</view>
                  <view class="val">{{ item.unit }}</view>
                  <view class="event_sub mglfix" v-if="item.Subtitle">{{ item.Subtitle }}</view>
                  <!-- <view class="event_time" v-if="item.ValidityPeriod">{{ item.ValidityPeriod }}</view> -->
                </view>
              </view>
              <view :class="item.quanExtData.disabled ? 'purchasenum purchaseDisabeld' : 'purchasenum'" :data-extdata="item.quanExtData" @click.stop="handleQuanExtData"> {{ item.quanExtData.text }} </view>
              <!-- 二维码按钮 -->
            </view>
          </view>
          <!-- 券适用商户信息 -->
          <view class="tabs" v-if="item.JoinShopList.length > 0">
            <text>适用商户</text>
            <view class="tcon" style="flex-wrap: wrap; display: flex; height: 32rpx">
              <view v-for="(itemName, itemIndex) in item.JoinShopList" :key="itemIndex" :id="'JoinShopList_' + item.RuleNo + '_' + itemIndex" class="s-name">
                {{ itemName.name }}
              </view>
            </view>
          </view>
        </view>
      </template>
    </view>
    <view class="display-more" v-if="!hiddenDisplayBtn" @click="foldup">查看更多（{{ maxDisplay ? quanListData.length - maxDisplay : '' }}项）</view>

    <!-- 券详情弹窗 -->
    <mcQuanInfoToast v-if="customQuanData.quanList && customQuanData.quanList.length" ref="mcQuanInfoToast" @handleQuanExtData="handleInfoQuanExtData" @handleIsShowModal="handleInfoIsShowModal"></mcQuanInfoToast>
  </view>
</template>

<script>
  import { mapState, mapGetters } from 'vuex'
  import mcQuanInfoToast from '../mc-quan-info-toast/mc-quan-info-toast'

  export default {
    components: { mcQuanInfoToast },
    props: {
      // 券组件数据对象
      customQuanData: {
        type: Object,
        default: () => {},
      },
      // 当只有一张券的时候，不显示券列表，而是直接显示弹窗
      singleQuanShowToast: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {
        // 券组件渲染数组数据
        quanListData: [],
        // 最大显示条数
        maxDisplay: 0,
        // 是否隐藏查看更多按钮
        hiddenDisplayBtn: true,

        // 券信息弹窗组件是否显示了弹窗
        mcQuanInfoToastIsShowModal: false,
        // 券码弹窗组件是否显示了弹窗
        mcQuanCodeToastIsShowModal: false,
        isLogin: false,
        extdata: {},
      }
    },
    computed: {
      ...mapGetters(['mid']),
      ...mapState({}),
      // 是否显示了券详情弹窗或者券码弹窗
      isShowModal() {
        return this.mcQuanCodeToastIsShowModal || this.mcQuanInfoToastIsShowModal
      },
    },
    watch: {
      customQuanData: {
        handler(val) {
          if (val) {
            if (val.quanList && val.quanList.length > 0) {
              this.handleOrgData()
            }
          }
        },
        immediate: true,
        deep: true,
      },
      isShowModal: {
        handler(val) {
          this.$emit('handleIsShowModal', val)
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      async onBeforeGetCoupon(event, { extraData }) {
        await this.$axios({
          url: 'api/cougethub/order/submit',
          data: {
            mallId: this.mid,
            ruleId: this.extdata.id,
          },
        })
          .then((res) => {
            if (res.d?.bizCode == 1) {
              return { activityId: res.d.data.thirdId, outBizNo: res.d.data.outBizNo }
            }
          })
          .catch((err) => [err, null])
      },
      // 查询券列表数据
      async handleOrgData() {
        this.isLogin = this.$common.isLogin()
        const quanList = this.customQuanData.quanList
        const maxDisplay = this.customQuanData.maxDisplay
        quanList.forEach((item, index) => {
          if (item.showCustomText) {
            item.tapName = 'showDetails'
          }
          // // 右上角显示的内容
          // if (item.quanExtData) {
          //   item.quanExtData = item.quanExtData
          // }
          // // 右下角显示的内容
          // if (item.quanText) {
          //   item.quanText = item.quanText
          // }
          // // 右上角显示内容中增加一个余多少张券显示
          // if (item.IsShowLeftCouponCount) {
          //   item.IsShowLeftCouponCount = item.IsShowLeftCouponCount
          // }
          item.Name = item.activityName
          //商户logo处理
          item.LogoList = this.GetLogo(item)
          item.Verification = item.useType
          // 券小icon展示
          item.iconName = this.getIconName(item.type, true, item.PlatformType)
          item.TypeDesc = item.typeName
          item.Subtitle = `满${item.floorAmount}元可用`
          // 特定券类型添加描述字段
          const descObj = this.GetRightDesc(item)
          item.isSupportMulti = descObj.isSupportMulti
          item.isShowRight = descObj.isShowRight
          item.text = descObj.text
          item.unit = descObj.unit
          item.JoinShopList = item.shopList

          // 为了统一字段，此处CouponRuleID赋值给RuleNo，如果有RuleNo返回，以后直接取RuleNo
          item.RuleNo = item.id
        })
        this.quanListData = quanList

        // 处理是否以‘...’展示第二个商户信息
        setTimeout(() => {
          quanList.forEach((item, index) => {
            item.JoinShopList = item.JoinShopList || []
            if (item.JoinShopList.length > 1) {
              let firstOne = 0
              uni
                .createSelectorQuery()
                .in(this)
                .select(`#JoinShopList_${item.RuleNo}_0`)
                .boundingClientRect((rect) => {
                  if (rect != null) {
                    firstOne = rect.top
                    console.log('firstOne', firstOne)
                  }
                })
                .exec()
              let lastIndex = 0
              let isFinish = false
              item.JoinShopList.forEach((iShop, j) => {
                uni
                  .createSelectorQuery()
                  .in(this)
                  .select(`#JoinShopList_${item.RuleNo}_${j}`)
                  .boundingClientRect((rect) => {
                    if (rect != null) {
                      if (rect.top == firstOne) {
                        lastIndex = j
                      } else {
                        if (!isFinish) {
                          isFinish = true
                          console.log('firstOne___End', firstOne, rect.top, lastIndex)

                          if (lastIndex == 0) {
                            lastIndex = lastIndex + 1
                          }

                          item.JoinShopList[lastIndex].name = '···'
                          item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)

                          this.quanListData = quanList.concat()
                        }
                      }
                    }
                  })
                  .exec()
              })
            }
          })
        }, 10)

        if (maxDisplay) {
          this.maxDisplay = maxDisplay
          this.hiddenDisplayBtn = !(quanList.length > maxDisplay)
        }
      },

      // 获取商户logo
      GetLogo(item) {
        item.JoinShopList = item.shopList || []
        const w = 72
        const h = w
        const LogoList = []
        const imgUrl = item.shopLogo.resourceUrl
        LogoList[0] = {
          url: imgUrl,
          isDefaultPics: true,
        }
        return LogoList
      },

      // 获取icon class 或者 名称
      getIconName(type, isClassName = true, PlatformType = 1) {
        let className = ''
        let DescName = ''

        switch (type) {
          case 1:
            className = 'ptag-2'
            DescName = '满减券'
            break

          case 2:
            className = 'ptag-3'
            DescName = '折扣券'
            break
          default:
            break
        }

        return isClassName ? className : DescName
      },

      // 特定券类型添加描述字段
      GetRightDesc(item) {
        let text = ''
        let unit = ''
        if (item.type === 1 || item.type === 2) {
          switch (item.type) {
            case 1:
              text = item.amount
              unit = '元'
              break

            case 2:
              text = item.amount
              unit = '折'
              break
          }
        }

        return {
          isSupportMulti: item.Verification == 2 && item.JoinShopList !== undefined && item.JoinShopList !== null && item.JoinShopList.length > 1,
          isShowRight: !this.$common.isNullOrEmpty(text),
          text: text,
          unit: unit,
        }
      },

      // 点击查看更多按钮
      foldup() {
        this.maxDisplay = ''
        this.hiddenDisplayBtn = true
      },

      // 点击券卡片
      handleClickEventBar(e) {
        const { tapname } = e.currentTarget.dataset
        this[tapname](e)
      },

      // 点击券卡片 - 显示券详情弹窗
      showDetails(e) {
        const id = e.currentTarget.dataset.id
        const quanExtData = e.currentTarget.dataset.quanextdata
        this.$refs.mcQuanInfoToast.GetRuleTemplate(id, quanExtData)
      },

      // 点击券卡片 - 领取券
      handleQuanExtData(e) {
        const { extdata } = e.currentTarget.dataset
        if (extdata.disabled) return
        this.extdata = extdata
        this.$emit('handleQuanExtData', {
          detail: extdata,
        })
      },

      // 接收券信息组件抛出组件中是否显示了弹窗
      handleInfoIsShowModal(val) {
        this.mcQuanInfoToastIsShowModal = val
      },

      // 接收券信息组件抛出领取券数据
      handleInfoQuanExtData(e) {
        this.handleQuanExtData({
          currentTarget: {
            dataset: {
              extdata: e.detail,
            },
          },
        })
      },

      // 点击券卡片 - 打开券码弹窗，查看券码左右切换列表
      showCodePop(e) {
        const ruleno = e.currentTarget.dataset.ruleno
        const BusinessIDList = this.customQuanData.BusinessIDList || []
        this.$refs.mcQuanCodeToast.GetPopInfo(ruleno, BusinessIDList)
      },

      // 接收券码组件抛出组件中是否显示了弹窗
      handleCodeIsShowModal(val) {
        this.mcQuanCodeToastIsShowModal = val
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import 'coupon.scss';
  .display-more {
    padding: 11px 0 5px;
    color: $gray-300;
    font-size: $h4-font-size;
    text-align: center;
  }
</style>
