<template>
  <view v-if="templateName">
    <!-- #ifdef H5 -->
    <component :is="templateName" v-if="Message" :messages="Message"></component>
    <!-- #endif -->
    <!-- #ifndef H5 -->
    <menuCCode v-if="templateName === 'menuCCode' && Message" :messages="Message"></menuCCode>
    <activityCCode v-if="templateName === 'activityCCode' && Message" :messages="Message"></activityCCode>
    <bottomMenuCCode v-if="templateName === 'bottomMenuCCode' && Message" :messages="Message"></bottomMenuCCode>
    <ArticleCCode v-if="templateName === 'ArticleCCode' && Message" :messages="Message"></ArticleCCode>
    <rowCCode v-if="templateName === 'rowCCode' && Message" :messages="Message"></rowCCode>
    <discountCCode v-if="templateName === 'discountCCode' && Message" :messages="Message"></discountCCode>
    <distributionCCode v-if="templateName === 'distributionCCode' && Message" :messages="Message"></distributionCCode>
    <emptyCCode v-if="templateName === 'emptyCCode' && Message" :messages="Message"></emptyCCode>
    <exchangeCCode v-if="templateName === 'exchangeCCode' && Message" :messages="Message"></exchangeCCode>
    <floatNaviCCode v-if="templateName === 'floatNaviCCode' && Message" :messages="Message"></floatNaviCCode>
    <focusPhotosCCode v-if="templateName === 'focusPhotosCCode' && Message" :messages="Message"></focusPhotosCCode>
    <longimgCCode v-if="templateName === 'longimgCCode' && Message" :messages="Message"></longimgCCode>
    <memberCenterCCode v-if="templateName === 'memberCenterCCode' && Message" :messages="Message"></memberCenterCCode>
    <naviCCode v-if="templateName === 'naviCCode' && Message" :messages="Message"></naviCCode>
    <shopBottomMenuCCode v-if="templateName === 'shopBottomMenuCCode' && Message" :messages="Message"></shopBottomMenuCCode>
    <shopListCCode v-if="templateName === 'shopListCCode' && Message" :messages="Message"></shopListCCode>
    <shoppingLimitCCode v-if="templateName === 'shoppingLimitCCode' && Message" :messages="Message"></shoppingLimitCCode>
    <shoppingLimitNormalCCode v-if="templateName === 'shoppingLimitNormalCCode' && Message" :messages="Message"></shoppingLimitNormalCCode>
    <shoppingModelCCode v-if="templateName === 'shoppingModelCCode' && Message" :messages="Message"></shoppingModelCCode>
    <shopWaterfallCCode v-if="templateName === 'shopWaterfallCCode' && Message" :messages="Message"></shopWaterfallCCode>
    <tuanShoppingCCode v-if="templateName === 'tuanShoppingCCode' && Message" :messages="Message"></tuanShoppingCCode>
    <ucMenuCCode v-if="templateName === 'ucMenuCCode' && Message" :messages="Message"></ucMenuCCode>
    <userCardCCode v-if="templateName === 'userCardCCode' && Message" :messages="Message"></userCardCCode>
    <userCardPlusCCode v-if="templateName === 'userCardPlusCCode' && Message" :messages="Message"></userCardPlusCCode>
    <userInfoCCode v-if="templateName === 'userInfoCCode' && Message" :messages="Message"></userInfoCCode>
    <userQRCCode v-if="templateName === 'userQRCCode' && Message" :messages="Message"></userQRCCode>
    <waterfallCCode v-if="templateName === 'waterfallCCode' && Message" :messages="Message"></waterfallCCode>
    <userkbCCode v-if="templateName === 'userkbCCode' && Message" :messages="Message"></userkbCCode>
    <payMemberBottomCCode v-if="templateName === 'payMemberBottomCCode' && Message" :messages="Message"></payMemberBottomCCode>
    <payMemberCardCCode v-if="templateName === 'payMemberCardCCode' && Message" :messages="Message"></payMemberCardCCode>
    <payMemberModalCCode v-if="templateName === 'payMemberModalCCode' && Message" :messages="Message"></payMemberModalCCode>
    <!-- #endif -->
  </view>
</template>

<script>
  import activityCCode from '../../template/activityCCode.vue'
  import ArticleCCode from '../../template/ArticleCCode.vue'
  import bottomMenuCCode from '../../template/bottomMenuCCode.vue'
  import discountCCode from '../../template/discountCCode.vue'
  import distributionCCode from '../../template/distributionCCode.vue'
  import emptyCCode from '../../template/emptyCCode.vue'
  import exchangeCCode from '../../template/exchangeCCode.vue'
  import floatNaviCCode from '../../template/floatNaviCCode.vue'
  import focusPhotosCCode from '../../template/focusPhotosCCode.vue'
  import longimgCCode from '../../template/longimgCCode.vue'
  import memberCenterCCode from '../../template/memberCenterCCode.vue'
  import menuCCode from '../../template/menuCCode.vue'
  import naviCCode from '../../template/naviCCode.vue'
  import rowCCode from '../../template/rowCCode.vue'
  import shopBottomMenuCCode from '../../template/shopBottomMenuCCode.vue'
  import shopListCCode from '../../template/shopListCCode.vue'
  import shoppingLimitCCode from '../../template/shoppingLimitCCode.vue'
  import shoppingLimitNormalCCode from '../../template/shoppingLimitNormalCCode.vue'
  import shoppingModelCCode from '../../template/shoppingModelCCode.vue'
  import shopWaterfallCCode from '../../template/shopWaterfallCCode.vue'
  import tuanShoppingCCode from '../../template/tuanShoppingCCode.vue'
  import ucMenuCCode from '../../template/ucMenuCCode.vue'
  import userCardCCode from '../../template/userCardCCode.vue'
  import userCardPlusCCode from '../../template/userCardPlusCCode.vue'
  import userInfoCCode from '../../template/userInfoCCode.vue'
  import userQRCCode from '../../template/userQRCCode.vue'
  import waterfallCCode from '../../template/waterfallCCode.vue'
  import userkbCCode from '../../template/userkbCCode.vue'
  import payMemberBottomCCode from '../../template/payMemberBottomCCode.vue'
  import payMemberCardCCode from '../../template/payMemberCardCCode.vue'
  import payMemberModalCCode from '../../template/payMemberModalCCode.vue'
  export default {
    name: 'McTemplate',
    props: ['templateName', 'datas', 'idx', 'IsShowGrayTheme'],
    components: {
      menuCCode,
      activityCCode,
      bottomMenuCCode,
      ArticleCCode,
      rowCCode,
      discountCCode,
      distributionCCode,
      emptyCCode,
      exchangeCCode,
      floatNaviCCode,
      focusPhotosCCode,
      longimgCCode,
      memberCenterCCode,
      naviCCode,
      shopBottomMenuCCode,
      shopListCCode,
      shoppingLimitCCode,
      shoppingLimitNormalCCode,
      shoppingModelCCode,
      shopWaterfallCCode,
      tuanShoppingCCode,
      ucMenuCCode,
      userCardCCode,
      userCardPlusCCode,
      userInfoCCode,
      userQRCCode,
      waterfallCCode,
      userkbCCode,
      payMemberBottomCCode,
      payMemberCardCCode,
      payMemberModalCCode,
    },
    data() {
      return {
        Message: null,
      }
    },
    created() {
      const obj = {
        datas: this.datas,
        idx: this.idx,
        IsShowGrayTheme: this.IsShowGrayTheme,
      }
      this.Message = obj
    },
  }
</script>
