<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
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

    const appId = computed(() => store.state.user.appId)

    return {
      appId,
      menuidentify: '/a/smscenter/',
    }
  },
})
</script>

<style lang="scss" scoped></style>
