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
    AppMain,
  },
  computed: {
    ...mapGetters(["appId"]),
  },
  data() {
    //isNet，后台是java还是.net
    return { menuidentify: "/a/medal/", isNet: false };
  }
};
</script>

<style lang="scss" scoped>
</style>
