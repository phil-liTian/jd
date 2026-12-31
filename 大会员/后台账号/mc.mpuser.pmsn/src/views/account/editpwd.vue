<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-row>
          <el-form
            ref="Form"
            size="large"
            :model="loginForm"
            :rules="loginRules"
            class="login-form mg-t-50"
            auto-complete="on"
            label-width="250px"
          >
            <el-form-item prop="oldPassword" label="旧密码：">
              <el-input
                ref="oldPassword"
                v-model="loginForm.oldPassword"
                class="wd-350"
                placeholder="请输入旧密码"
                name="oldPassword"
                type="password"
                tabindex="1"
                auto-complete="on"
              />
            </el-form-item>
            <el-form-item prop="newPassword" label="新密码：">
              <el-input
                ref="newPassword"
                v-model="loginForm.newPassword"
                class="wd-350"
                placeholder="请输入新密码"
                name="newPassword"
                type="password"
                tabindex="2"
                auto-complete="on"
              />
            </el-form-item>

            <el-form-item prop="confirmPassword" label="确认密码：">
              <!-- <span class="svg-container">
                <svg-icon icon-class="password" />
              </span> -->
              <el-input
                ref="confirmPassword"
                v-model="loginForm.confirmPassword"
                class="wd-350"
                type="password"
                placeholder="请再次输入您要修改的密码"
                name="confirmPassword"
                tabindex="3"
                auto-complete="on"
              />
            </el-form-item>

            <el-form-item label-width="250px" class="mg-t-30">
              <el-button type="primary" size="medium" @click="save"
                >修改</el-button
              >
              <el-button
                size="medium"
                type="info"
                icon="el-icon-solid"
                @click="clearForm"
                >重置</el-button
              >
            </el-form-item>
            <el-form-item>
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
            </el-form-item>
          </el-form>
        </el-row>
      </div>
    </div>
  </div>
</template>
<script>
import { updatePwdApi, getPasswordKey } from "@/api/account/account";
import { encryptDes, decryptDes } from "@/utils/des";
import { Message } from "element-ui";
const PwdRegex =
  /^(?=.*[0-9].*)(?=.*[A-Z].*)(?=.*[a-z].*)(?=.*[`~!@#$%^&*()_\-+=<>.?:"{}].*)/;
export default {
  components: {},
  data() {
    const validateNewPwd = (rule, value, callback) => {
      if (!value) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能为空",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("新密码不能为空"));
      } else if (value.length < 8) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能少于8位",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("新密码不能少于8位"));
      } else if (value.length > 32) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能大于32位",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("密码不能大于32位"));
      } else if (this.spacePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能包含空格",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("密码不能包含空格"));
      } else if (this.namePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "不能使用您的用户名作为密码的全部或一部分",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("不能使用您的用户名作为密码的全部或一部分"));
      } else if (!PwdRegex.test(value)) {
        // Message.closeAll();
        // Message({
        //   message:
        //     "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(
          new Error(
            "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合"
          )
        );
      } else if (this.successivePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "密码中不能包含123、qwe等带有明显规律的字符串",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(
          new Error(
            "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串"
          )
        );
      } else if (this.keyPassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("密码中不能包含mallcoo、mall等有特殊意义的字符串"));
      } else if (this.repeatPassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "修改密码不能与之前五次密码重复",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("修改密码不能与之前五次密码重复"));
      } else {
        callback();
      }
    };
    const validateConfirmPwd = (rule, value, callback) => {
      if (!value) {
        // Message.closeAll();
        // Message({
        //   message: "确认密码不能为空",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("确认密码不能为空"));
      } else if (value !== this.loginForm.newPassword) {
        // Message.closeAll();
        // Message({
        //   message: "两次密码必须相同",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("两次密码必须相同"));
      } else {
        callback();
      }
    };
    return {
      loginForm: {}, // 表单数据
      loginRules: {
        oldPassword: [
          { required: true, message: "请输入旧密码", trigger: "focus" },
        ],
        newPassword: [
          { required: true, trigger: "focus", validator: validateNewPwd },
        ],
        confirmPassword: [
          { required: true, trigger: "focus", validator: validateConfirmPwd },
        ],
      },
      passwordKeys: ["mall"],
      showRule: false,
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
  created() {
    this.getPasswordKey();
  },
  beforeDestroy() {},
  mounted() {},
  methods: {
    async save() {
      this.$refs.Form.validate(async (val) => {
        if (val) {
          try {
            const requestForm = {
              oldPwd: encryptDes(this.loginForm.oldPassword),
              newPwd: encryptDes(this.loginForm.newPassword),
            };
            const res = await updatePwdApi(requestForm);
            if (res.m === 1) {
              this.$message({
                type: "success",
                message: "修改成功!",
              });
              this.$router.push({
                name: "accountInfo",
              });
            }
          } catch (e) {}
        }
      });
    },
    async clearForm() {
      this.loginForm = {};
    },
    async getPasswordKey() {
      await getPasswordKey().then((res) => {
        if (res.m == 1 && res.d && res.d.length) {
          this.passwordKeys = res.d;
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
          flag = true;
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
      var name = this.$store.getters.name.toLowerCase();
      if (name && password.toLowerCase().indexOf(name) >= 0) {
        return true;
      } else {
        return false;
      }
    },
    repeatPassword(password) {
      return false;
    },
  },
};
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

