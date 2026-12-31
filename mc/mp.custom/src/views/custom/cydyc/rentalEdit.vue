<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :rules="rules" :model="formData" label-width="180px">
          <el-form-item label="标题：" prop="title" style="width: 700px">
            <el-input v-model="formData.title"></el-input>
          </el-form-item>
          <el-form-item label="分类：" prop="configID" style="width: 700px">
            <el-select
              v-model="formData.configID"
              clearable
              placeholder="请选择内容分类"
              style="width: 100%"
              @change="changeConfig"
            >
              <el-option
                v-for="item in followTypeConfig"
                :key="item.id"
                :label="item.categoryName"
                :value="item.id"
              >
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="类型：" prop="type" style="width: 700px">
            <span style="color: #409eff">{{ formData.shopRentalTypeStr }}</span>
          </el-form-item>

          <el-form-item label="权重：" prop="rank" style="width: 700px">
            <el-input v-model="formData.rank" type="number" min="0"></el-input>
          </el-form-item>

          <el-form-item label="展示时间">
            <custom-date-time
              ref="custombeginEnd"
              v-model="formData"
              beginKey="startTimeStr"
              endKey="endTimeStr"
            ></custom-date-time>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段一名称："
            prop="fieldOneName"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldOneName"></el-input>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段一内容："
            prop="fieldOneContent"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldOneContent"></el-input>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段二名称："
            prop="fieldTwoName"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldTwoName"></el-input>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段二内容："
            prop="fieldTwoContent"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldTwoContent"></el-input>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段三名称："
            prop="fieldThreeName"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldThreeName"></el-input>
          </el-form-item>

          <el-form-item
            v-if="formData.shopRentalType == 1"
            label="字段三内容："
            prop="fieldThreeContent"
            style="width: 700px"
          >
            <el-input v-model="formData.fieldThreeContent"></el-input>
          </el-form-item>

          <el-form-item
            label="列表图："
            label-width="170px"
            prop="listImage"
            v-if="formData.shopRentalType == 1"
          >
            <custom-upload
              :height="348"
              :width="464"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="listImage"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为464PX*368PX的图片</span
            >
          </el-form-item>

          <el-form-item
            label="大图："
            label-width="170px"
            prop="detailImage"
            v-if="formData.shopRentalType == 2"
          >
            <custom-upload
              :height="712"
              :width="750"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="detailImage"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传图片宽度尺寸为750PX的图片</span
            >
          </el-form-item>

          <el-form-item
            label="轮播图："
            label-width="170px"
            prop="detailImage"
            style="width: 700px"
            v-if="formData.shopRentalType == 1"
          >
            <el-upload
              class="upload-demo"
              action="#"
              :on-preview="handlePreview"
              :on-remove="handleRemove"
              :on-success="receiptHandleSuccess"
              :file-list="fileList"
              list-type="picture"
              :http-request="
                obj => {
                  return handleIconSuccess(obj);
                }
              "
            >
              <el-button size="small" type="primary">点击上传</el-button>
              <div
                slot="tip"
                class="el-upload__tip"
                style="
                  color: #f56c6c;
                  background-color: #fef0f0;
                  padding: 2px 10px;
                  border-radius: 4px;
                "
              >
                建议上传图片宽度尺寸为750PX的图片
              </div>
            </el-upload>
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" size="medium" class="wd-80"  @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";
import { GetRentalConfigList, GetRentalContentDetail, SaveRentalContent } from "@/api/cydyc-api";

