<template>
  <div>
    <span class="title-tip">{{ topTipText }}</span>
    <el-form
      ref="confirmForm"
      :model="confirmForm"
      :rules="confirmRules"
      class="confirm-form"
      auto-complete="on"
      label-position="left"
      @submit.native.prevent
    >
      <el-form-item prop="usermobile" key="usermobile">
        <span class="svg-container">
          <svg-icon icon-class="newmobile" />
        </span>
        <el-input
          ref="usermobile"
          v-model="confirmForm.usermobile"
          placeholder="请输入您的手机号"
          name="usermobile"
          type="text"
          tabindex="1"
          auto-complete="on"
          :disabled="mobileDisabled"
        />
      </el-form-item>
      <el-form-item prop="password" key="password">
        <span class="svg-container">
          <svg-icon icon-class="newvalidate" />
        </span>
        <el-input
          ref="password"
          v-model="confirmForm.password"
          type="text"
          placeholder="请输入4位验证码"
          name="password"
          tabindex="2"
          @keyup.enter.native="confirmBtnHandle"
        />
        <el-button
          type="text"
          class="getvalidate-btn"
          @click="getMobileValiHandle"
          :disabled="isDisabled"
          >{{ getBtnText }}</el-button
        >
      </el-form-item>

      <el-button
        :loading="loading"
        type="primary"
        class="confirm-button"
        @click="confirmBtnHandle"
        >确认</el-button
      >
      <p class="bot-tip">{{ botTipText }}</p>
    </el-form>
  </div>
</template>

<script>
import { Message } from "element-ui";
export default {
  name: "MobileVerification",
  props: {
    topTipText: {
      type: String,
      default: "商场已开启登录验证，请输入4位验证码",
    },
    botTipText: {
      type: String,
      default: "如无法提供验证码，请联系系统管理员解绑手机后重新绑定",
    },
    telephoneNumber: {
      type: String,
      default: "",
    },
  },
  data() {
    const validateUsermobile = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "手机号不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        callback();
      }
    };

    const validatePassword = (rule, value, callback) => {
      if (!this.confirmForm.usermobile) {
        return;
      }
      if (!value) {
        Message.closeAll();
        Message({
          message: "验证码不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else if (value.length < 4) {
        Message.closeAll();
        Message({
          message: "验证码不能少于4位",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        callback();
      }
    };

    return {
      confirmForm: {
        usermobile: "",
        password: "",
      },
      countdown: 30,
      confirmRules: {
        usermobile: [
          { required: true, trigger: "focus", validator: validateUsermobile },
        ],
        password: [
          { required: true, trigger: "focus", validator: validatePassword },
        ],
      },
      getBtnText: "获取验证码",
      loading: false,
      isDisabled: false,
      mobileDisabled: false,
    };
  },
  created() {
    if (this.telephoneNumber) {
      this.confirmForm.usermobile = this.telephoneNumber;
      this.mobileDisabled = true;
    }
  },
  computed: {},
  methods: {
    getMobileValiHandle() {
      let requestData = { mobile: this.confirmForm.usermobile };
      this.$emit("getMobileValiHandle", requestData);
     
    },
    getRelHandler() {
      this.countdown--;
      if (this.countdown > 0) {
        this.isDisabled = true;
        this.getBtnText = this.countdown;
      } else {
        this.isDisabled = false;
        this.getBtnText = "获取验证码";
      }
      this.timer && clearTimeout(this.timer);
      this.timer = setTimeout(() => {
        this.getRelHandler();
      }, 1000);
    },
    confirmBtnHandle() {
      this.$refs.confirmForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.$emit("confirmHandle", this.confirmForm);
          setTimeout(() => {
            this.loading = false;
          }, 2 * 1000);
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
  margin-bottom: 25px;
}
.bot-tip {
  line-height: 20px;
}
.confirm-button {
  display: block;
  width: 100%;
}
</style>
