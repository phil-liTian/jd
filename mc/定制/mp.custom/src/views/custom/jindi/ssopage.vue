<template>
  <div class="auth-container">
    <div class="mg-box">
      <div class="auth" v-if="code != '' && !isErr">
        <p v-loading="loading"></p>
      </div>
      <div class="auth" v-if="code == '' || isErr">
        <img src="@/assets/no-author.png" alt width="300px" />
        <h4 style="padding-top: 20px; color: red">{{ msg }}</h4>
      </div>
    </div>
  </div>
</template>

<script>
import { SSOTicket } from "@/api/custom";
export default {
  data() {
    return {
      loading: true,
      code: "1",
      isErr: false,
      redirecturl: "",
      msg: "抱歉，传入的参数有误！"
    };
  },
  created() {
    this.code = this.$route.query.code || "";
    this.redirecturl = this.$route.query.redirectUrl || "";
    if (this.code != "") {
      this.getTicket();
    }
  },
  methods: {
    getTicket() {
      SSOTicket({ Code: this.code }).then(res => {
        console.log(res);
        if (res.m == 1) {
          console.log(this.redirecturl)
          location.href = this.redirecturl + "&ticket=" + encodeURIComponent(this.code + "__" + res.d);
        } else {
          this.isErr = true;
          this.msg = res.e;
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.mg-box {
  background-color: #fff;
  margin: 10px;
  padding-bottom: 10px;
  min-height: 100vh;
}
.auth-container {
  min-height: calc(100vh);
  font-size: 16px;
  .auth {
    padding: 160px 0;
    text-align: center;
    p {
      margin: 30px 0;
    }
  }
}
</style>
