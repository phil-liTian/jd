<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="活动管理" name="a" v-if="showTab('a')">
          <fortunelist ref="fortuneListRef" v-if="this.lotteryType == 1"></fortunelist>
          <lipsticklist ref="lipstickListRef" v-if="this.lotteryType == 2"></lipsticklist>
          <smashlist ref="smashListRef" v-if="this.lotteryType == 3"></smashlist>
          <twistlist ref="twistListRef" v-if="this.lotteryType == 4"></twistlist>
          <rotarylist ref="rotaryListRef" v-if="this.lotteryType == 5"></rotarylist>
          <xboxlist ref="xboxListRef" v-if="this.lotteryType == 6"></xboxlist>
             <shakelist ref="shakeListRef" v-if="this.lotteryType == 7"></shakelist>
             <scratchlist ref="scratchListRef" v-if="this.lotteryType == 8"></scratchlist>
              <scrolllist ref="scrollListRef" v-if="this.lotteryType == 9"></scrolllist>
 <missionlist ref="missionListRef" v-if="this.lotteryType == 10"></missionlist>
 <commandlist ref="commandListRef" v-if="this.lotteryType == 11"></commandlist>
  <guesslist ref="guessListRef" v-if="this.lotteryType == 20"></guesslist>
        </el-tab-pane>
        <el-tab-pane label="参与记录" name="b" v-if="showTab('b')">
          <fortunedrawlist
            ref="fortunedrawListRef"
            v-if="this.lotteryType == 1"
          ></fortunedrawlist>
          <lipstickdrawdist
            ref="lipstickdrawListRef"
            v-if="this.lotteryType == 2"
          ></lipstickdrawdist>
          <smashdrawlist
            ref="smashdrawListRef"
            v-if="this.lotteryType == 3"
          ></smashdrawlist>
          <twistdrawlist
            ref="twistdrawListRef"
            v-if="this.lotteryType == 4"
          ></twistdrawlist>
          <rotarydrawlist
            ref="rotarydrawListRef"
            v-if="this.lotteryType == 5"
          ></rotarydrawlist>
          <xboxdrawlist ref="xboxdrawListRef" v-if="this.lotteryType == 6"></xboxdrawlist>
            <shakedrawlist
            ref="shakedrawListRef"
            v-if="this.lotteryType == 7"
          ></shakedrawlist>
          <scratchdrawlist
            ref="scratchdrawListRef"
            v-if="this.lotteryType == 8"
          ></scratchdrawlist>
           <scrolldrawlist
            ref="scrolldrawListRef"
            v-if="this.lotteryType == 9"
          ></scrolldrawlist>
            <missiondrawlist
            ref="missiondrawListRef"
            v-if="this.lotteryType == 10"
          ></missiondrawlist>
           <commanddrawlist
            ref="commanddrawListRef"
            v-if="this.lotteryType == 11"
          ></commanddrawlist>
           <guessdrawlist
            ref="guessdrawListRef"
            v-if="this.lotteryType == 20"
          ></guessdrawlist>
        </el-tab-pane>
        <el-tab-pane label="中奖记录" name="c" v-if="showTab('c')">
          <fortunewinlist
            ref="fortunewinListRef"
            v-if="this.lotteryType == 1"
          ></fortunewinlist>
          <lipstickwinlist
            ref="lipstickwinListRef"
            v-if="this.lotteryType == 2"
          ></lipstickwinlist>
          <smashwinlist ref="smashwinListRef" v-if="this.lotteryType == 3"></smashwinlist>
          <twistwinlist ref="twistwinListRef" v-if="this.lotteryType == 4"></twistwinlist>
          <rotarywinlist
            ref="rotarywinListRef"
            v-if="this.lotteryType == 5"
          ></rotarywinlist>
          <xboxwinlist ref="xboxwinListRef" v-if="this.lotteryType == 6"></xboxwinlist>
            <shakewinlist
            ref="shakewinListRef"
            v-if="this.lotteryType == 7"
          ></shakewinlist>
          <scratchwinlist
            ref="scratchwinListRef"
            v-if="this.lotteryType == 8"
          ></scratchwinlist>
          <scrollwinlist
            ref="scrollwinListRef"
            v-if="this.lotteryType == 9"
          ></scrollwinlist>
 <missionwinlist
            ref="missionwinListRef"
            v-if="this.lotteryType == 10"
          ></missionwinlist>
           <commandwinlist
            ref="commandwinListRef"
            v-if="this.lotteryType == 11"
          ></commandwinlist>
           <guesswinlist
            ref="guesswinListRef"
            v-if="this.lotteryType == 20"
          ></guesswinlist>
        </el-tab-pane>
        <el-tab-pane label="全局配置" name="d" v-if="showTab('d')">
          <lipstickconfig
            ref="lipstickconfigRef"
            v-if="this.lotteryType == 2"
          ></lipstickconfig>
          <xboxglobalconfig
            ref="xboxglobalconfigRef"
            v-if="this.lotteryType == 6"
          ></xboxglobalconfig>
           <missionglobalconfig
            ref="missionglobalconfigRef"
            v-if="this.lotteryType == 10"
          ></missionglobalconfig>
           <guessglobalconfig
            ref="guessglobalconfigRef"
            v-if="this.lotteryType == 20"
          ></guessglobalconfig>
        </el-tab-pane>
        <el-tab-pane label="闯关记录" name="e" v-if="showTab('e')">
          <lipstickpassrecordlist
            ref="lipstickpassrecordlistRef"
            v-if="this.lotteryType == 2"
          ></lipstickpassrecordlist>
        </el-tab-pane>
        <el-tab-pane label="任务记录" name="f" v-if="showTab('f')">
          <missionjoinlist
            ref="missionjoinlistRef"
            v-if="this.lotteryType == 10"
          ></missionjoinlist>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import fortunelist from "../fortune/list";
