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
  computed: {
    ...mapGetters(['appId']),
  },
  components: {
    AppMain,
  },
  setup() {
    return {
      menuidentify: '/a/invoicecenter/',
    }
  },
})
</script>

<style lang="scss" scoped></style>
