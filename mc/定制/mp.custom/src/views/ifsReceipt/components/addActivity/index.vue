<template>
  <div>
    <el-dialog
      class="el-dialog__addactivity"
      :title="title === 'add' ? '创建活动' : '编辑活动'"
      :visible.sync="value"
      width="800px"
      :before-close="onCancel"
      destroy-on-close
      :close-on-click-modal="false"
    >
      <el-form label-position="right" label-width="auto" :model="form" :rules="rules" ref="addRef">
        <el-form-item label="申请编号：" prop="applicationNumber">
          <el-input
            v-model="form.applicationNumber"
            :maxlength="50"
            show-word-limit
            style="width: 350px;"
          ></el-input>
        </el-form-item>
        <el-form-item label="活动名称：" prop="activityName">
          <el-input
            v-model="form.activityName"
            :maxlength="100"
            show-word-limit
            style="width: 350px;"
          ></el-input>
        </el-form-item>
        <el-form-item label="活动分类：" prop="classifyId">
          <el-select v-model="form.classifyId" style="width: 350px;">
            <el-option
              v-for="(item, index) in activityClassOptions"
              :key="index"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="有效期：" prop="datetimerange">
          <el-date-picker
            type="datetimerange"
            range-separator="~"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            value-format="yyyy-MM-dd HH:mm:ss"
            format="yyyy-MM-dd HH:mm:ss"
            v-model="effectiveTimeRange"
            :default-time="['00:00:00', '23:59:59']"
            style="width: 350px;"
          >
          </el-date-picker>
        </el-form-item>
        <el-form-item label="活动条件：" prop="">
          <Condition
            v-if="form.sendEventConditionGroup"
            ref="conditionRef"
            :operator.sync="form.sendEventConditionGroup.operator"
            :conditions.sync="form.sendEventConditionGroup.conditions"
            :prop-conditions="condition.userConditionProps"
            :prop-operators="condition.valTypeOperators"
            :prop-datevals="condition.valTypeDate"
            sendEvent="ConsumeBonus"
            :disabled="false"
          ></Condition>
        </el-form-item>
        <el-form-item label="活动限制：">
          <div>
            <div class="form-item-flex" style="margin-bottom: 20px;">
              单次最多录入
              <el-form-item prop="receiptCountLimit" style="margin-bottom: 0;">
                <el-input
                  v-model="form.receiptCountLimit"
                  style="width: 100px;"
                  clearable
                  :maxlength="8"
                ></el-input>
              </el-form-item>
              张消费小票
            </div>
            <div style="margin-bottom: 20px;">
              单次若提交多张小票，则消费时间  &nbsp;
              <el-select v-model="form.consumptionTimeLimit" filterable placeholder="请选择" :option="activeRestrictionList" style="width: 340px;">
                <el-option
                  v-for="item in activeRestrictionList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option>
              </el-select>
            </div>
            <div class="form-item-flex" style="margin-bottom: 20px;">
              单张小票营销金额不超过
              <el-form-item prop="marketingAmount" style="margin-bottom: 0;">
                <el-input v-model="form.marketingAmount" style="width: 100px;" clearable></el-input>
              </el-form-item>

              元
              <el-popover placement="bottom" title="" width="350" trigger="hover">
                <div>
                  <div>1）活动条件中新增「营销金额」配置项，非必填</div>
                  <div>
                    2）适用于消费每满活动，举例：单张小票营销金额设置为不超过10000元，用户实际小票金额如果是12500元，则系统按10000元计算营销奖励。
                  </div>
                </div>
                <i
                  slot="reference"
                  class="el-icon-question"
                  style="color: #ccc; font-size: 16px;"
                ></i>
              </el-popover>
            </div>
            <div class="form-item-flex" style="margin-bottom: 20px;">
              每个店铺
              <el-select v-model="form.limitType" style="width: 100px;">
                <el-option
                  v-for="(item, index) in typeOptions"
                  :key="index"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option>
              </el-select>
              总共可营销
              <el-form-item style="margin-bottom: 0;" prop="limitPerStore">
                <el-input v-model="form.limitPerStore" style="width: 100px;" clearable></el-input>
              </el-form-item>
              次
              <el-popover
                placement="bottom"
                title=""
                width="200"
                trigger="hover"
                content="单店铺营销次数限制，0表示不限制"
              >
                <i
                  slot="reference"
                  class="el-icon-question"
                  style="color: #ccc; font-size: 16px;"
                ></i>
              </el-popover>
            </div>
            <div class="form-item-flex" style="margin-bottom: 20px;">
              每个店铺 活动期间 总共可营销
              <el-form-item style="margin-bottom: 0;" prop="activityPeriodLimitPerStore">
                <el-input
                  v-model="form.activityPeriodLimitPerStore"
                  style="width: 120px;"
                  clearable
                ></el-input>
              </el-form-item>

              次
              <el-popover
                placement="bottom"
                title=""
                width="200"
                trigger="hover"
                content="单店铺活动期间营销次数限制，0表示不限制"
              >
                <i
                  slot="reference"
                  class="el-icon-question"
                  style="color: #ccc; font-size: 16px;"
                ></i>
              </el-popover>
            </div>
          </div>
        </el-form-item>
        <el-form-item label="活动互斥：">
          <div>
            参与过以下任意活动的小票，将不可参与当前活动
          </div>
          <el-select v-model="form.mutuallyExclusiveActivityIds" filterable placeholder="请选择互斥活动" multiple style="width: 350px;">
            <el-option
              v-for="item in excludeList"
              :key="item.id"
              :label="item.activityName"
              :value="item.id"
            >
            <!-- <span style="float: left">{{ item.activityName }}</span> -->
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="活动库存：">
          <div>
            <div>
              投放量：
              {{ form.deliveryCount || 0 }}
            </div>
            <div>
              剩余量：
              <span style="color:#409eff">
                {{ form.remainCount || 0 }}
                <i class="el-icon-edit" @click="showCountModal"></i>
              </span>
            </div>
          </div>
        </el-form-item>

        <el-form-item label="适用范围：" prop="usageScope">
          <div>
            <el-radio-group v-model="form.usageScope" @change="handleChangeUsageScope">
              <el-radio :label="1">所有礼宾台</el-radio>
              <el-radio :label="2">指定礼宾台</el-radio>
            </el-radio-group>
          </div>
          <div v-if="form.usageScope === 2">
            <el-form-item label="" prop="conciergeIds">
              <el-select
                v-model="form.conciergeIds"
                clearable
                multiple
                placeholder="请选择"
                style="width: 400px;max-width: 100%;margin-top: 10px;"
              >
                <el-option
                  v-for="(item, index) in conciergeIdsOptions"
                  :label="item.label"
                  :value="item.value"
                  :key="index"
                ></el-option>
              </el-select>
            </el-form-item>
          </div>
        </el-form-item>

        <el-form-item label="活动描述：" prop="desc">
          <el-input
            type="textarea"
            :rows="5"
            placeholder="请输入内容"
            v-model="form.desc"
            :maxlength="200"
            show-word-limit
          >
          </el-input>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button round @click="onCancel">取 消</el-button>
        <el-button round type="primary" @click="onSave">保 存</el-button>
      </span>
    </el-dialog>
    <count-modal
      :value.sync="countVisible"
      :modal="false"
      :currentData="form"
      @save="onCount"
      :status="title"
    ></count-modal>
  </div>
