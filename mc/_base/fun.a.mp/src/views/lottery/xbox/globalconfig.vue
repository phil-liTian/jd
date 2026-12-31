<template>
  <div class="app-container">
    <div class="pg-box">
      <!-- title -->

      <div class="pg-con-box">
        <el-row>
          <el-form
            ref="Form"
            :model="formData"
            label-width="200px"
            size="large"
            :rules="formRules"
          >
            <div class="box-title">
              <div class="t">基础信息</div>
            </div>
            <el-form-item label="活动列表页链接">
              <el-input
                ref="Url"
                v-model="formData.Url"
                class="wd-500"
                type="text"
                placeholder="请输入"
                tabindex="2"
                auto-complete="on"
                maxlength="100"
                show-word-limit
                disabled="disabled"
              />
              <el-button
                type="primary"
                class="mg-l-10"
                @click="copy(formData.Url, $event)"
                size="small"
                >复制</el-button
              >
            </el-form-item>
            <el-form-item label="活动列表页标题" prop="Title">
              <el-input
                ref="Title"
                v-model="formData.Title"
                 placeholder="请输入标题"
                class="wd-500"
                type="text"
                auto-complete="on"
                maxlength="50"
                show-word-limit
              />
            </el-form-item>
            <el-form-item label="活动列表页Banner" prop="Banners">
              <el-upload
                action="#"
                :show-file-list="false"
                :http-request="addBannerPhoto"
              >
              <div class='img-block'>
                <el-button type="primary"  icon="el-icon-plus"
                  >添加图片</el-button
                >
                <span  @click.stop="" class="mg-l-10">默认图：</span>
                 <img  @click.stop="" :src="constBanner" class="mg-l-10" alt />
                 </div>
                <div slot="tip" class="el-upload__tip">
                  注意：最多允许上传6张，若未上传则使用默认图。请上传750PX*350PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式
                </div>
              </el-upload>
             
              <el-table :data="formData.Banners" border class="wd-500">
                <el-table-column label="序号" width="60">
                  <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                </el-table-column>
                <el-table-column prop="Photo" label="缩略图" min-width="200">
                  <template slot-scope="scope">
                    <img :src="getBannerPhoto(scope.row.Photo)" alt />
                  </template>
                </el-table-column>
                <el-table-column fixed="right" label="位置顺序" min-width="100">
                  <template slot-scope="scope">
                    <el-button
                      type="text"
                      @click="upBannerPhoto(scope.row, scope.$index)"
                      :disabled="scope.$index <= 0"
                      >上移</el-button
                    >
                    <el-button
                      type="text"
                      @click="downBannerPhoto(scope.row, scope.$index)"
                      :disabled="scope.$index >= formData.Banners.length - 1"
                      >下移</el-button
                    ></template
                  >
                </el-table-column>
                <el-table-column fixed="right" label="操作" min-width="100">
                  <template slot-scope="scope">
                    <el-button
                      type="text"
                      @click="removeBannerPhoto(scope.row, scope.$index)"
                      >删除</el-button
                    ></template
                  >
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="规则按钮图片"  class="ruleImgStyle" prop="RuleButtonPhoto">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccessRuleImg"
              >
                <img
                  v-if="formData.RuleButtonPhoto"
                  :src="formData.ruleImg"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">
                  注意：若未上传则使用默认图。请上传48PX*88PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式
                </div>
              </el-upload>
              <span v-if="formData.RuleButtonPhoto" @click="handleRemoveRuleImg">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="活动规则说明">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
              </div>
            </el-form-item>
            <div class="box-t1">
              <div class="t">分享设置</div>
            </div>
            <el-form-item label="显示图片" prop="WeixinRelay.Photo">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <img
                  v-if="formData.WeixinRelay.Photo"
                  :src="formData.img"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，5:4</div>
              </el-upload>
              <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="转发标题" prop="WeixinRelay.Title">
              <el-input
                :maxlength="20"
                v-model="formData.WeixinRelay.Title"
                class="wd-350"
              ></el-input>
            </el-form-item>
            <el-form-item label="转发内容" prop="WeixinRelay.Content">
              <el-input
                :maxlength="100"
                v-model="formData.WeixinRelay.Content"
                class="wd-350"
              ></el-input>
            </el-form-item>

            <el-form-item label-width="260px">
              <el-button type="primary" size="large" @click="save">保存</el-button>
            </el-form-item>
          </el-form>
        </el-row>
      </div>
    </div>
  </div>
