<template>
  <div class="app-container" />
</template>
<script>
import { mapGetters } from "vuex";
export default {
  data() {
    return {};
  },
  mounted() {
    const { appId, projectId } = this;
    if (appId == 5 && projectId) {
      //const mallurl = `https://${process.env.VUE_APP_COOKIE_DOMAIN}?mallID=${projectId}`;
      const mallurl = `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/home/mall/index?mallID=${projectId}`;
      location.replace(mallurl);
      return;
    }
    this.goHandle();
  },
  computed: {
    ...mapGetters([
      "userType",
      "originmenus",
      "appId",
      "groupId",
      "projectId",
      "GroupIDList",
      "MallIDList"
    ])
  },
  methods: {
    goHandle() {
      let { userType, originmenus, groupId, projectId, GroupIDList = [], MallIDList = [] } = this,
        url = "";
      originmenus.map((item, index) => {
        const res = item.ChildMenuList.filter(child => {
          return child.Url.length > 0;
        });
        if (!url && res.length) {
          url = res[0].Url;
        }
      });

      let query = {},
        isHas = url.includes("/a/pmsn/"); // pmsn站点有个页面的菜单入口在crm站点

      url = isHas ? url : url.split(/\/a\/crm3/)[1];

      if (!groupId && !projectId) {
        switch (userType) {
          // 1、6跳系统运营层
          case 1:
          case 6:
            query = {};
            break;
          // 8跳集团层
          case 8:
            query = { orgId: GroupIDList[0] };
            break;
          // 2、3跳商场层
          case 2:
          case 3:
            query = { orgId: GroupIDList[0], projectId: MallIDList[0] };
            break;
        }
      } else if (groupId && !projectId) {
        query = { orgId: groupId };
      } else if (groupId && projectId) {
        query = { orgId: groupId, projectId };
      }

      if (isHas) {
        window.open(url, "_self");
        return;
      }

      url = url || "/noauth/index";

      this.$router
        .replace({
          path: url,
          query
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped>
.app-container {
  padding: 10px;
}
</style>
