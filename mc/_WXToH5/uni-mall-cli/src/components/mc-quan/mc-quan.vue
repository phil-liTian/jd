<template>
  <view>
    <!-- 券列表 -->
    <view v-if="!(singleQuanShowToast && quanListData.length === 1)" class="purchaselist purchaselist_plr0">
      <template v-for="(item, index) in quanListData">
        <view
          class="event_bar"
          :key="index"
          :data-index="index"
          :data-id="item.CouponRuleID"
          :data-quanextdata="item.quanExtData"
          :data-ruleno="item.RuleNo"
          :data-tapname="item.tapName"
          @click="handleClickEventBar"
          v-if="!(maxDisplay && index + 1 > maxDisplay)"
        >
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
                <view class="event_sub" v-if="item.Subtitle">{{ item.Subtitle }}</view>
                <view class="event_time" v-if="item.ValidityPeriod">{{ item.ValidityPeriod }}</view>
              </view>
              <view class="right_inner" v-if="item.isShowRight && !item.showCustomCode">
                <view class="tit">{{ item.text }}</view>
                <view class="val">{{ item.unit }}</view>
              </view>

              <!-- 二维码按钮 -->
              <view v-if="item.showCustomCode" class="purchasenum">
                <view class="icon"></view>
                <view class="num">
                  <text class="total" v-if="item.NormalCount == item.SumCount">{{ item.NormalCount }}</text>
                  <template v-else>
                    <text class="surplus">{{ item.NormalCount }}</text>
                    /
                    <text class="total">{{ item.SumCount }}</text>
                  </template>
                </view>
              </view>
            </view>
          </view>
          <!-- 券适用商户信息 -->
          <view class="tabs" v-if="item.JoinShopList.length > 1">
            <text>适用商户</text>
            <view class="tcon" style="flex-wrap: wrap; display: flex; height: 32rpx">
              <view v-for="(itemName, itemIndex) in item.JoinShopList" :key="itemIndex" :id="'JoinShopList_' + item.RuleNo + '_' + itemIndex" class="s-name">
                {{ itemName.Name }}
              </view>
            </view>
          </view>
          <!-- 自定义文案  -->
          <view v-if="item.quanText" class="ptag-num-wrap">
            <view class="triangle"></view>
            <view class="triangle-txt">{{ item.quanText }}</view>
          </view>
          <!-- 领券中心新增券使用状态 包括领取以及领完的提示 -->
          <view v-if="item.quanExtData" @click.stop="handleQuanExtData" :data-extdata="item.quanExtData" :class="'ptag-status-wrap ' + (item.quanExtData.disabled ? 'ptag-status-wrap--nomal' : 'ptag-status-wrap--theme') + ' '">
            {{ item.quanExtData.text }}
            <text v-if="item.quanExtData.count" class="receive-count" @click.stop>已领{{ item.quanExtData.count }}张</text>
            <view v-if="item.IsShowLeftCouponCount && !item.quanExtData.disabled" class="store-count">余{{ item.PutStoreOverCount || 0 }}张</view>
          </view>
        </view>
      </template>
    </view>
    <view class="display-more" v-if="!hiddenDisplayBtn" @click="foldup">查看更多（{{ maxDisplay ? quanListData.length - maxDisplay : '' }}项）</view>

    <!-- 券详情弹窗 -->
    <mc-quan-info-toast v-if="customQuanData.quanList && customQuanData.quanList.length" ref="mcQuanInfoToast" @handleQuanExtData="handleInfoQuanExtData" @handleIsShowModal="handleInfoIsShowModal"></mc-quan-info-toast>

    <!-- 券码弹窗 -->
    <mc-quan-code-toast v-if="(customQuanData.BusinessIDList && customQuanData.BusinessIDList.length) || customQuanData.quanCode" ref="mcQuanCodeToast" @handleIsShowModal="handleCodeIsShowModal"></mc-quan-code-toast>
  </view>
</template>

