<template>
  <!--  指标-->
  <div class="searchItem search-measure">
    <div class="search-title">
      <h3>指标</h3>
      <el-popover popper-class="expression-popper" title="自定义指标" placement="bottom-start" width="880" trigger="manual" v-model="popVisible">
        <div v-if="popVisible" class="popover-content">
          <customEvent ref="expressionref" :customEventData="customEventData" />
          <div class="popover-btns">
            <el-button size="mini" round @click="cancelExpression">取消</el-button>
            <el-button size="mini" round @click="saveExpression" type="primary"> 确定</el-button>
          </div>
        </div>
        <el-tooltip popper-class="light-tooltip-simple" content="添加自定义指标" placement="bottom-start" effect="light" slot="reference">
          <i v-if="analysistype == 'behavior'" class="highcolor1 curpointer el-icon-plus" @click="addcustommea" />
        </el-tooltip>
      </el-popover>
    </div>
    <div class="measure-list">
      <draggable class="drag-list" v-model="showFieldsList" draggable=".dragitem" handle=".dragrank" @update="dragupdate">
        <div class="measure-item dragitem" v-for="(mea, midx) in showFieldsList" :key="mea.timestamp">
          <div class="drag-icon dragrank"><i class="iconfont icontuozhuai" /></div>
          <el-popover v-model="mea.visible" class="drag-r" popper-class="mea-drag-pop nopadding" placement="bottom" width="110" trigger="click">
            <operates
              v-if="mea.visible"
              :key="mea.timestamp"
              :fieldsList="showFieldsList"
              :field="mea"
              @changemea="newOperateObj => changemea(midx, newOperateObj)"
              @changeitem="newitem => changeitem(midx, newitem)"
              @changecustomitem="newitem => changecustomitem(midx, newitem)"
            />
            <div class="mea-drag-pop-main dis_flex" slot="reference">
              <div class="data-type">
                <i class="iconfont" :class="dataTypeIconDicts[mea.dataType] || 'iconAa'" />
              </div>
              <el-tooltip
                v-model="mea.showTooltip"
                popper-class="search-field-popper measure-field-popper"
                placement="right-start"
                :open-delay="0"
                :transition="''"
                :disabled="(mea.operateObj.aggname ? mea.name.length + mea.operateObj.aggname.length < 17 : mea.name.length < 17) && !mea.description"
              >
                <div slot="content">
                  <div v-if="!(mea.operateObj.aggname ? mea.name.length + mea.operateObj.aggname.length < 17 : mea.name.length < 17)">
                    {{ eventsList && eventsList.length == 1 && mea.eventname ? mea.eventname + '的' : '' }}{{ mea.name }} {{ mea.operateObj.aggname }}
                  </div>
                  <div>{{ mea.description }}</div>
                </div>
                <div
                  class="mea-name"
                  @mouseleave="mea.showTooltip = !mea.showTooltip"
                  :style="{
                    width: `calc(100% - ${'24px'})`,
                  }"
                >
                  <div class="name wordellipsis">
                    {{ mea.name }}
                  </div>
                  <div class="agg" v-if="mea.operateObj && mea.operateObj.aggname">
                    {{ mea.operateObj.aggname }}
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
      dragtotype="measure"
    >
      <div class="undrag dragAreaInfos" v-if="!(showFieldsList && showFieldsList.length)">
        <img src="@/assets/images/emptys/dragto.png" alt="" />
        <span>拖到这里</span>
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
import customEvent from '../../customEvent/index.vue'
import datajs from '@/jsondatas/staticdata.js'
import searchJs from '../searchjs'
/**
 * 指标
 */

