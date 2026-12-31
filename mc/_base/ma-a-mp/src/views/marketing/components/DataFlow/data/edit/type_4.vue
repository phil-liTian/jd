<template>
  <el-form ref="ruleformRef" :model="form" :rules="rulesform" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <template v-if="type === 1 || type === 2">
      <el-form-item label="营销对象：">
        <div style="width: 100%">
          <div>
            <el-select style="width: 140px; margin-bottom: 10px" v-model="form.eventRule.targetType" @change="handleChange">
              <el-option v-for="(item, index) in optionsList" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </div>
          <template v-if="form.eventRule.targetType === 1">
            <div class="dis_flex text-color-secondary">
              <el-checkbox v-model="form.eventRule.reverseType">反选标签</el-checkbox>（即营销对象排除所选标签用户）
            </div>
            <Tag v-model="form.eventRule.targetTags" :disabled="readonly"></Tag>
            <el-form-item v-if="!form.eventRule?.targetTags?.length" prop="eventRule.targetTags" class="is-no-asterisk"></el-form-item>
          </template>
          <template v-if="form.eventRule.targetType === 3">
            <Condition
              ref="conditionRef"
              v-model:operator="form.eventRule.userConditionGroup.operator"
              v-model:conditions="form.eventRule.userConditionGroup.conditions"
              :prop-conditions="condition.userConditionProps"
              :prop-operators="condition.valTypeOperators"
              :prop-datevals="condition.valTypeDate"
              :sendEvent="form.eventRule.sendEvent"
              :disabled="readonly"
            ></Condition>
            <el-form-item
              v-if="!form.eventRule?.userConditionGroup?.conditions?.length"
              prop="eventRule.userConditionGroup.conditions"
              class="is-no-asterisk"
            ></el-form-item>
          </template>
          <template v-if="form.eventRule.targetType === 4">
            <div class="dis_flex text-color-secondary">
              <el-checkbox v-model="form.eventRule.reverseType">反选勋章</el-checkbox>（即营销对象排除所选勋章用户）
            </div>
            <Medal v-model="form.eventRule.targetMedals" :disabled="readonly"></Medal>
            <el-form-item v-if="!form.eventRule?.targetMedals?.length" prop="eventRule.targetMedals" class="is-no-asterisk"></el-form-item>
          </template>
        </div>
      </el-form-item>
      <!-- 黑名单 -->
      <BlackList v-model="form.openBlackList"></BlackList>
    </template>
    <template v-if="type === 1">
      <el-form-item label="营销规则：">
        <div>
          <el-radio-group v-model="type" disabled>
            <el-radio style="margin-right: 7px" label="单事件营销" :value="1"></el-radio>
            <el-radio style="margin-right: 7px" label="多事件营销" :value="2"></el-radio>
          </el-radio-group>

          <div>
            <el-select style="width: 260px; margin-bottom: 10px" v-model="form.eventRule.sendEvent" disabled filterable placeholder="请选择">
              <el-option v-for="item in optionsMarketingEvents" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </div>

          <!-- 规则 -->
          <div v-show="form.eventRule.sendEvent">
            <Rule
              v-model:operator="form.eventRule.eventRuleFiltersOp"
              v-model:conditions="form.eventRule.eventRuleFilters"
              :ruleevent="getEventData(form.eventRule.sendEvent)"
              :guid="props.data.id"
              :disabled="readonly"
              :event="form.eventRule.sendEvent"
            ></Rule>
          </div>
        </div>
      </el-form-item>
      <el-form-item label="营销条件：">
        <Condition
          ref="conditionRef1"
          v-model:operator="form.eventRule.sendEventConditionGroup.operator"
          v-model:conditions="form.eventRule.sendEventConditionGroup.conditions"
          :prop-conditions="getMarketingCondition(form.eventRule.sendEvent)"
          :prop-operators="condition.valTypeOperators"
          :prop-datevals="condition.valTypeDate"
          :sendEvent="form.eventRule.sendEvent"
          :disabled="readonly"
        ></Condition>
      </el-form-item>
    </template>
    <template v-if="type === 2">
      <el-form-item label="营销规则：">
        <div>
          <el-radio-group v-model="type" disabled>
            <el-radio style="margin-right: 7px" label="单事件营销" :value="1"></el-radio>
            <el-radio style="margin-right: 7px" label="多事件营销" :value="2"></el-radio>
          </el-radio-group>

          <div class="dis_flex" style="margin-bottom: 10px">
            <el-select v-model="form.eventRule.scene" style="width: 100px">
              <el-option v-for="(item, index) in optionsList3" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
            <el-select v-model="form.eventRule.sendType" style="width: 200px; margin-left: 5px">
              <el-option v-for="(item, index) in optionsList4" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
            <el-popover placement="bottom-start" :width="200">
              <template #reference>
                <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
              </template>
              <template #default>
                单日：会员在一天内发生多个行为事件，即可触发营销。 <br />
                单周：会员在一个自然周内（周一至周日）发生多个行为事件，即可触发营销。 <br />
                单月：会员在一个自然月内发生多个行为事件，即可触发营销。 <br />
                自定义：用户在营销计划有效期内满足配置的营销规则即可触发，自定义多事件营销的有效期不超过90天。 <br />
              </template>
            </el-popover>
          </div>

          <div class="events-list">
            <div class="events-item" v-for="(item, index) in form.multiEventRules" :key="index">
              <div class="events-item-sort" v-if="form.eventRule.sendType === 'meand'">
                <el-button type="primary" link v-if="index !== 0" @click="handleSort('up', index)"> 上移 </el-button>
                <el-button type="primary" link v-if="index !== form.multiEventRules.length - 1" @click="handleSort('down', index)"> 下移 </el-button>
              </div>
              <div>
                <el-select
                  style="width: 200px; margin-bottom: 10px"
                  v-model="item.sendEvent"
                  filterable
                  placeholder="请选择"
                  @change="handleChangeMutiEvents($event, index)"
                >
                  <el-option v-for="item2 in getFilterEventsOptions(item.sendEvent)" :key="item2.code" :label="item2.name" :value="item2.code" />
                </el-select>
              </div>
              <div v-show="item.sendEvent">
                <!-- 规则 -->
                <Rule
                  :ref="setRuleItemRef(index)"
                  :ruleevent="getEventData(item.sendEvent)"
                  v-model:operator="item.eventRuleFiltersOp"
                  v-model:conditions="item.eventRuleFilters"
                  :disabled="readonly"
                  :event="item.sendEvent"
                ></Rule>
                <!-- 条件 -->
                <Condition
                  :ref="setConditionItemRef(index)"
                  v-model:operator="item.sendEventConditionGroup.operator"
                  v-model:conditions="item.sendEventConditionGroup.conditions"
                  :prop-conditions="getMarketingCondition(item.sendEvent)"
                  :prop-operators="condition.valTypeOperators"
                  :prop-datevals="condition.valTypeDate"
                  :sendEvent="item.sendEvent"
                  :disabled="readonly"
                ></Condition>
              </div>
            </div>
          </div>

          <div>
            <el-button class="addBtn" type="primary" link @click="addEvents" v-if="form.multiEventRules.length !== sendEvents.length">+ 添加事件</el-button>
          </div>
        </div>
      </el-form-item>
    </template>
    <template v-if="type === 1 || type === 2">
      <el-form-item label="营销限制：">
        <div>
          <div>
            <el-checkbox v-model="checkBox1" label="单用户次数限制" @change="handleCheckBox1"></el-checkbox>
            <div v-if="checkBox1 && form.eventRule.planLimit">
              <div class="check-box-inner">
                每人
                <el-select @change="handleChangeLimit" v-model="form.eventRule.planLimit.limitCycle" style="width: 100px"
                  ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
                ></el-select>
                可触发
                <el-input
                  style="width: 60px"
                  v-model.number="form.eventRule.planLimit.cycleLimitTimes"
                  v-input.int
                  @input="handleInputLimit"
                  @blur="handleBlurLimit"
                >
                </el-input>
                次
                <el-popover placement="bottom-start" :content="getLimitValue('desc')">
                  <template #reference><Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
                </el-popover>
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                每人 活动期间 可触发
                <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.totalLimitTimes" v-input.int></el-input> 次
                <el-popover placement="bottom-start" content="单用户触发次数限制，0表示不限制">
                  <template #reference> <Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
                </el-popover>
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                每个手机号 活动期间 可触发
                <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.mobileLimitTimes" v-input.int></el-input> 次
                <el-popover placement="bottom-start" content="单个手机号触发次数限制，0表示不限制">
                  <template #reference> <Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
                </el-popover>
              </div>
              <template v-if="showPlateLimit">
                <div class="check-box-inner" style="margin-top: 10px">
                  每个车牌号
                  <el-select v-model="form.eventRule.planLimit.plateLimitCycle" style="width: 100px"
                    ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
                  ></el-select>
                  总共可触发
                  <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.plateCycleLimitTimes" v-input.int> </el-input> 次
                  <el-popover placement="bottom-start" content="单个车牌号触发次数限制，0表示不限制">
                    <template #reference><Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
                  </el-popover>
                </div>
                <div class="check-box-inner" style="margin-top: 10px">
                  每个车牌号 活动期间 可触发
                  <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.plateLimitTimes" v-input.int></el-input> 次
                  <el-popover placement="bottom-start" content="单个车牌号触发次数限制，0表示不限制">
                    <template #reference> <Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
                  </el-popover>
                </div>
              </template>
            </div>
          </div>
          <div style="margin-top: 15px">
            <el-checkbox v-model="checkBox2" label="营销计划次数限制" @change="handleCheckBox2"></el-checkbox>
            <div v-if="checkBox2 && form.eventRule.planLimit" style="font-size: 12px">
              <div class="check-box-inner">
                营销计划
                <el-select style="width: 100px" v-model="form.eventRule.planLimit.planLimitCycle"
                  ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
                ></el-select>
                总共可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.planCycleLimitTimes" v-input.int></el-input> 次
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                营销计划 活动期间 总共可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.planLimitTimes" v-input.int></el-input> 次
              </div>
            </div>
          </div>
          <div style="margin-top: 15px" v-if="showUserShopLimitLimit">
            <el-checkbox v-model="checkBox3" label="单店铺次数限制" @change="handleCheckBox3"></el-checkbox>
            <div v-if="checkBox3 && form.eventRule.planLimit" style="font-size: 12px">
              <div class="check-box-inner">
                每人 每个店铺
                <el-select style="width: 100px" v-model="form.eventRule.planLimit.userShopLimitCycle"
                  ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
                ></el-select>
                总共可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.userShopCycleLimitTimes" v-input.int></el-input> 次
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                每人 每个店铺 活动期间 总共可触发
                <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.userShopLimitTimes" v-input.int></el-input> 次
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                每个店铺
                <el-select style="width: 100px" v-model="form.eventRule.planLimit.shopLimitCycle"
                  ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
                ></el-select>
                总共可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.shopCycleLimitTimes" v-input.int></el-input> 次
              </div>
              <div class="check-box-inner" style="margin-top: 10px">
                每个店铺 活动期间 总共可触发 <el-input style="width: 60px" v-model.number="form.eventRule.planLimit.shopLimitTimes" v-input.int></el-input> 次
              </div>
            </div>
          </div>
        </div>
      </el-form-item>
      <el-form-item v-if="checkBox1 || checkBox2 || checkBox3" label=" ">
        <div class="text-color-regular" style="line-height: 1.5; color: #f00">
          若配置了营销限制，当用户营销次数达到上限后，后续营销动作不再执行（数据流均不会进入“ 是、否 ” 两个分支）
        </div>
      </el-form-item>
    </template>
  </el-form>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import Condition from '../../../Condition/index.vue'
