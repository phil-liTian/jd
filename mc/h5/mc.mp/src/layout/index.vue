<template>
  <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :isNet="false" :propOptions='propOptions'>
    <app-main />
  </LayComponent>
  <app-main v-else />
</template>

<script>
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
  created () {

  },
};
</script>

<style lang="scss" scoped></style>
