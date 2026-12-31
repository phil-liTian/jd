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
                    <image v-if="quanDetailData.PlatformType == 3" class="wx-image" src="https://i1.mallcoo.cn/sp_mall/6ehc7ff3-6ae2-4762-9f9f-b94793a5eaa5.png"></image>
                    <image v-if="quanDetailData.PlatformType == 6" class="unionpay-image" src="https://i1.mallcoo.cn/sp_mall/7a09c3c3-bedf-46f5-b55e-dc2208de65e0.png"></image>
                    <view>{{ quanDetailData.TypeDesc }}</view>
                  </view>
                </view>
                <view class="bar" v-if="quanDetailData.Desc">
                  <view class="stit">券内容</view>
                  <mc-richtext class="scon" :text="quanDetailData.Desc"></mc-richtext>
                </view>
                <view class="bar" v-if="quanDetailData.ValidityPeriod">
                  <view class="stit">有效期</view>
                  <view class="scon">{{ quanDetailData.ValidityPeriod }}</view>
                </view>
                <view class="bar" v-if="quanDetailData.PartTimeList.length > 0">
                  <view class="stit">使用时段</view>
                  <view class="scon">
                    <block v-for="(item, index) in quanDetailData.resPartTime" :key="index">
                      <view class="text-wrap">
                        <view class="big-text">{{ item.weekText }}</view>
                        <view class="small-text-list" v-if="item.timeText.length > 0">
                          <view v-for="(itemTime, index2) in item.timeText" :key="index2" class="small-text">{{ itemTime }}</view>
                        </view>
                      </view>
                    </block>
                  </view>
                </view>
                <block v-else>
                  <view class="bar" v-if="quanDetailData.DailyPartTimeDesc">
                    <view class="stit">使用时段</view>
                    <view class="scon">{{ quanDetailData.DailyPartTimeDesc }}</view>
                  </view>
                </block>
                <view class="bar" v-if="quanDetailData.EntranceVoucherInfo">
                  <view class="stit">场次信息</view>
                  <view class="scon">{{ quanDetailData.EntranceVoucherInfo }}</view>
                </view>
                <view class="bar" v-if="quanDetailData.ConsumerHotline">
                  <view class="stit">客服电话</view>
                  <view class="scon">{{ quanDetailData.ConsumerHotline }}</view>
                </view>
                <block v-if="quanDetailData.RemarkList.length > 0">
                  <template v-for="(item, index) in quanDetailData.RemarkList">
                    <view :key="index" class="bar" v-if="item.IsShowOnPage">
                      <view class="stit">{{ item.DescName }}</view>
                      <view class="scon">{{ item.DescValue }}</view>
                    </view>
                  </template>
                </block>
                <view class="bar" v-if="quanDetailData.UseDesc">
                  <view class="stit">使用须知</view>
                  <mc-richtext class="scon" :text="quanDetailData.UseDesc"></mc-richtext>
                </view>
              </view>
              <!-- 适用范围 -->
              <view class="item mgt34" v-if="quanDetailData.copyJoinShopList.length > 0">
                <view class="tit marb0">适用范围</view>
                <view v-for="(item, index) in quanDetailData.copyJoinShopList" :key="index" class="shopItembar">
                  <view :class="'shopitemtog ' + (item.firisOpen ? 'collapse' : 'open')" @click="handleMallToggle" :data-index="index">
                    <text class="sname">{{ item.Name }}</text>
                    <text class="showtog">{{ item.firisOpen ? '收起' : '展开' }}</text>
                  </view>
                  <view class="shopitemcon" :style="item.firisOpen ? 'max-height:30000rpx' : 'max-height:0'">
                    <view v-for="(itemJ, idx) in item.JoinShopList" :key="idx" :class="'foot-item ' + (itemJ.isOpen ? 'open' : 'collapse')">
                      <view class="foot-item-tit notUsed">
                        <view>{{ itemJ.Name }}</view>
                        <view class="shop-count">（{{ itemJ.shopList.length }}）</view>
                      </view>
                      <view class="foot-item-list" :id="'board' + idx">
                        <view v-for="(itemS, indexS) in itemJ.shopList" :key="indexS" class="foot-tag-item" :id="'sbord_' + indexS" @click="gotoDetail" :data-mallid="itemS.MallID" :data-url="'v/shop/detail/detail?id=' + itemS.ID">
                          {{ itemS.Name }}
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
            <view class="modal-btn--quan modal-btn-confirm font16" @click.stop="btnConfirm">知道了</view>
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
      async GetRuleTemplate(id, quanExtData, groupId) {
        const postData = {
          RuleID: id,
        }
        if (groupId && groupId > 0) {
          postData.GroupID = groupId
        } else {
          postData.MallID = this.mid
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponRule/GetRuleTemplate`,
          data: postData,
        })
        if (res.d) {
          const detail = res.d

          // 券扩展数据带入到券详情数据中，为了判断显示领取按钮
          detail.quanExtData = quanExtData

          // 商户logo处理
          detail.LogoList = this.GetLogo(detail)

          // 券小icon展示
          detail.iconName = this.getIconName(detail.Type, true, detail.PlatformType)
          detail.TypeDesc = this.getIconName(detail.Type, false, detail.PlatformType)

          // 特定券类型添加描述字段
          const descObj = this.GetRightDesc(detail)
          detail.isSupportMulti = descObj.isSupportMulti
          detail.isShowRight = descObj.isShowRight
          detail.text = descObj.text
          detail.unit = descObj.unit
          detail.toastType = 1

          // 使用时间段
          detail.PartTimeList = detail.PartTimeList || []
          detail.DPTList = detail.DPTList || []
          detail.resPartTime = this.GetUseTimeObj(detail.PartTimeList, detail.DPTList)

          // 券核销商户包装成：商场->商户类型->商户 三级结构
          const joinMallList = detail.JoinMallList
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

              for (var n in detail.JoinShopList) {
                if (joinMallList[i].ID == detail.JoinShopList[n].MallID) {
                  joinMallList[i].JoinShopList.push(detail.JoinShopList[n])
                }
              }
            }
            // 按照商户类型分类
            for (var m in joinMallList) {
              var map = {}
              var dest = []

              for (var k = 0; k < joinMallList[m].JoinShopList.length; k++) {
                var ai = joinMallList[m].JoinShopList[k]

                if (!map[ai.CommercialTypeID]) {
                  dest.push({
                    ID: ai.CommercialTypeID,
                    Name: ai.CommercialTypeName,
                    shopList: [ai],
                  })
                  map[ai.CommercialTypeID] = ai
                } else {
                  for (var j = 0; j < dest.length; j++) {
                    var dj = dest[j]

                    if (dj.ID == ai.CommercialTypeID) {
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

          // 备用字段
          detail.RemarkList = this.GetRemarkList(detail)

          this.quanDetailData = detail
          this.hiddenDetailModal = false
          this.scrollTop = 0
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

      // 获取使用时间段
      GetUseTimeObj(PartTimeList, DPTList) {
        const _partTimeList = PartTimeList || []

        const _dPTList = DPTList || []

        const res = []

        if (_dPTList.length === 0) {
          let tempW = ''

          _partTimeList.forEach((item, index) => {
            tempW += `${this.GetWeekInfo(item)}${index === _partTimeList.length - 1 ? '' : ' '}`
          })

          res.push({
            weekText: tempW,
            timeText: [],
          })
          return res
        }

        const resTemp = []
        PartTimeList.forEach((item, index) => {
          let _str = ''

          if (DPTList.length > 0) {
            const tempTimeArr = DPTList.filter((d) => d.Week === item)
            _str = ''

            for (let i = 0, len = tempTimeArr.length; i < len; i++) {
              _str += `${this.GetTime(tempTimeArr[i].TimeBegin)}-${this.GetTime(tempTimeArr[i].TimeEnd)}${i === len - 1 ? '' : '$'}`
            }

            resTemp.push({
              weekText: this.GetWeekInfo(item),
              timeText: _str,
            })
          }
        })
        const hasWeekCal = []

        for (let i = 0, len = resTemp.length; i < len; i++) {
          if (hasWeekCal.indexOf(resTemp[i].timeText) > -1) {
            continue
          }

          const temp = resTemp.filter((item) => (item.timeText = resTemp[i].timeText))
          let timeTemp = ''
          let _strT = ''

          for (let j = 0, len1 = temp.length; j < len1; j++) {
            if (timeTemp === '') {
              timeTemp = temp[j].timeText
            }

            _strT += `${temp[j].weekText}${j === len1 - 1 ? '' : ' '}`
          }

          hasWeekCal.push(resTemp[i].timeText)
          res.push({
            weekText: _strT,
            timeText: timeTemp.split('$'),
          })
        }

        return res
      },

      // 获取周信息
      GetWeekInfo(num) {
        let str = ''

        switch (num) {
          case 1:
            str = '周一'
            break

          case 2:
            str = '周二'
            break

          case 3:
            str = '周三'
            break

          case 4:
            str = '周四'
            break

          case 5:
            str = '周五'
            break

          case 6:
            str = '周六'
            break

          case 7:
            str = '周日'
            break

          default:
            str = '周一'
            break
        }

        return str
      },

      // 获取时间信息
      GetTime(str) {
        const _str = str || ''

        if (_str == '' || _str.split(':').length < 2) {
          return _str
        }

        return `${_str.split(':')[0]}:${_str.split(':')[1]}`
      },

      // 获取备用字段
      GetRemarkList(item) {
        const maxC = 10
        const list = []

        for (let i = 1; i <= maxC; i++) {
          const AttrString = `Remark${i}`
          const model = item[AttrString]

          if (model !== undefined && model != null) {
            list.push({
              DescName: model.DescName,
              DescValue: model.DescValue || '',
              IsShowOnPage: model.IsShowOnPage || false,
            })
          }
        }

        return list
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
        width: 252rpx;
        height: 80rpx;
        line-height: 80rpx;
        margin: 0 12rpx;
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
</style>
