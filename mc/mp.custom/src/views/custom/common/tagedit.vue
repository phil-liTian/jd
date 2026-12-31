<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="ruleForm" :model="tagForm" label-width="100px" style="width: 40%">
          <el-form-item
            label="标签名称"
            prop="TagName"
            :rules="{ required: true, message: '请选择标签', trigger: 'change' }"
          >
            <el-select
              v-model="tagForm.TagName"
              value-key="Value"
              filterable
              remote
              style="width: 100%"
              reserve-keyword
              placeholder="请输入关键词"
              @change="changeTag"
              :remote-method="searchTags"
              :loading="loading"
            >
              <el-option v-for="item in tagList" :key="item.Value" :label="item.Key" :value="item">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item
            label="标签Icon"
            prop="Icon"
            :rules="{ required: true, message: '请上传Icon', trigger: 'change' }"
          >
            <div
              :style="{
                '--width': 120 + 'px',
                '--height': 32 + 'px'
              }"
              class="logo-uploader con"
            >
              <el-upload
                class="icon-uploader"
                action="#"
                :show-file-list="false"
                :http-request="
                  obj => {
                    return handleiconSuccess(obj);
                  }
                "
              >
                <img
                  v-if="tagForm.Icon"
                  :src="tagForm.Icon"
                  :style="{
                    '--width': 120 + 'px',
                    '--height': 32 + 'px'
                  }"
                />
                <i
                  v-else
                  :style="{ '--fontsize': 28 + 'px' }"
                  class="el-icon-plus icon-uploader-icon"
                ></i>
              </el-upload>
            </div>
            <span style="color: #F56C6C;font-size:12px;" >请上传宽度为32px，最小长度为120px的图片</span>
          </el-form-item>
          <el-form-item
            label="权重"
            prop="Rank"
            :rules="{ required: true, message: '请输入权重', trigger: 'change' }"
          >
            <el-input-number v-model="tagForm.Rank" style="width: 50%" :min="0"></el-input-number>
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import { TagSaveOrEdit, TagDetail, SearchTags } from "@/api/common";
import { uploadSuccess } from "@/utils";
export default {
  data() {
    return {
      tagForm: {
        ID: 0,
        Rank: 0,
        Icon: null,
        TagFullName: ""
      },
      loading: false,
      tagList: []
    };
  },
  mounted() {},
  async created() {
    console.log(this.$route.query.id);
    var currentID = this.$route.query.id || "0";
    if (currentID > 0) {
      TagDetail({ ID: currentID }).then(response => {
        if (response.m == 1) {
          this.tagForm = response.d;
        }
      });
    }
  },
  methods: {
    searchTags(e) {
      this.loading = true;
      SearchTags({ Key: e }).then(response => {
        this.tagList = response.d;
        this.loading = false;
      });
    },
    changeTag(e) {
      this.tagForm.TagFullName = e.Key;
      this.tagForm.TagName = e.Value;
      console.log(e);
    },
    submitForm() {
      this.$refs["ruleForm"].validate(valid => {
        if (valid) {
          TagSaveOrEdit(this.tagForm).then(response => {
            if (response.m == 1) {
              this.$message.success("保存成功");
              setTimeout(() => {
                this.$router.back(-1);
              }, 2000);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    async handleiconSuccess(obj, row) {
      try {
        let res = await uploadSuccess(obj, {
          height: 32,
          minWidth: 120
        });
        this.tagForm.Icon = res.prev;
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    }
  }
};
</script>

<style scoped lang="sass" >
.con
  width: var(--width)
  height: var(--height)
  border: 1px dashed #d9d9d9
  display: flex
  justify-content: center
  align-items: center
  &:hover
    border-color: #409eff
  .icon-uploader
    line-height: 0px
.tip
  line-height: 0px
  width: 80%
  margin-top: 5px
.delimg
  float: right
  position: absolute
  width: 10px
  height: 10px
  left: var(--width)
  top: -8px
  &:hover
    color: red

.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
img
  width: var(--width)
  height: var(--height)
</style>