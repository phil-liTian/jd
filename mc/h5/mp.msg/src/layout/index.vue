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
import config from "@/utils/config";

export default {
  name: "Layout",
  components: {
    AppMain,
    LayComponent
  },
  data() {
    return {
      isQiankun: window.__POWERED_BY_QIANKUN__,
      propOptions: ""
    };
  },
  computed: {
    ...mapGetters(["appId"]),
    menuidentify() {
      return "/a/msg2/"
    }
  },
  created() {
    this.propOptions = config.propOptions;
  },
};
</script>

<style lang="scss" scoped>
</style>
