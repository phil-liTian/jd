<template>
  <div></div>
  <!-- <div class="login-container">
    <div class="h5-title">
      <div class="title">运营平台</div>
    </div>
    <div class="login-context">
      <div class="title-container">
        <div class="title">运营平台</div>
      </div>
      <div class="form-container">
        <div class="title-form">用户授权登录</div>
        <el-form
          ref="loginForm"
          :model="loginForm"
          :rules="loginRules"
          class="login-form"
          auto-complete="on"
          label-position="left"
        >
          <el-form-item prop="userName">
            <span class="svg-container">
              <svg-icon icon-class="newuser" />
            </span>
            <el-input
              ref="userName"
              v-model="loginForm.userName"
              placeholder="请输入您的用户名"
              name="userName"
              type="text"
              tabindex="1"
              auto-complete="on"
            />
          </el-form-item>

          <el-form-item prop="password">
            <span class="svg-container">
              <svg-icon icon-class="newpassword" />
            </span>
            <el-input
              :key="passwordType"
              ref="password"
              v-model="loginForm.password"
              :type="passwordType"
              placeholder="请输入您的用户密码"
              name="password"
              tabindex="2"
              auto-complete="on"
              @keyup.enter.native="handleLogin"
            />
            <span class="show-pwd" @click="showPwd">
              <svg-icon
                :icon-class="passwordType === 'password' ? 'eye' : 'eye-open'"
              />
            </span>
          </el-form-item>

          <el-checkbox
            v-model="loginForm.isPersistent"
            name="isPersistent"
            class="indexday-autologin"
          >
            <span class="check-label">30天内自动登录</span>
          </el-checkbox>

          <el-button
            :loading="loading"
            type="primary"
            class="login-button"
            @click.native.prevent="handleLogin"
            >登录</el-button
          >
        </el-form>
      </div>
    </div>
    <el-dialog
      title="账号保护已开启"
      :visible.sync="isVisibleAuthDialog"
      class="authpassword-dialog"
    >
      <AuthVerification @confirmHandle="confirmAuthHandle" />
    </el-dialog>
    <el-dialog
      ref="mobileValite"
      title="账号保护已开启"
      :visible.sync="isVisibleMobileDialog"
      class="updatemobile-dialog"
    >
      <MobileVerification
        :telephone-number="mobile"
        @confirmHandle="confirmMobileHandle"
        @getMobileValiHandle="getValidateHandle"
      />
    </el-dialog>
  </div> -->
</template>

