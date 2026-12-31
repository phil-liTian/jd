<template>
  <DataFlow
    ref="dateFlowRef"
    :data="initData"
    :setting-data="planSettingData"
    :title="pageTitle"
    :summary="guidsSummaryData"
    :readonly="isReadOnly"
    :show-node-button="showNodeButton"
    :show-delete-button="showDeleteButton"
    :show-header="showHeader"
    :show-button-type="showButtonType"
    @submit="handleSubmit"
  ></DataFlow>
  <select-category ref="selectCategoryRef"></select-category>
</template>

<script setup lang="ts">
// import mockData from '@/mocks/nodeMock'
import dayjs from 'dayjs'
import _ from 'lodash'
import { storeToRefs } from 'pinia'
import init_type_data from '../components/DataFlow/init_type_data'
import DataFlow from '../components/DataFlow/index.vue'
import SelectCategory from '../components/SelectCategory/index.vue'
import useMarketStore from '@/stores/market'
import useGlobalStore from '@/stores/global'
import { emitter } from '@/utils/eventBus'

const marketStore = useMarketStore()
const globalStore = useGlobalStore()
const { mallID, isGroupProject } = storeToRefs(globalStore)

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const router = useRouter()
const planID = ref(Number(route.query.planID) || 0)
const copyPlanID = ref(Number(route.query.copyPlanID) || 0)
const tempID = ref(route.query.tempID || '')
const projectID = ref(+route.query.projectID)
const logID = ref(route.query.logID || '')
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const atype = ref(route.query.atype || '')
const planProperty = ref(0) // 模板计划属性 0: 非固定 1: 固定
const initData = ref([])
const readOnly = ref(route.query.readOnly === 'true' ? true : false)
const isReadOnly = ref(false)
const guidsSummaryData = ref([])
const selectCategoryRef = ref(null)
const showNodeButton = computed(() => !(['4', '6'].includes(atype.value) || planProperty.value === 1))
const showDeleteButton = computed(() => !(['4', '6'].includes(atype.value) || planProperty.value === 1))
const businessActivityID = ref(route.query.businessActivityID || '')
const businessType = ref(route.query.businessType || '')
const scene = ref(Number(route.query.scene) || 0) // 1: 营销插件  2.节点配置说明
const queryTargetType = ref(+route.query.targetType || '') // 插件传入
const queryProp = ref(route.query.prop || '') // 插件传入
const showHeader = ref(![1].includes(scene.value))
const listenEvent = ref(null)
const dateFlowRef = ref(null)
const isSubmit = ref(false)
const showButtonType = ref(1)
const planSettingData = ref({})
const lastStartTime = ref('') // 上一次设置的开始时间

const startTime = dayjs().format('YYYY-MM-DD HH:mm:ss')
const endTime = dayjs().add(6, 'day').format('YYYY-MM-DD') + ' 23:59:59'

provide('startTime', startTime)
provide('endTime', endTime)
provide('hideMsgTplField1', '')

const pageTitle = computed(() => {
  let name = ''
  if (['4', '6'].includes(atype.value)) {
    name = '规则'
  } else {
    name = '计划'
  }
  if (scene.value === 2) {
    isReadOnly.value = true
    showButtonType.value = 2
    return `节点配置说明`
  } else if (copyPlanID.value) {
    return `营销${name}-创建副本`
  } else {
    if (isReadOnly.value) {
      return `营销${name}查看`
    } else {
      return `营销${name}编辑`
    }
  }
})

function parseDateString(dateString) {
  const parts = dateString.split(' ')
  const dateParts = parts[0].split('-')
  const timeParts = parts[1].split(':')

  return new Date(
    Number(dateParts[0]), // 年份
    Number(dateParts[1]) - 1, // 月份（0-11）
    Number(dateParts[2]), // 日期
    Number(timeParts[0]), // 小时
    Number(timeParts[1]), // 分钟
    Number(timeParts[2]) // 秒
  )
}

function getDayCount(dateString1, dateString2) {
  const date1 = parseDateString(dateString1)
  const date2 = parseDateString(dateString2)

  // 确保date1是较早的日期，date2是较晚的日期
  const earlierDate = date1 < date2 ? date1 : date2
  const laterDate = date1 > date2 ? date1 : date2

  // 计算两个日期之间的毫秒差
  const differenceInMilliseconds = laterDate - earlierDate

  // 将毫秒转换为天
  const dayCount = differenceInMilliseconds / (1000 * 60 * 60 * 24)

  return dayCount
}

