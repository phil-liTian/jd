<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>
<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { mapGetters } from 'vuex'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  computed: {
    ...mapGetters(['appId']),
  },
  setup() {
    return { menuidentify: '/a/smscenter/' }
  },
})
</script>

<style lang="scss" scoped></style>
