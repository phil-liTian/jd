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
                <el-form-item label="规则层级:" prop="level">
                  <span>{{ formData.level == 1 ? "集团层" : "项目层" }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.level == 2 && type !== 'project'">
              <el-col :span="12">
                <el-form-item label="对应项目" prop="projectId">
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
                  <span>{{
                    formData.startTime + " 至 " + formData.endTime
                  }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="规则类别:" prop="ruleType">
                  <el-row
                    style="margin-bottom: 10px"
                    v-if="formData.ruleType == 1"
                  >
                    <el-col :span="5">
                      <span>单笔消费金额</span>
                    </el-col>
                    <el-col :span="19">
                      <span class="tips"
                        >单笔消费积分的消费金额超出设置值，该笔消费积分进入异常积分审核列表</span
                      >
                    </el-col>
                  </el-row>
                  <el-row
                    style="margin-bottom: 10px"
                    v-if="formData.ruleType == 2"
                  >
                    <el-col :span="4">
                      <span>单笔积分</span>
                    </el-col>
                    <el-col :span="20">
                      <span class="tips"
                        >单笔积分的积分值超出设置值，该笔积分进入异常积分审核列表</span
                      >
                    </el-col>
                  </el-row>
                  <el-row
                    style="margin-bottom: 10px"
                    v-if="formData.ruleType == 3"
                  >
                    <el-col :span="4">
                      <span>疑似重复积分</span>
                    </el-col>
                    <el-col :span="20">
                      <span class="tips"
                        >一段时间内同交易方同金额不同渠道录入的消费</span
                      >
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
            <el-row>
              <el-col :span="12">
                <el-form-item label="适用交易方:" prop="isAllShop">
                  <span v-if="formData.isAllShop == 1">全部交易方</span>
                  <span v-if="formData.isAllShop == 2">部分业态</span>
                  <span v-if="formData.isAllShop == 3">部分交易方</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.isAllShop == 2">
              <el-col :span="12">
                <el-form-item label="选择业态:" prop="categoryList">
                  <span>{{ categoryNameList | filterCategoryList }}</span>
                  <el-link
                    type="primary"
                    class="mg-l-10"
                    @click="isShowCategoryDialog = true"
                    v-if="categoryNameList.length"
                    >查看</el-link
                  >
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.isAllShop == 3">
              <el-col :span="12">
                <el-form-item label="选择交易方" prop="shopList">
                  <span v-if="!formData.shopList.length"></span>
                  <span v-else>{{ ShopList | filterShopList }}</span>
                  <el-link
                    type="primary"
                    class="mg-l-10"
                    @click="isShowShopDialog = true"
                    v-if="ShopList.length"
                    >查看</el-link
                  >
                </el-form-item>
              </el-col>
            </el-row>
             <el-row v-if="formData.ruleType != 3">
              <el-col :span="12">
                <el-form-item label="录入渠道:" prop="consBonusOriginList">
                  <span>{{ consBonusOriginNameList.join() }}</span>
                </el-form-item>
              </el-col>
            </el-row>
             <el-row v-if="formData.ruleType != 3">
              <el-col :span="12">
                <el-form-item label="消费积分渠道:" prop="consumeSceneList">
                  <span>{{ consumeSceneNameList == null || consumeSceneNameList.length == 0 ? "" : consumeSceneNameList }}</span>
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
              <el-col :span="12">
                <el-form-item label prop="abnormalValue">
                  <template v-if="formData.ruleType == 1">
                    <span>在上面选择的交易方范围内单笔金额大于</span>
                    <span>{{ formData.abnormalValue }}</span>
                    <span>即判断为异常积分</span>
                  </template>
                  <template v-if="formData.ruleType == 2">
                    <span>单笔积分大于</span>
                    <span>{{ formData.abnormalValue }}</span>
                    <span>即判断为异常积分</span>
                  </template>
                  <template v-if="formData.ruleType == 3">
                    <span
                      >当系统中已有一笔相同交易方、相同积分，消费时间间隔</span
                    >
                    <span>{{ formData.abnormalValue }}</span>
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
                <el-form-item label prop="bonusRiskSetting">
                  <template v-if="formData.bonusRiskSetting == 0">
                    <span>未配置（不单独处理）</span>                    
                  </template>
                  <template v-if="formData.bonusRiskSetting == 1">
                    <span>消费积分积0分，其他类型积分不允许积分</span>                     
                  </template>
                  <template v-if="formData.bonusRiskSetting == 2">
                    <span>人工审核</span>
                  </template>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>

    <el-dialog
      title="已选择交易方"
      :visible.sync="isShowShopDialog"
      width="700px"
    >
      <el-form ref="projectform" label-width="130px">
        <el-form-item label="已选择交易方：">
          <div class="shop-dialogcon">{{ ShopList.join() }}</div>
        </el-form-item>
      </el-form>
      <!-- <div slot="footer" class="dialog-footer">
        <el-button @click="isShowShopDialog = false" size="medium">取消</el-button>
        <el-button @click="isShowShopDialog = false" type="primary" size="medium">确 定</el-button>
      </div>-->
    </el-dialog>
    <el-dialog
      title="已选择业态"
      :visible.sync="isShowCategoryDialog"
      width="700px"
    >
      <el-form ref="projectform" label-width="130px">
        <el-form-item label="已选择业态：">
          <div class="shop-dialogcon">{{ categoryNameList.join() }}</div>
        </el-form-item>
      </el-form>
      <!-- <div slot="footer" class="dialog-footer">
        <el-button @click="isShowCategoryDialog = false" size="medium">取消</el-button>
        <el-button @click="isShowCategoryDialog = false" type="primary" size="medium">确 定</el-button>
      </div>-->
    </el-dialog>
  </div>
</template>

<script>
import selectShop from "@/components/SelectShop";
import {
  addRiskPoint,
  getRiskPointRule,
  editRiskPoint,
  getCategory,
  getRiskSetting,
} from "@/api/rules";
import { getDict } from "@/api/dict";
import { channelsEnum } from "@/utils/enum/enums";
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
        abnormalValue: "",
        ruleType: 1,
        bonusRiskSetting:0,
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
      consumeSceneNameList: [],
      riskSetting:{},
      enums: {
        channelList: []
      },
      consumeSceneList: []
    };
  },
  mounted(){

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
    }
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
     buildEnum() {
      if (this.enums.channelList.length == 0) {
        this.enums.channelList = channelsEnum.getList();
      }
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
            }
            this.formData.isAllShop =
              res.data.isAllShop == 2
                ? 1
                : res.data.categoryList.length
                ? 2
                : 3;
            this.ShopList = res.data.shopNameList || [];
            this.categoryNameList = res.data.categoryNameList || [];

            this.getRiskSettingLoadd();
            if(res.data.consBonusOriginList){
              res.data.consBonusOriginList.forEach(item=>{
                   const channel = this.enums.channelList.find(t => t.value === item);
                  if(channel){
                    this.consBonusOriginNameList.push(channel.label);
                  }
              });
            }
           

            //消费渠道
            if(res.data.consumeSceneNameList){
              this.consumeSceneNameList = res.data.consumeSceneNameList
            }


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
      this.$router.push(this.backHandle());
    },
    backHandle() {
      if (this.type === "group") {
        return `/groupriskcontrol/riskrules?orgId=${this.$store.getters.groupId}&activeName=2`;
      } else {
        return `/projectriskcontrol/riskrules?orgId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&activeName=2`;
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