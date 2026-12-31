<template>
  <div class="app-container">
    <div class="mg-box">
      <el-form :model="entity" ref="entity" label-width="170px" class="form">
        <div class="mg-tit-bar-h2">
          <h3>分享信息</h3>
        </div>
        <el-form-item label="图片：" prop="shareImage">
          <custom-upload :height="400" :width="500" :check="false" :showCheckTip="false" :ShowSty="{
              width: 125,
              height: 100
            }" fKey="shareImage" v-model="entity"></custom-upload>
          <span class="el-upload__tip" style="color: #999;">建议上传500PX *400 PX ，大小在4M以内的图片；仅支持上传png/jpeg/jpg格式</span>
        </el-form-item>
        <el-form-item label="转发标题：" prop="shareTitle" style="width: 40%;">
          <el-input v-model="entity.shareTitle" placeholder="请输入转发标题"></el-input>
        </el-form-item>
        <el-form-item label="转发内容：" prop="shareContent" style="width: 40%;">
          <el-input v-model="entity.shareContent" placeholder="请输入转发内容" type="textarea" :rows="3"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" class="wd-80" @click="updateShareConfig" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')">保存</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import { UpdateShareConfig } from "@/api/hj-energy-api";
export default {
  components: { customUpload },
  computed: {},
  props: ["config"],
  data() {
    return {
      entity: {
        shareImage: null,
        shareTitle: null,
        shareContent: null
      }
    };
  },
  watch: {
    config(value) {
      this.entity.shareImage = value.shareImage ? value.shareImage : null;
      this.entity.shareTitle = value.shareTitle ? value.shareTitle : null;
      this.entity.shareContent = value.shareContent ? value.shareContent : null;
    }
  },
  methods: {
    updateShareConfig() {
      UpdateShareConfig(this.entity).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("保存成功");
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  mounted() {}
};
</script>
<style scoped>
</style>