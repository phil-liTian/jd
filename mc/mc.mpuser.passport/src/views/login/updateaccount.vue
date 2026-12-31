<template>
  <div class="login-container">
    <div class="h5-title">
      <div class="title">运营平台</div>
    </div>
    <div class="login-context">
      <div class="title-container">
        <div class="title">运营平台</div>
      </div>
      <div class="form-container updateaccount-con">
        <div class="title-form">修改账户信息</div>
        <el-form
          ref="loginForm"
          :model="loginForm"
          :rules="loginRules"
          class="login-form"
          auto-complete="on"
          label-position="left"
        >
          <div class="el-formin">
            <el-form-item label="上传头像：" class="el-item-photo">
              <span class="el-item default-photo">
                <el-avatar
                  v-if="loginForm.img"
                  shape="square"
                  :size="60"
                  fit="cover"
                  :src="loginForm.img"
                />
              </span>
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <el-button v-if="version!=3" type="text" class="updatephoto-btn">修改</el-button>
              </el-upload>
            </el-form-item>

            <el-form-item label="账号：">
              <span class="el-item">{{ loginForm.userId }}</span>
            </el-form-item>
            <el-form-item label="姓名：">
              <el-input
                ref="username"
                v-model="loginForm.username"
                type="text"
                placeholder="请输入您的姓名"
                name="password"
                tabindex="2"
                auto-complete="on"
              />
            </el-form-item>
            <el-form-item label="手机号：">
              <span class="el-item">{{ this.loginForm.mobile }}</span>
            </el-form-item>
          </div>
          <el-button
            :loading="loading"
            type="primary"
            class="login-button"
            @click.native.prevent="handleLogin"
          >确认</el-button>
        </el-form>
      </div>
    </div>
    <el-dialog title="账号保护已开启" :visible.sync="isVisibleDialog" class="updatemobile-dialog">
      <MobileVerification @confirmHandle="confirmHandle" />
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { Message } from "element-ui";
import MobileVerification from "@/components/MobileVerification";
import { formatImgUrl, uploadSuccess } from "@/utils/img";
import "@/assets/fonts/stylesheet.css";
import "@/styles/public.scss";
import "@/styles/updateaccount.scss";
import "@/styles/media.scss";
export default {
  name: "Login",
  components: { MobileVerification },
  data() {
    const validateUsername = (rule, value, callback) => {
      if (!value) {
        Message.closeAll();
        Message({
          message: "姓名不能为空",
          type: "error",
          duration: 2 * 1000,
        });
      } else {
        callback();
      }
    };

    return {
      loginForm: {
        userId: "",
        mobile: "",
        mallName: "",
        avatar: "",
        img: "",
        username: "",
        password: "",
        ispersistent: true,
        isCrossDomain: false,
      },
      loginRules: {},
      loading: false,
      isVisibleDialog: false,
      callbackUrl: "",
      version: "",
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
  computed: {
    ...mapGetters(["gourl"]),
  },
  created() {
    this.getMpUserInfo();
    this.version = window.MallcooApi.version || 1;
  },
  methods: {
    getMpUserInfo() {
      this.$store
        .dispatch("user/getMpUserInfo")
        .then((result) => {
          this.loading = false;
          this.loginForm.userId = result.d.userName;
          this.loginForm.mobile = result.d.mobile;
          this.loginForm.mallName = result.d.mallName;
          this.loginForm.username = result.d.realName;
          if (result.d.avatar) {
            const prev = formatImgUrl(result.d.avatar, 200, 200);
            this.loginForm.avatar = result.d.avatar;
            this.loginForm.img = `${prev}`;
          }
          // result.d.avatar;
        })
        .catch((res) => {
          this.loading = false;
        });
    },
    beforeAvatarUpload() {},
    async handleAvatarSuccess(obj) {
      debugger
      try {
        const res = await uploadSuccess(obj, { width: 200, height: 200 });
        const prev = formatImgUrl(res.path, 200, 200);
        this.loginForm.avatar = `${res.path}`;
        this.loginForm.img = `${prev}`;
      } catch (err) {
        debugger
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    updateMobileHandle() {
      this.isVisibleDialog = true;
    },
    confirmHandle(obj) {
      console.log(obj);
    },
    handleLogin() {
      this.$refs.loginForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.loginForm = {
            ...this.loginForm,
            ispersistent: true,
            isCrossDomain: false,
          };
          const requestForm = {
            realName: this.loginForm.username,
            avatar: this.loginForm.avatar,
          };
          this.$store
            .dispatch("user/modifyMpUserInfo", requestForm)
            .then((result) => {
              this.loading = false;
              // location.href = this.callbackUrl ? this.callbackUrl : this.gourl;
              this.mallcoohref(this.callbackUrl);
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
