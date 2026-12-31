<template>
  <LayComponent :menuidentify="menuidentify" :isNet="isNet" :mallName="mallName" :isShowHelp="false">
    <app-main />
  </LayComponent>
</template>

<script>
import { AppMain } from "./components";
// import { LayComponent } from "mp.layout";
import { mapGetters } from "vuex";

export default {
  name: "Layout",
  components: {
    AppMain,
    // LayComponent
  },
  computed: {
    ...mapGetters(["projectInfo", "appId", "groupId", "projectId"])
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
    return { menuidentify: "/a/crm3/", isNet: false, mallName: "" };
  }
};
</script>

<style lang="scss" scoped></style>
