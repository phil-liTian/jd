<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { AppMain } from "./components";
import { mapGetters } from "vuex";

export default {
  name: "Layout",
  components: {
    AppMain
  },
  computed: {
    ...mapGetters(['appId']),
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
        baseUrl: config.mpBase,
        menuApi: '', // 本地代理到 https://midend.mp-t.mallcoo.cn
        signoutUrl: config.signoutUrl,
        passwordUrl: config.passwordUrl,
        handleUrl: config.handleUrl,
        imgPath: config.imgPath
      }
    }
  }
};
</script>

<style lang="scss" scoped>
</style>
