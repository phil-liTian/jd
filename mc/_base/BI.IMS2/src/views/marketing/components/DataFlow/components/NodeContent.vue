<template>
  <div :class="'normal-node node-type--' + props.data.type + ' ' + getStyleName(props.data)">
    <div class="title" :class="{ default: props.data.default }">
      <div :class="'iconfont ' + getIconName(props.data.type)"></div>
      <div v-if="showInput" class="inputbox">
        <el-input
          ref="elInputRef"
          v-model.trim="props.data.title"
          size="small"
          style="width: 100%"
          placeholder=""
          maxlength="30"
          clearable
          @focus="handleFoucs"
          @blur="handleBlur"
          @input="handleInput"
        />
      </div>
      <div v-else class="input-display" @click="editNodeTitle" v-drag-prevent-click="{ update: handleDragState }">
        <span class="name">{{ props.data.title || '计划名称' }}</span>
        <Icon v-if="props.data.type !== 0 && !readonly && !(props.data.type === 'start' && planID > 0)" id="icon-edit" size="14"></Icon>
      </div>
      <el-popover
        v-if="props.data.type !== 0 && tempID && (scene === 2 ? true : !!props.data.remark)"
        placement="bottom-start"
        :width="350"
        :show-after="0"
        :hide-after="0"
        :offset="5"
        :disabled="props.data.remark === ''"
      >
        <template #reference>
          <div class="dis_flex" style="font-size: 12px; margin-right: 5px" @click="handleEditRemark">
            <Icon id="icon-info" style="color: #fff; margin-right: 2px" size="15"></Icon>配置说明
          </div>
        </template>
        <template #default>
          <div style="font-size: 12px; word-break: break-all; white-space: pre-wrap">{{ props.data.remark }}</div>
        </template>
      </el-popover>
    </div>
    <div class="body" v-drag-prevent-click="{ update: handleDragState }" @click="editNode">
      <!-- 展示数据 -->
      <div class="content">
        <div v-if="showMode === 'full'" style="max-width: 300px; background: #fff; overflow-y: auto">
          <pre>{{ JSON.stringify(props.data.config, null, 2) }}</pre>
        </div>
        <div v-if="showMode === 'short'">
          <ul>
            <li>节点类型：{{ props.data.type }}</li>
            <li>节点ID: {{ props.data.id }} <el-button type="primary" size="small" link @click.stop="handleCopyText(props.data.id)">复制</el-button></li>
            <li>父节点ID: {{ props.data.parentId }}</li>
          </ul>
        </div>
        <template v-if="dynamicComponent">
          <component :is="dynamicComponent" :data="props.data" v-model="props.data.config"></component>
        </template>
      </div>
      <div v-if="!readonly" class="arrow"><Icon id="icon-arrow-right" size="14"></Icon></div>
    </div>
    <!-- 复制、删除按钮 -->
    <div class="normal-node-edit-btns" v-if="showEditBtn && !showInput && !readonly && (props.data.type === 3 || (props.sendCount === 0 && showDeleteButton))">
      <!-- 并行节点和判断节点支持复制 -->
      <div v-if="props.data.type === 3" class="normal-node-edit-btn" v-drag-prevent-click="{ update: handleDragState }" @click="handleCopy">
        <el-tooltip class="box-item" :enterable="false" content="并行复制" placement="bottom-start">
          <Icon id="icon-copy"></Icon>
        </el-tooltip>
      </div>
      <div
        v-if="props.sendCount === 0 && showDeleteButton"
        class="normal-node-edit-btn"
        v-drag-prevent-click="{ update: handleDragState }"
        @click="handleDelete"
      >
        <Icon id="icon-delete"></Icon>
      </div>
    </div>
  </div>

  <DrawerDialog :data="props.data" v-model="showDrawer"></DrawerDialog>
  <RemarkDialog :data="props.data" v-model="showDialog" @confirm="handleConfirmRemark"></RemarkDialog>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
import Icon from '@/components/Icon.vue'
import DrawerDialog from './DrawerDialog.vue'
import RemarkDialog from './RemarkDialog.vue'
import useClipboard from 'vue-clipboard3'

interface Props {
  data: any
  sendCount?: number
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
  sendCount: 0,
})

