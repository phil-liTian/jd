<template>
  <div class="app-container">
    <div class="filter-container">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="filter-item">
        <div class="content">
          <el-form ref="formDataRef" :model="formData" :rules="rules" label-width="170px" class="demo-ruleForm">
            <el-form-item label="活动名称：" prop="activityName" class="wd-600">
              <el-input v-model="activityNameRef" placeholder="活动名称" type="text" maxlength="20"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="活动描述：" prop="activityDescription" class="wd-600">
              <QuillEditor id="ydg01" ref="textRef" :maxlength="4000"
                v-model="formData.activityDescription" class="myQuillEditor wd-600" />
            </el-form-item>

            <el-form-item label="活动时间：" class="wd-600" prop="activityBegin">
              <customDateTime ref="custombeginEndRef" :model-value="formData"
                beginKey="activityBegin" endKey="activityEnd" @update:modelValue="handleDateTimeUpdate" />
            </el-form-item>

            <el-form-item label="" class="wd-600" prop="hasAvailableWeek">
              <el-checkbox v-model="hasAvailableWeek">可用时段</el-checkbox>
            </el-form-item>
            <el-form-item label="" class="wd-900" v-if="hasAvailableWeek" prop="weekDays">
              <el-checkbox-group v-model="weekDaysRef">
                <el-checkbox v-for="week in weeks" :label="week.value" :key="week.value">{{ week.label }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <el-form-item label="" class="wd-600" prop="hasAvailableTime">
              <el-checkbox v-model="hasAvailableTime">每日可用时段</el-checkbox>
            </el-form-item>

            <el-form-item label="" class="wd-600" v-if="hasAvailableTime" prop="availableTime">
              <el-time-picker is-range v-model="availableTime" @change="datetimeChange" :format="'HH:mm'"
                range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间" placeholder="选择时间范围">
              </el-time-picker>
            </el-form-item>

            <el-form-item label="整单抵扣比率：" prop="orderDeductionRatio" class="wd-600">
              <el-input @input="limitInput($event, 'orderDeductionRatio')" v-model="orderDeductionRatioRef"
                placeholder="请输入折扣比率" style="width:100px" type="Number"></el-input>
              <span style="margin-left: 8px;">%</span>
            </el-form-item>

            <el-form-item label="活动总金额：" prop="activityTotalAmount" class="wd-600">
              <el-input @input="limitInput($event, 'activityTotalAmount')" v-model="activityTotalAmountRef"
                placeholder="0表示不限制" style="width:100px" type="Number"></el-input>
              <el-checkbox style="margin-right:20px;margin-left: 20px;"
                v-model="hasSingeTotalAmountLimitRef">单日总金额数：</el-checkbox>
              <el-input v-if="hasSingeTotalAmountLimitRef" @input="limitInput($event, 'singeTotalAmountLimit')"
                v-model="singeTotalAmountLimitRef" placeholder="0表示不限制" style="width:100px"
                type="Number"></el-input>
            </el-form-item>


            <el-form-item label="活动总笔数：" prop="activitiesTotalNumber" class="wd-600">
              <el-input @input="limitInput($event, 'activitiesTotalNumber')" v-model="activitiesTotalNumberRef"
                placeholder="0表示不限制" style="width:100px" type="Number"></el-input>
              <el-checkbox style="margin-right:20px;margin-left: 20px;"
                v-model="hasSingeTotalNumberLimitRef">单日总笔数：</el-checkbox>
              <el-input v-if="hasSingeTotalNumberLimitRef" @input="limitInput($event, 'singeTotalNumberLimit')"
                v-model="singeTotalNumberLimitRef" placeholder="0表示不限制" style="width:100px"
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

            <el-form-item label="单日卡级规则：" label-width="170px" v-if="formData.cardRules && formData.cardRules.length !== 0">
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
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
              <el-button @click="router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>

        </div>
      </div>
    </div>

    <SelectShopComponent @OK="SelectShopOk" :model-value="selectShop" @update:modelValue="handleSelectShopUpdate"></SelectShopComponent>

  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, defineOptions, nextTick, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import customDateTime from "@/components/customDateTimeV2/index.vue"
import QuillEditor from "@/components/QuillEditor/index.vue"
import SelectShopComponent from "@/components/selectShop/index.vue"
import moment from "moment"
import { GetIntegralDeductionRuleDetail, UpdateIntegralDeductionRule } from "@/api/point-api"

// 定义组件选项
defineOptions({
  name: 'RuleEdit'
})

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

// 独立的复选框状态
const hasAvailableWeek = ref(false)
const hasAvailableTime = ref(false)

// 独立的 weekDays 数组
const weekDaysRef = ref([])

// 独立的活动名称状态
const activityNameRef = ref("")

// 独立的复选框状态 - 单日限制
const hasSingeTotalAmountLimitRef = ref(false)
const hasSingeTotalNumberLimitRef = ref(false)

// 独立的数字输入框状态
const orderDeductionRatioRef = ref("")
const activityTotalAmountRef = ref("")
const activitiesTotalNumberRef = ref("")
const singeTotalAmountLimitRef = ref("")
const singeTotalNumberLimitRef = ref("")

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
  hasUploadImage: false,
  activityDescription: "",
  activityBegin: "",
  activityEnd: "",
  hasAvailableWeek: false,
  weekDays: [],
  hasAvailableTime: false,
  availableTimeBegin: "",
  availableTimeEnd: "",
  orderDeductionRatio: "",
  activityTotalAmount: "",
  hasSingeTotalAmountLimit: false,
  singeTotalAmountLimit: "",
  activitiesTotalNumber: "",
  hasSingeTotalNumberLimit: false,
  singeTotalNumberLimit: "",
  cardRules: []
})

