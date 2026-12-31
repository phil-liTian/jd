<template>
  <div class="main" :class="{ 'main--full': !props.showHeader }">
    <!-- 头部 -->
    <div v-if="props.showHeader" class="hd-fixed">
      <div class="title">
        {{ props.title }}<span v-if="baseInfo">（{{ baseInfo.project.name }}）</span>
      </div>
      <div class="right-btns" v-if="showButtonType === 1 && !props.readonly">
        <el-button round plain @click="handleCancel(true)">取消</el-button>
        <el-button type="primary" round @click="handleConfirm">保存</el-button>
      </div>
      <div class="right-btns" v-if="showButtonType === 2">
        <el-button type="primary" round @click="handleCancel(false)">关闭</el-button>
      </div>
    </div>
    <!-- 画布 -->
    <div class="bg">
      <div class="scrollbar">
        <div id="dragger">
          <div id="canvas">
            <div id="scaler">
              <div id="root">
                <div id="nodes">
                  <template v-for="(node, index) in workflowData" :key="node.id">
                    <div
                      :class="{
                        'nodes-outline': node.type === '' && node.children.length > 1,
                      }"
                    >
                      <div v-if="node.type === '' && node.children.length > 1" class="nodes-outline--h"></div>
                      <Node :data="node"></Node>
                    </div>
                  </template>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>

  <ActionBar @change="handleChangeZoom"></ActionBar>

  <PanelNode ref="panelNodeRef" :scale="scaleValue"></PanelNode>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import useMarketStore from '@/stores/market'
import _common from './utils/index'
import Drag from '@/scripts/move'
import Node from './components/Node.vue'
import ActionBar from './components/ActionBar.vue'
import PanelNode from './components/PanelNode.vue'
import { emitter } from '@/utils/eventBus'
import init_type_data from './init_type_data'
import _ from 'lodash'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

interface Props {
  data: any
  settingData?: any
  title: string
  summary: any
  readonly: boolean
  showNodeButton?: boolean
  showDeleteButton?: boolean
  showHeader?: boolean
  showButtonType?: number
}

const props = withDefaults(defineProps<Props>(), {
  data: [],
  settingData: {},
  title: '',
  summary: [],
  readonly: false,
  showNodeButton: true,
  showDeleteButton: true,
  showHeader: true,
  showButtonType: 1,
})

const emit = defineEmits<{
  (e: 'submit', data: any): void
}>()

const globalStore = useGlobalStore()
const marketStore = useMarketStore()
const { baseInfo } = storeToRefs(globalStore)

const route = useRoute()
const router = useRouter()

const atype = ref(route.query.atype)
const nextPlanID = ref(Number(route.query.planID) || 0)
const projectID = ref(+route.query.projectID)
const categoryID = ref(Number(route.query.categoryID) || 0)
const subCategoryID = ref(Number(route.query.subCategoryID) || 0)
const workflowDataSubmit: any = ref([])
const workflowData = ref([])
const panelNodeRef = ref(null)
const dragObj = ref(null)
const scaleValue = ref(1)

// 营销类型
const eventType = computed(() => {
  const d = workflowDataSubmit.value.find((item) => item.type === 'start')
  return d?.config?.type || []
})

// 事件类型
const sendEvents = computed(() => {
  const value = workflowDataSubmit.value.find((item) => item.type === 'start')
  if (['11'].includes(atype.value)) {
    return value?.config?.eventNotice?.sendEvents || []
  } else {
    return value?.config?.eventPlan?.sendEvents || []
  }
})

const readonlyValue = computed(() => props.readonly)
const showNodeButtonValue = computed(() => props.showNodeButton)
const showDeleteButtonValue = computed(() => props.showDeleteButton)
const planSettingData = computed(() => props.settingData)
const summaryValue = computed(() => props.summary)

