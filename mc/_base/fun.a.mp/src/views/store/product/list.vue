<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>

    <div class="pg-box"  style="padding:0px">
      <el-tabs type="border-card">
        <el-tab-pane label="实物商品">
          <productlist></productlist>
        </el-tab-pane>
        <el-tab-pane v-if="isShowVPrize == true" label="虚拟商品">
          <vproductlistofmall></vproductlistofmall>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>

import productlist from './components/productlist'
import vproductlistofmall from './components/vproductlistofmall'
export default {
  components: {  productlist, vproductlistofmall },
  props:{
    isShowVPrize: {
      type: Boolean,
      default: process.env.VUE_APP_ISSHOW_VPRIZE=='1',
    },    
  },
}
</script>
<style scoped>
</style>