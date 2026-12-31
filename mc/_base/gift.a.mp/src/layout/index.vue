<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent, computed } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'
import config from '@/utils/config'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  setup() {
    const store = useStore()
    const appId = computed(() => store.getters.appId)
    return {
      appId,
      menuidentify: '/a/gift/',
      propOptions: {
        baseUrl: config.baseUrl,
        menuApi: config.baseUrl,
        signoutUrl: `${config.baseUrl}/a/passport/loginOut`,
        passwordUrl: `${config.baseUrl}/a/pmsn`,
        imgPath: config.pictureUrl,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
