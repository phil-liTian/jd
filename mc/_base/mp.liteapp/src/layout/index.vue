<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { computed, defineComponent } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
import config from '@/utils/config'
// 本地菜单临时解决方案
window.propOptions = {
  baseUrl: config.mpBase,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: config.signoutUrl,
  passwordUrl: config.passwordUrl,
  handleUrl: config.handleUrl,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: config.authConfigApi
};
export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  setup () {
    const store = useStore()
    const appId = computed(() => store.getters.appId)
    return { menuidentify: '/a/liteapp2/', appId }
  },
})
</script>

<style lang="scss" scoped></style>
