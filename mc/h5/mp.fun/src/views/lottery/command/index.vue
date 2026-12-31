<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Command_GetList')">
<commandlist ref="commandListRef"></commandlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Command_GetDrawRecordPageList')">
          <commanddrawlist
            ref="commanddrawListRef"
          ></commanddrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Command_GetWinRecordPageList')">
           <commandwinlist
            ref="commandwinListRef"
          ></commandwinlist>
        </el-tab-pane>        
      </el-tabs>
    </div>
  </div>
</template>

<script>
import commandlist from "../command/list";
import commanddrawlist from "../command/drawlist";
import commandwinlist from "../command/winlist";
export default {
  components: {
        commandlist,
    commanddrawlist,
    commandwinlist,
  },
  data() {
    return {
      title: "口令抽奖",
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
