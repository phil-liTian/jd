<template>
  <DataFlow
    :data="initData"
    title="运营计划"
    :summary="guidsSummaryData"
    :readonly="isReadOnly"
    :show-node-button="showNodeButton"
    :show-delete-button="showDeleteButton"
    @submit="handleSubmit"
  ></DataFlow>
  <select-category ref="selectCategoryRef"></select-category>
</template>

<script setup lang="ts">
import _ from 'lodash'
import { storeToRefs } from 'pinia'
import init_type_data from '../components/DataFlow/init_type_data'
import DataFlow from '../components/DataFlow/index.vue'
import SelectCategory from '../components/SelectCategory/index.vue'
import useMarketStore from '@/stores/market'
import useGlobalStore from '@/stores/global'
import dayjs from 'dayjs'

const marketStore = useMarketStore()
const globalStore = useGlobalStore()
const { mallID, isGroupProject } = storeToRefs(globalStore)

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const router = useRouter()
const planID = ref(Number(route.query.planID) || 0)
const copyPlanID = ref(Number(route.query.copyPlanID) || 0)
const projectID = ref(route.query.projectID)
const logID = ref(route.query.logID || '')
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const atype = ref(route.query.atype)
const initData = ref([])
const isReadOnly = ref(false)
const guidsSummaryData = ref([])
const selectCategoryRef = ref(null)
const showNodeButton = ref(false)
const showDeleteButton = ref(false)
const isSubmit = ref(false)
const lastStartTime = ref('') // 上一次设置的开始时间

const startTime = dayjs().format('YYYY-MM-DD HH:mm:ss')
const endTime = dayjs().add(6, 'day').format('YYYY-MM-DD') + ' 23:59:59'

provide('startTime', startTime)
provide('endTime', endTime)
provide('hideMsgTplField1', 1)

function getInitData(result) {
  let d: any = []

  // 组件是否只读
  if (planID.value) {
    isReadOnly.value = false
  } else if (!copyPlanID.value) {
    isReadOnly.value = true
  }

  result.forEach((item, index) => {
    if (item.parentGuids === null || !item.parentGuids.length) {
      // 暂存上一次创建计划的开始时间，用于保存时和修改后的开始时间进行比较
      if (planID.value) {
        if (item.type === 2) {
          lastStartTime.value = item.eventNotice.startTime || ''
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
        index: item.noticeStep?.index || 1,
        title: item.guname,
        config: {
          type: item.type,
          name: item.name,
          eventNotice: item.eventNotice,
        },
        nodeType: 'normal',
      })
      // 事件营销
      if (item.type === 2) {
        d.push({
          _id: null,
          id: item.guid,
          parentId: [item.guid],
          type: 0,
          index: item.noticeStep?.index || 2,
          title: '行为事件',
          config: {
            sendEvents: item.eventNotice?.sendEvents || [],
          },
          nodeType: 'normal',
        })
      }
    } else {
      // 其他节点
      d.push({
        _id: item.id,
        id: item.guid,
        parentId: item.parentGuids,
        type: item.noticeStep?.type,
        index: item.noticeStep?.index,
        title: item.guname,
        config: item.noticeStep,
        nodeIndex: item.noticeStep?.guidIndex,
        nodeType: 'normal',
      })
    }
  })

  initData.value = d
}

// 获取营销计划详情数据
const getPlanDetailData = async (query) => {
  const res: any = await getNoticeDetail({
    projectID: projectID.value,
    ...query,
  })
  if (res.bizCode === 1) {
    const result = res.data.noticeGroups || []
    getInitData(result)
  }
}

const editPlanData = async (e) => {
  isSubmit.value = true
  try {
    const res: any = await addOrEditNotice({
      updateGuids: planID.value ? e.updateGuids : [],
      op: planID.value ? 3 : 1, // 1:新建 2:删除  3:编辑
      marketingNoticeList: e.marketingNoticeList,
    })
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
      // 跳转发布列表
      gotoPlanList()
    } else {
      ElMessage.error(res?.msg || '保存失败')
    }
  } catch (e) {}
  isSubmit.value = false
}

