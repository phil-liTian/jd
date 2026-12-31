<template>
  <el-drawer
    :title="propInfo ? '编辑活跃事件' : '新增活跃事件'"
    v-model="drawer"
    direction="rtl"
    :close-on-click-modal="false"
    size="70%">
    <div class="drawer-main">
      <div class="main-item" v-if="!isCommon">
        <label><i>*</i> 项目名称：</label>
        <div class="item-r">
          <el-autocomplete
            class="project-name"
            v-model="projectName"
            suffix-icon="CaretBottom"
            :fetch-suggestions="
              (que, cb) => {
                fetchdebounce(que, cb)
              }
            "
            placeholder="请输入关键字或项目ID"
            @select="autocompleteSelect"
            @blur="blurinput" />
        </div>
      </div>
      <div class="main-item">
        <label><i>*</i> 事件定义：</label>
        <div class="item-r">
          <div class="event-item" v-for="(row, rowidx) in eventTempList" :key="row.id">
            <div class="colitem">
              <div class="index">{{ rowidx + 1 }}.</div>
              <el-popover
                popper-class="eventpopover"
                placement="right"
                :width="680"
                trigger="click"
                @show="popshow(rowidx)"
                @hide="pophide(rowidx)">
                <div class="enentpop-main">
                  <PanelIndicator
                    v-if="row.popVisible"
                    :conditiondata="conditionData"
                    @add-eventName="(evt) => addEventName(evt, rowidx)"
                    :rowindex="rowidx"
                    :eventTempList="eventTempList" />
                </div>
                <template #reference>
                  <el-input
                    class="eventName"
                    placeholder="请选择"
                    suffix-icon="CaretBottom"
                    v-model="row.showname"
                    readonly />
                </template>
              </el-popover>
              <el-icon class="color_hign" @click="delEventColum(rowidx)"><Close /></el-icon>
            </div>
            <filter-com
              :ref="(el) => setFilterRef(el, rowidx)"
              class="filtercontent"
              :paramfilter="row"
              :enumsdata="activeEnums"
              :eventlist="eventTempList" />
          </div>

          <el-button class="addbtn" type="text" @click="addEventRow"> <i class="plusicon">+</i>添加事件 </el-button>
        </div>
      </div>
      <div class="main-item">
        <label>备注：</label>
        <div class="item-r">
          <el-input v-model="remarkValue" type="textarea" maxlength="100" placeholder="100字以内" />
        </div>
      </div>
    </div>
    <div class="footbtns">
      <el-button class="cancel" @click="cancel">取 消</el-button>
      <el-button type="primary" @click="submit">保 存</el-button>
    </div>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import PanelIndicator from './PanelIndicator.vue'
import filterCom from '@/components/filter/index.vue'
import { getActiveeventProjectIDs, getActiveeventEnum, postActiveevent } from '@/api/activeevent'
const store = useStore()

const props = defineProps<{
  addDrawer: boolean
  isCommon: string
  propInfo: object
}>()
const emit = defineEmits(['cancelDrawer', 'submitDrawer'])

let drawer = ref(props.addDrawer)
// 元数据
let activeMeta = store.state.activeeventMetadata
let projectList = store.state.projectList
let activeEnums = store.state.activeEnums
let allEvent = ref([])

let conditionData = ref([])
const init = () => {
  conditionData.value = activeMeta
  initTemp()
}
// 项目列表
let projectName = ref('')
let projectId = ref(-1)
let remarkValue = ref('')
const fetchdebounce = _.debounce(
  (que, cb) => {
    getList(que, cb)
  },
  500,
  {
    trailing: true,
  }
)
let activeProjects: any = ref([])
const getList = async (que, cb) => {
  if (!activeProjects.value.length) {
    const ids = await getActiveeventProjectIDs()
    activeProjects.value = projectList
      .filter((x) => !ids.includes(x.projectID))
      .map((x) => {
        return {
          id: x.projectID,
          value: `${x.name}（${x.projectID}）`,
        }
      })
  }
  const list = activeProjects.value.filter(
    (item) => !que || (que && (item.value.includes(que) || String(item.id).includes(que)))
  )
  cb(list)
}
const autocompleteSelect = (item: object) => {
  projectId.value = item.id
}