import Rule from '../../../Rule/index.vue'
import Tag from '../../../Tag/index.vue'
import Medal from '../../../Medal/index.vue'
import BlackList from '../../../BlackList/edit.vue'
import Icon from '@/components/Icon.vue'
import useMarketStore from '@/stores/market'
import useGlobalStore from '@/stores/global'

const marketStore = useMarketStore()
const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  data: any
  modelValue: any
  isShow: boolean
}

const props = withDefaults(defineProps<Props>(), {
  data: {},
  modelValue: {},
  isShow: false,
})

const checkBox1 = ref(false)
const checkBox2 = ref(false)
const checkBox3 = ref(false)

const injectSendEvents = inject('sendEvents')
const sendEvents = computed(() => injectSendEvents.value)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleRefList = ref<any>([])
const setRuleItemRef = (index: number) => {
  return (el: any) => {
    if (el) {
      ruleRefList.value[index] = el
    }
  }
}

const ruleformRef = ref<FormInstance>()
const conditionRef = ref(null)
const conditionRef1 = ref(null)
const conditionRefList = ref<any>([])
const setConditionItemRef = (index: number) => {
  return (el: any) => {
    if (el) {
      conditionRefList.value[index] = el
    }
  }
}

const limitConfig = {
  sendEvents: ['PointModify', 'SendCoupon', 'CardVoucherRecieve'],
  rule: [
    {
      cycle: 'day',
      times: 20,
      desc: '单用户触发限制，必须大于0，小于等于20',
    },
    {
      cycle: 'week',
      times: 140,
      desc: '单用户触发限制，必须大于0，小于等于140',
    },
    {
      cycle: 'month',
      times: 600,
      desc: '单用户触发限制，必须大于0，小于等于600',
    },
    {
      cycle: 'season',
      times: 1800,
      desc: '单用户触发限制，必须大于0，小于等于1800',
    },
    {
      cycle: 'year',
      times: 7200,
      desc: '单用户触发限制，必须大于0，小于等于7200',
    },
  ],
}

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const rulesform = reactive<FormRules<RuleForm>>({
  'eventRule.targetTags': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 1 && !value?.length) {
          callback(new Error('请添加标签'))
        } else {
          callback()
        }
      },
    },
  ],
  'eventRule.userConditionGroup.conditions': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 3 && !value?.length) {
          callback(new Error('请添加属性条件'))
        } else {
          callback()
        }
      },
    },
  ],
  'eventRule.targetMedals': [
    {
      required: true,
      trigger: ['change', 'blur'],
      validator: (rule, value, callback) => {
        if (form.value?.eventRule?.targetType == 4 && !value?.length) {
          callback(new Error('请添加勋章'))
        } else {
          callback()
        }
      },
    },
  ],
})

