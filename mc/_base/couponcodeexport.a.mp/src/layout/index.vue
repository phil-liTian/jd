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
    return { menuidentify: "/a/couponcodeexport/" };
  }
};
</script>

<style lang="scss" scoped>
</style>
