<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent } from 'vue'
import { mapGetters } from 'vuex'
import { AppMain } from './components'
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
      menuidentify: '/a/paas-custom/',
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
