<template>
  <div>
    <div @click="handleClose" class="normask" v-if="isShowPop"></div>
    <div class="pop1" :class="isShowPop ? 'in' : ''" v-if="isShowPop">
      <div class="main">
        <div class="title">券模板投放选择</div>
        <div class="order-search-control1">
          <div class="search-inner" :class="{ 'search-inner-disabled': searchVal == '' }">
            <div class="search-box">
              <input class="input" type="text" v-model.trim="searchVal" placeholder="输入券名称搜索" @input="handleInput" @blur="handleBlur" @focus="handleFocus" />
              <div class="search-clearbtn" :class="{ 'search-clearbtn--hide': !showClearBtn }" @click="handleClearInput">
                <span class="icon icon-clear"></span>
              </div>
            </div>
            <button class="search-btn" @click="searchBtn">搜索</button>
          </div>
        </div>
        <!-- <custom-pull-refresh ref="pulldown" theme="alternate" textStyle="dark" backgroundTextStyle="dark" lowerThreshold="100" :pulldownStyle="pulldownStyle" :refreshText="refreshText" @refresh="handleRefresh" @loadmore="handleLoadMore"> -->
        <div class="couponlist">
          <nut-infinite-loading v-if="!noData" v-model="infinityValue" :has-more="!isOver" @load-more="handleLoadMore" load-more-txt="已加载全部">
            <div class="couponitem" v-for="(item, index) in list" @click="chooseItem(index)" :class="{ 'couponitem--selected': item.isSelected }">
              <div class="top-box">
                <div class="left-box">
                  <div class="tit">{{ item.Name }}</div>
                  <div class="subtitle" v-if="item.Subtitle">
                    {{ item.Subtitle }}
                  </div>
                </div>
                <div class="right-box">
                  <div class="left" v-if="item.Type == 1">￥</div>
                  <div class="money" v-if="item.Type == 1">
                    {{ item.ReduceMoney }}
                  </div>
                  <div class="money" v-if="item.Type == 2">{{ item.DiscountAmount }}折</div>
                  <div class="right">{{ item.TypeName }}</div>
                </div>
              </div>
              <div class="btm-box">
                <div class="left" v-if="item.YXQ">{{ item.YXQ }}</div>
                <div class="right">可用库存 {{ item.StoreOverCount }}张</div>
              </div>
              <div class="slider-tem" v-if="item.isSelected && isShowRange">
                <div class="subtitle">请拖动滑块选择需要投放的库存数量或直接输入</div>
                <div class="range-lay">
                  <nut-range class="range" v-model="item.rangeVal" hidden-tag hidden-range :max="item.StoreOverCount" @change="putinStockCount" />
                  <span>{{ putInStock }}张</span>
                </div>
              </div>
            </div>
          </nut-infinite-loading>
          <div class="nodata" v-if="noData">暂无数据</div>
        </div>
        <div class="bill-bottom-btns">
          <button class="bill-bottom-btn font14" :class="{ 'bill-bottom-btn--default': isBtnDisabled }" @click="putInCoupon">确定投放</button>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
// import common from '@/utils/common'
import enumData from '@/utils/enumData'
// import CustomPullRefresh from './custom-pull-refresh.vue'
import { getCouponRules } from '@/api/coupon'

