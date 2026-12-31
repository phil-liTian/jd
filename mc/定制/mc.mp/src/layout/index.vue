<template>
  <mp-layout v-if="!isQiankun" :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
  <app-main v-else />
</template>

<script>
import { mapGetters } from "vuex";
import { AppMain } from "./components";

export default {
  name: "Layout",
  components: {
    AppMain,
  },
  data () {
    return {
      isQiankun: window.__POWERED_BY_QIANKUN__,
      menuidentify: "/a/home/",
      propOptions: {}
    };
  },
  computed: {
    ...mapGetters(["appId"])
  },
  created () {

  },
};
</script>

<style lang="scss" scoped></style>
