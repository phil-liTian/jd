<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { mapGetters } from 'vuex'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  computed: {
    ...mapGetters(['appId']),
  },
  setup() {
    const propOptions = {
      baseUrl: config.local,
      menuApi: config.local,
      signoutUrl: `${config.mpBase}/a/passport/loginOut`,
      handleUrl: config.local,
      imgPath: process.env.VUE_APP_PIC_ROOT,
      passwordUrl: `${config.mpBase}/a/pmsn`
    }

    return {
      propOptions,
      menuidentify: '/a/wecom/',
    }
  },
})
</script>

<style lang="scss" scoped></style>
