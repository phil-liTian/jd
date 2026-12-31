<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>

    <div class="pg-box"  style="padding:0px">
      <el-tabs type="border-card">
        <el-tab-pane label="实物商品">
          <producthistory></producthistory>
        </el-tab-pane>
        <el-tab-pane v-if="isShowVPrize == true" label="虚拟商品">
          <vproducthistory></vproducthistory>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>

import producthistory from './components/producthistory'
import vproducthistory from './components/vproducthistory'
export default {
  components: {  producthistory, vproducthistory },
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