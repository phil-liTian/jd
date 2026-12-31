<template>
  <!-- <LayComponent
    :menuidentify="menuidentify"
    :is-net="false"
    :logo-text="['4', '15'].includes(appId) ? '运营平台' : '后台用户管理'"
  >
  </LayComponent> -->
  <app-main />
</template>

<script>
import { mapGetters } from 'vuex'
import { AppMain } from './components'
import { LayComponent } from 'mp.layout'

export default {
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  data() {
    return { menuidentify: '/a/pmsn-cdp/' }
  },
  computed: {
    ...mapGetters(['appId']),
  },
}
</script>

<style lang="scss" scoped></style>
