<template>
  <view class="content">
    <view class="title">{{ title }}</view>
    <view class="authorize"> 点击:<UPButton class="customBtn" @click="btnClick" :scope="scope" :style="{ width: '8rem', height: '2.4rem', backgroundColor: 'red' }"> 授权button </UPButton> </view>
    <view class="authorize" style="margin-top: 50rpx; display: flex"
      >code:
      <input type="text" style="width: 8rem" v-model="code" placeholder="长按复制code" />
    </view>
  </view>
</template>
<script>
  import Vue from 'vue'
  import vueCupUi from '@/static/js/unionpay/vue-cup-ui.common.js'
  import '@/static/css/unionpay/vue-cup-ui.css'
  Vue.use(vueCupUi)
  export default {
    data() {
      return {
        title: 'uniapp授权',
        scope: 'scope.mobile',
        code: '',
      }
    },
    onLoad() {},
    methods: {
      //授权联登
      btnClick(result) {
        // eslint-disable-next-line no-alert
        alert(result.code)
        console.log('*************************')
        console.log(result.code);
        console.log('*************************')
        this.code = result.code
      },
    },
  }
</script>

<style>
  .content {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
  }
  .title {
    text-align: center;
    font-size: 60rpx;
    padding: 100rpx;
  }
  .authorize {
    display: flex;
    align-items: center;
    justify-content: space-between;
    width: 50%;
  }

  .text-area {
    display: flex;
    justify-content: center;
  }
</style>
