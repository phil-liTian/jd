<template>
  <div class="node-content">
    <template v-if="filterSelectedResources?.length">
      <div class="title">权益发放{{ getTypeName() }}</div>
      <template v-for="(item, index) in filterSelectedResources" :key="index">
        <template v-if="item === 'coupon' && props.modelValue.marketingSceneResource.couponResource">
          <div class="desc">{{ getResourceName(item) }} {{ getSendCouponsTypeName() }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.couponResource.couponList" :key="index">
            <span style="color: #e6a23c">{{ item.name }}</span> (每人每次发放{{ item.everyoneCount }}张,剩余{{ item.couponsDosage }}张)
          </div>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.couponResource.cycleLimitTimes > 0 ||
              props.modelValue.marketingSceneResource.couponResource.limitTimes > 0 ||
              props.modelValue.marketingSceneResource.couponResource.nodeCycleLimitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.couponResource.cycleLimitTimes > 0"
              >每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.couponResource.limitCycle) }}</span> 可发券
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.couponResource.cycleLimitTimes }}</span> 张；</template
            ><template v-if="props.modelValue.marketingSceneResource.couponResource.limitTimes > 0"
              >每人 <span style="color: #45a697">活动期间</span> 可发券
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.couponResource.limitTimes }}</span> 张；</template
            ><template v-if="props.modelValue.marketingSceneResource.couponResource.nodeCycleLimitTimes > 0"
              >当前节点
              <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.couponResource.nodeLimitCycle) }}</span> 总共可发券
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.couponResource.nodeCycleLimitTimes }}</span> 张；</template
            >
          </div>
        </template>

        <template v-if="item === 'integral' && props.modelValue.marketingSceneResource.bonusResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc">
            <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.bonusResource.bonus }}</span> 积分<template
              v-if="props.modelValue.marketingSceneResource.bonusResource.bonusClearType === 0"
            >
              (不单独清零)</template
            >
            <template v-if="props.modelValue.marketingSceneResource.bonusResource.bonusClearType === 1">
              ({{ props.modelValue.marketingSceneResource.bonusResource.bonusClearTime }}清零)</template
            >
            <template v-if="props.modelValue.marketingSceneResource.bonusResource.bonusClearType === 2">
              (用户获取积分{{ props.modelValue.marketingSceneResource.bonusResource.bonusClearAfterDays }}天后清零清零)</template
            >
          </div>
        </template>

        <template v-if="item === 'gameChance' && props.modelValue.marketingSceneResource.gameChanceResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.gameChanceResource.gameChanceList" :key="index">
            <span style="color: #e6a23c">{{ item.gameName }}</span> (每人每次发放{{ item.count }}次)
          </div>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.gameChanceResource.cycleLimitTimes > 0 ||
              props.modelValue.marketingSceneResource.gameChanceResource.limitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.gameChanceResource.cycleLimitTimes > 0">
              每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.gameChanceResource.limitCycle) }}</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.gameChanceResource.cycleLimitTimes }}</span> 次；
            </template>
            <template v-if="props.modelValue.marketingSceneResource.gameChanceResource.limitTimes > 0"
              >每人 <span style="color: #45a697">活动期间</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.gameChanceResource.limitTimes }}</span> 次</template
            >
          </div>
        </template>

        <template v-if="item === 'reachedChance' && props.modelValue.marketingSceneResource.reachedResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.reachedResource.reachedList" :key="index">
            <span style="color: #e6a23c">{{ item.ibrname }}</span> (每人每次发放{{ item.count }}次)
          </div>
        </template>

        <template v-if="item === 'groupBuyChance' && props.modelValue.marketingSceneResource.groupBuyResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.groupBuyResource.groupBuyList" :key="index">
            <span style="color: #e6a23c">{{ item.name }}</span> (每人每次发放{{ item.gcount }}次)
          </div>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.groupBuyResource.cycleLimitTimes > 0 ||
              props.modelValue.marketingSceneResource.groupBuyResource.limitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.groupBuyResource.cycleLimitTimes > 0">
              每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.groupBuyResource.limitCycle) }}</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.groupBuyResource.cycleLimitTimes }}</span> 次；
            </template>
            <template v-if="props.modelValue.marketingSceneResource.groupBuyResource.limitTimes > 0">
              每人 <span style="color: #45a697">活动期间</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.groupBuyResource.limitTimes }}</span> 次
            </template>
          </div>
        </template>

        <template v-if="item === 'giftBag' && props.modelValue.marketingSceneResource.giftBagResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.giftBagResource.giftBagList" :key="index">
            <span style="color: #e6a23c">{{ item.name }}</span> (每人每次发放{{ item.count }}次)
          </div>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.giftBagResource.cycleLimitTimes > 0 ||
              props.modelValue.marketingSceneResource.giftBagResource.limitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.giftBagResource.cycleLimitTimes > 0">
              每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.giftBagResource.limitCycle) }}</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.giftBagResource.cycleLimitTimes }}</span> 次；
            </template>
            <template v-if="props.modelValue.marketingSceneResource.giftBagResource.limitTimes > 0">
              每人 <span style="color: #45a697">活动期间</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.giftBagResource.limitTimes }}</span> 次
            </template>
          </div>
        </template>

        <template v-if="item === 'medal' && props.modelValue.marketingSceneResource.medalResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" v-for="(item, index) in props.modelValue.marketingSceneResource.medalResource.medalList" :key="index">
            <span style="color: #e6a23c">{{ item.medalName }}</span> (每人获取勋章1枚)
          </div>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.medalResource.cycleLimitTimes > 0 || props.modelValue.marketingSceneResource.medalResource.limitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.medalResource.cycleLimitTimes > 0"
              >每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.medalResource.limitCycle) }}</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.medalResource.cycleLimitTimes }}</span> 次；</template
            >
            <template v-if="props.modelValue.marketingSceneResource.medalResource.limitTimes > 0">
              每人 <span style="color: #45a697">活动期间</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.medalResource.limitTimes }}</span> 次</template
            >
          </div>
        </template>

        <template v-if="item === 'thirdbenefit' && props.modelValue.marketingSceneResource.thirdBenefitResource">
          <div class="desc">{{ getResourceName(item) }}</div>
          <div class="desc" style="color: #e6a23c">
            <template v-for="(item, index) in props.modelValue.marketingSceneResource.thirdBenefitResource.thirdBenefitList" :key="index">
              <span>{{ item.benefitName }}（{{ item.benefitCode }}）</span
              >{{ props.modelValue.marketingSceneResource.thirdBenefitResource.thirdBenefitList.length - 1 !== index ? '、' : '' }}
            </template>
          </div>
          <template v-for="(item, index) in props.modelValue.marketingSceneResource.thirdBenefitResource.thirdBenefitList" :key="'params' + index">
            <div class="desc" v-if="filterFilledParams(item.benefitParams)?.length">
              <template v-for="(param, index2) in filterFilledParams(item.benefitParams)" :key="index2"
                >{{ param.desc }} <span style="color: #e6a23c">{{ param.value }}</span
                >{{ filterFilledParams(item.benefitParams).length - 1 !== index2 ? '，' : '' }}</template
              >
            </div>
          </template>
          <div
            class="desc"
            v-if="
              props.modelValue.marketingSceneResource.thirdBenefitResource.cycleLimitTimes > 0 ||
              props.modelValue.marketingSceneResource.thirdBenefitResource.limitTimes > 0
            "
          >
            <template v-if="props.modelValue.marketingSceneResource.thirdBenefitResource.cycleLimitTimes > 0"
              >每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.thirdBenefitResource.limitCycle) }}</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.thirdBenefitResource.cycleLimitTimes }}</span> 次；</template
            >
            <template v-if="props.modelValue.marketingSceneResource.thirdBenefitResource.limitTimes > 0">
              每人 <span style="color: #45a697">活动期间</span> 可发放
              <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.thirdBenefitResource.limitTimes }}</span> 次</template
            >
          </div>
        </template>
      </template>
    </template>

    <template v-if="props.modelValue.marketingSceneResource.msg2Resource?.msg2ResourceList?.length || filterSubMallSceneResources?.length">
      <template v-if="isGroupProject">
        <div class="title">消息推送</div>
        <template v-for="(item, index) in props.modelValue.subMallSceneResources" :key="index">
          <template v-if="item.msg2Resource?.msg2ResourceList?.length">
            <div class="title">{{ getMallName(item.mallID) }}</div>
            <div class="desc">
              <span style="color: #e6a23c">{{ getMsgListName(item.msg2Resource.msg2ResourceList) }}</span>
            </div>
            <div class="desc" v-if="item.msg2Resource.cycleLimitTimes > 0 || item.msg2Resource.limitTimes > 0">
              <template v-if="item.msg2Resource.cycleLimitTimes > 0"
                >每人 <span style="color: #45a697">{{ getLimitCycleName(item.msg2Resource.limitCycle) }}</span> 可发消息
                <span style="color: #e6a23c">{{ item.msg2Resource.cycleLimitTimes }}</span> 次；</template
              ><template v-if="item.msg2Resource.limitTimes > 0"
                >每人 <span style="color: #45a697">活动期间</span> 可发消息 <span style="color: #e6a23c">{{ item.msg2Resource.limitTimes }}</span> 次</template
              >
            </div>
          </template>
        </template>
      </template>
      <template v-else>
        <div class="title">消息推送</div>
        <div class="desc">
          <span style="color: #e6a23c">{{ getMsgListName(props.modelValue.marketingSceneResource?.msg2Resource?.msg2ResourceList) }}</span>
        </div>
        <div
          class="desc"
          v-if="props.modelValue.marketingSceneResource.msg2Resource.cycleLimitTimes > 0 || props.modelValue.marketingSceneResource.msg2Resource.limitTimes > 0"
        >
          <template v-if="props.modelValue.marketingSceneResource.msg2Resource.cycleLimitTimes > 0"
            >每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.msg2Resource.limitCycle) }}</span> 可发消息
            <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.msg2Resource.cycleLimitTimes }}</span> 次；</template
          ><template v-if="props.modelValue.marketingSceneResource.msg2Resource.limitTimes > 0"
            >每人 <span style="color: #45a697">活动期间</span> 可发消息
            <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.msg2Resource.limitTimes }}</span> 次</template
          >
        </div>
      </template>
    </template>

    <template
      v-if="
        [3].includes(eventType) &&
        (props.modelValue.marketingSceneResource.planLimit?.cycleLimitTimes > 0 || props.modelValue.marketingSceneResource.planLimit?.totalLimitTimes > 0)
      "
    >
      <div class="title">营销限制</div>
      <div class="desc" v-if="props.modelValue.marketingSceneResource.planLimit?.cycleLimitTimes > 0">
        每人 <span style="color: #45a697">{{ getLimitCycleName(props.modelValue.marketingSceneResource.planLimit?.limitCycle) }}</span> 可触发
        <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.planLimit?.cycleLimitTimes }}</span> 次
      </div>
      <div class="desc" v-if="props.modelValue.marketingSceneResource.planLimit?.totalLimitTimes > 0">
        每人 <span style="color: #45a697">活动期间</span> 可触发
        <span style="color: #e6a23c">{{ props.modelValue.marketingSceneResource.planLimit?.totalLimitTimes }}</span> 次
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'

