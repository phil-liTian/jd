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
        <template v-if="isHideThirdStep">
          <div class="title-form">绑定安全设备</div>
          <div class="step-form">
            <el-steps :active="activeNumber" align-center process-status="finish" finish-status="success">
              <el-step title="安装应用" />
              <el-step title="绑定设备" />
              <el-step title="完成" />
            </el-steps>
          </div>
        </template>

        <div class="onestep-container" :class="{ hide: isHideOneStep }">
          <p class="steps-tip">
            [{{ validateForm.username }}]请按照以下步骤完成绑定操作
          </p>
          <p class="steps-sectip">请在手机端下载并安装Google Authenticator</p>
          <div class="app-qrcode">
            <div class="qrcode-item">
              <img src="../../assets/android.png" class="qrcode-img">
              <p class="qrcode-txt">安卓系统</p>
            </div>
            <div class="qrcode-item">
              <img src="../../assets/tencent-ios.png" class="qrcode-img">
              <p class="qrcode-txt">IOS系统</p>
            </div>
          </div>
          <p class="steps-thirdtip">
            安装完成后点击下一步进入绑定页面(如已安装，直接进入下一步)
          </p>
          <el-button type="primary" class="login-button" @click="nextHandle">下一步</el-button>
        </div>
        <div class="twostep-container" :class="{ hide: isHideSecStep }">
          <p class="steps-tip">
            [{{ validateForm.username }}]请按照以下步骤完成绑定操作
          </p>
          <p class="steps-sectip">
            打开Google Authenticator使用"扫描条形码"，获取6位验证码
            <el-popover v-model="visible" placement="bottom" width="300" trigger="manual">
              <div class="pop-container">
                <p class="pop-txt">
                  请在Google Authenticator中手动输入以下信息：
                </p>
                <div>账号名：</div>
                <div>{{ validateForm.username }}</div>
                <div>密钥：</div>
                <div>{{ validateForm.secretKey }}</div>
              </div>
              <span slot="reference" class="quesition-tip" @click="visible = !visible">无法扫描?</span>
            </el-popover>
          </p>
          <div class="secapp-qrcode">
            <img :src="validateForm.qrCodeUrl" class="qrcode-img">
          </div>
          <el-form ref="validateForm" :model="validateForm" :rules="validateRules" class="login-form" auto-complete="on"
            label-position="left">
            <el-form-item prop="password">
              <span class="svg-container">
                <svg-icon icon-class="newpassword" />
              </span>
              <el-input ref="password" v-model="validateForm.password" type="text" placeholder="请输入6位数字验证码"
                name="password" tabindex="2" auto-complete="off" @keyup.enter.native="submitHandle" />
            </el-form-item>
          </el-form>
          <div class="form-button">
            <el-button :loading="loading" type="primary" class="submit-button"
              @click.native.prevent="submitHandle">提交</el-button>
            <el-button type="info" class="gray-button" @click="backHandle">返回上一步</el-button>
          </div>
        </div>
        <div class="thirdstep-container" :class="{ hide: isHideThirdStep }">
          <div class="success-container">
            <el-button type="success" icon="el-icon-check" circle class="success-bind" />
            <div class="success-right">
              <div class="success-title">绑定成功！</div>
              <div class="success-context">恭喜，您已成功绑定安全设备~</div>
            </div>
          </div>
          <el-button type="primary" class="login-button" @click="returnLogin">返回系统页面</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { Message } from "element-ui";
import "@/assets/fonts/stylesheet.css";
import "@/styles/public.scss";
import "@/styles/binddevice.scss";
import "@/styles/media.scss";
export default {
  name: "Validate",
  data () {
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
      validateForm: {
        password: "",
        username: "",
        secretKey: "",
        qrCodeUrl: "",
        ispersistent: true,
        isCrossDomain: false,
      },
      validateRules: {
        password: [
          { required: true, trigger: "focus", validator: validatePassword },
        ],
      },
      isHideOneStep: false,
      isHideSecStep: true,
      isHideThirdStep: true,
      activeNumber: 0,
      visible: false,
      loading: false,
      callbackUrl: "",
      firstLogin: 0,
      mobile: "",
      checkPhoneForLogin: 0,
    };
  },
  watch: {
    $route: {
      handler: function (route) {
        this.callbackUrl = route.query && route.query.callbackUrl;
      },
      immediate: true,
    },
  },
  created () {
    this.getGoogleCode();
  },
  computed: {
    ...mapGetters(["gourl"]),
  },
  methods: {
    nextHandle () {
      this.activeNumber = 1;
      this.isHideOneStep = true;
      this.isHideSecStep = false;
    },
    backHandle () {
      this.activeNumber = 0;
      this.isHideOneStep = false;
      this.isHideSecStep = true;
    },
    returnLogin () {
      // if (!this.mobile || this.checkPhoneForLogin === 1) {
      // if (!this.mobile) {
      //   this.$router.push({
      //     name: "bindmobile",
      //     query: {
      //       callbackUrl: this.callbackUrl,
      //     },
      //   });
      // }else{
      if (this.checkPhoneForLogin === 1) {
        this.$router.push({
          name: "login",
          query: {
            callbackUrl: this.callbackUrl,
          },
        });
        // }
      } else {
        if (this.firstLogin === 1) {
          this.$router.push({
            name: "updateaccount",
            query: {
              callbackUrl: this.callbackUrl,
            },
          });
        } else {
          this.mallcoohref(this.callbackUrl);
        }
      }
    },
    getGoogleCode () {
      this.$store
        .dispatch("user/getGoogleCode")
        .then((result) => {
          this.loading = false;

          if (result.d.bind === 1) {
            this.validateForm.username = result.d.userName;
            this.validateForm.secretKey = result.d.secretKey;
            this.validateForm.qrCodeUrl = result.d.qrCodeUrl;
          } else {
            this.activeNumber = 3;
            this.isHideOneStep = true;
            this.isHideSecStep = true;
            this.isHideThirdStep = false;
          }
        })
        .catch((res) => {
          this.loading = false;
        });
    },
    submitHandle () {
      this.$refs.validateForm.validate((valid) => {
        if (valid) {
          const requestForm = {
            bind: 1,
            code: this.validateForm.password,
            secretKey: this.validateForm.secretKey,
          };
          this.loading = true;
          this.$store
            .dispatch("user/checkGoogleCode", requestForm)
            .then((result) => {
              this.loading = false;
              this.visible = false;
              this.activeNumber = 3;
              this.isHideSecStep = true;
              this.isHideThirdStep = false;
              this.mobile = result.d.mobile;
              this.firstLogin = result.d.firstLogin;
              this.checkPhoneForLogin = result.d.checkPhoneForLogin;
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
