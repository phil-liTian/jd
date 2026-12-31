<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="规则编号" prop="ID">{{formData.ID||""}}</el-form-item>
            <el-form-item label="规则层次" prop="RuleLevel" class="wd-600" >
              <el-select v-model="formData.RuleLevel" placeholder="请选择" :disabled="formData.ID>0">
                <el-option label="商场层" :value="1"></el-option>
                <el-option label="业态层" :value="2"></el-option>
                <el-option label="商户层" :value="3"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item
              label="规则名称："
              prop="RuleName"
              class="wd-600"
              :rules="[{ required: true, message: '请填写规则名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.RuleName" placeholder=""></el-input>
            </el-form-item>
            <el-form-item
              label="生效日期"
              prop="EffectiveTime"
              class="wd-600"
              :rules="[{ required: true, message: '请选择生效时间', trigger: 'change' }]"
            >
              <el-date-picker
                v-model="formData.EffectiveTime"
                type="datetime"
                placeholder="选择生效日期"
                value-format="yyyy-MM-dd HH:mm:ss"
                format="yyyy-MM-dd HH:mm:ss"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item
              label="绿心："
              prop="Integral"
              class="wd-600"
              :rules="[{ required: true, message: '请填写绿心', trigger: 'blur' }]"
            >
              <el-input v-model="formData.Integral" placeholder=""></el-input>
            </el-form-item>
            <div class="portlet-title" v-if="formData.RuleLevel == 2">
              <h1 style="font-size: 18px; display: inline-block">业态</h1>
              <span>选择规则对应业态</span>
            </div>
            <div class="portlet-title" v-if="formData.RuleLevel == 3">
              <h1 style="font-size: 18px; display: inline-block">商户</h1>
              <span>选择规则对应商户</span>
            </div>
            <el-form-item
              label=""
              prop="Shops"
              class="wd-600"
              :rules="[{ required: true, message: '请选择商户', trigger: 'blur' }]"
              v-if="formData.RuleLevel == 3"
            >
              <el-link type="primary" @click="selectShop()"
                >已选择 {{ formData.Shops.length }} 家商户，点击修改
              </el-link>
            </el-form-item>
            <el-form-item
              label=""
              prop="CommercialTypes"
              :rules="[{ required: true, message: '请选择业态', trigger: 'blur' }]"
              v-if="formData.RuleLevel == 2"
            >
              <el-link type="primary" @click="selectCategorys()"
                >已选择 {{ formData.CommercialTypes.length }} 个业态，点击修改
              </el-link>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <select-shop
      @OK="selectShopOk"
      v-model="shops"
      @Close="selectShopClose"
      v-if="showSelectShop"
       :filterValue="filterShops"
    ></select-shop>
            <select-category
          @OK="selectCategoryOk"
          v-model="categorys"
          @Close="selectCategoryClose"
          v-if="showSelectCategory"
          :filterValue="filterCategorys"
        ></select-category>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import selectShop from "@/components/selectShopV2";
import selectCategory from "@/components/selectCategory";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { getGreenIntegralRule, updateGreenIntegralRule,
 getMallCategoryList,getGreenIntegralRuleShops ,getGreenIntegralRuleCommercialTypes} from "@/api/xtd-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    selectShop,
    selectCategory
  },
  data() {
    return {
      loading: false,
      formData: {
        ID: 0,
        RuleLevel: 1,
        RuleName: "",
        EffectiveTime: "",
        Integral: "",
        Shops: [],
        CommercialTypes: []
      },
      shops: [],
      showSelectShop: false,
      commercialTypes: [],
      showSelectCategory: false,
      categorys: [],
      filterShops:[],
      filterCategorys:[]
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getGreenIntegralRule();
    this.getMallCategoryList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    selectCategoryOk(categorys) {
      debugger
              this.formData.CommercialTypes =  categorys
               this.showSelectCategory = false;
    },
    selectCategoryClose() {
      this.showSelectCategory = false;
    },
    selectCategorys() {
      this.getGreenIntegralRuleCommercialTypes()
       this.categorys = this.formData.CommercialTypes || [];
      this.showSelectCategory = true;
    },
    selectShopClose() {
      this.showSelectShop = false;
    },
    selectShop() {
      this.getGreenIntegralRuleShops()
      this.shops = this.formData.Shops || [];
      this.showSelectShop = true;
    },
    selectShopOk(selectShop) {
      this.formData.Shops = selectShop;
      this.showSelectShop = false;
    },
    validateRule(rule, value, callback) {
      if (!this.formData.Integral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.GreenIntegral) {
        callback(new Error("请填写绿心"));
      } else {
        callback();
      }
    },
    getMallCategoryList() {
      getMallCategoryList({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              var commercialTypes = this.formData.CommercialTypes || [];
              var data = response.d.data.map(function (item) {
                if (commercialTypes.some(x => x.id == item.Code)) {
                  item.checked = true;
                } else {
                  item.checked = false;
                }
                return item;
              });
              this.commercialTypes = data;
            } else {
              // this.$message.error(response.d.msg);
            }
          } else {
            // this.$message.error(response.e);
          }
        })
        .catch(() => {});
    },
    getGreenIntegralRule() {
      if (this.formData.id > 0) {
        this.loading = true;
        getGreenIntegralRule({ id: this.formData.id, MallID: this.mallId })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                this.loading = false;
                this.formData = response.d.data;
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallId = this.mallId;
          updateGreenIntegralRule(this.formData).then(res => {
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
    },
    getGreenIntegralRuleShops(){
      getGreenIntegralRuleShops({Id:this.formData.ID}).then(res=>{
       if (res.m == 1 && res.d.bizCode == 1) {
          this.filterShops = res.d.data || [];
        }
      })
    },
    getGreenIntegralRuleCommercialTypes(){
      getGreenIntegralRuleCommercialTypes({Id:this.formData.ID}).then(res=>{
       if (res.m == 1 && res.d.bizCode == 1) {
          this.filterCategorys = res.d.data || [];
        }
      })
    }
  }
};
</script>
<style scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.el-checkbox-button {
  margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  display: inline-block;
  border: 1px solid #dcdfe6;
}
</style>

