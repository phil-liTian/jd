<template>
  <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :isNet="false" :propOptions="propOptions">
    <app-main />
  </LayComponent>
  <app-main v-else />
</template>

<script>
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
