<template>
  <view class="select-provice-layout pop-panel" :style="'left: ' + mc_left + ';'" v-if="isShowPop" catchtouchmove="preventTouchMove">
    <view class="select-provice" :style="wrapStyle" v-if="!searchResult">
      <view class="search">
        <view class="serch-input" @tap="bindlinkto">
          <text class="uiconfont uicon-glass"></text>
          <text class="tips f_color999">搜索省市区</text>
        </view>
      </view>
      <view class="title">请选择省市区</view>
      <view class="current-location" @tap="getCurrentLocation" data-type="now" v-if="locationData.nameS">
        <view class="name"
          ><text class="newIconfont uiconfont uicon-location"></text><text class="address">{{ locationData.nameS }}</text>
        </view>
        <view>当前</view>
      </view>
      <view class="city-list-out">
        <scroll-view scroll-y class="index-english" @touchmove="handleTouchmoveTest">
          <view
            v-for="(item, index) in arrIdArr"
            :key="index"
            :class="item == indexEnglish ? 'current' : ''"
            :id="item"
            catchtouchstart="handleTouchstart"
            catchtouchmove="handleTouchmove"
            catchtouchend="handleTouchend"
            :style="'height: ' + idItemHeight + 'px'"
          >
            {{ item }}
          </view>
        </scroll-view>
        <scroll-view show-scrollbar="false" class="city-list-layout" scroll-y :scroll-into-view="toLetter" style="height: 100%">
          <view class="city-list">
            <block v-for="(item, index) in cityList" :key="index">
              <view class="city-item-layout" :id="item.Initial">
                <view class="city-letter">{{ item.Initial }}</view>
                <block v-for="(item2, index2) in item.Regions" :key="index2">
                  <view :data-index="index + '' + index2" :class="'city-item ' + (currentIndexCity == index + '' + index2 ? 'current' : '')" :data-currentindex="[index, index2]" @tap="getCurrentLocation">
                    {{ item2.name }}
                  </view>
                </block>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
      <view class="bottom-items">
        <view class="bottom-btns" data-type="all" @tap="getCurrentLocation">全部城市</view>
      </view>
    </view>
    <view class="select-provice" :style="wrapStyle" v-if="searchResult">
      <view class="top">
        <view class="iconfontq uiconfont uicon-arrow" @tap="handleSearResultBack"></view>
        <view class="search">
          <view class="serch-input show">
            <text class="uiconfont uicon-glass"></text>
            <input type="text" :value="txtInput" :focus="isfocus" confirm-type="search" @focus="bindfocus" @blur="bindblur" @input="bindinput" maxlength="50" placeholder="搜索省市区" />
            <view class="clearSearch" v-if="txtInput" @tap.stop="clearSearch">
              <text class="uiconfont iconclose"></text>
            </view>
          </view>
        </view>
      </view>
      <!-- 搜索弹框 -->
      <view :class="'searchpage ' + (isIphoneX ? 'isIphoneXPage' : '')">
        <!-- 输入框有内容模糊列表 -->
        <block v-if="txtInput">
          <scroll-view scroll-y>
            <view class="vague">
              <view class="vague-list">
                <view v-for="(item, index) in searchList" :key="index" :data-item="item" class="vague-item ellipsis" @tap="setLocalShopSearch" data-tap data-eventarg="DSSearchKeywords" data-iconname="txtInput">
                  <block v-for="(items, index2) in item.locationShowArray" :key="index2">
                    <text :class="items.curclass">{{ items.name }}</text>
                  </block>
                </view>
              </view>
            </view>
          </scroll-view>
        </block>
        <!-- 输入框空 -->
        <block v-else>
          <!-- 有历史数据 -->
          <block v-if="searchHistoryData.length > 0">
            <view class="history">
              <view class="history-top">
                历史搜索
                <text class="uiconfont uicon-close clear" @tap="clearHistory"></text>
              </view>
              <view class="history-list">
                <view
                  v-for="(item, index) in searchHistoryData"
                  :key="index"
                  class="history-item ellipsis"
                  @tap="gonextpage"
                  data-tap="gonextpage"
                  data-eventarg="DSSearchKeywords"
                  data-iconname="searchHistoryData[0].searchKey"
                  :data-item="item"
                >
                  {{ item.catelocationStr }}
                </view>
              </view>
            </view>
          </block>
          <!-- 无数据 -->
          <block v-else>
            <view class="nohistory f_color999">当前无历史搜索记录</view>
          </block>
        </block>
        <!-- 暂无地址 !seachend-->
        <view class="noshops" v-if="searchList.length < 1 && txtInput != '' && nosearchdata">
          <view class="noshop-box">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <text>暂无此地址</text>
          </view>
        </view>
      </view>
    </view>
    <view class="pop-mask" @tap="hidePop"></view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        arrIdArr: [],
        idItemHeight: 25,
        //每个字母 的高度
        indexShow: false,
        indexEnglish: '',
        toView: '',
        //scroll-iew的跳转位置  元素id
        touchStartPageY: 0,
        //获取鼠标点击的Y轴位置
        currentIndex: 0,
        mc_left: '-100%',
        locationData: {
          nameS: '',
        },
        toLetter: '',
        //一下data搜索结果
        searchResult: false,
        txtInput: '',
        //搜索文案
        nosearchdata: false,
        //没有搜索记录或者没搜索到
        isfocus: true,
        searchHistoryData: [
          {
            searchKey: '',
          },
        ],
        //搜索历史
        searchEnd: true,
        //搜索结果是否有商品
        searchList: [],
        storageKey: 'regionsSearch',
        isIphoneX: this.isIphoneX || false,
        currentIndexCity: '',
        index2: 0,
        cityList: [],
        wrapStyle: '',
      }
    },
    components: {},
    props: {
      isShowPop: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      isShowPop: {
        handler: function (val) {
          if (val) {
            this.getData()
          }
        },
        immediate: true,
      },
    },
    mounted() {
      const lo = getApp().globalData.location
      if (lo?.latitude) {
        // 埋点地理位置先运行了，已有数据直接执行
        this.getLocationletters(lo)
      } else {
        // 地理位置未获取，先定义全局回调，待有数据时执行
        Array.isArray(getApp().globalData.locationCallbackSuc) && getApp().globalData.locationCallbackSuc?.length ? '' : (getApp().globalData.locationCallbackSuc = [])
        getApp().globalData.locationCallbackSuc.push(this.getLocationletters.bind(this))
      }
    },
    methods: {
      hidePop() {
        setTimeout(() => {
          this.mc_left = '-100%'
        }, 200)
        this.$emit('cancleLoacationCallback')
      },
      preventTouchMove() {},
      getCurrentLocation(e) {
        const selectedIndex = e.currentTarget.dataset.currentindex
        const selectedType = e.currentTarget.dataset.type
        if (selectedType === 'now') {
          //当前选中的商品
          this.$emit('loacationCallback', {
            detail: this.locationData,
          })
        } else if (selectedType === 'all') {
          // 全部城市
          this.$emit('loacationCallback', {
            detail: {
              all: true,
              PrceId: '',
              CityId: '',
              AreaId: '',
            },
          })
        } else {
          // 选中列表种城市
          this.$emit('loacationCallback', {
            detail: this.cityList[selectedIndex[0]].Regions[selectedIndex[1]],
          })
        }
        this.hidePop()
      },
      async getLocationletters(lo) {
        if (lo?.latitude === 0 || lo?.longitude === 0) {
          this.handlelocationF({
            Prce: '北京',
            City: '北京市',
            Area: '',
            PrceId: 110000,
            CityId: 110100,
            AreaId: '',
          })
          return
        }
        const res = await this.$axios({ url: `api/shopping/Region/GetLocation`, data: { Lat: lo.latitude, Ing: lo.longitude } })
        if (res.m === 1 && res?.d) {
          this.handlelocationF(res.d)
        }
      },
      handlelocationF(result) {
        if (result.all) {
          result.nameS = '全部城市'
        } else {
          result.nameS = `${this.$common.isNullOrEmpty(result.Area) ? '' : result.Area + '-'}${result.City}-${result.Prce}`
        }
        this.locationData = result
        if (result.sortClick) return
        this.$emit('loacationCallback', {
          detail: result,
        })
      },
      async getData() {
        const res = await this.$axios({ url: `api/shopping/Region/GetListByInitial?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1 && res?.d) {
          const result = res.d
          const arr = []
          result.forEach((item) => {
            arr.push(item.Initial)
            item.Regions.forEach((items) => {
              items.name = `${this.$common.isNullOrEmpty(items.Area) ? '' : items.Area + '-'}${items.City}-${items.Prce}`
            })
          })
          this.arrIdArr = arr
          this.cityList = result
          setTimeout(() => {
            this.mc_left = '0px'
          }, 100)
        }
      },
      bindlinkto() {
        this.searchResult = true
        this.searchHistoryList()
      },
      clearSearch() {
        this.txtInput = ''
        this.isfocus = true
        this.searchEnd = true
      },
      handleSearResultBack() {
        this.txtInput = ''
        this.searchResult = false
      },
      //输入框聚焦
      bindfocus: function () {
        this.searchEnd = true
      },
      // 输入框失去焦点
      bindblur: function () {
        this.searchEnd = false
      },
      // 键盘输入触发
      bindinput: function (event) {
        this.txtInput = event.detail.value
        this.searchList = []
        this.smartSearch()
      },
      async smartSearch() {
        let str = this.txtInput
        if (typeof str != undefined && !this.$common.isNullOrEmpty(str)) {
          str = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        }
        if (this.$common.isNullOrEmpty(str)) {
          this.searchHistoryList()
          return
        }
        const res = await this.$axios({ url: `api/shopping/Region/Search?_mid=${this.$store.getters.mid}`, data: { Keyword: str } })
        if (res.m === 1 && res?.d?.length) {
          res.d.forEach((item) => {
            const catelocationStr = `${this.$common.isNullOrEmpty(item.Area) ? '' : item.Area + '-'}${item.City}-${item.Prce}`
            const locationShowArrays = catelocationStr.split('')
            const curitemA = []
            const vIndex = catelocationStr.indexOf(str)
            locationShowArrays.forEach((items, index) => {
              let curclasss = ''
              if (index >= vIndex && index < vIndex + str.length) {
                curclasss = 'current'
              }
              curitemA.push({
                curclass: curclasss,
                name: items,
              })
            })
            item.locationShowArray = curitemA
            item.catelocationStr = catelocationStr
          })
          this.searchList = res.d
          this.nosearchdata = false
        } else {
          this.nosearchdata = true
        }
      },
      /**
       * 将搜索结果保存到本地
       */
      setLocalShopSearch(e) {
        try {
          let listOld = []
          const listNew = []
          const data = e.currentTarget.dataset.item
          data.locationShowArray = {}
          const value = this.$common.getCookie(this.storageKey + this.$store.getters.mid)
          if (value) {
            listOld = JSON.parse(value)
          }
          listNew.push(data)
          if (listOld.length) {
            for (const i in listOld) {
              const item = listOld[i]
              if (item.AreaId === data.AreaId && item.CityId === data.CityId && item.PrceId === data.PrceId) {
                return false
              }
              listNew.push(item)
              if (i >= 9) {
                return false
              }
            }
          }
          this.handleSearResultBack()
          this.txtInput = ''
          this.$common.setCookie(this.storageKey + this.$store.getters.mid, JSON.stringify(listNew))
          this.$emit('loacationCallback', {
            detail: data,
          })
        } catch (e) {}
      },
      clearHistory() {
        const that = this
        uni.removeStorage({
          key: that.storageKey + this.$store.getters.mid,
          success: (res) => {
            that.searchHistoryList()
          },
        })
      },
      gonextpage(e) {
        this.handleSearResultBack()
        this.$emit('loacationCallback', {
          detail: e.currentTarget.dataset.item,
        })
      },
      /**
       * 查询搜索记录
       */
      searchHistoryList: function () {
        const that = this
        try {
          const value = this.$common.getCookie(that.storageKey + this.$store.getters.mid)
          if (value) {
            that.searchHistoryData = JSON.parse(value)
          } else {
            that.searchHistoryData = []
          }
        } catch (e) {}
      },
      getArrEnglish(dataArr, num, index) {
        if (!dataArr[index + num]) {
          return
        }
        return dataArr[index + num]
      },
      handleTouchstart(ev) {
        this.toView = ev.currentTarget.id
        this.touchStartPageY = ev.touches[0].pageY
        //获取鼠标点击的Y轴位置
        this.indexShow = true
        //让提示框显示
        this.indexEnglish = ev.currentTarget.id
        //提示框显示的英文字母
        this.currentIndex = this.arrIdArr.indexOf(ev.currentTarget.id)
        this.toLetter = ev.currentTarget.id
      },
      handleTouchmove(ev) {
        const touchStartLetterIndex = this.arrIdArr.indexOf(ev.target.id) //第一次鼠标移动上去的  字母 所在数组的 索引
        const touchmovePageY = ev.touches[0].pageY // 鼠标移动时 距离 所左上角的 Y坐标
        //鼠标 自点击后， 鼠标移动了 几个 字母  的距离
        const offsetNumber = Math.round((touchmovePageY - this.touchStartPageY) / this.idItemHeight) //获取 鼠标下 的  字母
        const moveLetter = this.getArrEnglish(this.arrIdArr, offsetNumber, touchStartLetterIndex)
        if (moveLetter) {
          this.indexEnglish = moveLetter
          this.currentIndex = offsetNumber
          //触发父组件 事件
          this.toLetter = moveLetter
        }
      },
      handleTouchend(ev) {
        this.indexShow = false
      },
      handleTouchmoveTest() {},
    },
  }
</script>
<style lang="scss" scoped>
  .search {
    padding: 32rpx 0;
    background: #fff;
    text-align: left;
    font-size: 28rpx;
    color: #999;
    width: 100%;
    .serch-input {
      width: 95%;
      padding: 10rpx;
      display: inline-block;
      border-radius: 64rpx;
      background: #eee;
      position: relative;
      input {
        background: #eee;
        font-size: 28rpx;
      }
      .uiconfont {
        font-size: 28rpx;
        color: #999;
        margin-right: 15rpx;
      }
      .tips {
        display: inline-block;
        height: 28rpx;
      }
      &.show {
        width: 100%;
        transition: width 0.1s;
        display: flex;
        align-items: center;
        justify-content: center;
      }
      .clearSearch {
        position: absolute;
        top: 10rpx;
        right: 0;
        z-index: 22;
        width: 64rpx;
        height: 64rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        .uiconfont {
          font-size: 28rpx;
          color: #999;
        }
      }
    }
  }

  .select-provice-layout {
    transition: left 0.5s ease;
    position: fixed;
    left: -100%;
    top: 0;
    z-index: 10000;
    width: 100%;
    height: 100%;
    .select-provice {
      width: 550rpx;
      height: 100%;
      padding: 0 40rpx;
      background-color: #fff;
      position: relative;
      z-index: 10;
      .title {
        font-size: 32rpx;
        color: #444;
      }
      .top {
        display: flex;
        align-items: center;
        justify-content: left;
      }
      .iconfontq {
        font-size: 45rpx;
        font-weight: bold;
        color: #000;
        margin-right: 20rpx;
      }

      .current-location {
        display: flex;
        justify-content: space-between;
        margin-top: 20rpx;

        .name {
          color: $theme-color;
          display: flex;
          align-items: flex-start;

          text {
            display: inline-block;
            font-size: 28rpx;
          }

          .newIconfont {
            margin-right: 9rpx;
            transform: translateY(-3rpx);
          }

          .address {
            max-width: 336rpx;
            line-height: 32rpx;
          }
        }
      }

      .city-list-out {
        position: relative;
        padding-top: 48rpx;
        height: 85%;
        padding-bottom: calc(16rpx + var(--safe-bottom));
        .letter-list {
          position: absolute;
          width: 60rpx;
          text-align: center;
          right: -16rpx;
          top: 32rpx;
          font-size: $h4-font-size;
          color: $gray-500;
          z-index: 1000;
          view {
            width: 60rpx;
            height: 50rpx;
            &.current {
              color: $theme-color;
            }
          }
        }
      }
      .city-list-layout {
        width: 430rpx;
        ::-webkit-scrollbar {
          display: none;
          width: 0;
          height: 0;
          color: transparent;
          background: transparent;
        }
      }
      .city-list {
        .city-letter {
          color: $theme-color;
          font-size: 28rpx;
          height: 40rpx;
        }

        .city-item-layout {
          margin-bottom: 48rpx;
          .city-item {
            margin-top: 28rpx;
            font-family: PingFangSC-Regular;
            font-size: $h4-font-size;
            color: $gray-500;
            font-weight: 400;
            line-height: 42rpx;
            &.current {
              color: $theme-color;
            }
          }
        }
      }
    }
    .bottom-items {
      width: 480rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      position: absolute;
      bottom: 0;
      left: 0;
      background-color: #fff;
      padding-bottom: calc(16rpx + var(--safe-bottom));
      padding-top: 16rpx;
      z-index: 3;
      .bottom-btns {
        width: 180rpx;
        padding: 12rpx 24rpx;
        font-size: 28rpx;
        background-image: linear-gradient(135deg, rgba(245, 166, 35, 0.14) 0%, rgba(255, 114, 43, 0.14) 100%);
        border-radius: 30rpx;
        color: $theme-color;
        word-break: nowrap;
      }
    }
    .pop-mask {
      background: rgba(0, 0, 0, 0.58);
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
    }
  }

  .index-english {
    position: absolute;
    right: -16rpx;
    top: 32rpx;
    width: 24px;
    height: 90%;
    text-align: center;
    font-size: 28rpx;
    color: #444;
  }

  .searchpage {
    width: 95%;
    height: 100%;
    z-index: 222;
    background: #fff;
    .history {
      padding-top: 40rpx;
      border-top: 1rpx solid $bg-gray-color;
      .history-top {
        overflow: hidden;
        line-height: 40rpx;
        padding: 0 32rpx;
        .clear {
          float: right;
          color: #aaa;
          font-size: 36rpx;
          margin-right: 10rpx;
        }
      }
      .history-list {
        padding: 0 12rpx;
        .history-item {
          float: left;
          max-width: 540rpx;
          height: 56rpx;
          line-height: 56rpx;
          background: $bg-gray-color;
          border-radius: 28rpx;
          margin: 20rpx;
          padding: 0 20rpx;
        }
      }
    }
    .nohistory {
      padding-top: 40rpx;
      border-top: 1rpx solid $bg-gray-color;
      text-align: center;
    }

    scroll-view {
      height: 90%;
    }
    .vague {
      .vague-list {
        .vague-item {
          padding: 32rpx 0;
          margin: 0 32rpx;
          font-size: 28rpx;
          border-bottom: 1px solid $bg-gray-color;
          .shop-tag {
            font-size: 20rpx;
            color: $theme-color;
            background-color: #ffefd4;
            margin-left: 8rpx;
            margin-top: 3rpx;
            margin-bottom: 15rpx;
            border-radius: 4rpx;
            padding: 2rpx 8rpx 2rpx 8rpx;
          }
        }
      }
    }
    .noshops {
      border-top: 1rpx solid $bg-gray-color;
      width: 100%;
      height: 100%;
      background: #fff;
      position: absolute;
      top: 300rpx;
      left: 0;
      .noshop-box {
        width: 200rpx;
        margin: 100rpx auto;
        text-align: center;
        image {
          width: 172rpx;
          height: 128rpx;
        }
        text {
          display: block;
          color: $gray-300;
          font-size: 28rpx;
          margin-top: 20rpx;
        }
      }
    }
  }
  .current {
    color: $theme-color;
  }
  .index-name {
    position: absolute;
    top: 45%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 160rpx;
    height: 160rpx;
    font-size: 100rpx;
    text-align: center;
    background-color: rgba(0, 0, 0, 0.4);
    line-height: 160rpx;
    border-radius: 50%;
    color: #fff;
  }
</style>
