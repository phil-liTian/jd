<template>
  <div class="auth-container">
    <!-- 容器 -->
    <div v-loading="loading" style="text-align: center;" element-loading-text="来客地图授权中">
      <img v-if="!loading" src="https://i1.mallcoo.cn/sp_mall/6em1j7ac-bdde-48e6-adff-0d11404b0723.png" alt="" width="272px" />
      <p style="color:red;" v-if="!loading">{{errTips}}</p>
    </div>
  </div>
</template>

<script>
import { laikeMapAuth } from "@/api/common";
export default {
  data() {
    return {
      loading: true,
      errTips:''
    }
  },
  created(opts) {
    // 获取参数
    var maintCode = this.$route.query.code||'';
    laikeMapAuth({maintCode:maintCode}).then(response => {
      if (response.m == 1 && response.d && response.d.bizCode==1) {
        // 自动跳转外部页面
        window.location.href = response.d.data
      }
      else if(response.d.bizCode==21004) {
        // 未开通
        location.href = process.env.VUE_APP_MPHost+"a/commpage/abnormal?msg="+response.d.msg
      }
      else {
        this.loading = false
        this.errTips = response.d.msg
      }
    });
  },
  methods: {
  }
}
</script>

<style lang="scss" scoped>
.auth-container {
  background: #fff;
  font-size: 16px;
  padding: 160px;
}
</style>
