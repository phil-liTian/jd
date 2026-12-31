<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" :rules="rules" label-width="230px" size="large">
            <el-form-item label="分类名称" prop="name">
              <el-input
                v-model="formData.name"
                placeholder="请输入分类名称"
                maxlength="20"
                show-word-limit
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="分类logo" prop="logo">
              <div style="position: relative; width: 120px">
                <el-upload
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :http-request="handleAvatarSuccess1"
                  :before-upload="beforeAvatarUpload"
                >
                  <img v-if="formData.logo" :src="form.img" class="avatar" alt="" width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon" slot="trigger"></i>
                </el-upload>
                <i
                  class="el-icon-delete"
                  v-if="formData.logo"
                  @click="removeLogoHandle"
                  style="position: absolute; right: 0px; top: 2px"
                ></i>
              </div>
              <div>只能上传jpg/png文件，25px*25px</div>
            </el-form-item>
            <el-form-item label="名称背景图" prop="background">
              <div style="position: relative; width: 386px">
                <el-upload
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :http-request="handleAvatarSuccess2"
                  :before-upload="beforeAvatarUpload"
                >
                  <img
                    v-if="formData.background"
                    :src="form.backgroundImg"
                    class="avatar1"
                    alt=""
                    width="100%"
                  />
                  <i v-else class="el-icon-plus avatar-uploader-icon" slot="trigger"></i>
                </el-upload>
                <i
                  class="el-icon-delete"
                  v-if="formData.background"
                  @click="removeBackgroundHandle"
                  style="position: absolute; right: 0px; top: 2px"
                ></i>
              </div>
              <div>只能上传jpg/png文件，386px*61px</div>
            </el-form-item>
            <el-form-item label="分类背景" prop="backgroundColor">
              <el-color-picker v-model="formData.backgroundColor"></el-color-picker>
            </el-form-item>
            <el-form-item label="描述" prop="desc">
              <el-input
                type="textarea"
                :autosize="{ minRows: 3 }"
                placeholder="请输入描述"
                v-model="formData.desc"
                class="wd-500"
              >
              </el-input>
            </el-form-item>
            <el-form-item label="权重">
              <el-input-number v-model="formData.rank" :min="0"></el-input-number>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="submitForm('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { formatImgUrl, uploadSuccess, parseFilePath } from "@/utils";
import { getMedalClassifyByID, saveMedalClassify, addMedalClassify } from "@/api/medalClassify";
import config from "@/utils/config";
export default {
  components: { Pagination },
  data() {
    return {
      defaultLogoSrc: config.defaultLogoPic,
      defaultBackgroundSrc: config.defaultBackgroundPic,
      form: {
        img: "",
        backgroundImg: ""
      },
      formData: {
        id: null,
        mallID: this.$route.query.mallID,
        mallName: "",
        name: "",
        logo: "",
        background: "",
        backgroundColor: "#FFFAEB",
        desc: "",
        rank: 0
      },
      rules: {
        name: [{ required: true, message: "请输入分类名称", trigger: "change" }]
      }
    };
  },
  created() {},
  mounted() {
    this.getMedalClassifyByID();
  },
  methods: {
    removeLogoHandle() {
      this.form.img = "";
      this.formData.logo = "";
      this.defaultLogoSrc = "";
    },

    removeBackgroundHandle() {
      this.form.backgroundImg = "";
      this.formData.background = "";
      this.defaultBackgroundSrc = "";
    },

    async getMedalClassifyByID() {
      var id = this.$route.query.id;
      if (id) {
        let res = await getMedalClassifyByID({ id: id });
        if (res.m == 1) {
          let { d } = res;
          this.formData = { ...d };

          let file = parseFilePath(res.d.logo);
          this.form.img = `${file.prev}`;
          this.defaultImgSrc = "";

          let file2 = parseFilePath(res.d.background);
          this.form.backgroundImg = `${file2.prev}`;
          this.defaultBackgroundSrc = "";
        }
      } else {
        let file = parseFilePath(this.defaultLogoSrc);
        this.form.img = `${file.prev}`;
        this.formData.logo = this.defaultLogoSrc;

        let file2 = parseFilePath(this.defaultBackgroundSrc);
        this.form.backgroundImg = `${file2.prev}`;
        this.formData.background = this.defaultBackgroundSrc;
      }
    },

    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save();
        } else {
          return false;
        }
      });
    },

    async save() {
      let res;
      this.formData.mallName = this.$store.getters.mallInfo.name;

      var id = this.$route.query.id;
      if (id > 0) {
        this.formData.id = id;
        res = await saveMedalClassify(this.formData);
      } else {
        res = await addMedalClassify(this.formData);
      }

      if (res.m == 1) {
        this.$message.success("保存成功");
        this.$router.push({
          name: "MedalClassifyList",
          query: { mallID: this.$route.query.mallID }
        });
      }
    },

    beforeAvatarUpload(file) {
      const isPNG = file.type === "image/png";
      const isJPG = file.type === "image/jpg";
      const isJPEG = file.type === "image/jpeg";
      let isPic = true;

      if (!isPNG && !isJPG && !isJPEG) {
        isPic = false;
        this.$message.error("只能上传jpg/png文件!");
      }

      return isPic;
    },

    async handleAvatarSuccess1(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 25, height: 25 });
        let prev = formatImgUrl(res.path, 25, 25);
        this.form.img = `${prev}`;
        this.formData.logo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccess2(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 386, height: 61 });
        let prev = formatImgUrl(res.path, 386, 61);
        this.form.backgroundImg = `${prev}`;
        this.formData.background = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    }
  }
};
</script>
<style lang="scss">
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  .el-icon-delete {
    position: absolute;
    right: 0px;
    top: 0px;
    z-index: 5;
    display: none;
  }
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
  .el-icon-delete {
    display: block;
  }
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

.avatar1 {
  width: 386px;
  height: 61px;
  display: block;
}
</style>