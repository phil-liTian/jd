<template>
  <div class="app-container">
    <div class="mg-box">
      <el-form :model="formData" ref="entity" label-width="170px" class="form">
        <el-form-item label="活动攻略文案：" prop="activityGuide">
          <quill-editor id="content" ref="content" v-model="formData.activityGuide" class="myQuillEditor wd-800" :height="220">
          </quill-editor>
        </el-form-item>
        <el-form-item label="">
          <span class="el-upload__tip" style="color: #999;">若要上传图片，请上传大小在5MB以内的图片。</span>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" class="wd-80" v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')" @click="updateActivityGuide">保存</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import { UpdateActivityGuide } from "@/api/hj-energy-api";
export default {
  components: { QuillEditor },
  computed: {},
  props: ["config"],
  data() {
    return {
      formData: {
        activityGuide: ""
      }
    };
  },
  watch: {
    config(value) {
      this.formData.activityGuide = value.activityGuide ? value.activityGuide : "";
    }
  },
  methods: {
    updateActivityGuide() {
      UpdateActivityGuide(this.formData).then(res => {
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