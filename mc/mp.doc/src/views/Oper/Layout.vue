<template>
  <!-- <LayComponent v-if="!isQiankun" :isShowHelp="true" menuidentify="/a/mdocs/" :propOptions="propOptions">
    <section class="app-main">
      <router-view class="main" />
    </section>
  </LayComponent>
  <section class="app-main" v-else>
      <router-view class="main" />
    </section> -->
  <mp-layout :app-id="appId" menu-identify="'/a/mdocs/'">
    <!-- <app-main /> -->
    <section class="app-main">
      <router-view class="main" />
    </section>
  </mp-layout>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, computed } from 'vue'
import { useStore } from 'vuex'
import { LayComponent } from 'mp.menu/index'
import headcom from '@/views/Oper/components/headcom.vue'
import leftnav from '@/views/Oper/components/leftnav.vue'
import config from '@/utils/config'


export default defineComponent({
  name: 'Layout',
  components: { headcom, leftnav, LayComponent },
  setup() {
    const store = useStore()
    
    // 从 store 中获取 appId
    const appId = computed(() => store.getters.appId)

    const propOptions = {
      baseUrl: config.baseUrl,
      menuApi: '', //本地代理到 //mp-t.mallcoo.cn
      signoutUrl: config.baseLogin,
      passwordUrl: config.passwordUrl,
      handleUrl: config.baseUrl + '/a/publicpage/service',
      imgPath: config.pictureUrl,
    }

    return {
      propOptions,
      appId,
      isQiankun: (window as any).__POWERED_BY_QIANKUN__
    }
  },
})
</script>

<style lang="scss" scoped></style>
