<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Guess_GetList')">
           <guesslist ref="guessListRef"></guesslist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Guess_GetDrawRecordPageList')">
           <guessdrawlist
            ref="guessdrawListRef"
          ></guessdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Guess_GetWinRecordPageList')">
           <guesswinlist
            ref="guesswinListRef"
          ></guesswinlist>
        </el-tab-pane>
        <el-tab-pane label="全局配置" name="d" v-if="checkPermission('Guess_Config')">
           <guessglobalconfig
            ref="guessglobalconfigRef"
          ></guessglobalconfig>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import guesslist from "../guess/list";
import guessdrawlist from "../guess/drawlist";
import guesswinlist from "../guess/winlist";
import guessglobalconfig from "../guess/globalconfig";
export default {
  components: {
      guesslist,
    guessdrawlist,
    guesswinlist,
    guessglobalconfig,
  },
  data() {
    return {
      title: "竞猜抽奖",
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