const nodeList = computed(() => [
  {
    name: '',
    iconName: 'icon-start',
    bgColor: '#7389A7',
    type: 'start',
    children: [],
    nodeType: 'normal',
  },
  {
    name: '行为事件',
    iconName: 'icon-dongzuo',
    bgColor: '#b9b937',
    type: 0,
    children: sendEvents.value.length > 1 ? [3] : [3, 4, 6, 7, 8, 12],
    nodeType: 'normal',
    desc: '',
  },
  {
    name: '用户人群',
    iconName: 'icon-kequn',
    bgColor: '#da7e7e',
    type: 1,
    children: eventType.value === 1 ? [7, 10] : eventType.value === 3 ? [2, 7, 10] : [],
    nodeType: 'normal',
    desc: '',
  },
  {
    name: '用户判断',
    iconName: 'icon-userpanduan',
    bgColor: '#f0b17e',
    type: 2,
    children: eventType.value === 2 ? [7, 8] : [7, 8, 10],
    nodeType: 'decision',
    desc: '即通过上一个节点的营销数据，基于该节点判断用户是否满足指定的用户属性条件或标签，并生成 “ 是、否 ” 两个条件分支，然后针对不同的条件分支配置不同的营销动作。',
  },
  {
    name: '并行',
    iconName: 'icon-binghang',
    bgColor: '#83a160',
    type: '',
    children: [4, 6, 7, 8],
    nodeType: 'condition',
    desc: '',
  },
  {
    name: '并行',
    iconName: 'icon-binghang',
    bgColor: '#83a160',
    type: 3,
    children: [6, 7, 8],
    nodeType: 'normal',
    desc: '针对上一个节点选定的 “ 行为事件 ” 配置多组营销规则条件，然后针对不同的并行节点配置不同的营销动作，节点之间互不影响、同时执行。',
  },
  {
    name: '判断',
    iconName: 'icon-tiaojian',
    bgColor: '#45a697',
    type: 4,
    children: [4, 6, 7, 8],
    nodeType: 'decision',
    desc: '即用户行为事件是否满足 “ 判断 ” 节点中配置的规则条件，并生成 “ 是、否 ” 两个条件分支，然后针对两个条件分支分别配置不同的营销动作。',
  },
  {
    name: '事件判断',
    iconName: 'icon-eventpanduan',
    bgColor: '#c88d8d',
    type: 5,
    children: [7, 8],
    nodeType: 'decision',
    desc: '截止某一个时间点（监测时长），判断用户在这段时间内是否做过某件事，如：券发放后等待 2小时，判断用户是否在 “ 2小时内进行过券核销 ”。',
  },
  {
    name: '等待',
    iconName: 'icon-dengdai',
    bgColor: '#c27aca',
    type: 6,
    children: eventType.value === 2 ? [2, 5, 7, 8] : [2, 5, 7, 8, 10],
    nodeType: 'normal',
    desc: '即通过上一个节点的营销数据，延时等待指定的一段时间后，进入下一个营销节点再进行后续营销执行，如：券发放后 “ 等待 2小时 ” ，再判断用户 2小时内是否进行过券核销。',
  },
  {
    name: '发资源',
    iconName: 'icon-jihui',
    bgColor: '#e99db8',
    type: 7,
    children: [6],
    nodeType: 'normal',
    desc: '针对满足营销条件的用户发放营销资源，营销资源包括 “ 权益发放 ” 和 “ 消息推送 ” 。',
  },
  {
    name: '加入分群',
    iconName: 'icon-userbiaoqian',
    bgColor: '#8e95db',
    type: 8,
    children: [6],
    nodeType: 'normal',
    desc: '即通过上一个节点的营销数据，加入指定的用户分群，方便查询分群用户明细或者进行二次营销，如：单日消费满 5 笔的用户，加入 “ 高频消费会员 ” 用户分群。',
  },
  {
    name: '规则条件',
    iconName: 'icon-tiaojian',
    bgColor: '#45a697',
    type: 9,
    children: [],
    nodeType: 'normal',
    desc: '',
  },
  {
    name: 'A/B测试',
    iconName: 'icon-ABceshi',
    bgColor: '#44d082',
    type: 10,
    children: [],
    nodeType: 'normal',
    desc: '针对上一个节点选定的 “ 用户人群 ” 按照一定的规则拆分为多个用户分群，然后针对不同的分群用户进行差异化营销。A/B测试仅适用于单次执行、周期执行的营销计划。',
  },
  {
    name: '空节点',
    iconName: '',
    bgColor: '#ddd',
    type: 11,
    children: [],
    nodeType: 'normal',
    desc: '用于节点占位，不展示',
  },
  {
    name: '营销关系',
    iconName: 'icon-relationship',
    bgColor: '#92bfd2',
    type: 12,
    children: [3, 4, 7],
    nodeType: 'normal',
    desc: '即当前营销计划与指定的其它营销计划的关系，如：用户行为事件若参与了其他营销计划，就不能参加当前营销计划。',
  },
])

provide('nextPlanID', nextPlanID)
provide('nodeList', nodeList)
provide('workflowDataSubmit', workflowDataSubmit)
provide('workflowData', workflowData)
provide('eventType', eventType)
provide('readonly', readonlyValue)
provide('showNodeButton', showNodeButtonValue)
provide('showDeleteButton', showDeleteButtonValue)
provide('summary', summaryValue)
provide('dragObj', dragObj)
provide('sendEvents', sendEvents)
provide('planSettingData', planSettingData)

// // 重新计算画布大小，并居中
function center() {
  let dragger = document.getElementById('dragger')
  let canvas = document.getElementById('canvas')
  let nodes = document.getElementById('nodes')
  canvas.style.width = Math.max(nodes.offsetWidth, document.body.clientWidth) * 2 + 'px'
  canvas.style.height = nodes.offsetHeight * 2 + 'px'
  canvas.style.paddingLeft = (canvas.offsetWidth - nodes.offsetWidth) / 2 + 'px'
  canvas.style.paddingTop = (canvas.offsetHeight - nodes.offsetHeight) / 2 + 'px'
  dragger.scrollLeft = (canvas.offsetWidth - dragger.clientWidth) / 2
  dragger.scrollTop = (canvas.offsetHeight - nodes.offsetHeight) / 2 - 100
}

const handleChangeZoom = (value) => {
  scaleValue.value = value
}

// 返回计划列表页面
const gotoFromPage = () => {
  const obj = {
    projectID: projectID.value,
    categoryID: categoryID.value,
    subCategoryID: subCategoryID.value,
  }
  if (atype.value) {
    obj.atype = atype.value
  }
  router.replace({
    name: atype.value == '11' ? 'noticeList' : 'planList',
    query: {
      ...obj,
    },
  })
}

const handleCancel = (fromListPage) => {
  if (window.opener) {
    // 如果是新开窗口打开的，关闭当前窗口，聚焦到上一个页面
    window.close()
    if (!window.opener.closed) {
      window.opener.focus()
    }
  } else {
    // 如果是单独打开的窗口
    if (fromListPage) {
      // 刷新当前窗口，返回列表页
      gotoFromPage()
    } else {
      // 直接关闭当前窗口
      window.open('about:blank', '_top').close()
    }
  }
}

