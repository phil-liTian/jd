<template>
  <div class="node-content">
    <template v-if="props.modelValue.eventRule.targetType">
      <div class="title">营销对象{{ props.modelValue.eventRule.targetType ? ' (' + getTypeName(props.modelValue.eventRule.targetType) + ')' : '' }}</div>
      <div class="desc" v-if="props.modelValue.eventRule.targetType === 1" v-html="getTag(props.modelValue.eventRule.targetTags)"></div>
      <div
        v-if="props.modelValue.eventRule.targetType === 3"
        v-html="getCondition(props.modelValue.eventRule.userConditionGroup.operator, props.modelValue.eventRule.userConditionGroup.conditions)"
      ></div>
      <div class="desc" v-if="props.modelValue.eventRule.targetType === 4" v-html="getMedal(props.modelValue.eventRule.targetMedals)"></div>
      <!-- 黑名单 -->
      <BlackList v-if="props.modelValue.openBlackList"></BlackList>
    </template>
    <template v-if="props.modelValue.multiEventRules?.length">
      <div class="title">营销规则</div>
      <div class="desc">{{ getSceneName(props.modelValue.eventRule.scene) }} {{ getSendTypeName(props.modelValue.eventRule.sendType) }}</div>
      <div class="node-event-list" v-if="props.modelValue.multiEventRules?.length">
        <div class="node-event-item" v-for="(item, index) in props.modelValue.multiEventRules" :key="index">
          <div class="tag" v-if="getSendEventName(item.sendEvent)">{{ getSendEventName(item.sendEvent) }}</div>
          <div v-html="getRule(item.eventRuleFiltersOp, item.eventRuleFilters, item.sendEvent)"></div>
          <template v-if="item.sendEventConditionGroup.conditions?.length">
            <div class="title">营销条件</div>
            <div v-html="getCondition(item.sendEventConditionGroup.operator, item.sendEventConditionGroup.conditions, item.sendEvent)"></div>
          </template>
        </div>
      </div>
    </template>
    <template v-else>
      <template v-if="props.modelValue.eventRule.eventRuleFilters?.length">
        <div class="title">营销规则</div>
        <div
          v-html="getRule(props.modelValue.eventRule.eventRuleFiltersOp, props.modelValue.eventRule.eventRuleFilters, props.modelValue.eventRule.sendEvent)"
        ></div>
      </template>
      <template v-if="props.modelValue.eventRule.sendEventConditionGroup?.conditions?.length">
        <div class="title">营销条件</div>
        <div
          v-html="
            getCondition(
              props.modelValue.eventRule.sendEventConditionGroup?.operator,
              props.modelValue.eventRule.sendEventConditionGroup?.conditions,
              props.modelValue.eventRule.sendEvent
            )
          "
        ></div>
      </template>
    </template>
    <template
      v-if="
        props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.totalLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.planCycleLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.mobileLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.plateCycleLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.plateLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.planLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.userShopCycleLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.userShopLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.shopCycleLimitTimes > 0 ||
        props.modelValue.eventRule.planLimit?.shopLimitTimes > 0
      "
    >
      <div class="title">营销限制</div>
      <template v-if="props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0 || props.modelValue.eventRule.planLimit?.totalLimitTimes > 0">
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.cycleLimitTimes > 0">
          每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.limitCycle) }}</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.cycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.totalLimitTimes > 0">
          每人 <span style="color: #45a697">活动期间</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.totalLimitTimes }}</span> 次
        </div>
      </template>

      <template v-if="props.modelValue.eventRule.planLimit?.mobileLimitTimes > 0">
        <div class="desc">
          每个手机号 <span style="color: #45a697">活动期间</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.mobileLimitTimes }}</span> 次
        </div>
      </template>

      <template
        v-if="showPlateLimit && (props.modelValue.eventRule.planLimit?.plateCycleLimitTimes > 0 || props.modelValue.eventRule.planLimit?.plateLimitTimes > 0)"
      >
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.plateCycleLimitTimes > 0">
          每个车牌号
          <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.plateLimitCycle) }}</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.plateCycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.plateLimitTimes > 0">
          每个车牌号 <span style="color: #45a697">活动期间</span> 可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.plateLimitTimes }}</span> 次
        </div>
      </template>

      <template v-if="props.modelValue.eventRule.planLimit?.planCycleLimitTimes > 0 || props.modelValue.eventRule.planLimit?.planLimitTimes > 0">
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.planCycleLimitTimes > 0">
          营销计划 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.planLimitCycle) }}</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.planCycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.planLimitTimes > 0">
          营销计划 <span style="color: #45a697">活动期间</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.planLimitTimes }}</span> 次
        </div>
      </template>

      <template
        v-if="
          showUserShopLimitLimit &&
          (props.modelValue.eventRule.planLimit?.userShopCycleLimitTimes > 0 ||
            props.modelValue.eventRule.planLimit?.userShopLimitTimes > 0 ||
            props.modelValue.eventRule.planLimit?.shopCycleLimitTimes > 0 ||
            props.modelValue.eventRule.planLimit?.shopLimitTimes > 0)
        "
      >
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.userShopCycleLimitTimes > 0">
          每人每个店铺 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.userShopLimitCycle) }}</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.userShopCycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.userShopLimitTimes > 0">
          每人每个店铺 <span style="color: #45a697">活动期间</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.userShopLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.shopCycleLimitTimes > 0">
          每个店铺 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.eventRule.planLimit?.shopLimitCycle) }}</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.shopCycleLimitTimes }}</span> 次
        </div>
        <div class="desc" v-if="props.modelValue.eventRule.planLimit?.shopLimitTimes > 0">
          每个店铺 <span style="color: #45a697">活动期间</span> 总共可触发
          <span style="color: #e6a23c">{{ props.modelValue.eventRule.planLimit?.shopLimitTimes }}</span> 次
        </div>
      </template>
    </template>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil'
