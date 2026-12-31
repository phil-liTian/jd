<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Scroll_GetList')">
          <scrolllist ref="scrollListRef" ></scrolllist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Scroll_GetDrawRecordPageList')">
          <scrolldrawlist
            ref="scrolldrawListRef"
          ></scrolldrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Scroll_GetWinRecordPageList')">
          <scrollwinlist
            ref="scrollwinListRef" 
          ></scrollwinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import scrolllist from "../scroll/list";
import scrolldrawlist from "../scroll/drawlist";
import scrollwinlist from "../scroll/winlist";
export default {
  components: {
    scrolllist,
    scrolldrawlist,
    scrollwinlist,
  },
  data() {
    return {
      title: "幸运滚滚乐",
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
