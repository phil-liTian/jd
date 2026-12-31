<template>
  <mp-layout :app-id="appId" v-if="!isQiankun" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
  <app-main v-else />
</template>

<script>
import { AppMain } from "./components";
import { mapGetters } from "vuex";
import config from "@/utils/config";

export default {
  name: "Layout",
  components: {
    AppMain,
  },
  computed: {
    ...mapGetters(["appId"]),
  },
  data() {
    return {
      isQiankun: window.__POWERED_BY_QIANKUN__,
      menuidentify: "/a/pms/",
      propOptions: ""
    };
  },
  created() {
    this.propOptions = config.propOptions;
  },
};
</script>

<style lang="scss" scoped>
</style>
