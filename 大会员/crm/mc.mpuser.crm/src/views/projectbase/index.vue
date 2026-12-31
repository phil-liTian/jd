<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="`项目基础信息 - ${ formData.pjName }`"></page-head>
      <div class="m-tabs">
        <div class="set-main">
          <el-form
            :model="formData"
            label-width="170px"
            size="large"
            :rules="rules"
            ref="setFormModel"
          >
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目id" prop="id">
                  <span>{{ formData.id }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目名称" prop="pjName">
                  <el-input
                    v-model="formData.pjName"
                    placeholder="请输入"
                    clearable
                    @change="formatName"
                    maxlength="20"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="所在城市" prop="citys">
                  <city-select v-model="formData.citys"></city-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目地址" prop="address">
                  <el-input
                    v-model="formData.address"
                    placeholder="请输入"
                    clearable
                    @change="formatAddress"
                    maxlength="50"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目类型" prop="projectType">
                  <span>{{ formData.projectType | projectTypeFilter }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="简介（可选）" prop="pjDesc">
                  <el-input
                    type="textarea"
                    v-model="formData.pjDesc"
                    placeholder="请输入"
                    clearable
                    maxlength="100"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="是否支持国际手机号" prop="supportInterMobile">
                  <div class="" style="width:1200px">
                    <el-switch
                      v-model="formData.supportInterMobile"
                      
                      :inactive-value="0"
                      :active-value="1"
                    />
                  <template v-if="formData.supportInterMobile">
                    <el-transfer
                      v-model="selectedInterCodeValueList"
                      filterable
                      :titles="['可选国际区号', '支持的国际区号']"
                      filter-placeholder=""
                      :data="canSelectInterMobileCodeList"
                    />
                  </template>
                  
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label v-if="checkPermission('ProjectEdit')">
                  <el-button
                    size="large"
                    type="primary"
                    @click="submitHandle"
                    :loading="loading"
                  >提 交</el-button>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title secondlevel-title mg-b-20">
                  <strong>项目归属集团与业务池设置</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目归属集团">
                  <span>{{ formData.groupName }}</span>
                  <span v-if="formData.groupName">( id: {{ formData.groupId }} )</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目归属会员池">
                  <span>{{ formData.memberPoolName }}</span>
                  <span v-if="formData.memberPoolName">( id: {{ formData.memberPoolId }} )</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目归属积分池">
                  <span>{{ formData.bonusPoolName }}</span>
                  <span v-if="formData.bonusPoolName">( id: {{ formData.bonusPoolId }} )</span>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getProjectBase, updateProjectBase } from "@/api/projectbase";
import { getCity,getAllInterMobileCodeList } from "@/api/project";
import citySelect from "@/components/citySelect";
import { validateCitys } from "@/utils/validate";

export default {
  name: "memberpoolManage",
  components: {
    citySelect,
  },
  data() {
    return {
      formData: {
        id: "",
        pjName: "",
        citys: ["", "", "", "", "", ""],
        address: "",
        projectType: "",
        pjDesc: "",
        groupName: "",
        groupId: "",
        memberPoolName: "",
        memberPoolId: "",
        bonusPoolName: "",
        bonusPoolId: "",
        supportInterMobile:0,
        interMobileList:"",
      },
      rules: {
        pjName: [
          { required: true, trigger: "blur", message: "请输入项目名称" },
        ],
        address: [
          { required: true, trigger: "blur", message: "请输入项目地址" },
        ],
        citys: [
          { required: true, trigger: "change", message: "请选择城市" },
          {
            validator: (rules, value, callback) => {
              validateCitys(rules, value, callback);
            },
          },
        ],
      },
      loading: false,
      canSelectInterMobileCodeList: [],
      selectedInterCodeValueList:[]

    };
  },
  created() {
    this.getProjectBase();
    this.getAllInterMobileCodeList();
  },
  filters: {
    projectTypeFilter(val) {
      if (!val) return;
      return {
        1: "购物中心",
        2: "写字楼",
        3: "住宅",
        4: "酒店",
        5: "其他",
      }[val];
    },
  },
  methods: {
    formatName(value) {
      this.formData.pjName = value.replace(/^\s+|\s+$/g, "");
    },
    formatAddress(value) {
      this.formData.address = value.replace(/^\s+|\s+$/g, "");
    },
    getProjectBase() {
      getProjectBase({ id: this.$store.getters.projectId })
        .then((res) => {
          if (res && res.data) {
            Object.assign(this.formData, res.data);
            this.formData.citys = [
              res.data.provinceId,
              res.data.cityId,
              res.data.districtsId,
              res.data.province,
              res.data.city,
              res.data.districts,
            ];
            debugger
            this.formData.supportInterMobile=res.data.supportInterMobile?1:0;
          }
        })
        .catch((err) => {});
    },
    submitHandle() {
      this.$refs.setFormModel.validate((val) => {
        if (val) {
          this.loading = true;
          const interMobileList= this.selectedInterCodeValueList.length? this.selectedInterCodeValueList.join(","):"";

          updateProjectBase({
            address: this.formData.address.replace(/^\s+|\s+$/g, ""),
            provinceId:
              this.formData.citys && this.formData.citys[0]
                ? this.formData.citys[0]
                : "",
            cityId:
              this.formData.citys && this.formData.citys[1]
                ? this.formData.citys[1]
                : "",
            districtsId:
              this.formData.citys && this.formData.citys[2]
                ? this.formData.citys[2]
                : "",
            province:
              this.formData.citys && this.formData.citys[3]
                ? this.formData.citys[3]
                : "",
            city:
              this.formData.citys && this.formData.citys[4]
                ? this.formData.citys[4]
                : "",
            districts:
              this.formData.citys && this.formData.citys[5]
                ? this.formData.citys[5]
                : "",
            id: this.formData.id,
            pjDesc: this.formData.pjDesc,
            pjName: this.formData.pjName.replace(/^\s+|\s+$/g, ""),
            projectType: this.formData.projectType,
            interMobileList:interMobileList,
            supportInterMobile:this.formData.supportInterMobile

          })
            .then((res) => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "提交成功",
                  type: "success",
                });
                this.getProjectBase();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.loading = false;
            });
        }
      });
    },

     //获取所有的国际手机号code
    getAllInterMobileCodeList() {
      getAllInterMobileCodeList({}).then((res) => {
        let { data } = res || {};
        let allInterMobileCodeList = data;
        if(this.formData.interMobileList!=null && this.formData.interMobileList!==""){
           this.selectedInterCodeValueList =this.formData.interMobileList.split(',');
        }
       
        allInterMobileCodeList.forEach(top => {
            this.canSelectInterMobileCodeList.push({
                key: top.id+"",
                label: '+'+top.code+'('+top.name+')',
                });
        });
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 0px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
    padding: 0 20px;
  }
  .set-main {
    .inner-flex-box {
      display: flex;
      .em {
        margin: 0 12px;
      }
    }
    .inner-text {
      span {
        margin-left: 12px;
        color: #999;
      }
    }
    .text-area-box {
      border: 1px solid #dcdfe6;
      border-radius: 4px;
      padding: 5px;
      margin-bottom: 10px;
      span {
        margin-right: 10px;
      }
    }
    ::v-deep .el-form-item__content {
      width: 380px;
    }
  }
}
</style>