// 事件
let eventTempList: any = ref([])
let refList = ref([])
const initTemp = () => {
  activeMeta.forEach((x) => {
    allEvent.value = allEvent.value.concat(x.events)
  })
  if (props.propInfo) {
    projectName.value = `${props.propInfo.projectName}（${props.propInfo.projectID}）`
    remarkValue.value = props.propInfo.remark
    projectId.value = props.propInfo.projectID
    const definition = JSON.parse(props.propInfo.definition)
    definition.events.forEach((x) => {
      const findmea: any = allEvent.value.find((evt: any) => evt.id === x.id)
      if (findmea) {
        const item = {
          id: findmea && findmea.id,
          code: findmea && findmea.code,
          showname: findmea && findmea.name,
          filter: x.filter,
          popVisible: false,
        }
        eventTempList.value.push(item)
      }
    })
  } else {
    const findmea = allEvent.value[0]
    const item = {
      id: findmea.id,
      code: findmea.code,
      showname: findmea.name,
      popVisible: false,
    }
    eventTempList.value.push(item)
  }
}
init()
const addEventName = (item, idx) => {
  const newitem = {
    id: item.id,
    code: item.code,
    showname: item.name,
    popVisible: false,
  }
  eventTempList.value[idx] = newitem
}

const setFilterRef = (el, idx) => {
  if (el) {
    refList.value[idx] = el
  }
}
const changeitem = () => {}
const addEventRow = () => {
  const ids = eventTempList.value.map((x) => x.id)
  const findmea = allEvent.value.find((x) => !ids.includes(x.id))
  const item = {
    code: findmea.code,
    id: findmea.id,
    showname: findmea.name,
    popVisible: false,
  }
  eventTempList.value.push(item)
}
const delEventColum = (idx) => {
  eventTempList.value.splice(idx, 1)
}

const popshow = (idx: number) => {
  eventTempList.value[idx].popVisible = true
}
const pophide = (idx: number) => {
  eventTempList.value[idx].popVisible = false
}

const cancel = () => {
  emit('cancelDrawer')
}
const submit = () => {
  const events = eventTempList.value.map((x, idx) => {
    const filter = refList.value[idx].exportFilter()
    return {
      id: x.id,
      filter,
    }
  })
  const param = {
    projectID: projectId.value,
    remark: remarkValue.value,
    state: 0,
    definition: {
      events,
    },
  }
  postActiveevent(param).then(() => {
    emit('submitDrawer')
  })
}
</script>

<style lang="scss" scoped>
.drawer-main {
  .main-item {
    margin-bottom: 15px;
    display: flex;
    > label {
      flex-shrink: 0;
      width: 80px;
      line-height: 32px;
      text-align: right;
      margin-right: 10px;
      i {
        color: red;
      }
    }
    .item-r {
      flex: 1;
      :deep(.project-name) {
        width: 225px;
      }
      .event-item {
        margin-bottom: 10px;
        .colitem {
          display: flex;
          align-items: center;
          margin-bottom: 10px;
          .index {
            margin-right: 5px;
            width: 20px;
            text-align: center;
          }
          :deep(.eventName) {
            width: 200px;
            margin-right: 10px;
            .el-input__wrapper {
              padding: 2px 8px;
            }
            input {
              cursor: pointer;
            }
          }
        }
        .filtercontent {
          margin-left: 25px;
        }
      }
      .el-textarea {
        width: 80%;
      }
    }
  }
}
.enentpop-main {
  min-width: 500px;
  min-height: 400px;
}
</style>
<style lang="scss"></style>
