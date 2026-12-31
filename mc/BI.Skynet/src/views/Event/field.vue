<template>
  <div class="pageitem page-m" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>事件属性管理</h2>
      </div>
      <div class="page-main">
        <div class="page-top-r">
          <el-cascader
            style="width: 250px; margin-right: 16px"
            size="large"
            v-model="cascaderValues"
            filterable
            :options="condEventOptions"
            :props="{ expandTrigger: 'click' }"
            @change="onCondEventChange" />
          <el-select clearable size="large" v-model="isVisible" filterable style="width: 200px; margin-right: 16px" placeholder="是否可见">
            <el-option label="可见" value="1" key="1"> </el-option>
            <el-option label="不可见" value="2" key="2"> </el-option>
          </el-select>
          <el-select clearable size="large" v-model="isCommon" filterable style="width: 200px" placeholder="是否常用字段">
            <el-option label="是" value="1" key="1"> </el-option>
            <el-option label="否" value="2" key="2"> </el-option>
          </el-select>
        </div>
        <div class="page-content" v-if="condEvent.id > 0">
          <el-table :data="tableData" :max-height="maxHeight" :key="tableKey" :fit="true" size="small">
            <el-table-column prop="id" align="left" fixed class-name="bievent_title_color first_column" label="ID">
              <el-table-column prop="id" align="left" class-name=" first_column" width="100">
                <template #header>
                  <span class="cond_title"> {{ condEvent.id }}</span>
                </template>
                <template #default="scope">
                  <span class="edit_span" v-if="scope.row.condbizfield > 0"
                    ><i :class="scope.row.visible ? 'el-icon-view' : 'notvisible'">{{ scope.row.condbizfield }}</i></span
                  >
                  <el-popover v-else popper-class="pop" placement="right-start" trigger="click" width="400">
                    <ul class="addbox">
                      <li @click="openDrawer('CondEventField')">
                        <el-icon class="color_333"> <CirclePlus /> </el-icon><span>添加事件字段</span>
                      </li>
                      <li @click="batcAddBizField">
                        <el-icon class="color_333"> <CirclePlus /> </el-icon><span>批量添加事件字段</span>
                      </li>
                    </ul>
                    <template #reference>
                      <div style="cursor: pointer; color: #5f99ff; text-align: center !important">+</div>
                    </template>
                  </el-popover>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column class-name="bievent_title_color" align="left" label="字段名称">
              <el-table-column align="left" width="200" :show-overflow-tooltip="true">
                <template #header>
                  <span class="cond_title"> {{ condEvent.name }}</span>
                </template>
                <template #default="scope">
                  <div v-if="scope.row.condbizfield > 0">
                    <el-icon class="el-icon-nocolor">
                      <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
                      <i v-else class="iconfont icon-yincang"></i>
                    </el-icon>
                    <DataTypeIcon :type="scope.row.condEventField.dataType"></DataTypeIcon>
                    <span>{{ scope.row.condEventField.field }}</span>
                    <el-popover
                      v-if="
                        (!condEvent.projectIDs || condEvent.projectIDs.length == 0) &&
                        (!condEvent.groupIDs || condEvent.groupIDs.length == 0) &&
                        ['SPECIFIC_GROUP', 'SPECIFIC_PROJECT'].includes(scope.row.condEventField.usage)
                      "
                      placement="bottom-start"
                      :title="scope.row.condEventField.usage == 'SPECIFIC_GROUP' ? '适用BI集团' : '适用BI项目'"
                      :width="500"
                      trigger="hover">
                      <template #reference>
                        <el-icon size="11" style="margin: 0 5px; cursor: pointer; color: #5f99ff; position: relative; top: 2px">
                          <Document />
                        </el-icon>
                      </template>
                      <template #default>
                        <div style="margin-top: 15px" v-if="scope.row.condEventField.usage == 'SPECIFIC_GROUP'">
                          <div v-if="source == 'bi'">
                            <ul class="project_ul">
                              <li class="wordellipsis" :key="item" v-for="item in scope.row.condEventField.groupIDs">
                                <i>{{ groupJson[item] }}</i>
                              </li>
                            </ul>
                          </div>
                          <div v-else>
                            <ul class="project_ul">
                              <li class="wordellipsis" :key="item" v-for="item in scope.row.condEventField.groupIDs">
                                <i>{{ item }}</i>
                              </li>
                            </ul>
                          </div>
                        </div>
                        <div style="margin-top: 15px" v-if="scope.row.condEventField.usage == 'SPECIFIC_PROJECT'">
                          <div v-if="source == 'bi'">
                            <ul class="project_ul">
                              <li class="wordellipsis" :key="item" v-for="item in scope.row.condEventField.projectIDs">
                                <i>{{ projectJson[item] }}</i>
                              </li>
                            </ul>
                          </div>
                          <div v-else>
                            <ul class="project_ul">
                              <li class="wordellipsis" :key="item" v-for="item in scope.row.condEventField.projectIDs">
                                <i>{{ item }}</i>
                              </li>
                            </ul>
                          </div>
                        </div>
                      </template>
                    </el-popover>
                  </div>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column class-name="bievent_title_color" align="left" label="中文描述">
              <el-table-column align="left" width="150" :show-overflow-tooltip="true">
                <template #header
                  ><span class="cond_title"> {{ condEvent.nameZh }} </span></template
                >
                <template #default="scope">
                  <span v-if="scope.row.condbizfield > 0">{{ scope.row.condEventField.nameZh }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column class-name="bievent_title_color" align="left">
              <el-table-column align="left" width="80" :show-overflow-tooltip="true">
                <template #header><span class="cond_title"> 显示顺序</span></template>
                <template #default="scope">
                  <span v-if="scope.row.condbizfield > 0">{{ scope.row.position || 0 }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column class-name="bievent_title_color" align="left">
              <el-table-column align="left" width="100" :show-overflow-tooltip="true">
                <template #header><span class="cond_title"> 是否可见字段</span></template>
                <template #default="scope">
                  <span v-if="scope.row.condbizfield > 0">{{ scope.row.isVisible ? '是' : '否' }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column class-name="bievent_title_color" align="left">
              <el-table-column align="left" width="100" :show-overflow-tooltip="true">
                <template #header><span class="cond_title"> 是否常用字段</span></template>
                <template #default="scope">
                  <span v-if="scope.row.condbizfield > 0">{{ scope.row.isCommon ? '是' : '否' }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column
              class-name="storage_event_title_color"
              align="center"
              v-for="(num, index) in Array(baseEventMaxSize).fill(1)"
              :key="index"
              :label="`基础事件${index + 1}`">
              <el-table-column align="left" min-width="160">
                <template #header>
                  <div class="event_title" v-if="baseEventIdList[index]">
                    <div v-if="$commJS._point('event_manage')" class="eventbox">
                      {{ baseEventIdList[index] }}_DB
                      <span
                        ><i
                          @click="
                            openDrawer('BaseEvent', {
                              baseEvent: baseEventIdList[index],
                              index: index,
                            })
                          "
                          >编辑</i
                        >
                        <i
                          @click="
                            openDrawer('CondBaseCondition', {
                              baseEvent: baseEventIdList[index],
                            })
                          "
                          >过滤</i
                        >
                        <i @click="delBaseEvent(index)">删除</i></span
                      >
                    </div>
                    <div v-else>{{ baseEventIdList[index] }}_DB</div>
                  </div>
                  <BaseEventPop
                    v-if="baseEventIdList[index] == 0"
                    @refreshTitleWhenbaseeventChange="() => refreshTitleWhenbaseeventChange(index)"
                    @bindingBaseeventCallback="bindingBaseeventCallback"
                    :condEvent="condEvent.id"></BaseEventPop>
                </template>
                <template #default="scope">
                  <div v-if="scope.row.storageEventFields[index]?.dbEventField?.field" class="event_field">
                    <DataTypeIcon class="event_field_icon" :type="scope.row.storageEventFields[index].dbEventField.dataType"></DataTypeIcon>
                    <span class="event_field_name">{{ scope.row.storageEventFields[index].dbEventField.field }}</span>
                    <span class="event_field_enum" v-if="scope.row.storageEventFields[index].dbEventField.enumName"
                      >({{ scope.row.storageEventFields[index].dbEventField.enumName }})</span
                    >
                    <span class="delfield" v-if="$commJS._point('event_manage')"
                      ><i
                        v-if="scope.row.storageEventFields[index].dbEventField.isExpression"
                        @click="
                          openDrawer('BizdbExpressionField', {
                            expression: scope.row.storageEventFields[index].dbEventField,
                            baseEvent: baseEventIdList[index],
                            apiEvent: apiEventIdList[index],
                            condField: scope.row.condbizfield,
                            edit: true,
                          })
                        "
                        >编辑</i
                      >
                      <i
                        @click="delEnum(scope.row.storageEventFields[index].dbEventField.bizdbfield, scope.row.condbizfield)"
                        v-if="scope.row.storageEventFields[index].dbEventField.enumName"
                        >删除枚举</i
                      >
                      <EnumPop
                        v-else-if="[1].includes(scope.row.condEventField?.dataType)"
                        @onSelected="(dict) => onSetDict(dict, scope.row.storageEventFields[index].dbEventField.bizdbfield, scope.row.condbizfield)"></EnumPop>
                      <i @click="deleteBizdbfield(scope.row, index)">删除</i>
                    </span>
                  </div>
                  <div v-else-if="$commJS._point('event_manage') && canAddBaseEventField(scope.row, index)" class="event_field event_field_add">
                    <DetailEventPop
                      v-if="scope.row.condEventField?.dataType == 15"
                      :baseEvent="baseEventIdList[index]"
                      :condField="scope.row.condbizfield"
                      :condEvent="stateEventId"
                      @refreshRow="reload">
                    </DetailEventPop>
                    <BaseEventFieldPop
                      v-else
                      :baseEvent="baseEventIdList[index]"
                      :condField="scope.row.condbizfield"
                      :condEvent="stateEventId"
                      @batchRefreshRowWhendbfieldChange="reload"
                      @refreshRow="reload"></BaseEventFieldPop>
                  </div>
                </template>
              </el-table-column>

              <el-table-column v-if="source != 'ob'" align="left" min-width="120">
                <template #header>
                  <div class="event_title" v-if="apiEventIdList[index]">
                    <div v-if="$commJS._point('event_manage')" class="eventbox">
                      {{ apiEventIdList[index] }}_API
                      <span
                        ><i
                          @click="
                            openDrawer('APIEvent', {
                              baseEvent: baseEventIdList[index],
                              apiEvent: apiEventIdList[index],
                              index: index,
                            })
                          "
                          >编辑</i
                        ><i @click="delApiEvent(index)">删除</i></span
                      >
                    </div>
                    <div v-else>{{ apiEventIdList[index] }}_API</div>
                  </div>
                  <span
                    class="add_event"
                    v-if="$commJS._point('event_manage') && baseEventIdList[index] > 0 && apiEventIdList[index] == 0"
                    @click="
                      openDrawer('APIEvent', {
                        baseEvent: baseEventIdList[index],
                        index: index,
                      })
                    "
                    >+API</span
                  >
                </template>
                <template #default="scope">
                  <div v-if="scope.row.storageEventFields[index]?.apiEventField?.field" class="event_field">
                    <DataTypeIcon class="event_field_icon" :type="scope.row.storageEventFields[index].apiEventField.dataType"></DataTypeIcon>
                    <span :class="event_field_name">{{ scope.row.storageEventFields[index].apiEventField.field }}</span>
                    <span v-if="scope.row.storageEventFields[index].apiEventField.required" class="event_field_enum">(必填)</span>
                    <span v-if="$commJS._point('event_manage')" class="delfield">
                      <el-popover popper-class="pop" placement="bottom-start" trigger="click" width="400">
                        <template #reference>
                          <i>是否必填</i>
                        </template>
                        <div class="radio_group">
                          <el-radio
                            v-model="scope.row.storageEventFields[index].apiEventField.required"
                            :label="true"
                            size="large"
                            @click="setApiFieldRequired(scope.row.storageEventFields[index].apiEventField.apidbfield, true)"
                            >必填</el-radio
                          >
                          <el-radio
                            v-model="scope.row.storageEventFields[index].apiEventField.required"
                            :label="false"
                            size="large"
                            @click="setApiFieldRequired(scope.row.storageEventFields[index].apiEventField.apidbfield, false)"
                            >非必填</el-radio
                          >
                        </div>
                      </el-popover>
                      <i @click="delApiEventField(scope.row, index)">删除</i>
                    </span>
                  </div>
                  <div v-else-if="$commJS._point('event_manage') && canAddApiField(scope.row, index)" class="event_field event_field_add">
                    <ApiEventFieldPop
                      :apiEvent="apiEventIdList[index]"
                      :baseEvent="baseEventIdList[index]"
                      :condField="scope.row.condbizfield"
                      :baseField="scope.row.storageEventFields[index].dbEventField.fieldId"
                      @refreshRow="reload"
                      @batchRefreshRowWhenapifieldChange="batchRefreshRowWhenapifieldChange"></ApiEventFieldPop>
                  </div>
                </template>
              </el-table-column>
            </el-table-column>

            <el-table-column class-name="storage_event_title_color" align="center" :label="`基础事件${baseEventMaxSize + 1}`">
              <el-table-column align="center" min-width="120">
                <template #header>
                  <BaseEventPop
                    @refreshTitleWhenbaseeventChange="() => refreshTitleWhenbaseeventChange(baseEventMaxSize + 1)"
                    @bindingBaseeventCallback="bindingBaseeventCallback"
                    :condEvent="condEvent.id"></BaseEventPop>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column v-if="$commJS._point('event_manage')" fixed="right" label="操作" align="center" width="120" class-name="operate_title_color">
              <el-table-column align="center" width="120">
                <template #default="scope">
                  <div v-if="scope.row.condbizfield > 0">
                    <el-button type="text" @click="openDrawer('CondEventField', scope.row.condbizfield)">编辑</el-button>
                    <el-button type="text" v-if="scope.row.condEventField?.field != 'event_refid' || !condEvent.isDetail" @click="delCondbizfield(scope.row)"
                      >删除</el-button
                    >
                    <!-- <el-icon>
                      <EditPen @click="openDrawer('CondEventField', scope.row.condbizfield)" />
                    </el-icon>
                    <el-icon v-if="scope.row.condEventField?.field == 'event_refid' && condEvent.isDetail"></el-icon>
                    <el-icon v-else>
                      <Delete @click="delCondbizfield(scope.row)" />
                    </el-icon> -->
                  </div>
                </template>
              </el-table-column>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </div>
  <BaseEventDrawer
    v-if="drawer.name == 'BaseEvent'"
    :baseEvent="drawer.param.baseEvent"
    :condEvent="condEvent.id"
    :index="drawer.param.index"
    :onlyShow="false"
    @close="closeDrawer"
    @refreshTitleWhenbaseeventChange="refreshTitleWhenbaseeventChange"></BaseEventDrawer>
  <APIEventDrawer
    v-if="drawer.name == 'APIEvent'"
    :baseEvent="drawer.param.baseEvent"
    :apiEvent="drawer.param.apiEvent"
    :index="drawer.param.index"
    @close="closeDrawer"
    @add="() => initData()"
    @refreshTitleWhenapieventChange="refreshTitleWhenapieventChange"></APIEventDrawer>
  <CondEventFieldDrawer
    v-if="drawer.name == 'CondEventField'"
    :condEvent="condEvent"
    :fieldId="drawer.param"
    @close="closeDrawer"
    @refresh="reload"></CondEventFieldDrawer>

  <BizdbExpressionFieldDrawer
    v-if="drawer.name == 'BizdbExpressionField'"
    :expression="drawer.param.expression"
    :baseEvent="drawer.param.baseEvent"
    :condField="drawer.param.condField"
    :condEvent="condEvent.id"
    :edit="true"
    @close="closeDrawer"
    @refreshRow="reload">
  </BizdbExpressionFieldDrawer>
  <CondBaseConditionDrawer v-if="drawer.name == 'CondBaseCondition'" :baseEvent="drawer.param.baseEvent" :condEvent="condEvent.id" @close="closeDrawer">
  </CondBaseConditionDrawer>
</template>

<script lang="ts">
import {
  getCondEventAssociatedEvents,
  getEventFieldRelations,
  getEventFieldRelation,
  deleleteCondbizfield,
  delBizdbfield,
  getCondEventItems,
  deleteApievent,
  deleteApidbfield,
  deleteCondbaseevent,
  setEnumSelect,
  apieventfieldRequiredSetting,
  getEventCategories,
  getCondEventDetails,
  getProjects,
  getProjectgroups,
} from '@/api/eventfield'
import { CondEventSimple, EventFieldRelation, StorageEventField } from './class'
import { defineComponent, ref, reactive, onMounted, onUnmounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import DataTypeIcon from './dataTypeIcon.vue'
import EnumPop from './Popovers/enumPop.vue'
import BaseEventPop from './Popovers/baseEventPop.vue'
import ApiEventFieldPop from './Popovers/apiEventFieldPop.vue'
import BaseEventFieldPop from './Popovers/baseEventFieldPop.vue'
import APIEventDrawer from './Drawers/apiEvent.vue'
import BaseEventDrawer from './Drawers/baseEvent.vue'
import CondEventFieldDrawer from './Drawers/condEventField.vue'
import CondBaseConditionDrawer from './Drawers/condBaseCondition.vue'
import BizdbExpressionFieldDrawer from './Drawers/BizdbExpressionField.vue'
import DetailEventPop from './Popovers/detailEventPop.vue'
import commJS from '@/scripts/common'

export default defineComponent({
  name: 'EventFiled',
  components: {
    DataTypeIcon,
    EnumPop,
    BaseEventPop,
    DetailEventPop,
    ApiEventFieldPop,
    BaseEventFieldPop,
    APIEventDrawer,
    BaseEventDrawer,
    CondEventFieldDrawer,
    CondBaseConditionDrawer,
    BizdbExpressionFieldDrawer,
  },
  setup(props) {
    let route = useRoute()
    let router = useRouter()
    let source = route.params.source || 'bi'
    let condEvent = reactive<CondEventSimple>({
      name: '',
      nameZh: '',
      storageEvents: [],
      isVisible: false,
      isRealtime: false,
      isDetail: false,
    })

    let drawer = reactive({ name: '', param: null })
    let originData = reactive<EventFieldRelation[]>([])
    let cascaderValues = ref([]) as any
    let stateEventId = ref(Number(route.params.eventID))
    let keyword = ref('')
    let isVisible = ref('')
    let isCommon = ref('')
    let loading = ref(false)
    let timer = ref(null) as any
    let tableKey = ref(1)
    let baseEventMaxSize = ref(5)
    //设置表格高度
    let maxHeight = ref(0)
    let loadingText = ref('')
    let baseEventIdList = reactive([]) as Number[]
    let apiEventIdList = reactive([]) as Number[]
    let condEventOptions = reactive([]) as any
    let projectJson = ref({} as any)
    let groupJson = ref({} as any)
    let getProjectList = async () => {
      if (source == 'bi') {
        let res = (await getProjects()) as []
        res.forEach((x: any) => {
          projectJson.value[x.projectID] = `${x.name}(${x.projectID})`
        })
      }
    }

    let getGroupList = async () => {
      if (source == 'bi') {
        let res = (await getProjectgroups()) as []
        res.forEach((x: any) => {
          groupJson.value[x.id] = `${x.name}(${x.id})`
        })
      }
    }

    let getCondEventSelectItems = async () => {
      let categoryList = (await getEventCategories()) as []
      let eventList = (await getCondEventItems()) as []
      let event: any = eventList.find((x: any) => x.id == stateEventId.value)
      if (event) {
        cascaderValues.value.push(event.category)
        cascaderValues.value.push(event.id)
      }
      categoryList.forEach((c: any) => {
        let item = {
          value: c.id,
          label: c.name,
          children: [] as any,
        }
        eventList
          .filter((x: any) => x.category == c.id)
          .forEach((x: any) => {
            item.children.push({ value: x.id, label: `${x.id}.${x.desc}` })
          })
        if (item.children.length > 0) {
          condEventOptions.push(item)
        }
      })
    }

    let tableData = computed(() => {
      if (isVisible.value || isCommon.value) {
        return originData.filter(
          (x) => (isVisible.value === '' || x.isVisible === (isVisible.value == '1')) && (isCommon.value === '' || x.isCommon === (isCommon.value == '1'))
        )
      }
      return originData
    })

    let getCondEvent = async () => {
      let res = (await getCondEventAssociatedEvents(stateEventId.value)) as CondEventSimple
      baseEventMaxSize.value = res.storageEvents.length
      Object.assign(condEvent, res)
      baseEventIdList.splice(0)
      apiEventIdList.splice(0)
      let defaultEventIds = Array(baseEventMaxSize.value).fill(0)
      baseEventIdList.push(...defaultEventIds)
      apiEventIdList.push(...defaultEventIds)
      condEvent.storageEvents.forEach((x, index) => {
        let ids = condEvent.storageEvents[index].split(',')
        baseEventIdList[index] = Number(ids[0])
        apiEventIdList[index] = Number(ids[1])
      })
    }

    let getFieldRelations = async () => {
      let res = (await getEventFieldRelations(Number(stateEventId.value))) as EventFieldRelation[]
      res = res.filter((x) => x.isVisible).concat(res.filter((x) => !x.isVisible))
      res.forEach((eventFieldRelation: EventFieldRelation) => rectifyStorageEventFields(eventFieldRelation))
      res.forEach((x) => {
        if (x.condEventField != null) {
          x.condEventField.projectIDs = x.condEventField.projectIDs || []
          x.condEventField.groupIDs = x.condEventField.groupIDs || []
          x.condEventField.usage = 'ALL_PROJECTS'

          if (x.condEventField.projectIDs.length > 0) {
            x.condEventField.usage = 'SPECIFIC_PROJECT'
          }
          if (x.condEventField.groupIDs.length > 0) {
            x.condEventField.usage = 'SPECIFIC_GROUP'
          }
        }
      })
      originData.splice(0)
      originData.push(...res)
      if (commJS._point('event_manage')) {
        //插入一条空数据 用于显示 +
        originData.push({
          condbizfield: 0,
          storageEventFields: [],
          isVisible: false,
          isCommon: false,
          position: 0,
        })
      }
    }

    let rectifyStorageEventFields = (eventFieldRelation: EventFieldRelation) => {
      let storageEventFields = eventFieldRelation.storageEventFields || []
      if (storageEventFields.length > 0) {
        let temp = [] as StorageEventField[]
        baseEventIdList.forEach((x, index) => {
          if (x > 0) {
            temp[index] = storageEventFields.find((y) => y.dbEventField?.baseEvent == x) as StorageEventField
          }
          temp[index] = temp[index] || null
        })
        eventFieldRelation.storageEventFields.splice(0)
        eventFieldRelation.storageEventFields.push(...temp)
      } else {
        storageEventFields = Array(baseEventMaxSize.value).fill({})
        eventFieldRelation.storageEventFields.push(...storageEventFields)
      }
    }

    let delBaseEvent = (index: number) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          await deleteCondbaseevent(baseEventIdList[index], stateEventId.value)
          ElMessage.success('删除成功')
          await initData()
        })
        .catch(() => {})
    }

    let deleteBizdbfield = (row: EventFieldRelation, index: number) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          loading.value = true
          let bizdbfield = row.storageEventFields[index]?.dbEventField?.bizdbfield
          await delBizdbfield({ id: bizdbfield, dataType: row.condEventField?.dataType })
          if (row.condEventField?.dataType == 15) {
            refreshRow(row.condEventField?.condbizfield || 0)
          } else {
            row.storageEventFields[index] = {}
          }
          loading.value = false
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    let delApiEvent = (index: number) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          loading.value = true
          await deleteApievent(apiEventIdList[index])
          loading.value = false
          ElMessage.success('删除成功')
          apiEventIdList[index] = 0
          originData.forEach((x) => {
            if (x.storageEventFields[index]?.apiEventField) {
              x.storageEventFields[index].apiEventField = undefined
            }
          })
        })
        .catch(() => {})
    }

    let delApiEventField = (row: EventFieldRelation, index: number) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          let apidbfield = row.storageEventFields[index]?.apiEventField?.apidbfield
          await deleteApidbfield(apidbfield)
          ElMessage.success('删除成功')
          row.storageEventFields[index].apiEventField = undefined
        })
        .catch(() => {})
    }

    let delCondbizfield = (row: any) => {
      let msg =
        row.storageEventFields && row.storageEventFields.some((x: any) => x.apiEventField) ? '当前业务字段已配置API事件字段，确认要删除吗？' : '确认要删除吗？'
      ElMessageBox.confirm(msg, { roundButton: true })
        .then(async () => {
          let index = originData.findIndex((x) => x.condbizfield == row.condbizfield)
          await deleleteCondbizfield(row.condbizfield)
          originData.splice(index, 1)
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    let refreshRow = async (condbizfield: number) => {
      let row = (await getEventFieldRelation(condbizfield)) as EventFieldRelation
      rectifyStorageEventFields(row)
      let index = originData.findIndex((x) => x.condbizfield == condbizfield)
      if (index >= 0) {
        Object.assign(originData[index], row)
      } else {
        originData.splice(originData.length - 1, 0, row)
      }
      closeDrawer()
    }

    let bindingBaseeventCallback = async () => {
      await initData()
    }

    let refreshTitleWhenbaseeventChange = async (index: number) => {
      //1 0 2 0 3  更新3 index=4
      let res = (await getCondEventAssociatedEvents(stateEventId.value)) as CondEventSimple
      //1 2 3
      let baseEvents = [...baseEventIdList]
      let apiEvents = [...apiEventIdList]
      baseEvents[index] = 0 //将3置为0
      apiEvents[index] = 0
      res.storageEvents.forEach((x) => {
        let ids = x.split(',')
        let baseeventId = Number(ids[0])
        if (!baseEvents.includes(baseeventId)) {
          baseEvents[index] = baseeventId
        }
        let apieventId = Number(ids[1])
        if (!apiEvents.includes(apieventId)) {
          apiEvents[index] = apieventId
        }
      })
      baseEventIdList.splice(0)
      baseEventIdList.push(...baseEvents)

      apiEventIdList.splice(0)
      apiEventIdList.push(...apiEvents)
      closeDrawer()
    }

    let refreshTitleWhenapieventChange = async (index: number) => {
      let res = (await getCondEventAssociatedEvents(stateEventId.value)) as CondEventSimple
      let apiEvents = [...apiEventIdList]
      apiEvents[index] = 0
      res.storageEvents.forEach((x) => {
        let ids = x.split(',')
        let apieventId = Number(ids[1])
        if (!apiEvents.includes(apieventId)) {
          apiEvents[index] = apieventId
        }
      })
      apiEventIdList.splice(0)
      apiEventIdList.push(...apiEvents)
      closeDrawer()
    }

    let batchRefreshRowWhendbfieldChange = async (eventdbfieldId: number) => {
      originData.forEach((row) => {
        if (row.storageEventFields) {
          if (row.storageEventFields.some((x) => x?.dbEventField?.fieldId == eventdbfieldId)) {
            refreshRow(row.condbizfield)
          }
        }
      })
    }

    let batchRefreshRowWhenapifieldChange = async (eventapifieldId: number) => {
      originData.forEach((row) => {
        if (row.storageEventFields) {
          if (row.storageEventFields.some((x) => x?.apiEventField?.fieldId == eventapifieldId)) {
            refreshRow(row.condbizfield)
          }
        }
      })
    }

    let openDrawer = (name: string, param?: any) => {
      drawer.name = name
      drawer.param = param
    }

    let closeDrawer = () => {
      drawer.name = ''
      drawer.param = null
    }

    let reload = async () => {
      loading.value = true
      await getFieldRelations()
      getMaxHeight()
      setTimeout(() => {
        loading.value = false
        closeDrawer()
      }, 500)
    }

    let canSetEnum = (row: EventFieldRelation): boolean => {
      return row.storageEventFields.some((x) => x?.dbEventField?.field)
    }

    let canAddBaseEventField = (row: EventFieldRelation, index: number): boolean => {
      if (row.condbizfield == 0) return false
      if (baseEventIdList[index] == 0) return false
      if (!row.storageEventFields[index]?.dbEventField?.field) return true
      return false
    }

    let canAddApiField = (row: EventFieldRelation, index: number): boolean => {
      if (row.condbizfield == 0) return false
      if (row.condEventField?.dataType == 15) return false
      if (baseEventIdList[index] == 0) return false
      if (apiEventIdList[index] == 0) return false
      if (!row.storageEventFields[index]?.dbEventField?.field) return false
      if (!row.storageEventFields[index]?.apiEventField?.field) return true
      return false
    }

    let batcAddBizField = () => {
      router.push({ path: `/${source}/Event/batchAddBI/${stateEventId.value}` })
    }

    let getWordsWidth = (v: string): any => {
      let w = String(v).replace(/[-._]/g, 'a')
      return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 36
    }

    let initData = async () => {
      await getCondEvent()
      await getFieldRelations()
      getMaxHeight()
    }

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 190
    }

    let onCondEventChange = async (value: any) => {
      router.push(`/${source}/Event/Filed/` + cascaderValues.value[1])
      stateEventId.value = cascaderValues.value[1]
      getTabledata()
    }

    let delEnum = (bizdbfield: Number, condbizfield: number) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          await onSetDict('', bizdbfield, condbizfield)
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    let getTabledata = async () => {
      loading.value = true
      originData.splice(0)
      await initData()
      tableKey.value = tableKey.value + 1
      loading.value = false
    }

    let setApiFieldRequired = async (fieldId: number, isRequired: boolean) => {
      await apieventfieldRequiredSetting({ fieldId: fieldId, required: isRequired })
    }

    let onSetDict = async (dict: any, bizdbfield: any, condbizfield: any) => {
      await setEnumSelect({ bizdbfield: bizdbfield, enumName: dict })
      refreshRow(condbizfield)
    }

    onMounted(async () => {
      await getProjectList()
      await getGroupList()
      await getTabledata()
      await getCondEventSelectItems()
      window.onresize = () => {
        getMaxHeight()
      }
    })

    onUnmounted(() => {
      clearInterval(timer.value)
    })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      source,
      refreshRow,
      batchRefreshRowWhendbfieldChange,
      batchRefreshRowWhenapifieldChange,
      baseEventIdList,
      apiEventIdList,
      projectJson,
      groupJson,
      loadingText,
      loading,
      maxHeight,
      tableData,
      keyword,
      condEvent,
      isVisible,
      isCommon,
      drawer,
      cascaderValues,
      stateEventId,
      baseEventMaxSize,
      condEventOptions,
      tableKey,
      batcAddBizField,
      openDrawer,
      closeDrawer,
      reload,
      deleteBizdbfield,
      delCondbizfield,
      canAddBaseEventField,
      canAddApiField,
      delEnum,
      initData,
      canSetEnum,
      delBaseEvent,
      delApiEvent,
      delApiEventField,
      onCondEventChange,
      refreshTitleWhenbaseeventChange,
      refreshTitleWhenapieventChange,
      bindingBaseeventCallback,
      setApiFieldRequired,
      onSetDict,
    }
  },
})
</script>