const { toClipboard } = useClipboard()
const dynamicComponent = shallowRef(null)
const route = useRoute()
const atype = ref(route.query.atype)
const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)
const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)
const injectShowDeleteButton = inject('showDeleteButton')
const showDeleteButton = computed(() => injectShowDeleteButton.value)
const injectDragObj = inject('dragObj')
const dragObj = computed(() => injectDragObj.value)
const showMode = ref(route.query.showMode || '')
const updateGuids = ref(route.query.updateGuids ? JSON.parse(route.query.updateGuids) : [])
const updateRemark = ref(route.query.updateRemark ? JSON.parse(route.query.updateRemark) : [])
const tempID = ref(route.query.tempID || '')
const planID = ref(+route.query.planID || 0)
const scene = ref(Number(route.query.scene) || 0)

const showInput = ref(false)
const showDrawer = ref(false)
const showDialog = ref(false)
const elInputRef = ref(null)
const isDragging = ref(false)
const injectNodeList = inject('nodeList')
const nodeList = computed(() => injectNodeList.value)

const showEditBtn = computed(() => {
  const startNodeId = workflowDataSubmit.value?.find((item) => item.type === 'start')?.id
  return props.data.parentNodeType !== 'ab' && ![0, 11, 'start'].includes(props.data.type) && !(props.data.parentId[0] === startNodeId && props.data.type === 1)
})

const getStyleName = (e) => {
  let isMatch = false
  if (e.type === 'start') {
    if (updateRemark.value?.includes(1)) {
      isMatch = true
    }
  } else if (e.type === 0) {
    if (updateRemark.value?.includes(2) || updateRemark.value?.includes(3)) {
      isMatch = true
    }
  } else {
    isMatch = true
  }
  return isMatch && updateGuids.value.includes(e.id) ? 'normal-node--update' : ''
}

const editNodeTitle = () => {
  if (readonly.value || isDragging.value || [0, 11].includes(props.data.type)) return
  if (['start'].includes(props.data.type) && planID.value > 0) {
    ElMessage.warning('营销计划创建后，计划名称不允许修改')
    return
  }
  showInput.value = true
  nextTick(() => {
    elInputRef.value?.focus()
  })
}

const handleBlur = () => {
  showInput.value = false
  dragObj.value.toggleEvent(true)
  if (workflowDataSubmit.value.filter((item) => item.title !== '' && item.title !== undefined && item.title === props.data.title)?.length > 1) {
    ElMessage.error('当前节点名称已存在！')
  }
}

const handleInput = (value) => {
  // 根节点节点名称和计划名称联动
  if (props.data.type === 'start') {
    props.data.config.name = value
  }
}

const handleFoucs = () => {
  dragObj.value.toggleEvent(false)
}

const editNode = () => {
  if (isDragging.value || (readonly.value && scene.value === 2)) return
  showDrawer.value = true
  emitter.emit('change', { event: 'showDraw', data: { ...props.data } })
}

const getIconName = (type) => {
  return nodeList.value.find((item) => item.type === type)?.iconName
}

const handleCopy = () => {
  if (isDragging.value) return
  emitter.emit('change', { event: 'copy', data: props.data })
}

const handleCopyText = async (url) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制节点ID成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

const handleDelete = () => {
  if (isDragging.value) return
  emitter.emit('change', { event: 'delete', data: props.data })
}

// 动态导入组件
const asyncLoadComponent = async (componentName = '') => {
  const { default: component } = await import(`../data/display/type_${componentName}.vue`)
  dynamicComponent.value = component
}

const handleDragState = (value) => {
  isDragging.value = value
}

const handleEditRemark = () => {
  if (scene.value === 2) {
    showDialog.value = true
  }
}

const handleConfirmRemark = () => {
  emitter.emit('update-remark')
}

onMounted(() => {
  if (props.data.type === 'start') {
    if (['11'].includes(atype.value)) {
      asyncLoadComponent('start_1')
      return
    }
  }
  if (props.data.type != 11) {
    asyncLoadComponent(props.data.type)
  }
})
</script>

