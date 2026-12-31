<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formDataRef" :model="formData" label-width="180px" :rules="rules">
            <el-form-item label="活动名称：" prop="activityName" class="wd-600">
              <el-input v-model="formData.activityName" placeholder="活动名称" type="text" maxlength="20"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="活动描述：" prop="activityDescription" class="wd-600">
              <quill-editor id="ydg01" ref="textRef" :maxlength="4000" :value="formData.activityDescription"
                v-model="formData.activityDescription" class="myQuillEditor wd-600" />
            </el-form-item>

            <el-form-item label="活动时间：" class="wd-600" prop="activityBegin">
              <custom-date-time ref="custombeginEndRef" :model-value="formData" @update:model-value="Object.assign(formData, $event)" beginKey="activityBegin"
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
              <el-input @input="limitInput($event, 'orderDeductionRatio')" v-model="formData.orderDeductionRatio"
                placeholder="请输入折扣比率" style="width:100px" type="Number"></el-input>
                <span style="margin-left: 8px;">%</span>
            </el-form-item>

            <el-form-item label="活动总金额：" prop="activityTotalAmount" class="wd-600">
              <el-input @input="limitInput($event, 'activityTotalAmount')" v-model="formData.activityTotalAmount"
                placeholder="0表示不限制" style="width:100px" type="Number"></el-input>
              <el-checkbox style="margin-right:20px;margin-left: 20px;"
                v-model="formData.hasSingeTotalAmountLimit">单日总金额数：</el-checkbox>
              <el-input v-if="formData.hasSingeTotalAmountLimit" @input="limitInput($event, 'singeTotalAmountLimit')"
                v-model="formData.singeTotalAmountLimit" placeholder="0表示不限制" style="width:100px"
                type="Number"></el-input>
            </el-form-item>


            <el-form-item label="活动总笔数：" prop="activitiesTotalNumber" class="wd-600">
              <el-input @input="limitInput($event, 'activitiesTotalNumber')" v-model="formData.activitiesTotalNumber"
                placeholder="0表示不限制" style="width:100px" type="Number"></el-input>
              <el-checkbox style="margin-right:20px;margin-left: 20px;"
                v-model="formData.hasSingeTotalNumberLimit">单日总笔数：</el-checkbox>
              <el-input v-if="formData.hasSingeTotalNumberLimit" @input="limitInput($event, 'singeTotalNumberLimit')"
                v-model="formData.singeTotalNumberLimit" placeholder="0表示不限制" style="width:100px"
                type="Number"></el-input>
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

            <!-- <el-form-item label="是否开启上传小票：" label-width="170px" prop="isUploadConsumption" class="wd-600">
              <el-switch v-model="formData.hasUploadImage"></el-switch>
            </el-form-item> -->

            <el-form-item label="单日卡级规则：" label-width="170px" v-if="formData.cardRules.length !== 0">
              <el-table :data="formData.cardRules" border style="width: 1120px;">
                <el-table-column prop="cardTitle" label="会员卡级" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-checkbox :label="row.cardTitle" :key="row.cardLevel" v-model="row.hasSelect">{{ row.cardTitle
                    }}</el-checkbox>
                  </template>
                </el-table-column>
                <el-table-column prop="cashInRatio" label="抵现比例" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-model="row.cashInRatio" v-if="row.hasSelect" style="width:70px" type="Number"></el-input>
                    <el-input v-else disabled style="width:70px" type="Number"></el-input>
                    <span>=1元</span>
                  </template>
                </el-table-column>
                <el-table-column prop="cashNumberLimit" label="抵现笔数限制" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.cashNumberLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleShopNumberLimit" label="单店笔数限制" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.singleShopNumberLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="creditLimit" label="抵现金额限制" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.creditLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleShopCreditLimit" label="单店金额限制" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.singleShopCreditLimit" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleMinDeductionAmount" label="单笔最低抵扣金额" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.singleMinDeductionAmount" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="singleMaxDeductionAmount" label="单笔最高抵扣金额" width="140px" show-overflow-tooltip>
                  <template #default="{ row }">
                    <el-input v-if="row.hasSelect" v-model="row.singleMaxDeductionAmount" placeholder="0表示不限制"
                      type="Number"></el-input>
                    <el-input v-else disabled placeholder="0表示不限制" type="Number"></el-input>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item style="margin-top: 20px">
              <el-button @click="router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>

        </div>
      </div>
    </div>

    <SelectShopComponent @OK="SelectShopOk" :model-value="selectShop" @update:model-value="Object.assign(selectShop, $event)"></SelectShopComponent>

  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, defineOptions } from 'vue'

