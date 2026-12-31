<template>
  <div class="login-container">
    <div class="h5-title">
      <div class="title">运营平台</div>
    </div>
    <div class="login-context">
      <div class="title-container">
        <div class="title">运营平台</div>
      </div>
      <div class="form-container">
        <div class="title-form">{{ getTitle }}</div>
        <el-form
          ref="loginForm"
          :model="loginForm"
          :rules="loginRules"
          class="login-form"
          auto-complete="on"
          label-position="left"
        >
          <el-form-item prop="username">
            <span class="svg-container">
              <svg-icon icon-class="newmobile" />
            </span>
            <el-input
              v-model="loginForm.username"
              placeholder="请输入您的手机号"
              type="text"
              tabindex="1"
              auto-complete="on"
              :disabled="phoneDisabled"
            />
          </el-form-item>

          <el-form-item prop="password">
            <span class="svg-container">
              <svg-icon icon-class="newvalidate" />
            </span>
            <el-input
              ref="password"
              v-model="loginForm.password"
              type="text"
              placeholder="请输入手机验证码"
              name="password"
              tabindex="2"
              @keyup.enter.native="handleLogin"
            />
            <el-button
              type="text"
              class="getvalidate-btn"
              :disabled="isDisabled"
              @click="getValidateHandle"
            >{{ getBtnText }}</el-button>
          </el-form-item>

          <el-button
            :loading="loading"
            type="primary"
            class="login-button"
            @click.native.prevent="handleLogin"
          >登录</el-button>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { Message } from "element-ui";
import "@/assets/fonts/stylesheet.css";
import "@/styles/public.scss";
import "@/styles/bindmobile.scss";
import "@/styles/media.scss";
export default {
  name: "Login",
  data() {
    const validateUsername = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "手机号不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        var reg = /^1[3456789]\d{9}$/;
        if (!reg.test(value)) {
          Message.closeAll();
          Message({
            message: "请输入有效的手机号码",
            type: "error",
            duration: 2 * 1000,
          });
        } else {
          callback();
        }
      }
    };
    const validatePassword = (rule, value, callback) => {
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
      loginForm: {
        username: "",
        password: "",
        ispersistent: true,
        isCrossDomain: false,
      },
      loginRules: {
        username: [
          { required: true, trigger: "focus", validator: validateUsername },
        ],
        password: [
          { required: true, trigger: "focus", validator: validatePassword },
        ],
      },
      loading: false,
      isDisabled: false,
      countdown: 30,
      getBtnText: "获取验证码",
      callbackUrl: "",
      phoneDisabled: false,
      getTitle: "绑定手机号",
    };
  },
  computed: {},
  watch: {
    $route: {
      handler: function (route) {
        this.callbackUrl = route.query && route.query.callbackUrl;
      },
      immediate: true,
    },
  },
  created() {
    this.getMobile();
  },
  methods: {
    getValidateHandle() {
      // TODO 表单验证
      this.$refs.loginForm.validateField("username", (phoneError) => {
        if (!phoneError) {
          this.loading = true;
          const requestForm = {
            mobile: this.loginForm.username,
          };
          this.$store
            .dispatch("user/getSmsCodeBind", requestForm)
            .then(() => {
              Message({
                message: "验证码发送成功",
                type: "success",
                duration: 2 * 1000,
              });
              this.loading = false;
              this.countdown = 30;
              this.getHandler();
            })
            .catch((res) => {
              this.loading = false;
            });
        }
      });
    },
    getHandler() {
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
        this.getHandler();
      }, 1000);
    },
    getMobile() {
      this.$store
        .dispatch("user/getMobile")
        .then((result) => {
          this.loading = false;
          if (result.d && result.d.mobile) {
            this.loginForm.username = result.d.mobile;
            this.phoneDisabled = true;
            this.getTitle = "验证手机号";
          }
        })
        .catch((res) => {
          this.loading = false;
        });
    },
    handleLogin() {
      this.$refs.loginForm.validate((valid) => {
        if (valid) {
          const checkSmsCodeForm = {
            mobile: this.loginForm.username,
            code: this.loginForm.password,
          };
          this.loading = true;
          this.$store
            .dispatch("user/checkSmsCodeBind", checkSmsCodeForm)
            .then((result) => {
              this.loading = false;
              const checkPhoneForLogin = result.d.checkPhoneForLogin;
              const checkAuthCode = result.d.checkAuthCode;
              const googleSecretKey = result.d.googleSecretKey;
              if (result.d.firstLogin === 0) {
                if (checkPhoneForLogin === 1 || checkAuthCode === 0) {
                  // location.href = this.callbackUrl;
                  this.mallcoohref(this.callbackUrl);
                } else {
                  if (googleSecretKey) {
                    this.$router.push({
                      name: "login",
                      query: {
                        callbackUrl: this.callbackUrl,
                      },
                    });
                  } else {
                    this.$router.push({
                      name: "binddevice",
                      query: {
                        callbackUrl: this.callbackUrl,
                      },
                    });
                  }
                }
              } else {
                if (checkPhoneForLogin === 1 || checkAuthCode === 0) {
                  this.$router.push({
                    name: "updateaccount",
                    query: {
                      callbackUrl: this.callbackUrl,
                    },
                  });
                } else {
                  this.$router.push({
                    name: "binddevice",
                    query: {
                      callbackUrl: this.callbackUrl,
                    },
                  });
                }
              }
            })
            .catch((res) => {
              this.loading = false;
            });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    getSmsCode() {
      this.$refs.loginForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.$store
            .dispatch("user/getSmsCodeBind", this.loginForm)
            .then(() => {
              this.loading = false;
              this.getValidateHandle();
            })
            .catch((res) => {
              this.loading = false;
            });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
  },
};
</script>