// 同步独立 ref 变量与 formData
watch(hasAvailableWeek, (newVal) => {
  formData.hasAvailableWeek = newVal
})

watch(hasAvailableTime, (newVal) => {
  formData.hasAvailableTime = newVal
})

// 同步 weekDaysRef 与 formData.weekDays
watch(weekDaysRef, (newVal) => {
  formData.weekDays = [...newVal] // 使用展开运算符确保数组更新
}, { deep: true })

watch(() => formData.weekDays, (newVal) => {
  if (JSON.stringify(newVal) !== JSON.stringify(weekDaysRef.value)) {
    weekDaysRef.value = [...newVal]
  }
}, { deep: true })

// 同步 activityNameRef 与 formData.activityName
watch(activityNameRef, (newVal) => {
  formData.activityName = newVal
})

watch(() => formData.activityName, (newVal) => {
  if (newVal !== activityNameRef.value) {
    activityNameRef.value = newVal
  }
})

// 同步单日总金额数复选框
watch(hasSingeTotalAmountLimitRef, (newVal) => {
  formData.hasSingeTotalAmountLimit = newVal
})

watch(() => formData.hasSingeTotalAmountLimit, (newVal) => {
  if (newVal !== hasSingeTotalAmountLimitRef.value) {
    hasSingeTotalAmountLimitRef.value = newVal
  }
})

// 同步单日总笔数复选框
watch(hasSingeTotalNumberLimitRef, (newVal) => {
  formData.hasSingeTotalNumberLimit = newVal
})

watch(() => formData.hasSingeTotalNumberLimit, (newVal) => {
  if (newVal !== hasSingeTotalNumberLimitRef.value) {
    hasSingeTotalNumberLimitRef.value = newVal
  }
})

// 同步数字输入框
watch(orderDeductionRatioRef, (newVal) => {
  formData.orderDeductionRatio = newVal
})

watch(() => formData.orderDeductionRatio, (newVal) => {
  if (newVal !== orderDeductionRatioRef.value) {
    orderDeductionRatioRef.value = newVal
  }
})

watch(activityTotalAmountRef, (newVal) => {
  formData.activityTotalAmount = newVal
})

watch(() => formData.activityTotalAmount, (newVal) => {
  if (newVal !== activityTotalAmountRef.value) {
    activityTotalAmountRef.value = newVal
  }
})

watch(activitiesTotalNumberRef, (newVal) => {
  formData.activitiesTotalNumber = newVal
})

