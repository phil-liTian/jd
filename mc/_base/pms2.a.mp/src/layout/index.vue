<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { mapGetters } from 'vuex'
import config from '@/utils/config'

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
      menuidentify: '/a/pms2/',
      propOptions: {
        baseUrl: config.baseUrl,
        menuApi: config.baseUrl,
        signoutUrl: config.signoutUrl,
        handleUrl: config.handleUrl,
        imgPath: config.pictureUrl,
        pathname: window.location.pathname,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
