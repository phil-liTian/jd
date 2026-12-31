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
    ...mapGetters(['appId']),
  },
  data () {
    return { menuidentify: "/a/custom/", isMall: true };
  },
  created () {
    this.isMall = this.$route.meta.mall
  }
};
</script>

<style lang="scss" scoped></style>
