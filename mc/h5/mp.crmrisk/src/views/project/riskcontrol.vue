<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="risk-container">
          <div class="risk-item">
            <div class="risk-title">积分风控</div>
            <div class="risk-context">
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-abinter">
                    <svg-icon icon-class="abinter"></svg-icon>
                  </span>
                  <span class="mg-l-5">异常积分审核</span>
                </p>
                <p class="line-text">
                  触发异常积分规则和积分上限规则的积分，需要人工进行审核判断
                </p>
                <p class="line-bot">
                  <span class="line-num">
                    <template v-if="bounsCount"
                      >{{
                        bounsCount.length > 15
                          ? bounsCount.slice(15) + "..."
                          : bounsCount
                      }}条待处理</template
                    >
                  </span>
                  <el-button type="text" @click="goAbInterHandle"
                    >去审核 ></el-button
                  >
                </p>
              </div>
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-abuser">
                    <svg-icon icon-class="abuser"></svg-icon>
                  </span>
                  <span class="mg-l-5">异常用户审核</span>
                </p>
                <p class="line-text">
                  触发异常用户预警规则以及其他原因被标记为异常的用户
                </p>
                <p class="line-bot">
                  <span class="line-num">
                    <template v-if="userCount"
                      >{{
                        userCount.length > 15
                          ? userCount.slice(15) + "..."
                          : userCount
                      }}条待处理</template
                    >
                  </span>
                  <el-button
                    type="text"
                    @click="
                      $router.push(
                        `/projectriskcontrol/abuser?orgId=${groupId}&projectId=${projectId}`
                      )
                    "
                    >去审核 ></el-button
                  >
                </p>
              </div>
            </div>
          </div>
          <div class="risk-item">
            <div class="risk-title">风控规则管理</div>
            <div class="risk-context">
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-rules">
                    <svg-icon icon-class="riskrules"></svg-icon>
                  </span>
                  <span class="mg-l-5">风控规则基础设置</span>
                </p>
                <p class="line-text">可设置黑名单用户禁止使用哪些功能。</p>
                <p class="line-bot">
                  <span class="line-num"></span>
                  <el-button
                    type="text"
                    @click="
                      $router.push(
                        `/projectriskcontrol/riskrules?orgId=${groupId}&projectId=${projectId}`
                      )
                    "
                    >去设置 ></el-button
                  >
                </p>
              </div>
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-rules">
                    <svg-icon icon-class="riskrules"></svg-icon>
                  </span>
                  <span class="mg-l-5">异常积分规则</span>
                </p>
                <p class="line-text">
                  设置异常积分规则，在用户积分时，拦截异常的积分。
                </p>
                <p class="line-bot">
                  <span class="line-num"></span>
                  <el-button
                    type="text"
                    @click="
                      $router.push(
                        `/projectriskcontrol/riskrules?orgId=${groupId}&projectId=${projectId}&activeName=2`
                      )
                    "
                    >去设置 ></el-button
                  >
                </p>
              </div>
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-rules">
                    <svg-icon icon-class="riskrules"></svg-icon>
                  </span>
                  <span class="mg-l-5">积分上限规则</span>
                </p>
                <p class="line-text">
                  积分上限规则，触发积分上限规则的可以由人工审核或直接积0分。
                </p>
                <p class="line-bot">
                  <span class="line-num"></span>
                  <el-button type="text" @click="goViewHandle"
                    >去设置 ></el-button
                  >
                </p>
              </div>

              <!-- <div class="risk-line">
              <p class="line-title">
                <span class="risk-icon icon-rules">
                  <svg-icon icon-class="riskrules"></svg-icon>
                </span>
                <span class="mg-l-5">异常用户规则</span>
              </p>
              <p class="line-text">设置异常积分预警规则，在用户积分后，通过用户积分记录发现可能异常的用户。</p>
              <p class="line-bot">
                <span class="line-num"></span>
                <el-button type="text">去设置 ></el-button>
              </p>
              </div>-->
            </div>
          </div>
          <div class="risk-item" v-if="checkPermission('RiskUserRecordList')">
            <div class="risk-title">特殊名单用户管理</div>
            <div class="risk-context">
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-blackabuser">
                    <svg-icon icon-class="bwabuser"></svg-icon>
                  </span>
                  <span class="mg-l-5">黑名单用户</span>
                </p>
                <p class="line-text">
                  标记为黑名单的用户，可以在这里查看、移出
                </p>
                <p class="line-bot">
                  <span class="line-num"></span>
                  <el-button
                    type="text"
                    @click="
                      $router.push(
                        `/projectriskcontrol/speciallist?orgId=${groupId}&projectId=${projectId}`
                      )
                    "
                    >去管理 ></el-button
                  >
                </p>
              </div>
              <div class="risk-line">
                <p class="line-title">
                  <span class="risk-icon icon-whiteabuser">
                    <svg-icon icon-class="bwabuser"></svg-icon>
                  </span>
                  <span class="mg-l-5">白名单用户</span>
                </p>
                <p class="line-text">
                  被标记为白名单的用户，即使触发异常规则，也不会被风控。
                </p>
                <p class="line-bot">
                  <span class="line-num"></span>
                  <el-button
                    type="text"
                    @click="
                      $router.push(
                        `/projectriskcontrol/speciallist?orgId=${groupId}&projectId=${projectId}`
                      )
                    "
                    >去管理 ></el-button
                  >
                </p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getRiskBonusCount, getRiskUserCount } from "@/api/group/index";

