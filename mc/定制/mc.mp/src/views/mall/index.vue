<template>
  <div class="app-homecontainer">
    <!-- <el-row :gutter="24">
      <el-col :span="18"> -->
    <div class="app-homeleft">
      <!-- <div v-if="hasWeakAccount">
        <el-alert
          class="weakalert"
          title="重要公告：当前项目部分账号密码安全等级较低，存在泄露的风险，请尽快修改密码。"
          type="warning"
          show-icon
        >
          <a
            href="https://docs.mallcoo.cn/support/Doc/Detail/3/1187"
            target="_blank"
            class="box-more"
            >查看详细说明</a
          >
        </el-alert>
      </div> -->
      <div class="app-box">
        <div class="app-box">
          <div class="app-box-title">
            <span class="box-titleleft">数据总览</span>
            <div>
              <span class="box-titleright">数据更新时间：{{ updateTime }} 00:00:00</span>
              <!-- <a :href="url" target="_blank" class="box-more">更多数据</a> -->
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
import config from "@/utils/config";
//import { hasWeakAccount } from "@/api/home/";
export default {
  components: {
    Sumary,
    Anysic,
    ShopService,
    Agent,
    Notice
  },
  name: "App",
  data () {
    return {
      updateTime: "",
      url: "",
      mallid: ""
      //hasWeakAccount: false
    };
  },
  created () {
    this.getUrlParam();
    if (this.mallid) {
      window.location.replace(
        `${config.mpAdminUrl}/Mall/BasicSetting?mallID=${this.mallid}&groupID=4`
      );
      return;
    }
    this.setUpdateTime();
    this.url = process.env.VUE_APP_bi + this.mallid;
    //this.checkHasWeakAccount();
    //this.$store.dispatch("app/closeSideBar", { withoutAnimation: false });
  },
  mounted () { },
  methods: {
    setUpdateTime () {
      let d = new Date().toLocaleDateString();
      this.updateTime = d;
    },
    getQueryString (name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
      var r = window.location.search.substr(1).match(reg); //search,查询？后面的参数，并匹配正则
      if (r != null) return unescape(r[2]);
      return null;
    },
    getUrlParam () {
      this.mallid = this.getQueryString("mallID");
    }
    // async checkHasWeakAccount() {
    //   let res = await hasWeakAccount({ MallID: this.mallid });
    //   if (res && res.m == 1) {
    //     this.hasWeakAccount = res.d;
    //   }
    // }
  }
};
</script>
<style lang="scss">
body {
  line-height: inherit;
  background-color: #f2f6fc;
  min-width: 1380px;
}

.mcontent {
  min-height: auto;
  overflow: visible;
}

.mcontent .mcontent-in {
  padding: 0px !important;
}

.weakalert {
  width: 100%;
  margin-bottom: 10px;

  .el-alert__content {
    display: flex;
    line-height: 18px;

    span {
      display: inline-block;
    }

    p {
      margin-top: 0;
    }
  }
}
</style>
<style lang="scss" scoped></style>
