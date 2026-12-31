<template>
  <view class="wrap hispanel" v-if="!basicInfo.hiddenHispanel">
    <!-- 搜索框 -->
    <view class="hd_nav doub-hd">
      <view class="navbar_sear_v2">
        <view class="nbar_c_v2">
          <view class="search_v2">
            <view class="uiconfont uicon-glass"></view>
            <input id="txtKeyword1" placeholder-class="place-holder" @input="inputSearch" :focus="basicInfo.focus" type="text" :value="skey" class="ipt_sear font14" placeholder="输入商户关键字搜索" />
          </view>
        </view>
      </view>
    </view>

    <!-- 搜索下拉列表 -->
    <view class="sear_list sear_recording" v-if="!hiddenSeachRecording">
      <view class="sear_con">
        <template v-if="searchListData.length > 0">
          <view v-for="(item, index) in searchListData" :key="index" class="sear_con_item" @tap="gotoPage" :data-url="item.dataURL">
            <view class="clearfix" @tap="setLocalShopSearch" :data-id="item.ID" :data-name="item.Name" :data-subcategory="item.SubCommercialTypeName" :data-address="item.Address">
              <text class="shopname">{{ item.Name }}</text>
              <text class="type">{{ item.SubCommercialTypeName }}</text>
              <text class="addr fr">{{ item.Address }}</text>
            </view>
          </view>
        </template>
        <template v-else>
          <view class="nodata">暂无数据</view>
        </template>
      </view>
    </view>

    <!-- 历史搜索记录 -->
    <view class="sear_list sear_recorded" :style="wrapStyle" v-else>
      <view class="sear_result_tips font14">
        {{ searchHistoryData.length > 0 ? '历史搜索记录' : '无历史搜索记录' }}
      </view>
      <view class="sear_con">
        <template v-if="searchHistoryData.length > 0">
          <view v-for="(item, index) in searchHistoryData" :key="index" class="sear_con_item clearfix" @tap="gotoPage" :data-url="item.url">
            <text class="shopname">{{ item.name }}</text>
            <text class="type">{{ item.subCategory }}</text>
            <text class="addr fr">{{ item.address }}</text>
          </view>
        </template>
      </view>
      <button v-if="searchHistoryData.length > 0" class="clearhis font16" @tap="removeLocalShop"> 清除搜索历史 </button>
    </view>
  </view>