<style lang="scss" scoped>
.normal-node {
  position: relative;
  width: 300px;
  border-radius: 8px;
  padding: 4px;
  margin: 0 30px;
  cursor: default;
  &--update {
    &::after {
      content: '';
      position: absolute;
      z-index: -1;
      left: 0;
      top: 0;
      right: 0;
      bottom: 0;
      box-shadow: 0px 0px 10px 3px rgba(#f00, 0.3);
      border-radius: 8px;
    }
    &::before {
      content: '已修改';
      position: absolute;
      bottom: 100%;
      left: 100%;
      padding: 2px 5px;
      border-radius: 5px;
      font-size: 12px;
      font-weight: bold;
      background: #f00;
      white-space: nowrap;
      color: #fff;
    }
  }
  &:hover {
    .normal-node-edit-btns {
      display: flex;
    }
  }
  .normal-node-edit-btns {
    display: none;
    position: absolute;
    top: -10px;
    right: -3.5%;
    background: #ffffff;
    border: 1px solid rgba(217, 224, 237, 1);
    border-radius: 20px;
    align-items: center;
    height: 22px;
    padding: 0 2px;
    z-index: 10;
    &:hover,
    &:active {
      box-shadow: 0px 0px 10px 0 rgba(#7389a7, 0.5);
    }
    .normal-node-edit-btn {
      color: #7389a7;
      font-size: 12px;
      cursor: pointer;
      line-height: 1;
      & + .normal-node-edit-btn {
        margin-left: 8px;
      }
    }
  }
  &.node-type--start {
    background: #7389a7;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#7389a7, 0.5);
    }
  }
  // 行为事件
  &.node-type--0 {
    background: #b9b937;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#b9b937, 0.5);
    }
  }
  // 用户人群
  &.node-type--1 {
    background: #da7e7e;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#da7e7e, 0.5);
    }
  }
  // 用户判断
  &.node-type--2 {
    background: #f0b17e;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#f0b17e, 0.5);
    }
  }
  // 并行节点
  &.node-type--3 {
    background: #83a160;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#83a160, 0.5);
    }
  }
  // 判断
  &.node-type--4 {
    background: #45a697;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#45a697, 0.5);
    }
  }
  // 事件判断
  &.node-type--5 {
    background: #c88d8d;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#c88d8d, 0.5);
    }
  }
  // 等待
  &.node-type--6 {
    background: #c27aca;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#c27aca, 0.5);
    }
  }
  // 发资源
  &.node-type--7 {
    background: #e99db8;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#e99db8, 0.5);
    }
  }
  // 加入分群 (打标签)
  &.node-type--8 {
    background: #8e95db;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#8e95db, 0.5);
    }
  }
  // 规则条件
  &.node-type--9 {
    background: #45a697;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#45a697, 0.5);
    }
  }
  // AB测试
  &.node-type--10 {
    background: #44d082;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#44d082, 0.5);
    }
  }
  // 空节点
  &.node-type--11 {
    background: #ddd;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#ddd, 0.5);
    }
  }
  // 营销关系
  &.node-type--12 {
    background: #92bfd2;
    &:hover {
      box-shadow: 0px 0px 8px 0 rgba(#92bfd2, 0.5);
    }
  }
  .title {
    position: relative;
    display: flex;
    align-items: center;
    font-size: 12px;
    line-height: 1.5;
    height: 24px;
    margin: 0px 0px 3px 0px;
    color: #fff;
    background: inherit;
    cursor: pointer;
    .inputbox {
      display: flex;
      align-content: space-between;
      align-items: center;
      position: absolute;
      z-index: 2;
      width: 100%;
      left: 0;
      user-select: initial;
      input {
        user-select: initial;
      }
    }
    .input-display {
      display: flex;
      align-items: center;
      flex: 1;
      min-width: 0;
      padding: 2px 4px;
      border-radius: 5px;
      .name {
        flex: 1;
        min-width: 0;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      z-index: 2;
    }
  }

  .body {
    display: flex;
    align-items: center;
    padding: 8px;
    background: #fff;
    border-radius: 4px;
    font-size: 14px;
    cursor: pointer;
  }
  .content {
    position: relative;
    flex: 1;
    min-width: 0;
  }
  .arrow {
    color: #9a9a9a;
  }
}

:deep(.node-content) {
  .tag {
    font-size: 14px;
    padding: 5px 15px;
    text-align: center;
    color: #000;
    border-radius: 24px;
    background: #ddd;
    margin-bottom: 10px;
    width: fit-content;
    min-width: 180px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    max-width: 100%;
  }
  .title {
    font-size: 12px;
    color: #333333;
    word-break: break-all;
    font-weight: 500;
    line-height: 17px;
    margin-bottom: 4px;
    &:not(:first-child) {
      margin-top: 10px;
    }
    font-weight: bold;
  }
  .desc {
    font-size: 12px;
    color: #666666;
    font-weight: 400;
    line-height: 17px;
    word-break: break-all;
    &.desc-flex {
      display: flex;
      align-items: flex-start;
      span {
        &:nth-child(2) {
          flex: 1;
          min-width: 0;
        }
      }
    }
    & + .desc {
      margin-top: 4px;
    }
  }
}
</style>