const handleConfirm = () => {
  emit('submit', { data: workflowDataSubmit.value, nextPlanID: nextPlanID.value })
}

// 扁平化节点
const flattenChildren = (data) => {
  let result = []
  for (let i = 0; i < data.length; i++) {
    const item = data[i]
    const { children, ...params } = item
    if (item.type !== '' && item.type !== 'end' && item.parentNodeType !== 'decision') {
      result.push(params)
    }
    if (item.children?.length) {
      const d = flattenChildren(item.children)
      if (d.length) {
        result = result.concat(d)
      }
    }
  }
  return result
}

const getTree = (nodes) => {
  if (!nodes.length) return []

  let result: any = []

  // 查找需要挂载的父级节点
  function findNode(data, options = {}) {
    const { type, hasType, targetIds } = options

    function matchesConditions(node) {
      const excludeStart = eventType.value !== 2 || node.type !== 'start'

      if (!excludeStart) return false

      if (targetIds?.length > 1) {
        const ids = _common.getParentIdsAndTypes(node).map((item) => item.id)
        return excludeStart && targetIds.length === new Set(ids).size && targetIds.every((id) => ids.includes(id))
      }

      return (
        excludeStart &&
        node.id === targetIds[0] &&
        (type === undefined || node.type === type) &&
        (hasType === undefined || (hasType ? node.type !== '' : node.type === ''))
      )
    }

    function recursiveFind(nodes) {
      for (let node of nodes) {
        if (matchesConditions(node)) {
          return { isMatch: true, list: nodes, index: nodes.indexOf(node) }
        }
        if (node.children?.length) {
          const result = recursiveFind(node.children)
          if (result.isMatch) {
            return result
          }
        }
      }
      return { isMatch: false }
    }

    return recursiveFind(data)
  }

  // 渲染节点数据
  function renderingData({ list, index, insertData }) {
    if (list[index].parentNodeType === 'condition') {
      list[index].children.push(insertData)
      list[index].children.sort((a, b) => a.index - b.index) // 排序一次 防止顺序错乱
    } else {
      list.splice(index + 1, 0, insertData)
    }
  }

  // 递归处理条件节点
  function repeatCondition(data, item) {
    if (!item.children?.length) {
      // 占位节点
      item.children = [
        { id: `${item.id}_true`, cid: item.id, type: item.type, nodeType: 'normal', parentNodeType: 'decision', children: [], nodeIndex: 1 },
        { id: `${item.id}_false`, cid: item.id, type: item.type, nodeType: 'normal', parentNodeType: 'decision', children: [], nodeIndex: 0 },
      ]
    }

    for (let j = 0; j < item.children.length; j++) {
      const firstItem = item.children[j]
      const firstChild = data.find((item2) => item2?.parentId?.length === 1 && item2.parentId[0] === firstItem.cid && item2.nodeIndex === firstItem.nodeIndex)
      if (firstChild) {
        if ([2, 4, 5].includes(firstChild.type)) {
          repeatCondition(data, firstChild)
        }
        if ([10].includes(firstChild.type)) {
          repeatAB(data, firstChild)
        }
        // 如果子节点有该数据，不再push
        if (!_common.findNode(firstItem.children, firstChild.id)) {
          firstItem.children.push(firstChild)
        }
      }
    }
  }

  // 递归处理A/B测试节点
  function repeatAB(data, item) {
    if (!item.children?.length) {
      const filterData = data.filter((item2) => item2?.parentId?.length === 1 && item2.parentId[0] === item.id)
      filterData.sort((a, b) => a.index - b.index)
      filterData.forEach((item) => {
        item.parentNodeType = 'ab'
      })
      item.children = filterData
    }
    for (let j = 0; j < item.children.length; j++) {
      const firstItem = item.children[j]
      const firstChild = data.find((item2) => item2?.parentId?.length === 1 && item2.parentId[0] === firstItem.id)
      if (firstChild) {
        if ([10].includes(firstChild.type)) {
          repeatAB(data, firstChild)
        }
        if (!firstItem.children) {
          firstItem.children = []
        }
        firstItem.children.push(firstChild)
      }
    }
  }

  // 如果没有找到父级节点，暂存用于下次循环的节点数据
  function saveRepeatData(result, nextData, item) {
    if (!_common.findNode(result, item.id)) {
      nextData.push(item)
    }
  }

  function repeatFind(data) {
    let nextData: any = []
    for (let i = 0; i < data.length; i++) {
      const { isMatch } = findNode(result, { targetIds: [data[i].id], type: data[i].type })

      if (!data[i].children) {
        data[i].children = []
      }
      if (!isMatch) {
        if (data[i].parentId === null || data[i].parentId?.length === 0) {
          const node0 = data.find((item) => item.type === 0)
          if (node0) {
            result.unshift(data[i], node0) // 事件营销：根节点下需要挂载一个虚拟的行为事件节点
          } else {
            result.unshift(data[i])
          }
        } else if ([3].includes(data[i].type)) {
          // 并行节点
          console.log('----condition---', data[i].id)
          const { list, index } = findNode(result, { targetIds: data[i].parentId, hasType: true })
          const { isMatch } = findNode(result, { targetIds: data[i].parentId, hasType: false })
          if (!isMatch) {
            if (list) {
              const nextChildren = {
                id: list[index].id,
                parentId: [list[index].id],
                type: '',
                nodeType: 'condition',
                children: [],
              }
              let childrenNodes = data
                .filter((item) => item?.parentId && item.parentId[0] === data[i].parentId[0] && item.type !== 0)
                .sort((a, b) => a.index - b.index) // 排序一次 防止顺序错乱
              childrenNodes.forEach((item) => {
                item.parentNodeType = 'condition'
              })
              nextChildren.children.push(...childrenNodes)
              renderingData({
                list,
                index,
                insertData: nextChildren,
              })
            } else {
              saveRepeatData(result, nextData, data[i])
            }
          }
        } else if ([2, 4, 5].includes(data[i].type)) {
          const { list, index } = findNode(result, { targetIds: data[i].parentId })
          repeatCondition(data, data[i]) // 处理条件节点子节点
          console.log('----decision---', data[i].id)
          if (list) {
            renderingData({
              list,
              index,
              insertData: data[i],
            })
          } else {
            saveRepeatData(result, nextData, data[i])
          }
        } else if ([10].includes(data[i].type)) {
          // A/B测试节点
          console.log('----abtest---', data[i].id)
          const { list, index } = findNode(result, { targetIds: data[i].parentId })
          repeatAB(data, data[i]) // 处理A/B测试节点子节点
          if (list) {
            renderingData({
              list,
              index,
              insertData: data[i],
            })
          } else {
            saveRepeatData(result, nextData, data[i])
          }
        } else {
          // 普通节点
          console.log('----normal---', data[i].id)
          const { list, index } = findNode(result, { targetIds: data[i].parentId })
          if (list) {
            renderingData({
              list,
              index,
              insertData: data[i],
            })
          } else {
            saveRepeatData(result, nextData, data[i])
          }
        }
      }
    }

    // 有没有查询完成的节点继续查询
    if (nextData.length) {
      repeatFind(nextData)
    }
  }

  repeatFind(nodes)

  result = result.concat([
    {
      id: '',
      parentId: '',
      type: 'end',
      nodeType: 'end',
    },
  ])

  return result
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

// 改变营销事件类型,同步修改并行节点和判断节点里面已填写的营销数据
const handleChangeType = async (data) => {
  const hasUuids = workflowDataSubmit.value.map((item) => item.id)
  const guid = await $commonJS.getUuid(hasUuids)

  if (workflowDataSubmit.value.length > 2) return
  let d = null
  if (data.type === 2) {
    d = {
      id: workflowDataSubmit.value[0].id,
      parentId: [workflowDataSubmit.value[0].id],
      type: 0,
      index: 2,
      title: '行为事件',
      nodeType: 'normal',
      children: [],
      config: {},
      isNewNode: true,
    }
  } else if ([1, 3].includes(data.type)) {
    d = {
      id: guid,
      parentId: [workflowDataSubmit.value[0].id],
      type: 1,
      index: 2,
      title: '用户人群',
      nodeType: 'normal',
      children: [],
      config: {},
      isNewNode: true,
      nodeIndex: 1,
    }
  }
  if (d) {
    d.config = _.cloneDeep(init_type_data.find((item) => item.type === d.type)?.data || {})
    if ([1].includes(d.type)) {
      console.log('设置黑名单数据：')
      initBlackListData({ type: d.type, config: d.config, event_type: data.type })
    }
    if (workflowDataSubmit.value.length > 1) {
      workflowDataSubmit.value[1] = d
    } else {
      workflowDataSubmit.value.push(d)
    }
    const treeData = JSON.parse(JSON.stringify(workflowDataSubmit.value))
    workflowData.value = getTree(treeData)
  }
}

const getUpdateUsedEventData = (submitData, eventData) => {
  submitData.forEach((item) => {
    if ([3, 4, 9].includes(item.type)) {
      const copyData = init_type_data.find((sitem) => sitem.type === item.type)?.data || {}
      if (eventData.length === 0) {
        item.config = _.cloneDeep(copyData)
      } else if (eventData.length === 1) {
        item.config = _.cloneDeep(copyData)
        item.config.eventRule.sendType = 'event'
        item.config.eventRule.sendEvent = eventData[0]
        if (!item.config.eventRule.targetType) {
          if (eventType.value === 2) {
            item.config.eventRule.targetType = 2
          } else {
            item.config.eventRule.targetType = 1
          }
        }
      } else {
        let d = []
        for (let i = 0; i < eventData.length; i++) {
          if (!item.config.multiEventRules?.map((item) => item.sendEvent).includes(eventData[i])) {
            d.push({
              order: 0,
              sendEvent: eventData[i],
              eventRuleFiltersOp: 0,
              eventRuleFilters: [],
              sendEventConditionGroup: {
                operator: '',
                conditions: [],
              },
            })
          } else {
            const result = item.config.multiEventRules.find((item) => item.sendEvent === eventData[i])
            if (result) {
              d.push(result)
            }
          }
        }
        // 更新排序字段
        d.forEach((item, index) => {
          item.order = index + 1
        })
        item.config.multiEventRules = d
        if (!item.config.eventRule.scene) {
          item.config.eventRule.scene = 'OneDayME'
        }
        if (!item.config.eventRule.sendType || item.config.eventRule.sendType === 'event') {
          item.config.eventRule.sendType = 'notmeand'
        }
        if (!item.config.eventRule.targetType) {
          if (eventType.value === 2) {
            item.config.eventRule.targetType = 2
          } else {
            item.config.eventRule.targetType = 1
          }
        }
      }
    }
  })
  return submitData
}

const handleChangeSendEvents = (data) => {
  const { eventsData, type, needChange } = data

  let filterData = []
  if (needChange) {
    if (eventsData.length === 0) {
      filterData = workflowDataSubmit.value.filter((item) => ['start', 0].includes(item.type))
    } else if (eventsData.length === 1) {
      filterData = getUpdateUsedEventData(workflowDataSubmit.value, eventsData)
    } else {
      if (type !== 3) {
        filterData = workflowDataSubmit.value.filter((item) => ['start', 0].includes(item.type))
      } else {
        filterData = getUpdateUsedEventData(workflowDataSubmit.value, eventsData)
      }
    }
  } else {
    filterData = getUpdateUsedEventData(workflowDataSubmit.value, eventsData)
  }

  // 重新渲染节点树
  const treeData = JSON.parse(JSON.stringify(filterData))
  workflowData.value = getTree(treeData)
}

watch(
  () => props.data,
  (value) => {
    if (value.length) {
      workflowDataSubmit.value = JSON.parse(JSON.stringify(value))
      const data = JSON.parse(JSON.stringify(value))
      workflowData.value = getTree(data)
      nextTick(() => {
        center()
      })
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

// 实时扁平化树状数据
watch(
  () => workflowData.value,
  (value) => {
    workflowDataSubmit.value = flattenChildren(value)
  },
  {
    immediate: true,
    deep: true,
  }
)

const handAddNode = (e) => {
  const { event, data, parentId, parentNode, buttonType } = e
  if (buttonType === 'condition') {
    if (data.children.length === 5) {
      ElMessage.error('并行节点最多添加5条')
      return
    }
    insertNode(data, parentId, parentNode, buttonType)
  } else if (buttonType === 'pannel') {
    insertNode(data, parentId, parentNode, buttonType)
  } else {
    panelNodeRef.value?.showPanel({
      position: {
        pageX: event.pageX,
        pageY: event.pageY,
        offsetX: event.offsetX,
        offsetY: event.offsetY,
      },
      data,
    })
  }
}

const handleDeleteNode = (data) => {
  let nodeData = JSON.parse(JSON.stringify(workflowData.value))
  const { id, parentId, nodeType, parentNodeType } = data
  const { parentList, nodeIndex, parentsList, parentsItemNodeIndex } = _common.getNodeById(nodeData, id)

  // 获取当前删除节点的父级节点类型集合
  const filterType = []
  for (let i = 0; i < parentId.length; i++) {
    let { type } = _common.getNodeById(nodeData, parentId[i])
    if (type === 11) {
      const decisionItem = workflowDataSubmit.value.find((item2) => item2.id == parentId[i])
      if (decisionItem?.parentId) {
        type = workflowDataSubmit.value.find((item) => item.id === decisionItem?.parentId[0]).type
      }
    }
    if (type !== null) {
      const children = nodeList.value.find((item) => item.type === type)?.children
      filterType.push(children)
    }
  }
  const childrenNodes = _common.getIntersection(filterType)

  let childrenNodesData = []
  // 获取当前删除节点的最后两个孩子节点
  if (nodeType === 'decision') {
    const lastChildrens = _common.getParentIdsAndTypes(data)
    const ids = lastChildrens.map((item) => item.id)
    const filterIds = [...new Set(ids)]
    childrenNodesData = _common.getNodeChildrensByParentIds(nodeData, filterIds)
  } else {
    childrenNodesData = _common.getNodeChildrens(nodeData, data)
  }

  const types = childrenNodesData.map((item) => item.type)
  const childrenNodesType = [...new Set(types)]

  if (childrenNodesType.length) {
    const isMatch = childrenNodesType.every((item) => childrenNodes.includes(item))
    if (!isMatch) {
      ElMessage.error('删除失败！存在依赖于当前节点的其它营销节点')
      return
    }
  }

  ElMessageBox.confirm('确认删除当前节点组件？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      if (parentsList && parentsList[parentsItemNodeIndex]?.parentNodeType === 'decision' && parentsList[parentsItemNodeIndex].children?.length === 1) {
        // 注意：特殊情况，如果删除的是条件节点的是否节点里面的元素，如果是否节点里面的元素个数只有一个，则用默认的空节替换掉删除的节点
        const hasUuids = workflowDataSubmit.value.map((item) => item.id)
        const guid = await $commonJS.getUuid(hasUuids)
        let title = nodeList.value.find((item) => item.type === 11)?.name
        const typeCount_11 = workflowDataSubmit.value.filter((item) => item.type === 11).length
        const emptyNodeData = {
          id: guid,
          parentId: [id],
          type: 11,
          title: `${title}${typeCount_11 || ''}`,
          index: 1,
          nodeType: 'normal',
          children: [],
          config: {},
          isNewNode: true,
        }
        parentList.splice(nodeIndex, 1, emptyNodeData)
      } else {
        parentList.splice(nodeIndex, 1)
        if (parentNodeType === 'condition') {
          // 如果并行节点的子节点都删除了，则删除整个并行节点
          if (!parentList.length) {
            parentsList.splice(parentsItemNodeIndex, 1)
          }
        }
      }
      // 更新节点数据
      _common.updateNextChildrenParentId(nodeData)
      // 触发修改
      emitter.emit('change', {
        event: 'update',
        data: nodeData,
      })
    })
    .catch((res) => {})
}

// 初始化营销事件数据
const initEventData = (config) => {
  if (sendEvents.value.length) {
    if (sendEvents.value.length === 1) {
      config.eventRule.scene = ''
      config.eventRule.sendType = 'event'
      config.eventRule.sendEvent = sendEvents.value[0]
    } else if (sendEvents.value.length > 1) {
      for (let i = 0; i < sendEvents.value.length; i++) {
        config.eventRule.scene = 'OneDayME'
        config.eventRule.sendType = 'notmeand' // 默认多事件无序
        config.multiEventRules.push({
          order: i + 1,
          sendEvent: sendEvents.value[i],
          eventRuleFiltersOp: 0,
          eventRuleFilters: [],
          sendEventConditionGroup: {
            operator: '',
            conditions: [],
          },
        })
      }
    }
    // 事件营销, 用户人群默认为全部用户, 其他的默认为: 按标签筛选
    if (eventType.value === 2) {
      config.eventRule.targetType = 2
    } else {
      config.eventRule.targetType = 1
    }
  }
}

const initMonitorTimeSetData = (config, pevNode) => {
  if (pevNode.config?.waitTimeSet) {
    const { type, cycle, cycleValue, time, nextTime } = pevNode.config.waitTimeSet
    config.eventRule.monitorTimeSet.type = type
    if (type === 1) {
      config.eventRule.monitorTimeSet.cycle = cycle
      config.eventRule.monitorTimeSet.cycleValue = cycleValue
      config.eventRule.monitorTimeSet.time = ''
      config.eventRule.monitorTimeSet.nextTime = ''
    } else if (type === 2) {
      config.eventRule.monitorTimeSet.cycle = ''
      config.eventRule.monitorTimeSet.cycleValue = ''
      config.eventRule.monitorTimeSet.time = time
      config.eventRule.monitorTimeSet.nextTime = ''
    } else if (type === 3) {
      config.eventRule.monitorTimeSet.cycle = ''
      config.eventRule.monitorTimeSet.cycleValue = ''
      config.eventRule.monitorTimeSet.time = ''
      config.eventRule.monitorTimeSet.nextTime = nextTime
    }
  }
}

const getNodeCountByType = (type) => {
  return workflowDataSubmit.value.filter((item) => item.type === (type === '' ? 3 : type)).length
}

// 根据类型获取默认插入的节点数据
const getInsertData = (type, parentId, pevNode, id, id2, id3) => {
  let config: any = _.cloneDeep(init_type_data.find((item) => item.type === (type === '' ? 3 : type))?.data || {})

  // 给并行节点和判断节点初始化事件数据
  if (['', 3, 4, 9].includes(type)) {
    initEventData(config)
  }

  // 处理黑名单参数,初始化黑名单数据
  if (['', 1, 3, 4].includes(type)) {
    console.log('设置黑名单数据：')
    initBlackListData({ type, config, event_type: eventType.value })
  }

  // 给事件判断节点赋上一级等待节点的时间数据
  if (type === 5) {
    initMonitorTimeSetData(config, pevNode)
  }

  // 初始化时加入分群的名称和计划名称一致
  if (type === 8) {
    const value = workflowDataSubmit.value.find((item) => item.type === 'start')
    const name = value?.config?.name || ''
    config.marketingSceneResource.joinSegment.name = name
  }

  // 节点名称递增处理
  let title = nodeList.value.find((item) => item.type === type)?.name
  const typeCount = getNodeCountByType(type)
  if (typeCount > 0) {
    title = `${title}${typeCount}`
  }

  let defaultData = {}
  switch (type) {
    // 并行节点的子节点
    case '':
      defaultData = {
        id,
        parentId,
        type: 3,
        title,
        nodeType: 'normal',
        parentNodeType: 'condition',
        children: [],
        config,
        isNewNode: true,
      }
      break
    // 并行结点
    case 3:
      defaultData = {
        id: pevNode.id,
        parentId: [pevNode.id],
        type: '',
        nodeType: 'condition',
        isNewNode: true,
        children: [
          {
            id,
            parentId,
            type,
            index: 1,
            title,
            nodeType: 'normal',
            parentNodeType: 'condition',
            children: [],
            config,
            isNewNode: true,
          },
        ],
      }
      break

    // 判断结点
    case 2:
    case 4:
    case 5:
      let title_11 = nodeList.value.find((item) => item.type === 11)?.name
      const typeCount_11 = getNodeCountByType(11)

      defaultData = {
        id,
        parentId,
        type,
        title,
        nodeType: 'decision',
        config,
        isNewNode: true,
        children: [
          {
            id: `${id}_true`,
            cid: id,
            type,
            nodeType: 'normal',
            parentNodeType: 'decision',
            children: [
              {
                id: id2,
                parentId: [id],
                type: 11,
                title: `${title_11}${typeCount_11 > 0 ? typeCount_11 : ''}`,
                index: 1,
                nodeType: 'normal',
                children: [],
                config: {},
                isNewNode: true,
              },
            ],
          },
          {
            id: `${id}_false`,
            cid: id,
            type,
            nodeType: 'normal',
            parentNodeType: 'decision',
            children: [
              {
                id: id3,
                parentId: [id],
                type: 11,
                title: `${title_11}${typeCount_11 + 1}`,
                index: 1,
                nodeType: 'normal',
                children: [],
                config: {},
                isNewNode: true,
              },
            ],
          },
        ],
      }

      break

    // AB测试
    case 10:
      const d_7 = init_type_data.find((item) => item.type === 7)?.data || {}
      const typeCount_7 = getNodeCountByType(7)
      let title_7_0 = nodeList.value.find((item) => item.type === 7)?.name
      let title_7_1 = title_7_0
      if (typeCount_7 > 0) {
        title_7_0 = `${title_7_0}${typeCount_7}`
      }
      title_7_1 = `${title_7_1}${typeCount_7 + 1}`
      defaultData = {
        id,
        parentId,
        type,
        title,
        nodeType: 'ab',
        config,
        isNewNode: true,
        children: [
          {
            id: id2,
            parentId: [id],
            type: 7,
            title: title_7_0,
            index: 1,
            nodeType: 'normal',
            parentNodeType: 'ab',
            children: [],
            config: _.cloneDeep(d_7),
            isNewNode: true,
          },
          {
            id: id3,
            parentId: [id],
            type: 7,
            title: title_7_1,
            index: 2,
            nodeType: 'normal',
            parentNodeType: 'ab',
            children: [],
            config: _.cloneDeep(d_7),
            isNewNode: true,
          },
        ],
      }

      break

    // 默认结点
    default:
      defaultData = {
        id,
        parentId,
        type,
        title,
        nodeType: 'normal',
        children: [],
        config,
        isNewNode: true,
      }
      break
  }

  return defaultData
}

const insertNode = async (node, prevNodeIds, parentNode, buttonType) => {
  let data = JSON.parse(JSON.stringify(workflowData.value))
  let { id, nodeType, parentNodeType } = parentNode

  // 获取节点guid
  const hasUuids = workflowDataSubmit.value.map((item) => item.id)
  const guid1 = await $commonJS.getUuid(hasUuids)
  const guid2 = await $commonJS.getUuid([...hasUuids, guid1])
  const guid3 = await $commonJS.getUuid([...hasUuids, guid1, guid2])

  let insertNodeData: any = getInsertData(node.type, prevNodeIds, parentNode, guid1, guid2, guid3)

  // 插入新节点
  const { parentList, nodeIndex, nodeChildren } = _common.getNodeByIdAndNodeType(data, id, nodeType)

  if (buttonType === 'condition') {
    nodeChildren.push(insertNodeData)
  } else if (['condition'].includes(parentNodeType)) {
    nodeChildren.unshift(insertNodeData)
  } else if (['decision'].includes(parentNodeType)) {
    if (nodeChildren.length === 1 && nodeChildren[0].type === 11) {
      nodeChildren.splice(0, 1, insertNodeData)
    } else {
      nodeChildren.unshift(insertNodeData)
    }
  } else if (['ab'].includes(parentNodeType)) {
    nodeChildren.splice(0, 1, insertNodeData)
  } else {
    if (parentList.length === 1 && parentList[0].type === 11) {
      parentList.splice(0, 1, insertNodeData)
    } else {
      parentList.splice(nodeIndex + 1, 0, insertNodeData)
    }
  }

  // 更新节点的的父子节点关系
  _common.updateNextChildrenParentId(data)

  // 触发修改
  emitter.emit('change', {
    event: 'update',
    data,
  })
}

const handleCopyNode = async (data) => {
  // 插入新节点
  const { parentList, nodeIndex } = _common.getNodeByIdAndNodeType(workflowData.value, data.id, data.nodeType)
  const hasUuids = workflowDataSubmit.value.map((item) => item.id)
  const guid = await $commonJS.getUuid(hasUuids)
  const copyData = JSON.parse(JSON.stringify(data))

  if (data.type === 3) {
    if (parentList.length === 5) {
      ElMessage.error('并行节点最多添加5条')
      return
    }
    // 并行复制
    parentList.splice(nodeIndex + 1, 0, { ...copyData, _id: null, title: `并行节点-副本${getNodeCountByType(3)}`, id: guid, children: [], isNewNode: true })
  }

  // 更新节点的的父子节点关系
  _common.updateNextChildrenParentId(workflowData.value)
}

const handleUpdateOnceMaxPut = (id = '') => {
  const couponNodes = workflowDataSubmit.value.filter((item: any) => item.type === 7 && item.config.marketingSceneResource?.couponResource?.couponList?.length)
  if (!couponNodes?.length) return
  for (let i = 0; i < couponNodes.length; i++) {
    const results = _common.getOnceMaxPutRuleNode(workflowDataSubmit.value, couponNodes[i].parentId)
    const nodeNeedUpdate = id === '' ? true : results.some((item: any) => item.id === id)
    const hasOnceMaxPutLimit = results.some((item: any) => item.isMatch)
    if (nodeNeedUpdate) {
      console.log(`发资源节点：${couponNodes[i].id}, 是否存在开启多倍限制的父节点：${hasOnceMaxPutLimit}`)
      const nodeItem = _common.findNode(workflowData.value, couponNodes[i].id)
      if (hasOnceMaxPutLimit) {
        nodeItem.config.marketingSceneResource.couponResource.couponList.forEach((item: any) => {
          if (item.onceMaxPut === 0) {
            console.log(`券${item.id}开启限制`)
            item.onceMaxPut = 200
          }
        })
      } else {
        nodeItem.config.marketingSceneResource.couponResource.couponList.forEach((item: any) => {
          if (item.onceMaxPut !== 0) {
            console.log(`券${item.id}关闭限制`)
            item.onceMaxPut = 0
          }
        })
      }
    }
  }
}

const handleUpdateMonitorTimeSet = (data) => {
  const { guid, configData } = data
  const targetItem = workflowDataSubmit.value.find((item) => item.parentId.includes(guid))
  // 只联动事件判断节点
  if (targetItem?.type === 5) {
    const nodeItem = _common.findNode(workflowData.value, targetItem.id)
    const { type, cycle, cycleValue, time, nextTime } = configData
    const config = nodeItem.config

    config.eventRule.monitorTimeSet.type = type
    if (type === 1) {
      config.eventRule.monitorTimeSet.cycle = cycle
      config.eventRule.monitorTimeSet.cycleValue = cycleValue
      config.eventRule.monitorTimeSet.time = ''
      config.eventRule.monitorTimeSet.nextTime = ''
    } else if (type === 2) {
      config.eventRule.monitorTimeSet.cycle = ''
      config.eventRule.monitorTimeSet.cycleValue = ''
      config.eventRule.monitorTimeSet.time = time
      config.eventRule.monitorTimeSet.nextTime = ''
    } else if (type === 3) {
      config.eventRule.monitorTimeSet.cycle = ''
      config.eventRule.monitorTimeSet.cycleValue = ''
      config.eventRule.monitorTimeSet.time = ''
      config.eventRule.monitorTimeSet.nextTime = nextTime
    }
  }
}

const handleShowDraw = (data) => {
  const { type } = data
  if ([1, 3, 4, 8].includes(type) && !['4', '5', '6'].includes(atype.value)) {
    // 打开窗口，重新请求黑名单数据
    marketStore.fetchBlackList()
  }
}

const handleChangeRefund = (data) => {
  const { name, value } = data
  const targetItem = workflowDataSubmit.value.find((item) => item.type === 'start')
  const nodeItem = _common.findNode(workflowData.value, targetItem.id)
  if (nodeItem.config.eventPlan) {
    nodeItem.config.eventPlan[name] = value
  }
}

onMounted(async () => {
  // 数据联动
  emitter.on('change', (e) => {
    const { event, data } = e
    if (event === 'changeType') {
      // 改变营销类型
      handleChangeType(data)
    } else if (event === 'changeSendEvents') {
      // 改变事件类型
      handleChangeSendEvents(data)
      // 改变事件类型, 更新OnceMaxPut（全局控制）
      handleUpdateOnceMaxPut()
    } else if (event === 'changeNextPlanID') {
      // 更新nextPlanID
      nextPlanID.value = data
    } else if (event === 'update') {
      // 数据变动赋值
      workflowData.value = data
      // 新增、删除，更新OnceMaxPut（全局控制）
      handleUpdateOnceMaxPut()
    } else if (event === 'updateOnceMaxPut') {
      // 编辑规则，更新OnceMaxPut（局部控制）
      handleUpdateOnceMaxPut(data.guid)
    } else if (event === 'updateMonitorTimeSet') {
      // 编辑等待节点，更新下一级事件判断节点monitorTimeSet字段
      handleUpdateMonitorTimeSet(data)
    } else if (event === 'add') {
      // 新增节点
      handAddNode(data)
    } else if (event === 'delete') {
      // 删除节点
      handleDeleteNode(data)
    } else if (event === 'copy') {
      // 复制节点
      handleCopyNode(data)
      // 复制节点，更新OnceMaxPut（全局控制）
      handleUpdateOnceMaxPut()
    } else if (event === 'showDraw') {
      handleShowDraw(data)
    } else if (event === 'changeRefund') {
      // 切换 团购退货退积分状态 | 退货退积分退还权益 状态
      handleChangeRefund(data)
    }
  })
  nextTick(() => {
    // 初始化画布
    dragObj.value = new Drag(document.getElementById('dragger'))
  })
})

onUnmounted(() => {
  emitter.off('change')
})

defineExpose({
  handleConfirm,
})
</script>

<style scoped lang="scss">
.hd-fixed {
  position: fixed;
  top: 0;
  left: 0;
  padding: 0 20px;
  background: #fff;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 64px;
  width: 100%;
  .title {
    font-size: 16px;
    color: #333;
    font-weight: 500;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;

    span {
      font-size: 14px;
      color: #999;
    }
  }
  .right-btns {
    white-space: nowrap;
    .el-button.is-plain {
      background-color: var(--el-button-hover-bg-color);
      border-color: var(--el-button-hover-border-color);
      color: var(--el-button-hover-text-color);
      outline: none;
    }
  }
}

.main {
  position: relative;
  overflow: auto;
  -webkit-touch-callout: none;
  user-select: none;
  .bg {
    position: fixed;
    left: 0;
    top: 64px;
    right: 0;
    bottom: 0;
    z-index: 11;
    background: #f0f0f2;
  }
  &.main--full {
    height: 100vh;
    .bg {
      top: 0;
    }
  }
}

.scrollbar {
  position: relative;
  height: 100%;
  overflow: hidden !important;
  overflow-anchor: none;
  touch-action: auto;
}

#dragger {
  cursor: grab;
  height: 100%;
  position: relative;
  overflow: scroll;
}

#scaler {
  transform: scale(1);
  transform-origin: center top;
  flex-shrink: 0;
  flex-grow: 0;
  height: fit-content;
  width: fit-content;
  user-select: none;
  display: block;
  margin: 0;
  padding: 0;
}

#root {
  margin: 0 auto;
  padding: 0;
  position: relative;
  display: inline-flex;
  flex-direction: column;
  align-items: center;
  min-height: 100%;
}

#nodes {
  display: flex;
  flex-direction: column;
  align-items: center;
  position: relative;
}

.settings {
  min-width: 300px;
  padding-top: 40px;
  background: #fff;
  overflow-y: auto;
  border-left: 1px solid #e3e3e3;
}

$outline-color: #f56c6c;
.nodes-outline {
  position: relative;
  width: 100%;
  .nodes-outline--h {
    position: absolute;
    width: 100%;
    left: 0;
    top: -20px;
    border: 1px dashed $outline-color;
    bottom: 75px;
  }
  & + .nodes-outline {
    .nodes-outline--h {
      border-top: 0;
      top: 0;
    }
  }
}

:deep(.dragging) {
  cursor: grab !important;
}
</style>
