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
            label-width="130px"
            size="large"
            :rules="formRules"
            class="mg-t-20"
          >
            <el-form-item label="账号：">
              <span class="el-item">{{ formData.name }}</span>
            </el-form-item>
            <el-form-item label="昵称：">
              <el-input
                ref="nickName"
                v-model="formData.nickName"
                class="wd-350"
                type="text"
                placeholder="请输入您的昵称"
                tabindex="2"
                auto-complete="on"
              />
            </el-form-item>
            <el-form-item v-if="version != 3" label="头像：" prop="Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <img
                  v-if="formData.avatar"
                  :src="formData.img"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon" />
                <div slot="tip" class="el-upload__tip">
                  请上传200PX*200PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG格式,RGB模式
                </div>
              </el-upload>
            </el-form-item>
            <!-- <el-form-item label="头像" class="el-item-photo">
              <span class="el-item default-photo">
                <el-avatar shape="square" :size="60" fit="cover" :src="formData.img"></el-avatar>
              </span>
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >

                <el-button type="text" class="updatephoto-btn">修改</el-button>
              </el-upload>
            </el-form-item>-->
            <el-form-item label-width="130px">
              <el-button type="primary" size="large" @click="save"
                >修改</el-button
              >
              <el-button size="large" icon="el-icon-solid" @click="clearForm"
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </el-row>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { updateUserApi } from "@/api/account/account";
import { formatImgUrl, uploadSuccess } from "@/utils/img";
export default {
  components: {},
  data() {
    return {
      formData: {}, // 表单数据
      formRules: {
        // ExpNo: [{ required: true, message: "必填", trigger: "blur" }],
      },
      version: "",
    };
  },
  created() {
    this.version = process.env.VUE_APP_VERSION || 1;
    this.getUserInfo();
  },
  beforeDestroy() {},
  computed: {
    ...mapGetters(["userInfo"]),
  },
  methods: {
    getUserInfo() {
      const { userInfo } = this;
      const prev = "";

      this.formData = {
        name: userInfo.Name,
        nickName: userInfo.NickName,
        avatar: userInfo.Avatar,
        userId: userInfo.ID,
        img: userInfo.img,
      };
    },
    save() {
      this.updateUser();
      // this.$refs.Form.validate((val) => {
      //   if (val) {
      //     this.updateUser();
      //   }
      // });
    },
    clearForm() {
      this.getUserInfo();
    },
    async updateUser() {
      try {
        const res = await updateUserApi(this.formData);
        if (res.m === 1) {
          this.$message({
            type: "success",
            message: "修改成功!",
          });
        }
      } catch (e) {}
    },
    beforeAvatarUpload() {},
    async handleAvatarSuccess(obj) {
      try {
        const res = await uploadSuccess(obj, { width: 200, height: 200 });
        const prev = formatImgUrl(res.path, 200, 200);
        this.formData.avatar = `${res.path}`;
        this.formData.img = `${prev}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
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

