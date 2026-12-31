<template>
  <div class="app-homecontainer">
    <!-- <el-row :gutter="24">
      <el-col :span="18"> -->
    <div class="app-homeleft">
      <div class="app-box">
        <div class="app-box">
          <div class="app-box-title">
            <span class="box-titleleft">数据总览</span>
            <div>
              <span class="box-titleright">数据更新时间：{{ updateTime }} 00:00:00</span>
              <a :href="url" target="_blank" class="box-more">更多数据</a>
            </div>
          </div>
          <div class="app-box-con app-sumary-con">
            <Sumary :mallid="mallid"></Sumary>
          </div>
        </div>
        <Anysic :mallid="mallid"></Anysic>
      </div>
    </div>
    <!-- </el-col> -->
    <!-- <el-col :span="6"> -->
    <div class="app-homeright">
      <ShopService :mallid="mallid"></ShopService>
      <Agent :mallid="mallid"></Agent>
      <Notice :mallid="mallid"></Notice>
    </div>
    <!-- </el-col>
    </el-row> -->
  </div>
</template>

<script>
import "@/styles/home.scss";
import Sumary from "@/components/home/Sumary.vue";
import Anysic from "@/components/home/Anysic.vue";
import ShopService from "@/components/home/ShopService.vue";
import Agent from "@/components/home/Agent.vue";
import Notice from "@/components/home/Notice.vue";

export default {
  components: {
    Sumary,
    Anysic,
    ShopService,
    Agent,
    Notice
  },
  name: "App",
  data() {
    return {
      updateTime: "",
      url: "",
      mallid: ""
    };
  },
  created() {
    this.setUpdateTime();
    this.getUrlParam();
    let hostname = window.location.hostname;
    let protocol = window.location.protocol;
    this.url = protocol + "//bi." + hostname + "/v2/dashboard/me/" + this.mallid;
  },
  mounted() {},
  methods: {
    setUpdateTime() {
      let d = new Date().toLocaleDateString();
      this.updateTime = d;
    },
    getQueryString(name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
      var r = window.location.search.substr(1).match(reg); //search,查询？后面的参数，并匹配正则
      if (r != null) return unescape(r[2]);
      return null;
    },
    getUrlParam() {
      this.mallid = this.getQueryString("mallID");
    }
  }
};
</script>
<style lang="scss">
body {
  line-height: inherit;
}
.mcontent {
  min-height: auto;
  overflow: visible;
}
.mcontent .mcontent-in {
  padding: 0px !important;
}
</style>
<style lang="scss" scoped>
*,
::before,
::after {
  box-sizing: content-box;
}
</style>
