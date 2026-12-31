<template>
  <div>
    <div class="headinfo">
      <span>请打开手机端APP“身份宝”（安卓）或 “Authenticator”（iOS），</span>
      <span>输入6位动态码</span>
    </div>
    <p>
      <span class="auth-img"></span>
    </p>
    <el-form
      ref="confirmForm"
      :model="confirmForm"
      :rules="confirmRules"
      class="confirm-form"
      auto-complete="on"
      label-position="left"
      @submit.native.prevent
    >
      <el-form-item prop="password" key="password">
        <span class="svg-container">
          <svg-icon icon-class="newvalidate" />
        </span>
        <el-input
          ref="password"
          v-model="confirmForm.password"
          type="text"
          placeholder="请输入6位动态码"
          name="password"
          tabindex="2"
          @keyup.enter.native="confirmBtnHandle"
        />
      </el-form-item>

      <el-button
        :loading="loading"
        type="primary"
        class="confirm-button"
        @click="confirmBtnHandle"
      >确认</el-button>
      <p class="bot-tip">{{botTipText}}</p>
    </el-form>
  </div>
</template>

<script>
import { Message } from "element-ui";
export default {
  name: "AuthVerification",
  props: {
    topTipText: {
      type: String,
      default: "请打开手机端APP“身份宝”（安卓）或 “Authenticator”（iOS），输入6位动态码",
    },
    botTipText: {
      type: String,
      default: "如无法提供安全码，请联系系统管理员解绑设备后重新绑定",
    },
  },
  data() {
    const validatePassword = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "请输入6位数字动态码",
          type: "error",
          duration: 2 * 1000,
        });
        return;
      } 
      if (value.length != 6) {
        Message.closeAll();
        Message({
          message: "请输入6位数字动态码",
          type: "error",
          duration: 2 * 1000,
        });
        return;
      }
      var numRe = new RegExp(/^[0-9]*$/);
      if (!numRe.test(value)) {
       Message({
          message: "请输入6位数字动态码",
          type: "error",
          duration: 2 * 1000,
        });
        return;
      }
      callback();      
    };

    return {
      confirmForm: {
        password: "",
      },
      loading: false,
      confirmRules: {
        password: [
          { required: true, trigger: "focus", validator: validatePassword },
        ],
      },
    };
  },
  computed: {},
  methods: {
    confirmBtnHandle() {
      this.$refs.confirmForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.$emit("confirmHandle", this.confirmForm);
          this.loading = false;
        } else {
          return false;
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
$bg: #283443;
$light_gray: #333;
$cursor: #606266;
$dark_gray: #889aa4;

.headinfo{
  span{
    display: block;
    color: #606266;
    text-align: center;
    line-height: 20px;
  }
}
.auth-img {
  display: block;
  width: 70px;
  height: 100px;
  margin: 0 auto;
  background: url("../../assets/auth.png") no-repeat;
  background-size: contain;
}
::v-deep.el-form-item {
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-bottom: 1px solid #ccc;
  color: #454545;
  .el-form-item__content {
    display: flex;
    align-items: center;
    font-size: 11px;
    line-height: normal;
  }
  .el-input {
    display: inline-block;
    height: 47px;
    width: 85%;
    input {
      background: transparent;
      border: 0px;
      -webkit-appearance: none;
      border-radius: 0px;
      padding: 12px 5px 12px 15px;
      color: $light_gray;
      height: 47px;
      font-size: 15px;
      caret-color: $cursor;

      &:-webkit-autofill {
        box-shadow: 0 0 0px 1000px #fff inset !important;
        -webkit-text-fill-color: $cursor !important;
      }
    }
  }
}

.title-tip {
  display: block;
  text-align: center;
  color: #606266;
  // margin-bottom: 25px;
}
.bot-tip {
  line-height: 20px;
}
.confirm-button {
  display: block;
  width: 100%;
}
</style>