// 定义组件选项
defineOptions({
  name: 'RuleDetail'
})
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import customDateTime from "@/components/customDateTimeV2/index.vue"
import QuillEditor from "@/components/QuillEditor/index.vue"
import SelectShopComponent from "@/components/selectShop/index.vue"
import moment from "moment"
import { GetIntegralDeductionRuleDetail, UpdateIntegralDeductionRule } from "@/api/point-api"

// 路由和状态管理
const route = useRoute()
const router = useRouter()
const store = useStore()

// refs
const formDataRef = ref(null)
const textRef = ref(null)
const custombeginEndRef = ref(null)

// 计算属性
const mallId = computed(() => store.getters.mallId)

// 响应式数据
const loading = ref(false)
const availableTime = ref(null)

const weeks = ref([
  { value: 1, label: "星期一" },
  { value: 2, label: "星期二" },
  { value: 3, label: "星期三" },
  { value: 4, label: "星期四" },
  { value: 5, label: "星期五" },
  { value: 6, label: "星期六" },
  { value: 7, label: "星期日" }
])

const selectShop = reactive({
  dialogVisible: false,
  SelectShop: []
})

const formData = reactive({
  id: 0,
  status: "",
  activityName: "",
  shops: [],
  hasUploadImage: null,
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
})

// 验证器函数
const validatorNumber = (rule, value, callback) => {
  // 包含小数的数字
  let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g

  if (value === "") {
    callback(new Error())
  } else if (!reg.test(value)) {
    callback(new Error())
  } else {
    callback()
  }
}

// 表单验证规则
const rules = reactive({
  activityName: [{ required: true, message: "请输入活动名称", trigger: "blur" }],
  activityDescription: [{ required: true, message: "请输入活动描述", trigger: "blur" }],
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
  ]
})

// 方法定义
const datetimeChange = (val) => {
  console.log(val)
  if (val) {
    if (Array.isArray(val)) {
      var date = val[0]
      var hours = date.getHours() < 10 ? "0" + date.getHours() : date.getHours()
      var minutes = date.getMinutes() < 10 ? "0" + date.getMinutes() : date.getMinutes()
      var data1 = val[1]
      var hours1 = data1.getHours() < 10 ? "0" + data1.getHours() : data1.getHours()
      var minutes1 = data1.getMinutes() < 10 ? "0" + data1.getMinutes() : data1.getMinutes()
      formData.availableTimeBegin = hours + ":" + minutes + ":00"
      formData.availableTimeEnd = hours1 + ":" + minutes1 + ":00"
    } else {
      formData.availableTimeBegin = null
      formData.availableTimeEnd = null
    }
  } else {
    formData.availableTimeBegin = null
    formData.availableTimeEnd = null
  }
}

/**
 * @param {string} value - 输入的值
 * @param {string} name - 匹配的对象属性
 */