export default {
  props: {
    isShowPop: {
      type: Boolean,
      default: false,
    },
    isShowRange: {
      type: Boolean,
      default: true,
    },
  },
  data() {
    return {
      putIndata: {},
      refreshText: true,
      isOver: false,
      infinityValue: false,
      noData: false,
      finished: false,
      list: [],
      pageSize: 10,
      pageIndex: 1,
      isBtnDisabled: true,
      putInStock: 0,
      selecteIndex: 0,
      searchVal: '',
      searchData: '',
      allemlementHeight: 0,
      isShow: false,
      showClearBtn: false,
      isLoading: false,
      showRange: true,
    }
  },

  watch: {
    isShowPop: {
      immediate: true,
      handler(val) {
        if (val) {
          this.getList()
        }
      },
    },
    isShowRange: {
      immediate: true,
      handler(val) {
        this.showRange = val
      },
    },
  },

  methods: {
    handleClose() {
      this.$emit('close')
      this.isBtnDisabled = true
    },
    handleInput(e) {
      if (e.target.value === '') {
        this.showClearBtn = false
      } else {
        this.showClearBtn = true
      }
    },
    handleBlur() {
      if (this.searchVal === '') {
        this.showClearBtn = false
        this.searchData = ''
      }
    },
    handleFocus() {
      if (this.searchVal !== '') {
        this.showClearBtn = true
      }
    },
    handleClearInput() {
      const isReload = this.searchData === this.searchVal
      this.searchVal = ''
      this.searchData = ''
      this.showClearBtn = false
      if (isReload) {
        this.getList()
      }
    },
    searchBtn() {
      if (this.searchVal !== '') {
        this.searchData = this.searchVal
        this.getList()
      }
    },
    putInCoupon() {
      if (!this.showRange && !this.isBtnDisabled) {
        this.$emit('putIn', this.list[this.selecteIndex])
        this.isBtnDisabled = true
      }
      if (!this.isBtnDisabled && this.putInStock > 0) {
        this.$emit('putIn', this.list[this.selecteIndex])
        this.putInStock = 0
        this.isBtnDisabled = true
      }
    },
    chooseItem(e) {
      let list = [...this.list]
      list.forEach((item, index) => {
        if (e === index) {
          item.isSelected = true
        } else {
          item.isSelected = false
        }
      })
      this.list = list
      this.selecteIndex = e
      if (!this.showRange) {
        this.isBtnDisabled = false
      }
    },
    putinStockCount(e) {
      this.putInStock = e
      this.list[this.selecteIndex].putInStock = e
      if (e > 0) {
        this.isBtnDisabled = false
      } else {
        this.isBtnDisabled = true
      }
    },
    handleRefresh() {
      this.getList(true, true)
    },
    handleLoadMore() {
      if (this.isOver || this.noData || this.isLoading) return
      this.getList(false)
    },

    async getList(first = true, refresh = false) {
      if (first) {
        this.pageIndex = 1
        this.noData = false
        this.isOver = false
        this.list = []
      }
      this.isLoading = true
      let data = {
        MallID: useUserStore().mid,
        ShopID: useUserStore().sid,
        PlatformType: 1,
        BlevelType: 5,
        Type: 7,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        Name: this.searchVal ? '' : this.searchVal,
        isOnlyValidData: true,
      }
      const res = await getCouponRules(data)
      if (res.code == 1) {
        if (res.data) {
          const result = res.data
          if (result && result.length > 0) {
            this.list = first ? result : this.list.concat(result)
            result.forEach(item => {
              // item.createTime = !item.createTime ? '' : common.dateFormat(item.createTime, 'yyyy-MM-dd HH:mm:ss')
              // item.startTime = !item.startTime ? '' : common.dateFormat(item.startTime, 'yyyy-MM-dd HH:mm:ss')
              // item.endTime = !item.endTime ? '' : common.dateFormat(item.endTime, 'yyyy-MM-dd HH:mm:ss')

              item.cvrTypeName = enumData.couponCenterTypeEnum.find(items => items.couponType === item.Type).Description
              item.isSelected = false
              item.putInStock = 0
              item.rangeVal = 0
            })
            this.pageIndex += 1
            this.isOver = result.length < this.pageSize
          } else {
            this.noData = this.pageIndex == 1
            this.isOver = this.pageIndex != 1
          }
        } else {
          this.noData = this.pageIndex == 1
          this.isOver = this.pageIndex != 1
        }
      } else {
        this.noData = this.pageIndex == 1
        this.isOver = this.pageIndex != 1
      }
      this.infinityValue = false
      this.isLoading = false
    },
  },
}
</script>
<style lang="scss">
.normask {
  background: rgba(#000, 0.6);
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 99;
}

.pop1 {
  position: fixed;
  left: 0;
  bottom: 0;
  z-index: 100;
  width: 100%;
  transform: translateY(100%);
  transition: all 0.5s;
  &.in {
    transform: translateY(0);
  }
  .g-pullrefresh {
    padding: 0 16px !important;
  }
  .main {
    width: 100%;
    padding-top: 16px;
    background: #fff;
    border-radius: 12px 12px 0 0;
    z-index: 100;

    .title {
      font-size: 16px;
      color: #444;
      text-align: center;
      font-weight: 500;
    }
    .subtitle {
      font-size: 14px;
      color: #909399;
      text-align: left;
      margin-top: 8px;
    }
    .order-search-control1 {
      margin-top: 20px;
      padding: 12px 16px;
      z-index: 99;
      .search-inner {
        display: flex;
        align-items: center;
        border-radius: 18px;
        padding: 2px 3px;
        background: #fff;
        border: 1px solid #3aa0ff;
        .search-box {
          flex: 1;
          display: flex;
          align-items: center;
          .input {
            flex: 1;
            font-size: 13px;
            padding: 0 6px;
          }
          .search-clearbtn {
            padding: 2px 6px 2px 4px;
            &--hide {
              visibility: hidden;
            }
            .icon {
              font-size: 18px;
              color: rgba(#000, 0.2);
            }
          }
        }
        .search-btn {
          border-radius: 18px;
          width: 55px;
          height: 27px;
          line-height: 27px;
          text-align: center;
          font-size: 12px;
          color: #fff;
          background: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        }
        &-disabled {
          .search-btn {
            background: #d8d8d8;
          }
        }
      }
    }
    .couponlist {
      height: 70vh;
      padding: 0 16px;
      overflow: scroll;
    }
    .couponitem {
      background: #fff;
      border-radius: 8px;
      margin-top: 10px;
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      &--selected {
        border: 2px solid #3aa0ff;
      }
      .top-box {
        display: flex;
        justify-content: space-between;
        padding: 16px 10px;
        .left-box {
          align-items: left;
          width: 50%;
          .tit {
            font-size: 16px;
            color: #333;
            font-weight: bold;
            @include ellipsis(1);
          }
          .subtitle {
            font-size: 12px;
            color: #666;
            @include ellipsis(1);
          }
        }
        .right-box {
          display: flex;
          align-items: baseline;
          word-break: break-all;
          .left {
            font-size: 14px;
            color: #38adff;
          }
          .money {
            color: #38adff;
            font-size: 20px;
            margin-right: 3px;
          }
          .right {
            font-size: 12px;
            color: #666;
            white-space: nowrap;
          }
        }
      }
      .btm-box {
        display: flex;
        justify-content: space-between;
        padding: 16px 10px;
        .right {
          font-size: 12px;
          color: #38adff;
          font-weight: 500;
          text-align: right;
        }
        .left {
          font-size: 12px;
          color: #909399;
        }
      }
      .slider-tem {
        padding: 16px 10px;
        border-top: 1px solid #efefef;
        background: rgba(56, 173, 255, 0.1);
        .title {
          font-size: 14px;
          color: #606266;
          margin-bottom: 3px;
        }
        .subtitle {
          font-size: 10px;
          color: #909399;
          margin-bottom: 20px;
          text-align: left;
        }
        .store-box {
          display: flex;
          justify-content: center;
          .slider-bg {
            width: 250px;
            height: 11px;
            border-radius: 4px;
            background: rgba(0, 0, 0, 0.06);
          }
          .slider-input {
            background: #fff;
            width: 45px;
            height: 26px;
            border-radius: 3px;
            font-size: 12px;
            text-align: right;
          }
          .unit {
            font-size: 12px;
            color: #909399;
          }
        }
        .range-lay {
          display: flex;
          justify-content: space-between;
          text-align: center;
          align-items: center;
          font-size: 10px;
          color: #909399;
          padding: 0 10px;
          .range {
            width: 90%;
          }
        }
      }
    }
  }
}
.bill-bottom-btns {
  display: flex;
  align-items: center;
  padding: 8px 16px 30px;
  background: #fff;
  .bill-bottom-btn {
    flex: 1;
  }
}
.bill-bottom-btn {
  width: 100%;
  height: 40px;
  line-height: 40px;
  text-align: center;
  border: 0 none;
  font-size: 16px;
  color: #fff;
  background: linear-gradient(135deg, #409eff 0%, #095cff 100%);
  border-radius: 22px;
  &--disabled {
    background: #ddd;
  }
  &--default {
    background: #ebeef5;
    color: #606266;
  }
  &--plain {
    background: #fff;
    border: 1px solid #3aa0ff;
    color: #3aa0ff;
  }
}
.nodata {
  width: 100%;
  color: #909399;
  font-size: 14px;
  text-align: center;
}
</style>
