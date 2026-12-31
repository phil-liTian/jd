<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData"  :model="formData" label-width="180px">
           <el-form-item
              label="业态ID："
              prop="CommercialTypeID"
              class="wd-600"
            >
              {{formData.CommercialTypeID}}
            </el-form-item>
                <el-form-item
              label="业态名称："
              prop="CommercialTypeName"
              class="wd-600"
            >
              {{formData.CommercialTypeName}}
            </el-form-item>
            <el-form-item
              label="商户ID："
              prop="ShopId"
              class="wd-600"
            >
              {{formData.ShopId}}
            </el-form-item>
                <el-form-item
              label="商户名称："
              prop="ShopName"
              class="wd-600"
            >
              {{formData.ShopName}}
            </el-form-item>
                     <el-form-item
              label="商户自定义编号："
              prop="ShopCode"
              class="wd-600"
            >
              {{formData.ShopCode}}
            </el-form-item>
                        <el-form-item
              label="商户logo："
              prop="ShopLogo"
              :rules="[{ required: true, message: '请选择商户Logo', trigger: 'change' }]"
            >
              <custom-upload
                :height="200"
                :width="200"
                :check="false"
                :ShowSty="{
                  width: 200,
                  height: 200
                }"
                fKey="ShopLogo"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >请上传宽、高1:1，最小宽度 200PX，大小在4M以内的图片。建议尺寸200PX*200PX</span
              >
            </el-form-item>
                        <el-form-item
              label="商户头图："
              prop="ShopPhoto"
              :rules="[{ required: true, message: '请选择商户头图', trigger: 'change' }]"
            >
              <custom-upload
                :height="750"
                :width="564"
                :check="false"
                :ShowSty="{
                  width: 250,
                  height: 188
                }"
                fKey="ShopPhoto"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >请上传宽、高125:94，最小宽度750PX，大小在4M以内的图片。建议尺寸750PX*564PX</span
              >
            </el-form-item>
            <el-form-item
              label="商户介绍："
              prop="Introduce"
              :rules="[{ required: true, message: '请填写项目介绍', trigger: 'change' }]"
            >
              <quill-editor
                id="Introduce"
                ref="Introduce"
                v-model="formData.Introduce"
                class="myQuillEditor wd-800"
                :height="220"
              ></quill-editor>
            </el-form-item>
               <el-form-item label="权重：" prop="Rank" class="wd-600">
              <el-input v-model="formData.Rank" placeholder="" type="Number"></el-input>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { getGreenConventionShop,updateGreenConventionShop} from "@/api/xtd-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      formData: {
        ID: 0,
        Name: "",
        BriefIntroduction: "",
        ShowStartTime: "",
        ShowEndTime: "",
        StartTime: "",
        EndTime: "",
        Introduction: "",
        Rule: "",
        Rank: "",
        Picture: "",
        Certificate: "",
      },
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getGreenConventionShop();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getGreenConventionShop() {
      var self = this;
      if (self.formData.id > 0) {
        getGreenConventionShop({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                response.d.data.isUpdateCoupon = response.d.data.isRewardCoupon;
                response.d.data.deleteCouponRuleList = [];
                self.formData = response.d.data;
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        debugger;
        if (valid) {
          this.formData.mallId = this.mallId;
          updateGreenConventionShop(this.formData).then(res => {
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
