<template>
  <view>
    <mc-head title="领取记录"></mc-head>
    <view :class="['promotionCouponRecordList', { alipagebg: pageType == 'couponCenter' && tabsCur == 1 }]" :style="wrapStyle">
      <!-- 商场券以及支付宝券切换MP-ALIPAY -->
      <!-- #ifdef  MP-ALIPAY -->
      <view class="tabsView">
        <mc-tabs v-if="pageType == 'couponCenter'" :curtab="tabsCur" :tabsarr="tabsArr" @changetabs="changetabs"></mc-tabs>
      </view>
      <!-- #endif -->
      <view class="record-head" v-if="pageType != 'couponCenter'">
        <view :class="'record-head-item ' + (currentTab == index ? 'checked' : '')" v-for="(item, index) in navList" :key="index" @tap="checkednav(index)">{{ item.name }}</view>
      </view>
      <view class="pagebottom190" :style="{padding: '0px 16px'}" @scrolltolower="loadMore">
        <view v-for="(item, index) in listdata" :key="index" :class="tabsCur == 0 ? 'item' : 'itemali'">
          <template v-if="tabsCur == 0">
            <view :class="'item-status ' + item.couponStatusClass">{{ item.couponStatusText }}</view>
            <view class="item-top">
              <image class="img1" :src="item.Photo" v-if="pageType != 'couponCenter'"></image>
              <view class="pics" v-if="pageType == 'couponCenter'">
                <template v-for="(itemImg, index2) in item.joinShopList">
                  <image :key="index2" class="img" style="width: 80rpx; height: 80rpx" v-if="index2 < 4" :src="itemImg.logo"></image>
                </template>
              </view>
              <view class="item-top-right">
                <view class="right-title">{{ item.PromotionName }}</view>
                <view class="right-subtitle"
                  >{{ item.CVRName }} <text v-if="pageType != 'couponCenter'">X{{ item.Count }}</text>
                </view>
              </view>
            </view>
            <view class="item-bottom">
              <view class="bottom-time">{{ item.ReceiveTime }}</view>
              <view class="bottom-infor" v-if="item.ReceiveStatus == 4 || item.ReceiveStatus == 5">{{ item.ErrMess }}</view>
            </view>
          </template>
          <template v-else>
            <view class="tpview dis_box">
              <view class="tp_rig">
                <img class="tp_img" :src="item.shopLogo.resourceUrl" />
                <view class="tp_rig_tit">{{ item.shopName }}</view>
              </view>
              <view class="tp_lef dis_column">
                <view class="tp_lef_status">{{ item.couponStatusText }}</view>
                <view class="tp_lef_sub" v-if="item.failText != ''">{{ item.failText }}</view>
              </view>
            </view>
            <view class="btmview dis_box">
              <view class="btm_lef dis_column">
                <view class="btm_lef_tit">{{ item.quanName.name }}</view>
                <view class="btm_lef_sub"
                  ><view>{{ item.amount }}</view
                  ><view class="btm_lef_sub1">{{ item.type == 1 ? '元' : '折' }}</view></view
                >
              </view>
              <view class="btm_mid">
                <view class="btm_mid_tit">{{ item.activityName }}</view>
                <view class="btm_mid_sub">满 {{ item.floorAmount }}元可用</view>
              </view>
              <view class="btm_rig dis_column">
                <template v-if="item.receiveState == 2 || item.receiveState == 4">
                  <view class="btm_rig_tit" :data-item="item" @click="handleCouponDetail">{{ item.useQuanText }}</view>
                  <view :class="['btm_rig_sub', { btm_rig_sub_red: item.timeType == 1 }]">{{ item.time }}</view>
                </template>
              </view>
            </view>
          </template>
        </view>
        <view class="loadnew" id="loadmsg">
          {{ loadmsg }}
        </view>
        <view class="datanone" :style="'display:' + dataNone + ';background: #f4f4f4;'">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </view>
      <view class="flm-footer">
        <view class="tip" v-if="currentTab == 2">最终领取结果以系统实际发放结果为准</view>
        <button class="acct-btn font16" @click="handleCouponBtn"> 查看券包 </button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        loading: false,
        //加载状态
        pi: 1,
        ps: 10,
        loadmsg: '加载中',
        dataNone: 'none',
        loadlist: true,
        //是否加载列表，如果列表已到达尾部，不需要再加载
        listdata: [],
        //列表数据
        myCouponListURL: '',
        pageType: '', //领券中心同样的领取记录样式
        windowHeights: '',
        tabsArr: [
          { name: '商户券', cur: true, value: 3, type: 'paneTabs' },
          { name: '支付宝商家券', cur: false, value: 4, type: 'paneTabs' },
        ],
        tabsCur: 0,
        quanNameData: [
          { id: 1, name: '满减券' },
          { id: 2, name: '折扣券' },
        ],
        navList: [
          { name: '全部', type: 0 },
          { name: '领取成功', type: 1 },
          { name: '领取中', type: 3 },
          { name: '领取失败', type: 2 },
        ],
        currentTab: 0,
        searchType: 0,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.myCouponListURL = `v/coupon/mycoupon/index`
      this.pageType = this.options.pageType || ''
      this.tabsCur = this.options.tabscur || 0
      console.log(this.tabsCur)
      this.windowHeights = this.windowHeight - (this.statusBarHeight + 108 + (this.statusBarHeight == 44 ? 84 : 64))
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.resetLoadData()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    methods: {
      handleCouponDetail(e) {
        const item = e.currentTarget.dataset.item
        this.$common.goRoutePage({ url: `v/coupon/mycoupon/aliCouponDetails?code=${item.couponCode}&status=${item.useState}&couponID=${item.id}` })
      },
      handleCouponBtn() {
        if (this.tabsCur == 1) {
          // #ifdef MP-ALIPAY
          my.openVoucherList()
          // my.ap.openURL({
          //   url: 'alipays://platformapi/startapp?appId=20000021&a=lb&b=c',
          //   success: (res) => console.log('openURL success'),
          //   fail: (err) => my.alert({ title: 'openURL fail: ' + JSON.stringify(err) }),
          // })
          // #endif
        } else {
          this.$common.goRoutePage({ url: this.myCouponListURL })
        }
      },
      resetLoadData() {
        this.loadlist = true
        this.dataNone = 'none'
        this.pi = 1
        this.ps = 10
        this.loadmsg = ''
        this.listdata = [] //清空列表
        this.getList(true)
      },
      changetabs(e) {
        this.tabsCur = e.curIndex
        this.resetLoadData()
      },
      //领取状态筛选
      checkednav(index) {
        if (this.currentTab != index) {
          this.currentTab = index
          this.searchType = this.navList[index].type
          this.resetLoadData()
        }
      },
      /**
       * 加载更多
       */
      onReachBottom: function () {
        this.getList(false)
      },
      async getList(first) {
        //first:是否初次加载
        const self = this
        // uni.showLoading()
        if (!this.loadlist) {
          return
        }
        self.loading = true
        const passData = {
          MallID: self.$store.getters.mid,
          PageIndex: self.pi,
          PageSize: self.ps,
          mallId: self.$store.getters.mid,
        }
        let url = 'api/hui/Promotion/GetUserReveiveRecordList'
        if (self.pageType != 'couponCenter') {
          passData.PromotionID = ''
          passData.SearchType = self.searchType
        } else {
          if (this.tabsCur == 1) {
            url = 'api/cougethub/alipay/getActivityReceivedList'
          } else {
            url = 'api/cougethub/order/getList'
          }
        }

        const res = await this.$axios({ url: url, data: passData })
        if (res.m === 1) {
          // uni.hideLoading()
          var list = null //订单List

          if (res != null && res.d != null) {
            list = self.pageType == 'couponCenter' ? (res.d.data ? res.d.data.orderList : null) : res.d.UserReceiveList
          }
          if (list == null || self.$common.isNullOrEmpty(list)) {
            let loadmsg
            let dataNone = 'none'

            if (first) {
              loadmsg = ''
              dataNone = 'contents'
            } else {
              loadmsg = '- 以上为全部 -'
            }
            self.loadlist = false
            self.loadmsg = loadmsg
            self.dataNone = dataNone
          } else {
            let loadmsg
            let dataNone = 'none'

            if (list.length == 0) {
              if (first) {
                loadmsg = ''
                dataNone = 'contents'
              } else {
                loadmsg = '- 以上为全部 -'
              }
              self.loadmsg = loadmsg
              self.dataNone = dataNone
            } else {
              if (list.length < self.ps) {
                self.loadlist = false
                self.loadmsg = '- 以上为全部 -'
              }

              self.handel(list)
              self.pi += 1
            }
          }
          self.loading = false
        } else {
          // uni.hideLoading()
          self.$common.showToast(res.e)
        }
      },

      handel(data) {
        const self = this
        const list = self.listdata
        data.forEach((item) => {
          if (self.pageType == 'couponCenter') {
            if (this.tabsCur == 1) {
              let couponStatusClass = 'item-status--gray'
              let couponStatusText = '发券失败'
              let failText = ''
              switch (item.receiveState) {
                case 1:
                  couponStatusText = '发券中'
                  couponStatusClass = 'item-status--gray'
                  failText = '以实际发放结果为准'
                  break
                case 2:
                case 4:
                  couponStatusText = '发券成功'
                  couponStatusClass = 'item-status--green'
                  break
                case 3:
                  couponStatusText = '发券成功'
                  couponStatusClass = 'item-status--red'
                  item.ReceiveStatus = 4
                  failText = '已过期'
                  break
              }
              if (item.useState == 2) {
                item.useQuanText = '已使用'
              } else {
                item.useQuanText = '去使用'
              }
              item.quanName = this.quanNameData.find((items) => items.id == item.type)
              item.couponStatusClass = couponStatusClass
              item.couponStatusText = couponStatusText
              item.failText = failText
            } else {
              item.Photo = this.$common.formatImgUrl(item.Photo, 80, 80, 1, 100)
              item.ReceiveTime = this.$common.dateFormat(item.receiveTime, 'yyyy-MM-dd HH:mm:ss')
              let couponStatusClass = 'item-status--gray'
              let couponStatusText = '领取失败'

              switch (item.orderSendStatus) {
                case 1:
                  couponStatusText = '领取中'
                  couponStatusClass = 'item-status--gray'
                  break

                case 2:
                  couponStatusText = '领取成功'
                  couponStatusClass = 'item-status--green'
                  break

                case 3:
                  couponStatusText = '领取失败'
                  couponStatusClass = 'item-status--red'
                  item.ReceiveStatus = 4
                  break
              }

              item.couponStatusClass = couponStatusClass
              item.couponStatusText = couponStatusText
              item.PromotionName = this.$common.isNullOrEmpty(item.cvrName) ? '' : item.cvrName
              item.CVRName = this.$common.isNullOrEmpty(item.cvrTypeName) ? '--' : item.cvrTypeName
              const errStr = self.pageType == 'couponCenter' ? item.note : item.ErrMess
              item.ErrMess = this.$common.isNullOrEmpty(errStr) ? '领取超时' : errStr
              if (!!item.joinShopList && item.joinShopList.length > 0) {
                item.joinShopList.forEach((items) => {
                  items.logo = this.$common.formatImgUrl(items.logo, 80, 80, 1, 100, '_raw')
                })
              } else {
                item.joinShopList.push({
                  logo: this.$common.formatImgUrl(item.mallLogo, 72, 72, 1, 100, 'png'),
                })
              }
            }
          } else {
            item.Photo = this.$common.formatImgUrl(item.Photo, 80, 80, 1, 100)
            item.ReceiveTime = this.$common.dateFormat(item.ReceiveTime, 'yyyy-MM-dd HH:mm:ss')
            let couponStatusClass = 'item-status--gray'
            let couponStatusText = '领取失败'

            switch (item.ReceiveStatus) {
              case 1:
              case 2:
                couponStatusText = '领取中'
                couponStatusClass = 'item-status--gray'
                break

              case 3:
                couponStatusText = '领取成功'
                couponStatusClass = 'item-status--green'
                break

              case 4:
              case 5:
                couponStatusText = '领取失败'
                couponStatusClass = 'item-status--red'
                break
            }

            item.couponStatusClass = couponStatusClass
            item.couponStatusText = couponStatusText
            item.PromotionName = this.$common.isNullOrEmpty(item.PromotionName) ? '' : item.PromotionName
            item.CVRName = this.$common.isNullOrEmpty(item.CVRName) ? '--' : item.CVRName
            item.ErrMess = this.$common.isNullOrEmpty(item.ErrMess) ? '领取超时' : item.ErrMess
          }

          list.push(item)
        })
        self.listdata = list
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: $bg-gray-color;
  }
  .alipagebg {
    background-color: #fff !important;
  }
  .record-head {
    background: #fff;
    overflow: hidden;
    height: 96rpx;
    border-bottom: 1rpx solid #ececec;
    .record-head-item {
      float: left;
      width: 25%;
      text-align: center;
      line-height: 86rpx;
      font-size: 28rpx;
      color: #999;
      &.checked {
        color: $gray-500;
        &::after {
          content: '';
          height: 4px;
          background-color: #f5a623;
          display: block;
          border-radius: 2px;
          width: 30%;
          margin: 0 auto;
        }
      }
    }
  }
  .promotionCouponRecordList {
    width: 100vw;
    padding: 0 0rpx 32rpx;
    .tabsView {
      margin: 0 0 32rpx;
    }
    .item {
      position: relative;
      margin: 16rpx 0;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      box-shadow: 0 0 16rpx 0 rgba(0, 0, 0, 0.06);
      .item-status {
        height: 40rpx;
        width: 120rpx;
        position: absolute;
        border-radius: 0rpx 16rpx 0rpx 16rpx;
        font-size: 24rpx;
        text-align: center;
        line-height: 40rpx;
        right: 0rpx;
        letter-spacing: 1.07rpx;
      }
      .item-status--gray {
        color: $gray-400;
        background-color: rgba(96, 98, 102, 0.1);
      }
      .item-status--green {
        color: $common-color;
        background-color: rgba(69, 187, 68, 0.1);
      }
      .item-status--red {
        color: #f56c6c;
        background-color: rgba(245, 108, 108, 0.1);
      }
      .item-top {
        position: relative;
        align-items: center;
        display: flex;
        padding: 32rpx 24rpx;

        .img1 {
          margin-right: 16px;
          width: 80px;
          height: 80px;
          border-radius: 8px;
          overflow: hidden;
        }
        .pics {
          position: relative;
          display: flex;
          align-items: center;
          justify-content: center;
          width: 126rpx;
          margin-right: 24rpx;
          &.pics-auto {
            width: auto !important;
            max-width: 126rpx;
          }
          .img {
            float: left;
            &:not(:first-child) {
              margin-left: -45rpx;
            }
            width: 72rpx;
            height: 72rpx;
            border-radius: 50%;
            border: 2rpx $white solid;
            &.pics-default {
              background: $btn-bg;
            }
            &.pics-only {
              width: 80rpx;
              height: 80rpx;
              border: 0;
              &:not(.pics-default) {
                border-radius: 8rpx;
              }
            }
            &.disabled {
              filter: grayscale(100%);
            }
          }
        }
        .item-top-right {
          flex: 1;
          min-width: 0;
          .right-title {
            line-height: 20px;
            max-height: 40px;
            font-size: 32rpx;
            color: $gray-500;
            text-overflow: ellipsis;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
          }
          .right-subtitle {
            margin-top: 10px;
            color: $gray-300;
            font-size: 24rpx;
          }
        }
        ::after {
          width: calc(100% - 20px);
          height: 1px;
          background: #f4f4f4;
          display: block;
          content: '';
          position: absolute;
          left: 10px;
          right: 10px;
          bottom: 0;
        }
      }
      .item-bottom {
        display: flex;
        letter-spacing: 1.07rpx;
        font-size: 24rpx;
        justify-content: space-between;
        padding: 32rpx 24rpx;
        .bottom-time {
          color: $gray-300;
        }
        .bottom-infor {
          color: #909399;
        }
      }
    }
    .itemali {
      margin-bottom: 24rpx;
      .dis_box {
        display: flex;
        justify-content: space-between;
        align-items: center;
      }
      .dis_column {
        display: flex;
        align-items: center;
        flex-direction: column;
      }
      border-radius: 16rpx;
      .tpview {
        background: #fbe4e7;
        padding: 16rpx 32rpx;
        border-radius: 16rpx 16rpx 0 0;
        .tp_rig {
          display: flex;
          align-items: center;
          .tp_img {
            width: 80rpx;
            height: 80rpx;
            border-radius: 8rpx;
          }
          .tp_rig_tit {
            font-size: 22rpx;
            color: #444;
            font-weight: 600;
            margin-left: 16rpx;
            @include ellipsis(2);
          }
        }
        .tp_lef {
          font-size: 24rpx;
          color: #999;
          align-items: flex-end;
          white-space: nowrap;
          .tp_lef_status {
            color: #444;
          }
          .tp_lef_sub {
            font-size: 22rpx;
            margin-top: 6rpx;
          }
        }
      }
      .btmview {
        background: rgba(255, 239, 241, 1);
        border-radius: 0 0 16rpx 16rpx;
        padding: 32rpx;
        .btm_lef {
          color: #ff3b31;
          font-size: 22rpx;
          min-width: 20%;
          border-right: 2rpx dotted rgba(138, 57, 53, 0.5);
          padding-right: 24rpx;
          justify-content: center;
          margin-right: 24rpx;
          .btm_lef_tit {
            margin-bottom: 8rpx;
          }
          .btm_lef_sub {
            font-weight: 600;
            font-size: 48rpx;
            display: flex;
            flex-wrap: nowrap;
            .btm_lef_sub1 {
              font-size: 22rpx;
              margin-top: 22rpx;
              margin-right: 12rpx;
            }
          }
        }
        .btm_mid {
          width: 60%;
          .btm_mid_tit {
            width: 100%;
            font-size: 24rpx;
            color: #444;
            font-weight: 600;
            @include ellipsis(2);
            margin-bottom: 8rpx;
          }
          .btm_mid_sub {
            font-size: 22rpx;
            color: #999;
          }
        }
        .btm_rig {
          margin-left: 24rpx;
          width: 20%;
          .btm_rig_tit {
            font-size: 26rpx;
            color: #ff3b31;
            font-weight: 600;
            width: 128rpx;
            height: 56rpx;
            line-height: 56rpx;
            text-align: center;
            background: #fffdfd;
            border: 2rpx solid #ff3b31;
            border-radius: 28rpx;
            margin-bottom: 8rpx;
          }
          .btm_rig_sub {
            font-size: 22rpx;
            color: #999;
            text-align: center;
            @include ellipsis(2);
            &.btm_rig_sub_red {
              color: #ff3b31;
            }
          }
        }
      }
    }
  }
  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: $white;
    border-top: 1rpx solid $bg-gray-color;
    .tip {
      margin: -18rpx -32rpx 18rpx;
      padding: 20rpx 0;
      background: #fff7d6;
      font-size: 24rpx;
      color: #c8924b;
      text-align: center;
      line-height: 24rpx;
    }
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: $white;
      font-family: PingFangSC-Regular;
      background: $btn-bg;
    }
  }
</style>
