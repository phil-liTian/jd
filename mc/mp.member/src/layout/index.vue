<template>
  <LayComponent v-if="!isQiankun" :menuidentify="menuidentify">
    <app-main />
  </LayComponent>
  <app-main v-else />
</template>

<script>
import { defineComponent } from 'vue'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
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
  setup () {
    return { menuidentify: '/a/memberight', isQiankun: window.__POWERED_BY_QIANKUN__ }
  },
})
</script>

<style lang="scss" scoped></style>
