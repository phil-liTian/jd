<template>
  <!-- <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :propOptions="propOptions">
    <app-main />
  </LayComponent>
  <app-main v-else /> -->
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>
<script>
import { computed, defineComponent } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  setup() {
    const store = useStore()
    
    const propOptions = {
      baseUrl: process.env.VUE_APP_BASE,
      menuApi: '', //本地代理到 //mp-t.mallcoo.cn
      signoutUrl: process.env.VUE_APP_LOGIN,
      passwordUrl: process.env.VUE_APP_PASSPORT,
      handleUrl: process.env.VUE_APP_BASE + '/a/publicpage/service',
      imgPath: process.env.VUE_APP_PIC_ROOT,
    }

    // 使用 store 中的 appId
    const appId = computed(() => {
      return store.getters.appId
    })

    return { appId, menuidentify: '/a/opapp/', propOptions, isQiankun: window.__POWERED_BY_QIANKUN__ }
  },
})
</script>

<style lang="scss" scoped></style>
