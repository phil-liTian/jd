<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="activeName" type="border-card" @tab-click="tabClick">
          <el-tab-pane name="1" label="接口日志" v-if="checkPermission('QueryApiLog')">
            <apiLogList></apiLogList>
          </el-tab-pane>
          <el-tab-pane name="2" label="回调日志" v-if="checkPermission('QueryApiLog')">
            <callbackList></callbackList>
          </el-tab-pane>
          <el-tab-pane name="3" label="通知日志" v-if="checkPermission('QueryApiLog')">
            <notifyList></notifyList>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import apiLogList from "./components/apiLogList";
import callbackList from "./components/callbackList";
import notifyList from "./components/notifyList";
export default {
  name: "logList",
  components: { apiLogList, callbackList, notifyList },
  data() {
    return {
      // activeName:process.env.VUE_APP_Open_Source?"1":"2",
      // displaySource:process.env.VUE_APP_Open_Source,
      activeName:"2",
       displaySource:false,
    };
  },
  methods: {
    tabClick(tab, evt) {
      this.$router.push({
        name: "logList",
        query: { a: tab.name }
      });
    }
  },
  mounted() {
    if (this.$route.query.a) {
      this.activeName = this.$route.query.a;
    }
  }
};
</script>
<style scoped lang="scss">
::v-deep .el-tabs {
  .el-tabs__nav-wrap {
    padding: 0px;
  }
  .el-tabs__content {
    padding: 10px 20px;
  }
}
</style>