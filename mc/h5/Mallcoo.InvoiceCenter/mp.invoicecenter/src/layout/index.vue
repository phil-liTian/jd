<template>
  <!-- <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :propOptions="propOptions">
    <app-main />
  </LayComponent>
  <app-main a-else /> -->

  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent, computed } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
import config from '@/utils/config'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  setup() {
    const store = useStore()
    const appId = computed(() => store.getters.appId)
    
    return {
      appId,
      menuidentify: '/a/invoicecenter/',
      isQiankun: window.__POWERED_BY_QIANKUN__,
      propOptions: {
        baseUrl: config.baseUrl,
        menuApi: config.baseUrl,
        signoutUrl: config.signoutUrl,
        handleUrl: config.handleUrl,
        imgPath: config.pictureUrl,
        passwordUrl: config.passwordUrl
      }
    }
  },
})
</script>

<style lang="scss" scoped></style>
