<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="更早的券"></mc-head>
    <!-- 主体内容 -->
    <view class="couponbagIndex">
      <!-- 查询条件 -->
      <view class="cuponbag-menu clearfix" :style="wrapStyle + ';background:#fff;'">
        <view class="cuponbag-menu-wrap clearfix">
          <view class="cuponType" @click="handleChangeType(true)">{{ currentTypeItem.name }}</view>
        </view>
      </view>
      <!-- 列表数据 -->
      <view class="list">
        <template v-if="isData">
          <view class="purchaselist" style="padding-top: 100rpx">
            <view class="topline">
              <view class="topline-main">以下是一年前过期或使用的券</view>
            </view>
            <view v-for="(item, index) in cuponbagListHis" :key="index" class="event_bar" :data-index="index" :data-url="'v/coupon/mycoupon/details?couponID=' + item.CouponID + '&dataType=1'" @click="gotoPage">
              <view class="cinner">
                <view class="cinner-con">
                  <view class="left_inner">
                    <view class="pics">
                      <view v-for="(itemImg, index2) in item.LogoList" :key="index2" :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '') + ' disabled'">
                        <image :src="itemImg.url"></image>
                      </view>
                    </view>
                  </view>
                  <view class="inner">
                    <view class="event_title">{{ item.Name }}</view>
                    <view class="event_sub" v-if="item.Subtitle"> {{ item.Subtitle }} </view>
                  </view>
                  <view v-if="item.UseState == 5" class="ptag-status">已作废</view>
                  <view v-else-if="item.State == 2 && item.UseState == 3" class="ptag-status">已冻结</view>
                  <view v-if="item.UseState == 1" class="ptag-status">已使用</view>
                  <view v-if="item.UseState == 2" class="ptag-status">已过期</view>
                </view>
                <template v-if="!(item.UseState == 1 || item.UseState == 2 || item.UseState == 5 || item.UseState == 6 || (item.State == 2 && item.UseState == 3))">
                  <view class="event_tip fc_default" v-if="item.ValidityPeriodDescNew">
                    {{ item.ValidityPeriodDescNew }}
                  </view>
                </template>
              </view>
            </view>
          </view>
          <view v-if="isOver && cuponbagListHis.length > 10" class="baseline" style="padding-bottom: 15px"> 我是有底线的 </view>
        </template>
        <view class="datanone" v-if="hasNoData">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png"></image>
            <view class="state font16">暂无数据</view>
          </view>
        </view>
      </view>
    </view>

    <!-- 券类型选择弹框 -->
    <view :class="['cuponTypePickerWrap', { active: showTypePicker }]" disable-scroll="true">
      <view :class="'cuponTypePicker animated ' + (isShowX ? 'fadeIn' : 'fadeOut')" @touchmove.stop.prevent="preventTouchMove" @click.stop="handleCancelType"> </view>
      <view @touchmove.stop.prevent="preventTouchMove" :class="'cuponTypePicker-box ' + (isShow ? 'slideInUp' : 'visHidden') + ' ' + (isShowD ? 'slideOutDown' : '')" style="animation-duration: 0.25s">
        <view class="picker-view-header">
          <view class="cancel">
            <view class="p-c-btn" @click.stop="handleCancelType">取消</view>
          </view>
          <view class="top-header-type">
            <view class="p-c-title">券类型</view>
          </view>
          <view class="submit">
            <view class="p-c-btn" @click.stop="handleSubmitType">确定</view>
          </view>
        </view>
        <view class="picker-view">
          <picker-view style="height: 150px" indicator-style="height: 50px;" :value="value" @change="handleSwipeType" @pickstart="handleStartType" @pickend="handleEndType">
            <picker-view-column class="picker-view-column">
              <view v-for="(item, index) in cuponTypeList" :key="index">
                {{ item.name }}
              </view>
            </picker-view-column>
          </picker-view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  const CUtil = require('../utils/index.js')
  export default {
    components: {},
    data() {
      return {
        // 是否重新加载列表数据
        isReload: false,

        // 券类型数据源
        cuponTypeList: [
          {
            name: '所有券',
            val: 0,
          },
          {
            name: '代金券',
            val: 1,
          },
          {
            name: '折扣券',
            val: 2,
          },
          {
            name: '兑换券',
            val: 3,
          },
          {
            name: '优惠券',
            val: 4,
          },
          {
            name: '停车券',
            val: 5,
          },
          {
            name: '入场券',
            val: 7,
          },
        ],
        // 当前选中的券类型
        currentTypeItem: {
          name: '所有券',
          val: 0,
        },
        //用作查询接口使用的券类型字段
        type: 0,
        // 券类型组件相关
        checkTypeItem: {
          name: '所有券',
          val: 0,
        },
        value: [0],
        showTypePicker: false,
        isShowX: false,
        isShow: false,
        isShowD: false,
        isScroll: false,

        //历史券列表数据
        cuponbagListHis: [],
        //每页显示的数量
        pageSize: 10,
        //最小ID
        minID: 0,
        //是否有数据
        isData: false,
        //是否结束加载数据
        isOver: false,
        //已加载数据数量
        LoadDataCount: 0,
        isDataTemp: false,
        hasNoData: false,
        //上拉加载更多的loading
        loading: false,
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.searchList()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      if (this.isReload) {
        this.isReload = false
        this.searchList()
      }
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this.handlePullRefresh()
    },
    /**
     * 页面相关事件处理函数--监听用户上拉动作
     */
    onReachBottom() {
      const { loading, isOver } = this
      if (loading || isOver) return
      this.loadMore()
    },
    methods: {
      /**
       * 设置页面数据 - 详情页面使用
       * 主要是设置isReload字段的值为true让页面onShow时判断是否重新加载列表数据
       * 其次是设置分页加载等相关字段为初始状态
       */
      changeData() {
        //从详情页返回，修改了记录，让页面重新加载数据
        this.isReload = true
        //最小ID
        this.minID = 0
        //是否有数据
        this.isData = false
        //是否结束加载数据
        this.isOver = false
        this.isScroll = false
        this.isDataTemp = false
        //已加载数据数量
        this.LoadDataCount = 0
        //历史券
        this.cuponbagListHis = []
      },

      // 券类型组件 - 显示与隐藏
      handleChangeType(isShow) {
        if (isShow) {
          this.showTypePicker = true
          this.isShowX = true
          this.isShowD = false
          setTimeout(() => {
            this.isShow = true
          }, 100)
        } else {
          this.isShowX = false
          this.isShowD = true
          setTimeout(() => {
            this.showTypePicker = false
            this.isShowD = false
            this.isShow = false
          }, 250)
        }
      },

      // 券类型组件 - 滑动获取当前券
      handleSwipeType(e) {
        const val = e.detail.value
        this.checkTypeItem = this.cuponTypeList[val[0]]
      },

      // 券类型组件 - 开始滑动
      handleStartType(e) {
        this.isScroll = true
      },

      // 券类型组件 - 结束滑动
      handleEndType(e) {
        this.isScroll = false
      },

      // 券类型组件 - 取消
      handleCancelType() {
        this.handleChangeType(false)
      },

      // 券类型组件 - 确定
      handleSubmitType() {
        if (this.isScroll) {
          return
        }
        this.handleCancelType()
        this.currentTypeItem = this.checkTypeItem
        this.type = this.currentTypeItem.val
        this.searchList()
      },

      /**
       * 获取所有券 - 历史券（更早的券）
       * SearchType: 4 表示查询一年前过期或使用的券
       */
      async GetHistoryCoupon() {
        if (this.isOver) return
        this.isOver = true

        const postData = {
          MinID: this.minID,
          PageSize: this.pageSize,
          PageType: 2,
          PageIndex: 1,
          SearchType: 4,
          MallID: this.mid,
        }
        if (this.type > 0) {
          postData.CouponTypeList = [this.type]
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetHistoryCoupon`,
          data: postData,
        })
        if (res.d == null) {
          this.isOver = true

          if (this.LoadDataCount == 0) {
            this.isData = this.isDataTemp
            this.hasNoData = !this.isDataTemp
          }

          return
        }

        this.isData = true
        const len = res.d.length
        const list = res.d
        let minid = 0 //设置已加载数据的数量

        this.LoadDataCount += len
        list.forEach((item) => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
          const defImg = item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处理

          item.LogoList = CUtil.GetLogo(item, defImg) //取得最小ID

          minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
        }) //加载数据 //是否结束下拉加载数据

        this.hasNoData = false
        this.isData = true
        this.cuponbagListHis = this.cuponbagListHis.concat(list)
        this.isOver = len < this.pageSize
        this.minID = minid
      },

      //获取分类券 - 历史券（更早的券）
      async GetCouponByType() {
        if (this.isOver) return
        this.isOver = true

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetCouponByType`,
          data: {
            MinID: this.minID,
            PageSize: this.pageSize,
            PageType: 2,
            PageIndex: 1,
            CouponTypeList: [this.type],
            SearchType: 4,
            MallID: this.mid,
          },
        })
        if (res.d == null) {
          this.isOver = true

          if (this.LoadDataCount == 0) {
            this.isData = this.isDataTemp
            this.hasNoData = !this.isDataTemp
          }

          return
        }

        this.isData = true
        const len = res.d.length
        const list = res.d
        let minid = 0

        //设置已加载数据的数量
        this.LoadDataCount += len
        list.forEach((item) => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
          const defImg = item.Type == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处理

          item.LogoList = CUtil.GetLogo(item, defImg) //券列表右侧描述

          const descObj = CUtil.GetRightDesc(item)
          item.isSupportMulti = descObj.isSupportMulti
          item.isShowRight = descObj.isShowRight
          item.text = descObj.text
          item.unit = descObj.unit //取得最小ID

          minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
        })

        //加载数据 //是否结束下拉加载数据
        this.hasNoData = false
        this.isData = true
        this.cuponbagListHis = this.cuponbagListHis.concat(list)
        this.isOver = len < this.pageSize
        this.minID = minid
      },

      // 查询列表数据
      searchList() {
        this.minID = 0
        this.LoadDataCount = 0
        this.isOver = false
        this.isData = false
        this.isDataTemp = false
        this.hasNoData = false
        this.cuponbagListHis = []
        if (this.type === 0) {
          // 所有券
          this.GetHistoryCoupon()
        } else {
          // 分类券
          this.GetCouponByType()
        }
      },

      // 下拉刷新执行逻辑
      handlePullRefresh() {
        uni.stopPullDownRefresh()
        //历史券
        this.cuponbagListHis = []
        //最小ID
        this.minID = 0
        //是否有数据
        this.isData = false
        //是否结束加载数据
        this.isOver = false

        this.searchList()
      },

      // 上拉加载
      loadMore() {
        if (this.type === 0) {
          // 所有券
          this.GetHistoryCoupon()
        } else {
          // 分类券
          this.GetCouponByType()
        }
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/coupon.scss';
  .datanone {
    padding-top: 200rpx;
  }
  .purchaselist {
    padding: 20rpx 32rpx 0;
  }
  .couponbagIndex {
    background: #ffffff;
    position: relative;
    .cuponbag-menu {
      z-index: 11;
      position: sticky;
      top: 0;
      left: 0;
      width: 100%;
      padding-left: $padlr_normal;
      padding-right: $padlr_normal;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .cuponType {
        color: $gray-400;
        float: left;
        font-size: $h4-font-size;
        position: relative;
        padding: 20rpx 30rpx 20rpx 0;
        &::after {
          content: '';
          display: inline-block;
          position: absolute;
          right: 6rpx;
          top: 50%;
          width: 12rpx;
          height: 12rpx;
          margin-top: -4rpx;
          border: #666 solid;
          border-width: 1rpx 1rpx 0 0;
          transform: translateY(-50%) rotate(135deg);
          pointer-events: none;
        }
      }
    }
    .baseline {
      display: block;
      width: 180rpx;
      margin: 30rpx auto 0;
      text-align: center;
      color: $gray-200;
      position: relative;
      padding-bottom: 30rpx;
      &::before {
        display: block;
        content: '';
        width: 80rpx;
        height: 1rpx;
        background: #ddd;
        position: absolute;
        top: 15rpx;
        left: -80rpx;
      }
      &::after {
        display: block;
        content: '';
        width: 80rpx;
        height: 1rpx;
        background: #ddd;
        position: absolute;
        top: 15rpx;
        right: -80rpx;
      }
    }
  }

  .cuponTypePickerWrap {
    visibility: hidden;
    position: relative;
    z-index: 999;
    &.active {
      visibility: visible;
    }
  }
  .cuponTypePicker {
    width: 100%;
    height: 100%;
    position: fixed;
    bottom: 0;
    background: rgba(0, 0, 0, 0.6);
    z-index: 12;
  }
  .cuponTypePicker-box {
    width: 100%;
    position: fixed;
    bottom: 0;
    background-color: $block-bg-white;
    border-radius: 24rpx 24rpx 0 0;
    z-index: 13;
    .picker-view-header {
      width: 100%;
      overflow: hidden;
      height: 88rpx;
      line-height: 88rpx;
      font-size: 30rpx;
      text-align: center;
      position: relative;
      border-bottom: 1rpx $border-gray-color solid;
      .cancel {
        color: $gray-300;
        position: absolute;
        left: 0;
      }
      .top-header-type {
        color: $gray-500;
        position: absolute;
        width: 150rpx;
        left: 50%;
        margin-left: -75rpx;
      }
      .submit {
        color: $theme-color;
        position: absolute;
        right: 0;
      }
      .p-c-btn,
      .p-c-title {
        height: 100%;
        padding: 0 30rpx;
      }
    }
    .picker-view {
      width: 100%;
      padding-top: 30rpx;
      padding-bottom: 80rpx;
    }
    .picker-view-column {
      text-align: center;
      line-height: 50px;
      font-size: 32rpx;
    }
  }
  .visHidden {
    visibility: hidden;
  }
  .animated {
    animation-duration: 0.25s;
    animation-fill-mode: both;
  }

  @keyframes slideInUp {
    from {
      transform: translate3d(0, 100%, 0);
      visibility: visible;
    }

    to {
      transform: translate3d(0, 0, 0);
    }
  }

  .slideInUp {
    animation-name: slideInUp;
  }

  @keyframes slideOutDown {
    from {
      transform: translate3d(0, 0, 0);
    }

    to {
      visibility: hidden;
      transform: translate3d(0, 100%, 0);
    }
  }

  .slideOutDown {
    animation-name: slideOutDown;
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
  .datanone {
    height: 90vh;
  }
</style>