</template>
<script>
import countModal from "../../components/countModal/index.vue";
import Condition from "../../components/Condition/index.vue";
import { activeRestriction } from "./options.js";
import {
  receiptSave,
  getMarketingEventData,
  conciergeList,
  getValidList
} from "@/api/ifsReceipt-api";
import { mapGetters } from "vuex";
import _ from "lodash";
let isSubmit = false;
export default {
  components: { countModal, Condition },
  data() {
    const validate = (_, __, cb) => {
      if (!isSubmit) return cb();
      let start = this.form.effectiveStartTime;
      let end = this.form.effectiveEndTime;
      if (!start || !end) return cb(new Error("有效期不能为空"));
      cb();
    };
    const isNumber = (text, isPass) => {
      return (_, val, cb) => {
        let reg = /^[0-9]\d*$/;
        if (!val && !isPass) return cb(new Error(`${text}不能为空`));
        if (!reg.test(val)) {
          return cb(new Error(`${text}必须是大于等于0的整数`));
        }
        return cb();
      };
    };
    const validateConciergeIds = (_, val, cb) => {
      if (this.form.usageScope === 2 && !val?.length) {
        return cb(new Error(rules.message));
      }
      return cb();
    };
    return {
      value11: "",
      countVisible: false,
      form: {},
      // activityClassOptions: [],
      rules: {
        applicationNumber: { required: true, message: "请输入申请编号", trigger: "blur" },
        activityName: { required: true, message: "请输入活动名称", trigger: "blur" },
        classifyId: { required: true, message: "请选择活动分类", trigger: "blur" },
        datetimerange: { validator: validate, trigger: "blur", required: true },
        receiptCountLimit: { validator: isNumber("小票数量"), required: true, trigger: "blur" },
        activityPeriodLimitPerStore: {
          validator: isNumber("", true),
          required: true,
          trigger: "blur"
        },
        limitPerStore: { validator: isNumber("", true), required: true, trigger: "blur" },
        usageScope: { trigger: "blur", message: "请选择适用范围", required: true },
        conciergeIds: {
          type: "array",
          message: "请选择礼宾台",
          validator: validateConciergeIds,
          trigger: "blur",
          required: true
        }
      },
      excludeList: [],
      count: 0,
      conciergeIdsOptions: [],
      typeOptions: [
        {
          label: "每日",
          value: 1
        },
        {
          label: "每周",
          value: 2
        },
        {
          label: "每月",
          value: 3
        },
        {
          label: "每季度",
          value: 4
        },
        {
          label: "每年",
          value: 5
        }
      ],
      condition: {
        userConditionProps: [],
        valTypeOperators: [],
        valTypeDate: []
      },
      activeRestrictionList:activeRestriction
    };
  },
  props: {
    activityClassOptions: {
      type: Array,
      default: () => []
    },
    value: {
      type: Boolean,
      default: false
    },
    formModel: {
      type: Object,
      default: () => {}
    },
    title: {
      type: String,
      default: ""
    }
  },
  computed: {
    // 处理时间范围的双向绑定
    effectiveTimeRange: {
      get() {
        if (this.form.effectiveStartTime && this.form.effectiveEndTime) {
          return [this.form.effectiveStartTime, this.form.effectiveEndTime];
        }
        return [];
      },
      set(value) {
        if (value?.length === 2) {
          this.form.effectiveStartTime = value[0];
          this.form.effectiveEndTime = value[1];
        } else {
          this.form.effectiveStartTime = "";
          this.form.effectiveEndTime = "";
        }
      }
    },
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getEventData();
    this.getConciergeList();
    console.log("this.formModel:", activeRestriction);
  },
  watch: {
    formModel: {
      handler(v) {
        // 确保sendEventConditionGroup结构被保留
        this.form = _.cloneDeep(v);
        this.getExcludeList();
      },
      deep: true,
      immediate: true
    }
  },
  methods: {
    onCancel() {
      this.$emit("update:value", false);
      isSubmit = false;
    },
    showCountModal() {
      this.countVisible = true;
    },
    //改变剩余量
    onSave() {
      isSubmit = true;
      // console.log("this.form:", this.form,);
      this.$refs.addRef.validate(async valid => {
        if (valid) {
          if (this.$refs.conditionRef) {
            const isValid = await this.$refs.conditionRef?.validateForm();
            if (!isValid) return;
          }
          const {
            d: { bizCode }
          } = await receiptSave({ ...this.form, remainCountChange: this.count });
          if (bizCode === 1) {
            this.$emit("update:value", false);
            this.$emit("save");
            isSubmit = false;
            this.count = 0;
          }
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    // 修改剩余量
    onCount({ data, count }) {
      if (this.title === "update") {
        this.form = { ...this.form, ...data };
        this.$emit("updateList");
      } else {
        this.form.deliveryCount = Number(count) + Number(this.form.deliveryCount);
        this.form.remainCount += Number(count);
        this.count = count;
      }
    },
    async getEventData() {
      const res = await getMarketingEventData({});
      if (res.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
        const { valTypeOperators, valTypeDate, marketingEvents } = res.d.data;
        const propsData = marketingEvents.find(item => item.code === "ConsumeBonus")?.props || [];
        // 需要的code
        const needCode = [
          "shopname",
          "shopFloorName",
          "commercialtypename",
          "subcommercialtypename",
          "consumptionDate",
          "consumptionDateFixed"
        ];
        let userConditionProps = [];
        needCode.forEach(code => {
          const fItem = propsData.find(item => item.code === code);
          if (fItem) {
            userConditionProps.push(fItem);
          }
        });
        this.condition = {
          userConditionProps,
          valTypeOperators,
          valTypeDate
        };
      }
    },
    async getConciergeList() {
      const res = await conciergeList({
        MallID: this.mallId,
        status: 1
      });
      if (res.m === 1 && res.d) {
        const { bizCode, data } = res.d;
        if (bizCode === 1) {
          this.conciergeIdsOptions = data
            ? data.map(item => ({ label: item.conciergeName, value: item.id }))
            : [];
        } else {
          this.conciergeIdsOptions = [];
        }
      }
    },
    handleChangeUsageScope(e) {
      if (e === 1) {
        this.form.conciergeIds = [];
      }
    },
    //获取互斥活动选项
    async getExcludeList() {
      const params = {};
      if (this.form.id) {
        params.excludeActivityId = this.form.id;
      }
      const {
        d: { bizCode, data }
      } = await getValidList(params);
      if (bizCode === 1) {
        this.excludeList = data
        // this.excludeList = data.map(i=>({activityName:i.activityName,id:i.id,activityFormat:i.activityName+` (${i.id})`}));
      }
    }
  }
};
</script>

<style lang="scss">
.form-item-flex {
  display: flex;
  align-items: center;
  gap: 5px;
}

.el-dialog__addactivity .el-dialog__body {
  max-height: 70vh;
  overflow-y: auto;
}
</style>
