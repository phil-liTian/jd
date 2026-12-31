<template>
  <mp-layout :app-id="4" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  setup() {
    return {
      menuidentify: '/a/mdocs/',
      propOptions: {
        baseUrl: config.baseUrl,
        menuApi: config.baseUrl,
        signoutUrl: config.signoutUrl,
        passwordUrl: config.passwordUrl,
        imgPath: config.pictureUrl,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