watch(() => formData.activitiesTotalNumber, (newVal) => {
  if (newVal !== activitiesTotalNumberRef.value) {
    activitiesTotalNumberRef.value = newVal
  }
})

// 同步单日总金额数
watch(singeTotalAmountLimitRef, (newVal) => {
  formData.singeTotalAmountLimit = newVal
})

watch(() => formData.singeTotalAmountLimit, (newVal) => {
  if (newVal !== singeTotalAmountLimitRef.value) {
    singeTotalAmountLimitRef.value = newVal
  }
})

// 同步单日总笔数
watch(singeTotalNumberLimitRef, (newVal) => {
  formData.singeTotalNumberLimit = newVal
})

watch(() => formData.singeTotalNumberLimit, (newVal) => {
  if (newVal !== singeTotalNumberLimitRef.value) {
    singeTotalNumberLimitRef.value = newVal
  }
})

// 监听 selectShop 的变化
watch(() => selectShop.SelectShop, (newVal) => {
  if (newVal && newVal.length > 0) {
    // 自动更新 formData.shops
    formData.shops = newVal.map(x => ({
      id: x.id,
      name: x.name
    }))
  } else {
    // 如果没有选中商户，清空 formData.shops
    formData.shops = []
  }
}, { deep: true })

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
const debugCheckbox = async (field, value) => {
  console.log(`Checkbox ${field} clicked, new value:`, value, 'formData value before:', formData[field])
  // 强制更新 formData 中的值
  formData[field] = value
  console.log(`formData value after:`, formData[field])
  
  // 使用 nextTick 强制重新渲染
  await nextTick()
  console.log(`After nextTick, formData.${field}:`, formData[field])
}

const handleDateTimeUpdate = (newValue) => {
  Object.assign(formData, newValue)
  
  // 手动触发表单验证
  if (formDataRef.value) {
    formDataRef.value.clearValidate(['activityBegin', 'activityEnd'])
  }
}

