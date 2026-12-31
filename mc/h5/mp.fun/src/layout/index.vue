<template>
  <!-- <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :isNet="isNet" :mallName="mallName" :isShowHelp="false">
    <app-main />
  </LayComponent>
  <app-main v-else /> -->
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { mapGetters } from 'vuex'
import { AppMain } from './components'
// import { LayComponent } from 'mp.layout'

export default {
  name: 'Layout',
  components: {
    AppMain,
    // LayComponent,
  },
  computed: {
    ...mapGetters(["appId"])
  },
  data () {
    return { menuidentify: '/a/fun/', isNet: false, mallName: "", isQiankun: !!window.__POWERED_BY_QIANKUN__ }
  },
}
</script>

<style lang="scss" scoped></style>