export default {
  components: {
    customUpload,
    customDateTime
  },
  data() {
    let that = this;
    var validateDetailImage = (rule, value, callback) => {
      if (that.formData.shopRentalType == 2 && !value) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    };
    var validateListImage = (rule, value, callback) => {
      if (that.formData.shopRentalType == 1 && !value) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    };
    return {
      fileList: [
      ],
      formData: {
        id: 0,
        title: "",
        configID: null,
        shopRentalTypeStr: "",
        shopRentalType: 0,
        rank: 0,
        startTime: "",
        startTimeStr: "",
        endTime: "",
        endTimeStr: "",
        fieldOneName: "",
        fieldOneContent: "",
        fieldTwoName: "",
        fieldTwoContent: "",
        fieldThreeName: "",
        fieldThreeContent: "",
        listImage: "",
        detailImage: "",
        detailImageList: []
      },
      imageFile: null,
      rules: {
        configID: [{ required: true, message: "请选择分类", trigger: "blur" }],
        listImage: [{ validator: validateListImage, message: "请上传列表图片", trigger: "blur" }],
        detailImage: [{ validator: validateDetailImage, message: "请上传大图", trigger: "blur" }]
        // detailImage: [{ required: true, message: "请上传大图", trigger: "blur" }]
      },
      shopRentalTypes: [
        {
          value: 1,
          label: "列表"
        },
        {
          value: 2,
          label: "大图"
        }
      ],
      followTypeConfig: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getRentalConfigList();
  },
  methods: {
    async handleIconSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, {
          width: this.width,
          height: this.height
        });
        this.imageFile = {
          uid: obj.file.uid,
          name: obj.file.name,
          url: res.prev,
          urlPath: res.path
        };
        debugger;
      } catch (err) {
        this.imageFile = null;
        this.$message({ message: err, type: "warning" });
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    handleRemove(file, fileList) {
      console.log(file, fileList);
      debugger;
      var imgList = [];
      fileList.forEach(file => {
        var imageFile = {
          name: file.name,
          url: file.urlPath
        };
        imgList.push(imageFile);
      });
      this.formData.detailImageList = imgList;
      debugger;
    },
    handlePreview(file) {
      console.log(file);
      debugger;
    },
    //上传成功赋值事件
    receiptHandleSuccess(res, file, fileList) {
      debugger;
      if (this.imageFile != null) {
        var imgList = [];
        fileList.forEach(file => {
          if (file.uid == this.imageFile.uid) {
            file.urlPath = this.imageFile.urlPath;
          }
          var imgFile = {
            name: file.name,
            url: file.urlPath
          };
          imgList.push(imgFile);
        });
        this.formData.detailImageList = imgList;
      }
    },

    changeConfig(e) {
      console.log(e);
      this.followTypeConfig.forEach(element => {
        if (element.id == e) {
          this.formData.shopRentalTypeStr = element.shopRentalTypeStr;
          this.formData.shopRentalType = element.shopRentalType;
        }
      });
    },
    getRentalConfigList() {
      var self = this;
      GetRentalConfigList({}).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.followTypeConfig = response.d.data;
          this.getRentalContentDetail();
        } else {
          this.followTypeConfig = [];
          this.getRentalContentDetail();
        }
      });
    },
    getRentalContentDetail() {
      var self = this;
      if (this.formData.id <= 0) {
        return;
      }
      GetRentalContentDetail({ contentId: this.formData.id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;
          self.followTypeConfig.forEach(element => {
            if (element.id == response.d.data.configID) {
              self.formData.shopRentalTypeStr = element.shopRentalTypeStr;
              self.formData.shopRentalType = element.shopRentalType;
            }
          });
          self.fileList = [];
          if(self.formData.detailImageList != null && self.formData.detailImageList.length > 0){
          self.formData.detailImageList.forEach(element => {
            var file = {
              name: element.name,
              urlPath: element.url,
              url: formatImgUrl(element.url, 70, 70)
            };
            self.fileList.push(file);
          });
          }
        } 
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallID = this.mallId;
          // console.log(this.formData.detailImageList)
          // if(this.formData.shopRentalType == 2 && (this.formData.detailImage == null || String.prototype.trim.call(this.formData.detailImage) === "")) {
          //     this.$message.error("请上传大图");
          //     return false;
          // }
          // debugger;
          SaveRentalContent(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>