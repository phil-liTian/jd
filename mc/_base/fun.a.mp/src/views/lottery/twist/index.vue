<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Twist_GetPageList')">
           <twistlist ref="twistListRef"></twistlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Twist_GetDrawRecordPageList')">
          <twistdrawlist
            ref="twistdrawListRef"
          ></twistdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Twist_GetWinRecordPageList')">
           <twistwinlist ref="twistwinListRef"></twistwinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import twistlist from "../twist/list";
import twistdrawlist from "../twist/drawlist";
import twistwinlist from "../twist/winlist";
export default {
  components: {
    twistlist,
    twistdrawlist,
    twistwinlist,
  },
  data() {
    return {
      title: "扭蛋机",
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
