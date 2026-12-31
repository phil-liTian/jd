<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="2" finish-status="success" simple style="margin-top: 20px;margin-bottom:100px">
        <el-step title="创建工单" icon="el-icon-edit"></el-step>
        <el-step title="销管审核" icon="el-icon-user-solid"></el-step>
        <el-step title="完成" icon="el-icon-success"></el-step>
      </el-steps>
      <div style="text-align:center;height:100px">
        <i class="el-icon-success" style="font-size:80px;color:#67C23A;text-align:center"></i>
      </div>
      <div style="text-align:center">
      <strong style="width:1000px;font-size:18px;text-align:center;">完成</strong>
      </div>>
      <div  style="text-align:center;">
        <el-button @click="$router.push({ name: 'orderList' })">返回列表</el-button>
      </div>
    </div>
  </div>
</template>

<script>
export default {};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>