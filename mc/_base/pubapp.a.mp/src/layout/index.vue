<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent, computed } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'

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
      menuidentify: '/a/pubapp/',
      propOptions: {
        baseUrl: config.mpBase,
        menuApi: config.mpBase,
        signoutUrl: config.signoutUrl,
        passwordUrl: config.passwordUrl,
        imgPath: config.pic,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
