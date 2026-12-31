<template>
  <div class="details-main">
    <div>
      <div
        class="details-top"
        :style="{ background: detailsObj.IsEnd ? '#C3C5C9 0%' : '' }"
      >
        <div class="details-top-img">
          <img :src="img(detailsObj.PrizeImg)" alt="" />
        </div>
        <div class="details-top-bottom" v-if="!detailsObj.IsEnd">
          <div class="left">距离截止日期剩</div>
          <div class="right">
            <div>{{ time.day }}天</div>
            <div class="time">{{ time.hour }}</div>
            <div>:</div>
            <div class="time">{{ time.minite }}</div>
            <div>:</div>
            <div class="time">{{ time.second }}</div>
          </div>
        </div>
        <div class="details-top-bottom" v-if="detailsObj.IsEnd">
          <div class="details-bottom-end">活动已结束</div>
        </div>
      </div>
      <div class="bottom" v-if="!detailsObj.IsEnd">
        <div class="line-one">
          <div class="font1">{{ detailsObj.PrizeName }}</div>
          <div class="font2">数量：1</div>
        </div>
      </div>
    </div>

    <!-- 下面助力模块 -->
    <div class="help1">
      <div class="top">
        <div class="left"><img :src="img(detailsObj.Avatar)" alt="" /></div>
        <div class="right">
          <div class="name">{{ parseStringToStar(detailsObj.NickName) }}</div>
          <div class="dec">我参与了抽奖，快来助我一臂之力吧~</div>
        </div>
      </div>
      <div class="center">
        <ul
          class="center-ul"
          v-if="detailsObj.AvatarList && detailsObj.AvatarList.length > 0"
        >
          <template>
            <li
              class="center-li"
              v-for="item in detailsObj.AvatarList"
              :key="item"
            >
              <img :src="img(item)" alt="" />
            </li>
          </template>
        </ul>
        <div
          class="center-dec"
          v-if="detailsObj.AvatarList && detailsObj.AvatarList.length > 0"
        >
          已有{{
            detailsObj.AvatarList.length
          }}名用户帮好友助力，中奖概率提升中…
        </div>
        <!-- 没有人助力的情况 -->
        <div
          class="help-text"
          v-if="detailsObj.AvatarList && detailsObj.AvatarList.length == 0"
        >
          <div class="top-img">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6fv0p695-93c1-405c-8bfd-a9aef1778a02.png"
              alt=""
            />
          </div>
          <div class="top-text">帮好友助力，提高中奖概率哦~~~</div>
        </div>
      </div>
      <div class="btn" @click="helpClick" v-if="!detailsObj.IsEnd">
        {{ detailsObj.IsAssist ? "助力成功，我也要参加" : "立即助力" }}
      </div>
      <div class="btn unactive" v-if="detailsObj.IsEnd">
        已结束，感谢你的支持哦~
      </div>
    </div>
  </div>
</template>

<script>
const wx = require("weixin-js-sdk");
import jsCookie from "js-cookie";
export default {
  data() {
    return {
      PageIndex: 0,
      detailsObj: {},
      time: {
        day: 0,
        hour: 0,
        minite: 0,
        second: 0
      },
      timeStatus: false,
      isFirst: true
    };
  },
  computed: {},
  components: {},

  created() {
      // alert(1)
  },
  mounted() {
    document.title = '助力好友'
    this.routeObj = this.$route.query
    if (this.routeObj.uid == this.getUid()) {
        this.gotoPage()
    }
    this.getList()
  },

  methods: {
    getList() {
      this.loading = this.$loading();
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        ShareUserID: this.routeObj.uid
      };

      this.$http({
        url: "/api/fun/Lottery/V1/MissionCommon/GetAssistShare",
        data
      })
        .then(res => {
          this.loading.hideLoading();
          if (res.d) {
            this.detailsObj = res.d;
            if (this.detailsObj.IsAssist && this.isFirst) {
              this.gotoPage();
            }
            this.updateEndTime(this.detailsObj);
          } else {
            this.$toast(res.e);
          }
        })
        .catch(() => {
          this.loading.hideLoading();
        });
    },
    getQueryVariable(variable) {
      var query = window.location.search.substring(1);
      var vars = query.split("&");
      for (var i = 0; i < vars.length; i++) {
        var pair = vars[i].split("=");
        if (pair[0] == variable) {
          return pair[1];
        }
      }
      return false;
    },
    gotoPage() {
      window.location.href = `${
        process.env.VUE_APP_HOST
      }a/game/taskdetails?gameName=taskdetails&mallId=${
        this.routeObj.mallId
      }&id=${this.routeObj.id}&isLogin=1&appid=${this.getQueryVariable(
        "appid"
      )}`;
    },
    //好友助力
    helpClick() {
      if (this.detailsObj.IsEnd || this.detailsObj.IsAssist) {
        window.location.href = `${
          process.env.VUE_APP_HOST
        }a/game/taskdetails?gameName=taskdetails&mallId=${
          this.routeObj.mallId
        }&id=${this.routeObj.id}&isLogin=1&appid=${this.getQueryVariable(
          "appid"
        )}`;
        return;
      }
      this.loading = this.$loading();
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        ShareUserID: this.routeObj.uid
      };
      this.isFirst = false;

      this.$http({
        url: "/api/fun/Lottery/V1/MissionCommon/CheckAssistLottery",
        data
      })
        .then(res => {
          this.loading.hideLoading();
          if (res.d) {
            this.$toast("助力成功");
            this.getList();
          } else {
            this.$toast(res.e);
          }
        })
        .catch(() => {
          this.loading.hideLoading();
        });
    },
    updateEndTime(obj) {
      var date = new Date().getTime();
      let end_time = new Date(obj.EndTime.replace(/\-/g, "/")).getTime();

      if (end_time < date) {
        this.detailsObj.IsEnd = true;
        return;
      }

      var time = date / 1000;
      end_time = end_time / 1000; //计算时间差并换算
      var lag = end_time - time;
      var second =
        Math.floor(lag % 60) < 10
          ? "0" + Math.floor(lag % 60)
          : Math.floor(lag % 60);
      var minite =
        Math.floor((lag / 60) % 60) < 10
          ? "0" + Math.floor((lag / 60) % 60)
          : Math.floor((lag / 60) % 60);
      var hour =
        Math.floor((lag / 3600) % 24) < 10
          ? "0" + Math.floor((lag / 3600) % 24)
          : Math.floor((lag / 3600) % 24);
      var day = Math.floor(lag / 3600 / 24); //页面显示
      this.time = { day, hour, minite, second }; //定时器

      this.timer = setTimeout(this.updateEndTime, 1000, obj);
    }
  }
};
</script>

<style lang="scss">
@import "@/assets/scss/task";
@import "@/assets/scss/index";
</style>