export default {
  data() {
    return { bounsCount: "", userCount: "", version: "" };
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "env"]),
    hostname() {
      let host = window.MallcooApi.host;
      host = host
        ? host
        //: `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/crm3`;
        : `//${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3`;
      return host;
    },
  },
  mounted() {
    this.version = window.MallcooApi.version;
    this.getRiskBonusCount();
    this.getRiskUserCount();
  },
  methods: {
    goAbInterHandle() {
      //跳的是crm站点的页面
      let { version, r1Url } = window.MallcooApi;
      let { groupId, projectId, env, hostname } = this,
        url = `${hostname}/point/abnormallist?orgId=${groupId}&projectId=${projectId}`;
      //如果部署的是2.0云端和2.0本地(1是3.0版，2是云端，3是本地)
      switch (version) {
        case 2:
        case 3:
          url = `${r1Url}?subGroupId=${groupId}&mallID=${projectId}`;
          break;
      }
      if ( window.__POWERED_BY_QIANKUN__ ) {
        if ( url.includes('/a/crm3') ) {
          url = url.replace('/a/crm3', '/a/basic/crm3');
        }
      }
      
      window.open(url, "_self");
    },
    goViewHandle() {
      //跳的是crm站点的页面
      let { version, r2Url } = window.MallcooApi;
      let { groupId, projectId, env, hostname } = this,
        url = `${hostname}/pointpool/projectmanage?orgId=${groupId}&projectId=${projectId}&activeName=5`;
      //如果部署的是2.0云端和2.0本地(2是云端，3是本地)
      switch (version) {
        case 2:
        case 3:
          url = `${r2Url}?subGroupId=${groupId}&mallID=${projectId}`;
          break;
      }

      if ( window.__POWERED_BY_QIANKUN__ ) {
        if ( url.includes('/a/crm3') ) {
          url = url.replace('/a/crm3', '/a/basic/crm3');
        }
      }

      window.open(url, "_self");
    },
    getRiskBonusCount() {
      let { groupId, projectId } = this;
      getRiskBonusCount({ groupId, projectId }).then((res) => {
        this.bounsCount = res.data || "";
      });
    },
    getRiskUserCount() {
      let { groupId, projectId } = this;
      getRiskUserCount({ groupId, projectId }).then((res) => {
        this.userCount = res.data || "";
      });
    },
  },
};
</script>
<style lang="scss" scoped>
@import "~@/styles/risk.scss";
</style>
