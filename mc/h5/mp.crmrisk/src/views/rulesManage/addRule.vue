<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head name="黑名单限制子规则新增" :link="backHandle()"></page-head>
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
                <el-form-item label="规则层级" prop="ruleType">
                  <el-select
                    v-model="formData.ruleType"
                    style="width: 100%"
                    :disabled="isEditMode() || type === 'project'"
                    @change="changeLevel"
                  >
                    <el-option label="集团层" :value="1"></el-option>
                    <el-option label="项目层" :value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.ruleType == 2 && type !== 'project'">
              <el-col :span="12">
                <el-form-item label="对应项目" prop="projectId">
                  <el-select
                    v-model="formData.projectId"
                    placeholder="请选择项目"
                    style="width: 100%"
                    :disabled="isEditMode()"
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
                    v-model.trim="formData.ruleName"
                    placeholder="请输入规则名称"
                    maxlength="20"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="生效时间" prop="time">
                  <!-- 编辑模式下，如果开始时间早于等于当前时间，则使用两个独立的日期选择器 -->
                  <template v-if="isEditMode() && originalStartTime && originalStartTime <= new Date()">
                    <div class="time-picker-container">
                      <!-- 开始时间选择器（禁用） -->
                      <el-date-picker
                        v-model="formData.startTime"
                        value-format="yyyy-MM-dd HH:mm:ss"
                        type="datetime"
                        placeholder="开始日期"
                        style="width: 47%"
                        :disabled="true"
                        :editable="false"
                      ></el-date-picker>
                      <span class="time-separator">至</span>
                      <!-- 结束时间选择器（可用） -->
                      <el-date-picker
                        v-model="formData.endTime"
                        value-format="yyyy-MM-dd HH:mm:ss"
                        type="datetime"
                        placeholder="结束日期"
                        style="width: 47%"
                        :picker-options="endTimePickerOptions"
                        @change="formatEndTime"
                      ></el-date-picker>
                    </div>
                  </template>
                  <!-- 其他情况使用日期范围选择器 -->
                  <template v-else>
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
                      :picker-options="pickerOptions"
                      @focus="handleDatePickerFocus"
                    ></el-date-picker>
                  </template>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="规则类别" prop="blackRuleList">
                  <el-radio-group v-model="formData.blackRuleList" :disabled="isReadOnly" @change="changeRuleType">
                    <el-row v-if="(type == 'group' && formData.ruleType==1) || formData.ruleType==1">
                      <el-col :span="4">
                        <el-radio :label="1" :disabled="existingBlackRules.includes(1)">禁止开卡</el-radio>
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col :span="4">
                        <el-radio :label="2" :disabled="(existingBlackRules.includes(2) && formData.blackRuleList!=2)">禁止增加积分（消费）</el-radio>
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col :span="4">
                        <el-radio :label="3" :disabled="(existingBlackRules.includes(3) && formData.blackRuleList!=3)">禁止增加积分（其他）</el-radio>
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col :span="4">
                        <el-radio :label="4" :disabled="(existingBlackRules.includes(4) && formData.blackRuleList!=4)">禁止使用积分</el-radio>
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col :span="4">
                        <el-radio :label="5" :disabled="(existingBlackRules.includes(5) && formData.blackRuleList!=5)">积分需要审核</el-radio>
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
            <template v-if="formData.ruleType==1">
              <el-row v-if="formData.blackRuleList != 1" >
                <el-col :span="12">
                  <el-form-item label="适用项目" prop="projectList">
                    <el-select
                      v-model="formData.projectList"
                      multiple
                      placeholder="请选择"
                      style="width: 100%"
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
              <el-row v-else>
                <el-col :span="12">
                  <el-form-item label="限制标记" prop="limitMark">
                    <el-checkbox-group v-model="formData.limitMark">
                      <el-checkbox :label="1">基于用户ID</el-checkbox>
                      <el-checkbox :label="2">基于手机号</el-checkbox>
                    </el-checkbox-group>
                    <div class="tips">同时勾选时，任一条黑名单数据中任一条件命中则不支持新开卡</div>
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
                      <el-radio-group v-model="formData.applyShop">
                        <el-radio :label="1">全部交易方</el-radio>
                        <el-radio :label="2" v-if="formData.ruleType == 2 && formData.projectId">部分业态</el-radio>
                        <el-radio :label="3" v-if="formData.ruleType == 2 && formData.projectId">部分交易方</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyShop == 2">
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
                <el-row v-if="formData.applyShop == 3">
                  <el-col :span="12">
                    <el-form-item label="选择交易方" prop="shopList">
                      <span v-if="!formData.shopList.length"></span>
                      <span v-else>{{ ShopList | filterShopList }}</span>
                      <el-button type="text" @click="showShops()">去选择</el-button>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="录入渠道" prop="cboList">
                      <el-select
                        v-model="formData.cboList"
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
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="12">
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
              </template>
              <!--项目层 且 禁止增加积分（其他）-->
              <template v-if="formData.blackRuleList == 3">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="适用范围" prop="applyRangeAddbonus">
                      <el-radio-group v-model="formData.applyRangeAddbonus">
                        <el-radio :label="1">所有非消费加积分</el-radio>
                        <el-radio :label="2">指定积分类型</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeAddbonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分类型" prop="bonusActionList">
                      <el-select
                        v-model="formData.bonusActionList"
                        multiple
                        placeholder="请选择"
                        style="width: 100%"
                      >
                        <el-option
                          v-for="item in enums.addchannelList"
                          :key="item.value"
                          :label="item.label"
                          :value="item.value"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeAddbonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分场景" prop="bonusSceneList">
                      <el-select
                        v-model="formData.bonusSceneList"
                        multiple
                        placeholder="请选择"
                        style="width: 100%"
                      >
                        <el-option
                          v-for="item in enums.bonusList"
                          :key="item.desc"
                          :label="item.desc"
                          :value="item.code"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
              <!--项目层 且 禁止使用积分-->
              <template v-if="formData.blackRuleList == 4">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="适用范围" prop="applyRangeUsebonus">
                      <el-radio-group v-model="formData.applyRangeUsebonus" :disabled="isReadOnly && formData.blackRuleList !== 4">
                        <el-radio :label="1">所有积分类型</el-radio>
                        <el-radio :label="2">指定积分类型</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeUsebonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分类型" prop="bonusActionList">
                      <el-select
                        v-model="formData.bonusActionList"
                        multiple
                        placeholder="请选择"
                        style="width: 100%"
                      >
                        <el-option
                          v-for="item in enums.usechannelList"
                          :key="item.value"
                          :label="item.label"
                          :value="item.value"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row v-if="formData.applyRangeUsebonus==2">
                  <el-col :span="12">
                    <el-form-item label="积分场景" prop="bonusSceneList">
                      <el-select
                        v-model="formData.bonusSceneList"
                        multiple
                        placeholder="请选择"
                        style="width: 100%"
                      >
                        <el-option
                          v-for="item in enums.bonusList"
                          :key="item.desc"
                          :label="item.desc"
                          :value="item.code"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
              <!--项目层 且 积分需要审核-->
              <template v-if="formData.blackRuleList == 5">
                <el-row>
                  <el-col :span="12">
                    <el-form-item label="积分来源" prop="bonusSource">
                      <el-checkbox-group v-model="formData.bonusSource">
                        <el-checkbox :label="1">消费积分</el-checkbox>
                        <el-checkbox :label="2">其他积分</el-checkbox>
                      </el-checkbox-group>
                    </el-form-item>
                  </el-col>
                </el-row>
              </template>
            </template>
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
      v-show="formData.applyShop == 3 && selectShopDisabled"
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
  getRiskPointRule,
  getProjects,
  getRiskSetting,
  getCategory,
} from "@/api/rules";
import {
  saveriskblacklist,
  getriskblack,
} from "@/api/riskblack";
import { getDict } from "@/api/dict";
import { channelsEnum,addpointchannelsEnum,usepointchannelEnum } from "@/utils/enum/enums";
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
        createrType: 1,
        groupId: "",
        projectId: "",
        projectName: "",
        ruleName: "",
        time: "",
        startTime: "",
        endTime: "",
        bonusRiskSetting:0,
        ruleType: 1,
        limitMark: [],
        blackRuleList:null,
        applyShop: 1,
        categoryList: [],
        shopList: [],
        applyRangeAddbonus:1,
        applyRangeUsebonus: 1,
        bonusActionList:[],
        bonusSceneList:[],
        bonusSource:[],
        cboList: [], // 确保初始化为空数组
        consumeSceneList: [],
      },
      rules: {
        ruleType: [
          { required: true, message: "请选择规则层级", trigger: "change" }
        ],
        ruleName: [
          { required: true, message: "请输入规则名称", trigger: "blur" },
          { min: 1, max: 20, message: "长度在 1 到 20 个字符", trigger: "blur" }
        ],
        time: [
          { required: true, message: "请选择生效时间", trigger: "change" }
        ],
        blackRuleList: [
          { required: true, message: "请选择规则类别", trigger: "change" },
        ],
        projectList: [
          { required: true, message: "请选择适用项目", trigger: "change" },
        ],
        limitMark: [{ required: true, message: "请选择限制标记", trigger: "change" }],
        applyShop: [
          { required: true, message: "请选择适用交易方", trigger: "change" },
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
        applyRangeAddbonus: [
          { required: true, message: "请选择适用范围", trigger: "change" },
        ],
        bonusActionList: [
          {
            required: true,
            message: "请选择积分类型",
            trigger: "change",
            type: "array",
          },
        ],
        bonusSceneList: [
          {
            required: false,
            message: "请选择积分场景",
            trigger: "change",
            type: "array",
          },
        ],
        bonusSource: [{ required: true, message: "请选择积分来源", trigger: "change" }],
      },
      options: [],
      selectShopDisabled: false,
      shopReady: false,
      riskSetting:{},
      ShopList: [],
      categorys: [],
      isShowCategoryDialog: false,
      shopReady: false,
      categoryNameList: [],
      existingBlackRules: [], // 新增：用于存储已存在的规则类别
      enums: {
        channelList: [],
        consumeList: [],
        bonusList: [],
        addchannelList: [],
        usechannelList: [],
      },
      pickerOptions: {
        disabledDate: function(time) {
          // 默认情况下，禁用早于当前时间的日期
          const now = new Date();
          
          // 如果是编辑模式且原始开始时间早于等于当前时间，则禁用所有日期（不允许修改开始时间）
          if (this.isEditMode && this.originalStartTime && this.originalStartTime <= now) {
            return true;
          }
          
          // 否则，只禁用早于当前时间的日期
          return time.getTime() < now.getTime();
        },
        shortcuts: [
          {
            text: '今天',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setHours(23, 59, 59);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一周',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 7);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一个月',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 30);
              picker.$emit('pick', [now, end]);
            }
          }
        ]
      },
      // 添加结束时间选择器的配置
      endTimePickerOptions: {
        disabledDate: (time) => {
          // 结束时间不能早于开始时间
          if (this.originalStartTime) {
            return time.getTime() < this.originalStartTime.getTime();
          }
          return false;
        },
        shortcuts: [
          {
            text: '今天结束',
            onClick(picker) {
              const end = new Date();
              end.setHours(23, 59, 59);
              picker.$emit('pick', end);
            }
          },
          {
            text: '一周后',
            onClick(picker) {
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 7);
              picker.$emit('pick', end);
            }
          },
          {
            text: '一个月后',
            onClick(picker) {
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 30);
              picker.$emit('pick', end);
            }
          }
        ]
      },
      currentDateTime: new Date(),
      originalStartTime: null, // 用于存储编辑模式下的原始开始时间
    };
  },
  computed: {
    shouldShowApplyShop() {
      return this.formData.ruleType === 2 && this.formData.blackRuleList === 2;
    },
    isReadOnly() {
      return this.isEditMode() && this.formData.blackRuleList;
    }
  },
  created() {
    if (this.type === "project") {
      this.formData.ruleType = 2;
      this.formData.projectId = this.$store.getters.projectId;
      this.formData.projectName = this.$store.getters._projectInfo.projectName;
      this.checkAndGetCategory();
      this.shopReady = true;
    } else {
      this.getProjects();
    }
    if (this.$route.query.id) {
      this.getrisksetting();
    } else {
      this.getRiskSettingLoadd();
      this.checkAndGetCategory();
    }
    this.getDict(999);
    this.getDictBonusScene(99);
    this.buildEnum();
    this.updateCurrentDateTime();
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
  watch: {
    'formData.createrType': 'updateFormRules',
    'formData.blackRuleList': 'updateFormRules',
    'formData.applyShop': 'updateFormRules',
    'formData.applyRangeAddbonus': 'updateFormRules',
    'formData.applyRangeUsebonus':'updateFormRules',
    'formData.projectId': 'checkAndGetCategory',
  },
methods: {
    changeRuleType(){
      this.formData.bonusActionList=[];
    },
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
    // 判断是否处于编辑模式
    isEditMode() {
      return !!this.$route.query.id;
    },
    updateCurrentDateTime() {
      this.currentDateTime = new Date();
    },
    
    handleDatePickerFocus() {
      // 更新当前时间，确保使用最新的时间作为限制
      this.updateCurrentDateTime();
      
      // 更新日期选择器配置
      this.updateDatePickerConfig();
      
      // 动态更新 pickerOptions
      this.pickerOptions = {
        ...this.pickerOptions,
        disabledDate: (time) => {
          return time.getTime() < this.currentDateTime.getTime();
        }
      };
    },
    
    // 修改原有的 formatTime 方法
    formatTime(val) {
      if (val) {
        const now = new Date();
        const isEdit = this.isEditMode();
        
        // 如果是编辑模式且原始开始时间存在
        if (isEdit && this.originalStartTime) {
          let startTime = new Date(val[0]);
          let endTime = new Date(val[1]);
          
          // 如果原始开始时间早于等于当前时间，则不允许修改开始时间
          if (this.originalStartTime <= now) {
            // 强制使用原始开始时间
            startTime = this.originalStartTime;
            
            // 如果结束时间早于开始时间，则调整结束时间
            if (endTime < startTime) {
              endTime = new Date(startTime.getTime());
              endTime.setHours(23, 59, 59);
            }
            
            this.formData.startTime = this.formatDateTime(startTime);
            this.formData.endTime = this.formatDateTime(endTime);
            this.formData.time = [this.formData.startTime, this.formData.endTime];
          } else {
            // 如果原始开始时间晚于当前时间，则允许修改开始和结束时间
            // 但仍需确保开始时间不早于当前时间
            if (startTime < now) {
              startTime = now;
            }
            
            // 如果结束时间早于开始时间，则调整结束时间
            if (endTime < startTime) {
              endTime = new Date(startTime.getTime());
              endTime.setHours(23, 59, 59);
            }
            
            this.formData.startTime = this.formatDateTime(startTime);
            this.formData.endTime = this.formatDateTime(endTime);
            this.formData.time = [this.formData.startTime, this.formData.endTime];
          }
        } else {
          // 非编辑模式，使用默认逻辑
          let startTime = new Date(val[0]);
          let endTime = new Date(val[1]);
          
          // 如果开始时间早于当前时间，则设置为当前时间
          if (startTime < now) {
            startTime = now;
          }
          
          // 如果结束时间早于开始时间，则调整结束时间
          if (endTime < startTime) {
            endTime = new Date(startTime.getTime());
            endTime.setHours(23, 59, 59);
          }
          
          this.formData.startTime = this.formatDateTime(startTime);
          this.formData.endTime = this.formatDateTime(endTime);
          this.formData.time = [this.formData.startTime, this.formData.endTime];
        }
      }
    },
    
    // 添加辅助方法
    formatDateTime(date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      const hours = date.getHours().toString().padStart(2, '0');
      const minutes = date.getMinutes().toString().padStart(2, '0');
      const seconds = date.getSeconds().toString().padStart(2, '0');
      
      return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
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
    getrisksetting() {
      getriskblack({
        ruleId: this.$route.query.id,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            // 只在编辑模式下设置blackRuleList
            const blackRuleList = res.data.blackRuleList;
            Object.assign(this.formData, res.data);
            if (this.isEditMode()) {
              this.formData.blackRuleList = blackRuleList;
              if (this.formData.blackRuleList === 4) {
                this.formData.applyRangeUsebonus = res.data.applyRangeUsebonus || 1;
              }
            }
            
            // 设置开始和结束时间
            this.formData.startTime = res.data.startTime;
            this.formData.endTime = res.data.endTime;
            this.formData.time = [res.data.startTime, res.data.endTime];
            
            // 保存原始开始时间用于后续判断
            this.originalStartTime = new Date(res.data.startTime);
            
            if (!res.data.projectId) {
              this.formData.level = 1;
            } else {
              this.formData.level = 2;
              this.shopReady = true;
            }
            this.ShopList = res.data.shopNameList || [];
            this.categoryNameList = res.data.categoryNameList || [];

            // 在编辑模式下不调用getRiskSettingLoadd
            if (!this.isEditMode()) {
              this.getRiskSettingLoadd();
            }
            
            // 更新时间选择器配置
            this.updateDatePickerConfig();
            
            // 如果开始时间早于等于当前时间，提示用户
            const now = new Date();
            if (this.originalStartTime <= now) {
              // this.$message.info('开始时间早于当前系统时间，只能修改结束时间');
            }

          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {});
    },

    updateDatePickerConfig() {
      const now = new Date();
      const isEdit = this.isEditMode();
      
      // 如果是编辑模式且原始开始时间存在
      if (isEdit && this.originalStartTime) {
        // 如果原始开始时间早于等于当前时间，则不允许修改开始时间
        if (this.originalStartTime <= now) {
          // 创建一个自定义的日期选择器配置
          this.pickerOptions = {
            ...this.pickerOptions,
            firstDayOfWeek: 7,
            onPick: ({ maxDate, minDate }) => {
              // 如果用户尝试选择开始日期，则恢复为原始开始时间
              if (!maxDate) {
                this.$nextTick(() => {
                  this.formData.time = [this.formData.startTime, this.formData.time[1]];
                });
              }
            },
            disabledDate: (time) => {
              // 对于结束时间，只禁用早于原始开始时间的日期
              return time.getTime() < this.originalStartTime.getTime();
            }
          };
        } else {
          // 如果原始开始时间晚于当前时间，则允许修改开始和结束时间
          this.pickerOptions = {
            ...this.pickerOptions,
            disabledDate: (time) => {
              return time.getTime() < now.getTime();
            }
          };
        }
      } else {
        // 非编辑模式，使用默认配置
        this.pickerOptions = {
          ...this.pickerOptions,
          disabledDate: (time) => {
            return time.getTime() < now.getTime();
          }
        };
      }
    },

    checkAndGetCategory() {
      if (this.shouldGetCategory()) {
        this.getCategory();
      } else {
        this.categorys = []; // 清空业态数据
      }
    },
    shouldShowApplyShopComponent() {
      return this.formData.ruleType === 2;
    },

    shouldGetCategory() {
      return this.formData.ruleType === 2 && this.formData.projectId;
    },

    changeLevel(val) {
      if (this.isEditMode()) {
        return; // 在编辑模式下，不执行任何操作
      }
      // 原有的 changeLevel 逻辑
      if (val == 1) {
        this.formData.projectId = "";
        this.formData.projectName = "";
        this.clearProj();
        this.getGroupLevelBlackRules().then(() => {
          this.updateFormRules();
          this.$forceUpdate();
        });
      } else if (val == 2) {
        this.formData.applyShop = 1;
        this.formData.applyRangeAddbonus = 1;
        this.formData.bonusSource = [1, 2];
        this.formData.blackRuleList = null;
      }
      this.checkAndGetCategory();
      this.updateFormRules();
    },

    getGroupLevelBlackRules() {
      const groupId = this.$store.getters.groupId;
      return getRiskSetting({ groupId })
        .then((res) => {
          if (res.bizCode == 1) {
            this.existingBlackRules = res.data.blackRuleList || [];
            console.log('Updated existingBlackRules for group level:', this.existingBlackRules);
          }
        })
        .catch((err) => {
          console.error('获取集团层级风险设置失败', err);
        });
    },

    getProjectLevelBlackRules() {
      const groupId = this.$store.getters.groupId;
      const projectId = this.formData.projectId;
      if (projectId) {
        return Promise.all([
          getRiskSetting({ groupId }),
          getRiskSetting({ groupId, projectId })
        ]).then(([groupRes, projectRes]) => {
          if (groupRes.bizCode == 1 && projectRes.bizCode == 1) {
            const groupBlackRuleList = groupRes.data.blackRuleList || [];
            const projectBlackRuleList = projectRes.data.blackRuleList || [];
            this.existingBlackRules = [...new Set([...groupBlackRuleList, ...projectBlackRuleList])];
            console.log('Updated existingBlackRules for project level:', this.existingBlackRules);
          }
        }).catch((err) => {
          console.error('获取项目层级风险设置失败', err);
        });
      } else {
        return Promise.resolve(); // 如果没有projectId，返回一个已解决的Promise
      }
    },


    changeProject(id) {
      if (this.isEditMode()) {
        return; // 在编辑模式下，不执行任何操作
      }
      // 原有的 changeProject 逻辑
      if (!id) {
        this.clearProj();
        return false;
      }
      this.clearProj();
      this.shopReady = false;
      setTimeout(() => {
        this.shopReady = true;
      });
      this.formData.projectName = this.options.find((f) => f.value == id).label;
      this.checkAndGetCategory();
      
      if (this.formData.ruleType === 2) {
        this.getProjectLevelBlackRules().then(() => {
          this.updateFormRules();
          this.$forceUpdate();
        });
      }
    },
    
    clearProj() {
      this.formData.shopList = [];
      this.ShopList = [];
      this.categorys = [];
      this.formData.categoryList = [];
      this.formData.consBonusOriginList = [];
      this.formData.bonusActionList = [];
      this.formData.cboList = [];
      this.formData.applyShop = 1;
      // 清除规则类别的选择
      this.formData.blackRuleList = null; // 或者使用 0，取决于您的初始值设置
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
          // 在提交之前进行额外的验证
          if (!this.validateBlackRuleList()) {
            return;
          }
          let _data = {
            startTime: formData.startTime,
            endTime: formData.endTime,
            groupId: this.$store.getters.groupId,
            projectId: formData.projectId,
            projectName: formData.projectName,
            ruleName: formData.ruleName,
            createrType: this.$store.getters.projectId?2:1, //创建方是从集团新增的就始终是集团
            blackRuleList: formData.blackRuleList,
            limitMark:formData.limitMark,
            ruleType: formData.ruleType, 
            projectList:formData.projectList,
            applyShop: formData.applyShop == 1 ? 2 : 1,
            shopList: formData.applyShop == 3 ? this.formData.shopList : [],
            consBonusOriginList:formData.consBonusOriginList,
            categoryList: formData.applyShop == 2 ? formData.categoryList : [],
            applyRangeAddbonus:formData.applyRangeAddbonus,
            applyRangeUsebonus:formData.applyRangeUsebonus,
            applyShop:formData.applyShop,
            bonusSource:formData.bonusSource,
            cboList:formData.cboList,
            consumeSceneList:formData.consumeSceneList,
            bonusSceneList:formData.bonusSceneList,
            bonusActionList:formData.bonusActionList,
            ruleId: this.$route.query.id,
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
      saveriskblacklist(_data)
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
      saveriskblacklist(_data)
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
      
      // 添加这一行来触发表单规则的更新
      this.updateFormRules();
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
    getRiskSettingLoadd() {
      // 如果是编辑模式，不执行此方法
      if (this.isEditMode()) {
        return;
      }
      
      const { projectId } = this.$route.query;
      const groupId = this.$store.getters.groupId;

      // 定义一个函数来处理 API 调用
      const fetchRiskSetting = (params) => {
        return getRiskSetting(params)
          .then((res) => {
            if (res.bizCode == 1) {
              let data = res.data || {};
              return data.blackRuleList || [];
            }
            return [];
          })
          .catch((err) => {
            console.error('获取风险设置失败', err);
            return [];
          });
      };

      // 根据 type 决定如何调用 API
      if (this.type === 'group') {
        // 集团层级，只调用一次 API
        fetchRiskSetting({ groupId })
          .then(blackRuleList => {
            this.existingBlackRules = blackRuleList;
          });
      } else if (this.type === 'project') {
        // 项目层级，调用两次 API
        Promise.all([
          fetchRiskSetting({ groupId }),
          fetchRiskSetting({ groupId, projectId })
        ]).then(([groupBlackRuleList, projectBlackRuleList]) => {
          // 合并两次调用的结果，去重
          this.existingBlackRules = [...new Set([...groupBlackRuleList, ...projectBlackRuleList])];
          console.log('this.existingBlackRules', this.existingBlackRules);
        });
      }

      // 处理 parentProjectAloneSetting 和 parentBonusRiskSetting
      getRiskSetting({ groupId, projectId })
        .then((res) => {
          if (res.bizCode == 1) {
            let data = res.data || {};
            this.riskSetting = data;
            if (this.riskSetting != null && this.riskSetting.parentProjectAloneSetting == 0) {
              this.formData.bonusRiskSetting = this.riskSetting.parentBonusRiskSetting;
            }
          }
        })
        .catch((err) => {
          console.error('获取风险设置失败', err);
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
      console.log('获取业态数据', this.formData.projectId);
      if (this.shouldGetCategory()) {
        getCategory({
          projectId: this.formData.projectId,
        })
          .then((res) => {
            console.log('业态数据响应', res);
            if (res.bizCode == 1) {
              this.categorys = res.data;
            } else {
              this.$message.error('获取业态数据失败：' + res.msg);
            }
          })
          .catch((err) => {
            console.error('获取业态数据错误', err);
            this.$message.error('获取业态数据出错');
          });
      } else {
        console.log('不满足调用业态接口的条件');
        this.categorys = []; // 清空业态数据
      }
    },

    updateFormRules() {
      // 重置所有规则
      this.rules = {
        ruleType: [
          { required: true, message: "请选择规则层级", trigger: "change" }
        ],
        blackRuleList: [
          { required: true, message: "请选择规则类别", trigger: "change" },
        ],
        time: [
          { required: true, message: "请选择生效时间", trigger: "change" }
        ],
        ruleName: [
          { required: true, message: "请输入规则名称", trigger: "blur" },
          { min: 1, max: 20, message: "长度在 1 到 20 个字符", trigger: "blur" }
        ],
        projectList: [
          { required: true, message: "请选择适用项目", trigger: "change" },
        ],
      };
      
      this.$set(this.rules, 'blackRuleList', [
        { required: true, message: "请选择规则类别", trigger: "change" },
      ]);

      if (this.formData.ruleType === 1) { // 集团层
        if (this.formData.blackRuleList === 1) {
          this.$set(this.rules, 'limitMark', [{ required: true, message: "请选择限制标记", trigger: "change" }]);
        } else {
          this.$set(this.rules, 'projectList', [{ required: true, message: "请选择适用项目", trigger: "change" }]);
        }
      } else if (this.formData.ruleType === 2) { // 项目层
          // 添加对应项目的必填规则
          this.$set(this.rules, 'projectId', [{ required: true, message: "请选择对应项目", trigger: "change" }]);
          this.$set(this.rules, 'applyShop', [{ required: true, message: "请选择适用交易方", trigger: "change" }]);
          if (this.formData.applyShop === 2) {
            this.$set(this.rules, 'categoryList', [{ required: true, message: "请选择业态", trigger: "change", type: "array" }]);
            // 移除 shopList 的验证规则
            this.$delete(this.rules, 'shopList');
          } else if (this.formData.applyShop === 3) {
            this.$set(this.rules, 'shopList', [{ required: true, message: "请选择交易方", trigger: "change", type: "array" }]);
            // 移除 categoryList 的验证规则
            this.$delete(this.rules, 'categoryList');
          } else {
            // 如果 applyShop 为 1（全部交易方），移除 categoryList 和 shopList 的验证规则
            this.$delete(this.rules, 'categoryList');
            this.$delete(this.rules, 'shopList');
          }
          if (this.formData.blackRuleList === 3) {
            this.$set(this.rules, 'applyRangeAddbonus', [{ required: true, message: "请选择适用范围", trigger: "change" }]);
            if (this.formData.applyRangeAddbonus === 2) {
              this.$set(this.rules, 'bonusActionList', [{ required: true, message: "请选择积分类型", trigger: "change", type: "array" }]);
              this.$set(this.rules, 'bonusSceneList', [{ required: false, message: "请选择积分场景", trigger: "change", type: "array" }]);
            }
          } else if (this.formData.blackRuleList === 4) {
            this.$set(this.rules, 'applyRangeUsebonus', [{ required: true, message: "请选择适用范围", trigger: "change" }]);
            if (this.formData.applyRangeUsebonus === 2) {
              this.$set(this.rules, 'bonusActionList', [{ required: true, message: "请选择积分类型", trigger: "change", type: "array" }]);
              this.$set(this.rules, 'bonusSceneList', [{ required: false, message: "请选择积分场景", trigger: "change", type: "array" }]);
            }
          } else if (this.formData.blackRuleList === 5) {
            this.$set(this.rules, 'bonusSource', [{ required: true, message: "请选择积分来源", trigger: "change" }])
          }
      }
      

      if (this.shouldShowApplyShop) {
        this.$set(this.rules, 'applyShop', [{ required: true, message: "请选择适用交易方", trigger: "change" }]);
        if (this.formData.applyShop === 2) {
          this.$set(this.rules, 'categoryList', [{ required: true, message: "请选择业态", trigger: "change", type: "array" }]);
        } else if (this.formData.applyShop === 3) {
          this.$set(this.rules, 'shopList', [{ required: true, message: "请选择交易方", trigger: "change", type: "array" }]);
        }
      } else {
        this.$delete(this.rules, 'applyShop');
        this.$delete(this.rules, 'categoryList');
        this.$delete(this.rules, 'shopList');
      }

      // 强制重新验证表单
      this.$nextTick(() => {
        if (this.$refs.formData) {
          this.$refs.formData.clearValidate();
          this.$refs.formData.validate(() => {});
        }
      });
    },

    validateBlackRuleList() {
      const { blackRuleList, ruleType, projectList, limitMark, applyShop, categoryList, shopList, applyRangeAddbonus, bonusActionList, bonusSource } = this.formData;
      console.log('Validating with:', { blackRuleList, ruleType, projectList, limitMark, applyShop, categoryList, shopList, applyRangeAddbonus, bonusActionList, bonusSource });

      // 将可能的字符串转换为数字
      const blackRuleListNum = Number(blackRuleList);
      const ruleTypeNum = Number(ruleType);
      const applyShopNum = Number(applyShop);
      const applyRangeAddbonusNum = Number(applyRangeAddbonus);

      if (ruleTypeNum === 1) { // 集团层
        if (blackRuleListNum === 1) {
          if (limitMark.length === 0) {
            this.$message.error('请选择限制标记');
            return false;
          }
        } else if (!projectList || projectList.length === 0) {
          this.$message.error('请选择适用项目');
          return false;
        }
      } else if (ruleTypeNum === 2) { // 项目层
        if (blackRuleListNum === 2) {
          if (applyShopNum === 2 && (!categoryList || categoryList.length === 0)) {
            this.$message.error('请选择业态');
            return false;
          } else if (applyShopNum === 3 && (!shopList || shopList.length === 0)) {
            this.$message.error('请选择交易方');
            return false;
          }
        } else if ((blackRuleListNum === 3 || blackRuleListNum === 4) && applyRangeAddbonusNum === 2 && (!bonusActionList || bonusActionList.length === 0)) {
          this.$message.error('请选择积分类型');
          return false;
        } else if (blackRuleListNum === 5 && (!bonusSource || bonusSource.length === 0)) {
          this.$message.error('请选择积分来源');
          return false;
        }
      }

      return true;
    },

    formatEndTime(val) {
      if (val) {
        let endTime = new Date(val);
        
        // 确保结束时间不早于开始时间
        if (this.originalStartTime && endTime < this.originalStartTime) {
          endTime = new Date(this.originalStartTime);
          endTime.setHours(23, 59, 59);
          this.$message.warning('结束时间不能早于开始时间，已自动调整');
        }
        
        this.formData.endTime = this.formatDateTime(endTime);
        // 同步更新 time 数组，以保持数据一致性
        this.formData.time = [this.formData.startTime, this.formData.endTime];
      }
    },
  }
};
</script>

<style lang="scss">
@import "./style/index.scss";
.el-radio-group{
  line-height:inherit;
  margin-top:5px;
}
.tips{
  color:#999;
}
.time-picker-container {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
}
.time-separator {
  margin: 0 5px;
}
</style>