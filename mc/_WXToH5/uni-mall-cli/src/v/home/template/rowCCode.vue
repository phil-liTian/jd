<template name="rowCCode">
  <!-- ?组件模块 -->
  <view
    v-if="!datas.IsFull"
    :class="'tempItem ' + datas.TmplClass + ' ' + datas.ClassEx + ' ' + (datas.DyBlocks.length > 0 ? 'temp-swiper-model' : '')"
    :style="'background:none; ' + datas.WholeStyle + ';'"
    :data-rowid="datas.ID"
    :data-templateid="datas.TemplateID"
  >
    <!-- 标题 -->
    <block v-if="datas.TitleBlocks && datas.TitleBlocks.length > 0 && datas.TemplateID != 123">
      <view class="banner-title dis_flex" :data-countdowntime="datas.content1.CountDownTime">
        <view class="inner tmpl-block box_flex">
          <view :class="datas.countdownClass" :style="datas.countDownStyle">
            <view v-if="datas.content1.photoSrc" class="l_photoSrc" :style="'background-image: url(' + datas.content1.photoSrc + ');'"></view
            ><text v-if="datas.content1.Title" :style="datas.block1.Styles.Title" class="banner-txt">{{ datas.content1.Title }}</text>
          </view>
          <mc-countdown :data="datas" v-if="datas.content1.CountDownTime || datas.isCountDown"></mc-countdown>
        </view>

        <view class="dis_flex tmpl-block tmpl-link" @click="gotoPage" :data-url="datas.content2.Url">
          <text v-if="datas.content2.Title" :style="datas.block2.Styles.Title"> {{ datas.content2.Title }}</text>
          <image class="_img" v-if="datas.content2.photoSrc" :src="datas.content2.photoSrc" mode="widthFix" style="width: 28rpx; height: 28rpx; margin-left: 10rpx; vertical-align: middle"></image>
        </view>
      </view>
    </block>

    <!-- 倒计时模板 -->
    <block v-if="datas.TitleBlocks && datas.TitleBlocks.length > 0 && datas.TemplateID == 123">
      <mc-newcountdown :data="datas" v-if="datas.content1.CountDownTime || datas.isCountDown"></mc-newcountdown>
    </block>
    <!-- 图文{{item.Contents[0].photoSrc}} -->

    <block v-if="datas.Blocks.length > 0">
      <view class="tempimg_mode3" v-if="datas.TmplClass === 'temp1' && datas.Blocks.length === 3" :style="{ gap: datas.attr['margin-between'] }">
        <view class="tempimg_mode3_l">
          <view class="thumb-nav" @tap="gotoPage" data-ua_type="2" :style="datas.Blocks[0].Contents[0].imgHeight" :data-url="datas.Blocks[0].Contents[0].Url">
            <image mode="aspectFill" :style="{ borderRadius: datas.attr['sub-border-radius'], border: datas.attr['sub-border'] }" class="img" :src="datas.Blocks[0].Contents[0].photoSrc"></image>
          </view>
        </view>
        <view class="tempimg_mode3_r" :style="{ gap: datas.attr['margin-between'] }">
          <view class="thumb-nav" @tap="gotoPage" data-ua_type="2" :data-url="datas.Blocks[1].Contents[0].Url">
            <image mode="aspectFill" :style="{ 'border-radius': datas.attr['sub-border-radius'], border: datas.attr['sub-border'] }" class="img" :src="datas.Blocks[1].Contents[0].photoSrc"></image>
          </view>
          <view class="thumb-nav" @tap="gotoPage" data-ua_type="2" :data-url="datas.Blocks[2].Contents[0].Url">
            <image mode="aspectFill" :style="{ 'border-radius': datas.attr['sub-border-radius'], border: datas.attr['sub-border'] }" class="img" :src="datas.Blocks[2].Contents[0].photoSrc"></image>
          </view>
        </view>
      </view>
      <view class="clearfix" v-else>
        <block v-for="(item, index) in datas.Blocks" :key="index">
          <view :class="'thumb tmpl-block ' + datas.imgClass">
            <view class="thumb-nav" @click="gotoPage" :style="item.Contents[0].imgHeight" :data-url="item.Contents[0].Url">
              <view class="picplace" :data-width="item.Contents[0].calcWidth" :data-height="item.Contents[0].calcHeight" :style="item.Contents[0].divStyle + ';' + item.Contents[0].imgHeight">
                <image :style="'border-radius:' + datas.attr['sub-border-radius'] + '; border: ' + datas.attr['sub-border'] + '; ' + item.Contents[0].imgHeight" class="img" :src="item.Contents[0].photoSrc"></image>
              </view>
              <view :class="'cinner ' + datas.textFloatClass">
                <view v-if="item.Contents[0].Title" class="title" :style="item.Styles.Title">{{ item.Contents[0].Title }}</view>
                <view v-if="item.Contents[0].SubTitle" class="sub-title" :style="item.Styles.SubTitle"> {{ item.Contents[0].SubTitle }}</view>
                <view v-if="item.Contents[0].TimeRegion" class="time-region" :style="item.Styles.TimeRegion"> {{ item.Contents[0].TimeRegion }}</view>
                <view v-if="item.Contents[0].Remark" class="remark fc_default font18" :style="item.Styles.Remark"> {{ item.Contents[0].Remark }}</view>
              </view>
            </view>
          </view>
        </block>
      </view>
    </block>

    <!-- 垂直滑动 -->
    <block v-if="datas.VDyBlocks.length > 0">
      <!-- 垂直滑动标题 -->
      <block v-for="(item, index) in datas.VDyTitleBlocks" :key="index">
        <view class="tmpl-block" :style="item.Contents[0].divStyle">
          <image :src="item.Contents[0].photoSrc" :style="'width: 100%;height: 40rpx;border-radius:' + datas.attr['sub-border-radius'] + '; border: ' + datas.attr['sub-border']"></image>
        </view>
      </block>
      <!-- 垂直滑动列表 -->
      <view :class="datas.inMP ? '' : 'slider_wrap'">
        <view class="clearfix">
          <block v-for="(item, index) in datas.VDyBlocks" :key="index">
            <swiper class="swiper-text-container" vertical="true" autoplay="true" circular="true" interval="6000" duration="3000">
              <block v-for="(itemBlock, blockIndex) in item.Contents" :key="blockIndex">
                <swiper-item class="swiper-text-item" @touchmove="true">
                  <view class="thumb">
                    <view class="thumb-nav" @click="gotoPage" :data-url="itemBlock.Url" :style="item.Styles.Title">
                      <image class="img" v-if="itemBlock.Photo" :style="'display:inline-block;width:28rpx;height:32rpx;margin-right:4rpx;background:url(' + itemBlock.photoSrc + ');background-size:100% auto;vertical-align:middle;'"></image>
                      <block v-if="itemBlock.Title">{{ itemBlock.Title }}</block>
                    </view>
                  </view>
                </swiper-item>
              </block>
            </swiper>
          </block>
        </view>
      </view>
    </block>

    <!-- begin 水平，垂直，滑动 -->
    <block v-if="datas.DyBlocks.length > 0">
      <mc-swiper :data="datas"></mc-swiper>
    </block>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcNewcountdown from '../components/mc-newcountdown/mc-newcountdown.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcNewcountdown,
    },
  }
</script>

<style lang="scss" scoped>
  @import '@/v/home/assets/css/tpl.scss';
  .tmpl-block {
    position: relative;
    cursor: pointer;
  }
  .picplace {
    background-repeat: no-repeat;
    background-size: cover;
    background-position: center center;
    margin: 0 auto;
    position: relative;
    height: 0;
    overflow: hidden;
    .img {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      // border-radius: 16rpx;
    }
  }

  .dis_flex {
    display: flex;
    align-items: center;
  }

  .box_flex {
    flex: 1;
  }

  .cinner {
    min-height: 0;
  }

  .l_photoSrc {
    display: inline-block;
    width: 14px;
    height: 14px;
    margin-right: 5px;
    background-size: 100% 100%;
    vertical-align: middle;
    background-repeat: no-repeat;
    flex: none;
  }

  ._img {
    flex: none;
  }
</style>
