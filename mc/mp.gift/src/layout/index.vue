<template>
  <LayComponent :menuidentify="menuidentify" :propOptions="propOptions">
    <app-main />
  </LayComponent>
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
