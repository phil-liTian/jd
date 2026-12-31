<template>
  <el-form ref="ruleformRef" :model="form" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：" label-width="85px">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item v-if="showAddResource" label="权益发放：" label-width="85px">
      <el-dropdown
        trigger="click"
        @command="handleSelectResource"
        :popper-options="{
          modifiers: [
            {
              name: 'computeStyles',
              options: { gpuAcceleration: false, adaptive: false },
            },
          ],
        }"
      >
        <el-button class="addBtn" type="primary" link>添加权益</el-button>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item v-for="(item, index) in optionsResource" :key="index" :command="item.value" :disabled="isDisabled(item.value)">{{
              item.label
            }}</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
      <template v-if="eventType === 2">
        <el-select v-model="form.marketingSceneResource.sendType" style="width: 105px; margin-left: 10px">
          <el-option v-for="(item, index) in optionsType" :key="index" :label="item.label" :value="item.value"></el-option>
        </el-select>
        &nbsp;
        <el-popover placement="bottom-start" :width="200">
          <template #reference>
            <Icon style="display: inline-block" id="icon-info"></Icon>
          </template>
          <template #default>
            “ 发放机制 ” 仅适用于同时配置多种权益的场景。 <br />
            全部发放：即每次发放所有配置的权益，用户可获得所有权益；<br />
            随机发放：即每次随机发放任意一种权益，用户只能获得一种权益。
          </template>
        </el-popover>
      </template>
    </el-form-item>

    <template v-for="(item, index) in form.marketingSceneResource.selectedResources" :key="index">
      <Box
        title="发券"
        icon="icon-youhuiquan"
        v-if="item === 'coupon' && form.marketingSceneResource.couponResource"
        @delete="handleDelete($event, item)"
        :showDeleteButton="form.marketingSceneResource.couponResource?.couponList?.length === 0"
        style="margin-bottom: 10px"
      >
        <template #default>
          <Coupon :guid="props.data.id" v-model="form.marketingSceneResource.couponResource"></Coupon>
        </template>
      </Box>
      <Box
        title="发积分"
        icon="icon-fajifen"
        v-if="item === 'integral' && form.marketingSceneResource.bonusResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #default>
          <Bonus v-model="form.marketingSceneResource.bonusResource"></Bonus>
        </template>
      </Box>
      <Box
        title="游戏机会"
        icon="icon-choujiang"
        v-if="item === 'gameChance' && form.marketingSceneResource.gameChanceResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #default>
          <Game v-model="form.marketingSceneResource.gameChanceResource"></Game>
        </template>
      </Box>
      <Box
        title="满赠机会"
        icon="icon-jihui"
        v-if="item === 'reachedChance' && form.marketingSceneResource.reachedResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #icon>
          <el-popover placement="bottom-start">
            <template #reference>
              <Icon style="display: inline-block" id="icon-info"></Icon>
            </template>
            <template #default>
              若添加多个满赠活动，消息推送中建议使用“满赠活动列表”链接 <el-button type="primary" link @click="handleCopy(pageUrl)">复制链接</el-button>
            </template>
          </el-popover>
        </template>
        <template #default>
          <Reached v-model="form.marketingSceneResource.reachedResource"></Reached>
        </template>
      </Box>
      <Box
        title="团购机会"
        icon="icon-tuangou"
        v-if="item === 'groupBuyChance' && form.marketingSceneResource.groupBuyResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #default>
          <GroupBuy v-model="form.marketingSceneResource.groupBuyResource"></GroupBuy>
        </template>
      </Box>
      <Box
        title="套餐大礼包"
        icon="icon-giftbag"
        v-if="item === 'giftBag' && form.marketingSceneResource.giftBagResource"
        @delete="handleDelete($event, item)"
        :showDeleteButton="form.marketingSceneResource.giftBagResource?.giftBagList?.length === 0"
        style="margin-bottom: 10px"
      >
        <template #default>
          <GiftBag v-model="form.marketingSceneResource.giftBagResource"></GiftBag>
        </template>
      </Box>
      <Box
        title="勋章"
        icon="icon-xunzhang"
        v-if="item === 'medal' && form.marketingSceneResource.medalResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #icon>
          <el-popover placement="bottom-start" content="基于单次营销发放的勋章，不支持“获取勋章”事件营销">
            <template #reference>
              <Icon style="display: inline-block" id="icon-info"></Icon>
            </template>
          </el-popover>
        </template>
        <template #default>
          <Medal v-model="form.marketingSceneResource.medalResource"></Medal>
        </template>
      </Box>
      <Box
        title="第三方权益"
        icon="icon-thirdparty-rights"
        v-if="item === 'thirdbenefit' && form.marketingSceneResource.thirdBenefitResource"
        @delete="handleDelete($event, item)"
        style="margin-bottom: 10px"
      >
        <template #default>
          <ThirdBenefit v-model="form.marketingSceneResource.thirdBenefitResource"></ThirdBenefit>
        </template>
      </Box>
    </template>

    <!-- 发消息 -->
    <template v-if="isGroupProject">
      <!-- 集团版 -->
      <el-form-item label="消息推送：" label-width="85px">
        <el-form style="width: 100%">
          <el-collapse v-model="tabIndex" style="width: 100%">
            <el-collapse-item v-for="(item, index) in form.subMallSceneResources" :key="item.mallID" :name="index">
              <template #title>
                <div style="text-overflow: ellipsis; overflow: hidden; white-space: nowrap">{{ getMallName(item.mallID) }}</div>
              </template>
              <Msg
                :guid="props.data.id"
                :mallID="item.mallID"
                :isGroupProject="isGroupProject"
                :showInfo="false"
                v-model="form.subMallSceneResources[index].msg2Resource"
                @change="handleChangeMsg"
              ></Msg>
            </el-collapse-item>
          </el-collapse>
        </el-form>
      </el-form-item>
    </template>
    <template v-else>
      <!-- 单项目 -->
      <el-form-item label="消息推送：" label-width="85px">
        <el-form style="width: 100%">
          <Msg
            :guid="props.data.id"
            :mallID="mallID"
            :isGroupProject="isGroupProject"
            v-model="form.marketingSceneResource.msg2Resource"
            @change="handleChangeMsg"
          ></Msg>
        </el-form>
      </el-form-item>
    </template>

    <!-- 周期营销-有限制 -->
    <el-form-item v-if="[3].includes(eventType)" label="营销限制：">
      <div>
        <div>
          <el-checkbox v-model="checkBox1" label="营销次数限制" @change="handleCheckBox1"></el-checkbox>&nbsp;
          <el-popover placement="bottom-start" content="即当前节点营销次数限制，若用户发资源次数到达上限，则不会发放任何权益或消息。" width="300">
            <template #reference><Icon id="icon-info" style="display: inline-block; vertical-align: baseline"></Icon> </template>
          </el-popover>
          <div v-if="checkBox1 && form.marketingSceneResource.planLimit">
            <div class="check-box-inner">
              每人
              <el-select v-model="form.marketingSceneResource.planLimit.limitCycle" style="width: 100px"
                ><el-option v-for="(item, index) in optionsList2" :label="item.label" :value="item.value" :key="index"></el-option
              ></el-select>
              可触发 <el-input style="width: 60px" v-model.number="form.marketingSceneResource.planLimit.cycleLimitTimes" v-input.int> </el-input> 次
              <el-popover placement="bottom-start" content="单用户触发次数限制，0表示不限制">
                <template #reference><Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
              </el-popover>
            </div>
            <div class="check-box-inner" style="margin-top: 10px">
              每人 活动期间 可触发
              <el-input style="width: 60px" v-model.number="form.marketingSceneResource.planLimit.totalLimitTimes" v-input.int></el-input> 次
              <el-popover placement="bottom-start" content="单用户触发次数限制，0表示不限制">
                <template #reference> <Icon style="display: inline-block; vertical-align: middle" id="icon-info"></Icon> </template>
              </el-popover>
            </div>
          </div>
        </div>
      </div>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import config from '@/utils/config'