function getInitData(result) {
  // result = mockData // 测试节点数据
  let d: any = []

  // 组件是否只读
  if (planID.value) {
    isReadOnly.value = result.some((item) => item.type === 1 && (item.oncePlan?.status === 2 || item.oncePlan?.status === 3))
  } else if (!copyPlanID.value && !tempID.value) {
    isReadOnly.value = true
  }

  // 如果是从url带入的只读，则强制页面仅支持查看
  if (readOnly.value && !isReadOnly.value) {
    isReadOnly.value = true
  }

  result.forEach((item) => {
    // 处理根节点
    let obj: any = {}

    // 条件节点
    if (item.planStep?.type && [2, 4, 5].includes(item.planStep.type)) {
      obj.nodeType = 'decision'
    } else if (item.planStep?.type && [10].includes(item.planStep.type)) {
      obj.nodeType = 'ab'
    } else {
      obj.nodeType = 'normal'
    }

    let obj2 = {}

    if (tempID.value) {
      obj2 = {
        remark: item.guremark || '',
      }
      obj.templateID = tempID.value
    } else {
      obj.templateID = item.templateID
    }

    if (item.parentGuids === null || !item.parentGuids.length) {
      // 如果是创建副本，则比较原始计划的创建时间，如果原计划开始时间小于当前时间，则需要把副本计划的开始时间重置为当前时间，如果原计划有结束时间，需要重置副本的结束时间
      if (copyPlanID.value || (tempID.value && scene.value !== 2)) {
        if (item.type === 1 && item.oncePlan) {
          if (item.oncePlan.exeType === 2) {
            item.oncePlan.executeTime = startTime
          }
        } else if (item.type === 2 && item.eventPlan) {
          if (!item.eventPlan.startTime || (item.eventPlan.startTime && new Date(item.eventPlan.startTime) < new Date(startTime))) {
            item.eventPlan.startTime = startTime
            if (item.eventPlan.endTime) {
              item.eventPlan.endTime = endTime
            }
          }
        } else if (item.type === 3 && item.cyclePlan) {
          if (!item.cyclePlan.startTime || (item.cyclePlan.startTime && new Date(item.cyclePlan.startTime) < new Date(startTime))) {
            item.cyclePlan.startTime = startTime
            if (item.cyclePlan.endTime) {
              item.cyclePlan.endTime = endTime
            }
          }
        }
      }

      // 暂存上一次创建计划的开始时间，用于保存时和修改后的开始时间进行比较
      if (planID.value) {
        if (item.type === 1) {
          lastStartTime.value = item.oncePlan.executeTime || ''
        } else if (item.type === 2) {
          lastStartTime.value = item.eventPlan.startTime || ''
        } else if (item.type === 3) {
          lastStartTime.value = item.cyclePlan.startTime || ''
        }
      } else {
        lastStartTime.value = ''
      }

      // 根节点
      d.push({
        _id: item.id,
        id: item.guid,
        parentId: [],
        type: 'start',
        index: item.planStep?.index || 1,
        title: item.guname,
        config: {
          type: item.type,
          name: item.name,
          oncePlan: item.oncePlan,
          eventPlan: item.eventPlan,
          cyclePlan: item.cyclePlan,
        },
        ...obj,
        ...obj2,
      })
      // 事件营销
      if (item.type === 2) {
        d.push({
          _id: null,
          id: item.guid,
          parentId: [item.guid],
          type: 0,
          index: item.planStep?.index || 2,
          title: '行为事件',
          config: {
            sendEvents: item.eventPlan?.sendEvents || [],
            refund: item.eventPlan?.refund || false,
          },
          ...obj,
        })
      }
    } else {
      // 其他节点
      d.push({
        _id: item.id,
        id: item.guid,
        parentId: item.parentGuids,
        type: item.planStep?.type,
        index: item.planStep?.index,
        title: item.guname,
        config: item.planStep,
        nodeIndex: item.planStep?.guidIndex,
        ...obj,
        ...obj2,
      })
    }
  })

  initData.value = d
}

