<template>
  <div class="auth-container">
    <div class="mg-box">
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-author.png" alt width="400px" />
        <p>您的维保系统服务已到期，请联系运营经理续保</p>
        <el-button type="primary" size="medium" plain @click="showDilag"
          >申请紧急延保(可延期48小时)</el-button
        >
        <el-button type="primary" size="medium" plain @click="link">返回首页</el-button>
      </div>
    </div>

    <el-dialog title="确认" :visible="dialogVisible" width="30%">
      <span style="text-align: center">确认申请紧急延期吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="delay">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { emergencyDelay } from "@/api/maint";
import config from "@/utils/config";
export default {
  data() {
    return {
      dialogVisible: false,
      env: ""
    };
  },
  created() {
    var host = document.domain;
    if (host.indexOf("mp-t") >= 0) {
      this.env = "mp-t";
    } else if (host.indexOf("mp-p") >= 0) {
      this.env = "mp-p";
    } else {
      this.env = "mp";
    }
  },
  methods: {
    link() {
      console.log(this.env);
      location.href = config.mpBase;
    },
    showDilag() {
      this.dialogVisible = true;
    },
    delay() {
      var id = this.$route.query.id;
      if (id) {
        emergencyDelay({ maintIdList: [id], delayDays: 2, remark: "紧急延期" }).then(res => {
          if (res.m != 1 || res.d.bizCode != 1) {
            if (res.d.bizCode == 3) {
              this.$message.error("该维保订单已紧急延期，请勿重复提交数据");
            } else if (res.d.bizCode == 501) {
              this.$message.error("当前维保不在紧急延期时间内，请联系您的运营经理");
            } else {
              console.log(res);
              this.$message.error("紧急延期失败，请联系您的运营经理");
            }
          } else {
            this.link();
          }
        });
      } else {
        this.$message.error("紧急延期失败，参数有误");
      }
      this.dialogVisible = false;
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
    padding: 30px 0;
    text-align: center;
    p {
      margin: 30px 0;
    }
  }
}
</style>
