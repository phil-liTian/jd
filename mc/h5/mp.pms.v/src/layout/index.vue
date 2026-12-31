<template>
  <!-- <mp-layout :app-id="appId" :menu-identify="menuidentify">
  </mp-layout> -->
  <app-main />

</template>

<script>
import { defineComponent, computed } from 'vue'
import { useStore } from 'vuex'
import { AppMain } from './components'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  setup() {
    const store = useStore()
    const appId = computed(() => store.getters.appId)

    return {
      appId,
      menuidentify: '/a/pms2/',
    }
  },
})
</script>

<style lang="scss" scoped></style>