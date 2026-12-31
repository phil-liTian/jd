<template>
  <mp-layout :app-id="appId" v-if="!isQiankun" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
  <!-- <LayComponent v-if="!isQiankun" :menuidentify="menuidentify">
    <app-main />
  </LayComponent> -->
  

  <app-main v-else  />
</template>
<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { mapGetters } from 'vuex'
import { LayComponent } from 'mp.menu/index'
import config from '@/utils/config'
// 本地菜单临时解决方案
window.propOptions = {
  baseUrl: config.local,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: config.signoutUrl,
  passwordUrl: config.passwordUrl,
  handleUrl: config.handleUrl,
  imgPath: config.pic,
  authConfigApi: config.authConfigApi,
}
export default defineComponent({
  name: 'Layout',
  computed: {
    ...mapGetters(['appId']),
  },
  components: {
    AppMain,
    // LayComponent
  },
  setup() {
    return { menuidentify: '/a/marketing/', isQiankun: window.__POWERED_BY_QIANKUN__ }
  },
})
</script>

<style lang="scss" scoped></style>