import useMarketStore from '@/stores/market'
import BlackList from '../../../BlackList/display.vue'

const marketStore = useMarketStore()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const injectSendEvents = inject('sendEvents')
const sendEvents = computed(() => injectSendEvents.value)

const optionsList = reactive([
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
  {
    label: '按勋章筛选',
    value: 4,
  },
])

const optionsLimitCycle = reactive([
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

const optionsScene = reactive([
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

const optionsSendType = reactive([
  // {
  //   label: '单事件',
  //   value: 'event',
  // },
  {
    label: '同时满足多个事件(有序)', //'多事件且有序',
    value: 'meand',
  },
  {
    label: '满足任意一个事件', //'多事件或',
    value: 'meor',
  },
  {
    label: '同时满足多个事件(无序)', //'多事件且无序',
    value: 'notmeand',
  },
])

const showPlateLimit = computed(() => {
  // 缴纳停车费、绑定车辆、车辆出入场
  return sendEvents.value.length === 1 && sendEvents.value.some((item) => ['PayParkBill', 'PlateBindChange', 'CarInOut'].includes(item))
})

const showUserShopLimitLimit = computed(() => {
  // 消费积分、电商商品购买
  return sendEvents.value.some((item) => ['ConsumeBonus', 'ECommercePurchase'].includes(item))
})

const condition = computed(() => {
  const { valTypeOperators, valTypeDate, userConditionProps, marketingEvents, valTypeUserDate } = marketStore.eventData
  return {
    valTypeOperators: valTypeOperators || [],
    valTypeDate: valTypeDate || [],
    userConditionProps: userConditionProps || [],
    marketingEvents: marketingEvents || [],
    valTypeUserDate: valTypeUserDate || [],
  }
})

const getSendEventName = (id) => {
  return marketStore.sendEvents.find((item) => item.id === id)?.name
}

const getTypeName = (value) => {
  return optionsList.find((item) => item.value === value)?.label
}

const getLimitCycleName = (value) => {
  return optionsLimitCycle.find((item) => item.value === value)?.label
}

const getSceneName = (value) => {
  return optionsScene.find((item) => item.value === value)?.label
}

const getSendTypeName = (value) => {
  return optionsSendType.find((item) => item.value === value)?.label
}

const getRule = (operatorData: any, conditionsData: any, codeData: any) => {
  return displayUtil.getRule(marketStore.eventSumUIData, operatorData, conditionsData, codeData)
}

const getCondition = (operatorData: any, conditionsData: any, sendEvent?: any) => {
  return displayUtil.getCondition(condition.value, operatorData, conditionsData, sendEvent)
}

const getTag = (tagData: any) => {
  return displayUtil.getTag(tagData)
}

const getMedal = (medalData: any) => {
  return displayUtil.getMedal(medalData)
}

</script>

<style lang="scss" scoped>
.node-event-list {
  .node-event-item {
    margin-top: 15px;
  }
}
</style>
