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
        <div class="title-form botm">{{ this.title }}</div>
        <el-form
          ref="loginForm"
          :model="loginForm"
          :rules="loginRules"
          class="login-form"
          auto-complete="on"
          label-position="left"
        >
          <el-form-item prop="newPassword" style="margin-bottom: 25px">
            <span class="svg-container">
              <svg-icon icon-class="password" />
            </span>
            <el-input
              ref="newPassword"
              v-model="loginForm.newPassword"
              placeholder="请输入密码"
              name="newPassword"
              type="password"
              tabindex="1"
              auto-complete="on"
            />
          </el-form-item>

          <el-form-item prop="confirmPassword">
            <span class="svg-container">
              <svg-icon icon-class="password" />
            </span>
            <el-input
              ref="confirmPassword"
              v-model="loginForm.confirmPassword"
              type="password"
              placeholder="请再次输入您要修改的密码"
              name="confirmPassword"
              tabindex="2"
              auto-complete="on"
              @keyup.enter.native="handleUpdatePwd"
            />
          </el-form-item>
          <el-button v-if="this.modifyType==3" class="copy" type="text" @click="complexPsw"
            >自动生成密码并复制</el-button
          >
          <el-button
            :loading="loading"
            type="primary"
            class="login-button"
            @click.native.prevent="handleUpdatePwd"
            style="margin-bottom: 12px"
          >
            确定修改
          </el-button>

          <div
            class="wd-800"
            style="color: #707979; font-size: 13px; line-height: 20px"
          >
            密码规则<br />
            1、修改密码不能与之前五次密码重复;<br />
            2、密码长度必须不少于8位，不多于32位，且不能包含空格;<br />
            3、密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合;<br />
            4、不能使用您的用户名作为密码的全部或一部分;<br />
            5、密码中不能包含mallcoo、mall等有特殊意义的字符串;<br />
            6、密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串;
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { Message } from "element-ui";
import { encryptDes, decryptDes } from "@/utils/des";
import "@/assets/fonts/stylesheet.css";
import "@/styles/public.scss";
import "@/styles/media.scss";
const PwdRegex =
  /^(?=.*[0-9].*)(?=.*[A-Z].*)(?=.*[a-z].*)(?=.*[`~!@#$%^&*()_\-+=<>.?:"{}].*)/;
export default {
  name: "Login",
  data() {
    const validateNewPwd = (rule, value, callback) => {
      if (!value) {
        callback(new Error("新密码不能为空"));
      } else if (value.length < 8) {
        callback(new Error("新密码不能少于8位"));
      } else if (value.length > 32) {
        callback(new Error("新密码不能大于32位"));
      } else if (this.spacePassword(value)) {
        callback(new Error("密码不能包含空格"));
      } else if (this.namePassword(value)) {
        callback(new Error("不能使用您的用户名作为密码的全部或一部分"));
      } else if (!PwdRegex.test(value)) {
        callback(
          new Error(
            "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合"
          )
        );
      } else if (this.successivePassword(value)) {
        callback(
          new Error(
            "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串"
          )
        );
      } else if (this.keyPassword(value)) {
        callback(new Error("密码中不能包含mallcoo、mall等有特殊意义的字符串"));
      } else if (this.repeatPassword(value)) {
        callback(new Error("修改密码不能与之前五次密码重复"));
      } else {
        callback();
      }
    };
    const validateConfirmPwd = (rule, value, callback) => {
      if (!value) {
        callback(new Error("确认密码不能为空"));
      } else if (value !== this.loginForm.newPassword) {
        callback(new Error("两次密码必须相同"));
      } else {
        callback();
      }
    };
    return {
      loginForm: {
        newPassword: "",
        confirmPassword: "",
        ispersistent: true,
        isCrossDomain: false,
      },
      loginRules: {
        newPassword: [
          { required: true, trigger: "focus", validator: validateNewPwd },
        ],
        confirmPassword: [
          { required: true, trigger: "focus", validator: validateConfirmPwd },
        ],
      },
      loading: false,
      callbackUrl: "",
      modifyType: 0,
      title: "密码已过期，请重置密码",
      passwordKeys: ["mall"],
      name: "",
      successiveStr: [
        "qwe",
        "wer",
        "ert",
        "rty",
        "tyu",
        "yui",
        "uio",
        "iop",
        "ewq",
        "rew",
        "tre",
        "ytr",
        "uyt",
        "iuy",
        "oui",
        "poi",
        "asd",
        "sdf",
        "dfg",
        "fgh",
        "ghj",
        "hjk",
        "jkl",
        "dsa",
        "fds",
        "gfd",
        "hgf",
        "jhg",
        "kjh",
        "lkj",
        "zxc",
        "xcv",
        "cvb",
        "vbn",
        "bnm",
        "cxz",
        "vcx",
        "bvc",
        "nbv",
        "mnb",
        "qaz",
        "wsx",
        "edc",
        "rfv",
        "tgb",
        "yhn",
        "ujm",
        "zaq",
        "xsw",
        "cde",
        "vfr",
        "bgt",
        "nhy",
        "mju",
        "zse",
        "xdr",
        "cft",
        "vgy",
        "bhu",
        "nji",
        "mko",
        "esz",
        "rdx",
        "tfc",
        "ygv",
        "uhb",
        "ijn",
        "okm",
      ],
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
  created() {
    this.getTitle();
    this.getPasswordKey();
  },
  computed: {
    ...mapGetters(["gourl"]),
  },
  methods: {
    getTitle() {
      var firstLogin = this.$route.query && this.$route.query.firstLogin;
      var modify = this.$route.query && this.$route.query.modify;
      this.modifyType = modify;
      if (firstLogin == 1) {
        this.title = "首次登录需要修改密码";
      }
      if (modify == 1) {
        this.title = "密码已过期，请重置密码";
      }
      if (modify == 2) {
        this.title = "您的密码强度过低，已泄露或存在泄露风险，请尽快修改";
      }
      if (modify == 3) {
        this.title = "您的密码强度较弱，存在已经暴露的风险，请立即修改密码";
      }
      this.name = this.$route.query.name;
    },
    getPasswordKey() {
      this.$store.dispatch("user/getPasswordKey").then((result) => {
        if (result.m == 1 && result.d && result.d.length) {
          this.passwordKeys = result.d;
        }
      });
    },
    handleUpdatePwd() {
      this.$refs.loginForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.loginForm = {
            ...this.loginForm,
            ispersistent: true,
            isCrossDomain: false,
          };
          const requestForm = {
            pwd: encryptDes(this.loginForm.newPassword),
          };
          this.$store
            .dispatch("user/updatePassword", requestForm)
            .then((result) => {
              this.loading = false;
              const mobile = result.d.mobile; // 判断是否绑定手机
              const firstLogin = result.d.firstLogin; // 第一次登陆
              const checkPhoneForLogin = result.d.checkPhoneForLogin;
              const checkAuthCode = result.d.checkAuthCode;
              const googleSecretKey = result.d.googleSecretKey;
              // if (!mobile||firstLogin===1) {
              if (firstLogin === 1) {
                this.$router.push({
                  name: "bindmobile",
                  query: {
                    callbackUrl: this.callbackUrl,
                  },
                });
              } else if (checkPhoneForLogin === 0 && checkAuthCode === 1) {
                if (!googleSecretKey) {
                  this.$router.push({
                    name: "binddevice",
                    query: {
                      callbackUrl: this.callbackUrl,
                    },
                  });
                } else {
                  this.$router.push({
                    name: "login",
                    query: {
                      callbackUrl: this.callbackUrl,
                    },
                  });
                }
              } else {
                if (firstLogin === 1) {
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
    spacePassword(password) {
      if (password.indexOf(" ") >= 0) {
        return true;
      }
      return false;
    },
    successivePassword(password) {
      var lowerPassword = password.toLowerCase();
      var arr = lowerPassword.split("");
      var flag = false;

      var lowerPassword = password.toLowerCase();
      for (var i = 0; i < this.successiveStr.length; i++) {
        if (lowerPassword.indexOf(this.successiveStr[i]) >= 0) {
          return true;
        }
      }

      for (var i = 1; i < arr.length - 1; i++) {
        var firstIndex = arr[i - 1].charCodeAt();
        var secondIndex = arr[i].charCodeAt();
        var thirdIndex = arr[i + 1].charCodeAt();
        if (firstIndex == secondIndex && firstIndex == thirdIndex) {
          return true;
        }
        if (thirdIndex - secondIndex == 1 && secondIndex - firstIndex == 1) {
          return true;
        }
      }
      return flag;
    },
    keyPassword(password) {
      var flag = false;
      password = password.toLowerCase();
      this.passwordKeys.forEach((key) => {
        if (password.indexOf(key.toLowerCase()) >= 0) {
          flag = true;
          return;
        }
      });
      return flag;
    },
    namePassword(password) {
      var name = this.name && this.name.toLowerCase();
      if (name && password.toLowerCase().indexOf(name) >= 0) {
        return true;
      } else {
        return false;
      }
    },
    repeatPassword(password) {
      return false;
    },
    complexPsw() {
      var pswLength = 10;
      // 可以生成随机密码的相关数组
      var num = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];
      var english = [
        "a",
        "b",
        "c",
        "d",
        "e",
        "f",
        "g",
        "h",
        "i",
        "j",
        "k",
        "l",
        "m",
        "n",
        "o",
        "p",
        "q",
        "r",
        "s",
        "t",
        "u",
        "v",
        "w",
        "x",
        "y",
        "z",
      ];
      var ENGLISH = [
        "A",
        "B",
        "C",
        "D",
        "E",
        "F",
        "G",
        "H",
        "I",
        "J",
        "K",
        "L",
        "M",
        "N",
        "O",
        "P",
        "Q",
        "R",
        "S",
        "T",
        "U",
        "V",
        "W",
        "X",
        "Y",
        "Z",
      ];
      var special = ["-", "_", "#", "!", "@", "$", "%", "&", "*", "(", ")"];
      var config = num.concat(english).concat(ENGLISH).concat(special);
      // 随机从数组中抽出一个数值
      function getOne(arr) {
        return arr[Math.floor(Math.random() * arr.length)];
      }
      // 先放入一个必须存在的
      var arr = [];
      arr.push(getOne(num));
      arr.push(getOne(english));
      arr.push(getOne(ENGLISH));
      arr.push(getOne(special));

      for (var i = 4; i < pswLength; i++) {
        // 从数组里面抽出一个
        arr.push(config[Math.floor(Math.random() * config.length)]);
      }

      // 乱序
      var newArr = [];
      for (var j = 0; j < pswLength; j++) {
        newArr.push(arr.splice(Math.random() * arr.length, 1)[0]);
      }
      var psw = newArr.join("");
      this.loginForm.newPassword = psw;
      this.loginForm.confirmPassword = psw;
      this.copyValue(psw);
      this.$message({ message: "随机密码已生成并复制到剪切板，请及时保存", type: "success" });
    },
    copyValue(value) {
      const inputDom = document.createElement("input");
      inputDom.setAttribute("value", value);
      document.body.appendChild(inputDom);
      inputDom.select();
      document.execCommand("copy");
      document.body.removeChild(inputDom);
    },
  },
};
</script>
<style scoped>
.svg-container {
  color: #409eff;
}
.botm {
  margin-bottom: 40px !important;
}
.copy {
  width: 100%;
    text-align: end;
    padding-top: 0px;
}
</style>
