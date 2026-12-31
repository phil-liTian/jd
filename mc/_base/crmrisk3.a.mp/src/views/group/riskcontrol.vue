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
              <div class="risk-line" v-if="version == 1">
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
                  <el-button type="text" @click="viewHandle"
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
                      $router.push(`/groupriskcontrol/abuser?orgId=${groupId}`)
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
                        `/groupriskcontrol/riskrules?orgId=${groupId}`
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
                        `/groupriskcontrol/riskrules?orgId=${groupId}&activeName=2`
                      )
                    "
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
              <p class="line-text">设置异常用户预警规则，在用户积分后，通过用户积分记录发现可能异常的用户。</p>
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
                        `/groupriskcontrol/speciallist?orgId=${groupId}`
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
                        `/groupriskcontrol/speciallist?orgId=${groupId}`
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
import config from "@/utils/config";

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
        : `//${config.mpHost}/a/crm3`;
      return host;
    },
  },
  mounted() {
    this.version = window.MallcooApi.version;
    this.getRiskBonusCount();
    this.getRiskUserCount();
  },
  methods: {
    viewHandle() {
      let { groupId, env, hostname } = this,
        url = `${hostname}/point/abnormalproject?orgId=${groupId}`;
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
