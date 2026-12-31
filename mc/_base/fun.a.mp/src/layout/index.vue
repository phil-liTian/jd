<template>
  <mp-layout :app-id="appId" v-if="!isQiankun" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
  <app-main v-else />
</template>

<script>
import { AppMain } from './components'
import { mapGetters } from 'vuex'

export default {
  name: 'Layout',
  components: {
    AppMain,
  },
  computed: {
    ...mapGetters(['appId']),
  },
  data () {
    return { menuidentify: '/a/fun/', isNet: false, mallName: "", isQiankun: !!window.__POWERED_BY_QIANKUN__ }
  },
}
</script>

<style lang="scss" scoped></style>
