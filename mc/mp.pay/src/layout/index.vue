<!--
 * @Author: phil
 * @Date: 2025-09-25 15:34:56
-->
<template>
  <!-- <LayComponent :menuidentify="menuidentify" :propOptions="propOptions"> </LayComponent> -->
  <app-main />
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
// import { LayComponent } from 'mp.menu/index'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    // LayComponent,
  },
  setup() {
    const config = import.meta.env

    return {
      menuidentify: '/a/pay/',
      propOptions: {
        baseUrl: config.VITE_APP_BASE,
        menuApi: config.VITE_APP_BASE,
        signoutUrl: `${config.VITE_APP_BASE}/a/passport/loginOut`,
        passwordUrl: `${config.VITE_APP_BASE}/a/passport/loginOut`,
        imgPath: config.VITE_APP_PICTUREURL,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
