<template>
  <div class="layout">
    <headcom class="head" />
    <router-view />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import headcom from '@/views/Support/components/headcom.vue'
import commonJS from '@/script/common'

export default defineComponent({
  name: 'Layout',
  components: { headcom },
  setup() {
    const router = useRouter()
    const route = useRoute()
    if (commonJS._isMobile()) {
      if (route.path.toLowerCase().includes('support/detail')) {
        router.push({ path: '/a/mdocs/mobile/detail', query: { ...route.query } })
      }
    } else {
      if (route.path.toLowerCase().includes('mobile/detail')) {
        router.push({ path: '/a/mdocs/support/detail', query: { ...route.query } })
      }
    }
  },
})
</script>

<style lang="scss" scoped>
.layout {
  width: 100%;
  height: 100%;
  padding-top: 130px;
  .head {
    position: fixed;
    top: 0;
    left: 0;
    min-width: 1000px;
    z-index: 2;
  }
}
</style>
