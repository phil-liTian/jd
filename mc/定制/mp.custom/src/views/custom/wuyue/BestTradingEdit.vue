<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-form :model="entity" :rules="rules" ref="entity" label-width="120px" class="form">
        <el-form-item label="潮物名称" prop="title">
          <el-input v-model="entity.title" placeholder="请输入潮物名称" maxlength="50"></el-input>
        </el-form-item>
        <el-form-item label="潮物价格" prop="price">
          <el-input
            type="text"
            min="0"
            maxlength="8"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
            v-model="entity.price"
            placeholder="请输入潮物价格"
          ></el-input>
        </el-form-item>
        <el-form-item label="交易地址" prop="address">
          <el-input v-model="entity.address" placeholder="请输入交易地址" maxlength="50"></el-input>
        </el-form-item>

        <el-form-item label="列表图片" prop="image">
          <custom-upload
            :height="330"
            :width="330"
            :check="false"
            :ShowSty="{
              width: 200,
              height: 200
            }"
            fKey="image"
            v-model="entity"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为330PX的图片</span
          >
        </el-form-item>
        <el-form-item label="详情图片" prop="detailImage">
          <custom-upload
            :height="750"
            :width="750"
            :check="false"
            :ShowSty="{
              width: 350,
              height: 350
            }"
            fKey="detailImage"
            v-model="entity"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为750PX的图片</span
          >
        </el-form-item>

        <el-form-item label="权重" prop="rank">
          <el-input-number v-model="entity.rank" :min="1" label="请输入权重"></el-input-number>
        </el-form-item>

        <el-form-item label="潮物介绍" prop="detail">
          <quill-editor :height="220" v-model="entity.detail"></quill-editor>
        </el-form-item>
        <el-form-item>
          <el-button @click="Save" type="primary" size="medium" class="wd-80">提交</el-button>
          <el-button @click="CancleForm()" size="medium" class="wd-80">取消</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { UpdateBestTrading, GetBestTradingDetail } from "@/api/wy-api";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import QuillEditor from "@/components/QuillEditor";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      CardList: [],
      selectCardList: [],
      rules: {
        title: [{ required: true, message: "请输入潮物名称", trigger: "blur" }],
        price: [{ required: true, message: "请输入潮物价格", trigger: "blur" }],
        image: [{ required: true, message: "请上传列表图片", trigger: "blur" }],
        detailImage: [{ required: true, message: "请上传详情图片", trigger: "blur" }],
        detail: [{ required: true, message: "请输入潮物介绍", trigger: "blur" }]
      },
      entity: {
        id: 0,
        title: null,
        price: 0,
        image: null,
        detailImage: null,
        address: null,
        detail: null,
        rank: 0
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.entity.id = this.$route.query.id || "0";
    if (this.$route.query.id) {
      GetBestTradingDetail({ id: this.$route.query.id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.entity = response.d.data;
        }
      });
    }
  },
  methods: {
    formatImgUrl: formatImgUrl,
    CancleForm() {
      this.$router.go(-1);
    },
    Save() {
      let self = this;
      self.$refs.entity.validate(valid => {
        if (valid) {
          self.entity.mallID = self.mallId;
          console.log(self.entity);
          UpdateBestTrading(self.entity).then(res => {
            self.$message.success({
              message: "保存成功！",
              onClose: () => {
                setTimeout(() => {
                  self.$router.go(-1);
                }, 500);
              }
            });
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.form {
  margin-left: 60px;
  margin-top: 20px;
  width: 880px;
}
.line {
  position: relative;
}
</style>