watch(
  () => form.value.eventRule?.planLimit,
  (value) => {
    if (
      value?.cycleLimitTimes > 0 ||
      value?.totalLimitTimes > 0 ||
      value?.mobileLimitTimes > 0 ||
      value?.plateCycleLimitTimes > 0 ||
      value?.plateLimitTimes > 0 ||
      checkBox1.value
    ) {
      checkBox1.value = true
    } else {
      checkBox1.value = false
    }

    if (value?.planCycleLimitTimes > 0 || value?.planLimitTimes > 0 || checkBox2.value) {
      checkBox2.value = true
    } else {
      checkBox2.value = false
    }

    const isShop = value?.userShopCycleLimitTimes > 0 || value?.userShopLimitTimes > 0 || value?.shopCycleLimitTimes > 0 || value?.shopLimitTimes > 0
    if (isShop) {
      props.modelValue.eventRule.planLimit.isShop = true
    } else {
      // 如果商户限制有值，设置isShop为false
      if (value?.userShopCycleLimitTimes === 0) {
        props.modelValue.eventRule.planLimit.isShop = false
      }
    }

    if (isShop || checkBox3.value) {
      checkBox3.value = true
    } else {
      checkBox3.value = false
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

watch(
  () => form.value?.eventRule?.targetTags,
  (value) => {
    if (form.value?.eventRule?.targetType == 1 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.targetTags'])
    }
  },
  {
    deep: true,
  }
)

watch(
  () => form.value?.eventRule?.userConditionGroup?.conditions,
  (value) => {
    if (form.value?.eventRule?.targetType == 3 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.userConditionGroup.conditions'])
    }
  },
  {
    deep: true,
  }
)

watch(
  () => form.value?.eventRule?.targetMedals,
  (value) => {
    if (form.value?.eventRule?.targetType == 4 && value?.length) {
      ruleformRef?.value?.clearValidate(['eventRule.targetMedals'])
    }
  },
  {
    deep: true,
  }
)

const showPlateLimit = computed(() => {
  // 缴纳停车费、绑定车辆、车辆出入场
  return sendEvents.value.length === 1 && sendEvents.value.some((item) => ['PayParkBill', 'PlateBindChange', 'CarInOut'].includes(item))
})

const showUserShopLimitLimit = computed(() => {
  // 消费积分、电商商品购买
  return sendEvents.value.some((item) => ['ConsumeBonus', 'ECommercePurchase'].includes(item))
})

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, marketingEvents } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    marketingEvents: marketingEvents || [],
  }
})

