<template>
  <!--  分组-->
  <div class="searchItem search-group">
    <div class="search-title">
      <h3>分组</h3>
    </div>
    <div class="measure-list">
      <draggable v-model="showFieldsList" draggable=".dragitem" handle=".dragrank" @update="dragupdate">
        <div class="measure-item dragitem" v-for="(mea, midx) in showFieldsList" :key="mea.timestamp">
          <div class="drag-icon dragrank"><i class="iconfont icontuozhuai" /></div>
          <el-popover v-model="mea.meavisible" class="drag-r" popper-class="mea-drag-pop nopadding" placement="bottom" width="110" trigger="click">
            <operates
              v-if="mea.meavisible"
              :key="mea.timestamp"
              :fieldsList="showFieldsList"
              :field="mea"
              @changemea="newOperateObj => changemea(midx, newOperateObj)"
              @changeitem="newitem => changeitem(midx, newitem)"
            />
            <div class="dis_flex" slot="reference">
              <div class="data-type">
                <i class="iconfont" :class="dataTypeIconDicts[mea.dataType] || 'iconAa'" />
              </div>
              <el-tooltip
                v-model="mea.showTooltip"
                popper-class="search-field-popper measure-field-popper"
                placement="right-start"
                :open-delay="0"
                :close-delay="0"
                :transition="null"
                :disabled="
                  (eventsList && eventsList.length > 1 && !mea.privateID ? !mea.name || mea.name_width < 167 : !mea.name || mea.name_width < 200) &&
                    !mea.description
                "
              >
                <div slot="content">
                  <div v-if="eventsList && eventsList.length > 1 && !mea.privateID ? !mea.name || mea.name_width >= 167 : !mea.name || mea.name_width >= 200">
                    {{ mea.name }}
                  </div>
                  <div>{{ mea.description }}</div>
                </div>
                <div class="mea-name" @mouseleave="mea.showTooltip = !mea.showTooltip">
                  <div class="agg publictag" v-if="eventsList && eventsList.length > 1 && !mea.privateID">
                    公用
                  </div>
                  <div class="name wordellipsis">
                    {{ mea.operateObj.renameValue || mea.operateObj.originalValue || mea.code }}
                  </div>
                </div>
              </el-tooltip>
              <div class="icon-caret">
                <span><i class="el-icon-close" @click="delmea(midx)"></i></span>
                <i class="el-icon-caret-bottom" />
              </div>
            </div>
          </el-popover>
        </div>
      </draggable>
    </div>
    <draggable
      class="dragAreato"
      :class="{
        dashedArea: isMove || (showFieldsList && showFieldsList.length),
        canMoveIn: isMove,
        unMoveIn: !unMove,
        isEmpty: !(showFieldsList && showFieldsList.length),
      }"
      v-model="checkFields"
      :options="options"
      dragtotype="group"
    >
      <div class="undrag dragAreaInfos" v-if="!(showFieldsList && showFieldsList.length)">
        <img src="@/assets/images/emptys/dragto.png" alt="" />
        <span v-if="!undragtips">拖到这里</span>
        <span v-if="undragtips">{{ undragtips }}</span>
      </div>
      <div class="undrag dragAreaInfos_part" v-if="showFieldsList && showFieldsList.length">
        <span v-if="!undragtips">+ 拖到这里</span>
        <span v-if="undragtips">{{ undragtips }}</span>
      </div>
    </draggable>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import draggable from 'vuedraggable'
import operates from './operates.vue'
import datajs from '@/jsondatas/staticdata.js'
import comV3Js from '@/components/search/com_v3'
import searchJs from '../searchjs'
import { commlogicjs } from '@panasonic/bi-common'
/**
 * 指标
 */