import fortunedrawlist from "../fortune/drawrecordlist";
import fortunewinlist from "../fortune/winrecordlist";
import lipsticklist from "../lipstick/list";
import lipstickdrawdist from "../lipstick/drawdist";
import lipstickwinlist from "../lipstick/winlist";
import lipstickconfig from "../lipstick/config";
import lipstickpassrecordlist from "../lipstick/passrecordlist";
import smashlist from "../smash/list";
import smashdrawlist from "../smash/drawlist";
import smashwinlist from "../smash/winlist";
import twistlist from "../twist/list";
import twistdrawlist from "../twist/drawlist";
import twistwinlist from "../twist/winlist";
import rotarylist from "../rotary/list";
import rotarydrawlist from "../rotary/drawlist";
import rotarywinlist from "../rotary/winlist";
import xboxlist from "../xbox/list";
import xboxdrawlist from "../xbox/drawlist";
import xboxwinlist from "../xbox/winlist";
import xboxglobalconfig from "../xbox/globalconfig";
import shakelist from "../shake/list";
import shakedrawlist from "../shake/drawlist";
import shakewinlist from "../shake/winlist";
import scratchlist from "../scratch/list";
import scratchdrawlist from "../scratch/drawlist";
import scratchwinlist from "../scratch/winlist";
import scrolllist from "../scroll/list";
import scrolldrawlist from "../scroll/drawlist";
import scrollwinlist from "../scroll/winlist";
import missionglobalconfig from "../mission/globalconfig";
import missionlist from "../mission/list";
import missiondrawlist from "../mission/drawlist";
import missionwinlist from "../mission/winlist";
import missionjoinlist from "../mission/missionjoinlist";
import commandlist from "../command/list";
import commanddrawlist from "../command/drawlist";
import commandwinlist from "../command/winlist";
import guesslist from "../guess/list";
import guessdrawlist from "../guess/drawlist";
import guesswinlist from "../guess/winlist";
import guessglobalconfig from "../guess/globalconfig";
export default {
  components: {
    fortunelist,
    fortunedrawlist,
    fortunewinlist,
    lipsticklist,
    lipstickdrawdist,
    lipstickwinlist,
    lipstickconfig,
    lipstickpassrecordlist,
    smashlist,
    smashdrawlist,
    smashwinlist,
    twistlist,
    twistdrawlist,
    twistwinlist,
    rotarylist,
    rotarydrawlist,
    rotarywinlist,
    xboxlist,
    xboxdrawlist,
    xboxwinlist,
    xboxglobalconfig,
    shakelist,
    shakedrawlist,
    shakewinlist,
    scratchlist,
    scratchdrawlist,
    scratchwinlist,
    scrolllist,
    scrolldrawlist,
    scrollwinlist,
    missionglobalconfig,
    missionlist,
    missiondrawlist,
    missionwinlist,
    missionjoinlist,
        commandlist,
    commanddrawlist,
    commandwinlist,
      guesslist,
    guessdrawlist,
    guesswinlist,
    guessglobalconfig,
  },
  data() {
    return {
      title: "",
      activeName: "a",
      lotteryType: this.$route.query.lotteryType,
      lotteryDict: [
        {
          lotteryType: 1,
          title: "幸运抽奖",
          menus: [
            { name: "a", permission: "FortuneList" },
            { name: "b", permission: "LipsticDrawRecordList" },
            { name: "c", permission: "FortuneWinRecordList" },
          ],
        },
        {
          lotteryType: 2,
          title: "口红机",
          menus: [
            { name: "a", permission: "Lipstic_GetPageList" },
            { name: "b", permission: "LipsticDrawRecordList" },
            { name: "c", permission: "LipsticWinRecordList" },
            { name: "d", permission: "LipstickConfig" },
            { name: "e", permission: "PassRecordList" },
          ],
        },
        {
          lotteryType: 3,
          title: "砸金蛋",
          menus: [
            { name: "a", permission: "Smash_GetPageList" },
            { name: "b", permission: "Smash_GetDrawRecordPageList" },
            { name: "c", permission: "Smash_GetWinRecordPageList" },
          ],
        },
        {
          lotteryType: 4,
          title: "扭蛋机",
          menus: [
            { name: "a", permission: "Twist_GetPageList" },
            { name: "b", permission: "Twist_GetDrawRecordPageList" },
            { name: "c", permission: "Twist_GetWinRecordPageList" },
          ],
        },
        {
          lotteryType: 5,
          title: "幸运大转盘",
          menus: [
            { name: "a", permission: "Rotary_GetList" },
            { name: "b", permission: "Rotary_GetDrawRecordPageList" },
            { name: "c", permission: "Rotary_GetWinRecordPageList" },
          ],
        },
        {
          lotteryType: 6,
          title: "盲盒",
          menus: [
            { name: "a", permission: "Xbox_GetList" },
            { name: "b", permission: "Xbox_GetDrawRecordPageList" },
            { name: "c", permission: "Xbox_GetWinRecordPageList" },
            { name: "d", permission: "Xbox_Config" },
          ],
        },
         {
          lotteryType: 7,
          title: "幸运摇一摇",
          menus: [
            { name: "a", permission: "Shake_GetList" },
            { name: "b", permission: "Shake_GetDrawRecordPageList" },
            { name: "c", permission: "Shake_GetWinRecordPageList" },
          ],
        },
         {
          lotteryType: 8,
          title: "幸运刮刮乐",
          menus: [
            { name: "a", permission: "Scratch_GetList" },
            { name: "b", permission: "Scratch_GetDrawRecordPageList" },
            { name: "c", permission: "Scratch_GetWinRecordPageList" },
          ],
        },
         {
          lotteryType: 9,
          title: "幸运滚滚乐",
          menus: [
            { name: "a", permission: "Scroll_GetList" },
            { name: "b", permission: "Scroll_GetDrawRecordPageList" },
            { name: "c", permission: "Scroll_GetWinRecordPageList" },
          ],
        },
{
          lotteryType: 10,
          title: "任务抽奖",
          menus: [
            { name: "a", permission: "Mission_GetList" },
            { name: "b", permission: "Mission_GetDrawRecordPageList" },
            { name: "c", permission: "Mission_GetWinRecordPageList" },
             { name: "d", permission: "Mission_Config" },
              { name: "f", permission: "Mission_GetJoinRecordList" },
          ],
        },   
        {
          lotteryType: 11,
          title: "口令抽奖",
          menus: [
            { name: "a", permission: "Command_GetList" },
            { name: "b", permission: "Command_GetDrawRecordPageList" },
            { name: "c", permission: "Command_GetWinRecordPageList" },
          ],
        },  
         {
          lotteryType: 20,
          title: "竞猜抽奖",
          menus: [
            { name: "a", permission: "Guess_GetList" },
            { name: "b", permission: "Guess_GetDrawRecordPageList" },
            { name: "c", permission: "Guess_GetWinRecordPageList" },
            { name: "d", permission: "Guess_Config" },
          ],
        }, ],
      showTabs: [
        { menu: "a", isShow: false },
        { menu: "b", isShow: false },
        { menu: "c", isShow: false },
        { menu: "d", isShow: false },
        { menu: "e", isShow: false },
         { menu: "f", isShow: false },
      ],
    };
  },
  created() {
    this.initTabs();
  },
  mounted() {},
  methods: {
    handleClick(tab, event) {
      console.log(tab, "tab");
    },
    showTab(name) {
      return this.showTabs.find((it) => it.menu === name).isShow;
    },
    initTabs() {
      let lottery = this.lotteryDict.find((it) => it.lotteryType == this.lotteryType);
      this.title = lottery.title;
      this.showTabs.forEach((it) => {
        let menu = lottery.menus.find((l) => l.name === it.menu);
        if (menu && this.checkPermission(menu.permission)) {
          it.isShow = true;
        }
      });
       if(this.showTabs.findIndex((l) => l.isShow === true)<0){
         this.$router.push({
        path: "/a/fun/noauth/mallIndex",
        query:{mallID:this.$route.query.mallID }
      });
      }
    },
  },
};
</script>

<style scoped></style>
