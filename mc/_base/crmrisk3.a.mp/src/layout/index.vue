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
    ...mapGetters(["projectInfo", "appId", "groupId", "projectId"]),
  },
  mounted () {
    const { appId, projectId, groupId, projectInfo } = this;
    if (appId == 5) {
      this.mallName = projectInfo[projectId].projectName;
    } else if (appId == 9) {
      this.mallName = projectInfo[groupId].groupName;
    }
  },
  data () {
    return { menuidentify: "/a/crmrisk3/", isNet: false, mallName: "" };
  },
};
</script>

<style lang="scss" scoped></style>