const type = computed(() => {
  if (sendEvents.value.length === 0) {
    return 0
  } else if (sendEvents.value.length === 1) {
    return 1
  } else {
    return 2
  }
})

// 可选择的事件类型
const optionsMarketingEvents = computed(() => {
  return condition.value.marketingEvents.filter((item) => sendEvents.value.includes(item.code))
})

const optionsList = computed(() => {
  if (eventType.value === 1) {
    return [
      {
        label: '按标签筛选',
        value: 1,
      },
    ]
  } else if (eventType.value === 2) {
    const d = [
      {
        label: '全部用户',
        value: 2,
      },
      {
        label: '按标签筛选',
        value: 1,
      },
      {
        label: '按属性筛选',
        value: 3,
      },
    ]
    return isGroupProject.value || type.value === 2
      ? d
      : [
          ...d,
          {
            label: '按勋章筛选',
            value: 4,
          },
        ]
  } else if (eventType.value === 3) {
    return [
      {
        label: '按标签筛选',
        value: 1,
      },
      {
        label: '按属性筛选',
        value: 3,
      },
    ]
  }
})

const optionsList2 = reactive([
  {
    label: '每日',
    value: 'day',
  },
  {
    label: '每周',
    value: 'week',
  },
  {
    label: '每月',
    value: 'month',
  },
  {
    label: '每季度',
    value: 'season',
  },
  {
    label: '每年',
    value: 'year',
  },
])

