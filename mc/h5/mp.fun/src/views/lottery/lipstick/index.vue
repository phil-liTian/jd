<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="checkPermission('Lipstic_GetPageList')">
           <lipsticklist ref="lipstickListRef"></lipsticklist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="checkPermission('LipsticDrawRecordList')">
          <lipstickdrawdist
            ref="lipstickdrawListRef"
          ></lipstickdrawdist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="checkPermission('LipsticWinRecordList')">
          <lipstickwinlist
            ref="lipstickwinListRef"
          ></lipstickwinlist>
        </el-tab-pane>
        <el-tab-pane label="全局配置" name="d" v-if="checkPermission('LipstickConfig')">
            <lipstickconfig
            ref="lipstickconfigRef"
          ></lipstickconfig>
        </el-tab-pane>
        <el-tab-pane label="闯关记录" name="e" v-if="checkPermission('PassRecordList')">
          <lipstickpassrecordlist
            ref="lipstickpassrecordlistRef"
          ></lipstickpassrecordlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import lipsticklist from "../lipstick/list";
import lipstickdrawdist from "../lipstick/drawdist";
import lipstickwinlist from "../lipstick/winlist";
import lipstickconfig from "../lipstick/config";
import lipstickpassrecordlist from "../lipstick/passrecordlist";
export default {
  components: {
    lipsticklist,
    lipstickdrawdist,
    lipstickwinlist,
    lipstickconfig,
    lipstickpassrecordlist,
  },
  data() {
    return {
      title: "口红机",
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
