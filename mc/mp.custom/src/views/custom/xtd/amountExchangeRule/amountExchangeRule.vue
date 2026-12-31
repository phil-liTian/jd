<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="mg-con-box">
          <div class="mg-edit-box" v-if="!loading">
            <el-form ref="formData" :model="formData" label-width="180px">
              <el-form-item label="兑换规则：" prop="Proportion" class="wd-600"  
              :rules="[{ required: true, message: '请填写兑换规则', trigger: 'blur' }]">
                <el-input v-model="formData.Proportion" placeholder="" style="width:80px" type="Nember"></el-input>&nbsp;&nbsp;绿心&nbsp;&nbsp;=
               &nbsp;&nbsp;1元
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
  
  import { getAmountExchangeRule, updateAmountExchangeRule } from "@/api/xtd-api";
  
  export default {
    components: {
      customUpload,
      customDateTime,
      QuillEditor,
      coupon
    },
    data() {
      return {
        loading:false,
        formData: {
          ID: 0,
          RuleLevel: 1,
          RuleName: "",
          EffectiveTime: "",
          Integral: "",
          GreenIntegral: "",
          MinIntegral: "",
          MaxIntegral: "",
          LimitType: 0,
          LimitNum: "",
        }
      };
    },
    mounted() {
      // this.formData.id = this.$route.query.id || "0";
      this.getAmountExchangeRule();
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    methods: {
      getAmountExchangeRule() {
        this.loading=true
        getAmountExchangeRule({ MallID: this.mallId })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.loading=false
                if(response.d.data){
                    this.formData = response.d.data;
                }
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }
          })
          .catch(() => { });
      },
      submitForm() {
        this.$refs.formData.validate(valid => {
          if (valid) {
            this.formData.mallId = this.mallId;
            updateAmountExchangeRule(this.formData).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message({
                    message: "保存成功",
                    type: "success",
                    onClose: () => {
                      this.getAmountExchangeRule()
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
  