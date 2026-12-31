<template>
  <!-- <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :isNet="false" :propOptions="propOptions">
    <app-main />
  </LayComponent>
  <app-main v-else /> -->
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { mapGetters } from 'vuex'
import { AppMain } from "./components";
import { LayComponent } from "mp.layout";

export default {
  name: "Layout",
  components: {
    AppMain,
    LayComponent
  },
  data() {
    return {
      isQiankun: window.__POWERED_BY_QIANKUN__,
      menuidentify: "/a/customtools/",
      propOptions: {}
    };
  },
  computed: {
    ...mapGetters(["appId"])
  },
  created() {
    this.initopts();
  },
  methods: {
    initopts() {
      this.propOptions = {
        baseUrl: process.env.VUE_APP_LOCAL,
        menuApi: '', // 本地代理到 https://midend.mp-t.mallcoo.cn
        signoutUrl: process.env.VUE_APP_SIGNOUT_URL,
        passwordUrl: process.env.VUE_APP_PASSWORD_URL,
        handleUrl: process.env.VUE_APP_BASE_SERVICE,
        imgPath: process.env.VUE_APP_PIC_ROOT
      }
    }
  }
};
</script>

<style lang="scss" scoped>
</style>
