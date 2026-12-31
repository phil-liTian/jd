<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { defineComponent } from 'vue'
import { mapGetters } from 'vuex'
import { AppMain } from './components'

export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
  },
  data() {
    return {
      menuidentify: '/a/general/',
    }
  },
  computed: {
    ...mapGetters(['appId']),
  },
})
</script>

<style lang="scss" scoped></style>
