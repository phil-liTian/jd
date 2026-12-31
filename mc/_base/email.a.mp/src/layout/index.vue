<template>
  <mp-layout v-if="!isQiankun" :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
  <app-main v-else />
</template>

<script>
import { defineComponent } from 'vue'
import { mapGetters } from 'vuex'
import { AppMain } from './components'
// 本地菜单临时解决方案
window.propOptions = {
  baseUrl: config.mpBase,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: config.signoutUrl,
  passwordUrl: config.passwordUrl,
  handleUrl: config.handleUrl,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: config.authConfigApi,
}
export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  computed: {
    ...mapGetters(['appId']),
  },
  setup() {
    return {
      menuidentify: '/a/email/',
      isQiankun: window.__POWERED_BY_QIANKUN__,
      propOptions: window.propOptions,
    }
  },
})
</script>

<style lang="scss" scoped></style>
