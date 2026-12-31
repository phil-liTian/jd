<template>
  <LayComponent :isShowHelp="true" menuidentify="/a/mdocs/" :propOptions="propOptions">
    <section class="app-main">
      <router-view class="main" />
    </section>
  </LayComponent>
</template>

<script lang="ts">
import { defineComponent, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { LayComponent } from 'mp.menu/index'
import headcom from '@/views/Oper/components/headcom.vue'
import leftnav from '@/views/Oper/components/leftnav.vue'
import config from '@/utils/config'

export default defineComponent({
  name: 'Layout',
  components: { headcom, leftnav, LayComponent },
  setup() {
    const propOptions = {
      baseUrl: config.baseUrl,
      menuApi: '', //本地代理到 //mp-t.mallcoo.cn
      signoutUrl: config.signoutUrl,
      passwordUrl: config.passwordUrl,
      handleUrl: config.handleUrl,
      imgPath: config.pictureUrl,
    }
    return {
      propOptions,
    }
  },
})
</script>

<style lang="scss" scoped></style>
