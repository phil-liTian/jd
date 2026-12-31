<template>
  <LayComponent :menuidentify="menuidentify" :isNet="false" :propOptions='propOptions'>
    <app-main />
  </LayComponent>
</template>

<script>
import { AppMain } from "./components";
// import { LayComponent } from "mp.layout";
import config from "@/utils/config";

export default {
  name: "Layout",
  components: {
    AppMain,
    // LayComponent
  },
  data() {
    return {
      menuidentify: "/a/home/",
      propOptions: {}
    };
  },
  created() {
    this.propOptions = config.propOptions;
  },
};
</script>

<style lang="scss" scoped>
</style>
