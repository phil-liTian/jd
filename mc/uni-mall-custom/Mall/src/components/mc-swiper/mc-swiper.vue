<template>
  <view>
    <block v-for="(item, index) in data.DyBlocks" :key="index">
      <view class="swiper-model-wrapper" :style="item._DirectionClass == 'tmpl-slide-horz' ? '' : 'padding-bottom: 0'">
        <swiper
          :style="(item._DirectionClass == 'tmpl-slide-vert' ? item._HeightStyle : '') + ';' + item._HeightStyle"
          @change="swiperChange"
          circular="true"
          interval="3000"
          :autoplay="true"
          :class="item._DirectionClass"
          :vertical="item._DirectionClass == 'tmpl-slide-horz' ? false : true"
          :display-multiple-items="item._SlideCount"
        >
          <block v-for="(DyItem, index2) in item.Contents" :key="index2">
            <swiper-item>
              <view class="thumb swiper-slide" :style="item._HeightStyle">
                <view class="thumb-nav" @click="gotoPage" :style="'padding:0 ' + data.paddingBetween" :data-url="DyItem.Url">
                  <view class="picplace" :data-width="DyItem._Width" :data-height="DyItem._Height" :style="DyItem.divStyle">
                    <image class="img" :src="DyItem.photoSrc" :style="'border-radius: ' + data.attr['sub-border-radius'] + ';border: ' + data.attr['sub-border']"></image>
                  </view>
                  <text v-if="DyItem.Title" class="title" :tyle="item.Styles.Title">{{ DyItem.Title }}</text>
                  <text v-if="DyItem.SubTitle" class="sub-title" :tyle="item.Styles.SubTitle">{{ DyItem.SubTitle }}</text>
                  <text v-if="DyItem.Remark" class="mark fc_default font18" :tyle="item.Styles.Remark">{{ DyItem.Remark }}</text>
                </view>
              </view>
            </swiper-item>
          </block>
        </swiper>

        <!-- 自定义导航栏 -->
        <view :class="'swiper-pagination-list ' + (item._DirectionClass == 'tmpl-slide-horz' ? 'swiper-pagination-horz' : 'swiper-pagination-vertical')">
          <block v-if="item._SlideCount > 1 && item._DirectionClass == 'tmpl-slide-horz'">
            <view v-for="(dotItem, index2) in item._SlideCount" :key="index2" :class="'swiper-pagination-item' + (index2 == currentIdex % item._SlideCount ? ' swiper-pagination-item--active' : '')"></view>
          </block>
          <block v-else>
            <view v-for="(item, index2) in item.Contents.length" :key="index2" :class="'swiper-pagination-item' + (index2 == currentIdex ? ' swiper-pagination-item--active' : '')"></view>
          </block>
        </view>
      </view>
    </block>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        currentIdex: 0,
      }
    },
    props: {
      data: {
        type: Object,
        default: null,
      },
    },
    methods: {
      swiperChange(e) {
        this.currentIdex = e.detail.current
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-swiper.scss';
</style>
