<!--
 * @Author: phil
 * @Date: 2025-05-20 13:42:24
-->
<template>
  <!-- <LayComponent :menuidentify="menuidentify" :propOptions="propOptions"> -->
  <app-main />
  <!-- </LayComponent> -->
</template>

<script>
import { defineComponent } from 'vue'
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
    return {
      menuidentify: '/a/chat/',
      propOptions: {
        baseUrl: config.local,
        menuApi: config.local,
        signoutUrl: `${config.local}/a/passport/loginOut`,
        passwordUrl: `${config.local}/a/pmsn`,
        imgPath: config.pic,
      },
    }
  },
})
</script>

<style lang="scss" scoped></style>
