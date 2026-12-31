<template>
  <LayComponent :menuidentify="menuidentify" :isNet="false" :propOptions="propOptions">
    <app-main />
  </LayComponent>
</template>

<script>
import { AppMain } from "./components";
// import { LayComponent } from "mp.layout";

export default {
  name: "Layout",
  components: {
    AppMain,
    // LayComponent
  },
  data() {
    return {
      menuidentify: "/a/serviceconfig/",
      propOptions: {}
    };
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
