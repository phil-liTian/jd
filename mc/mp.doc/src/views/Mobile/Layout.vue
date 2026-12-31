<template>
  <div class="mobileLayout">
    <router-view />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import headcom from '@/views/Support/components/headcom.vue'
import config from '@/utils/config'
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
      } else if (route.path.toLowerCase().includes('mobile/home')) {
        router.push({ path: '/a/mdocs/Doc/detail', query: { ...route.query } })
      }
    }
  },
})
</script>

<style lang="scss" scoped>
.mobileLayout {
  width: 100%;
  height: 100%;
}
</style>
<style lang="scss">
html {
  min-width: 100%;
}
</style>