const gotoPlanList = () => {
  const queryData = atype.value ? { atype: atype.value } : {}
  router.replace({
    name: 'noticeList',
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

function isErrorNode0(data) {
  return data.type === 2 && !data.eventNotice?.sendEvents?.length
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

  const filterArray = arr.filter((item) => checkRuleError(item.noticeStep) || checkConditionError(item.noticeStep) || checkResourceError(item.noticeStep))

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
  let marketingNoticeList: any = []
  let updateGuids: any = []

  const startNode = e.data.find((item) => item.type === 'start')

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
      noticeID: planID.value || e.nextPlanID,
      type: startNode.config.type,
    }

    if (item.type === 'start') {
      // 根节点
      marketingNoticeList.push({
        ...baseData,
        name: item.config.name,
        eventNotice: item.config.eventNotice,
        noticeStep: null,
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
        marketingNoticeList.push({
          ...baseData,
          noticeStep: {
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

  // 判断计划名称是否为空
  const rootItem = marketingNoticeList.find((item) => !item.parentGuids?.length)
  if (!rootItem?.name) {
    ElMessage.error(`保存失败！请输入【开始节点】的计划名称`)
    return
  }

  // 计划时间判断
  if (
    rootItem.type === 2 &&
    (!rootItem.eventNotice.startTime ||
      (rootItem.eventNotice.endTime &&
        (dayjs(rootItem.eventNotice.endTime).isBefore(rootItem.eventNotice.startTime) ||
          dayjs(rootItem.eventNotice.endTime).isSame(rootItem.eventNotice.startTime))))
  ) {
    ElMessage.error(`保存失败！请完善【开始节点】的基本信息`)
    return
  }

  // 如果修改了已创建计划的开始时间，在保存时还需要校验一次当前计划有没有开始，已开始计划不允许修改开始时间
  if (planID.value && lastStartTime.value) {
    let newStartTime = ''
    if (startNode.config.type === 2) {
      newStartTime = startNode.config.eventNotice.startTime || ''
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

  if (rootItem.eventNotice.pushType === 1 && !rootItem.eventNotice.mobiles?.length) {
    console.log('rootItem:', rootItem)
    ElMessage.error(`保存失败！请添加【开始节点】的手机号`)
    return
  }

  if (rootItem.eventNotice.pushType === 2 && !rootItem.eventNotice.emails?.length) {
    ElMessage.error(`保存失败！请添加【开始节点】的电子邮箱地址`)
    return
  }

  // 校验行为事件节点数据
  if (isErrorNode0(rootItem)) {
    ElMessage.error(`保存失败！请添加行为事件`)
    return
  }

  // 校验重名节点数据
  if (hasDuplicateProperty(marketingNoticeList, 'guname')) {
    ElMessage.error('保存失败！节点名称不能相同')
    return
  }

  // 校验数据未填写完整的节点数据 （规则、条件、发资源）
  if (isErrorEmptyData(marketingNoticeList)) return

  if (planID.value) {
    editPlanData({
      updateGuids,
      marketingNoticeList,
    })
  } else {
    // 新建营销计划如果没有选择二级分类,则提示选择二级分类
    if (subCategoryID.value === 0) {
      selectCategoryRef.value?.init({
        title: '选择分类',
        categoryID: categoryID.value,
        success: ({ result, done }) => {
          done()
          // 更新当前数据需要保存的分类
          categoryID.value = result.categoryID
          subCategoryID.value = result.subCategoryID
          marketingNoticeList.forEach((item) => {
            item.categoryID = result.categoryID
            item.subCategoryID = result.subCategoryID
          })
          editPlanData({
            updateGuids,
            marketingNoticeList,
          })
        },
      })
    } else {
      editPlanData({
        updateGuids,
        marketingNoticeList,
      })
    }
  }
}

const getDefaultData = async () => {
  const id = await $commonJS.getUuid()
  const id1 = await $commonJS.getUuid([id])
  const id2 = await $commonJS.getUuid([id, id1])

  let result = [
    {
      id,
      parentId: [],
      type: 'start',
      index: 1,
      title: '运营计划',
      nodeType: 'normal',
      children: [],
      config: {},
    },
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
    {
      id: id2,
      parentId: [id1],
      type: 7,
      index: 4,
      title: '发消息',
      nodeType: 'normal',
      children: [],
      config: {},
      nodeIndex: 1,
    },
  ]

  result.forEach((item) => {
    if (item.type === 'start') {
      item.config = {
        name: '运营计划',
        type: 2,
        oncePlan: null,
        eventNotice: {
          emails: [],
          endTime: endTime,
          mobiles: [],
          pushType: 1,
          sendEvents: [],
          startTime: startTime,
          status: 2,
          type: 11,
        },
      }
    } else {
      item.config = _.cloneDeep(init_type_data.find((sitem) => sitem.type === item.type)?.data || {})
    }
  })

  initData.value = result
}

onMounted(async () => {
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
  // 勋章只在单项目才展示
  if (!isGroupProject.value) {
    requestGroup.push(
      marketStore.fetchMedalOptions({
        mallID: mallID.value,
      })
    )
  }
  Promise.all(requestGroup).then(() => {})
  if (planID.value) {
    getPlanDetailData({
      noticeID: planID.value,
    })
  } else if (logID.value) {
    getPlanDetailData({
      logID: logID.value,
    })
  } else {
    getDefaultData()
  }
})
</script>

<style lang="scss" scoped></style>