interface Props {
  modelValue: any
}

const globalStore = useGlobalStore()
const { subProject, isGroupProject } = storeToRefs(globalStore)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const optionsType = reactive([
  {
    label: '全部发放',
    value: 0,
  },
  {
    label: '随机发放',
    value: 1,
  },
])

const optionsResource = reactive([
  {
    label: '发券',
    value: 'coupon',
  },
  {
    label: '发积分',
    value: 'integral',
  },
  {
    label: '游戏机会',
    value: 'gameChance',
  },
  {
    label: '满赠机会',
    value: 'reachedChance',
  },
  {
    label: '团购机会',
    value: 'groupBuyChance',
  },
  {
    label: '套餐大礼包',
    value: 'giftBag',
  },
  {
    label: '勋章',
    value: 'medal',
  },
  {
    label: '第三方权益',
    value: 'thirdbenefit',
  },
])

const optionsType2 = reactive([
  {
    label: '同时发所有券',
    value: 0,
  },
  {
    label: '按序发一种券',
    value: 1,
  },
  {
    label: '随机发一种券',
    value: 2,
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
  {
    label: '有效期内',
    value: 'range',
  },
])

const filterSelectedResources = computed(() => {
  const d = props.modelValue.marketingSceneResource?.selectedResources
  if (d?.length) {
    return d.filter((item) => item !== 'msg2')
  } else {
    return []
  }
})

const filterSubMallSceneResources = computed(() => {
  const d = props.modelValue.subMallSceneResources
  if (d?.length) {
    return d.filter((item) => item?.msg2Resource?.msg2ResourceList?.length)
  } else {
    return []
  }
})

const getTypeName = () => {
  if (eventType.value === 2) {
    if (props.modelValue.marketingSceneResource?.selectedResources?.length > 1) {
      const item = optionsType.find((item) => item.value === props.modelValue.marketingSceneResource.sendType)?.label
      return item ? ' (' + item + ')' : ''
    }
  } else {
    return ''
  }
}

const getSendCouponsTypeName = () => {
  if (props.modelValue.marketingSceneResource?.couponResource?.couponList?.length > 1) {
    const item = optionsType2.find((item) => item.value === props.modelValue.marketingSceneResource.couponResource.sendCouponsType)?.label
    return item ? ' (' + item + ')' : ''
  }
}

const getResourceName = (value) => {
  return optionsResource.find((item) => item.value === value)?.label
}

const getLimitCycleName = (value) => {
  return optionsLimitCycle.find((item) => item.value === value)?.label
}

// 过滤出填写了值的第三方权益参数
const filterFilledParams = (params) => {
  return params?.filter((param) => param.value !== '' && param.value !== null && param.value !== undefined) || []
}

const getMsgListName = (list) => {
  return list.map((item) => item.name).join('、')
}

const getMallName = (mallID) => {
  return subProject.value.find((item) => item.mallID === mallID)?.mallName || ''
}
</script>

<style lang="scss" scoped></style>
