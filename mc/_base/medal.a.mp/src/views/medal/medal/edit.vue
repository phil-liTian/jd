<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" :rules="rules" label-width="230px" size="large">
            <el-form-item label="勋章类型" prop="type" required>
              <el-input
                :placeholder="formData.type == 0 ? '标准勋章' : '升降级勋章'"
                disabled
              ></el-input>
            </el-form-item>
            <el-form-item label="勋章名称" prop="name">
              <el-input
                v-model="formData.name"
                placeholder="请输入勋章名称，创建后不可变更，请谨慎输入"
                :disabled="isEdit"
              ></el-input>
            </el-form-item>
            <el-form-item label="勋章图片" prop="photoType">
              <el-radio-group v-model="formData.photoType">
                <el-radio :label="0"
                  >上传单张
                  <el-tooltip
                    content="用户勋章未点亮，图片显示灰色；用户勋章点亮后，图片显示原色"
                    placement="right"
                    ><i class="el-icon-question"></i></el-tooltip
                ></el-radio>

                <el-radio :label="1"
                  >上传两张
                  <el-tooltip
                    content="用户勋章未点亮、已点亮分别显示上传不同的图片"
                    placement="right"
                    ><i class="el-icon-question"></i
                  ></el-tooltip>
                </el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item>
              <el-row v-if="formData.photoType == 0">
                <el-col :span="12">
                  <el-upload
                    key="photo"
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :http-request="handleAvatarSuccess"
                  >
                    <img
                      v-if="formData.photo"
                      key="photo"
                      :src="form.img"
                      class="avatar"
                      alt
                      width="100%"
                    />
                    <i key="photo" v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <div slot="tip" class="el-upload__tip">支持上传jpg/png/gif文件，750x750</div>
                  </el-upload>
                </el-col>
              </el-row>
              <el-row v-if="formData.photoType == 1">
                <el-col :span="5">
                  <el-upload
                    key="greyPhoto"
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :http-request="handleAvatarSuccess4greyPhoto"
                  >
                    <img
                      key="greyPhoto"
                      v-if="formData.greyPhoto"
                      :src="form.greyImg"
                      class="avatar"
                      alt
                      width="100%"
                    />
                    <i key="greyPhoto" v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <span v-if="!formData.greyPhoto" class="medal_desc_photo">未点亮勋章</span>
                    <div slot="tip" style="float: left; width: 500px" class="el-upload__tip">
                      支持上传jpg/png/gif文件，750x750
                    </div>
                  </el-upload>
                </el-col>
                <el-col :span="5" key="lightPhoto">
                  <el-upload
                    key="lightPhoto1"
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :http-request="handleAvatarSuccess4lightPhoto"
                  >
                    <img
                      v-if="formData.lightPhoto"
                      key="lightPhoto2"
                      :src="form.lightImg"
                      class="avatar"
                      alt
                      width="100%"
                    />
                    <i key="lightPhoto3" v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <span key="lightPhoto4" v-if="!formData.lightPhoto" class="medal_desc_photo"
                      >已点亮勋章</span
                    >
                  </el-upload>
                </el-col>
              </el-row>
            </el-form-item>
            <el-form-item label="展示类型" prop="showType">
              <el-radio-group v-model="formData.showType">
                <el-radio :label="1">短期展示</el-radio>
                <el-radio :label="2">长期展示</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="展示时段" prop="showTimeblock" v-if="formData.showType == 1">
              <el-date-picker
                v-model="formData.showTimeblock"
                type="datetimerange"
                range-separator="至"
                style="width: 100%"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </el-form-item>

            <el-form-item label="展示开始时间" prop="showStartTime" v-if="formData.showType == 2">
              <el-col :span="11">
                <el-date-picker
                  type="datetime"
                  placeholder="选择日期"
                  v-model="formData.showStartTime"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  style="width: 100%"
                ></el-date-picker>
              </el-col>
            </el-form-item>
            <el-form-item label="勋章有效期" prop="expireDay" :required="formData.type == 1">
              <el-input
                type="number"
                :min="0"
                v-model="formData.expireDay"
                style="width: 180px; margin-right: 8px"
              ></el-input
              >天
              <el-tooltip
                content="配置有效期后，从用户获得勋章那天开始，向后计算天数。例：配置30天，用户在11月1号获得勋章，那么在11月30号那天到期，12月1号勋章变暗。"
                placement="right"
                ><i class="el-icon-question"></i
              ></el-tooltip>
            </el-form-item>
            <el-form-item label="勋章延期规则">
              <el-radio-group v-model="formData.expireRule">
                <div v-if="formData.type == 0">
                  <div style="margin-bottom: 20px">
                    <el-radio :label="1"
                      >当再次达成“当前勋章”时，从再次获得时间向后计算有效期</el-radio
                    >
                  </div>
                  <div><el-radio :label="2">勋章过期前，再次获得勋章不做记录</el-radio></div>
                </div>
                <div v-if="formData.type == 1">
                  <div style="margin-bottom: 20px">
                    <el-radio :label="1"
                      >当再次达成“当前勋章”时，从再次获得时间向后计算有效期</el-radio
                    >
                  </div>
                  <div>
                    <el-radio :label="2"
                      >当再次达成“当前勋章”时，仅记录1次，当前勋章到期时，以勋章有效期向后延长1次</el-radio
                    >
                  </div>
                </div>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="勋章说明">
              <quill-editor
                class="editor-container"
                ref="quillEditor"
                v-model="formData.desc"
                :value="formData.desc"
                :outcontent="formData.desc"
                :options="editorOption"
              ></quill-editor>
            </el-form-item>
            <el-form-item label="勋章详情描述" prop="medalDescImg">
              <div style="position: relative; width: 120px">
                <el-upload
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :http-request="handleAvatarSuccess4Desc"
                >
                  <img v-if="formData.medalDescImg" :src="form.medalDescImg" class="avatar" alt />
                  <i v-else class="el-icon-plus avatar-uploader-icon" slot="trigger"></i>
                </el-upload>
                <i
                  class="el-icon-delete"
                  v-if="formData.medalDescImg"
                  @click="removeHandle"
                  style="position: absolute; right: 0px; bottom: 15px; font-size: 20px"
                ></i>
              </div>
              <div>只能上传jpg/png文件，宽544高度不限</div>
            </el-form-item>
            <el-form-item label="权重">
              <el-input-number v-model="formData.rank" :min="0"></el-input-number>
            </el-form-item>
            <el-form-item label="备注">
              <el-input type="textarea" v-model="formData.remark"></el-input>
            </el-form-item>
            <el-form-item label="关联任务">
              <div>
                <div class="condition" v-show="missionSelect.length > 1">
                  <div class="conditionin">
                    <span v-if="formData.conditionType == 0" @click="chageCondition(1)">或</span>
                    <span v-else @click="chageCondition(0)">且</span>
                  </div>
                </div>
                <div
                  :style="missionSelect.length > 1 ? 'margin-left:30px' : 'margin-left:0px'"
                  class="missionselect"
                  v-for="(item, index) in missionSelect"
                  :key="item.key"
                >
                  <el-select
                    v-model="item.missionID"
                    placeholder="请选择关联任务"
                    style="width: 280px"
                    :key="Math.random()"
                    clearable
                  >
                    <el-option
                      v-for="item in missionList"
                      :key="item.id + Math.random()"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                      <span style="float: left">{{ item.id }}</span>
                      <span
                        style="
                          float: right;
                          color: #409eff;
                          font-size: 13px;
                          max-width: 400px;
                          text-overflow: ellipsis;
                        "
                        >{{ item.name }}</span
                      >
                    </el-option>
                  </el-select>
                  <a v-if="index == 0" class="addmission" @click="addMissionSelect()">+添加任务</a>
                  <a v-if="index > 0" class="addmission" @click="removeMissionSelect(index)">X</a>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="所属分类">
              <el-select
                v-model="formData.classifyID"
                placeholder="请选择勋章分类"
                style="width: 280px"
                filterable
                clearable
                :key="Math.random()"
              >
                <el-option
                  v-for="item in classifyList"
                  :key="item.id + Math.random()"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                >
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="已获得勋章人数显示">
              <el-switch
                v-model="formData.showAcquireNum"
                :active-value="true"
                :inactive-value="false"
                @change="initShowAcquireNum()"
              ></el-switch>
            </el-form-item>
            <el-form-item label="初始人数" v-if="formData.showAcquireNum">
              <el-input
                type="number"
                :min="0"
                v-model="formData.initAcquireNum"
                style="width: 180px; margin-right: 8px"
              ></el-input
              >人
            </el-form-item>
            <el-form-item label="获得时间显示">
              <el-switch
                v-model="formData.showAcquireTime"
                :active-value="true"
                :inactive-value="false"
              ></el-switch>
            </el-form-item>
            <el-form-item label="是否分享">
              <el-switch
                v-model="formData.isShare"
                :active-value="true"
                :inactive-value="false"
                @change="changeShareStatus()"
              ></el-switch>
            </el-form-item>
            <el-form-item label="分享海报图片" prop="shareBanner" v-if="formData.isShare">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess4Banner"
              >
                <img
                  v-if="formData.shareBanner"
                  :src="form.shareBannerImg"
                  class=".avatar-share"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，686x382</div>
              </el-upload>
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
import Pagination from "@/components/Pagination";
import { formatImgUrl, uploadSuccess, parseFilePath } from "@/utils";
import { addMedal, getMedalByID } from "@/api/medal";
import { getNoneGradeList, getGradeMissionList } from "@/api/mission";
import { getMedalClassifyEnabledList } from "@/api/medalClassify";
import { quillEditor, Quill } from "vue-quill-editor";
import "quill/dist/quill.core.css";
import "quill/dist/quill.snow.css";
import "quill/dist/quill.bubble.css";
import "@/styles/quill_core.css";
import "@/styles/quill_snow.css";
var fontSize = ["10px", "12px", false, "16px", "18px", "20px", "24px"];
var fontSizeStyle = Quill.import("formats/size");
fontSizeStyle.whitelist = fontSize;
export default {
  components: { Pagination, quillEditor },
  data() {
    let checkShareBanner = (rule, value, callback) => {
      if (this.formData.isShare && !value) {
        callback(new Error("请上传分享海报图片"));
      }
      callback();
    };
    let checkExpireDay = (rule, value, callback) => {
      if (this.formData.type == 1) {
        if (!value) {
          callback(new Error("请输入勋章有效期"));
        }
      }
      callback();
    };
    return {
      editorOption: {
        theme: "snow",
        modules: {
          toolbar: {
            container: [
              ["bold", "italic", "underline", "strike"],
              ["blockquote", "code-block"],
              [{ header: 1 }, { header: 2 }],
              [{ list: "ordered" }, { list: "bullet" }],
              [{ script: "sub" }, { script: "super" }],
              [{ indent: "-1" }, { indent: "+1" }],
              [{ direction: "rtl" }],
              [{ size: fontSize }],
              [{ header: [1, 2, 3, 4, 5, 6, false] }],
              [{ color: [] }, { background: [] }],
              [{ font: [] }],
              [{ align: [] }],
              ["clean"],
              ["link"]
            ]
          }
        },
        placeholder: "请输入内容"
      },
      height: 250,
      form: {
        img: "",
        lightImg: "",
        greyImg: "",
        shareBannerImg: "",
        medalDescImg: ""
      },
      searchData: {
        PrizeType: 1
      },

      formData: {
        rank: 0,
        mallID: this.$route.query.mallID,
        mallName: "",
        photo: "",
        lightPhoto: "",
        greyPhoto: "",
        photoType: 0,
        expireRule: 1,
        showTimeblock: [],
        missionIDs: [],
        conditionType: 1,
        shareBanner: "",
        medalDescImg: "",
        initAcquireNum: 0,
        type: this.$route.query.medalType,
        status: 1
      }, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true
      },
      missionList: [],
      classifyList: [],
      missionSelect: [{ key: 0 }],
      isEdit: false,
      rules: {
        name: [{ required: true, message: "必填", trigger: "change" }],
        photoType: [{ required: true, message: "必填", trigger: "blur" }],
        showType: [{ required: true, message: "必填", trigger: "blur" }],
        showStartTime: [{ required: true, message: "必填", trigger: "blur" }],
        showTimeblock: [{ required: true, message: "必填", trigger: "blur" }],
        shareBanner: [
          {
            required: true,
            message: "请上传分享海报图片",
            trigger: "blur",
            validator: checkShareBanner
          }
        ],
        expireDay: [{ message: "请输入勋章有效期", trigger: "blur", validator: checkExpireDay }]
      }
    };
  },
  created() {
    var id = this.$route.query.id;
    var type = this.$route.query.medalType;
    if (id > 0) {
      if (this.$route.query.copyFlag) {
        this.isEdit = false;
      } else {
        this.isEdit = true;
      }
      this.getMedalByID(id);
    } else {
      if (type == 1) {
        this.getGradeMissionList();
      } else {
        this.getList();
      }
    }
    this.getMedalClassifyEnabledList();
  },
  mounted() {
    this.editor.container.style.height = `${this.height}px`;
  },
  computed: {
    editor() {
      return this.$refs.quillEditor.quill;
    }
  },
  methods: {
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save();
        } else {
          return false;
        }
      });
    },
    addMissionSelect() {
      this.missionSelect.push({ key: this.missionSelect.length });
    },

    removeMissionSelect(index) {
      this.missionSelect.splice(index, 1);
    },
    chageCondition(type) {
      this.formData.conditionType = type;
    },
    async save() {
      var missionIds = [];
      var operation = this.formData.conditionType == 1 ? "&&" : "||";
      for (let index = 0; index < this.missionSelect.length; index++) {
        if (!this.missionSelect[index].missionID && this.missionSelect.length > 1) {
          this.$message.error("请完善关联任务");
          return false;
        } else {
          if (missionIds.indexOf(this.missionSelect[index].missionID) > -1) {
            this.$message.error("关联任务重复");
            return false;
          }
          missionIds.push(this.missionSelect[index].missionID);
        }
      }
      this.formData.missionID = null;
      this.formData.missionIDs = missionIds.length > 0 ? missionIds : null;
      this.formData.missionOperation =
        missionIds.length > 1 ? missionIds.map(n => "{" + n + "}").join(operation) : null;
      var id = this.$route.query.id;
      let res;
      this.formData.mallName = this.$store.getters.mallInfo.name;

      if (this.formData.showType == 1) {
        this.formData.showStartTime = this.formData.showTimeblock[0];
        this.formData.showEndTime = this.formData.showTimeblock[1];
      } else if (this.formData.showType == 2) {
        this.formData.showEndTime = "";
      }
      if (this.formData.photoType == 1) {
        if (
          this.formData.lightPhoto == "" ||
          this.formData.lightPhoto == null ||
          this.formData.greyPhoto == "" ||
          this.formData.greyPhoto == null
        ) {
          this.$message.error("请上传勋章图片");
          return false;
        }
        this.formData.photo = this.formData.lightPhoto;
      } else {
        if (this.formData.photo == "" || this.formData.photo == null) {
          this.$message.error("请上传勋章图片");
          return false;
        }
        this.formData.greyPhoto = "";
      }
      if (id > 0) {
        this.formData.id = id;
      }

      if (this.$route.query.copyFlag) {
        this.formData.id = 0;
        this.formData.status = 0;
      }

      res = await addMedal(this.formData);

      if (res.m == 1) {
        this.$message.success("保存成功");
        let link = this.formData.type + 1 + "";
        this.$router.push({
          name: "MedalList",
          query: { mallID: this.$route.query.mallID, a: link }
        });
      }
    },

    async getList() {
      let res = await getNoneGradeList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
      }
    },
    async getGradeMissionList() {
      let res = await getGradeMissionList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
      }
    },
    async getMedalClassifyEnabledList() {
      let res = await getMedalClassifyEnabledList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.classifyList = res.d;
      }
    },
    async getMedalByID(id) {
      let res = await getMedalByID({ id: id });
      if (res.m == 1) {
        let data = { ...res.d, showTimeblock: "" };
        this.formData = data;

        if (this.formData.type == 1) {
          this.getGradeMissionList();
        } else {
          this.getList();
        }

        if (data.showType == 1) {
          this.formData.showTimeblock = [data.showStartTime, data.showEndTime];
        }
        if (data.photoType == 1) {
          this.formData.lightPhoto = data.photo;
          this.formData.photo = "";
          let file1 = parseFilePath(res.d.greyPhoto);
          this.form.greyImg = `${file1.prev}`;
          let file2 = parseFilePath(res.d.photo);
          this.form.lightImg = `${file2.prev}`;
        } else {
          this.formData.lightPhoto = "";
          this.formData.greyPhoto = "";
          let file = parseFilePath(res.d.photo);
          this.form.img = `${file.prev}`;
        }
        if (data.missionIDs != null && data.missionIDs.length > 0) {
          this.missionSelect = data.missionIDs.map((item, index) => {
            return { key: index, missionID: item };
          });
        }
        let file2 = parseFilePath(res.d.shareBanner);
        this.form.shareBannerImg = `${file2.prev}`;

        let file3 = parseFilePath(res.d.medalDescImg);
        this.form.medalDescImg = `${file3.prev}`;
      }
    },

    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.form.img = `${prev}`;
        this.formData.photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccess4greyPhoto(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.form.greyImg = `${prev}`;
        this.formData.greyPhoto = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccess4lightPhoto(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.form.lightImg = `${prev}`;
        this.formData.lightPhoto = `${res.path}`;
        this.$forceUpdate();
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccess4Banner(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 686, height: 382 });
        let prev = formatImgUrl(res.path, 686, 382);
        this.form.shareBannerImg = `${prev}`;
        this.formData.shareBanner = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccess4Desc(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 544 });
        let prev = formatImgUrl(res.path, 200);
        this.form.medalDescImg = `${prev}`;
        this.formData.medalDescImg = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    changeShareStatus(isShare) {
      if (!isShare) {
        this.form.shareBannerImg = "";
        this.formData.shareBanner = "";
      }
    },
    deleteHandle() {
      this.$confirm("此操作将永久删除该文件, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.$message({
            type: "success",
            message: "删除成功!"
          });
        })
        .catch(() => {});
    },
    initShowAcquireNum() {
      this.formData.initAcquireNum = 0;
    },
    removeHandle() {
      this.form.medalDescImg = "";
      this.formData.medalDescImg = "";
    }
  }
};
</script>
<style lang="scss">
.medal_desc_photo {
  position: absolute;
  left: 30px;
  top: 70px;
  color: #ccc;
}
.el-upload__tip {
  line-height: 20px;
  margin-top: 0px;
}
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
.avatar-share {
  width: 686px;
  height: 382px;
  display: block;
}
.condition {
  width: 30px;
  height: 100%;
  position: absolute;
  padding: 20px 0;
  box-sizing: border-box;
  top: 0;
  left: 5px;
}
.conditionin {
  width: 100%;
  height: 100%;
  border-top: 1px solid #ccc;
  border-left: 1px solid #ccc;
  border-bottom: 1px solid #ccc;
}
.conditionin span {
  width: 30px;
  height: 30px;
  display: inline-block;
  text-align: center;
  line-height: 30px;
  background: #efefef;
  border: 1px solid #ccc;
  position: absolute;
  top: 50%;
  left: -15px;
  margin-top: -15px;
  cursor: pointer;
}
.addmission {
  margin-left: 20px;
  color: #169bd5;
  font-size: 13px;
}
.missionselect {
  margin-bottom: 15px;
  margin-left: 30px;
}
.missionselect:last-child {
  margin-bottom: 0px;
}
.editor-container {
  line-height: normal;
  .ql-editor {
    min-height: 200px;
  }
}
</style>