// 初始化配置数据
const getSettingData = (data) => {
  const { basicDictData, supportSegment } = data
  let basicDictDataFilter = []
  if (basicDictData?.RuleApplicationSence) {
    basicDictDataFilter = basicDictData?.RuleApplicationSence.map((item) => {
      return {
        label: item.desc,
        value: +item.value,
      }
    })
  }
  planSettingData.value = {
    supportSegment: supportSegment, // 是否支持分群
    basicDictData: basicDictDataFilter, // 规则引擎-应用场景
  }
}

// 获取副本详情
const getCopyPlanGroupDetail = async () => {
  const res: any = await copyPlanGroupDetail({
    projectID: projectID.value,
    planID: copyPlanID.value,
    name: 'RuleApplicationSence',
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.planGroups || []
    planProperty.value = res.data.property || 0
    getInitData(result)
    getSettingData(res.data)
  }
}

// 获取模板详情
const getPlanTemplateDetail = async () => {
  const res: any = await planTemplateDetail({
    tempId: tempID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.planGroups || []
    planProperty.value = res.data.property || 0
    getInitData(result)
  }
}

// 获取营销计划详情数据
const getPlanDetailData = async (query = {}, init = true) => {
  const res: any = await getPlanGroupDetail({
    projectID: projectID.value,
    name: 'RuleApplicationSence',
    ...query,
  })
  if (res.bizCode === 1) {
    planProperty.value = res.data.property
    getSettingData(res.data)
    if (init) {
      const result = res.data.planGroups || []
      getInitData(result)
    }
  }
}

const editPlanData = async (e) => {
  isSubmit.value = true
  try {
    const res: any = await addOrEditPlan({
      updateRemark1: planID.value ? e.updateRemark1 : [],
      updateGuids: planID.value ? e.updateGuids : [],
      op: planID.value ? 3 : 1, // 1:新建 2:删除 3:编辑
      marketingPlanList: e.marketingPlanList,
    })
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
      // 如果环境来自插件
      if (scene.value === 1) {
        // 向父级传递数据
        window.parent.postMessage(
          {
            type: 'ims-marketing-saved',
            data: {},
          },
          '*'
        )
      } else {
        // 跳转发布列表
        gotoPlanList()
      }
    } else {
      ElMessage.error(res?.msg || '保存失败')
    }
  } catch (e) {}
  isSubmit.value = false
}

const gotoPlanList = () => {
  const queryData = atype.value ? { atype: atype.value } : {}
  router.replace({
    name: 'planList',
    query: {
      projectID: projectID.value,
      categoryID: categoryID.value,
      subCategoryID: subCategoryID.value,
      ...queryData,
    },
  })
}

/**
 * 检查对象数组中是否存在某个属性的值相同
 * @param {Array} array - 对象数组
 * @param {String} key - 要检查的属性名
 * @returns {Boolean} - 如果存在相同值返回 true，否则返回 false
 */
function hasDuplicateProperty(array, key) {
  const seenValues = new Set()

  for (const item of array) {
    if (item.hasOwnProperty(key)) {
      if (seenValues.has(item[key])) {
        return true // 存在重复值
      }
      seenValues.add(item[key])
    }
  }

  return false // 不存在重复值
}

function isErrorNode1(arr) {
  const tagsIsNull = arr.some((item) => item.type == 1 && item.planStep?.targetType == 1 && !item.planStep?.targetTags?.length)
  const conditionIsNull = arr.some((item) => item.type == 1 && item.planStep?.targetType == 3 && !item.planStep?.userConditionOperator?.conditions?.length)
  const segmentIsNull = arr.some((item) => item.type == 1 && item.planStep?.targetType == 5 && !item.planStep?.targetSegment?.segmentID)
  if (tagsIsNull || conditionIsNull || segmentIsNull) {
    return true
  } else {
    return false
  }
}

function isErrorNode0(data) {
  return data.type === 2 && !data.eventPlan?.sendEvents?.length
}

function isErrorNode6(array) {
  // 如果数组为空，直接返回 false
  const filterArray = array.filter((item) => item.planStep?.type === 6)

  if (!filterArray.length) return false

  // 判断数据是否为空
  const isNullData = (data) => data === '' || data === null

  // 遍历数组，检查每个元素的等待时间设置
  return filterArray.some((item) => {
    const { type, cycle, cycleValue, time, nextTime } = item.planStep?.waitTimeSet

    // 根据不同的类型检查相应的字段是否为空
    switch (type) {
      case 1:
        return isNullData(cycle) || isNullData(cycleValue)
      case 2:
        return isNullData(time)
      case 3:
        return isNullData(nextTime)
      default:
        return false
    }
  })
}

function isErrorNode6Children(array) {
  const filterArray = array.filter((item) => item.planStep?.type === 6)
  return filterArray.some((item) => array.every((item2) => !item2.parentGuids?.includes(item.guid)))
}

function isErrorDateRangeME(arr) {
  const targetItem = arr.find((item) => item.type === 2)
  // 是否存在自定义事件
  const hasDateRangeME = arr
    .filter((item) => item.planStep?.type === 3 || item.planStep?.type === 4)
    .some((item) => item?.planStep?.eventRule?.scene === 'DateRangeME')
  if (hasDateRangeME && targetItem.eventPlan?.sendEvents?.length > 1 && targetItem.eventPlan?.startTime) {
    // 时间为长期或者超过90天
    if (!targetItem.eventPlan.endTime || getDayCount(targetItem.eventPlan.startTime, targetItem.eventPlan.endTime) > 90) {
      return true
    }
  }
  return false
}

function isErrorEmptyData(arr) {
  const resourceMap: any = {
    coupon: {
      key: 'couponResource',
      value: 'couponList',
    },
    gameChance: {
      key: 'gameChanceResource',
      value: 'gameChanceList',
    },
    reachedChance: {
      key: 'reachedResource',
      value: 'reachedList',
    },
    groupBuyChance: {
      key: 'groupBuyResource',
      value: 'groupBuyList',
    },
    medal: {
      key: 'medalResource',
      value: 'medalList',
    },
    thirdbenefit: {
      key: 'thirdBenefitResource',
      value: 'thirdBenefitList',
    },
    giftBag: {
      key: 'giftBagResource',
      value: 'giftBagList',
    },
    msg2: {
      key: 'msg2Resource',
      value: 'msg2ResourceList',
    },
  }

  function ruleIsEmpty(value) {
    return value.some(
      (item: any) =>
        !item.values.length ||
        item.values.some((item2) => item2 === '') ||
        (['range', 'terange'].includes(item.op) && item.values.length < 2) ||
        (['past_days'].includes(item.rangeType) && item.rangeFixed === '')
    )
  }

  function conditionIsEmpty(value) {
    return value
      .filter((item: any) => !['istrue', 'isfalse'].includes(item.operator)) // 过滤boolean类型
      .some(
        (item: any) =>
          !item.values.length || item.values.some((item2) => item2 === '') || (['inrange', 'derange'].includes(item.operator) && item.values.length < 2)
      )
  }

  function checkRuleError(config) {
    if (config?.multiEventRules?.length) {
      let isError = config.multiEventRules.some((item) => {
        return ruleIsEmpty(item.eventRuleFilters)
      })
      if (isError) {
        return true
      }
    }
    if (config?.eventRule?.eventRuleFilters?.length) {
      if (ruleIsEmpty(config.eventRule.eventRuleFilters)) {
        return true
      }
    }
    return false
  }

  function checkConditionError(config) {
    if (config?.multiEventRules?.length) {
      let isError = config.multiEventRules.some((item) => {
        return conditionIsEmpty(item.sendEventConditionGroup.conditions)
      })
      if (isError) {
        return true
      }
    }
    if (config?.userConditionOperator?.conditions?.length) {
      if (conditionIsEmpty(config.userConditionOperator.conditions)) {
        return true
      }
    }
    if (config?.eventRule?.sendEventConditionGroup?.conditions?.length) {
      if (conditionIsEmpty(config.eventRule.sendEventConditionGroup.conditions)) {
        return true
      }
    }
    if (config?.eventRule?.userConditionGroup?.conditions?.length) {
      if (conditionIsEmpty(config.eventRule.userConditionGroup.conditions)) {
        return true
      }
    }
    return false
  }

  function checkResourceError(config) {
    if (config?.type === 7) {
      const selectedResources = config.marketingSceneResource?.selectedResources
      if (isGroupProject.value && config.subMallSceneResources?.length) {
        const targetMap = resourceMap['msg2']
        return config.subMallSceneResources?.every((item3) => item3[targetMap.key] && !item3[targetMap.key][targetMap.value]?.length)
      }
      if (selectedResources?.length) {
        const isMath = selectedResources.some((item2) => {
          const targetMap = resourceMap[item2]
          if (targetMap) {
            return !config.marketingSceneResource[targetMap.key] || !config.marketingSceneResource[targetMap.key][targetMap.value]?.length
          } else {
            return false
          }
        })
        return isMath
      } else {
        return true
      }
    }
    return false
  }

  const filterArray = arr.filter((item) => checkRuleError(item.planStep) || checkConditionError(item.planStep) || checkResourceError(item.planStep))

  if (filterArray.length) {
    ElMessageBox.confirm(`保存失败！请完善以下节点信息：${filterArray.map((item) => item.guname).join('，')}`, '提示', {
      confirmButtonText: '我知道了',
      showCancelButton: false,
      roundButton: true,
      type: 'warning',
    }).then(async () => {})
    return true
  } else {
    return false
  }
}

const handleSubmit = (e) => {
  if (isSubmit.value) return

  let marketingPlanList: any = []

  const startNode = e.data.find((item) => item.type === 'start')

  // 插件保存数据
  let pluginData = {}
  if (['5', '6'].includes(atype.value)) {
    pluginData = {
      businessActivityID: businessActivityID.value,
      businessType: businessType.value,
    }
  }

  // 节点参数转换
  e.data.forEach((item) => {
    let obj = {}

    let baseData = {
      id: item._id || null,
      guid: item.id,
      guname: item.title,
      parentGuids: item.parentId,
      isGroupProject: isGroupProject.value,
      categoryID: categoryID.value,
      subCategoryID: subCategoryID.value,
      mallID: mallID.value,
      projectID: projectID.value,
      planID: planID.value || e.nextPlanID,
      type: startNode.config.type,
      templateID: item.templateID || null,
      ...pluginData,
    }

    if (item.type === 'start') {
      // 根节点
      marketingPlanList.push({
        ...baseData,
        name: item.config.name,
        cyclePlan: item.config.cyclePlan,
        eventPlan: item.config.eventPlan,
        oncePlan: item.config.oncePlan,
        planStep: null,
      })
    } else {
      // 其他节点
      // 行为节点 为虚拟节点 无数据 数据放到了根节点的eventPlan的sendEvents参数里面, 提交数据时不需要提交
      if (item.type !== 0) {
        const config = JSON.parse(JSON.stringify(item.config))
        // 发资源
        if (item.type === 7) {
          // 集团版消息配置
          if (config?.subMallSceneResources) {
            const subMallSceneResources = config.subMallSceneResources.filter((item) => item.msg2Resource?.msg2ResourceList?.length)
            if (!subMallSceneResources?.length) {
              config.subMallSceneResources = null
            } else {
              config.subMallSceneResources = subMallSceneResources
            }
          }
        }
        marketingPlanList.push({
          ...baseData,
          planStep: {
            type: item.type,
            index: item.index,
            guidIndex: item.nodeIndex,
            ...config,
            ...obj,
          },
        })
      }
    }
  })

  // 针对销控无数据场景
  if (!marketingPlanList.length) {
    ElMessage.error(`保存失败！无节点数据`)
    return
  }

  // 校验计划名称
  const rootItem = marketingPlanList.find((item) => !item.parentGuids?.length)

  if (!rootItem?.name) {
    ElMessage.error(`保存失败！请输入【开始节点】的计划名称`)
    return
  }

  // 计划时间判断
  if (rootItem) {
    let isError = false
    if (rootItem.type === 1) {
      if (rootItem.oncePlan.exeType === 2 && !rootItem.oncePlan.executeTime) {
        isError = true
      }
    } else if (rootItem.type === 2) {
      if (
        !rootItem.eventPlan.startTime ||
        (rootItem.eventPlan.endTime &&
          (dayjs(rootItem.eventPlan.endTime).isBefore(rootItem.eventPlan.startTime) || dayjs(rootItem.eventPlan.endTime).isSame(rootItem.eventPlan.startTime)))
      ) {
        isError = true
      }
    } else if (rootItem.type === 3) {
      if (
        (['week', 'month', 'quarter'].includes(rootItem.cyclePlan.sendCycle) && !rootItem.cyclePlan.sendCycleValue) ||
        !rootItem.cyclePlan.sendCycleHour ||
        !rootItem.cyclePlan.startTime ||
        (rootItem.cyclePlan.endTime &&
          (dayjs(rootItem.cyclePlan.endTime).isBefore(rootItem.cyclePlan.startTime) || dayjs(rootItem.cyclePlan.endTime).isSame(rootItem.cyclePlan.startTime)))
      ) {
        isError = true
      }
    }
    if (isError) {
      ElMessage.error(`保存失败！请完善【开始节点】的基本信息`)
      return
    }
  }

  // 如果修改了已创建计划的开始时间，在保存时还需要校验一次当前计划有没有开始，已开始计划不允许修改开始时间
  if (planID.value && lastStartTime.value) {
    let newStartTime = ''
    if (startNode.config.type === 1) {
      newStartTime = startNode.config.oncePlan.executeTime || ''
    } else if (startNode.config.type === 2) {
      newStartTime = startNode.config.eventPlan.startTime || ''
    } else if (startNode.config.type === 3) {
      newStartTime = startNode.config.cyclePlan.startTime || ''
    }
    const now = dayjs()
    const initialStartTime = dayjs(lastStartTime.value)
    const afterStartTime = dayjs(newStartTime)
    if (!afterStartTime.isSame(initialStartTime)) {
      if (now.isSame(initialStartTime) || now.isAfter(initialStartTime)) {
        ElMessage.error(`保存失败！【开始节点】的计划开始时间不允许修改`)
        return
      }
    }
  }

  // 校验行为事件节点数据
  if (isErrorNode0(rootItem)) {
    ElMessage.error(`保存失败！请添加行为事件`)
    return
  }

  // 校验用户人群节点数据
  if (isErrorNode1(marketingPlanList)) {
    ElMessage.error('保存失败！请完善用户人群信息')
    return
  }

  // 校验等待节点数据
  if (isErrorNode6(marketingPlanList)) {
    ElMessage.error('保存失败！请添加等待时长')
    return
  }

  // 校验等待节点数据下游节点是否为空
  if (isErrorNode6Children(marketingPlanList)) {
    ElMessage.error('保存失败！等待节点下游信息不能为空')
    return
  }

  // 校验重名节点数据
  if (
    hasDuplicateProperty(
      marketingPlanList.filter((item) => !item.planStep || item.planStep?.type !== 11),
      'guname'
    )
  ) {
    ElMessage.error('保存失败！节点名称不能相同')
    return
  }

  // 校验自定义多事件营销计划数据
  if (isErrorDateRangeME(marketingPlanList)) {
    ElMessage.error('保存失败！自定义多事件营销有效期不能超过90天')
    return
  }

  // 校验数据未填写完整的节点数据 （规则、条件、发资源）
  if (isErrorEmptyData(marketingPlanList)) return

  if (planID.value) {
    let updateGuids: any = [] // 修改的节点
    let updateRemark1: any = []
    let changeRootBase = false // 修改根节点基础数据
    let changeRootEvent = false // 修改的是根节点事件类型
    let changeRootRefund = false // 修改的是根节点的退货退积分状态

    // 如果是编辑状态, 记录发生过改动的节点
    initData.value.forEach((item: any) => {
      const newItem = e.data.find((item2) => item2.id === item.id)
      if (newItem && item.type !== 0) {
        const { parentNodeType, ...nodeData } = newItem
        if (item.type === 'start' && item.config?.type === 2) {
          // 如果是根节点并且是事件营销，单独处理
          if (JSON.stringify(item) !== JSON.stringify(nodeData)) {
            const sendEvents_old = item.config.eventPlan.sendEvents
            const sendEvents_new = nodeData.config.eventPlan.sendEvents
            const refund_old = item.config.eventPlan.refund
            const refund_new = nodeData.config.eventPlan.refund
            if (JSON.stringify(sendEvents_old) === JSON.stringify(sendEvents_new)) {
              changeRootBase = true
            } else {
              let copyItem = _.cloneDeep(item)
              let copyNodeData = _.cloneDeep(nodeData)
              // 排除sendEvents再比较一次
              delete copyItem.config.eventPlan.sendEvents
              delete copyNodeData.config.eventPlan.sendEvents
              if (JSON.stringify(copyItem) !== JSON.stringify(copyNodeData)) {
                changeRootBase = true
              } else {
                changeRootBase = false
              }
              changeRootEvent = true
            }

            changeRootRefund = refund_old !== refund_new

            updateGuids.push(item.id)
          }
        } else {
          if (JSON.stringify(item) !== JSON.stringify(nodeData)) {
            updateGuids.push(item.id)
          }
        }
      }
    })

    if (changeRootBase) {
      updateRemark1.push(1)
    }

    if (changeRootEvent) {
      updateRemark1.push(2)
    }

    if (changeRootRefund) {
      updateRemark1.push(3)
    }

    editPlanData({
      updateGuids,
      updateRemark1,
      marketingPlanList,
    })
  } else {
    // 新建营销计划如果没有选择二级分类,则提示选择二级分类
    if (subCategoryID.value === 0) {
      selectCategoryRef.value?.init({
        title: '选择分类',
        desc: '将当前营销计划添加到：',
        categoryID: categoryID.value,
        success: ({ result, done }) => {
          done()
          // 更新当前数据需要保存的分类
          categoryID.value = result.categoryID
          subCategoryID.value = result.subCategoryID
          marketingPlanList.forEach((item) => {
            item.categoryID = result.categoryID
            item.subCategoryID = result.subCategoryID
          })
          editPlanData({
            updateGuids: [],
            updateRemark1: [],
            marketingPlanList,
          })
        },
      })
    } else {
      editPlanData({
        updateGuids: [],
        updateRemark1: [],
        marketingPlanList,
      })
    }
  }
}

// 初始化黑名单数据
const initBlackListData = ({ type, config, event_type }) => {
  const customProjects = $commonJS.getCustomTag()
  const projectIDs = customProjects.map((item: any) => item.projectID)
  const blackListItem: any = marketStore.blackListData.find((item: any) => item.type === event_type)
  if (config.openBlackList !== undefined) {
    let isMatch1 = false
    let isMatch2 = false
    if (type === 1) {
      isMatch1 = event_type === 3 && config.targetType === 3 && projectIDs.includes(projectID.value)
      isMatch2 = event_type === 1 && config.targetType === 5 && projectIDs.includes(projectID.value)
    }
    if (blackListItem?.targetTags?.length && !isMatch1 && !isMatch2) {
      config.openBlackList = true
      console.log('默认开启黑名单')
    } else {
      console.log('默认关闭黑名单')
    }
  }
}

const getDefaultData = async () => {
  const { defaultType_xk } = $commonJS.getPlanType(scene.value)

  // 如果为营销计划，且有销控限制, 则展示空画布
  if (!defaultType_xk.length) {
    initData.value = []
    ElMessage.error('无销控权限！')
    return
  }

  const id = await $commonJS.getUuid()
  const id1 = await $commonJS.getUuid([id])
  const defaultType = defaultType_xk[0].value

  // 付费会员插件单独处理，默认周期执行, 用户人群
  const isFromVipPrivilege = ['5'].includes(atype.value) && businessType.value === 'MP_VipPrivilege' && defaultType_xk.some((item) => item.value === 3)

  let result = [
    {
      id,
      parentId: [],
      type: 'start',
      index: 1,
      title: '',
      nodeType: 'normal',
      children: [],
      config: {},
    },
  ]
  // 营销规则
  if (['4', '5', '6'].includes(atype.value)) {
    if (isFromVipPrivilege) {
      result = result.concat([
        {
          id: id1,
          parentId: [id],
          type: 1,
          index: 2,
          title: '用户人群',
          nodeType: 'normal',
          children: [],
          config: {},
          nodeIndex: 1,
        },
      ])
    } else {
      result = result.concat([
        {
          id,
          parentId: [id],
          type: 0,
          index: 2,
          title: '行为事件',
          nodeType: 'normal',
          children: [],
          config: {},
        },
      ])
    }
    if (['4', '6'].includes(atype.value)) {
      result = result.concat([
        {
          id: id1,
          parentId: [id],
          type: 9,
          index: 3,
          title: '规则条件',
          nodeType: 'normal',
          children: [],
          config: {},
          nodeIndex: 1,
        },
      ])
    }
  } else {
    if (defaultType === 2) {
      result = result.concat([
        {
          id,
          parentId: [id],
          type: 0,
          index: 2,
          title: '行为事件',
          nodeType: 'normal',
          children: [],
          config: {},
        },
      ])
    } else {
      result = result.concat([
        {
          id: id1,
          parentId: [id],
          type: 1,
          index: 2,
          title: '用户人群',
          nodeType: 'normal',
          children: [],
          config: {},
          nodeIndex: 1,
        },
      ])
    }
  }

  // 根节点初始数据
  const type_data = {
    1: {
      oncePlan: {
        exeType: 1,
        executeTime: null,
        status: 1,
      },
    },
    2: {
      eventPlan: {
        applicationSence: [],
        businessActivityID: '',
        businessType: '',
        endTime,
        multiEventValidDays: 0,
        rollback: !['4', '5', '6'].includes(atype.value),
        sendEvents: [],
        startTime,
        status: 2,
        type: ['4', '5', '6'].includes(atype.value) ? +atype.value : 1,
        refund: false,
      },
    },
    3: {
      cyclePlan: {
        endTime,
        isRunning: false,
        sendCycle: 'day',
        sendCycleHour: '',
        sendCycleValue: '',
        startTime,
        status: 2,
        timingPlanLastExeDate: '',
        type: ['5', '6'].includes(atype.value) ? +atype.value : 1,
      },
    },
  }

  result.forEach((item) => {
    item.config = _.cloneDeep(init_type_data.find((sitem) => sitem.type === item.type)?.data || {})
    if (item.type === 'start') {
      if (isFromVipPrivilege) {
        const configData = type_data[3]
        configData.cyclePlan.endTime = '' // 特殊处理，默认永久有效
        item.config = { ...item.config, type: 3, ...configData }
      } else {
        const type = atype.value === '' ? defaultType : 2
        item.config = { ...item.config, type, ...type_data[type] }
      }
    }
    if (item.type === 1) {
      console.log('设置黑名单数据：')
      initBlackListData({ type: item.type, config: item.config, event_type: defaultType })
      if (isFromVipPrivilege) {
        if (queryTargetType.value) {
          item.config.targetType = queryTargetType.value
        }
        if (queryProp.value) {
          const [code, operator, value] = queryProp.value.split(',')
          item.config.userConditionOperator.conditions = [
            {
              code,
              operator,
              values: [value],
              cycle: '',
              relativeState: '',
            },
          ]
        }
      }
    }
  })
  initData.value = result
}

const getGuidsCount = async () => {
  const res: any = await getGuidsSummary({
    projectID: projectID.value,
    planID: planID.value,
    guidIndex: '',
  })
  if (res.bizCode === 1 && res.data) {
    guidsSummaryData.value = res.data
  }
}

onMounted(async () => {
  // 监听父级弹窗事件，保存节点数据
  listenEvent.value = (e) => {
    if (e.data.type == 'ims-marketing-save') {
      dateFlowRef.value?.handleConfirm()
    }
  }
  window.addEventListener('message', listenEvent.value, false)

  emitter.on('update-remark', () => {
    // 获取最新的模板数据
    getPlanTemplateDetail()
  })

  // 获取配置数据
  let requestGroup = [
    marketStore.fetchCondition(),
    marketStore.fetchTags(),
    marketStore.fetchEventSumUIData(),
    marketStore.fetchSendEvents({
      projectID: projectID.value,
    }),
    marketStore.fetchSegmentData(),
  ]

  // 单项目展示勋章
  if (!isGroupProject.value) {
    requestGroup.push(
      marketStore.fetchMedalOptions({
        mallID: mallID.value,
      })
    )
  }

  // 新增数据获取配置数据
  if (!planID.value && !copyPlanID.value && !tempID.value && !logID.value) {
    requestGroup.push(
      getPlanDetailData(
        {
          planID: 0,
        },
        false
      )
    )
  }

  // 黑名单数据
  if (!['4', '5', '6'].includes(atype.value)) {
    requestGroup.push(marketStore.fetchBlackList())
  }

  Promise.all(requestGroup).then(() => {})
  if (planID.value) {
    getGuidsCount()
    getPlanDetailData({
      planID: planID.value,
    })
  } else if (copyPlanID.value) {
    getCopyPlanGroupDetail()
  } else if (tempID.value) {
    getPlanTemplateDetail()
  } else if (logID.value) {
    getPlanDetailData({
      logID: logID.value,
    })
  } else {
    getDefaultData()
  }
})

onBeforeUnmount(() => {
  window.removeEventListener('message', listenEvent.value)
  emitter.off('update-remark')
})
</script>

<style lang="scss" scoped></style>
