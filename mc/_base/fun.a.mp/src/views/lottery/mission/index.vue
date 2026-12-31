<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Mission_GetList')">
           <missionlist ref="missionListRef"></missionlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Mission_GetDrawRecordPageList')">
            <missiondrawlist
            ref="missiondrawListRef"
          ></missiondrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Mission_GetWinRecordPageList')">
        <missionwinlist
            ref="missionwinListRef"
          ></missionwinlist>
        </el-tab-pane>
        <el-tab-pane label="全局配置" name="d" v-if="checkPermission('Mission_GetList')">
           <missionglobalconfig
            ref="missionglobalconfigRef"
          ></missionglobalconfig>
        </el-tab-pane> 
        <el-tab-pane label="任务记录" name="f" v-if="checkPermission('Mission_GetJoinRecordList')">
          <missionjoinlist
            ref="missionjoinlistRef"
          ></missionjoinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import missionglobalconfig from "../mission/globalconfig";
import missionlist from "../mission/list";
import missiondrawlist from "../mission/drawlist";
import missionwinlist from "../mission/winlist";
import missionjoinlist from "../mission/missionjoinlist";
export default {
  components: {
    missionglobalconfig,
    missionlist,
    missiondrawlist,
    missionwinlist,
    missionjoinlist,
  },
  data() {
    return {
      title: "任务抽奖",
      activeName: "a",
      lotteryType: this.$route.query.lotteryType,
    };
  },
  created() {
  },
  mounted() {},
  methods: {
    handleClick(tab, event) {
    },
  },
};
</script>

<style scoped></style>
