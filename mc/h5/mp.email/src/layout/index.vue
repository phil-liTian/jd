<template>
  <mp-layout :app-id="appId" v-if="!isQiankun" :menu-identify="menuidentify" :isShowHelp="false">
    <app-main />
  </mp-layout>
  <app-main v-else />
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
import { mapGetters } from 'vuex'
// 本地菜单临时解决方案
window.propOptions = {
  baseUrl: process.env.VUE_APP_LOCAL,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `${process.env.VUE_APP_LOCAL}a/passport/LoginOut`,
  passwordUrl: `${process.env.VUE_APP_LOCAL}a/passport`,
  handleUrl: `${process.env.VUE_APP_LOCAL}a/publicpage/service`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: `${process.env.VUE_APP_LOCAL}api/pmsn/frame/authConfig/current`
};
export default defineComponent({
  name: 'Layout',
  components: {
    AppMain,
    LayComponent,
  },
  computed: {
    ...mapGetters(["appId"])
  },
  setup () {
    return { menuidentify: '/a/email/', isQiankun: window.__POWERED_BY_QIANKUN__ }
  },
})
</script>

<style lang="scss" scoped></style>