</template>
<script>
import Editor from "@/components/Editor";
import { UpLoad } from "@/api/upload";
import { getGlobalConfig, editGlobalConfig } from "@/api/lottery/xbox";
import { formatImgUrl, uploadSuccess, parseFilePath, uploadFile } from "@/utils";
import handleClipboard from "@/utils/clipboard";
import config from "@/utils/config";
export default {
  components: { Editor },
  data() {
    let validBanners = (rule, value, callback) => {
      console.log(this.formData.Banners, "  this.formData.Banners");
      if (
        this.formData.Banners == null ||
        this.formData.Banners === [] ||
        this.formData.Banners.length == 0
      ) {
        callback();
      } else {
        if (this.formData.Banners.length > 6) {
          callback(new Error("活动列表页Banner最多6张图片"));
        }
      }
      callback();
    };
    return {
      constBanner: ``,
      constRuleImg: ``,
      formData: {
        Key: 0,
        MallID: this.$route.query.mallID,
        Value: "",
        Url: "",
        Content: "",
        LotteryType: 6,
        img: ``,
        ruleImg: ``,
        Banners: [],
        Title:"盲盒",
        WeixinRelay: {
          Photo: ``,
          Title: "",
          Content: "",
        },
        RuleButtonPhoto: ``,
      }, // 表单数据
      formRules: {
        Title: [{ required: true, message: "必填", trigger: "blur" }],
        Banners: [{ validator: validBanners, trigger: "focus" }],
      },
    };
  },
  created() {
    this.getConfig();
    this.bannerSort();
    this.initConstImg();
  },
  computed: {},
  methods: {
    initConstImg(){
      let bannerPrev = formatImgUrl('sp_mall/63/t6/dc/4b-6091-4577-b061-bc0f6aeaf6b4.png', 75, 35);
        this.constBanner = `${bannerPrev}`;
    },
    copy(text, event) {
      debugger;
      handleClipboard(text, event);
    },
    getBannerPhoto(photo) {
      let prev = formatImgUrl(photo, 75, 35);
      return `${prev}`;
    },
    bannerSort() {
      this.formData.Banners = this.formData.Banners.sort(function (a, b) {
        return b.SortNum - a.SortNum;
      });
    },
    upBannerPhoto(banner, index) {
      let temp = banner.SortNum;
      this.formData.Banners[index].SortNum = this.formData.Banners[index - 1].SortNum;
      this.formData.Banners[index - 1].SortNum = temp;
      this.bannerSort();
    },
    downBannerPhoto(banner, index) {
      let temp = banner.SortNum;
      this.formData.Banners[index].SortNum = this.formData.Banners[index + 1].SortNum;
      this.formData.Banners[index + 1].SortNum = temp;
      this.bannerSort();
    },
    async updateBannerPhoto(obj) {
      let res = await uploadSuccess(obj, { width: 750, height: 350 });
      //let banner = this.formData.Banners.find((item)=>{item.Photo == banner.Photo})
      // if(banner){
      //    let res = await uploadSuccess(obj, { width: 750, height: 350 });
      //   if(res){
      //     banner.Photo = `${res.path}`
      //   }
      // }
      return false;
    },
    removeBannerPhoto(banner, index) {
      this.formData.Banners.some((item, i) => {
        if (item.Photo == banner.Photo) {
          this.formData.Banners.splice(i, 1);
          return true;
        }
      });
      return false;
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, {ratioWidth: 5, ratioHeight: 4 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.formData.img = `${prev}`;
        this.formData.WeixinRelay.Photo = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleAvatarSuccessRuleImg(obj) {
      try {
        let res = await uploadSuccess(obj, {   width: 48, height: 88 });
        let prev = formatImgUrl(res.path, 48, 88);
        this.formData.ruleImg = `${prev}`;
        this.formData.RuleButtonPhoto = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async addBannerPhoto(obj) {
      try {
        let sort = 0;
        if (this.formData.Banners && this.formData.Banners.length > 0) {
          sort = this.formData.Banners[0].SortNum + 1;
        }
        let res = await uploadSuccess(obj, { width: 750, height: 350 });
        if (res) {
          this.formData.Banners.push({ Photo: `${res.path}`, SortNum: sort });
          this.bannerSort();
        }
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemove() {
      this.formData.img = ``;
      this.formData.WeixinRelay.Photo = ``;
      return false;
    },
    async handleRemoveRuleImg() {
      let prev = formatImgUrl('sp_mall/6d/te/d6/db-2c8a-4c59-a73f-c5cfdce7432c.png', 48, 88);
        this.formData.ruleImg = `${prev}`;
        this.formData.RuleButtonPhoto = `${'sp_mall/6d/te/d6/db-2c8a-4c59-a73f-c5cfdce7432c.png'}`;
      return false;
    },
    async getConfig() {
      let requestData = { MallID: this.$route.query.mallID };
      let res = await getGlobalConfig(requestData);
      if (res.d) {
        if (res.d[0].ConfigItemList) {
          let config = res.d[0].ConfigItemList.find((it) => it.Key === 1);
          if (config) {
            this.formData.Value = config.Value;
            this.formData.ID = config.ID;
          }
        }
        if (res.d[0].LotteryConfig) {
          let xboxConfig = res.d[0].LotteryConfig.find((it) => it.LotteryType === 6);
          if (xboxConfig) {
            this.formData.Url = xboxConfig.Url;
            this.formData.LotteryType = 6;
            this.formData.Content = xboxConfig.Content;
            this.formData.WeixinRelay = xboxConfig.WeixinRelay;
            let prev = formatImgUrl(xboxConfig.WeixinRelay.Photo, 200, 200);
            this.formData.img = `${prev}`;
            this.formData.Banners = xboxConfig.Banners;
            if (
              xboxConfig.RuleButtonPhoto &&
              xboxConfig.RuleButtonPhoto != null &&
              xboxConfig.RuleButtonPhoto != ""
            ) {
               let rulePrev = formatImgUrl(xboxConfig.RuleButtonPhoto, 48, 88);
                this.formData.ruleImg = `${rulePrev}`;
              this.formData.RuleButtonPhoto = xboxConfig.RuleButtonPhoto;
            }
            else{
                  let rulePrev = formatImgUrl('sp_mall/6d/te/d6/db-2c8a-4c59-a73f-c5cfdce7432c.png', 48, 88);
                   this.formData.ruleImg = `${rulePrev}`;
              this.formData.RuleButtonPhoto = 'sp_mall/6d/te/d6/db-2c8a-4c59-a73f-c5cfdce7432c.png';
            }
            if (xboxConfig.Title && xboxConfig.Title != "") {
              this.formData.Title = xboxConfig.Title;
            }
          }
          this.formData.Url =
            config.gameUrl +
            "?mallId=" +
            this.$route.query.mallID +
            "&gameName=blindboxlist";
        }
        if (!this.formData.Banners || this.formData.Banners == null) {
          this.formData.Banners = [];
        }
      }
    },
    save() {
      this.$refs.Form.validate((valid) => {
        if (valid) {
          this.$confirm("确认保存?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning",
          }).then(() => {
            this.editConfig();
          });
        } else {
          return false;
        }
      });
    },
    async editConfig() {
      try {
        const res = await editGlobalConfig(this.formData);
        if (res.m === 1) {
          this.$message({
            type: "success",
            message: "修改成功!",
          });
        }
      } catch (e) {}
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

 .ruleImgStyle .el-upload {
  height: 90px;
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
.img-block{
  display: flex;
  align-items: center;
}
</style>