const limitInput = (value, name) => {
  formData[name] =
    ("" + value) // 第一步：转成字符串
      .replace(/[^\d.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
      .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
      .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
      .match(/^\d*(\.?\d{0,2})/g)[0] || "" // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数

  if (formData[name].length >= 10) {
    formData[name] = formData[name].slice(0, 9)
  }
}

const SelectShopOk = () => {
  if (selectShop.SelectShop.length === 0) {
    ElMessage.warning("未选择商户")
  }
  formData.shops = []
  selectShop.SelectShop.forEach(x => {
    if (x.checked) {
      formData.shops.push({ id: x.id, name: x.name })
    }
  })
}

const changeConfig = (e) => {
  console.log(e)
}

const validateRule = (rule, value, callback) => {
  if (!formData.weekdayIntegral) {
    callback(new Error("请填写积分"))
  } else if (!formData.weekdayAmount) {
    callback(new Error("请填写金额"))
  } else {
    if (formData.weekdayIntegral / formData.weekdayAmount < 1) {
      callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"))
    }
    callback()
  }
}

const validateNonRule = (rule, value, callback) => {
  if (!formData.nonWeekdayIntegral) {
    callback(new Error("请填写积分"))
  } else if (!formData.nonWeekdayAmount) {
    callback(new Error("请填写金额"))
  } else {
    if (formData.nonWeekdayIntegral / formData.nonWeekdayAmount < 1) {
      callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"))
    }
    callback()
  }
}

const getPointRule = () => {
  loading.value = true
  GetIntegralDeductionRuleDetail({ Id: formData.id, MallID: mallId.value })
    .then(response => {
      if (response.m == 1) {
        if (response.d.bizCode == 1) {
          loading.value = false
          if (response.d.data) {
            Object.assign(formData, response.d.data)
            if (formData.weekDays == null) {
              formData.weekDays = []
            }

            if (formData.hasAvailableTime && formData.availableTimeBegin != null && formData.availableTimeBegin != ""
              && formData.availableTimeEnd && formData.availableTimeEnd != "") {
              var startFormat = "YYYY-MM-DD " + formData.availableTimeBegin
              var endFormat = "YYYY-MM-DD " + formData.availableTimeEnd
              availableTime.value = []
              availableTime.value.push(moment(new Date()).format(startFormat))
              availableTime.value.push(moment(new Date()).format(endFormat))
            }

            selectShop.dialogVisible = false
            selectShop.SelectShop = createSelectShopId(formData.shops)
          }
        } else {
          ElMessage.error(response.d.msg)
        }
      } else {
        ElMessage.error(response.e)
      }
    })
    .catch(() => { })
}

const createSelectShopId = (shops) => {
  let temp = []
  for (let x of shops) {
    temp.push({ ID: x.id })
  }
  return temp
}

const submitForm = () => {
  formDataRef.value.validate(valid => {
    if (valid) {
      formData.mallId = mallId.value

      if (formData.hasAvailableWeek) {
        if (formData.weekDays.length == 0) {
          ElMessage.error("请选择可用时间段【周】")
          return false
        }
      }

      if (formData.hasAvailableTime) {
        if (isNullOrEmpty(formData.availableTimeBegin)) {
          ElMessage.error("每日开始时间不能为空")
          return false
        }
        if (isNullOrEmpty(formData.availableTimeEnd)) {
          ElMessage.error("每日结束时间不能为空")
          return false
        }
      }
      else {
        formData.AvailableTimeBegin = ""
        formData.AvailableTimeEnd = ""
      }

      if (!formData.hasSingeTotalAmountLimit) {
        formData.singeTotalAmountLimit = 0
      }
      else {
        if (isNullOrEmpty(formData.singeTotalAmountLimit)) {
          ElMessage.error("单日总金额不能为空")
          return false
        }
        if (Number(formData.singeTotalAmountLimit) <= 0) {
          ElMessage.error("单日总金额需大于0")
          return false
        }
        if (Number(formData.singeTotalAmountLimit) > Number(formData.activityTotalAmount)) {
          ElMessage.error("单日总金额不能大于活动总金额")
          return false
        }
      }
      if (!formData.hasSingeTotalNumberLimit) {
        formData.singeTotalNumberLimit = 0
      }
      else {
        if (isNullOrEmpty(formData.singeTotalNumberLimit)) {
          ElMessage.error("单日总笔数不能为空")
          return false
        }
        if (Number(formData.singeTotalNumberLimit) <= 0) {
          ElMessage.error("单日总笔数需大于0")
          return false
        }
        if (Number(formData.singeTotalNumberLimit) > Number(formData.activitiesTotalNumber)) {
          ElMessage.error("单日总笔数不能大于活动总笔数")
          return false
        }
      }

      if (formData.orderDeductionRatio > 100 || formData.orderDeductionRatio <= 0) {
        ElMessage.error("整单抵扣比率不能大于100或小于等于0")
        return false
      }
      if (formData.shops == null || formData.shops.length == 0) {
        ElMessage.error("请选择店铺")
        return false
      }
      var cRules = formData.cardRules.filter(rule => rule.hasSelect == true)
      if (cRules == null || cRules.length == 0) {
        ElMessage.error("请至少选择一个会员等级")
        return false
      }
      for (let item in formData.cardRules) {
        if (formData.cardRules[item].hasSelect === false) {
          continue
        }
        if (isNullOrEmpty(formData.cardRules[item].cashInRatio)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "抵现比例" + "不能为空")
          return false
        }
        if (formData.cardRules[item].cashInRatio <= 0) {
          ElMessage.error(formData.cardRules[item].cardTitle + "抵现比例" + "必须大于0")
          return false
        }
        if (isNullOrEmpty(formData.cardRules[item].cashNumberLimit)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "抵现笔数限制" + "不能为空")
          return false
        }
        if (isNullOrEmpty(formData.cardRules[item].singleShopNumberLimit)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单店笔数限制" + "不能为空")
          return false
        }
        //卡级 笔数 大于0，校验单店笔数配置
        if (Number(formData.cardRules[item].cashNumberLimit) > 0) {
          if (Number(formData.cardRules[item].singleShopNumberLimit) > Number(formData.cardRules[item].cashNumberLimit)) {
            ElMessage.error(formData.cardRules[item].cardTitle + "单店笔数限制" + "不能大于抵现笔数限制")
            return false
          }
        }
        //卡级抵扣金额限制
        var creditLimit = Number(formData.cardRules[item].creditLimit)
        if (isNullOrEmpty(formData.cardRules[item].creditLimit)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "抵现金额限制" + "不能为空")
          return false
        }
        if (formData.cardRules[item].creditLimit < 0) {
          ElMessage.error(formData.cardRules[item].cardTitle + "抵现金额限制" + "不能小于0")
          return false
        }
        //卡级单店金额限制
        var singleShopCreditLimit = Number(formData.cardRules[item].creditLimit)
        if (isNullOrEmpty(formData.cardRules[item].singleShopCreditLimit)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单店金额限制" + "不能为空")
          return false
        }
        if (formData.cardRules[item].singleShopCreditLimit < 0) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单店金额限制" + "不能小于0")
          return false
        }
        //卡级抵现金额大于0，校验单店抵现金额配置
        if (Number(formData.cardRules[item].creditLimit) > 0) {
          if (Number(formData.cardRules[item].creditLimit) < Number(formData.cardRules[item].singleShopCreditLimit)) {
            ElMessage.error(formData.cardRules[item].cardTitle + "单店金额限制" + "不能大于抵现金额限制")
            return false
          }
        }
        if (isNullOrEmpty(formData.cardRules[item].singleMinDeductionAmount)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能为空")
          return false
        }
        if (formData.cardRules[item].singleMinDeductionAmount < 0) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能小于0")
          return false
        }
        if (isNullOrEmpty(formData.cardRules[item].singleMaxDeductionAmount)) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能为空")
          return false
        }
        if (formData.cardRules[item].singleMaxDeductionAmount < 0) {
          ElMessage.error(formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能小于0")
          return false
        }
        if (creditLimit != 0) {
          if (Number(formData.cardRules[item].singleMaxDeductionAmount) > Number(formData.cardRules[item].creditLimit)) {
            ElMessage.error(formData.cardRules[item].cardTitle + "单笔最高抵扣金额" + "不能大于抵现金额限制")
            return false
          }
        }
        if (singleShopCreditLimit != 0) {
          if (Number(formData.cardRules[item].singleMinDeductionAmount) > Number(formData.cardRules[item].singleMaxDeductionAmount)) {
            ElMessage.error(formData.cardRules[item].cardTitle + "单笔最低抵扣金额" + "不能大于单笔最高抵扣金额")
            return false
          }
        }
      }
      UpdateIntegralDeductionRule(formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            var result = res.d.data
            if (result.success) {
              ElMessage({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  router.go(-1)
                }
              })
            } else {
              ElMessageBox.confirm("" + result.message + "；卡等级：" + result.cardTitles + "；商户名称：" + result.shopNames + " 产生规则冲突", "提示", {
                type: "warning"
              })
                .then(() => { })
                .catch(() => { })
            }
          } else {
            ElMessage.error(res.d.msg)
          }
        } else {
          ElMessage.error(res.e)
        }
      })
    } else {
      return false
    }
  })
}

//判断是否为空字符或null
const isNullOrEmpty = (value) => {
  if (value == null || String.prototype.trim.call(value) === "") {
    return true
  }
  else {
    return false
  }
}

// 生命周期
onMounted(() => {
  Object.assign(selectShop, {
    dialogVisible: false,
    SelectShop: []
  })
  formData.id = route.query.id || "0"
  getPointRule()
})
</script>