<style scoped lang="scss">
.page-top-r {
  .el-select {
    width: 300px;
    margin-right: 6px;
  }
}
.page-main {
  height: 100%;
  padding: 15px;
  .page-top-r {
    margin-bottom: 15px;
  }
  .el-icon {
    margin-left: 20px;
    cursor: pointer;
    color: #5f99ff;
  }
  .el-icon-nocolor {
    margin: 0 5px;
    cursor: text;
    color: #909399;
  }
  .page-content {
    height: 100%;
    .el-table :deep(.cell) {
      padding: 3px !important;
    }
    .event_title {
      //color: rgb(35, 74, 190);
      font-weight: normal;
      .eventbox {
        position: relative;
        &:hover {
          span {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            height: 100%;
            background: #aaaaaa;
            border-radius: 20px;
            position: absolute;
            left: 0;
            top: 0;
            i {
              margin: 0 5px;
              cursor: pointer;
              color: white;
            }
          }
        }
        span {
          display: none;
        }
      }
    }
    .event_field {
      cursor: pointer;
      display: flex;
      align-items: center;
      position: relative;
      margin-left: 10px;
      white-space: nowrap;
      .event_field_icon {
        flex-shrink: 0;
        margin-right: 3px;
      }
      .event_field_name {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      .required {
        position: relative;
        display: inline-flex;
        align-items: center;
      }

      .required::before {
        display: inline-block;
        color: #fa5753;
        line-height: 1;
        margin-right: 1px;
        content: '*';
        font-size: 22px;
      }

      .event_field_enum {
        margin-left: 8px;
        color: #5f99ff;
      }

      &:hover {
        .delfield {
          display: flex;
          align-items: center;
          justify-content: center;
          width: 100%;
          height: 100%;
          background: #aaaaaa;
          border-radius: 20px;
          position: absolute;
          left: 0;
          top: 0;
          i {
            margin: 0 5px;
            cursor: pointer;
            color: white;
          }
        }
      }
      .delfield {
        display: none;
      }
    }
    .event_field_add {
      margin-left: 20px;
    }
    .enum_field {
      position: relative;
      &:hover {
        .delfield {
          display: flex;
          align-items: center;
          justify-content: center;
          width: 100%;
          height: 100%;
          background: #aaaaaa;
          border-radius: 20px;
          position: absolute;
          left: 0;
          top: 0;
          i {
            margin: 0 3px;
            cursor: pointer;
            color: white;
          }
        }
      }
      .delfield {
        display: none;
      }
    }
    .add_event {
      font-weight: normal;
      cursor: pointer;
      color: #5f99ff;
    }
  }
}
</style>
<style lang="scss">
.cond_title {
  font-weight: normal;
}
.first_column {
  padding-left: 5px !important;
}
.bievent_title_color {
  background-color: #5dd8d0 !important;
  > div {
    color: white;
  }
}
.edit_span {
  //color: #5F99FF;
  //margin-left: -18px;
  .notvisible {
    margin-left: 10px;
  }
}
.storage_event_title_color {
  background-color: #95de64 !important;
  > div {
    color: white;
  }
}
.enum_color {
  background-color: #c280ff !important;
  > div {
    color: white;
  }
}
.operate_title_color {
  background-color: #aaaaaa !important;
  > div {
    color: white;
  }
}
.pop {
  .addbox {
    li {
      display: flex;
      align-items: center;
      line-height: 32px;
      .el-icon {
        margin-right: 5px;
      }
      span {
        color: #244159;
      }
    }
  }
  i {
    cursor: pointer;
  }
}
.radio_group {
  .el-radio {
    display: block;
    margin-top: 10px;
  }
}
</style>
<style scoped lang="scss">
.project_ul {
  display: flex;
  flex-wrap: wrap;
  max-height: 300px;
  overflow-y: scroll;
  li {
    position: relative;
    max-width: max-content;
    margin-right: 10px;
    background: #eee;
    border-radius: 9px;
    line-height: 25px;
    padding: 0px 3px;
    margin-bottom: 5px;
    display: flex;
    span {
      display: none;
      position: relative;
      border-radius: 9px;
      cursor: pointer;
    }
    i {
      text-overflow: ellipsis;
      max-width: max-content;
      overflow: hidden;
    }
    &:hover {
      .del {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;
        height: 100%;
        background: #aaaaaa;
        color: #f2f6fc;
        border-radius: 20px;
        position: absolute;
        left: 0;
        top: 0;
      }
    }
    .del {
      display: none;
    }
  }
}
</style>
