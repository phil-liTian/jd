<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" :rules="rules" label-width="230px" size="large">
            <el-form-item label="分组名称" prop="name">
              <el-input
                v-model="formData.name"
                maxlength="20"
                show-word-limit
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="分组logo" prop="logo">
              <div style="position: relative; width: 120px">
                <el-upload
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :http-request="handleAvatarSuccess"
                  :before-upload="beforeAvatarUpload"
                >
                  <img v-if="formData.logo" :src="form.img" class="avatar" alt="" width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon" slot="trigger"></i>
                </el-upload>
                <i
                  class="el-icon-delete"
                  v-if="formData.logo"
                  @click="removeHandle"
                  style="position: absolute; right: 0px; top: 2px"
                ></i>
              </div>
              <div>只能上传jpg/png文件，25px*25px</div>
            </el-form-item>
            <el-form-item label="添加任务" prop="missionIdArray">
              <el-select
                v-model="formData.missionIdArray"
                placeholder="请选择任务"
                style="width: 280px"
                multiple
                filterable
                clearable
              >
                <el-option
                  v-for="item in missionList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                >
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="分组有效期" prop="showType">
              <el-radio-group v-model="formData.showType" @change="chooseShowType">
                <el-radio :label="1">短期有效</el-radio>
                <el-radio :label="2">长期有效</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="有效期时段" prop="showTimeblock" v-show="formData.showType == 1">
              <el-date-picker
                v-model="formData.showTimeblock"
                type="datetimerange"
                range-separator="至"
                style="width: 500px"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="开始时间" prop="showStartTime" v-show="formData.showType == 2">
              <el-date-picker
                v-model="formData.showStartTime"
                type="datetime"
                placeholder="选择日期"
                value-format="yyyy-MM-dd HH:mm:ss"
                style="width: 280px"
              >
              </el-date-picker>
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
import { getAllMissionList } from "@/api/mission";
import { getMissionGroupByID, saveMissionGroup, addMissionGroup } from "@/api/missionGroup";
import config from "@/utils/config";
export default {
  components: { Pagination },
  data() {
    let checkShowTimeblock = (rule, value, callback) => {
      if (this.formData.showType == 1 && !value) {
        callback(new Error("请选择有效期时段"));
      }
      callback();
    };
    let checkShowStartTime = (rule, value, callback) => {
      if (this.formData.showType == 2 && !value) {
        callback(new Error("请选择开始时间"));
      }
      callback();
    };
    return {
      defaultImgSrc: config.defaultLogoPic,
      form: {
        img: ""
      },
      formData: {
        id: null,
        mallID: this.$route.query.mallID,
        mallName: "",
        name: "",
        logo: "",
        showTimeblock: [],
        missionIdArray: [],
        showStartTime: "",
        showEndTime: "",
        showType: 1,
        rank: 0
      },
      missionList: [],
      rules: {
        name: [{ required: true, message: "请输入分组名称", trigger: "change" }],
        missionIdArray: [{ required: true, message: "请选择任务", trigger: "change" }],
        showType: [{ required: true, message: "请选择分组有效期类型", trigger: "blur" }],
        showTimeblock: [
          {
            required: true,
            message: "请选择有效期时段",
            trigger: "blur",
            validator: checkShowTimeblock
          }
        ],
        showStartTime: [
          {
            required: true,
            message: "请选择开始时间",
            trigger: "blur",
            validator: checkShowStartTime
          }
        ]
      }
    };
  },
  created() {},
  mounted() {
    this.getMissionGroupByID();
    this.getAllMissionList();
  },
  methods: {
    removeHandle() {
      this.form.img = "";
      this.formData.logo = "";
      this.defaultImgSrc = "";
    },

    async getMissionGroupByID() {
      var id = this.$route.query.id;
      if (id) {
        let res = await getMissionGroupByID({ id: id });
        if (res.m == 1) {
          let showTimeblock = [];
          let { d } = res;
          let { missionIds = [], showStartTime, showEndTime, showType } = d;
          let missionIdArray = missionIds.split(",").map(Number);

          if (showType == 1) {
            showTimeblock = [showStartTime, showEndTime];
          }

          this.formData = { ...d, missionIdArray, showTimeblock };

          let file = parseFilePath(res.d.logo);
          this.form.img = `${file.prev}`;
          this.defaultImgSrc = "";
        }
      } else {
        let file = parseFilePath(this.defaultImgSrc);
        this.form.img = `${file.prev}`;
        this.formData.logo = this.defaultImgSrc;
      }
    },

    chooseShowType(showType) {
      // 展示类型 1|短期、2|长期
      if (showType == 1) {
        this.formData.showStartTime = "";
      } else {
        this.formData.showTimeblock = [];
        this.formData.showStartTime = "";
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

      if (this.formData.showType == 1) {
        this.formData.showStartTime = this.formData.showTimeblock[0];
        this.formData.showEndTime = this.formData.showTimeblock[1];
      } else if (this.formData.showType == 2) {
        this.formData.showEndTime = "";
      }

      var id = this.$route.query.id;
      if (id > 0) {
        this.formData.id = id;
        res = await saveMissionGroup(this.formData);
      } else {
        res = await addMissionGroup(this.formData);
      }

      if (res.m == 1) {
        this.$message.success("保存成功");
        this.$router.push({
          name: "MissionGroupList",
          query: { mallID: this.$route.query.mallID }
        });
      }
    },

    async getAllMissionList() {
      let res = await getAllMissionList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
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

    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 25, height: 25 });
        let prev = formatImgUrl(res.path, 25, 25);
        this.form.img = `${prev}`;
        this.formData.logo = `${res.path}`;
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
</style>