const optionsList3 = reactive([
  {
    label: '单日',
    value: 'OneDayME',
  },
  {
    label: '单周',
    value: 'OneWeekME',
  },
  {
    label: '单月',
    value: 'OneMonthME',
  },
  {
    label: '自定义',
    value: 'DateRangeME',
  },
])

const optionsList4 = reactive([
  {
    label: '同时满足多个事件(有序)',
    value: 'meand',
  },
  {
    label: '同时满足多个事件(无序)',
    value: 'notmeand',
  },
  {
    label: '满足任意一个事件',
    value: 'meor',
  },
])

const getEventData = (sendEvent) => {
  return marketStore.eventSumUIData.find((item) => item.code === sendEvent) || {}
}

const handleChangeMutiEvents = (e, index) => {
  const targetItem = marketStore.eventSumUIData.find((item) => item.code === e)

  form.value.multiEventRules[index].eventRuleFiltersOp = 0
  form.value.multiEventRules[index].eventRuleFilters = []
  form.value.multiEventRules[index].sendEventConditionGroup.operator = 'and'
  form.value.multiEventRules[index].sendEventConditionGroup.conditions = []

  if (targetItem) {
    nextTick(() => {
      ruleRefList.value[index]?.addFilters()
      conditionRefList.value[index]?.addFilters()
    })
  }
}

const addEvents = () => {
  if (readonly.value) return
  form.value.multiEventRules.push({
    order: form.value.multiEventRules.length + 1,
    sendEvent: '',
    eventRuleFiltersOp: 0,
    eventRuleFilters: [],
    sendEventConditionGroup: {
      operator: 'and',
      conditions: [],
    },
  })
}

const getFilterEventsOptions = (value) => {
  const d = form.value.multiEventRules.filter((item) => item.sendEvent !== value).map((item) => item.sendEvent)
  return optionsMarketingEvents.value.filter((item) => !d.includes(item.code))
}

