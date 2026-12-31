<!--
 * @Author: phil
 * @Date: 2025-05-14 12:28:14
-->
<template>
  <LayComponent :menuidentify="menuidentify" :isNet="false" :propOptions='propOptions'>
    <app-main />
  </LayComponent>
</template>

<script>
import { AppMain } from "./components";
import config from "@/utils/config";
import { LayComponent } from '@/components/mp.layout'

export default {
  name: "Layout",
  components: {
    AppMain,
    LayComponent
  },
  data() {
    return {
      menuidentify: "/a/home/",
      propOptions: {},
    };
  },
  created() {
    this.propOptions = config.propOptions;
  },
};
</script>

<style lang="scss" scoped>
</style>
