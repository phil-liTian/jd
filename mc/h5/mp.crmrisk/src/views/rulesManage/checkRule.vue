<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head name="黑名单限制子规则查看" :link="backHandle()"></page-head>
      <div class="m-tabs">
        <div class="manage-main">
          <el-form :model="formData" label-width="260px" :rules="rules" ref="formData" size="large">
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>基础信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="规则层级:" prop="level">
                  <span>{{ formData.level == 1 ? '集团层' : '项目层' }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.level == 2 && type !== 'project'">
              <el-col :span="12">
                <el-form-item label="对应项目:" prop="projectId">
                  <span>{{ formData.projectName }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="规则名称:" prop="ruleName">
                  <span>{{ formData.ruleName }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="生效时间:" prop="time">
                  <span>{{ formData.startTime +' 至 '+ formData.endTime }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="规则类别:" prop="blackRuleList">
                  <el-row style="margin-bottom: 10px" v-if="formData.blackRuleList == 1">
                    <el-col :span="5">
                      <span>禁止开卡</span>
                    </el-col>
                  </el-row>
                  <el-row style="margin-bottom: 10px" v-if="formData.blackRuleList == 2">
                    <el-col :span="4">
                      <span>禁止增加积分（消费）</span>
                    </el-col>
                  </el-row>
                  <el-row style="margin-bottom: 10px" v-if="formData.blackRuleList == 3">
                    <el-col :span="4">
                      <span>禁止增加积分（其他）</span>
                    </el-col>
                  </el-row> 
                  <el-row style="margin-bottom: 10px" v-if="formData.blackRuleList == 4">
                    <el-col :span="4">
                      <span>禁止使用积分</span>
                    </el-col>
                  </el-row>
                  <el-row style="margin-bottom: 10px" v-if="formData.blackRuleList == 5">
                    <el-col :span="4">
                      <span>积分需要审核</span>
                    </el-col>
                  </el-row>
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
            <template v-if="formData.ruleType==1">
              <el-row v-if="formData.blackRuleList != 1" >
                <el-col :span="12">
                  <el-form-item label="适用项目" prop="projectList">
                    <span v-if="!isLoading">{{ formData.projectList }}</span>
                    <el-loading v-else :fullscreen="false"></el-loading>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row v-else>
                <el-col :span="12">
                  <el-form-item label="限制标记" prop="limitMark">
                    <span v-if="formData.limitMark && formData.limitMark.includes(1)">基于用户ID</span>
                    <span v-if="formData.limitMark && formData.limitMark.includes(1) && formData.limitMark.includes(2)">、</span>
                    <span v-if="formData.limitMark && formData.limitMark.includes(2)">基于手机号</span>
                  </el-form-item>
                </el-col>
              </el-row>
            </template>
            <template v-else>
              <!--项目层 且 禁止增加积分（消费）-->
              <template v-if="formData.ruleType === 2 && formData.blackRuleList === 2">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="适用交易方" prop="applyShop">
                      <span v-if="formData.applyShop == 1">全部交易方</span>
                      <span v-if="formData.applyShop == 2">部分业态</span>
                      <span v-if="formData.applyShop == 3">部分交易方</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyShop == 2">
                  <el-col :span="12">
                    <el-form-item label="选择业态:" prop="categoryList">
                      <span>{{ categoryNameList | filterCategoryList }}</span>
                      <el-link
                        type="primary"
                        class="mg-l-10"
                        @click="isShowCategoryDialog = true"
                        v-if="categoryNameList.length"
                      >查看</el-link>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyShop == 3">
                  <el-col :span="12">
                    <el-form-item label="选择交易方:" prop="shopList">
                      <span v-if="!formData.shopList.length"></span>
                      <span v-else>{{ ShopList | filterShopList }}</span>
                      <el-link
                        type="primary"
                        class="mg-l-10"
                        @click="isShowShopDialog = true"
                        v-if="ShopList.length"
                      >查看</el-link>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.ruleType != 3 && consBonusOriginNameList.length>0">
                  <el-col :span="12">
                    <el-form-item label="消费积分渠道:" prop="consBonusOriginList">
                      <span>{{ consBonusOriginNameList.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.ruleType != 3 && consumeListno.length>0">
                  <el-col :span="12">
                    <el-form-item label="消费场景:" prop="consumeListno">
                      <span>{{ consumeListno.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
              <!--项目层 且 禁止增加积分（其他）-->
              <template v-if="formData.blackRuleList == 3">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="适用范围" prop="applyRangeAddbonus">
                      <span v-if="formData.applyRangeAddbonus==1">所有非消费加积分</span>
                      <span v-if="formData.applyRangeAddbonus==2">指定积分类型</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeAddbonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分类型" prop="bonusActionList">
                      <span>{{ bonusActionListarr.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeAddbonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分场景" prop="bonusActionList">
                      <span>{{ bonusListno.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
              <!--项目层 且 禁止使用积分-->
              <template v-if="formData.blackRuleList == 4">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="适用范围" prop="applyRangeUsebonus">
                      <span v-if="formData.applyRangeUsebonus==1">所有积分类型</span>
                      <span v-if="formData.applyRangeUsebonus==2">指定积分类型</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeUsebonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分类型" prop="bonusActionList">
                      <span>{{ bonusActionListno.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeUsebonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分场景" prop="bonusActionList">
                      <span>{{ bonusListno.join() }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
              <!--项目层 且 积分需要审核-->
              <template v-if="formData.blackRuleList == 5">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="积分来源" prop="bonusSource">
                      <span v-for="(source, index) in formData.bonusSource" :key="index">
                        {{ source == 1 ? '消费积分' : (source == 2 ? '其他积分' : '') }}
                        {{ index < formData.bonusSource.length - 1 ? '、' : '' }}
                      </span>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
            </template>
            <el-row>
              <el-form-item>
                <el-button size="medium" @click="goBack">返回</el-button>
              </el-form-item>
            </el-row> 
          </el-form>
        </div>
      </div>
    </div>

    <el-dialog title="已选择交易方" :visible.sync="isShowShopDialog" width="700px">
      <el-form ref="projectform" label-width="130px">
        <el-form-item label="已选择交易方：">
          <div class="shop-dialogcon">{{ ShopList.join() }}</div>
        </el-form-item>
      </el-form>
    </el-dialog>
    <el-dialog title="已选择业态" :visible.sync="isShowCategoryDialog" width="700px">
      <el-form ref="projectform" label-width="130px">
        <el-form-item label="已选择业态：">
          <div class="shop-dialogcon">{{ categoryNameList.join() }}</div>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import selectShop from "@/components/SelectShop";
import {
  getCategory,
  getRiskSetting,
  getProjects,
} from "@/api/rules";
import { getDict } from "@/api/dict";
import { getriskblack } from "@/api/riskblack";
import { channelsEnum,addpointchannelsEnum ,usepointchannelEnum} from "@/utils/enum/enums";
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
        applyShop: 1,
        categoryList: [],
        shopList: [],
        abnormalValue: "",
        ruleType: 1,
        bonusRiskSetting:0,
        limitMark: [],
        projectList:'',
        bonusSource: [],
      },
      rules: {},
      options: [],
      ShopList: [],
      categorys: [],
      selectShopDisabled: false,
      isShowShopDialog: false,
      isShowCategoryDialog: false,
      shopReady: false,
      categoryNameList: [],
      consBonusOriginNameList:[],
      bonusActionListarr:[],
      bonusActionListno:[],
      bonusListno:[],
      consumeListno:[],
      bonusSceneListno:[],
      riskSetting:{},
      enums: {
        channelList: [],
        consumeList: [],
        bonusList: [],
        addchannelList: [],
        usechannelList: [],
      },
      isLoading: true,
    };
  },
  created() {
    if (this.type === "project") {
      this.formData.level = 2;
      this.formData.projectId = this.$store.getters.projectId;
      this.formData.projectName = this.$store.getters._projectInfo.projectName;
      this.shopReady = true;
    }
    if (this.$route.query.id) {
      this.getMessage();
    } else {
      this.getProjects();
    }
    this.getDict(999);
    this.getDictBonusScene(99);
    this.buildEnum();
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
    filterCategoryList(val) {
      if (val.length > 2) {
        let list = val.slice(0, 2);
        return `${list.join(", ")}等${val.length}个业态交易方`;
      } else {
        return `${val.join(", ")}`;
      }
    },
  },
  methods: {
    getDictBonusScene(code){
      getDict(code)
      .then((res) => {
        if (res.bizCode == 1) {
          this.enums.bonusList = res.data.map(item => ({
              code: +item.code,
              desc: item.desc
            }));
        }
      })
      .catch((err) => {});
    },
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
      if (this.enums.addchannelList.length == 0) {
        this.enums.addchannelList = addpointchannelsEnum.getList();
      }
      if (this.enums.usechannelList.length == 0) {
        this.enums.usechannelList = usepointchannelEnum.getList();
      }
    },
    formatTime(val) {
      if (val) {
        this.formData.startTime = val[0];
        this.formData.endTime = val[1];
      }
    },
    getMessage() {
      getriskblack({
        ruleId: this.$route.query.id,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            Object.assign(this.formData, res.data);
            this.formData.time = [res.data.startTime, res.data.endTime];
            if (typeof this.formData.limitMark === 'number') {
              this.formData.limitMark = [this.formData.limitMark];
            } else if (!Array.isArray(this.formData.limitMark)) {
              this.formData.limitMark = [];
            }
            if (!res.data.projectId) {
              this.formData.level = 1;
            } else {
              this.formData.level = 2;
              this.shopReady = true;
            }
            this.ShopList = res.data.shopNameList || [];
            this.categoryNameList = res.data.categoryNameList || [];

            this.getRiskSettingLoadd();

            //消费渠道
            if(res.data.cboList){
              res.data.cboList.forEach(item=>{
                   const channel = this.enums.channelList.find(t => t.value === item);
                  if(channel){
                    this.consBonusOriginNameList.push(channel.label);
                  }
              });
            }
            //消费场景
            if(res.data.consumeSceneList){
              res.data.consumeSceneList.forEach(item=>{
                  const channel = this.enums.consumeList.find(t => t.code === item);
                  if(channel){
                    this.consumeListno.push(channel.desc);
                  }
              });
            }
            
            //积分类型
            if(res.data.bonusActionList){
              //禁止增加积分（其他）
              if(res.data.blackRuleList==3){
                res.data.bonusActionList.forEach(item=>{
                  const addchannel = this.enums.addchannelList.find(t => t.value === item);
                  if(addchannel){
                    this.bonusActionListarr.push(addchannel.label);
                  }
                });
              }else if(res.data.blackRuleList==4){
                res.data.bonusActionList.forEach(item=>{
                  const usechannel = this.enums.usechannelList.find(t => t.value === item);
                  if(usechannel){
                    this.bonusActionListno.push(usechannel.label);
                  }
                });
              }
            }

            //积分场景
            if(res.data.bonusSceneList){
              //禁止增加积分（其他）
              if(res.data.blackRuleList==3){
                res.data.bonusSceneList.forEach(item=>{
                  const consume = this.enums.bonusList.find(t => +t.code === item);
                  if(consume){
                    this.bonusListno.push(consume.desc);
                  }
                });
              }else if(res.data.blackRuleList==4){
                console.log(this.enums.bonusList)
                res.data.bonusSceneList.forEach(item=>{
                  const consume = this.enums.bonusList.find(t => +t.code === item);
                  if(consume){
                    this.bonusListno.push(consume.desc);
                  }
                });
              }
            }

            // 只有在需要时才调用 getProjects
            if (this.formData.level === 1 && this.formData.projectList && Array.isArray(this.formData.projectList)) {
              this.getProjects();
            } else {
              this.isLoading = false;
            }

          } else {
            this.$message.error(res.msg);
            this.isLoading = false;
          }
        })
        .catch((err) => {
          this.isLoading = false;
        });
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

    getProjects() {
      if (!this.formData.projectList || !Array.isArray(this.formData.projectList) || this.formData.projectList.length === 0) {
        this.isLoading = false;
        return;
      }

      getProjects({
        groupId: this.$store.getters.groupId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            let arr = this.formData.projectList.map(f => {
              const project = res.data.find((m) => m.id === f);
              return project ? project.projectName : '';
            }).filter(Boolean);
            this.formData.projectList = arr.join('，');
          }
          this.isLoading = false;
        })
        .catch((err) => {
          this.isLoading = false;
        });
    },

    changeRuleType() {
      this.formData.abnormalValue = "";
      this.$nextTick(() => {
        this.$refs.formData.clearValidate("abnormalValue");
      });
    },
    cancelHandle() {
      this.$router.push(this.backHandle());
    },
    backHandle() {
      if (this.type === "group") {
        return `/groupriskcontrol/riskrules?orgId=${this.$store.getters.groupId}&activeName=3`;
      } else {
        return `/projectriskcontrol/riskrules?groupId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&activeName=3`;
      }
    },
    getCategory() {
      getCategory({
        projectId: this.$store.getters.projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.categorys = res.data;
          }
        })
        .catch((err) => {});
    },
    goBack() {
      this.$router.back();
    },
  },
};
</script>

<style lang="scss">
@import "./style/index.scss";
.shop-dialogcon {
  max-height: 350px;
  overflow-y: auto;
}
</style>