const datetimeChange = (val) => {
  console.log(val)
  if (val && val.length == 2) {
    if (val[0] && val[1]) {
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
  const processedValue = 
    ("" + value) // 第一步：转成字符串
      .replace(/[^\d.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
      .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
      .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
      .match(/^\d*(\.?\d{0,2})/g)[0] || "" // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数

  let finalValue = processedValue
  if (finalValue.length >= 10) {
    finalValue = finalValue.slice(0, 9)
  }

  // 更新 formData
  formData[name] = finalValue

  // 同时更新对应的 ref 变量
  if (name === 'orderDeductionRatio') {
    orderDeductionRatioRef.value = finalValue
  } else if (name === 'activityTotalAmount') {
    activityTotalAmountRef.value = finalValue
  } else if (name === 'activitiesTotalNumber') {
    activitiesTotalNumberRef.value = finalValue
  } else if (name === 'singeTotalAmountLimit') {
    singeTotalAmountLimitRef.value = finalValue
  } else if (name === 'singeTotalNumberLimit') {
    singeTotalNumberLimitRef.value = finalValue
  }
}

const SelectShopOk = (selectedShops) => {
  // 优先使用传入的参数，如果没有则使用 selectShop.SelectShop
  const shops = selectedShops || selectShop.SelectShop || []
  
  if (!shops || shops.length === 0) {
    ElMessage.warning("未选择商户")
    return
  }
  
  // 更新 formData.shops
  formData.shops = shops.map(x => ({
    id: x.id,
    name: x.name
  }))
  
  ElMessage.success(`已选择 ${formData.shops.length} 家商户`)
}

const handleSelectShopUpdate = (newValue) => {
  // 直接更新 selectShop
  Object.assign(selectShop, newValue)
  
  // 如果有选中的商户，立即更新 formData.shops
  if (newValue.SelectShop && newValue.SelectShop.length > 0) {
    formData.shops = newValue.SelectShop.map(x => ({
      id: x.id,
      name: x.name
    }))
  }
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
            // 确保数组属性不为 null
            if (formData.weekDays == null) {
              formData.weekDays = []
            }
            if (formData.cardRules == null) {
              formData.cardRules = []
            }
            if (formData.shops == null) {
              formData.shops = []
            }
            // 确保布尔值属性不为 null
            if (formData.hasAvailableWeek == null) {
              formData.hasAvailableWeek = false
            }
            if (formData.hasAvailableTime == null) {
              formData.hasAvailableTime = false
            }
            if (formData.hasSingeTotalAmountLimit == null) {
              formData.hasSingeTotalAmountLimit = false
            }
            if (formData.hasSingeTotalNumberLimit == null) {
              formData.hasSingeTotalNumberLimit = false
            }
            if (formData.hasUploadImage == null) {
              formData.hasUploadImage = false
            }
            
            // 同步到独立的 ref 变量
            hasAvailableWeek.value = formData.hasAvailableWeek
            hasAvailableTime.value = formData.hasAvailableTime
            weekDaysRef.value = [...formData.weekDays] // 同步 weekDays 数据
            activityNameRef.value = formData.activityName // 同步活动名称数据
            hasSingeTotalAmountLimitRef.value = formData.hasSingeTotalAmountLimit // 同步单日总金额数
            hasSingeTotalNumberLimitRef.value = formData.hasSingeTotalNumberLimit // 同步单日总笔数
            orderDeductionRatioRef.value = formData.orderDeductionRatio // 同步整单抵扣比率
            activityTotalAmountRef.value = formData.activityTotalAmount // 同步活动总金额
            activitiesTotalNumberRef.value = formData.activitiesTotalNumber // 同步活动总笔数
            singeTotalAmountLimitRef.value = formData.singeTotalAmountLimit // 同步单日总金额限制
            singeTotalNumberLimitRef.value = formData.singeTotalNumberLimit // 同步单日总笔数限制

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
      loading.value = false
    })
    .catch(error => {
      loading.value = false
      ElMessage.error("获取数据失败")
    })
}

const createSelectShopId = (shops) => {
  return shops.map(shop => ({
    id: shop.id,
    name: shop.name,
    checked: true
  }))
}

const isNullOrEmpty = (value) => {
  return value === null || value === undefined || value === ""
}

const submitForm = () => {
  formDataRef.value.validate(valid => {
    if (valid) {
      if (!formData.hasSingeTotalAmountLimit) {
        formData.singeTotalAmountLimit = 0
      }
      if (!formData.hasSingeTotalNumberLimit) {
        formData.singeTotalNumberLimit = 0
      }

      if (formData.hasSingeTotalAmountLimit) {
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

      if (formData.hasSingeTotalNumberLimit) {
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

      if (formData.hasAvailableWeek) {
        if (formData.weekDays.length == 0) {
          ElMessage.error("请选择可用时间段【周】")
          return false
        }
      }

      if (formData.orderDeductionRatio > 100 || formData.orderDeductionRatio <= 0) {
        ElMessage.error("整单抵扣比率不能大于100或小于等于0")
        return false
      }


      loading.value = true
      UpdateIntegralDeductionRule(formData).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data) {
            const result = response.d.data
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
            ElMessage.error(response.d.msg)
          }
        } else {
          ElMessage.error(response.e)
        }
        loading.value = false
      }).catch(error => {
        loading.value = false
        ElMessage.error("保存失败")
      })
    } else {
      return false
    }
  })
}

onMounted(() => {
  const title = route.meta.title
  document.title = title
  formData.id = route.query.id
  getPointRule()
})
</script>

<style lang="scss" scoped>
.app-container {
  padding: 20px;
}

.filter-container {
  margin-bottom: 20px;
}

.filter-item {
  margin-bottom: 10px;
}

.content {
  background: white;
  padding: 20px;
  border-radius: 4px;
}

.wd-600 {
  width: 600px;
}

.wd-800 {
  width: 800px;
}

.wd-900 {
  width: 900px;
}

.wd-80 {
  width: 80px;
}

.spanInput {
  font-size: 12px;
}

.myQuillEditor {
  :deep(.ql-editor) {
    min-height: 150px;
  }
}
</style>
