<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head name="异常积分规则新增" :link="backHandle()"></page-head>
      <div class="m-tabs">
        <div class="manage-main">
          <el-form
            :model="formData"
            label-width="260px"
            :rules="rules"
            ref="formData"
            size="large"
          >
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>基础信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="规则层级" prop="level">
                  <el-select
                    v-model="formData.level"
                    style="width: 100%"
                    :disabled="type === 'project'"
                    @change="changeLevel"
                  >
                    <el-option label="集团层" :value="1"></el-option>
                    <el-option label="项目层" :value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.level == 2 && type !== 'project'">
              <el-col :span="12">
                <el-form-item label="对应项目" prop="projectId">
                  <el-select
                    v-model="formData.projectId"
                    placeholder="请选择项目"
                    style="width: 100%"
                    @change="changeProject"
                    clearable
                  >
                    <el-option
                      v-for="item in options"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="规则名称" prop="ruleName">
                  <el-input
                    v-model="formData.ruleName"
                    placeholder="请输入规则名称"
                    maxlength="20"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="生效时间" prop="time">
                  <el-date-picker
                    v-model="formData.time"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    style="width: 100%"
                    :default-time="['00:00:00', '23:59:59']"
                    @change="formatTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="规则类别" prop="ruleType">
                  <div style="height: 14px"></div>
                  <el-radio-group
                    v-model="formData.ruleType"
                    @change="changeRuleType"
                  >
                    <el-row style="margin-bottom: 10px">
                      <el-col :span="5">
                        <el-radio :label="1">单笔消费金额</el-radio>
                      </el-col>
                      <el-col :span="19">
                        <span class="tips"
                          >单笔消费积分的消费金额超出设置值，该笔消费积分进入异常积分审核列表</span
                        >
                      </el-col>
                    </el-row>
                    <el-row style="margin-bottom: 10px">
                      <el-col :span="4">
                        <el-radio :label="2">单笔积分</el-radio>
                      </el-col>
                      <el-col :span="20">
                        <span class="tips"
                          >单笔积分的积分值超出设置值，该笔积分进入异常积分审核列表</span
                        >
                      </el-col>
                    </el-row>
                    <el-row style="margin-bottom: 10px">
                      <el-col :span="24">
                        <el-radio :label="3"
                          >疑似重复积分（一段时间内同交易方同金额不同渠道录入的消费）</el-radio
                        >
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col :span="24" style="padding-left: 24px">
                        <span class="tips"
                          >当系统中已经有一笔与当前消费间隔一段时间内的同交易方同金额不同渠道录入的消费即判断为疑似重复积分</span
                        >
                      </el-col>
                    </el-row>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>适用范围</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="适用交易方" prop="isAllShop">
                  <el-radio-group v-model="formData.isAllShop">
                    <el-radio :label="1">全部交易方</el-radio>
                    <el-radio
                      :label="2"
                      v-if="formData.level == 2 && formData.projectId"
                      >部分业态</el-radio
                    >
                    <el-radio
                      :label="3"
                      v-if="formData.level == 2 && formData.projectId"
                      >部分交易方</el-radio
                    >
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.isAllShop == 2 && formData.projectId">
              <el-col :span="12">
                <el-form-item label="选择业态" prop="categoryList">
                  <el-select
                    v-model="formData.categoryList"
                    multiple
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in categorys"
                      :key="item.code"
                      :label="item.name"
                      :value="item.code"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.isAllShop == 3 && formData.projectId">
              <el-col :span="12">
                <el-form-item label="选择交易方" prop="shopList">
                  <span v-if="!formData.shopList.length"></span>
                  <span v-else>{{ ShopList | filterShopList }}</span>
                  <el-button type="text" @click="showShops()">去选择</el-button>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.ruleType != 3" >
              <el-col :span="12">
                <el-form-item label="录入渠道" prop="consBonusOriginList">
                  <el-select
                    v-model="formData.consBonusOriginList"
                    multiple
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in enums.channelList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    ></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item label="消费场景" prop="consumeSceneList">
                  <el-select
                    v-model="formData.consumeSceneList"
                    multiple
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in enums.consumeList"
                      :key="item.desc"
                      :label="item.desc"
                      :value="item.code"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>异常值设置</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label prop="abnormalValue">
                  <template v-if="formData.ruleType == 1">
                    <span>在上面选择的交易方范围内单笔金额大于</span>
                    <el-input
                      v-model="formData.abnormalValue"
                      placeholder="请输入金额"
                      style="width: 110px"
                      class="mg-l-5 mg-r-5"
                    ></el-input>
                    <span>即判断为异常积分</span>
                  </template>
                  <template v-if="formData.ruleType == 2">
                    <span>单笔积分大于</span>
                    <el-input
                      v-model="formData.abnormalValue"
                      placeholder="请输入积分"
                      style="width: 110px"
                      class="mg-l-5 mg-r-5"
                    ></el-input>
                    <span>即判断为异常积分</span>
                  </template>
                  <template v-if="formData.ruleType == 3">
                    <span
                      >当系统中已有一笔相同交易方、相同积分，消费时间间隔</span
                    >
                    <el-input
                      v-model="formData.abnormalValue"
                      placeholder="请输入数字"
                      style="width: 110px"
                      class="mg-l-5 mg-r-5"
                    ></el-input>
                    <span
                      >分钟内，通过不同渠道录入的消费积分，即判断为异常积分</span
                    >
                  </template>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>积分处理方式</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="异常积分处理方式">
                  <el-radio-group v-model="formData.bonusRiskSetting" :disabled="riskSetting!=null&&riskSetting.parentProjectAloneSetting==0">
                    <el-radio :label="0">未配置（不单独处理）</el-radio>
                    <el-radio :label="1">消费积分积0分，其他类型积分不允许积分</el-radio>
                    <el-radio :label="2">人工审核</el-radio>
                  </el-radio-group>
                  
                </el-form-item>
              </el-col>
            </el-row>
            <el-row style="margin-top: 20px">
              <el-col :span="12">
                <el-form-item label="">
                  <el-button
                    type="primary"
                    :loading="submitLoading"
                    @click="submitForm()"
                    size="middel"
                    >提 交</el-button
                  >
                  <el-button plain size="middel" @click="cancelHandle()"
                    >取 消</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
    <select-shop
      v-show="formData.isAllShop == 3 && selectShopDisabled"
      ref="selectShopRef"
      @select-info="getSelectShop"
      :data="formData.shopList"
      :mid="formData.projectId"
      v-if="shopReady"
      showClear
    />
  </div>
