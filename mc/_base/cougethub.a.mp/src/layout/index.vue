<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { AppMain } from './components'
import { mapGetters } from 'vuex'

export default {
  name: 'Layout',
  components: {
    AppMain,
  },
  data() {
    return {
      isQiankun: window.__POWERED_BY_QIANKUN__,
    }
  },
  computed: {
    ...mapGetters(['appId']),
    menuidentify() {
      return '/a/cougethub/'
    },
  },
}
</script>

<style lang="scss" scoped></style>