</template>
<script>
  import Bus from '@/libs/utils/bus.js'

  export default {
    data() {
      return {
        hiddenSeachRecording: true, //是否隐藏查询记录
        searchHistoryData: [], //历史记录数据
        searchListData: [], //搜索结果数据
        skey: '', //输入值
        basicInfoCopy: {},
      }
    },
    props: ['navBarData', 'basicInfo'],
    created() {},
    mounted() {
      Bus.$on('getchildEvent', () => {
        this.searchHistoryList()
      })
    },
    destroyed() {
      Bus.$off('getchildEvent')
    },
    methods: {
      //触发输入框时触发
      inputSearch(e) {
        this.skey = e.detail.value
        this.suggestJS()
      },

      /**
       * 查询搜索结果
       */
      async suggestJS(str) {
        let v = ''
        if (typeof str !== undefined && !this.$common.isNullOrEmpty(str)) {
          v = decodeURI(this.key.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
        } else {
          v = this.skey
        }

        if (v !== '') {
          this.hiddenSeachRecording = false
        } else {
          this.hiddenSeachRecording = true
          this.searchHistoryList()
          return
        }

        const res = await this.$axios({
          url: 'api/home/shop/GetListSearch',
          data: {
            MallID: this.$store.getters.mid,
            Key: v,
            pageIndex: 1,
            pageSize: 10,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          //隐藏商户列表内容主体
          this.basicInfoCopy.hiddenShopWrap = true
          //显示历史记录面板
          this.basicInfoCopy.hiddenHispanel = false

          if (res.d.length > 0) {
            const result = res.d

            result.forEach((item) => {
              item.Address = (!this.$common.isNullOrEmpty(item.BlockName) ? item.BlockName : '') + (!this.$common.isNullOrEmpty(item.FloorName) ? item.FloorName : '') + ' ' + (!this.$common.isNullOrEmpty(item.DoorNo) ? item.DoorNo : '')
              item.dataURL = `/v/shop/detail/detail?id=${item.ID}`
            })
            this.searchListData = result
          }
        }
      },

      /**
       * 查询搜索记录
       */
      searchHistoryList() {
        this.searchHistoryData = JSON.parse(this.$common.getCookie('shopSearch' + this.$store.getters.mid) || '[]')
      },

      /**
       * 将搜索结果保存到本地
       */
      setLocalShopSearch(e) {
        let listOld = []
        const listNew = []

        try {
          const value = this.$common.getCookie('shopSearch' + this.$store.getters.mid)

          if (value) {
            listOld = JSON.parse(value)
          }

          const id = e.currentTarget.dataset.id
          const name = e.currentTarget.dataset.name
          const subcategory = e.currentTarget.dataset.subcategory
          const address = e.currentTarget.dataset.address
          const url = `/v/shop/detail/detail?id=${id}`
          const itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`
          listNew.push(JSON.parse(itemStr))

          if (listOld.length) {
            listOld.forEach((item, i) => {
              if (listOld.id === item.id || i >= 9) {
                return
              }
              listNew.push(item)
            })
          }

          this.$common.setCookie('shopSearch' + this.$store.getters.mid, JSON.stringify(listNew))
        } catch (e) {}
      },

      /**
       * 删除搜索记录
       */
      removeLocalShop() {
        const self = this
        uni.showModal({
          title: '提示',
          content: '确认要删除全部搜索记录么？',

          success(res) {
            if (res.confirm) {
              uni.removeStorage({
                key: 'shopSearch' + this.$store.getters.mid,
                success: (res) => {
                  self.searchHistoryList()
                },
              })
            } else if (res.cancel) {
              console.log('用户点击取消')
            }
          },
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*历史记录*/
  .doub-hd {
    position: relative;
    z-index: 100;
  }

  .uicon-floors,
  .uicon-Group,
  .uicon-sort {
    margin-right: 12rpx;
    font-size: $h3-font-size;
    vertical-align: middle;
    color: #ddd;
    display: inline-block;
  }

  .ipt_sear {
    position: relative;
    width: 100%;
    padding-left: 56rpx;
    padding-right: 24rpx;
    height: 100%;
    border: none;
    background: transparent;
    font-size: $h4-font-size;
  }

  .ipt_sear_placeholder {
    line-height: 64rpx;
    color: #999;
  }

  .navbar_sear_v2 {
    height: 84rpx;
  }

  .icon-back_previous_v2 {
    position: absolute;
    top: 0;
    left: 0;
    width: 76rpx;
    height: 84rpx;
    text-align: center;

    &:before {
      content: '';
      display: inline-block;
      width: 0;
      height: 100%;
      vertical-align: middle;
    }

    &:after {
      content: '';
      display: inline-block;
      width: 24rpx;
      height: 24rpx;
      margin-left: 12rpx;
      border: 1px #555 solid;
      border-width: 0 1px 1px 0;
      transform: rotate(135deg);
      vertical-align: middle;
    }
  }

  .nbar_c_v2 {
    padding: 20rpx 0 0 32rpx;
    margin-right: 120rpx;
  }

  .search_v2 {
    position: relative;
    width: 100%;
    height: 64rpx;
    margin: 0;
    background: #eee;
    border-radius: 32rpx;

    .uicon-glass {
      position: absolute;
      top: 14rpx;
      left: 16rpx;

      &:before {
        font-size: $h4-font-size;
        color: #ccc;
      }
    }
  }

  .hispanel {
    .nbar_c_v2 {
      padding-right: 32rpx;
      margin-right: 0 !important;
    }

    .navbar_sear_v2 {
      border-bottom: 0;
    }
  }

  .sear_list {
    background-color: $block-bg-white;

    .sear_result_tips {
      color: #555;
      padding: 36rpx 0;
      margin: 0 $padlr_normal;
      border-bottom: 1rpx #eee solid;
    }
  }

  .sear_recorded {
    background-color: $block-bg-white;
    position: absolute;
    width: 100%;
    bottom: 0;
    top: 84rpx;

    .sear_con {
      max-height: 600rpx;
      overflow-y: scroll;
      -webkit-overflow-scrolling: scroll;
    }
  }

  .sear_list .sear_con {
    .sear_con_item {
      padding: 36rpx 0;
      margin: 0 32rpx;
      border-bottom: 1rpx #eee solid;
      font-size: $h4-font-size;

      &:last-child {
        border-bottom: 0;
      }
      .dis_abled,
      .dis_abled .shopname {
        color: #999;
      }
    }

    .shopname {
      color: $level1-font-color;
    }

    .type {
      display: inline-block;
      background: #f3f3f3;
      padding: 0 20rpx;
      height: 48rpx;
      line-height: 50rpx;
      border-radius: 25rpx;
      text-align: center;
      margin-left: 20rpx;
    }

    .addr {
      color: $level2-font-color;
      padding: 6rpx 0;
    }
  }

  .clearhis {
    display: block;
    width: 268rpx;
    height: 68rpx;
    line-height: 64rpx;
    text-align: center;
    background-color: transparent;
    border-radius: 10rpx;
    color: $theme-color;
    border: 2rpx $theme-color solid;
    margin: 60rpx auto 0;
  }
</style>
