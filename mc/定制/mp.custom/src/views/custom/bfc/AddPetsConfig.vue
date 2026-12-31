<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="100px">
          <el-form-item label="Key" prop="Key"  style="width:700px">
            <el-input v-model="formData.Key"></el-input>
          </el-form-item>
          <el-form-item label="Value" prop="Value" style="width:700px">
            <el-input v-model="formData.Value"></el-input>
          </el-form-item>
          <el-form-item label="ParentKey" prop="ParentKey" style="width:700px">
            <el-input v-model="formData.ParentKey"></el-input>
          </el-form-item>
          <el-form-item label="类型" prop="Type">
            <el-select v-model="formData.Type" placeholder="请选择" style="width:600px">
              <el-option label="宠物类型" value="1"> </el-option>
              <el-option label="宠物性别" value="2"> </el-option>
              <el-option label="宠物品种" value="3"> </el-option>
            </el-select>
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
import { UpdatePetsConfig } from "@/api/bfc-api";
export default {
  data() {
    return {
      formData: {
        ID: 0,
        Key: "",
        Value: "",
        ParentKey: "",
        Type: null
      },
      rules: {
        Key: [{ required: true, message: "请输入key", trigger: "blur" }],
        Value: [{ required: true, message: "请输入value", trigger: "blur" }],
        Type: [{ required: true, message: "请输入真实名称", trigger: "change" }]
      },
      loading: true
    };
  },
  mounted() {},
  async created() {
    var id = this.$route.query.id || "0";
    this.loading = false;
  },
  methods: {
    submitForm() {
      this.$refs["ruleForm"].validate(valid => {
        if (valid) {
          // 提交请求 AddOrEditAccount
          UpdatePetsConfig(this.formData).then(response => {
            if (response.m == 1) {
              this.$message.success("操作成功");
              setTimeout(() => {
                this.$router.back(-1);
              }, 2000);
            } else {
              this.$message.error(response.e);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    }
  },
  watch: {
    isMuti() {
      //单个监控
      this.isShow = false;
      setTimeout(() => {
        this.isShow = true;
      }, 50);
    }
  }
};
</script>