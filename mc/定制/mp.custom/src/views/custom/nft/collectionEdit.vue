<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="headTitle" link="-1"></PageHead>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" label-width="160px" size="large">
            <el-form-item
              label="数字藏品名称"
              prop="Name"
              :rules="{
                required: true,
                message: '请输入数字藏品名称',
                maxlength: 20,
                trigger: 'blur'
              }"
            >
              <el-input
                v-model="formData.Name"
                maxlength="20"
                show-word-limit
                placeholder="请输入数字藏品名称"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="藏品AppID"
              prop="CollectionAppID"
              :rules="{
                required: true,
                message: '请输入藏品AppID',
                maxlength: 100,
                trigger: 'blur'
              }"
            >
              <el-input
                v-model="formData.CollectionAppID"
                maxlength="100"
                show-word-limit
                placeholder="请输入藏品AppID"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="藏品Secret"
              prop="CollectionSecret"
              :rules="{
                required: true,
                message: '请输入藏品Secret',
                maxlength: 100,
                trigger: 'blur'
              }"
            >
            <!-- :disabled="formData.CollectionSecret && formData.ID>0&&formData.Status!=0" -->
              <el-input
                v-model="formData.CollectionSecret"
                maxlength="100"
                show-word-limit
                placeholder="请输入藏品Secret"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="发行方"
              prop="Publisher"
              :rules="{
                required: true,
                message: '请输入发行方',
                maxlength: 20,
                trigger: 'blur'
              }"
            >
              <el-input
                v-model="formData.Publisher"
                maxlength="20"
                show-word-limit
                placeholder="请输入发行方"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="发售价格"
              prop="FormatPrice"
              :rules="{
                required: true,
                message: '请输入发售价格',
                min: 0,
                type: 'number'
              }"
            >
              <el-input-number
                v-model.number="formData.FormatPrice"
                :precision="2"
                :step="0.01"
                :min="0"
              ></el-input-number>
            </el-form-item>
            <el-form-item
              label="发售数量"
              prop="TotalCount"
              :rules="{
                required: true,
                message: '请输入发售数量',
                min: 1,
                type: 'number'
              }"
            >
              <el-input-number
                v-model.number="formData.TotalCount"
                :disabled="formData.ID>0&&formData.Status!=0"
                :step="1"
                :precision="0"
                :min="0"
              ></el-input-number>
            </el-form-item>
            <el-form-item
              label="发售时间"
              prop="SaleTime"
              :rules="{
                required: true,
                message: '请选择发售时间',
                trigger: 'blur'
              }"
            >
              <el-date-picker
                v-model="formData.SaleTime"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item
              label="藏品封面"
              prop="Photo"
              :rules="{
                required: true,
                message: '请上传藏品封面',
                trigger: 'blur'
              }"
            >
              <customUpload
                :minHeight="686"
                :minWidth="686"
                :ratio="1"
                :ShowSty="{ width: 158, height: 158 }"
                fKey="Photo"
                v-model="formData"
                :checkTip="'图片上传比例为1:1，最小尺寸为750x750'"
              ></customUpload>
            </el-form-item>
            <el-form-item
              label="藏品简介"
              prop="Intro"
              :rules="{
                required: true,
                message: '请输入藏品简介',
                trigger: 'blur'
              }"
            >
              <quill-editor :height="220" v-model="formData.Intro"></quill-editor>
            </el-form-item>
            <el-form-item label="藏品标签" prop="Tags">
              <el-tag
                :key="tag"
                v-for="tag in formData.Tags"
                closable
                :disable-transitions="false"
                @close="handleClose(tag)"
              >
                {{ tag }}
              </el-tag>
              <el-input
                class="input-new-tag"
                v-if="tagVisible"
                v-model="tagValue"
                ref="saveTagInput"
                maxlength="6"
                show-word-limit
                size="small"
                @keyup.enter.native="handleInputConfirm"
                @blur="handleInputConfirm"
              >
              </el-input>
              <el-button v-else-if="showAddTags" class="button-new-tag" size="small" @click="showInput"
                >+ 添加</el-button
              >
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="submitForm('formData', 0)">保存草稿</el-button>
              <el-button type="primary" @click="submitForm('formData', 1)">保存并上架</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { SaveDigitalCollection, DigitalCollectionDetail } from "@/api/wuyeu-api";
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      formData: {
        Photo: null,
        Tags: []
      },
      tagVisible: false,
      tagValue: "",
      headTitle: "新建数字藏品",
      showAddTags: true
    };
  },
  created() {
    if (this.$route.query.ID && this.$route.query.ID > 0) {
      this.headTitle = "编辑数字藏品";
      DigitalCollectionDetail({ ID: this.$route.query.ID }).then(res => {
        res.d.SaleTime = [res.d.StartTime, res.d.EndTime];
        this.formData = res.d;
      });
    }
  },
  mounted() {},
  methods: {
    submitForm(formName, status) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.formData.Status = status;
          this.save();
        } else {
          return false;
        }
      });
    },
    //保存
    async save() {
      console.log(this.formData);
      this.formData.Price = (this.formData.FormatPrice * 100).toFixed(0);
      this.formData.StartTime = this.formData.SaleTime[0];
      this.formData.EndTime = this.formData.SaleTime[1];
      var result = await SaveDigitalCollection(this.formData);
      if (result.m == 1) {
        this.$message.success("保存成功");
        setTimeout(() => {
          this.$router.back(-1);
        }, 1500);
      } else {
         this.$message.error(result.e);
      }
    },
    handleClose(tag) {
      this.formData.Tags.splice(this.formData.Tags.indexOf(tag), 1);
      if (this.formData.Tags.length < 5) {
        this.showAddTags = true;
      }
    },

    showInput() {
      this.tagVisible = true;
      this.$nextTick(_ => {
        this.$refs.saveTagInput.$refs.input.focus();
      });
    },

    handleInputConfirm() {
      let inputValue = this.tagValue;
      if (inputValue) {
        this.formData.Tags.push(inputValue);
      }
      this.tagVisible = false;
      this.tagValue = "";
      if (this.formData.Tags.length >= 5) {
        this.showAddTags = false;
      }
    }
  }
};
</script>
<style scoped>
.el-tag + .el-tag {
  margin-left: 10px;
}

.button-new-tag {
  margin-left: 10px;
  height: 24px;
  padding: 0 8px;
  line-height: 22px;
}
.input-new-tag {
  width: 90px;
  margin-left: 10px;
  vertical-align: bottom;
}
</style>