export default {
  props: ['analysistype', 'propevents', 'propsetting', 'eventsList', 'propSearchParam'],
  data() {
    return {
      showFieldsList: [],
      checkFields: [],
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
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      popVisible: false,
      customEventData: {},
    }
  },
  components: { draggable, operates, customEvent },
  watch: {
    // 指标控制查询按钮是否可用
    'showFieldsList.length': function() {
      this.$emit('measureChange', this.showFieldsList)
    },
    // 事件修改触发
    'eventsList.length': function() {
      this.initFields()
    },
  },
  computed: {
    ...mapState({
      // behaviorMeta: (state) => state.behaviorMeta,
    }),
  },
  async created() {
    this.init()
  },
  methods: {
    async init() {
      if (this.propevents) {
        this.$store.commit('setIsInitNewName', false)
        if (this.analysistype == 'behavior') {
          this.showFieldsList = await searchJs.initBehaviorMeasure({
            propevents: this.propevents,
            setting: this.propsetting,
            analysistype: this.analysistype,
            propSearchParam: this.propSearchParam,
          })
        } else if (this.analysistype == 'attribute') {
          this.showFieldsList = await searchJs.initAttributeMeasure({
            propevents: this.propevents,
            setting: this.propsetting,
            analysistype: this.analysistype,
            propSearchParam: this.propSearchParam,
          })
        }
      }
    },
    // 字段开始拖动时 校验是否可拖拽到指标
    dragStart(item) {
      if (this.isCanDrag(item)) {
        this.isMove = true
        this.unMove = true
        this.options.group = item.options.group.name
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
      let newitem = ''
      if (item.addtype && item.addtype == 'custom') {
        const findfiekd = this.showFieldsList.find(x => x.id == item.field.id)
        if (findfiekd) return
        newitem = item.field
      } else if (item.dragtotype == 'measure' && item) {
        this.checkFields.shift()
        newitem = item.field
      }
      if (newitem) {
        let pushitm = searchJs.dragMeasureEnd(this.showFieldsList, newitem)
        // 如果多事件 拖拽公有属性时新增多个指标
        if (this.eventsList && this.eventsList.length > 1 && !item.id) {
          this.eventsList.forEach(x => {
            const copyitem = _.cloneDeep(pushitm)
            copyitem.id = x
            const findevent = searchJs.getEvent(x)
            copyitem.eventname = findevent.name
            copyitem.timestamp = Date.now() + Math.random() * 1000
            // 不在 showFieldsList 中的添加
            const findShowFieldsItem = this.showFieldsList.find(s => {
              return (
                s.id == copyitem.id &&
                s.code == copyitem.code &&
                s.operateObj.aggregation === copyitem.operateObj.aggregation &&
                s.operateObj.target === copyitem.operateObj.target
              )
            })
            if (!findShowFieldsItem) {
              this.$store.commit('setIsInitNewName', true)
              this.showFieldsList.push(copyitem)
            }
          })
        } else {
          pushitm.id = item.id
          pushitm.eventname = item.eventname
          this.$store.commit('setIsInitNewName', true)
          this.showFieldsList.push(pushitm)
        }

        // 如果多事件 未重命名的指标前缀加上事件名称
        if (this.eventsList && this.eventsList.length > 1) {
          searchJs.reInitMeasureList(this.showFieldsList, 'more')
        } else {
          searchJs.reInitMeasureList(this.showFieldsList)
        }
      }
    },
    isCanDrag(item) {
      // 校验是否可拖拽 1，指标是否已选；2， usages 字段包含 Measure
      if (!item.field.usages.includes('Measure')) {
        this.undragtips = '所选字段不支持添加指标'
        return false
      }

      const aggregations = item.field.aggregations
      const allSelected = this.showFieldsList
        .filter(x => (x.id == item.id || !item.id) && x.code == item.field.code)
        .map(x => {
          return {
            code: x.code,
            aggregation: x.operateObj.aggregation,
            target: x.operateObj.target,
          }
        })
      // 多事件数量大于已选指标数量且是公用属性也可拖拽
      if (
        (aggregations && aggregations.length && aggregations.length > allSelected.length) ||
        !(allSelected && allSelected.length) ||
        (this.eventsList.length > allSelected.length && !item.id)
      ) {
        return true
      } else {
        this.undragtips = '所选字段指标已存在'
        return false
      }
    },
    eventCascadChange(midx, code) {},
    // 自定义指标
    addcustommea() {
      const customMea = this.showFieldsList.filter(x => x.code == 'Expression')
      this.customEventData = {
        title: '自定义指标' + (customMea.length + 1),
      }
      this.popVisible = !this.popVisible
    },
    async saveExpression() {
      const expression = await this.$refs['expressionref'].getExpression()
      if (!expression) return
      const param = {
        type: 'Expression',
        expression,
      }
      if (!param.expression.formula || param.expression.formula.includes()) {
        this.$message.error('自定义指标不能为空！')
        return
      }
      if (!param.expression.title) {
        this.$message.error('显示名称不能为空！')
        return
      }
      const newitem = {
        name: param.expression.title,
        code: 'Expression',
        dataType: 'Double',
        usage: 'Measure',
        expression: param,
        operateObj: {
          format: {
            digit: null,
            percent: false,
            thousands: true,
          },
          countUnit: 'none',
          unitSuffix: '',

          // 数值过滤
          showMeasure: true,
          filterMeasure: false,
          filterType: '',
          start: null,
          end: null,
        },
        showOprates: [
          {
            name: '指标定义',
            code: 'measuredefinition',
          },
          {
            name: '数据格式',
            code: 'format',
          },
          {
            name: '数据过滤',
            code: 'datafilter',
          },
        ],
      }
      this.showFieldsList.push(newitem)
      this.popVisible = false
    },
    cancelExpression() {
      this.popVisible = false
    },
    // 事件改变 得到最新列表
    initFields() {
      this.showFieldsList =
        this.analysistype == 'behavior'
          ? this.showFieldsList.filter(x => this.eventsList.includes(x.id) || x.code === 'Expression')
          : this.showFieldsList.filter(x => this.eventsList.includes(x.category))
      if (this.eventsList.length == 1) {
        searchJs.reInitMeasureList(this.showFieldsList)
      }
    },
    seachendChange(item) {
      this.showFieldsList.forEach((x, i) => {
        const finditem = item.find(m => {
          return x.code == 'Expression' ? 'f' + x.sequence == m.alias : 'm' + x.sequence == m.alias
        })
        x.fullAlias = finditem && finditem.fullAlias
      })
    },

    // 操作
    changemea(idx, newOperateObj) {
      this.showFieldsList[idx].visible = false
      this.showFieldsList[idx].operateObj = newOperateObj
      this.$emit('measureChange', this.showFieldsList)
    },
    changecustomitem(idx, item) {
      this.showFieldsList[idx] = item
      this.showFieldsList[idx].visible = false
      this.$emit('measureChange', this.showFieldsList)
    },
    changeitem(idx, item) {
      this.showFieldsList[idx] = item
      this.$emit('measureChange', this.showFieldsList)
    },
    delmea(idx) {
      this.$store.commit('setIsInitNewName', true)
      this.showFieldsList[idx].visible = false
      this.showFieldsList.splice(idx, 1)
    },
    dragupdate(item) {
      // 顺序改变时 暂存的同步改变
      this.$emit('measureChange', this.showFieldsList)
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
    exportNameParam() {
      let param = []
      this.showFieldsList.forEach(x => {
        let item = ''
        if (x.code == 'Expression') {
          item = x.expression
          param.push(item)
        } else {
          item = {
            aggregation: x.operateObj.aggregation,
            aggname: x.operateObj.aggname,
            category: x.category,
            code: x.code,
            dataType: x.dataType,
            text: x.name,
          }
          const findidx = param.findIndex(p => p.id == x.id)
          if (findidx >= 0) {
            param[findidx].measures.push(item)
          } else {
            param.push({ id: x.id, name: x.eventname, measures: [item] })
          }
        }
      })

      return param
    },

    exportParam() {
      if (this.analysistype == 'behavior') {
        let param = []
        this.showFieldsList.forEach((x, i) => {
          let item = ''
          if (x.code == 'Expression') {
            item = x.expression
            item.expression.sequence = i
            param.push(item)
          } else {
            item = {
              category: x.category,
              code: x.code,
              dataType: x.dataType,
              text: x.name,
              sequence: i,
            }
            if (x.operateObj.aggregation) {
              item.aggregation = x.operateObj.aggregation
            }
            if (x.operateObj.target) {
              item.target = x.operateObj.target
            }
            if (x.isComputedField) {
              item.eventID = x.id
            }
            const findidx = param.findIndex(p => p.id === x.id)
            if (findidx >= 0) {
              param[findidx].measures.push(item)
            } else {
              param.push({ id: x.id, measures: [item] })
            }
          }
        })
        return param
      } else if (this.analysistype == 'attribute') {
        let param = []
        this.showFieldsList.forEach((x, i) => {
          let item = {
            category: x.category,
            code: x.code,
            dataType: x.dataType,
            text: x.name,
            sequence: i,
          }
          if (x.operateObj.aggregation) {
            item.aggregation = x.operateObj.aggregation
          }
          if (x.operateObj.target) {
            item.target = x.operateObj.target
          }
          const findidx = param.findIndex(p => p.id === x.id)
          if (findidx >= 0) {
            param[findidx].measures.push(item)
          } else {
            param.push({ id: x.id, measures: [item] })
          }
        })
        return param
      }
    },
  },
  mounted() {
    this.Event.$on('drag-start-measure', item => {
      this.dragStart(item)
    })
    this.Event.$on('drag-end-measure', item => {
      this.dragEnd(item)
    })
    this.Event.$on('seachend-change-props', item => {
      this.seachendChange(item)
    })
    this.Event.$on('del-computeField', item => {
      this.delComputeField(item)
    })
  },
  destroyed() {
    this.Event.$off('drag-start-measure')
    this.Event.$off('drag-end-measure')
    this.Event.$off('seachend-change-props')
    this.Event.$off('del-computeField')
  },
}
</script>

<style lang="scss"></style>
