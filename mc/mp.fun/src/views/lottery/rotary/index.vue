<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Rotary_GetList')">
          <rotarylist ref="rotaryListRef" ></rotarylist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Rotary_GetDrawRecordPageList')">
          <rotarydrawlist
            ref="rotarydrawListRef"
          ></rotarydrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Rotary_GetWinRecordPageList')">
          <rotarywinlist
            ref="rotarywinListRef" 
          ></rotarywinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import rotarylist from "../rotary/list";
import rotarydrawlist from "../rotary/drawlist";
import rotarywinlist from "../rotary/winlist";
export default {
  components: {
    rotarylist,
    rotarydrawlist,
    rotarywinlist,
  },
  data() {
    return {
      title: "幸运大转盘",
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
