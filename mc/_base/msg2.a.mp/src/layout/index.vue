<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
</template>

<script>
import { AppMain } from "./components";
import { LayComponent } from "mp.layout";
import { mapGetters } from "vuex";
import config from "@/utils/config";

export default {
  name: "Layout",
  components: {
    AppMain,
    LayComponent
  },
  data() {
    return {
      propOptions: ""
    };
  },
  computed: {
    ...mapGetters(["appId"]),
    menuidentify() {
      return "/a/msg2/";
    }
  },
  created() {
    this.propOptions = config.propOptions;
  }
};
</script>

<style lang="scss" scoped>
</style>