// 上移
function moveUp(arr, index) {
  if (index <= 0) {
    // 已经是第一个元素，无法上移
    return arr
  }

  const temp = arr[index]
  // 将当前元素与上一个元素交换
  arr[index] = arr[index - 1]
  arr[index - 1] = temp

  return arr
}

// 下移
function moveDown(arr, index) {
  if (index >= arr.length - 1) {
    // 已经是最后一个元素，无法下移
    return arr
  }

  const temp = arr[index]
  // 将当前元素与下一个元素交换
  arr[index] = arr[index + 1]
  arr[index + 1] = temp

  return arr
}

// 排序
const handleSort = (moveType: string, index: number) => {
  if (moveType === 'up') {
    moveUp(form.value.multiEventRules, index)
  } else if (moveType === 'down') {
    moveDown(form.value.multiEventRules, index)
  }
  // 更新排序
  form.value.multiEventRules.forEach((item, index) => {
    item.order = index + 1
  })
}

const handleCheckBox1 = (value) => {
  if (!value) {
    delete form.value.eventRule.planLimit.limitCycle
    delete form.value.eventRule.planLimit.cycleLimitTimes
    delete form.value.eventRule.planLimit.totalLimitTimes
    delete form.value.eventRule.planLimit.mobileLimitTimes
    delete form.value.eventRule.planLimit.plateLimitCycle
    delete form.value.eventRule.planLimit.plateCycleLimitTimes
    delete form.value.eventRule.planLimit.plateLimitTimes
    if (!Object.keys(form.value.eventRule.planLimit)?.length) {
      form.value.eventRule.planLimit = null
    }
  } else {
    if (!form.value.eventRule.planLimit) {
      form.value.eventRule.planLimit = {}
    }
    if (!form.value.eventRule.planLimit.limitCycle) {
      form.value.eventRule.planLimit.limitCycle = 'day'
    }
    form.value.eventRule.planLimit.cycleLimitTimes = 0
    form.value.eventRule.planLimit.totalLimitTimes = 0
    if (!form.value.eventRule.planLimit.plateLimitCycle) {
      form.value.eventRule.planLimit.plateLimitCycle = 'day'
    }
    form.value.eventRule.planLimit.plateCycleLimitTimes = 0
    form.value.eventRule.planLimit.plateLimitTimes = 0
    if (sendEvents.value.includes('OpenCard')) {
      // 开绑卡 手机号限制 默认1
      form.value.eventRule.planLimit.mobileLimitTimes = 1
    } else {
      form.value.eventRule.planLimit.mobileLimitTimes = 0
    }
    if (showPlateLimit.value) {
      // 车辆出入场 , 绑定车辆, 车辆缴费  车牌限制 默认1
      form.value.eventRule.planLimit.plateCycleLimitTimes = 1
    }
  }
}
const handleCheckBox2 = (value) => {
  if (!value) {
    delete form.value.eventRule.planLimit.planLimitCycle
    delete form.value.eventRule.planLimit.planCycleLimitTimes
    delete form.value.eventRule.planLimit.planLimitTimes
    if (!Object.keys(form.value.eventRule.planLimit)?.length) {
      form.value.eventRule.planLimit = null
    }
  } else {
    if (!form.value.eventRule.planLimit) {
      form.value.eventRule.planLimit = {}
    }
    if (!form.value.eventRule.planLimit.planLimitCycle) {
      form.value.eventRule.planLimit.planLimitCycle = 'day'
    }
    form.value.eventRule.planLimit.planCycleLimitTimes = 0
    form.value.eventRule.planLimit.planLimitTimes = 0
  }
}
const handleCheckBox3 = (value) => {
  if (!value) {
    delete form.value.eventRule.planLimit.userShopLimitCycle
    delete form.value.eventRule.planLimit.userShopCycleLimitTimes
    delete form.value.eventRule.planLimit.userShopLimitTimes
    delete form.value.eventRule.planLimit.shopLimitCycle
    delete form.value.eventRule.planLimit.shopCycleLimitTimes
    delete form.value.eventRule.planLimit.shopLimitTimes
    delete form.value.eventRule.planLimit.isShop
    if (!Object.keys(form.value.eventRule.planLimit)?.length) {
      form.value.eventRule.planLimit = null
    }
  } else {
    if (!form.value.eventRule.planLimit) {
      form.value.eventRule.planLimit = {}
    }
    if (!form.value.eventRule.planLimit.userShopLimitCycle) {
      form.value.eventRule.planLimit.userShopLimitCycle = 'day'
    }
    form.value.eventRule.planLimit.userShopCycleLimitTimes = 0
    form.value.eventRule.planLimit.userShopLimitTimes = 0
    if (!form.value.eventRule.planLimit.shopLimitCycle) {
      form.value.eventRule.planLimit.shopLimitCycle = 'day'
    }
    form.value.eventRule.planLimit.shopCycleLimitTimes = 0
    form.value.eventRule.planLimit.shopLimitTimes = 0
    form.value.eventRule.planLimit.isShop = false
  }
}

