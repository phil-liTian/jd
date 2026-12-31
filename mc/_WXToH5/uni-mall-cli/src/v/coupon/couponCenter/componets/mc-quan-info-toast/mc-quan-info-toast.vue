<template>
  <view>
    <!-- 券详情弹窗 -->
    <view class="mask dis_block" v-if="!hiddenDetailModal" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <view class="detail-modal" :style="paddingTop ? 'padding-top:' + paddingTop + 'px' : ''" v-if="!hiddenDetailModal">
      <view class="detail-modal-inner">
        <view id="contentID" class="modal-dialog--quan">
          <!-- 券基础信息 -->
          <view class="tuanpop-title" id="headerID" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
            <view :class="'event_bar event_bar2 no-shadow ' + (quanDetailData.isShowRight || quanDetailData.isSupportMulti ? 'pdr-c' : '')">
              <view class="cinner">
                <view class="cinner-con">
                  <view class="left_inner">
                    <view class="pics pics-auto">
                      <view v-for="(itemImg, index) in quanDetailData.LogoList" :key="index" :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (quanDetailData.LogoList.length == 1 ? 'pics-only' : '')">
                        <image :src="itemImg.url"></image>
                      </view>
                    </view>
                  </view>
                  <view class="inner">
                    <view class="event_title" v-if="quanDetailData.Name">{{ quanDetailData.Name }}</view>
                    <view class="event_sub" v-if="quanDetailData.Subtitle">{{ quanDetailData.Subtitle }}</view>
                  </view>
                  <view class="right_inner_wrap" v-if="quanDetailData.isShowRight || quanDetailData.isSupportMulti">
                    <view class="right_inner" v-if="quanDetailData.isShowRight">
                      <view class="tit">{{ quanDetailData.text }}</view>
                      <view class="val">{{ quanDetailData.unit }}</view>
                    </view>
                    <view class="right_inner_txt" v-if="quanDetailData.isSupportMulti">多商户适用</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <!-- 券详细信息 -->
          <scroll-view class="tuanpop" :scroll-y="true" :style="'height:' + scrollHeight + 'px;'" :scroll-top="scrollTop">
            <view class="tuanpop-inner">
              <!-- 券详情 -->
              <view class="item">
                <view class="tag-wrap tit">
                  <view>券详情</view>
                  <view :class="'ltag ' + quanDetailData.iconName + ' ' + (quanDetailData.PlatformType == 3 || quanDetailData.PlatformType == 6 ? 'ltag-big' : '')">
                    <view>{{ quanDetailData.TypeDesc }}</view>
                  </view>
                </view>
                <view class="bar" v-if="quanDetailData.useTypeDesc">
                  <view class="stit">券内容</view>
                  <mc-richtext class="scon" :text="quanDetailData.useTypeDesc"></mc-richtext>
                </view>
                <view class="bar" v-if="quanDetailData.ValidityPeriod">
                  <view class="stit">有效期</view>
                  <view class="scon">{{ quanDetailData.ValidityPeriod }}</view>
                </view>
                <view class="bar" v-if="quanDetailData.desc">
                  <view class="stit">使用须知</view>
                  <mc-richtext class="scon" :text="quanDetailData.desc"></mc-richtext>
                </view>
              </view>
              <!-- 适用范围 -->
              <view class="item mgt34" v-if="quanDetailData.copyJoinShopList.length > 0">
                <view class="tit marb0">适用范围</view>
                <view v-for="(item, index) in quanDetailData.copyJoinShopList" :key="index" class="shopItembar">
                  <view :class="'shopitemtog ' + (item.firisOpen ? 'collapse' : 'open')" @click="handleMallToggle" :data-index="index">
                    <text class="sname">{{ item.name }}</text>
                    <text class="showtog">{{ item.firisOpen ? '收起' : '展开' }}</text>
                  </view>
                  <view class="shopitemcon" :style="item.firisOpen ? 'max-height:30000rpx' : 'max-height:0'">
                    <view v-for="(itemJ, idx) in item.JoinShopList" :key="idx" :class="'foot-item ' + (itemJ.isOpen ? 'open' : 'collapse')">
                      <view class="foot-item-tit notUsed">
                        <view>{{ itemJ.Name }}</view>
                        <view class="shop-count">（{{ itemJ.shopList.length }}）</view>
                      </view>
                      <view class="foot-item-list" :id="'board' + idx">
                        <view v-for="(itemS, indexS) in itemJ.shopList" :key="indexS" class="foot-tag-item" :id="'sbord_' + indexS" @click="gotoDetail" :data-mallid="itemS.MallID" :data-url="'v/shop/detail/detail?id=' + itemS.shopId">
                          {{ itemS.name }}
                        </view>
                      </view>
                      <view v-if="itemJ.isShow" class="foot-item-tit notUsed foot-item-tit-bt" @click="handleShopMore" :data-idx="idx" :data-index="index">
                        <text class="toggle-name">更多</text>
                      </view>
                      <view v-if="itemJ.isShow" class="foot-mask"></view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </scroll-view>
          <!-- 知道了 -->
          <view id="footerID" class="modal-btns--quan" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
            <view class="quan1 quanNew modal-btn-confirm font16" @click.stop="btnConfirm">知道了</view>
            <!-- 领券中心新增券使用状态 包括领取以及领完的提示 -->
            <view
              v-if="quanDetailData.quanExtData"
              @click.stop="handleQuanExtData"
              :data-extdata="quanDetailData.quanExtData"
              :class="'modal-btn--quan ' + (quanDetailData.quanExtData.disabled ? 'modal-btn-disabled' : 'modal-btn-confirm') + ' font16'"
            >
              {{ quanDetailData.quanExtData.text }}
            </view>
          </view>
        </view>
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
        // 券详情弹窗数据
        quanDetailData: {
          LogoList: [],
          Name: '',
          Subtitle: '',
          text: '',
          unit: '',
          isShowRight: false,
          isSupportMulti: false,
          PlatformType: 0,
          TypeDesc: '',
          iconName: '',
          Desc: '',
          ValidityPeriod: '',
          resPartTime: [],
          PartTimeList: [],
          DailyPartTimeDesc: '',
          EntranceVoucherInfo: '',
          ConsumerHotline: '',
          RemarkList: [],
          UseDesc: '',
          copyJoinShopList: [],
        },
        // 是否隐藏券详情弹窗
        hiddenDetailModal: true,
        // 每次打开券详情弹窗滚动条置顶
        scrollTop: 0,
        // 券详情弹窗滚动区域高度
        scrollHeight: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
      ...mapState({}),
      // 券详情弹窗样式控制
      paddingTop() {
        return this.navigationBarHeight
      },
      // 是否显示了券详情弹窗
      isShowModal() {
        return !this.hiddenDetailModal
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
    methods: {
      // 获取券详情
      async GetRuleTemplate(id, quanExtData) {
        const res = await this.$axios({
          url: 'api/cougethub/alipay/getActivityDetail',
          data: {
            id,
            mallId: this.mid,
          },
        })
        if (res?.m === 1 && res?.d?.data) {
          const detail = res.d.data

          // 券扩展数据带入到券详情数据中，为了判断显示领取按钮
          detail.quanExtData = quanExtData

          // 商户logo处理
          detail.LogoList = this.GetLogo(detail)
          detail.Type = detail.type
          detail.JoinShopList = detail.shopList
          detail.Name = detail.activityName
          // 券小icon展示
          detail.iconName = this.getIconName(detail, true, detail.PlatformType)
          detail.TypeDesc = detail.type === 1 ? '满减券' : '折扣券'
          detail.useTypeDesc = this.getIconName(detail, false, detail.PlatformType)
          //券有效期
          detail.ValidityPeriod = detail.useTmeType == 1 ? `${detail.validBeginTime}至${detail.validEndTime}时间段内有效` : `券领取后${detail.validDaysAfterReceive}天内有效`

          // 特定券类型添加描述字段
          const descObj = this.GetRightDesc(detail)
          detail.isSupportMulti = descObj.isSupportMulti
          detail.isShowRight = descObj.isShowRight
          detail.text = descObj.text
          detail.unit = descObj.unit
          detail.toastType = 1
          this.quanDetailData = detail
          this.hiddenDetailModal = false
          this.scrollTop = 0
          const joinMallList = [{ ID: this.mid, name: detail.mallName, Logo: '' }]
          if (!this.$common.isNullOrEmpty(joinMallList)) {
            // 优先展示当前商场
            joinMallList.sort((a, b) => {
              if (a.ID == this.mid) {
                return -1
              }
            })
            // 按照商场分类
            for (var i in joinMallList) {
              joinMallList[i].JoinShopList = []

              if (i == 0) {
                joinMallList[i].firisOpen = true
              }

              for (var n in detail.shopList) {
                joinMallList[i].JoinShopList.push(detail.shopList[n])
              }
            }
            // 按照商户类型分类
            for (var m in joinMallList) {
              var map = {}
              var dest = []

              for (var k = 0; k < joinMallList[m].JoinShopList.length; k++) {
                var ai = joinMallList[m].JoinShopList[k]
                ai.MallID = this.mid
                if (!map[ai.commercialTypeId]) {
                  dest.push({
                    ID: ai.commercialTypeId,
                    Name: ai.commercialTypeName,
                    shopList: [ai],
                  })
                  map[ai.commercialTypeId] = ai
                } else {
                  for (var j = 0; j < dest.length; j++) {
                    var dj = dest[j]

                    if (dj.ID == ai.commercialTypeId) {
                      dj.shopList.push(ai)
                      break
                    }
                  }
                }
              }

              joinMallList[m].JoinShopList = dest
              joinMallList[m].isShow = false
            }

            detail.copyJoinShopList = joinMallList
          }
          // 计算券详情弹窗中-券详细信息内容高度
          setTimeout(() => {
            this.initHeight()
          }, 10)

          // 处理商户信息展示中超过2行显示更多按钮
          if (!this.$common.isNullOrEmpty(detail.copyJoinShopList)) {
            this.$nextTick(() => {
              this.getQunItemHeight(detail)
            })
          }
        }
      },

      GetLogo(item) {
        item.JoinShopList = item.shopList || []
        const w = 72
        const h = w
        const LogoList = []

        LogoList[0] = {
          url: item.shopLogo.resourceUrl,
          isDefaultPics: true,
        }

        return LogoList
      },

      // 获取icon class 或者 名称
      getIconName(item, isClassName = true, PlatformType = 1) {
        let className = ''
        let DescName = ''

        switch (item.type) {
          case 1:
            className = 'ptag-2'
            DescName = `${item.amount}元满减券一张，满${item.floorAmount}元可用`
            break

          case 2:
            className = 'ptag-3'
            DescName = `${item.amount}折折扣券一张，满${item.floorAmount}元可用`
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
          isSupportMulti: item.type == 2,
          isShowRight: !this.$common.isNullOrEmpty(text),
          text: text,
          unit: unit,
        }
      },

      // 计算券详情弹窗中-券详细信息内容高度
      initHeight() {
        uni
          .createSelectorQuery()
          .in(this)
          .select('#contentID')
          .boundingClientRect()
          .exec((res) => {
            if (res[0] == null) return
            uni
              .createSelectorQuery()
              .in(this)
              .select('#headerID')
              .boundingClientRect()
              .exec((res1) => {
                if (res1[0] == null) return
                uni
                  .createSelectorQuery()
                  .in(this)
                  .select('#footerID')
                  .boundingClientRect()
                  .exec((res2) => {
                    if (res2[0] == null) return
                    this.scrollHeight = res[0].height - res1[0].height - res2[0].height
                  })
              })
          })
      },

      // 处理商户信息展示中超过2行显示更多按钮
      async getQunItemHeight(detail) {
        for (let i = 0, length = detail.copyJoinShopList.length; i < length; i++) {
          if (detail.copyJoinShopList[i].JoinShopList?.length) {
            const item = detail.copyJoinShopList[i].JoinShopList
            for (let j = 0, length2 = item.length; j < length2; j++) {
              const shopListLength = item[j].shopList.length
              if (shopListLength > 1) {
                let firstOne = 0
                let firstHeight = 0
                const res1 = await this.$common.queryElementInfoSync(`#sbord_${0}`, this)
                const res2 = await this.$common.queryElementInfoSync(`#sbord_${shopListLength - 1}`, this)
                if (res1 != null) {
                  firstOne = res1.top
                  firstHeight = res1.height
                }
                if (res2 != null) {
                  detail.copyJoinShopList[i].JoinShopList[j].isShow = res2.top - firstOne >= firstHeight * 2
                }
              }
            }
          }
        }
        this.quanDetailData = detail
        this.$forceUpdate() //强制渲染数据要加
      },

      // 关闭券详情弹窗
      btnConfirm() {
        this.hiddenDetailModal = true
      },

      // 商场 - 展开/收起
      handleMallToggle(e) {
        var idx = e.currentTarget.dataset.index
        this.quanDetailData.copyJoinShopList[idx].firisOpen = !this.quanDetailData.copyJoinShopList[idx].firisOpen
        this.quanDetailData = Object.assign({}, this.quanDetailData)
      },

      // 商户 - 更多
      handleShopMore(e) {
        var index = e.currentTarget.dataset.index
        var idx = e.currentTarget.dataset.idx
        this.quanDetailData.copyJoinShopList[index].JoinShopList[idx].isOpen = !this.quanDetailData.copyJoinShopList[index].JoinShopList[idx].isOpen
        this.quanDetailData.copyJoinShopList[index].JoinShopList[idx].isShow = false
        this.quanDetailData = Object.assign({}, this.quanDetailData)
        this.$forceUpdate()
      },

      // 点击商户跳转到商户详情页
      gotoDetail(e) {
        const mallid = e.currentTarget.dataset.mallid
        const url = e.currentTarget.dataset.url
        if (mallid == this.mid) {
          this.$common.goRoutePage({
            url,
          })
        }
      },

      // 领取券
      handleQuanExtData(e) {
        const { extdata } = e.currentTarget.dataset
        if (extdata.disabled) return
        this.btnConfirm()
        this.$emit('handleQuanExtData', {
          detail: extdata,
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import 'coupon.scss';
  .marb0 {
    margin-bottom: 0 !important;
  }
  .dis_none {
    display: none;
  }
  .dis_block {
    display: block;
  }

  //券详情弹窗
  .detail-modal {
    box-sizing: border-box;
    height: 85%;
    width: 654rpx;
    position: fixed;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    z-index: 88888;
    .detail-modal-inner {
      position: relative;
      width: 100%;
      height: 100%;
    }
    @at-root .modal-btns--quan {
      padding: 24rpx 0;
      text-align: center;
      font-size: $h3-font-size;
      .modal-btn--quan {
        display: inline-block;
        border-radius: 40rpx;
        text-align: center;
        width: 382rpx;
        height: 80rpx;
        line-height: 80rpx;
        margin: 0 12rpx;
        &.quan1 {
          @extend .modal-btn--quan;
          width: 184rpx;
        }
      }
      .modal-btn-confirm {
        background: $btn-bg;
        color: $white;
      }
      .modal-btn-disabled {
        background: linear-gradient(0, $gray-100 0%, $gray-100 100%);
        color: #fff;
      }
    }

    @at-root .modal-dialog--quan {
      height: 100%;
      width: 100%;
      background-color: $block-bg-white;
      border-radius: 32rpx;
      overflow: hidden;
      .tuanpop-title {
        padding: 10rpx 0 30rpx;
        .event_bar {
          padding: 0 $padlr_normal !important;
          border-radius: 0 !important;
        }
        .pdr-c {
          padding-right: 0 !important;
        }
        .cinner {
          .event_title {
            padding-right: 0 !important;
          }
        }
      }
    }

    @at-root .tuanpop {
      box-sizing: border-box;
      .tuanpop-inner {
        padding: 0 $padlr_normal;
      }

      .purchaselist {
        margin-top: 32rpx;
        margin-bottom: 32rpx;
      }
      .item {
        &.mgt34 {
          margin-top: 68rpx;
        }
        .tit {
          font-size: $h3-font-size;
          color: $black;
          margin-bottom: 32rpx;
          font-weight: bold;
        }
        .bar {
          margin-bottom: 32rpx;
          .stit {
            color: $gray-300;
            margin-bottom: 12rpx;
          }
          .scon {
            font-size: $h4-font-size;
            color: $gray-500;
          }
        }
      }
    }

    //券详情内容
    @at-root .foot-item {
      position: relative;
      margin: 36rpx 0 0;
      .foot-item-tit {
        display: flex;
        align-items: flex-end;
        position: relative;
        font-size: $h5-font-size;
        color: $gray-300;
        .shop-count {
          color: $gray-200;
          font-size: $h5-font-size;
        }
        &.notUsed {
          .toggle-name {
            padding-right: 32rpx;
            position: relative;
            font-size: $h5-font-size;
            float: right;

            &::after {
              display: block;
              content: '';
              width: 12rpx;
              height: 12rpx;
              position: absolute;
              border: #999 solid;
              border-width: 1rpx 1rpx 0 0;
              transform: rotate(-45deg);
              top: 10rpx;
              right: 8rpx;
            }
          }
        }
      }
      .foot-mask {
        position: absolute;
        left: 0;
        bottom: 32rpx;
        width: 100%;
        height: 60rpx;
        background-image: linear-gradient(180deg, rgba(255, 255, 255, 0.5) 0%, white 100%);
      }
      .foot-item-tit-bt {
        margin-top: 22rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        .toggle-name {
          float: none;
        }
      }

      .foot-item-list {
        margin-top: 32rpx;
        max-height: inherit;
        transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);

        .foot-tag-item {
          display: inline-block;
          font-size: $h5-font-size;
          color: $theme-color;
          background: rgba(254, 242, 223, 1);
          padding: 8rpx 20rpx;
          margin: 0 10rpx 20rpx 0;
          border-radius: 20rpx;
          word-break: break-all;
        }
      }

      &.collapse {
        .notUsed {
          .toggle-name {
            &::after {
              top: 4rpx;
              transform: rotate(135deg);
            }
          }
        }

        .foot-item-list {
          max-height: 120rpx;
          overflow: hidden;
          transition: max-height 0.6s cubic-bezier(0, 0, 0.1, 1);
        }
      }
    }
    .right_inner_wrap {
      .right_inner {
        .tit {
        }
      }
    }
  }

  .shopitemtog {
    display: flex;
    justify-content: space-between;
    padding-top: 28rpx;
    &.open .showtog::after {
      content: '';
      transform: rotate(135deg);
      top: 6rpx;
    }
    .sname {
      color: #333;
      font-size: 28rpx;
    }
    .showtog {
      color: #999;
      padding-right: 32rpx;
      position: relative;
      &::after {
        display: block;
        content: '';
        width: 12rpx;
        height: 12rpx;
        position: absolute;
        border: #999 solid;
        border-width: 1rpx 1rpx 0 0;
        transform: rotate(-45deg);
        top: 14rpx;
        right: 8rpx;
      }
    }
  }
  .shopitemcon {
    transition: max-height ease 0.5s;
    overflow: hidden;
  }
  .modal-btns--quan {
    display: flex;
    padding-left: 32rpx;
    padding-right: 32rpx;
    .quanNew {
      width: 184rpx;
      height: 44px;
      font-size: 32rpx;
      color: #444;
      line-height: 44px;
      border-radius: 22px;
      background: #f8f8f8;
      border: 2rpx solid rgba(6, 6, 6, 0.06);
      border-radius: 40rpx;
    }
  }
</style>
