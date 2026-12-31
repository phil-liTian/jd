<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="券详情"></mc-head>
    <!-- 主体内容 -->
    <view @click.stop="cancelCopy">
      <view class="couponbagDetail" :style="wrapStyle + ';'" v-if="showPage">
        <view class="list">
          <view class="linner">
            <!-- 顶部 -->
            <view class="detail-head mart10">
              <!-- 券基础信息 -->
              <view class="event_bar event_bar2 no-shadow">
                <view class="cinner">
                  <view class="cinner-con">
                    <view class="left_inner">
                      <view class="pics">
                        <view class="img pics-only">
                          <image :src="initData.shopLogo.resourceUrl"></image>
                        </view>
                      </view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ initData.activityName }}</view>
                      <view class="event_sub" v-if="initData.Subtitle">
                        {{ initData.Subtitle }}
                      </view>
                    </view>
                    <view class="right_inner_wrap">
                      <view class="right_inner">
                        <view class="tit">{{ initData.text }}</view>
                        <view class="val">{{ initData.unit }}</view>
                      </view>
                      <view class="right_inner_txt" v-if="initData.shopList.length > 1"> 多商户适用 </view>
                    </view>
                  </view>
                  <view class="event_tip fc_default">
                    {{ initData.ValidityPeriodDesc }}
                  </view>
                </view>
              </view>
              <!-- 分割线 -->
              <view class="detail-head-line"></view>
              <!-- 券核销信息 -->
              <view class="detail-inner">
                <!-- 该券未开启券核销依据定位限制核销范围功能 或者 开启了限制功能但是距离校验通过 -->
                <template>
                  <view class="ercode-inner">
                    <!-- wx:else <canvas style='opacity:0;' class='ercode-type1' canvas-id='qrcanvas' wx:if='{{!CavsUrl}}'></canvas> -->
                    <view class="ercode-type1">
                      <image class="img" :src="initData.CavsUrl"></image>
                    </view>
                    <view class="status-mask" v-if="initData.useState == 2 || initData.receiveState == 3 || initData.receiveState == 4">
                      <view class="status" v-if="initData.useState == 2">
                        <icon type="success" size="65"></icon>
                        <view class="txt c_suc">使用成功</view>
                      </view>
                      <view class="status" v-if="initData.receiveState == 3">
                        <view class="icon icon-time"></view>
                        <view class="txt c_normal">已过期</view>
                      </view>
                      <view class="status" v-if="initData.receiveState == 4">
                        <view class="icon icon-time"></view>
                        <view class="txt c_normal">未生效</view>
                      </view>
                    </view>
                  </view>
                  <view @click.stop="preventTouchMove" :class="['card-no', { disabled: initData.disabled }]" @longtap="showCopyBtn">
                    {{ initData.SplitVCode }}
                  </view>
                </template>
                <!-- 有效期状态 -->
                <view class="detail-time">
                  <view v-if="initData.useState == 2" class="ptag-status">已使用</view>
                  <view v-if="initData.receiveState == 3" class="ptag-status">已过期</view>
                  <view v-if="initData.receiveState == 4" class="ptag-status">未生效</view>
                </view>
              </view>
            </view>
            <!-- 底部 -->
            <view class="detail-middle">
              <view class="tag-wrap">
                <view class="detail-middle-title font16">券详情</view>
              </view>
              <view class="middle-item" v-if="initData.Desc != ''">
                <view class="middle-item-tit font12">券内容</view>
                <view class="middle-item-content rich-text">
                  <mc-richtext :text="initData.Desc"></mc-richtext>
                </view>
              </view>
              <view class="middle-item" v-if="initData.desc != ''">
                <view class="middle-item-tit font12">使用须知</view>
                <view class="middle-item-content rich-text">
                  <mc-richtext :text="initData.desc"></mc-richtext>
                </view>
              </view>
              <template v-if="initData.copyJoinShopList.length">
                <view class="detail-middle-title font16 middle-up">适用范围</view>
                <view class="item mgt34" v-if="initData.copyJoinShopList.length > 0">
                  <!-- <view class="tit marb0">适用范围</view> -->
                  <view v-for="(item, index) in initData.copyJoinShopList" :key="index" class="shopItembar">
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
              </template>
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
    data() {
      return {
        // 验证蒙层相关
        showStatusMask: false, // 是否显示蒙层
        showStatus: 0, // 蒙层状态码

        // 券ID
        couponID: '',

        // 首页基础路径
        home_mDomain: '',

        // 券详情数据
        initData: {},
        // 券适用商户列表
        applyMerchList: [],

        // 是否隐藏弹窗
        isshowAlert: true,
        // 是否隐藏复制券码按钮
        hiddenCopyBtn: true,
        //是否显示口令核销确定按钮
        showSureBtn: false,
        hideSureBtn: false,
        //是否点击了口令核销确定按钮 防止点击过快连续触发
        isClick: false,
        //口令数值
        codeVal: '',
        code: '', //券码
        couponStatus: '', //券码状态
        showPage: false, //是否展示也页面
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
      ...mapState({}),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.home_mDomain = `${this.domain}a/home`
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.showStatusMask = false
      this.couponID = this.$Route.query.couponID || 0
      this.code = this.$Route.query.code || 0
      this.couponStatus = this.$Route.query.status || 0
      this.getDetail()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this.handlePullRefresh()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      return this.shareData
    },
    methods: {
      // 根据券ID查询券详情
      async getDetail() {
        const res = await this.$axios({
          url: 'api/cougethub/alipay/getActivityDetail',
          data: {
            id: this.couponID,
            couponCode: this.code,
          },
        })
        if (res?.m == 1 && res?.d?.data) {
          const tempData = res.d?.data
          tempData.Subtitle = `满${tempData.floorAmount}元可用`
          tempData.ValidityPeriodDesc = tempData.useTmeType == 1 ? `${tempData.validBeginTime}-${tempData.validEndTime}内有效` : `券领取后${tempData.validDaysAfterReceive}天内使用`
          const size = this.$common.rpx2px(368)
          tempData.CavsUrl = this.domain + 'a/home/' + this.mid + '/service/CreateQrCode?code=' + this.code + '&w=' + size + '&h=' + size
          tempData.SplitVCode = (this.code || '').replace(/&nbsp;/gi, ' ')
          if (tempData.useState == 2 || tempData.receiveState == 3 || tempData.receiveState == 4) {
            tempData.disabled = true
          } else {
            tempData.disabled = false
          }
          if (tempData.type == 1) {
            tempData.text = tempData.amount
            tempData.unit = '元'
            tempData.Desc = `${tempData.amount}元满减券一张，满${tempData.floorAmount}元使用`
          } else {
            tempData.text = tempData.amount
            tempData.unit = '折'
            tempData.Desc = `${tempData.amount}折折扣券一张，满${tempData.floorAmount}元使用`
          }
          this.Sa = {
            ...this.Sa,
            sid: '',
            id: this.couponID,
            tit: '券详情',
          }
          //整理商户信息
          this.GetShop(tempData)

          this.initData = tempData
          this.showPage = true
        } else {
          this.$common.showToast(res?.d?.msg || '请求失败')
          this.showPage = false
        }
      },

      // 根据券ID获取商户信息
      async GetShop(tempData) {
        const defImg = 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处
        const w = 72
        const h = w
        const LogoList = [
          {
            url: this.$common.formatImgUrl(defImg, w, h, 1, 100, '_raw'),
            isDefaultPics: true,
          },
        ]
        const joinMallList = [{ ID: this.mid, name: tempData.mallName, Logo: '' }]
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

            for (var n in tempData.shopList) {
              joinMallList[i].JoinShopList.push(tempData.shopList[n])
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

          tempData.copyJoinShopList = joinMallList
        }
        this.initData.LogoList = LogoList
      },

      // 刷新上一页数据
      changeParentData() {
        var pages = getCurrentPages() //当前页面栈
        if (pages.length > 1) {
          var beforePage = pages[pages.length - 2] //获取上一个页面实例对象
          if (beforePage.changeData) {
            beforePage.changeData() //触发父页面中的方法
          }
        }
      },
      // 下拉刷新执行逻辑
      handlePullRefresh() {
        uni.stopPullDownRefresh()
        this.IsAuth = 0
        this.showStatusMask = false
        this.closeGetTimer()
        this.getDetail()
      },

      // 长按券码显示复制券码按钮
      showCopyBtn() {
        this.hiddenCopyBtn = false
      },

      // 点击复制券码按钮
      copyVcode(e) {
        this.$common.setClipboardData(e.currentTarget.dataset.code).then(() => {
          this.hiddenCopyBtn = true
        })
      },

      // 点击其他区域隐藏复制券码按钮
      cancelCopy(e) {
        this.hiddenCopyBtn = true
      },

      // 商场 - 展开/收起
      handleMallToggle(e) {
        var idx = e.currentTarget.dataset.index
        this.initData.copyJoinShopList[idx].firisOpen = !this.initData.copyJoinShopList[idx].firisOpen
        this.initData = Object.assign({}, this.initData)
      },

      // 商户 - 更多
      handleShopMore(e) {
        var index = e.currentTarget.dataset.index
        var idx = e.currentTarget.dataset.idx
        this.initData.copyJoinShopList[index].JoinShopList[idx].isOpen = !this.initData.copyJoinShopList[index].JoinShopList[idx].isOpen
        this.initData.copyJoinShopList[index].JoinShopList[idx].isShow = false
        this.initData = Object.assign({}, this.initData)
        this.$forceUpdate()
      },

      // 点击商户跳转到商户详情页
      gotoDetail(e) {
        const id = e.currentTarget.dataset.id
        const mallid = e.currentTarget.dataset.mallid
        if (mallid == this.mid) {
          const url = 'v/shop/detail/detail?id=' + id
          this.$common.goRoutePage({
            url,
          })
        }
      },

      // 点击复制赠送链接按钮
      copyGiftLink() {
        this.copyLink()
      },

      // 复制链接
      copyLink() {
        this.$common.setClipboardData(this.donationUrl).then(() => {
          this.$common.showToast('复制成功，快去粘贴送给好友吧')
        })
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fbfbfb;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/coupon.scss';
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

  .couponbagDetail {
    .linner {
      padding: 20rpx 30rpx 60rpx;
    }
    .detail-head {
      width: 100%;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .detail-head-line {
        width: 100%;
        height: 2rpx;
        border-bottom: 2rpx dashed $bg-gray-color;
        position: relative;

        &::before {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          left: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }

        &::after {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          right: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }
      }

      // .detail-head-time {
      //   padding-bottom: 27rpx;

      //   .detail-head-notUsed {
      //     padding: 30rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //   }

      //   .detail-head-hasUsed {
      //     padding: 30rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //     position: relative;

      //     > view {
      //       text {
      //         color: $gray-300;
      //       }

      //       .sj {
      //         color: $theme-color;
      //       }
      //     }

      //     image {
      //       position: absolute;
      //       bottom: -26rpx;
      //       right: 0;
      //       width: 100rpx;
      //       height: 100rpx;
      //       opacity: 0.5;
      //     }
      //   }

      //   .detail-head-beOver {
      //     padding: 50rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //     position: relative;

      //     image {
      //       position: absolute;
      //       bottom: -50rpx;
      //       right: 0;
      //       width: 100rpx;
      //       height: 100rpx;
      //       opacity: 0.5;
      //     }
      //   }
      // }
    }

    .detail-middle {
      margin-top: 16rpx;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      padding: 38rpx 32rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .detail-middle-title {
        font-weight: bold;
      }
      .middle-up {
        margin-top: 68rpx;
      }
      .middle-item {
        margin: 32rpx 0 0;

        .middle-item-tit {
          color: $gray-300;
          line-height: 24rpx;
          margin-bottom: 12rpx;
        }

        .middle-item-content {
          color: $gray-500;
          font-size: $h4-font-size;
          &:not(.rich-text) {
            line-height: 34rpx;
          }
          .rich-text {
            line-height: 1.4;
          }
          .text-wrap {
            margin-bottom: 16rpx;
            color: #444;
            &:last-child {
              margin-bottom: 0;
            }
            .big-text {
              font-size: 28rpx;
            }
            .small-text-list {
              font-size: 20rpx;
              margin-top: 12rpx;
              display: flex;
              align-items: center;
              flex-wrap: wrap;
              .small-text {
                display: flex;
                align-items: center;
                justify-content: center;
                background: #f1f1f1;
                border: 2rpx solid #e8e8e8;
                border-radius: 18rpx;
                margin-right: 10rpx;
                padding: 0 10rpx;
              }
            }
          }
        }
      }

      .foot-item {
        margin: 36rpx 0 0;
        position: relative;
        .foot-item-tit {
          display: flex;
          align-items: flex-end;
          font-size: $h4-font-size;
          color: $gray-300;
          // margin: 0 30rpx;
          position: relative;
          .shop-count {
            color: $gray-200;
            font-size: $h5-font-size;
          }
          // &.hasUsed {
          //   display: inline-block;
          //   padding-right: 25rpx;

          //   &::after {
          //     display: block;
          //     content: '';
          //     width: 12rpx;
          //     height: 12rpx;
          //     border: #999 solid;
          //     border-width: 1rpx 1rpx 0 0;
          //     transform: rotate(-45deg);
          //     position: absolute;
          //     top: 12rpx;
          //     right: 0;
          //   }
          // }

          &.notUsed {
            .toggle-name {
              float: right;
              padding-right: 25rpx;
              position: relative;

              &::after {
                display: block;
                content: '';
                width: 12rpx;
                height: 12rpx;
                border: #999 solid;
                border-width: 1rpx 1rpx 0 0;
                transform: rotate(-45deg);
                position: absolute;
                top: 12rpx;
                right: 0;
              }
            }
          }
        }
        .foot-item-tit-bt {
          margin-top: 10rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .toggle-name {
            float: none;
          }
        }
        .foot-item-list {
          margin-top: 32rpx;
          max-height: 6000rpx;
          transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);

          .foot-tag-item {
            display: inline-block;
            font-size: $h5-font-size;
            color: $theme-color;
            background: rgba(254, 242, 223, 0.8);
            padding: 0 20rpx;
            margin: 0 20rpx 24rpx 0;
            border-radius: 20rpx;
            line-height: 36rpx;
          }
        }

        &.collapse {
          // .hasUsed {
          //   &::after {
          //     top: 6rpx;
          //     transform: rotate(135deg);
          //   }
          // }

          .notUsed {
            .toggle-name {
              &::after {
                top: 6rpx;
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
    }

    .detail-foot {
      margin-top: 20rpx;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      padding: 30rpx $padlr_normal;

      .detail-foot-h2 {
        font-weight: bold;
      }

      .foot-item {
        margin: 20rpx 0 0;

        .foot-item-tit {
          display: flex;
          align-items: flex-end;
          font-size: $h4-font-size;
          color: $gray-300;
          position: relative;
          .shop-count {
            color: $gray-200;
            font-size: $h5-font-size;
          }
          // &.hasUsed {
          //   display: inline-block;
          //   padding-right: 25rpx;

          //   &::after {
          //     display: block;
          //     content: '';
          //     width: 12rpx;
          //     height: 12rpx;
          //     border: #999 solid;
          //     border-width: 1rpx 1rpx 0 0;
          //     transform: rotate(-45deg);
          //     position: absolute;
          //     top: 12rpx;
          //     right: 0;
          //   }
          // }

          &.notUsed {
            .toggle-name {
              float: right;
              padding-right: 25rpx;
              position: relative;

              &::after {
                display: block;
                content: '';
                width: 12rpx;
                height: 12rpx;
                border: #999 solid;
                border-width: 1rpx 1rpx 0 0;
                transform: rotate(-45deg);
                position: absolute;
                top: 12rpx;
                right: 0;
              }
            }
          }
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
          margin-top: 20rpx;
          max-height: 6000rpx;
          transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);

          .foot-tag-item {
            display: inline-block;
            font-size: $h5-font-size;
            color: $theme-color;
            background: rgba(254, 242, 223, 1);
            padding: 0 20rpx;
            margin: 0 10rpx 20rpx 0;
            border-radius: 20rpx;
            line-height: 40rpx;
          }
        }

        &.collapse {
          // .hasUsed {
          //   &::after {
          //     top: 6rpx;
          //     transform: rotate(135deg);
          //   }
          // }

          .notUsed {
            .toggle-name {
              &::after {
                top: 6rpx;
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
    }
  }

  // .couponbag-btn {
  //   width: 100%;
  //   padding: 20rpx $padlr_normal;
  //   position: fixed;
  //   bottom: 0;
  //   background-color: $block-bg-white;

  //   .use-btn {
  //     width: 100%;
  //     height: 80rpx;
  //     line-height: 80rpx;
  //     text-align: center;
  //     font-size: $h3-font-size;
  //     border-radius: 40rpx;
  //     color: $white;
  //     background: $btn-bg;
  //   }

  //   &.couponbag-btn-two {
  //     overflow: hidden;

  //     .cancel-btn {
  //       background: none;
  //       border: 1rpx solid #ddd;
  //       color: #333;
  //     }

  //     .use-btn {
  //       float: left;
  //       width: 44%;
  //       margin-left: 4%;
  //     }
  //   }
  // }

  .cuponAlert {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);

    .alertBox {
      width: 86%;
      background-color: $block-bg-white;
      border-radius: 32rpx;
      position: relative;
      transform: translate(-50%, -50%);
      top: 50%;
      left: 50%;

      .ewm {
        width: 74%;
        margin: 0 auto;
        padding: 60rpx 0;
        text-align: center;

        .ewmTitle {
          margin: 0 10rpx;
          font-size: 44rpx;
          color: $gray-500;
        }

        .ermImg {
          width: 368rpx;
          height: 368rpx;
          margin: 40rpx auto 0;

          image {
            width: 100%;
            height: 100%;
          }
        }

        .ermImg2 {
          height: 148rpx;
          margin: 40rpx auto 20rpx;

          image {
            width: 100%;
            height: 100%;
          }
        }

        .ewmNum {
          margin-top: 10rpx;
          color: $gray-500;
          font-size: $h3-font-size;
        }

        .ewmInput {
          margin-top: 40rpx;
          height: 88rpx;
          border-radius: 44rpx;
          border: 1rpx solid #ddd;
          position: relative;

          input {
            margin: 0 40rpx;
            height: 100%;
            font-size: $h3-font-size;
            color: $black;
            text-align: left;
          }

          .cfCode {
            position: absolute;
            right: 10rpx;
            top: 10rpx;
            line-height: 68rpx;
            padding: 0 30rpx;
            border-radius: 40rpx;
            font-size: $h5-font-size;
            color: $white;
            background: $btn-bg;
          }
        }
      }

      .closeBtn {
        position: absolute;
        bottom: -150rpx;
        left: 50%;
        margin-left: -40rpx;
        width: 80rpx;
        height: 80rpx;
        border-radius: 40rpx;
        border: 1rpx solid #fff;

        &::before {
          display: block;
          content: '';
          width: 40rpx;
          height: 4rpx;
          background-color: $block-bg-white;
          transform: rotate(135deg);
          margin: 36rpx 0 0 18rpx;
          position: absolute;
        }

        &::after {
          display: block;
          content: '';
          width: 40rpx;
          height: 4rpx;
          background-color: $block-bg-white;
          transform: rotate(45deg);
          margin: 36rpx 0 0 18rpx;
          position: absolute;
        }
      }
    }
  }

  // .couponbag-btn {
  //   padding-bottom: calc(20rpx + var(--safe-bottom)) !important;
  // }

  .pdrbtn {
    padding-right: 116rpx;
  }

  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }

  .cfCode {
    opacity: 0;
  }

  @keyframes fadeIn {
    from {
      opacity: 0;
    }

    to {
      opacity: 1;
    }
  }

  .fadeIn {
    animation-name: fadeIn;
  }

  @keyframes fadeOut {
    from {
      opacity: 1;
    }

    to {
      opacity: 0;
    }
  }

  .fadeOut {
    animation-name: fadeOut;
  }

  .pdrbtn {
    padding-right: 116rpx;
  }

  .XBottmon {
    padding-bottom: 68rpx;
  }

  // 券详情
  @keyframes rotation_animate {
    from {
      transform: rotate(0deg);
    }
    to {
      transform: rotate(360deg);
    }
  }

  .detail-inner {
    position: relative;
    padding: 40rpx 0;
    .card-no {
      position: relative;
      padding: 18rpx 0 24rpx;
      font-size: $h1-font-size;
      text-align: center;
      color: $gray-500;
      word-break: break-all;
      font-weight: 550;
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
        margin-top: 16rpx;
        line-height: 1.4;
        font-size: $h4-font-size;
        color: $gray-500;
        word-break: break-all;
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
      }
      .count-time {
        font-size: $h4-font-size;
        color: $gray-300;
        margin-top: 27rpx;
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
      padding: 20rpx 0 73rpx;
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
      justify-content: center;
      min-height: 368rpx;
      .img {
        width: 100%;
        height: 100%;
      }
      .ercode-type1 {
        display: inline-block;
        width: 368rpx;
        height: 368rpx;
      }
      .ercode-type2 {
        display: inline-block;
        width: 100%;
        height: 148rpx;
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
    .detail-time {
      text-align: center;
      .useful-date {
        font-size: $h5-font-size;
        color: $gray-300;
      }
      .expire-date {
        font-size: $h5-font-size;
        color: $gray-300;
        margin-top: 15rpx;
      }
      .ptag-status {
        font-size: $h4-font-size;
        color: $gray-300;
      }
    }
    .donbox {
      text-align: center;
      color: $theme-color;
      padding: 60rpx 0 10rpx;
      font-size: 28rpx;
      font-weight: bold;
      @include flexform();
      .uicon-giftIcon {
        font-size: 30rpx;
        margin-right: 10rpx;
      }
    }
  }
  .archdonatepop {
    position: fixed;
    top: 50%;
    left: 10%;
    margin-top: -474rpx;
    // transform: translate(-50%, -50%);
    z-index: 100;
    width: 80%;
    .con {
      background: #fff;
      border-radius: 16px;
      padding: 21px 15px 18px;
      text-align: center;
      .tit {
        color: #333;
        font-weight: bold;
        text-align: center;
        font-size: 18px;
      }
      .pic {
        width: 182px;
        height: 141px;
        display: block;
        margin: 20px auto;
      }
      .word {
        font-size: 14px;
        color: #999;
        text-align: center;
        line-height: 20px;
      }
      .actbtns {
        .copybtn {
          display: flex;
          width: 190px;
          height: 40px;
          justify-content: center;
          align-items: center;
          font-size: 16px;
          color: $theme-color;
          background: transparent;
          border: 1px $theme-color solid;
          border-radius: 40px;
          margin: 16px auto 0;
          .uicon-lianjie {
            margin-right: 15rpx;
          }
        }
        .sendbtn {
          display: flex;
          width: 190px;
          height: 40px;
          justify-content: center;
          align-items: center;
          font-size: 16px;
          font-weight: bold;
          color: #fff;
          background-image: $btn-bg;
          border-radius: 40px;
          margin: 16px auto 0;
          position: relative;
          .uicon-haoyou {
            margin-right: 15rpx;
          }
        }
      }
    }
    .uicon-close {
      margin: 40px auto 0;
      text-align: center;
      display: block;
      &:before {
        font-size: 70rpx;
        color: #fff;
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
    width: 486rpx;
    margin: 6rpx auto 30rpx;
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
      margin: 8rpx auto 30rpx;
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
      margin: 0 0 10rpx 0;
      text-align: center;
      padding: 0 32rpx;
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

  // 业务自定义参数
  .detail-business {
    margin-top: 16rpx;
    background-color: $block-bg-white;
    border-radius: 16rpx;
    padding: 38rpx 32rpx;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
    .business-item-wrap {
      margin-bottom: 24rpx;
      &:last-child {
        margin-bottom: 0;
      }
      .business-item {
        margin-bottom: 12rpx;
        &:last-child {
          margin-bottom: 0;
        }
        .item-label {
          font-size: 24rpx;
          color: #999;
          margin-bottom: 12rpx;
        }
        .item-value {
          font-size: 28rpx;
          color: #444;
        }
      }
    }
  }
</style>
