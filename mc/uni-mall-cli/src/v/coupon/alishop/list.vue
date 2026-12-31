<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="券包"></mc-head>
    <!-- 主体内容 -->
    <view class="couponbagIndex">
      <!-- 查询条件 -->
      <view class="cuponbag-menu clearfix" :style="wrapStyle + ';background:#fff;'">
        <view class="cuponbag-menu-wrap clearfix">
          <view class="cuponType" @click="handleChangeType(true)">{{ currentTypeItem.name }}</view>
          <view class="cuponTabs">
            <view v-for="(item, index) in cuponStatusList" :key="index"
              :class="'coponitem ' + (currentTab === index ? 'select' : '')" @click="handleChangeState"
              :data-index="index" :data-state="item.state">
              {{ item.name }}
            </view>
          </view>
        </view>
      </view>
      <!-- 列表数据 -->
      <view class="list">
        <template v-if="isData">
          <view class="purchaselist" v-if="currentTab == 0">
            <view v-for="(item, index) in cuponbagList" :key="index"
              :class="'event_bar ' + (item.isShowRight ? 'pdr-c ' : '') + (item.isNew ? 'new' : '')" :data-index="index"
              :data-url="'v/coupon/alishop/detail?couponID=' + item.id" @click="gotoPage">
              <view :class="'cinner ' + (item.ValidityPeriodDescNew ? 'cinnerHeight' : '')">
                <view class="cinner-con">
                  <view class="left_inner">
                    <view class="pics">
                      <view v-for="(itemImg, index2) in item.LogoList" :key="index2"
                        :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '')">
                        <image :src="itemImg.url"></image>
                      </view>
                    </view>
                  </view>
                  <view class="inner">
                    <view class="event_title">{{ item.name }}</view>
                    <view class="event_sub" v-if="item.desc"> {{ item.desc }} </view>
                  </view>
                  <view class="right_inner_wrap" v-if="item.isShowRight">
                    <view class="right_inner">
                      <view class="tit">{{ item.text }}</view>
                      <view class="val">{{ item.unit }}</view>
                    </view>
                    <view class="right_inner_txt" v-if="item.isSupportMulti">多商户适用</view>
                  </view>
                </view>
                <!-- <view class="event_tip fc_default" v-if="item.ValidityPeriodDescNew">
                  {{ item.ValidityPeriodDescNew }}
                </view> -->
              </view>
            </view>
          </view>
          <view class="purchaselist" v-if="currentTab == 1">
            <view v-for="(item, index) in cuponbagListHis" :key="index" class="event_bar" :data-index="index"
              :data-url="'v/coupon/alishop/detail?couponID=' + item.id" @click="gotoPage">
              <view class="cinner">
                <view class="cinner-con">
                  <view class="left_inner">
                    <view class="pics">
                      <view v-for="(itemImg, index2) in item.LogoList" :key="index2"
                        :class="'img ' + (itemImg.isDefaultPics ? 'pics-default' : '') + ' ' + (item.LogoList.length == 1 ? 'pics-only' : '') + ' disabled'">
                        <image :src="itemImg.url"></image>
                      </view>
                    </view>
                  </view>
                  <view class="inner">
                    <view class="event_title">{{ item.name }}</view>
                    <view class="event_sub" v-if="item.desc"> {{ item.desc }} </view>
                  </view>
                  <view v-if="item.status == 0" class="ptag-status">未使用</view>
                  <!-- <view v-else-if="item.State == 2 && item.UseState == 3" class="ptag-status">已冻结</view> -->
                  <view v-if="item.status == 1" class="ptag-status">已使用</view>
                  <view v-if="item.status == 2" class="ptag-status">已过期</view>
                </view>
                <!-- <template
                  v-if="!(item.status == 1 || item.UseState == 2 || item.UseState == 5 || item.UseState == 6 || (item.State == 2 && item.UseState == 3))">
                  <view class="event_tip fc_default" v-if="item.ValidityPeriodDescNew">
                    {{ item.ValidityPeriodDescNew }}
                  </view>
                </template> -->
              </view>
            </view>
          </view>
          <view v-if="(isOver && cuponbagList.length > 10) || (isOver && cuponbagListHis.length > 10)" class="baseline"
            style="padding-bottom: 15px"> 我是有底线的 </view>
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
      <view :class="'cuponTypePicker animated ' + (isShowX ? 'fadeIn' : 'fadeOut')"
        @touchmove.stop.prevent="preventTouchMove" @click.stop="handleCancelType"> </view>
      <view @touchmove.stop.prevent="preventTouchMove"
        :class="'cuponTypePicker-box ' + (isShow ? 'slideInUp' : 'visHidden') + ' ' + (isShowD ? 'slideOutDown' : '')"
        style="animation-duration: 0.25s">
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
          <picker-view style="height: 150px" indicator-style="height: 50px;" :value="value" @change="handleSwipeType"
            @pickstart="handleStartType" @pickend="handleEndType">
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
import { mapState, mapGetters } from 'vuex'
const CUtil = require('../utils/index.js')
export default {
  components: {},
  data() {
    return {
      //是否已调用过初始化方法
      isInit: false,

      // 是否重新加载列表数据
      isReload: false,

      // 券类型数据源
      cuponTypeList: [
        {
          name: '所有券',
          val: 0,
        },
        {
          name: '满减券',
          val: 1,
        },
        {
          name: '折扣券',
          val: 2,
        }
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

      // 券状态数据源
      cuponStatusList: [
        {
          name: '可用券',
          state: 1,
        },
        {
          name: '历史券',
          state: 3,
        },
      ],
      // 当前选中券状态TAB
      currentTab: 0,
      //用作查询接口使用的券状态字段
      state: 1,

      //可用券列表数据
      cuponbagList: [],
      //历史券列表数据
      cuponbagListHis: [],
      //每页显示的数量
      pageSize: 10,
      //最小ID
      pageIndex: 1,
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
      // 页面路径中券码参数code
      code: null,
    }
  },
  computed: {
    ...mapGetters(['mid']),
    ...mapState({}),
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad() {
    this.isInit = true
    this.code = this.$Route.query.ruleno || ''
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
     * 主要是设置isReturn字段的值为true让页面onShow时判断是否重新加载列表数据
     * 其次是设置分页加载等相关字段为初始状态
     */
    changeData() {
      //从详情页返回，修改了记录，让页面重新加载数据
      this.isReload = true
      // 当前选中券状态TAB
      this.currentTab = 0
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
      //可用券
      this.cuponbagList = []
      //历史券
      this.cuponbagListHis = []
      // this.pageIndex = 1
    },
     //数据统一处理
    datahandlers(res) {
      console.log(res,'eeeeeee')
      if (res.bizCode === 1&& res?.data?.data?.length) {
        this.isData = true
      const len = res.data?.data.length
      const list = res.data.data
      // let minid = 0

      //设置已加载数据的数量
      this.LoadDataCount += len
      list.forEach((item) => {
        item.TypeDesc =  CUtil.GetCouponTypeName(item.type)

        item.LogoList = [{url:item.logo,isDefaultPics:true}]  // CUtil.GetLogo(item, defImg) //券列表右侧描述

        //const descObj =   // CUtil.GetRightDesc(item)
        item.isSupportMulti = item.applicableType === 1 // descObj.isSupportMulti
        item.isShowRight = true // descObj.isShowRight
        item.text = item.amount
        item.unit = item.type === 2 ?'折':'元' //取得最小ID

        // minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
      })

      //加载数据 //是否结束下拉加载数据
      this.hasNoData = false
      this.isData = true
      this.cuponbagList = this.state === 1 ? this.cuponbagList.concat(list) : []
      this.cuponbagListHis = this.state === 3 ? this.cuponbagListHis.concat(list) : []
      this.isOver = len < this.pageSize
      this.pageIndex += 1

      } else {
        this.isOver = true
        this.isData = this.isDataTemp
        this.hasNoData = !this.isDataTemp
      }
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

    // 券状态TAB切换
    handleChangeState(e) {
      const { index, state } = e.currentTarget.dataset
      if (this.currentTab !== index) {
        this.currentTab = index
        this.state = state
        this.searchList()
      }
    },
    //获取所有券 - 可用券 - 非即将到期
    async GetNotAboutToExpireCoupon() {
      if (this.isOver) return
      this.isOver = true

      const res = await this.$axios({
        url: 'api/alipaypsc/couponInfo/getList',
        data: {
          category: this.state,
          pageSize: this.pageSize,
          pageIndex: this.pageIndex,
          mallId: this.mid,
          ruleNo: this.code,
          type: this.type,
        },
      })
      console.log(res,'dddddd')
      if (res.d == null) {
        this.isOver = true
        if (this.LoadDataCount == 0) {
          this.isData = this.isDataTemp
          this.hasNoData = !this.isDataTemp
        }
        return
      }
      this.isDataTemp = true

    console.log(res,'ggggg')
     this.datahandlers(res.d)
      
      // this.minID = minid
    },
 
    /**
     * 获取所有券 - 历史券
     * 这个接口也是支持根据券类型查询的，不传则查所有，传了则根据分类查询
     */
    async GetHistoryCoupon() {
      if (this.isOver) return
      this.isOver = true
      const postData = {
        category: this.state,
        pageSize: this.pageSize,
        pageIndex: this.pageIndex,
        mallId: this.mid,
        ruleNo: this.code,
        type: this.type,
      }
      // if (this.type > 0) {
      //   postData.type = [this.type]
      // }
      const res = await this.$axios({
        url: 'api/alipaypsc/couponInfo/getList',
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
      this.datahandlers(res.d)

     
    },

    //获取分类券 - 可用券 || 历史券
    async GetCouponByType() {
      if (this.isOver) return
      this.isOver = true

      const res = await this.$axios({
        url: 'api/alipaypsc/couponInfo/getList',
        data: {
          category: this.state,
          pageSize: this.pageSize,
          pageIndex: this.pageIndex,
          mallId: this.mid,
          ruleNo: this.code,
          type: this.type,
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
      this.datahandlers(res.d)
      
    },

    // 查询列表数据
    searchList() {
      this.minID = 0
      this.LoadDataCount = 0
      this.isOver = false
      this.isData = false
      this.isDataTemp = false
      this.hasNoData = false
      this.cuponbagList = []
      this.cuponbagListHis = []
      this.pageIndex = 1
      if (this.type === 0 && this.state === 1) {
        // 所有券&可用券
        this.GetNotAboutToExpireCoupon()
      } else if (this.type === 0 && this.state === 3) {
        // 所有券&历史券
        this.GetHistoryCoupon()
      } else {
        // 分类券&(可用券||历史券)
        this.GetCouponByType()
      }
    },

    // 下拉刷新执行逻辑
    handlePullRefresh() {
      uni.stopPullDownRefresh()
      //可用券
      this.cuponbagList = []
      //历史券
      this.cuponbagListHis = []
      //最小ID
      this.minID = 0
      //是否有数据
      this.isData = false
      //是否结束加载数据
      this.isOver = false

      this.isInit = true
      this.searchList()
    },

    // 上拉加载
    loadMore() {
      if (this.type === 0 && this.state === 1) {
        // 所有券&可用券
        if (!this.isInit) {
          return
        }
        this.GetNotAboutToExpireCoupon()
      } else if (this.type !== 0 && this.state === 1) {
        // 分类券&可用券
        this.GetCouponByType()
      } else if (this.state === 3) {
        // (所有券||分类券)&历史券
        this.GetHistoryCoupon()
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
@import '../assets/coupon.scss';

.datanone {
  padding-top: 200rpx;
}

.purchaselist {
  padding: 20rpx 32rpx 0;

  .event_bar {
    &.new {
      border: 1px solid $theme-color;
    }
  }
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

    // margin: 10rpx 30rpx 16rpx;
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

    .cuponTabs {
      color: $black;
      float: right;

      .coponitem {
        display: inline-block;
        vertical-align: middle;
        font-size: $h4-font-size;
        color: #c3c3c3;
        position: relative;
        padding: 20rpx 0;
        margin-left: 28rpx;

        &.select {
          color: $gray-400;

          &::after {
            display: block;
            content: '';
            position: absolute;
            left: 50%;
            bottom: 9rpx;
            width: 56rpx;
            height: 8rpx;
            border-radius: 4rpx;
            background-color: $theme-color;
            transform: translateX(-50%);
          }
        }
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
    // height: 150px;
    padding-top: 30rpx;
    padding-bottom: 80rpx;
  }

  .picker-view-column {
    text-align: center;
    line-height: 50px;
    font-size: 32rpx;
  }
}

.ellipsis_title {
  display: -webkit-box;
  overflow: hidden;
  text-overflow: ellipsis;
  -webkit-line-clamp: 1;
  -webkit-box-orient: vertical;
}

.cuponbag-inner-tit {
  max-width: 480rpx;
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

/* 券包-手动添加券 */
.add-coupon-btn {
  display: flex;
  width: 160rpx;
  height: 76rpx;
  justify-content: center;
  align-items: center;
  font-size: 28rpx;
  font-weight: 600;
  color: $theme-color;
  background-color: #fff;
  box-shadow: 0px 0px 32rpx 0px rgba(0, 0, 0, 0.06);
  border-radius: 60rpx;
  position: fixed;
  left: 32rpx;
  bottom: calc(62rpx + var(--safe-bottom));
  z-index: 98;

  .plus-icon {
    font-size: 36rpx;
    margin: -4rpx 4rpx 0 0;
  }
}

.add-coupon-pop {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  z-index: 100;
  width: 80%;

  .con {
    background: #fff;
    border-radius: 16rpx;
    padding: 55rpx 32rpx 50rpx;

    .tit {
      color: #333;
      font-weight: bold;
      text-align: center;
      font-size: 36rpx;
    }

    .pic {
      width: 272rpx;
      height: 232rpx;
      display: block;
      margin: 48rpx auto 20rpx;
    }

    .word {
      font-size: 28rpx;
      color: #999;
      text-align: center;
      margin-bottom: 60rpx;
    }

    .form {
      height: 90rpx;
      padding: 0 216rpx 0 30rpx;
      border: 1px solid $theme-color;
      border-radius: 45rpx;
      position: relative;
      margin-bottom: 120rpx;

      &.error {
        border-color: #f56c6c;
      }

      .form-input {
        display: block;
        width: 100%;
        height: 100%;
        padding: 20rpx 0;
        font-size: 32rpx;
        color: #444;
        border: none;
        outline: none;
        background-color: transparent;
      }

      .form-clear {
        font-size: 34rpx;
        color: rgba(0, 0, 0, 0.2);
        position: absolute;
        right: 168rpx;
        top: 26rpx;
      }

      .form-scan {
        display: flex;
        width: 136rpx;
        height: 50rpx;
        justify-content: center;
        align-items: center;
        background: $btn-bg;
        border-radius: 40rpx;
        position: absolute;
        right: 20rpx;
        top: 20rpx;

        .scan-icon {
          display: block;
          width: 24rpx;
          height: 24rpx;
          margin-right: 6rpx;
        }

        .scan-text {
          font-size: 24rpx;
          color: #fff;
        }
      }

      .form-error {
        padding: 0 30rpx;
        line-height: 40rpx;
        font-size: 24rpx;
        color: #f56c6c;
        position: absolute;
        left: 0;
        top: 106rpx;
      }
    }

    .actbtns {
      display: flex;
      justify-content: space-between;
      align-items: center;

      .actbtns-btn {
        display: flex;
        width: calc(50% - 12rpx);
        height: 80rpx;
        justify-content: center;
        align-items: center;
        font-size: 32rpx;
        border-radius: 40rpx;

        &.cancel-btn {
          color: #333;
          background: #f4f4f4;
        }

        &.confirm-btn {
          color: #fff;
          background: $btn-bg;

          &.disabled {
            background: #ddd;
          }
        }
      }
    }
  }
}
</style>