<script>
  import { mapState, mapGetters } from 'vuex'
  export default {
    components: {},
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
              this.GetRuleByPutIDs()
            } else if (val.BusinessIDList && val.BusinessIDList.length > 0) {
              this.GetInfoGroup()
            } else if (val.quanCode) {
              this.$refs.mcQuanCodeToast.openCodePop(val.quanCode)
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
      // 查询券列表数据
      async GetRuleByPutIDs() {
        const quanList = this.customQuanData.quanList
        const maxDisplay = this.customQuanData.maxDisplay
        const PICMIDList = quanList.map((item) => {
          return item.ID
        })
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponRule/GetRuleByPutIDs`,
          data: {
            MallID: this.mid,
            PICMIDList: PICMIDList,
          },
        })
        if (res.d) {
          // 对返回的数据根据PICMIDList进行排序
          // jtem.PICMID == item 注意：这里不要使用全等===，不同业务返回的ID不一定是同数据类型
          const list = PICMIDList.map((item) => {
            return res.d.find((jtem) => {
              return jtem.PICMID == item
            })
          })

          list.forEach((item, index) => {
            quanList.forEach((item2) => {
              if (item2.ID == item.PICMID) {
                // 点击是否可以打开详情弹窗
                if (item2.showCustomText) {
                  item.tapName = 'showDetails'
                }
                // 右上角显示的内容
                if (item2.quanExtData) {
                  item.quanExtData = item2.quanExtData
                }
                // 右下角显示的内容
                if (item2.quanText) {
                  item.quanText = item2.quanText
                }
                // 右上角显示内容中增加一个余多少张券显示
                if (item2.IsShowLeftCouponCount) {
                  item.IsShowLeftCouponCount = item2.IsShowLeftCouponCount
                }
              }
            })

            //商户logo处理
            item.LogoList = this.GetLogo(item)

            // 券核销商户按商场排序，优先展示本商场的商户  我先隐藏了 安卓和ios数据展示不对
            // item.JoinShopList.sort((a, b) => {
            //   if (a.MallID == this.mid) {
            //     if (b.MallID == this.mid) {
            //       return 1
            //     } else {
            //       return -1
            //     }
            //   }
            // })

            // 券小icon展示
            item.iconName = this.getIconName(item.Type, true, item.PlatformType)
            item.TypeDesc = this.getIconName(item.Type, false, item.PlatformType)

            // 特定券类型添加描述字段
            const descObj = this.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit

            // 为了统一字段，此处CouponRuleID赋值给RuleNo，如果有RuleNo返回，以后直接取RuleNo
            item.RuleNo = item.CouponRuleID
          })
          this.quanListData = list

          // 处理是否以‘...’展示第二个商户信息
          setTimeout(() => {
            list.forEach((item, index) => {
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

                            item.JoinShopList[lastIndex].Name = '···'
                            item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)

                            this.quanListData = list.concat()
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
            this.hiddenDisplayBtn = !(list.length > maxDisplay)
          }
        }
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

      // 获取icon class 或者 名称
      getIconName(type, isClassName = true, PlatformType = 1) {
        let className = ''
        let DescName = ''

        switch (type) {
          case 1:
            className = 'ptag-2'
            DescName = '代金券'
            break

          case 2:
            className = 'ptag-3'
            DescName = '折扣券'
            break

          case 3:
            className = 'ptag-1'
            DescName = '兑换券'
            break

          case 4:
            className = 'ptag-5'
            DescName = '优惠券'
            break

          case 5:
            className = 'ptag-6'
            DescName = '停车券'
            break

          case 7:
            className = 'ptag-4'
            DescName = '入场券'
            break

          default:
            break
        }

        if (PlatformType == 3) {
          className = 'ptag-11'
        }

        if (PlatformType == 6) {
          className = 'ptag-12'
        }

        return isClassName ? className : DescName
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

      // 点击查看更多按钮
      foldup() {
        this.maxDisplay = ''
        this.hiddenDisplayBtn = true
      },

      // 根据发券订单/券码集合，获取对应的券信息整合
      async GetInfoGroup() {
        const maxDisplay = this.customQuanData.maxDisplay
        const showCustomCode = this.customQuanData.showCustomCode
        const BusinessIDList = this.customQuanData.BusinessIDList || []
        
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponInfo/GetInfoGroup`,
          data: {
            MallID: this.mid,
            BusinessIDList: BusinessIDList,
          },
        })
        if (res.d) {
          const list = res.d
          list.forEach((item) => {
            // 券码显示时无副标题
            item.Subtitle = ''

            // 是否显示二维码按钮
            item.showCustomCode = showCustomCode

            // 点击是否可以打开详情弹窗
            item.tapName = showCustomCode ? 'showCodePop' : ''

            // 商户logo处理
            item.LogoList = this.GetLogo(item)

            // 券核销商户按商场排序，优先展示本商场的商户  我先隐藏了 安卓和ios数据展示不对
            // item.JoinShopList.sort((a, b) => {
            //   if (a.MallID == this.mid) {
            //     if (b.MallID == this.mid) {
            //       return 1
            //     } else {
            //       return -1
            //     }
            //   }
            // })

            // 券小icon展示
            item.iconName = this.getIconName(item.Type, true, item.PlatformType)
            item.TypeDesc = this.getIconName(item.Type, false, item.PlatformType)

            // 特定券类型添加描述字段
            const descObj = this.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit

            // 券码日期处理
            if (item.GetInfoGroupCouponList && item.GetInfoGroupCouponList.length > 0) {
              item.GetInfoGroupCouponList.forEach((item2) => {
                item.ValidityPeriod = item2.ValidityPeriod
                item2.EnableTime = this.$common.dateFormat(item2.EnableTime, 'yyyy-MM-dd HH:mm')
                item2.OverdueTime = this.$common.dateFormat(item2.OverdueTime, 'yyyy-MM-dd HH:mm')
              })
            }
          })
          this.quanListData = list

          // 处理是否以‘...’展示第二个商户信息
          setTimeout(() => {
            list.forEach((item) => {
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

                            item.JoinShopList[lastIndex].Name = '···'
                            item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)

                            this.quanListData = list.concat()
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
            this.hiddenDisplayBtn = !(list.length > maxDisplay)
          }

          // 当只有一张券的时候，不显示券列表，而是直接显示弹窗
          if (this.singleQuanShowToast && list.length === 1) {
            this.$refs.mcQuanCodeToast.GetPopInfo(list[0].RuleNo, this.customQuanData.BusinessIDList || [])
          }
        }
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
        this.$refs.mcQuanInfoToast.GetRuleTemplate(id, quanExtData, this.customQuanData.groupId)
      },

      // 点击券卡片 - 领取券
      handleQuanExtData(e) {
        const { extdata } = e.currentTarget.dataset
        if (extdata.disabled) return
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