</template>

<script>
import selectShop from "@/components/SelectShop";
import {
  addRiskPoint,
  getRiskPointRule,
  editRiskPoint,
  getCategory,
  getProjects,
  getRiskSetting,
} from "@/api/rules";
import { getDict } from "@/api/dict";
import { channelsEnum } from "@/utils/enum/enums";
import { isNullOrUndefined } from "util";
export default {
  name: "add",
  props: ["type"],
  components: {
    selectShop,
  },
  data() {
    return {
      submitLoading: false,
      formData: {
        level: "",
        groupId: "",
        projectId: "",
        projectName: "",
        ruleName: "",
        time: "",
        startTime: "",
        endTime: "",
        isAllShop: 1,
        categoryList: [],
        shopList: [],
        consBonusOriginList:[],
        consumeSceneList:[],
        abnormalValue: "",
        bonusRiskSetting:0,
        ruleType: 1,
      },
      rules: {
        level: [
          { required: true, message: "请选择规则层级", trigger: "change" },
        ],
        projectId: [
          { required: true, message: "请选择项目", trigger: "change" },
        ],
        ruleName: [
          { required: true, message: "请输入规则名称", trigger: "blur" },
        ],
        time: [
          {
            required: true,
            message: "请选择生效时间",
            trigger: "change",
            type: "array",
          },
        ],
        ruleType: [
          { required: true, message: "请选择规则类别", trigger: "change" },
        ],
        isAllShop: [
          { required: true, message: "请选择适用交易方", trigger: "change" },
        ],
        abnormalValue: [
          // { required: true, message: "请输入金额", trigger: "blur" },
          {
            validator: (rules, value, callback) => {
              let pattern = /^([1-9]\d*)?$/;
              if (this.formData.ruleType == 1) {
                if (value != "" && value == 0) {
                  callback(new Error("请输入大于0的金额"));
                } else if (!value) {
                  callback(new Error("请输入金额"));
                } else if (!pattern.test(value)) {
                  callback(new Error("请输入正确的金额"));
                } else if (Number(value) > 10000000) {
                  callback(new Error("最大输入10000000"));
                } else {
                  callback();
                }
              } else if (this.formData.ruleType == 2) {
                if (value != "" && value == 0) {
                  callback(new Error("请输入大于0的积分"));
                } else if (!value) {
                  callback(new Error("请输入积分"));
                } else if (!pattern.test(value)) {
                  callback(new Error("请输入正确的积分"));
                } else if (Number(value) > 10000000) {
                  callback(new Error("最大输入10000000"));
                } else {
                  callback();
                }
              } else if (this.formData.ruleType == 3) {
                if (value != "" && value == 0) {
                  callback(new Error("请输入大于0的数字"));
                } else if (!value) {
                  callback(new Error("请输入数字"));
                } else if (!pattern.test(value)) {
                  callback(new Error("请输入正确的数字"));
                } else if (Number(value) > 30) {
                  callback(new Error("最大输入30"));
                } else {
                  callback();
                }
              } else {
                callback();
              }
            },
          },
        ],
        categoryList: [
          {
            required: true,
            message: "请选择业态",
            trigger: "change",
            type: "array",
          },
        ],
        shopList: [
          {
            required: true,
            message: "请选择交易方",
            trigger: "change",
            type: "array",
          },
        ],
      },
      options: [],
      ShopList: [],
      categorys: [],
      selectShopDisabled: false,
      shopReady: false,
      riskSetting:{},
      enums: {
        channelList: [],
        consumeList: []
      },
    };
  },
  created() {
    if (this.type === "project") {
      this.formData.level = 2;
      this.formData.projectId = this.$store.getters.projectId;
      this.formData.projectName = this.$store.getters._projectInfo.projectName;
      this.getCategory();
      this.shopReady = true;
    } else {
      this.getProjects();
    }
    if (this.$route.query.id) {
      this.getMessage();
    }
    else
    {
      this.getRiskSettingLoadd();
    }
    this.buildEnum();
    this.getDict(999);
  },
  filters: {
    filterShopList(val) {
      if (val.length > 2) {
        let list = val.slice(0, 2);
        return `已选择${list.join(", ")}等${val.length}个交易方`;
      } else {
        return `已选择${val.join(", ")}`;
      }
    },
  },
  methods: {
      getDict(code){
        getDict(code)
        .then((res) => {
          if (res.bizCode == 1) {
            this.enums.consumeList = res.data.map(item => ({
              code: +item.code,
              desc: item.desc
            }));
          }
        })
        .catch((err) => {});
      },
     buildEnum() {
      if (this.enums.channelList.length == 0) {
        this.enums.channelList = channelsEnum.getList();
      }
    },
    changeLevel(val) {
      if (val == 1) {
        this.formData.projectId = "";
        this.formData.projectName = "";
        this.clearProj();
      }
    },
    changeProject(id) {
      if (!id) {
        this.clearProj();
        return false;
      }
      this.clearProj();
      this.getCategory(id);
      this.shopReady = false;
      setTimeout(() => {
        this.shopReady = true;
      });
      this.formData.projectName = this.options.find((f) => f.value == id).label;
    },
    clearProj() {
      this.formData.shopList = [];
      this.ShopList = [];
      this.categorys = [];
      this.formData.categoryList = [];
      this.formData.consBonusOriginList=[];
      this.formData.consumeSceneList=[];
      this.formData.isAllShop = 1;
    },
    getProjects() {
      getProjects({
        groupId: this.$store.getters.groupId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.options = res.data.map((m) => {
              return {
                label: m.projectName,
                value: m.id,
              };
            });
          }
        })
        .catch((err) => {});
    },
    submitForm() {
      this.$refs.formData.validate((val) => {
        if (val) {
          let formData = this.formData;
          let _data = {
            abnormalValue: Number(formData.abnormalValue),
            categoryList: formData.isAllShop == 2 ? formData.categoryList : [],
            startTime: formData.startTime,
            endTime: formData.endTime,
            isAllShop: formData.isAllShop == 1 ? 2 : 1,
            groupId: this.$store.getters.groupId,
            projectId: formData.projectId,
            projectName: formData.projectName,
            bonusRiskSetting:formData.bonusRiskSetting,
            ruleName: formData.ruleName,
            shopList: formData.isAllShop == 3 ? formData.shopList : [],
            ruleType: formData.ruleType,
            consBonusOriginList:formData.consBonusOriginList,
            consumeSceneList:formData.consumeSceneList,
          };
          if (this.$route.query.id) {
            this.editMethod(_data);
          } else {
            this.addMethod(_data);
          }
        }
      });
    },
    editMethod(_data) {
      _data.id = this.$route.query.id;
      this.submitLoading = true;
      editRiskPoint(_data)
        .then((res) => {
          this.submitLoading = false;
          if (res.bizCode == 1) {
            this.$message({
              type: "success",
              message: "提交成功",
            });
            setTimeout(() => {
              this.$router.push(this.backHandle());
            }, 500);
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.submitLoading = false;
        });
    },
    addMethod(_data) {
      this.submitLoading = true;
      addRiskPoint(_data)
        .then((res) => {
          this.submitLoading = false;
          if (res.bizCode == 1) {
            this.$message({
              type: "success",
              message: "提交成功",
            });
            setTimeout(() => {
              this.$router.push(this.backHandle());
            }, 500);
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.submitLoading = false;
        });
    },
    getSelectShop(val) {
      if (val.length) {
        this.formData.shopList = val.map((m) => m.id);
        this.ShopList = val.map((m) => m.name);
      } else {
        this.formData.shopList = [];
        this.ShopList = [];
      }
      this.selectShopDisabled = false;
    },
    showShops() {
      this.selectShopDisabled = true;
      this.$nextTick(() => {
        this.$refs.selectShopRef.show();
      });
    },
    formatTime(val) {
      if (val) {
        this.formData.startTime = val[0];
        this.formData.endTime = val[1];
      }
    },
    getMessage() {
      getRiskPointRule({
        id: this.$route.query.id,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            Object.assign(this.formData, res.data);
            this.formData.time = [res.data.startTime, res.data.endTime];
            if (!res.data.projectId) {
              this.formData.level = 1;
            } else {
              this.formData.level = 2;
              this.shopReady = true;
              if (this.type === "group") {
                this.getCategory(res.data.projectId);
              }
            }
            this.formData.isAllShop =
              res.data.isAllShop == 2
                ? 1
                : res.data.categoryList.length
                ? 2
                : 3;
            this.ShopList = res.data.shopNameList;
            this.getRiskSettingLoadd();
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {});
     
    },
    getRiskSettingLoadd(){
      const { projectId } = this.$route.query
      getRiskSetting({
        groupId: this.$store.getters.groupId,
        projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            let data = res.data || {}
            // projectId 有值且 parentProjectAloneSetting == 0 不可编辑 使用集团层配置
            this.riskSetting = data
            if(this.riskSetting!=null&&this.riskSetting.parentProjectAloneSetting==0)
            {
              this.formData.bonusRiskSetting=this.riskSetting.parentBonusRiskSetting;
            }           
          }
        })
        .catch((err) => {});
      },
    changeRuleType() {
      this.formData.abnormalValue = "";
      this.$nextTick(() => {
        this.$refs.formData.clearValidate("abnormalValue");
      });
    },
    cancelHandle() {
      // if(this.$route.query.id) {
      //   this.getMessage()
      // }else {
      //   Object.assign(this.formData, this.$options.data().formData)
      //   this.$nextTick(() => {
      //     this.$refs.formData.clearValidate()
      //   })
      // }
      this.$router.push(this.backHandle());
    },
    backHandle() {
      if (this.type === "group") {
        return `/groupriskcontrol/riskrules?orgId=${this.$store.getters.groupId}&activeName=2`;
      } else {
        return `/projectriskcontrol/riskrules?orgId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&activeName=2`;
      }
    },
    getCategory(id) {
      getCategory({
        projectId: id || this.$store.getters.projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.categorys = res.data;
          }
        })
        .catch((err) => {});
    },
  },
};
</script>

<style lang="scss">
@import "./style/index.scss";
</style>