const getMarketingCondition = (code) => {
  const d = condition.value.marketingEvents?.find((item) => item.code === code)?.props || []
  return d
}

const handleChange = () => {
  form.value.eventRule.targetTags = []
  form.value.eventRule.targetMedals = []
  form.value.eventRule.reverseType = false
  form.value.eventRule.userConditionGroup = {
    conditions: [],
    operator: 'and',
  }
}

const getLimitValue = (name: any) => {
  const defaultLimit = {
    times: 0,
    desc: '单用户触发限制，0表示不限制',
  }
  const isMatch = sendEvents.value.some((item) => limitConfig.sendEvents.includes(item))
  if (isMatch) {
    const findItem = limitConfig.rule.find((item) => item.cycle === form.value.eventRule.planLimit.limitCycle)
    if (findItem) {
      return findItem[name]
    }
  }
  return defaultLimit[name]
}

const handleInputLimit = () => {
  const limitValue = getLimitValue('times')
  if (limitValue > 0) {
    if (form.value.eventRule.planLimit.cycleLimitTimes > limitValue) {
      form.value.eventRule.planLimit.cycleLimitTimes = limitValue
    }
  }
}

const handleBlurLimit = () => {
  const limitValue = getLimitValue('times')
  if (form.value.eventRule.planLimit.cycleLimitTimes === '') {
    if (limitValue > 0) {
      form.value.eventRule.planLimit.cycleLimitTimes = 1
    } else {
      form.value.eventRule.planLimit.cycleLimitTimes = 0
    }
  }
}

const handleChangeLimit = () => {
  const limitValue = getLimitValue('times')
  if (form.value.eventRule.planLimit.cycleLimitTimes > limitValue) {
    form.value.eventRule.planLimit.cycleLimitTimes = limitValue
  }
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      if (type.value === 1) {
        if (form.value.eventRule.targetType === 3) {
          const isValid = await conditionRef.value.validateForm()
          const isValid1 = await conditionRef1.value.validateForm()
          if (isValid && isValid1) {
            callback && callback()
          }
        } else {
          const isValid1 = await conditionRef1.value.validateForm()
          if (isValid1) {
            callback && callback()
          }
        }
      } else if (type.value === 2) {
        if (conditionRefList.value.length) {
          let isTrue = true
          for (let i = 0; i < conditionRefList.value.length - 1; i++) {
            isTrue = await conditionRefList.value[i].validateForm()
            if (!isTrue) break
          }
          if (isTrue) {
            callback && callback()
          }
        } else {
          callback && callback()
        }
      } else {
        callback && callback()
      }
    }
  })
}

const validateForm = (cb: any) => {
  submitForm(ruleformRef.value, cb)
}

defineExpose({
  validateForm,
})
</script>

<style lang="scss" scoped>
.events-list {
  .events-item {
    position: relative;
    padding: 40px 20px;
    border: 1px solid #ddd;
    .events-item-sort {
      position: absolute;
      top: 0;
      right: 10px;
    }
    & + .events-item {
      border-top: 0;
    }
  }
}
</style>
