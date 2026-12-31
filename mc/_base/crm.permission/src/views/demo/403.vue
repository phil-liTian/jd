<route lang="json">
{
  "name": "forbidden",
  "meta": {
    "auth": false,
    "layout": "blank"
  }
}
</route>

<template>
  <div class="auth-container">
    <div class="mg-box">
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/images/no-author.png" alt="" width="400px" />
        <p>对不起，用户已失效或该页面您无权限访问！</p>
      </div>
    </div>
  </div>
</template>

<style lang="less" scoped>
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
    padding: 30px 0;
    text-align: center;
    p {
      margin: 30px 0;
    }
  }
}
</style>
