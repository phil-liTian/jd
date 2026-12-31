<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formData" :model="formData" label-width="160px" size="large">
            <el-form-item
              label="分享链接"
              prop="ShareUrl"
              :rules="[
                {
                  validator: validateUrl,
                  trigger: 'blur'
                }
              ]"
            >
              <el-input v-model="formData.ShareUrl" placeholder="请输入分享链接"></el-input>
            </el-form-item>
            <el-form-item label="Banner配置">
              <el-button type="primary" size="mini" @click="addBanner(-1)" icon="el-icon-plus"
                >新增</el-button
              >
            </el-form-item>
            <el-form-item>
              <el-table :data="bannerList" style="width: 100%" max-height="420">
                <el-table-column fixed prop="Photo" label="图片" width="160">
                  <template slot-scope="scope">
                    <el-image
                      style="width: 120px; height: 60px"
                      :src="formatImgUrl(scope.row.Photo, 120, 60)"
                    ></el-image>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="Title"
                  label="标题"
                  width="180"
                  :show-overflow-tooltip="true"
                >
                </el-table-column>
                <el-table-column
                  prop="Url"
                  label="跳转链接"
                  width="180"
                  :show-overflow-tooltip="true"
                >
                </el-table-column>
                <el-table-column prop="Sort" label="权重"> </el-table-column>
                <el-table-column fixed="right" label="操作">
                  <template slot-scope="scope">
                    <el-button
                      @click.native.prevent="addBanner(scope.$index)"
                      type="text"
                      size="small"
                    >
                      编辑
                    </el-button>
                    <el-button
                      @click.native.prevent="deleteBanner(scope.$index)"
                      type="text"
                      size="small"
                    >
                      删除
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item
              label="购买须知"
              prop="Agreement"
              :rules="{
                required: true,
                message: '请输入购买须知',
                trigger: 'blur'
              }"
            >
              <quill-editor :height="220" v-model="formData.Agreement" id="qe1"></quill-editor>
            </el-form-item>
            <el-form-item label="用户协议" prop="Notice">
              <quill-editor :height="220" v-model="formData.Notice"  id="qe2"></quill-editor>
            </el-form-item>
            <el-form-item
              label="兑换藏品AppID"
              prop="ExchangeAppID"
              :rules="{
                required: true,
                message: '请输入兑换藏品AppID',
                trigger: 'blur'
              }"
            >
              <el-input
                v-model="formData.ExchangeAppID"
                placeholder="请输入兑换藏品AppID"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="兑换藏品Secret"
              prop="ExchangeSecret"
              :rules="{
                required: true,
                message: '请输入兑换藏品Secret',
                trigger: 'blur'
              }"
            >
              <el-input
                v-model="formData.ExchangeSecret"
                placeholder="请输入兑换藏品Secret"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="submitForm('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="Banner配置" :visible.sync="addBannerDialog" width="50%">
      <div>
        <el-form ref="bannerFormData" :model="bannerFormData" label-width="160px" size="large">
          <el-form-item
            label="标题"
            prop="Title"
            :rules="{
              required: true,
              message: '请输入标题',
              trigger: 'blur'
            }"
          >
            <el-input v-model="bannerFormData.Title" placeholder="请输入标题"></el-input>
          </el-form-item>
          <el-form-item
            label="跳转链接"
            prop="Url"
            :rules="{
              validator: validateUrl,
              required: true,
              trigger: 'blur'
            }"
          >
            <el-input v-model="bannerFormData.Url" placeholder="请输入跳转链接"></el-input>
          </el-form-item>
          <el-form-item
            label="Banner图"
            prop="Photo"
            :rules="{
              required: true,
              message: '请上传Banner图',
              trigger: 'blur'
            }"
          >
            <customUpload
              :height="300"
              :width="686"
              :ShowSty="{ width: 343, height: 150 }"
              fKey="Photo"
              v-model="bannerFormData"
            ></customUpload>
          </el-form-item>
          <el-form-item
            label="权重"
            prop="Sort"
            :rules="{
              required: true,
              message: '请输入权重',
              min: 0,
              type: 'number'
            }"
          >
            <el-input-number
              v-model.number="bannerFormData.Sort"
              :step="1"
              :precision="0"
              :min="0"
            ></el-input-number>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="addBannerDialog = false">取 消</el-button>
        <el-button type="primary" @click="addBannerHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { DigitalConfigDetail, PostDigitalConfig } from "@/api/wuyeu-api";
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import { formatImgUrl } from "@/utils";
import { validateURL } from "@/utils/validate";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      formData: { Agreement: "" },
      bannerFormData: { Photo: "", Sort: 0 },
      bannerList: [],
      addBannerDialog: false,
      bannerIndex: -1
    };
  },
  created() {
    this.detailInfo();
  },
  mounted() {},
  methods: {
    validateUrl(rule, value, callback) {
      if (!value) {
        return callback();
      }
      setTimeout(() => {
        if (!validateURL(value)) {
          callback(new Error("请输入合法的链接"));
        } else {
          callback();
        }
      }, 200);
    },
    detailInfo() {
      DigitalConfigDetail({}).then(res => {
        if (res.d != null) {
          this.formData = res.d;
          this.bannerList = res.d.Banners;
        }
      });
    },
    submitForm(formName, status) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save();
        } else {
          return false;
        }
      });
    },
    //保存
    async save() {
      this.formData.Banners = this.bannerList;
      console.log(this.formData);
      var result = await PostDigitalConfig(this.formData);
      if (result.m == 1) {
        this.$message.success("保存成功");
        this.detailInfo();
      } else {
        this.$message.error(result.e);
      }
    },
    addBannerHandle() {
      this.$refs["bannerFormData"].validate(valid => {
        if (valid) {
          var bannerList = this.bannerList;
          if (this.bannerIndex == -1) {
            bannerList.push(this.bannerFormData);
          } else {
            bannerList[this.bannerIndex] = this.bannerFormData;
          }
          // 排序
          this.bannerList = bannerList.sort((a, b) => {
            return b.Sort - a.Sort;
          });
          this.addBannerDialog = false;
        } else {
          return false;
        }
      });
    },
    addBanner(index) {
      this.bannerIndex = index;
      if (index == -1) this.bannerFormData = { Photo: "", Sort: 0 };
      else {
        this.bannerFormData = this.bannerList[index];
      }
      this.addBannerDialog = true;
    },
    deleteBanner(index) {
      this.bannerList.splice(index, 1);
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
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