<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px" :rules="rules">
            <el-form-item label="规则名称：" prop="activityName" class="wd-600">
              <el-input v-model="formData.activityName" placeholder="规则名称" type="text" maxlength="20"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="活动介绍：" prop="activityIntroduce" class="wd-600">
              <el-input v-model="formData.activityIntroduce" placeholder="规则名称" type="text"></el-input>
            </el-form-item>

            <el-form-item label="规则描述：" prop="activityDescription" class="wd-600">
              <quill-editor id="ydg01" ref="text" maxlength="4000" :value="formData.activityDescription"
                v-model="formData.activityDescription" class="myQuillEditor wd-600" />
            </el-form-item>

            <el-form-item label="活动时间：" class="wd-600" prop="activityBegin">
              <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="activityBegin"
                endKey="activityEnd"></custom-date-time>
            </el-form-item>

            <el-form-item label="" class="wd-600" prop="hasAvailableWeek">
              <el-checkbox v-model="formData.hasAvailableWeek">可用时段</el-checkbox>
            </el-form-item>
            <el-form-item label="" class="wd-900" v-if="formData.hasAvailableWeek" prop="weekDays">
              <el-checkbox-group v-model="formData.weekDays">
                <el-checkbox v-for="week in weeks" :label="week.value" :key="week.value">{{ week.label }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <el-form-item label="" class="wd-600" prop="hasAvailableTime">
              <el-checkbox v-model="formData.hasAvailableTime">每日可用时段</el-checkbox>
            </el-form-item>

            <el-form-item label="" class="wd-600" v-if="formData.hasAvailableTime" prop="availableTime">
              <el-time-picker is-range v-model="availableTime" @change="datetimeChange" :format="'HH:mm'"
                range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间" placeholder="选择时间范围">
              </el-time-picker>
            </el-form-item>

            <el-form-item label="整单抵扣比率：" prop="orderDeductionRatio" class="wd-600">
              <div>
                <el-input @input="limitInput($event, 'orderDeductionRatio')" v-model="formData.orderDeductionRatio"
                placeholder="请输入折扣比率" style="width:140px" type="Number"></el-input>
              </div>
              <span style="color: red">集团层比例：{{formData.groupOrderDeductionRatio}}</span>
            </el-form-item>

            
            <el-form-item label="最低订单金额值：" prop="minOrderAmount" class="wd-600">
              <div>
                <el-input @input="limitInput($event, 'minOrderAmount')" v-model="formData.minOrderAmount"
                placeholder="0表示不限制" style="width:140px" type="Number"></el-input>
              </div>
              <span style="color: red">集团层金额值：{{ formData.groupMinOrderAmount }}</span>
            </el-form-item>

            <el-form-item label="活动总金额：" prop="activityTotalAmount" class="wd-600">
              <el-input @input="limitInput($event, 'activityTotalAmount')" v-model="formData.activityTotalAmount"
                placeholder="0表示不限制" style="width:140px" type="Number"></el-input>
              <div>
                <el-checkbox style="margin-right:0px;margin-left: 0px;"
                v-model="formData.hasSingeTotalAmountLimit">单日总金额数：</el-checkbox>
              <el-input v-if="formData.hasSingeTotalAmountLimit" @input="limitInput($event, 'singeTotalAmountLimit')"
                v-model="formData.singeTotalAmountLimit" placeholder="0表示不限制" style="width:140px"
                type="Number"></el-input>
              </div>
            </el-form-item>

            <el-form-item label="活动总笔数：" prop="activitiesTotalNumber" class="wd-600">
              <el-input @input="limitInput($event, 'activitiesTotalNumber')" v-model="formData.activitiesTotalNumber"
                placeholder="0表示不限制" style="width:140px" type="Number"></el-input>
              <div>
                <el-checkbox style="margin-right:0px;margin-left: 0px;"
                v-model="formData.hasSingeTotalNumberLimit">单日总笔数：</el-checkbox>
              <el-input v-if="formData.hasSingeTotalNumberLimit" @input="limitInput($event, 'singeTotalNumberLimit')"
                v-model="formData.singeTotalNumberLimit" placeholder="0表示不限制" style="width:140px"
                type="Number"></el-input>
              </div>
            </el-form-item>


            <el-form-item class="wd-800">
              <span class="spanInput" style="color: #8c939d"> 注：笔数/金额任一达到限制，则活动结束，单日任一达标则当日活动结束
              </span>
            </el-form-item>

            <el-form-item label="适用商家：" label-width="170px" class="wd-600">
              <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
                selectShop.SelectShop.length
              }}家商户，点击修改
              </el-link>
            </el-form-item>

            <el-form-item label="单日卡级规则：" label-width="170px" v-if="formData.cardRules.length !== 0">
              <el-table :data="formData.cardRules" border style="width: 1120px;">
                <el-table-column prop="cardTitle" label="会员卡级" width="140px" show-overflow-tooltip>
                </el-table-column>
                <el-table-column prop="cashInRatio" label="抵现比例" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input v-model="row.cashInRatio" disabled style="width:70px" type="Number"></el-input>
                    <span>=1元</span>
                  </template>
                </el-table-column>
                <el-table-column prop="cashNumberLimit" label="抵现笔数限制" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input  v-model="row.cashNumberLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleShopNumberLimit" label="单店笔数限制" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input v-model="row.singleShopNumberLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="creditLimit" label="抵现金额限制" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input  v-model="row.creditLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleShopCreditLimit" label="单店金额限制" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input  v-model="row.singleShopCreditLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleMinDeductionAmount" label="单笔最低抵扣金额" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input  v-model="row.singleMinDeductionAmount" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleMaxDeductionAmount" label="单笔最高抵扣金额" width="140px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input  v-model="row.singleMaxDeductionAmount" placeholder="0表示不限制"
                      type="Number"></el-input>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>

        </div>
      </div>
    </div>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";
