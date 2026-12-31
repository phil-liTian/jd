<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Shake_GetList')">
          <shakelist ref="shakeListRef" ></shakelist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Shake_GetDrawRecordPageList')">
          <shakedrawlist
            ref="shakedrawListRef"
          ></shakedrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Shake_GetWinRecordPageList')">
          <shakewinlist
            ref="shakewinListRef" 
          ></shakewinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import shakelist from "../shake/list";
import shakedrawlist from "../shake/drawlist";
import shakewinlist from "../shake/winlist";
export default {
  components: {
    shakelist,
    shakedrawlist,
    shakewinlist,
  },
  data() {
    return {
      title: "幸运摇一摇",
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
