<template>
  <div class="app-container"></div>
</template>
<script>
import { mapGetters } from "vuex";
export default {
  data () {
    return {};
  },
  mounted () {
    this.goHandle();
  },
  computed: {
    ...mapGetters([
      "userType",
      "originmenus",
      "groupId",
      "projectId",
      "GroupIDList",
      "MallIDList",
    ]),
  },
  methods: {
    goHandle () {
      let {
        userType,
        originmenus,
        groupId,
        projectId,
        GroupIDList = [],
        MallIDList = [],
      } = this,
        url = "";
      originmenus.map((item, index) => {
        let res = item.ChildMenuList.filter((child) => {
          return child.Url.length > 0;
        });
        if (!url && res.length) {
          url = res[0].Url;
        }
      });

      url = url.split(/\/a\/crm3/)[1];
      let query = {};
      if (!groupId && !projectId) {
        switch (userType) {
          //8集团层
          case 9:
            query = { orgId: GroupIDList[0] };
            break;
          //3商场层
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

      this.$router
        .replace({
          path: url,
          query,
        })
        .catch(() => { });
    },
  },
};
</script>
<style scoped>
.app-container {
  padding: 10px;
}
</style>
