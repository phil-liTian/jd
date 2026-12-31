<template>
  <LayComponent :menuidentify="menuidentify" logoText="运营平台" iscustom="custom">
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
    return { menuidentify: "/a/custom/", isMall:true};
  },
  created(){
    this.isMall = this.$route.meta.mall
  }
};
</script>

<style lang="scss" scoped>
</style>
