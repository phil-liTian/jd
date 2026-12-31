<template>
  <div id="app" class="app_bg">
    <keep-alive>
      <router-view v-if="$route.meta.keepAlive" />
    </keep-alive>
    <router-view v-if="!$route.meta.keepAlive"></router-view>
    <Toast></Toast>
    <Loading></Loading>
  </div>
</template>

<style lang="scss">
@import '~@/styles/base';
@import '~@/assets/advertisement/css/reset.scss';
@import '~@/assets/advertisement/css/common.scss';
.app_bg {
  background-color: #fff;
}
</style>
<style>
@import '~@/assets/advertisement/css/iconfont/iconfont.css';
@import '~@/assets/iconfont/iconfont.css';
</style>
<script>
import Toast from '@/components/Advertisement/Toast'
import Loading from '@/components/Advertisement/Loading'
export default {
  name: 'App',
  components: {
    Toast,
    Loading,
  },
}
</script>
