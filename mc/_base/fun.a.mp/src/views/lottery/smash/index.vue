<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Smash_GetPageList')">
           <smashlist ref="smashListRef"></smashlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Smash_GetDrawRecordPageList')">
          <smashdrawlist
            ref="smashdrawListRef"
          ></smashdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Smash_GetWinRecordPageList')">
          <smashwinlist ref="smashwinListRef"></smashwinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import smashlist from "../smash/list";
import smashdrawlist from "../smash/drawlist";
import smashwinlist from "../smash/winlist";
export default {
  components: {
    smashlist,
    smashdrawlist,
    smashwinlist,
  },
  data() {
    return {
      title: "砸金蛋",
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
