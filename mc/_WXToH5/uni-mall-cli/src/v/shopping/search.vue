<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="搜索"></mc-head>
    <view class="categorypage pagebottom190" :style="wrapStyle">
      <!-- 搜索 -->
      <view class="search">
        <view :class="'serch-input ' + (showSearchPage ? 'show' : '')">
          <input
            type="text"
            :value="txtInput"
            :focus="isfocus"
            confirm-type="search"
            @focus="bindfocus"
            @input="bindinput"
            @confirm="tapProxy"
            data-eventarg="DSSearchKeywords"
            data-iconname="txtInput"
            data-tap="bindconfirm"
            maxlength="50"
            :placeholder="placeHolder"
          />
          <view class="search-icon">
            <text class="uiconfont uicon-glass iconimg"></text>
          </view>
          <view class="clearSearch" v-if="txtInput" @tap.stop="clearSearch">
            <text class="uiconfont uicon-fail"></text>
          </view>
        </view>
        <text class="cancel" v-if="showSearchPage" @tap="cancel">{{ cancleName }}</text>
      </view>
      <!-- 搜索弹框 -->
      <view :class="'searchpage ' + (isIphoneX ? 'isIphoneXPage' : '')" v-if="showSearchPage">
        <!-- 输入框有内容模糊列表 -->
        <block v-if="txtInput">
          <scroll-view scroll-y>
            <view class="vague">
              <view class="vague-list">
                <view v-for="(item, index) in searchList" :key="index" class="vague-item ellipsis" @tap="setLocalShopSearch" :data-url="item"> {{ item.Name }}<text class="shop-tag" v-if="item.SearchResultType == 2">商户</text> </view>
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
                <text class="uiconfont uicon-trash clear" @tap="clearHistory"></text>
              </view>
              <view class="history-list">
                <view v-for="(item, index) in searchHistoryData" :key="index" class="history-item ellipsis" @tap="gonextpage" :data-url="item.url">
                  {{ item.Name }}
                </view>
              </view>
            </view>
          </block>
          <!-- 无数据 -->
          <block v-else>
            <view class="nohistory f_color999">当前无历史搜索记录</view>
          </block>
        </block>
        <!-- 暂无商品 !seachend-->
        <view class="noshops" v-if="searchList.length < 1 && txtInput != '' && nosearchdata">
          <view class="noshop-box">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <text>暂无商品</text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        showPlaceholder: true,
        //是否显示placeholder
        txtInput: '',
        //搜索框內容
        isfocus: true,
        //是否聚焦
        showSearchPage: true,
        //显示搜索页面
        searchHistoryData: [],
        //搜索历史
        //搜索结果是否有商品
        cancleName: '取消',
        nosearchdata: false,
        //搜索时候无数据展示
        storageKey: 'shoppingproductlistSearch',
        //保存到本地的key，有商户id的时候保存为shoppingproductlistShopIDSearch 没有商户id 的时候保存为 shoppingproductlistSearch
        searchList: [],
        placeHolder: '',
        shopID: '',
      }
    },
    components: {},
    props: {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      return Object.assign({}, this.shareData, { title: `${this.$store.getters.ext.jifen}商城` })
    },
    onShow: function () {
      this.searchHistoryList()
    },
    onLoad: function () {
      const options = this.$Route.query
      this.shopID = this.$common.isNullOrEmpty(options.shopID) ? 0 : options.shopID
      if (this.shopID > 0) {
        this.storageKey = 'shoppingproductlistShopIDSearch' + this.shopID
        this.placeHolder = '搜索好物'
      } else {
        this.placeHolder = '搜索好物、旺铺'
      }
    },
    methods: {
      onShareTimeline: function () {
        return {
          title: '积分商城',
        }
      },
      //输入框聚焦
      bindfocus: function () {
        this.showSearchPage = true
      },
      // 键盘输入触发
      bindinput: function (event) {
        const txtInput = event.detail.value
        let ishow = true
        let cancleName = '取消'
        if (txtInput) {
          ishow = false
          cancleName = '搜索'
        }
        this.showPlaceholder = ishow
        this.txtInput = txtInput
        this.cancleName = cancleName
        this.searchList = []
        this.smartSearch()
      },
      // 点击完成触发
      bindconfirm: function () {
        this.reachBtn()
        setTimeout(() => {
          this.searchList = []
        }, 1000)
      },
      //取消
      cancel: function () {
        if (this.showPlaceholder) {
          this.txtInput = ''
          this.isfocus = false
          this.showPlaceholder = true
          this.showSearchPage = false
          uni.navigateBack({
            delta: 1,
          })
        } else {
          this.reachBtn()
        }
      },
      //清空搜索内容
      clearSearch: function () {
        this.txtInput = ''
        this.isfocus = true
        this.showPlaceholder = true
        this.cancleName = '取消'
        this.showSearchPage = true
      },
      //清空历史搜索
      clearHistory: function () {
        uni.removeStorage({
          key: this.storageKey + this.$store.getters.mid,
          success: (res) => {
            this.searchHistoryList()
          },
        })
      },
      /**
       * 显示主体内容
       */
      showShopWrap: function () {
        this.txtInput = ''
        this.showPlaceholder = true
        this.showSearchPage = false
      },
      /**
       *确认按钮
       */
      reachBtn: function () {
        let listOld = []
        const listNew = []
        let str = this.txtInput
        if (!this.$common.isNullOrEmpty(str)) {
          str = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        }
        let urls = `/v/shopping/searchresult?txtInput=${str}`
        if (this.shopID > 0) {
          urls = urls + '&shopID=' + this.shopID
        }
        this.$common.goRoutePage({ url: urls })
        try {
          let str = this.txtInput
          if (!this.$common.isNullOrEmpty(str)) {
            str = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
          }
          const value = this.$common.getCookie(this.storageKey + this.$store.getters.mid)
          if (value) {
            listOld = JSON.parse(value)
          }
          const id = ''
          let urls = `/v/shopping/searchresult?txtInput=${str}`
          if (this.shopID > 0) {
            urls = urls + '&shopID=' + this.shopID
          }
          listNew.push({ ID: id, Name: str, url: urls })
          if (listOld.length) {
            for (const i in listOld) {
              if (listOld[i].Name == str) {
                return
              }
              listNew.push(listOld[i])
              if (i >= 9) {
                return false
              }
            }
          }
          this.$common.setCookie(this.storageKey + this.$store.getters.mid, JSON.stringify(listNew))
        } catch (e) {}
      },
      /**
       * 查询搜索结果
       */
      async suggestJS() {
        let str = this.txtInput
        if (!this.$common.isNullOrEmpty(str)) {
          str = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        }
        if (this.$common.isNullOrEmpty(str)) {
          this.searchHistoryList()
          return
        }
        let url = `api/shopping/Product/GetList?_mid=${this.$store.getters.mid}&categoryId=-1&typeId=1&pi=1&ps=100&pNameLike=${str}`
        if (this.shopID > 0) {
          url = url + '&_sid=' + this.shopID
        }
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1 && res.d?.ProducList?.length) {
          res.d.ProducList.forEach((item) => {
            item.pageurl = `/v/shopping/detail/detail?id=${item.ID}&sid=${item.ShopID}`
          })
          this.nosearchdata = false
          this.searchList = res.d.ProducList
        } else {
          this.nosearchdata = true
        }
      },
      async smartSearch() {
        let str = this.txtInput
        if (!this.$common.isNullOrEmpty(str)) {
          str = encodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        }
        if (this.$common.isNullOrEmpty(str)) {
          this.searchHistoryList()
          return
        }
        let url = `api/shopping/SmartSearch/SmartSearch?_mid=${this.$store.getters.mid}&categoryId=-1&typeId=1&pi=1&ps=100&pNameLike=${str}`
        if (this.shopID > 0) {
          url = url + '&_sid=' + this.shopID
        }
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1 && res.d?.SearchList?.length) {
          res.d.SearchList.forEach((item) => {
            item.pageurl = `/v/shopping/productlist?cateID=""&parentName=${item.Name}&shopID=${item.ID}`
            if (item.SearchResultType == 1) {
              item.pageurl = `/v/shopping/detail/detail?id=${item.ID}`
            }
          })
          this.nosearchdata = false
          this.searchList = res.d.SearchList
        } else {
          this.nosearchdata = true
        }
      },

      /**
       * 将搜索结果保存到本地
       */
      setLocalShopSearch: function (e) {
        let listOld = []
        const listNew = []
        const data = e.currentTarget.dataset.url
        try {
          const value = this.$common.getCookie(this.storageKey + this.$store.getters.mid)
          if (value) {
            listOld = JSON.parse(value)
          }
          const json = {}
          json.ID = data.ID
          json.Name = data.Name
          json.url = data.pageurl
          listNew.push(json)
          if (listOld.length) {
            for (const i in listOld) {
              if (listOld[i].ID == data.ID) {
                this.$common.goRoutePage({ url: data.pageurl })
                return false
              }
              listNew.push(listOld[i])
              if (i >= 9) {
                this.$common.goRoutePage({ url: data.pageurl })
                return false
              }
            }
          }
          this.$common.setCookie(this.storageKey + this.$store.getters.mid, JSON.stringify(listNew))
        } catch (e) {}
        this.$common.goRoutePage({ url: data.pageurl })
      },

      /**
       * 查询搜索记录
       */
      searchHistoryList: function () {
        try {
          const value = this.$common.getCookie(this.storageKey + this.$store.getters.mid)
          if (value) {
            this.searchHistoryData = JSON.parse(value)
          } else {
            this.searchHistoryData = []
          }
        } catch (e) {}
      },
      gonextpage: function (e) {
        const url = e.currentTarget.dataset.url
        this.$common.goRoutePage({ url })
        setTimeout(function () {
          this.txtInput = ''
        }, 1000)
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .categorypage {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    left: 0;
    padding-bottom: 112rpx;
    .search {
      padding: 20rpx 32rpx;
      .serch-input {
        width: 686rpx;
        height: 64rpx;
        display: inline-block;
        border-radius: 64rpx;
        background: #eee;
        position: relative;
        transition: width 0.3s;
        input {
          width: 100%;
          height: 100%;
          line-height: 64rpx;
          color: $black;
          font-size: 28rpx;
          border-radius: 64rpx;
          background: #eee;
          padding: 0 50rpx 0 50rpx;
        }
        .search-icon {
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          line-height: 64rpx;
          text-align: center;
          pointer-events: none;
          .iconimg {
            display: inline-block;
            font-size: 24rpx;
            width: 50rpx;
            text-align: center;
            color: #999;
          }
        }
        &.show {
          width: 602rpx;
          transition: width 0.1s;
          .search-icon {
            text-align: left;
          }
        }
        .clearSearch {
          position: absolute;
          top: 0;
          right: 0;
          z-index: 22;
          background: rgba(0, 0, 0, 0);
          width: 64rpx;
          height: 64rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          text {
            display: inline-block;
            font-size: 36rpx;
            color: $gray-300;
            border-radius: 50%;
            text-align: center;
          }
        }
      }
      .cancel {
        float: right;
        display: inline-block;
        height: 64rpx;
        line-height: 64rpx;
        font-size: 30rpx;
        color: #5970a0;
      }
    }
    .searchpage {
      width: 100%;
      // height: 100%;
      position: absolute;
      // top: 220rpx;
      // left: 0;
      // padding-bottom: 40rpx;
      z-index: 222;
      background: #fff;
      &.isIphoneXPage {
        top: 280rpx;
      }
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
        height: 100%;
      }
      .vague {
        .vague-list {
          padding-bottom: 200rpx;
          .vague-item {
            width: 686rpx;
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
        padding-top: 40rpx;
        border-top: 1rpx solid $bg-gray-color;
        width: 100%;
        height: 100%;
        background: #fff;
        position: absolute;
        top: 0;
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
  }
</style>