export default {
  props: ['analysistype', 'propevents', 'propgroups', 'propsetting', 'eventsList', 'measuresList', 'propSearchParam'],
  data() {
    return {
      showFieldsList: [],
      checkFields: [],
      groupData: [],
      dataTypeIconDicts: datajs.dataTypeIconDicts,
      options: {
        group: { name: 'article', pull: 'false', put: 'false' },
        sort: false,
        disabled: false,
        filter: '.undrag',
      },
      isMove: false,
      unMove: true,
      undragtips: '',
      onDragStartGroup: null,
      onDragEndGroup: null,
      onSearchEndChangeGroups: null,
      onDelComputeField: null,
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
    }
  },
  components: { draggable, operates },
  watch: {
    // 指标控制查询按钮是否可用
    'showFieldsList.length': function() {
      this.$emit('groupChange', this.showFieldsList)
    },
    // 事件修改触发
    'eventsList.length': function() {
      this.initFields()
    },
    // 指标修改后触发 如果分组是公用的，则正常显示，如果不是公用的，则加事件名前缀，且为所有符合的事件各加分组
    'measuresList.length': function() {
      let param = {
        source: this.analysistype,
        eventIds: comV3Js.getAllEventList({ analysistype: this.analysistype, measuresList: this.measuresList }),
      }
      this.groupData = comV3Js.getgroupData(this, param, 'Group')
      this.initNewGroup()
    },
  },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.init()
  },
  methods: {
    async init() {
      if (this.propgroups) {
        if (this.analysistype == 'behavior') {
          this.showFieldsList = await searchJs.initBehaviorGroupEcho({
            propevents: this.propevents,
            propgroups: this.propgroups,
            setting: this.propsetting,
            analysistype: this.analysistype,
            propSearchParam: this.propSearchParam,
          })
        } else {
          this.showFieldsList = await searchJs.initAttributeGroupEcho({
            propevents: this.propevents,
            propgroups: this.propgroups,
            setting: this.propsetting,
            analysistype: this.analysistype,
            propSearchParam: this.propSearchParam,
          })
        }
      }
    },
    // 字段开始拖动时 校验是否可拖拽到分组
    dragStart(item) {
      if (!item || !item.field) {
        this.options.group = { name: 'article', pull: 'false', put: 'false' }
        this.unMove = false
        return
      }
      if (this.isCanDrag(item)) {
        this.isMove = true
        this.unMove = true
        const groupName = item.options && item.options.group && item.options.group.name
        this.options.group = groupName || 'article'
        this.undragtips = ''
      } else {
        this.options.group = { name: 'article', pull: 'false', put: 'false' }
        this.unMove = false
      }
    },
    // 字段拖到指标 自动选择字段可用的聚合方式，
    dragEnd(item) {
      this.undragtips = ''
      this.isMove = false
      this.unMove = true
      if (!item || item.dragtotype !== 'group' || !item.field) return

      if (this.checkFields.length) {
        this.checkFields.shift()
      }

      const newitem = item.field
      const pushitem = searchJs.dragGroupEnd(this.showFieldsList, newitem, this.grouppreset)
      pushitem.id = item.id
      pushitem.eventname = item.eventname
      pushitem.privateID = (item.field && item.field.privateID) || null // 是否公用属性 null/公用，25001/私有
      if (item.field.isComputedField) {
        pushitem.privateID = item.id
      }
      this.showFieldsList.push(pushitem)

      // 如果多事件 未重命名的指标前缀加上事件名称
      this.initNewGroup()
    },
    isCanDrag(item) {
      // 校验当前分组 所属事件是否已选指标
      const measuresIds = this.measuresList.map(x => x.id)
      if (!measuresIds.length || (item.id && !measuresIds.includes(item.id))) {
        this.undragtips = `请先添加 "${item.id ? item.eventname : ''}" 事件指标`
        return false
      }
      // 校验是否可拖拽 1，是否非固定指标，2，usages字段包含 Group，3，是否已选
      if (!(item.field.fieldType === 'property' && item.field.usages.includes('Group'))) {
        this.undragtips = '所选字段不支持添加分组'
        return false
      } else {
        const allSelected = this.showFieldsList.find(x => ((item.id && x.id == item.id) || !item.id) && x.code == item.field.code)
        if (allSelected) {
          this.undragtips = '所选字段分组已存在'
          return false
        } else {
          return true
        }
      }
    },
    eventCascadChange(midx, code) {},
    // 事件改变 得到最新列表
    initFields() {
      this.showFieldsList = this.analysistype == 'behavior' ? this.showFieldsList.filter(x => this.eventsList.includes(x.id)) : this.showFieldsList
    },
    initNewGroup() {
      const neweventlist = this.eventsList
        .map(x => x)
        .map(x => {
          const findevt = this.measuresList.find(m => m.id == x)
          return {
            id: x,
            eventname: findevt && findevt.eventname,
          }
        })
      this.showFieldsList = searchJs.checkGroup(this.analysistype, this.showFieldsList, this.groupData, neweventlist)
    },
    seachendChange(item) {
      this.showFieldsList.forEach((x, i) => {
        x.fullAlias = item && item[i].fullAlias
      })
    },

    // 操作
    changemea(idx, newOperateObj) {
      this.showFieldsList[idx].meavisible = false
      this.showFieldsList[idx].operateObj = newOperateObj
      this.$emit('groupChange', this.showFieldsList)
    },
    changeitem(idx, item) {
      item.name_width = searchJs.getStringWidth(item.name)
      this.showFieldsList[idx] = item
      this.$emit('groupChange', this.showFieldsList)
    },
    delmea(idx) {
      this.showFieldsList[idx].meavisible = false
      this.showFieldsList.splice(idx, 1)
    },
    dragupdate(item) {
      this.$emit('groupChange', this.showFieldsList)
      // 顺序改变时 暂存的同步改变
      // let newtemp = []
      // this.groupTemp.forEach(x => {
      //   const finditem = this.copygroupTemp.find(c => c.code === x.code)
      //   newtemp.push(finditem)
      // })
      // this.copygroupTemp = JSON.parse(JSON.stringify(newtemp))
    },
    delComputeField(list) {
      const codes = list.map(x => x.code)
      this.showFieldsList = this.showFieldsList.filter(x => !x.formula || (x.formula && codes.includes(x.code)))
    },

    exportParam() {
      const copygroupTemp = _.cloneDeep(this.showFieldsList).map(x => {
        x.eventID = x.eventID || x.privateID || null
        return x
      })
      let newgroups = commlogicjs.initGroupPreset(copygroupTemp, 'bi')
      newgroups = newgroups.length === 0 || newgroups[0].code === 'all_currency' ? [] : newgroups
      this.showFieldsList = this.showFieldsList.filter(x => {
        const findcode = newgroups.find(c => (!c.eventID || (c.eventID && (c.eventID == x.eventID || c.eventID == x.privateID))) && c.code == x.code)
        return findcode
      })
      return newgroups
    },
  },
  mounted() {
    this.onDragStartGroup = item => {
      this.dragStart(item)
    }
    this.onDragEndGroup = item => {
      this.dragEnd(item)
    }
    this.onSearchEndChangeGroups = item => {
      this.seachendChange(item)
    }
    this.onDelComputeField = item => {
      this.delComputeField(item)
    }

    this.Event.$on('drag-start-group', this.onDragStartGroup)
    this.Event.$on('drag-end-group', this.onDragEndGroup)
    this.Event.$on('seachend-change-groups', this.onSearchEndChangeGroups)
    this.Event.$on('del-computeField', this.onDelComputeField)
  },
  destroyed() {
    this.Event.$off('drag-start-group', this.onDragStartGroup)
    this.Event.$off('drag-end-group', this.onDragEndGroup)
    this.Event.$off('seachend-change-groups', this.onSearchEndChangeGroups)
    this.Event.$off('del-computeField', this.onDelComputeField)
  },
}
</script>

<style lang="scss" scoped></style>
