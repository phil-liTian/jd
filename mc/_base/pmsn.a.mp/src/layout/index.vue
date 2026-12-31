<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <app-main />
  </mp-layout>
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
    return { menuidentify: "/a/pmsn/" };
  },
  computed: {
    ...mapGetters(["appId"]),
  },
};
</script>

<style lang="scss" scoped></style>
