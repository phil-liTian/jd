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
    const propOptions = {
      baseUrl: config.baseApi,
      menuApi: '', //本地代理到 //mp-t.mallcoo.cn
      signoutUrl: config.loginUrl + '/Login',
      passwordUrl: config.passportUrl,
      handleUrl: config.baseApi + '/a/publicpage/service',
      imgPath: config.picUrl,
    }

    return { menuidentify: '/a/smscenter/', propOptions }
  },
})
</script>

<style lang="scss" scoped></style>
