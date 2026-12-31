<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-box">
        <div class="pg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="pg-con-box">
          <div class="report-container">
            <div class="report-item">
              <div class="report-title">积分报表</div>
              <div class="report-context">
                <div class="report-line">
                  <p class="line-title">
                    <span class="report-icon icon-abinter">
                      <svg-icon icon-class="pointreport" />
                    </span>
                    <span class="mg-l-5">用户积分清零预计算表</span>
                  </p>
                  <p class="line-text">
                    可以导出同一个积分池以及本商场将要被清零的积分数据，数据细分到每个会员。
                  </p>
                  <p class="line-bot">
                    <span class="line-num" />
                    <el-button
                      v-if="checkPermission('UserPreClearBonus')"
                      type="text"
                      @click="
                        $router.push(
                          `/report/project/userpreclearbonus/list?projectId=${projectId}&appId=${$route.query.appId}`
                        )
                      "
                      >历史记录 ></el-button
                    >
                    <el-button
                      v-if="checkPermission('UserpreclearbonusList')"
                      type="text"
                      @click="showDialog(3)"
                      >生成报表 ></el-button
                    >
                  </p>
                </div>
                <div
                  v-if="checkPermission('BonusStatementList_BS') && showStatement"
                  class="report-line"
                >
                  <p class="line-title">
                    <span class="report-icon icon-abinter">
                      <svg-icon icon-class="pointreport" />
                    </span>
                    <span class="mg-l-5">积分结算单</span>
                  </p>
                  <p class="line-text">
                    支持导出对账周期内同一个积分池下，各个项目与各积分结算单位（支持多商户同一主体结算）之间积分互相生产消耗进行结算。
                  </p>
                  <p class="line-bot">
                    <span class="line-num" />

                    <el-button
                      type="text"
                      @click="
                        $router.push(
                          `/report/project/bonusstatement?projectId=${projectId}&appId=${$route.query.appId}`
                        )
                      "
                      >查看报表 ></el-button
                    >
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="50%"
      center
      :show-close="false"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      destroy-on-close
    >
      <addPointReport :type="type" @hideDialog="hideDialog" @gotoList="gotoList" />
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import addPointReport from "./add.vue";
import { isUsable } from "@/api/bonusstatement/index";

export default {
  components: { addPointReport },
  data() {
    return {
      dialogVisible: false,
      dialogTitle: "",
      type: "",
      // 是否显示积分结算单功能
      showStatement: false
    };
  },
  computed: {
    ...mapGetters(["groupId"]),
    ...mapGetters(["projectId"])
  },
  mounted() {
    this.isUsableStatement();
  },
  methods: {
    showDialog(type) {
      this.type = type;
      this.dialogVisible = true;
      switch (type) {
        case 1:
          this.dialogTitle = "集团积分对账单生成";
          break;
        case 2:
          this.dialogTitle = "积分清零预计算报表";
          break;
        case 3:
          this.dialogTitle = "用户积分清零预计算表";
          break;
        default:
          this.dialogTitle = "";
          break;
      }
    },
    hideDialog() {
      this.dialogVisible = false;
    },
    // 去生成记录列表
    gotoList(type) {
      const { groupId, projectId } = this;
      const appId = this.$route.query.appId;
      if (type == 1) {
        this.$router.push(`/report/pointstatement/list?projectId=${projectId}&appId=${appId}`);
      }
      if (type == 2) {
        this.$router.push(`/report/pointpreclearing/list?projectId=${projectId}&appId=${appId}`);
      }
      if (type == 3) {
        this.$router.push(
          `/report/project/userpreclearbonus/list?projectId=${projectId}&appId=${appId}`
        );
      }
    },
    isUsableStatement() {
      isUsable({ groupId: this.groupId }).then(res => {
        if (res && res.bizCode == 1 && res.data) {
          this.showStatement = true;
        } else {
          this.showStatement = false;
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
@import "~@/styles/report.scss";
</style>