<script>
import { mapGetters } from "vuex";
import { validUsername } from "@/utils/validate";
import { encryptDes, decryptDes } from "@/utils/des";
import { Message } from "element-ui";
import AuthVerification from "@/components/AuthVerification";
import MobileVerification from "@/components/MobileVerification";
import "@/assets/fonts/stylesheet.css";
import "@/styles/public.scss";
import "@/styles/login.scss";
import "@/styles/media.scss";
import login from "@/store/user";
export default {
  name: "Login",
  components: {
    AuthVerification,
    MobileVerification,
  },
  data() {
    const validateUsername = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "用户名或密码不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        callback();
      }
    };
    const validatePassword = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "用户名或密码不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else if (value.length < 6) {
        Message.closeAll();
        Message({
          message: "密码不能少于6位",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        callback();
      }
    };
    return {
      loginForm: {
        userName: "",
        password: "",
        isPersistent: true,
        isCrossDomain: false,
      },
      loginRules: {
        userName: [
          { required: true, trigger: "focus", validator: validateUsername },
        ],
        password: [
          { required: true, trigger: "focus", validator: validatePassword },
        ],
      },
      isVisibleAuthDialog: false,
      isVisibleMobileDialog: false,
      loading: false,
      passwordType: "password",
      callbackUrl: "",
      mobile: "",
      googleSecretKey: "",
      weakPwd: false,
      noSafeIP: false,
    };
  },
  watch: {
    $route: {
      handler: function (route) {
        // callbackUrl兼容大小写
        this.callbackUrl =
          route.query && (route.query.CallbackUrl || route.query.callbackUrl);
        this.callbackUrl = this.callbackUrl ? this.callbackUrl : this.gourl;
      },
      immediate: true,
    },
  },
  computed: {
    ...mapGetters(["gourl"]),
  },
  created() {
    const state = new Date().getTime();
    const redirect_uri = encodeURIComponent(
      `${process.env.VUE_APP_ROOT}/a/pmsn/auth/index`,
    );
    const client_id = "khxtpt";
    window.location.replace(
      `https://dev-iam.shenyejituan.com:6443/idp/oauth2/authorize?client_id=${client_id}&redirect_uri=${redirect_uri}&response_type=code&state=${state}`,
    );
  },
  methods: {
    showPwd() {
      if (this.passwordType === "password") {
        this.passwordType = "";
      } else {
        this.passwordType = "password";
      }
      this.$nextTick(() => {
        this.$refs.password.focus();
      });
    },
    getValidateHandle(data) {
      // TODO 表单验证
      this.loading = true;
      this.$store
        .dispatch("user/getSmsCode", data)
        .then(() => {
          Message({
            message: "验证码发送成功",
            type: "success",
            duration: 2 * 1000,
          });
          this.$refs.mobileValite.getRelHandler();
          this.$refs.mobileValite.loading = false;
        })
        .catch((res) => {
          this.$refs.mobileValite.loading = false;
        });
    },
    confirmAuthHandle(result) {
      const requestForm = {
        bind: 0,
        code: result.password,
        secretKey: this.googleSecretKey,
      };
      // this.loading = true;
      this.$store
        .dispatch("user/checkGoogleCode", requestForm)
        .then((result) => {
          this.loading = false;
          this.checkhref(this.callbackUrl);
        })
        .catch((res) => {
          this.loading = false;
        });
    },
    confirmMobileHandle(result) {
      const checkSmsCodeForm = {
        mobile: result.usermobile,
        code: result.password,
      };
      this.$store
        .dispatch("user/checkSmsCode", checkSmsCodeForm)
        .then((result) => {
          this.$refs.mobileValite.loading = false;
          this.checkhref(this.callbackUrl);
        })
        .catch((res) => {
          this.$refs.mobileValite.loading = false;
        });
      this.$refs.mobileValite.loading = false;
      console.log(this.$refs.mobileValite.loading, "loading");
    },
    handleLogin() {
      this.$refs.loginForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          const requestForm = {
            ...this.loginForm,
            isPersistent: true,
            isCrossDomain: false,
          };
          requestForm.password = encryptDes(this.loginForm.password);
          const res = this.$store
            .dispatch("user/login", requestForm)
            .then((result) => {
              this.loading = false;
              const firstLogin = result.d.firstLogin;
              const checkPhoneForLogin = result.d.checkPhoneForLogin;
              const checkAuthCode = result.d.checkAuthCode;
              const forceModifyPwd = result.d.forceModifyPwd;
              this.mobile = result.d.mobile; // 判断是否绑定手机
              this.googleSecretKey = result.d.googleSecretKey;
              const callbackUrl = this.callbackUrl
                ? this.callbackUrl
                : this.gourl;
              debugger;
              this.weakPwd = result.d.weakPwd;
              this.noSafeIP = result.d.noSafeIP;
              if (firstLogin === 1 || forceModifyPwd === 1) {
                this.$router.push({
                  name: "updatepassword",
                  query: {
                    callbackUrl: callbackUrl,
                    firstLogin: firstLogin,
                    name: requestForm.userName,
                  },
                });
              } else if (forceModifyPwd > 0) {
                this.$router.push({
                  name: "updatepassword",
                  query: {
                    callbackUrl: callbackUrl,
                    modify: forceModifyPwd,
                    name: requestForm.userName,
                  },
                });
              } else {
                if (checkPhoneForLogin === 1) {
                  this.isVisibleMobileDialog = true;
                } else if (checkAuthCode === 1) {
                  if (this.googleSecretKey) {
                    this.isVisibleAuthDialog = true;
                  } else {
                    // 谷歌验证
                    this.$router.push({
                      name: "binddevice",
                      query: {
                        callbackUrl: callbackUrl,
                      },
                    });
                  }
                } else {
                  this.checkhref(callbackUrl);
                }
              }
            })
            .catch((error) => {
              this.loading = false;
            });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    checkhref(callbackUrl) {
      if (false) {
        var message = "";
        if (this.weakPwd) {
          message = "您的密码强度较低，存在泄露的风险，建议尽快修改密码。";
        } else if (this.noSafeIP) {
          message =
            "您的账号存在登录地址变换的情况，存在密码泄露的可能，建议尽快修改密码。";
        }
        this.$msgbox({
          title: "温馨提示",
          message: message,
          showClose: false,
          showCancelButton: true,
          distinguishCancelAndClose: true,
          confirmButtonText: "去修改",
          cancelButtonText: "暂不修改",
          beforeClose: (action, instance, done) => {
            if (action === "confirm") {
              location.href = process.env.VUE_APP_UPDATE_PASSWORD_URL_PMSN;
            }
            if (action === "cancel") {
              this.mallcoohref(callbackUrl);
            }
          },
        });
      } else {
        this.mallcoohref(callbackUrl);
      }
    },
  },
};
</script>
