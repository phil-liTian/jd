<template>
  <LayComponent :menuidentify="menuidentify">
    <app-main />
  </LayComponent>
</template>

<script>
import { AppMain } from "./components";
import { LayComponent } from "mp.layout";

export default {
  name: "Layout",
  components: {
    AppMain,
    LayComponent
  },
  data() {
    return { menuidentify: "/a/couponyunshanfu2/" };
  }
};
</script>

<style lang="scss" scoped>
</style>