import selectShop from "@/components/selectShop";
import moment from "moment";
import { mapGetters } from "vuex";

import { GetIntegralDeductionMallRuleDetail, UpdateIntegralDeductionMallRule } from "@/api/xinghePoint-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon,
    selectShop,
  },
  data() {
    const validatorNumber = (rule, value, callback) => {
      // 包含小数的数字
      let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g;

      if (value === "") {
        callback(new Error());
      } else if (!reg.test(value)) {
        callback(new Error());
      } else {
        callback();
      }
    };
    return {
      rules: {
        activityName: [{ required: true, message: "请输入活动名称", trigger: "blur" }],
        activityIntroduce: [{ required: true, message: "请输入活动介绍", trigger: "blur" }],
        activityDescription: [{ required: true, message: "请输入规则描述", trigger: "blur" }],
        activityBegin: [{ required: true, message: "请选择活动开始时间", trigger: "blur" }],
        activityEnd: [{ required: true, message: "请选择活动结束时间", trigger: "blur" }],
        orderDeductionRatio: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入整单折扣比率",
            trigger: "blur"
          }
        ],
        minOrderAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入最低订单金额值",
            trigger: "blur"
          }
        ],
        activityTotalAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入活动总金额",
            trigger: "blur"
          }
        ],
        activitiesTotalNumber: [
          { required: true, validator: validatorNumber, message: "请输入活动总笔数", trigger: "blur" }
        ],
      },
      weeks: [
        {
          value: 1,
          label: "星期一"
        },
        {
          value: 2,
          label: "星期二"
        },
        {
          value: 3,
          label: "星期三"
        },
        {
          value: 4,
          label: "星期四"
        },
        {
          value: 5,
          label: "星期五"
        },
        {
          value: 6,
          label: "星期六"
        },
        {
          value: 7,
          label: "星期日"
        }
      ],
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      loading: false,
      availableTime: null,//[new Date(), new Date()],
      formData: {
        id: 0,
        status: "",
        activityName: "",
        shops: [],
        hasUploadImage: null,
        activityIntroduce: "",
        activityDescription: "",
        activityBegin: "",
        activityEnd: "",
        hasAvailableWeek: null,
        weekDays: [],
        hasAvailableTime: null,
        availableTimeBegin: "",
        availableTimeEnd: "",
        orderDeductionRatio: "",
        activityTotalAmount: "",
        hasSingeTotalAmountLimit: null,
        singeTotalAmountLimit: "",
        activitiesTotalNumber: "",
        hasSingeTotalNumberLimit: null,
        singeTotalNumberLimit: "",
        cardRules: []
      }
    };
  },
  mounted() {
    this.selectShop = {
      dialogVisible: false,
      SelectShop: []
    };
    this.formData.id = this.$route.query.id || "0";
    // if (this.formData.id > 0) {
    this.getPointRule();
    // }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    datetimeChange(val) {
      console.log(val);
      debugger
      if (val) {
        if (Array.isArray(val)) {
          var date = val[0];
          var hours = date.getHours() < 10 ? "0" + date.getHours() : date.getHours();
          var minutes = date.getMinutes() < 10 ? "0" + date.getMinutes() : date.getMinutes();
          var data1 = val[1];
          var hours1 = data1.getHours() < 10 ? "0" + data1.getHours() : data1.getHours();
          var minutes1 = data1.getMinutes() < 10 ? "0" + data1.getMinutes() : data1.getMinutes();
          this.formData.availableTimeBegin = hours + ":" + minutes + ":00";
          this.formData.availableTimeEnd = hours1 + ":" + minutes1 + ":00";
        } else {
          this.formData.availableTimeBegin = null;
          this.formData.availableTimeEnd = null;
        }
      } else {
        this.formData.availableTimeBegin = null;
        this.formData.availableTimeEnd = null;
      }
    },
    /**
 * @param {string} value - 输入的值
 * @param {string} name - 匹配的对象属性
 */
    limitInput(value, name) {
      this.formData[name] =
        ("" + value) // 第一步：转成字符串
          .replace(/[^\d]+/g, "") // 第二步：把不是数字的字符过滤掉
          .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .match(/^\d+/g)[0] || ""; // 第四步：匹配以数字开头的部分

      if (name == "orderDeductionRatio") {
        // 第五步：将结果限制在 100 以内
        if (this.formData[name] !== "") {
          const numValue = parseInt(this.formData[name], 10);
          if (numValue > 100) {
            this.formData[name] = "100"; // 如果大于100，则设为100
          }
        }
      } else {
        if (this.formData[name].length >= 10) {
          this.formData[name] = this.formData[name].slice(0, 9);
        }
      }
    },
    SelectShopOk() {
      if (this.selectShop.SelectShop.length === 0) {
        this.$message.warning("未选择商户");
      }
      this.formData.shops = [];
      this.selectShop.SelectShop.forEach(x => {
        if (x.checked) {
          this.formData.shops.push({ id: x.id, name: x.name });
        }
      });
      debugger;
    },
    changeConfig(e) {
      console.log(e);
      // this.memberCardList.forEach(element => {
      //   if (element.cardLevel == e) {
      //     this.formData.cardLevel = element.cardLevel;
      //     this.formData.cardName = element.title;
      //     debugger;
      //   }
      // });
    },
    validateRule(rule, value, callback) {
      if (!this.formData.weekdayIntegral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.weekdayAmount) {
        callback(new Error("请填写金额"));
      } else {
        if (this.formData.weekdayIntegral / this.formData.weekdayAmount < 1) {
          callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"));
        }
        callback();
      }
    },
    validateNonRule(rule, value, callback) {
      if (!this.formData.nonWeekdayIntegral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.nonWeekdayAmount) {
        callback(new Error("请填写金额"));
      } else {
        if (this.formData.nonWeekdayIntegral / this.formData.nonWeekdayAmount < 1) {
          callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"));
        }
        callback();
      }
    },
    getPointRule() {
      this.loading = true
      GetIntegralDeductionMallRuleDetail({ Id: this.formData.id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              this.loading = false
              if (response.d.data) {
                this.formData = response.d.data;
                if (this.formData.weekDays == null) {
                  this.formData.weekDays = [];
                }

                if (this.formData.hasAvailableTime && this.formData.availableTimeBegin != null && this.formData.availableTimeBegin != ""
                  && this.formData.availableTimeEnd && this.formData.availableTimeEnd != "") {
                  var startFormat = "YYYY-MM-DD " + this.formData.availableTimeBegin;
                  var endFormat = "YYYY-MM-DD " + this.formData.availableTimeEnd;
                  this.availableTime = [];
                  this.availableTime.push(moment(new Date()).format(startFormat));
                  this.availableTime.push(moment(new Date()).format(endFormat));
                }

                this.selectShop = {
                  dialogVisible: false,
                  SelectShop: this.createSelectShopId(this.formData.shops)
                };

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
    createSelectShopId(shops) {
      let temp = [];
      for (let x of shops) {
        temp.push({ ID: x.id });
      }
      return temp;
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallId = this.mallId;

          if (this.formData.hasAvailableWeek) {
            if (this.formData.weekDays.length == 0) {
              this.$message.error("请选择可用时间段【周】");
              return false
            }
          }

          if (this.formData.hasAvailableTime) {
            if (this.isNullOrEmpty(this.formData.availableTimeBegin)) {
              this.$message.error("每日开始时间不能为空");
              return false
            }
            if (this.isNullOrEmpty(this.formData.availableTimeEnd)) {
              this.$message.error("每日结束时间不能为空");
              return false
            }
          }
          else {
            this.formData.AvailableTimeBegin = "";
            this.formData.AvailableTimeEnd = "";
          }


          if (!this.formData.hasSingeTotalAmountLimit) {
            this.formData.singeTotalAmountLimit = 0
          }
          else {
            if (this.isNullOrEmpty(this.formData.singeTotalAmountLimit)) {
              this.$message.error("单日总金额不能为空");
              return false;
            }
            if (Number(this.formData.singeTotalAmountLimit) <= 0) {
              this.$message.error("单日总金额需大于0");
              return false;
            }
            if (Number(this.formData.singeTotalAmountLimit) > Number(this.formData.activityTotalAmount)) {
              this.$message.error("单日总金额不能大于活动总金额");
              return false;
            }
          }
          if (!this.formData.hasSingeTotalNumberLimit) {
            this.formData.singeTotalNumberLimit = 0
          }
          else {
            if (this.isNullOrEmpty(this.formData.singeTotalNumberLimit)) {
              this.$message.error("单日总笔数不能为空");
              return false;
            }
            if (Number(this.formData.singeTotalNumberLimit) <= 0) {
              this.$message.error("单日总笔数需大于0");
              return false;
            }
            if (Number(this.formData.singeTotalNumberLimit) > Number(this.formData.activitiesTotalNumber)) {
              this.$message.error("单日总笔数不能大于活动总笔数");
              return false;
            }
          }

          if (this.formData.orderDeductionRatio > 100 || this.formData.orderDeductionRatio <= 0) {
            this.$message.error("整单抵扣比率不能大于100或小于等于0");
            return false;
          }
          if (this.formData.orderDeductionRatio > this.formData.groupOrderDeductionRatio) {
            this.$message.error("整单抵扣比例不可高于集团层配置比例");
            return false;
          }
          if (this.formData.minOrderAmount < this.formData.groupMinOrderAmount) {
            this.$message.error("最低订单金额不可低于集团层配置值");
            return false;
          }

          if (this.formData.shops == null || this.formData.shops.length == 0) {
            this.$message.error("请选择店铺");
            return false;
          }
          var cRules = this.formData.cardRules;
          if (cRules == null || cRules.length == 0) {
            this.$message.error("请至少选择一个会员等级");
            return false;
          }
          for (let item in this.formData.cardRules) {
            if (this.formData.cardRules[item].hasSelect === false) {
              continue;
            }
            if (this.isNullOrEmpty(this.formData.cardRules[item].cashInRatio)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "抵现比例" + "不能为空");
              return false
            }
            if (this.formData.cardRules[item].cashInRatio <= 0) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "抵现比例" + "必须大于0");
              return false
            }
            if (this.isNullOrEmpty(this.formData.cardRules[item].cashNumberLimit)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "抵现笔数限制" + "不能为空");
              return false
            }
            if (this.isNullOrEmpty(this.formData.cardRules[item].singleShopNumberLimit)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单店笔数限制" + "不能为空");
              return false
            }
            //卡级 笔数 大于0，校验单店笔数配置
            if (Number(this.formData.cardRules[item].cashNumberLimit) > 0) {
              if (Number(this.formData.cardRules[item].singleShopNumberLimit) > Number(this.formData.cardRules[item].cashNumberLimit)) {
                this.$message.error(this.formData.cardRules[item].cardTitle + "单店笔数限制" + "不能大于抵现笔数限制");
                return false
              }
            }
            //卡级抵扣金额限制
            var creditLimit = Number(this.formData.cardRules[item].creditLimit);
            if (this.isNullOrEmpty(this.formData.cardRules[item].creditLimit)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "抵现金额限制" + "不能为空");
              return false
            }
            if (this.formData.cardRules[item].creditLimit < 0) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "抵现金额限制" + "不能小于0");
              return false
            }
            //卡级单店金额限制
            var singleShopCreditLimit = Number(this.formData.cardRules[item].creditLimit);
            if (this.isNullOrEmpty(this.formData.cardRules[item].singleShopCreditLimit)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单店金额限制" + "不能为空");
              return false
            }
            if (this.formData.cardRules[item].singleShopCreditLimit < 0) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单店金额限制" + "不能小于0");
              return false
            }
            //卡级抵现金额大于0，校验单店抵现金额配置
            if (Number(this.formData.cardRules[item].creditLimit) > 0) {
              if (Number(this.formData.cardRules[item].creditLimit) < Number(this.formData.cardRules[item].singleShopCreditLimit)) {
                this.$message.error(this.formData.cardRules[item].cardTitle + "单店金额限制" + "不能大于抵现金额限制");
                return false
              }
            }
            if (this.isNullOrEmpty(this.formData.cardRules[item].singleMinDeductionAmount)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能为空");
              return false
            }
            if (this.formData.cardRules[item].singleMinDeductionAmount < 0) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能小于0");
              return false
            }
            if (this.isNullOrEmpty(this.formData.cardRules[item].singleMaxDeductionAmount)) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能为空");
              return false
            }
            if (this.formData.cardRules[item].singleMaxDeductionAmount < 0) {
              this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能小于0");
              return false
            }
            if (creditLimit != 0) {
              if (Number(this.formData.cardRules[item].singleMaxDeductionAmount) > Number(this.formData.cardRules[item].creditLimit)) {
                this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能大于抵现金额限制");
                return false
              }
            }
            if (singleShopCreditLimit != 0) {
              if (Number(this.formData.cardRules[item].singleMinDeductionAmount) > Number(this.formData.cardRules[item].singleMaxDeductionAmount)) {
                this.$message.error(this.formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能大于单笔最高抵扣金额");
                return false
              }
            }
          }
          UpdateIntegralDeductionMallRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                var result = res.d.data;
                if (result.success) {
                  this.$message({
                    message: "保存成功",
                    type: "success",
                    onClose: () => {
                      // this.getAmountExchangeRule()
                      this.$router.go(-1);
                    }
                  });
                } else {

                  this.$confirm("" + result.message + "；卡等级：" + result.cardTitles + "；商户名称：" + result.shopNames + " 产生规则冲突", "提示", {
                    type: "warning"
                  })
                    .then(() => { })
                    .catch(() => { });
                }


              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.e);
            }
          });
        } else {
          return false;
        }
      });
    },
    //判断是否为空字符或null
    isNullOrEmpty(value) {
      if (value == null || String.prototype.trim.call(value) === "") {
        return true;
      }
      else {
        return false;
      }
    }
  }
};
</script>
  