import { storeToRefs } from 'pinia'
import useClipboard from 'vue-clipboard3'
import Box from '../../../Resource/Box/index.vue'
import Bonus from '../../../Resource/Bonus/index.vue'
import Coupon from '../../../Resource/Coupon/index.vue'
import GiftBag from '../../../Resource/GiftBag/index.vue'
import GroupBuy from '../../../Resource/GroupBuy/index.vue'
import Reached from '../../../Resource/Reached/index.vue'
import Medal from '../../../Resource/Medal/index.vue'
import Game from '../../../Resource/Game/index.vue'
import ThirdBenefit from '../../../Resource/ThirdBenefit/index.vue'
import Msg from '../../../Resource/Msg/index.vue'
import useGlobalStore from '@/stores/global'

const route = useRoute()
const atype = ref(route.query.atype)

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

const { toClipboard } = useClipboard()

const globalStore = useGlobalStore()
const { mallID, subProject, isGroupProject } = storeToRefs(globalStore)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const ruleformRef = ref<FormInstance>()
const tabIndex = ref(0)

const pageUrl = ref(`${config.m}/a/incentive/${mallID.value}`)
const checkBox1 = ref(false)

const showAddResource = computed(() => {
  if (['11'].includes(atype.value)) return false // 运营计划不显示添加资源
  return true
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value.marketingSceneResource?.planLimit,
  (value) => {
    if (value?.cycleLimitTimes > 0 || value?.totalLimitTimes > 0 || checkBox1.value) {
      checkBox1.value = true
    } else {
      checkBox1.value = false
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

watch(
  () => form.value.marketingSceneResource?.msg2Resource,
  (value) => {
    if (value?.msg2ResourceList?.length) {
      if (!form.value.marketingSceneResource.selectedResources.includes('msg2')) {
        form.value.marketingSceneResource.selectedResources.push('msg2')
      }
    } else {
      const targetIndex = form.value.marketingSceneResource.selectedResources.findIndex((item) => item === 'msg2')
      if (targetIndex != -1) {
        form.value.marketingSceneResource.selectedResources.splice(targetIndex, 1)
      }
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

watch(
  () => subProject.value,
  (value) => {
    if (value) {
      if (!form.value.subMallSceneResources?.length) {
        // 没有值
        form.value.subMallSceneResources = value.map((item) => {
          return {
            mallID: item.mallID,
            subProjID: item.subProjID,
            selectedResources: ['msg2'],
            msg2Resource: null,
          }
        })
      } else {
        // 有值, 比对mallId和subProjID, 显示最新的数据 (考虑mallID没有的情况)
        let arr = []
        for (let i = 0; i < value.length; i++) {
          const findItem = form.value.subMallSceneResources.find((item) => item.mallID === value[i].mallID && item.subProjID === value[i].subProjID)
          if (findItem) {
            arr.push(findItem)
          } else {
            arr.push({
              mallID: value[i].mallID,
              subProjID: value[i].subProjID,
              selectedResources: ['msg2'],
              msg2Resource: null,
            })
          }
        }
        form.value.subMallSceneResources = arr
      }
    }
  },
  {
    immediate: true,
  }
)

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

// 单项目发资源
const defaultResource = [
  {
    label: '发券',
    value: 'coupon',
    icon: 'icon-youhuiquan',
    data: {
      key: 'couponResource',
      value: {
        couponList: [],
        couponOnceMaxPutDic: {},
        couponsEveryoneCountDic: {},
        couponsID: [],
        couponsLockCountDic: {},
        couponsPutInDic: {},
        couponsSortIdDic: {},
        couponsWeightDic: {},
        cycleLimitTimes: 0,
        limitCycle: 'day',
        limitTimes: 0,
        nodeLimitCycle: 'day',
        nodeCycleLimitTimes: 0,
        planCouponCycleLimitTimes: 0,
        planCouponLimitCycle: '',
        sendCouponsByShop: true,
        sendCouponsType: 0,
        warCouponsValue: '',
      },
      list: 'couponList',
    },
  },
  {
    label: '发积分',
    value: 'integral',
    icon: 'icon-fajifen',
    data: {
      key: 'bonusResource',
      value: {
        bonus: 0,
        bonusClearType: 0,
        bonusClearAfterDays: '',
        bonusClearTime: '',
      },
    },
  },
  {
    label: '游戏机会',
    value: 'gameChance',
    icon: 'icon-choujiang',
    data: {
      key: 'gameChanceResource',
      value: {
        cycleLimitTimes: 0,
        gameChanceList: [],
        limitCycle: 'day',
        limitTimes: 0,
      },
      list: 'gameChanceList',
    },
  },
  {
    label: '满赠机会',
    value: 'reachedChance',
    icon: 'icon-jihui',
    data: {
      key: 'reachedResource',
      value: {
        reachedList: [],
      },
      list: 'reachedList',
    },
  },
  {
    label: '团购机会',
    value: 'groupBuyChance',
    icon: 'icon-tuangou',
    data: {
      key: 'groupBuyResource',
      value: {
        cycleLimitTimes: 0,
        groupBuyList: [],
        limitCycle: 'day',
        limitTimes: 0,
      },
      list: 'groupBuyList',
    },
  },
  {
    label: '套餐大礼包',
    value: 'giftBag',
    icon: 'icon-giftbag',
    data: {
      key: 'giftBagResource',
      value: {
        giftBagList: [],
        limitCycle: 'day',
        cycleLimitTimes: 0,
        limitTimes: 0,
      },
      list: 'giftBagList',
    },
  },
  {
    label: '勋章',
    value: 'medal',
    icon: 'icon-xunzhang',
    data: {
      key: 'medalResource',
      value: {
        cycleLimitTimes: 0,
        limitCycle: 'day',
        limitTimes: 0,
        medalList: [],
      },
      list: 'medalList',
    },
  },
  {
    label: '第三方权益',
    value: 'thirdbenefit',
    icon: 'icon-thirdparty-rights',
    data: {
      key: 'thirdBenefitResource',
      value: {
        cycleLimitTimes: 0,
        limitCycle: 'day',
        limitTimes: 0,
        thirdBenefitList: [],
      },
      list: 'thirdBenefitList',
    },
  },
]

// 集团版发资源
const groupProjectResource = defaultResource.filter((item) => item.value === 'coupon' || item.value === 'integral')

const optionsResource = reactive(isGroupProject.value ? groupProjectResource : defaultResource)

const handleSelectResource = (e) => {
  if (!form.value.marketingSceneResource?.selectedResources?.includes(e)) {
    form.value.marketingSceneResource.selectedResources.push(e)
    const target = optionsResource.find((item) => item.value === e)
    if (target) {
      form.value.marketingSceneResource[target.data.key] = JSON.parse(JSON.stringify(target.data.value))
    }
  }
}

const handleDelete = (event: Event, dItem: number) => {
  const index = form.value.marketingSceneResource?.selectedResources?.findIndex((item) => item == dItem)
  if (index !== -1) {
    form.value.marketingSceneResource.selectedResources.splice(index, 1)
    const target = optionsResource.find((item) => item.value === dItem)
    if (target) {
      form.value.marketingSceneResource[target.data.key] = null
    }
  }
}

const isDisabled = (value) => {
  return form.value.marketingSceneResource?.selectedResources?.includes(value)
}

const getMallName = (mallID) => {
  return subProject.value.find((item) => item.mallID === mallID)?.mallName || ''
}

const handleCopy = async (url) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

const handleCheckBox1 = (value) => {
  if (!value) {
    delete form.value.marketingSceneResource.planLimit.limitCycle
    delete form.value.marketingSceneResource.planLimit.cycleLimitTimes
    delete form.value.marketingSceneResource.planLimit.totalLimitTimes
    if (!Object.keys(form.value.marketingSceneResource.planLimit)?.length) {
      form.value.marketingSceneResource.planLimit = null
    }
  } else {
    if (!form.value.marketingSceneResource.planLimit) {
      form.value.marketingSceneResource.planLimit = {}
    }
    if (!form.value.marketingSceneResource.planLimit.limitCycle) {
      form.value.marketingSceneResource.planLimit.limitCycle = 'day'
    }
    form.value.marketingSceneResource.planLimit.cycleLimitTimes = 0
    form.value.marketingSceneResource.planLimit.totalLimitTimes = 0
  }
}

const handleChangeMsg = async (e) => {
  let extraData = {}
  if (isGroupProject.value) {
    // 集团版
    extraData = {
      mallID: e.mallID,
      subMallSceneResources: form.value.subMallSceneResources.filter((item) => item.mallID == e.mallID),
    }
  } else {
    // 当项目版本
    extraData = {
      selectedResources: ['msg2'],
      msg2Resource: form.value.marketingSceneResource.msg2Resource,
    }
  }
  await updatePlanMsg({
    op: e.op,
    planID: e.planID,
    guid: props.data.id,
    ...extraData,
  })
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (form.value.marketingSceneResource.selectedResources.length) {
    const emptyResources = []
    form.value.marketingSceneResource.selectedResources.forEach((item) => {
      const targetResource = defaultResource.find((item2) => item2.value === item)
      if (targetResource?.data?.list && !form.value.marketingSceneResource[targetResource.data.key][targetResource.data.list].length) {
        emptyResources.push(targetResource.label)
      }
      // 消息推送单独判断
      if (item === 'msg2') {
        const isMatch = isGroupProject.value
          ? form.value.subMallSceneResources.every((item) => item.msg2Resource && !item.msg2Resource.msg2ResourceList?.length)
          : form.value.marketingSceneResource.msg2Resource && !form.value.marketingSceneResource.msg2Resource?.msg2ResourceList?.length
        if (isMatch) {
          emptyResources.push('消息推送')
        }
      }
    })
    if (emptyResources.length) {
      ElMessageBox.confirm(`请完善权益发放信息（${emptyResources.join('，')}）`, '提示', {
        confirmButtonText: '我知道了',
        showCancelButton: false,
        roundButton: true,
        type: 'warning',
      }).then(async () => {})
    } else {
      callback && callback()
    }
  } else {
    callback && callback()
  }
}

const validateForm = (cb: any) => {
  submitForm(ruleformRef.value, cb)
}

defineExpose({
  validateForm,
})
</script>

<style lang="scss" scoped></style>
