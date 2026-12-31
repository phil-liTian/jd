<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Xbox_GetList')">
          <xboxlist ref="xboxListRef" ></xboxlist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('Xbox_GetDrawRecordPageList')">
          <xboxdrawlist
            ref="xboxdrawListRef"
          ></xboxdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('Xbox_GetWinRecordPageList')">
          <xboxwinlist
            ref="xboxwinListRef" 
          ></xboxwinlist>
        </el-tab-pane>        
        <el-tab-pane label="全局配置" name="d" v-if="checkPermission('Xbox_Config')">
          <xboxglobalconfig
            ref="xboxglobalconfigRef" 
          ></xboxglobalconfig>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import xboxlist from "../xbox/list";
import xboxdrawlist from "../xbox/drawlist";
import xboxwinlist from "../xbox/winlist";
import xboxglobalconfig from "../xbox/globalconfig";
export default {
  components: {
    xboxlist,
    xboxdrawlist,
    xboxwinlist,
    xboxglobalconfig,
  },
  data() {
    return {
      title: "盲盒",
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
