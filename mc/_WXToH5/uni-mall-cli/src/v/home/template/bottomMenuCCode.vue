<template name="bottomMenuCCode">
  <!--固底菜单-->
  <block v-if="datas && datas.ItemList && datas.ItemList.length > 0">
    <view :class="['fixed_b_menu', { greytheme: IsShowGrayTheme }]" :style="'background-color:' + datas.BgColor">
      <view class="fixed_b_menu_inner dis_flex">
        <block v-for="(item, index) in datas.ItemList" :key="index">
          <view class="box_flex fb-menu-item" @click="gotoPage" :data-url="item.Url" :style="'color:' + datas.FontColor">
            <image class="_image" :src="item.Photo" :style="{width: item.PhotoWidth + 'rpx',height: item.PhotoHeight + 'rpx'}"></image>
            <view>{{ item.Name }}</view>
          </view>
        </block>
      </view>
    </view>
  </block>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    mounted() {
      const _this = this
      const route = getCurrentPages()
      const fullPath = route[route.length - 1].$page.fullPath
      let key = 'home'
      if (fullPath.search('user') !== -1) {
        key = 'userCenter'
      } else if (fullPath.search('custom') !== -1) {
        key = 'custom'
      } else if (fullPath.search('shopping') !== -1) {
        key = 'shopping'
      } else if (fullPath.search('payvip') !== -1) {
        key = 'payvip'
      } else {
        key = 'home'
      }
      this.$nextTick(() => {
        let query = null
        query = uni.createSelectorQuery().in(this)
        //#ifdef MP-ALIPAY
        query = uni.createSelectorQuery()
        //#endif
        query
          .select('.fixed_b_menu')
          .boundingClientRect((val) => {
            if (val && val.height) {
              _this.$store.dispatch('headSideBar/setBottomHeight', { bottomHeight: val.height + 10 + 'px', key: key })
            }
          })
          .exec()
      })
    },
    methods: {},
  }
</script>

<style lang="scss">
  .fixed_b_menu {
    position: fixed;
    bottom: 0;
    right: 0;
    z-index: 10;
    width: 100%;
    left: 0;
    background-color: $block-bg-white;
    padding-bottom: calc(0rpx + var(--safe-bottom));
    box-shadow: 0 0 0 0 $border-gray-color;
    box-sizing: border-box;
    .fixed_b_menu_inner {
      width: 100%;
      padding: 10rpx 20rpx;
    }
    .fb-menu-item {
      text-align: center;
      font-size: 20rpx;
      ._image {
        display: block;
        margin: 0 auto 10rpx;
        width: 56rpx;
        height: 56rpx;
      }
    }
  }
</style>
