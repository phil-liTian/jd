<template>
    <div class="app-container" v-loading="loading">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="mg-con-box">
          <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="250px">
            <el-form-item label="是否自动检测文本" prop="HasScanText"  style="width:700px">
              <el-switch v-model="formData.HasScanText"></el-switch>
            </el-form-item>
            <el-form-item label="是否自动检测图片" prop="HasScanImage" style="width:700px">
              <el-switch v-model="formData.HasScanImage"></el-switch>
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
  import { getExtendConfig,updateExtendConfig } from "@/api/community-api";
  import { mapGetters } from "vuex";
  export default {
    data() {
      return {
        formData: {
            HasScanText: false,
            HasScanImage: false,
        },
        loading: true
      };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
       this.getConfig()
    },
    methods: {
      submitForm() {
        this.$refs["ruleForm"].validate(valid => {
          if (valid) {
            // 提交请求 AddOrEditAccount
            updateExtendConfig(this.formData).then(response => {
              if (response.m == 1) {
                this.$message.success("操作成功");
                setTimeout(() => {
                  this.getConfig()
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
      },
      getConfig(){
        getExtendConfig({ MallID: this.mallId }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        if (res.d.data) {
                            this.formData = _.cloneDeep(res.d.data);
                        }
                        this.loading = false;
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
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