<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Scratch_GetList')">
          <scratchlist ref="scratchListRef" ></scratchlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Scratch_GetDrawRecordPageList')">
          <scratchdrawlist
            ref="scratchdrawListRef"
          ></scratchdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Scratch_GetWinRecordPageList')">
          <scratchwinlist
            ref="scratchwinListRef" 
          ></scratchwinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import scratchlist from "../scratch/list";
import scratchdrawlist from "../scratch/drawlist";
import scratchwinlist from "../scratch/winlist";
export default {
  components: {
    scratchlist,
    scratchdrawlist,
    scratchwinlist,
  },
  data() {
    return {
      title: "幸运刮刮乐",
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
