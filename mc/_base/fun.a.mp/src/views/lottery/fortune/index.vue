<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('FortuneList')">
            <fortunelist ref="fortuneListRef"></fortunelist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('FortuneDrawRecordList')">
          <fortunedrawlist
            ref="fortunedrawListRef"
          ></fortunedrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('FortuneWinRecordList')">
          <fortunewinlist
            ref="fortunewinListRef"
          ></fortunewinlist>
        </el-tab-pane>        
      </el-tabs>
    </div>
  </div>
</template>

<script>
import fortunelist from "../fortune/list";
import fortunedrawlist from "../fortune/drawrecordlist";
import fortunewinlist from "../fortune/winrecordlist";
export default {
  components: {
    fortunelist,
    fortunedrawlist,
    fortunewinlist,
  },
  data() {
    return {
      title: "幸运抽奖",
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
