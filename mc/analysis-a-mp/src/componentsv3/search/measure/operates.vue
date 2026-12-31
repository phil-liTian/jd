<template>
  <div class="meaoprates">
    <div class="ope-item" v-for="(opeitem, opeidx) in meaOprateList" :class="{ active: active == opeidx }" @click="active = opeidx" :key="opeidx">
      <el-popover
        v-model="opeitem.opevisible"
        :popper-class="opeitem.code == 'measuredefinition' ? 'expression-popper' : 'mea-drag-ope-item'"
        placement="right-start"
        :title="opeitem.code == 'measuredefinition' ? '自定义指标' : ''"
        :width="opeitem.code == 'measuredefinition' ? 880 : opeitem.code == 'rename' ? 300 : 200"
        trigger="click"
        :close-delay="0"
        @show="showpop(opeitem)"
      >
        <!-- 指标定义 -->
        <div class="mea-ope-item mea-ope-expression" v-if="opeitem.code == 'measuredefinition'">
          <customEvent ref="expressionref" :customEventData="copymeasure.expression.expression" />
          <div class="popover-btns">
            <el-button size="mini" round @click="cancelExpression(opeitem)">取消</el-button>
            <el-button size="mini" round @click="saveExpression(opeitem)" type="primary">
              确定
            </el-button>
          </div>
        </div>
        <!-- 聚合方式 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'aggmethod'">
          <div
            class="agg-item"
            v-for="(aggitem, aggidx) in opeitem.aggregations"
            :class="{
              selected: aggitem.selected,
            }"
            :key="aggidx"
            @click="changeagg(opeitem, aggitem)"
          >
            <i
              :class="{
                'el-icon-check': operateObj.aggregation == aggitem.code && (!aggitem.target || operateObj.target == aggitem.target),
              }"
            ></i>
            <span>{{ aggitem.name }}</span>
          </div>
        </div>
        <!-- 数据格式 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'format'">
          <div class="format-item">
            <label>数据格式</label>
            <div class="format-r">
              <formatItem :propformat="operateObj.format" @set-change="setChange" />
            </div>
          </div>
          <div class="format-item">
            <label>计数单位</label>
            <div class="format-r">
              <el-select v-model="operateObj.countUnit" size="small" placeholder="请选择单位" @input="setChange">
                <el-option v-for="item in unitDicts" :key="item.value" :label="item.label" :value="item.value"> </el-option>
              </el-select>
            </div>
          </div>
          <div class="format-item">
            <label>单位后缀</label>
            <div class="format-r">
              <el-input v-model="operateObj.unitSuffix" size="small" @input="inputChange" />
            </div>
          </div>
        </div>
        <!-- 数据过滤 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'datafilter'">
          <div class="datafilter-item">
            <label>指标显示</label>
            <el-switch v-model="operateObj.showMeasure" @change="switchShowMeasure(operateObj.showMeasure)"> </el-switch>
          </div>
          <div class="datafilter-item">
            <label>指标过滤</label>
            <el-switch v-model="operateObj.filterMeasure" @change="switchFilterMeasure(operateObj.filterMeasure)"> </el-switch>
          </div>
          <div v-if="operateObj.filterMeasure" class="datafilter-item">
            <el-select v-model="operateObj.filterType" size="small" placeholder="请选择" @change="filterTypeChange">
              <el-option v-for="item in filterDicts" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </div>
          <div v-if="operateObj.filterMeasure" class="datafilter-item dis_flex">
            <el-input
              v-if="['>', '>=', '[]'].includes(operateObj.filterType)"
              v-model.number="operateObj.start"
              type="number"
              size="small"
              @input="inputChangeNum"
            />
            <span v-if="operateObj.filterType == '[]'" class="gaptag">-</span>
            <el-input
              v-if="['<', '<=', '[]'].includes(operateObj.filterType)"
              v-model.number="operateObj.end"
              type="number"
              size="small"
              @input="inputChangeNum"
            />
          </div>
        </div>
        <!-- 重命名 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'rename'">
          <div class="rename-item">
            <label>重命名</label>
            <el-input v-model="operateObj.renameValue" size="small" @input="inputChange" />
          </div>
          <div class="rename-item">
            <label>原名</label>
            <span>{{ operateObj.originalValue }}</span>
          </div>
        </div>
        <div class="dis_flex" slot="reference">
          <span>{{ opeitem.name }}</span>
          <i class="el-icon-arrow-right" style="font-size: 12px; color: #979797"></i>
        </div>
      </el-popover>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import formatItem from './formatItem.vue'
import customEvent from '../../customEvent/index.vue'
import datajs from '@/jsondatas/staticdata.js'

export default {
  props: ['fieldsList', 'field'],
  components: { formatItem, customEvent },
  data() {
    return {
      copymeasure: '',
      operateObj: '',
      meaOprateList: [],

      unitDicts: datajs.unitDicts,
      filterDicts: datajs.filterDicts,
      active: -1,
    }
  },
  computed: {},
  async created() {
    this.copymeasure = _.cloneDeep(this.field)
    this.meaOprateList = this.initope(this.copymeasure)
    this.operateObj = this.copymeasure.operateObj
  },
  methods: {
    initope(mea) {
      const allfield = this.fieldsList
        .filter(x => this.field.id == x.id && x.code == mea.code)
        .map(x => {
          return {
            code: x.code,
            aggregation: x.operateObj.aggregation,
            target: x.operateObj.target,
          }
        })
      const showOprates = mea.showOprates.map(x => {
        if (x.code == 'aggmethod') {
          x.aggregations = x.aggregations.map(agg => {
            const isselected = allfield.find(s => {
              return (s.aggregation == agg.code && !agg.target) || (agg.target && s.aggregation == agg.code && s.target == agg.target)
            })

            agg.selected = isselected ? true : false
            return agg
          })
        }
        return x
      })

      return showOprates
    },
    showpop(item, ww) {
      this.meaOprateList.forEach(x => {
        x.opevisible = x.code == item.code
      })
    },
    // 聚合方式
    changeagg(opeitem, item) {
      if (item.selected) return
      const newOperateObj = {
        ...this.field.operateObj,
        aggregation: item.code,
        aggname: item.name,
        target: item.target,
      }
      this.$emit('changemea', newOperateObj)
    },
    // 自定义指标
    async saveExpression(opeitem) {
      const expression = await this.$refs['expressionref'][0].getExpression()
      console.log(expression)
      if (!expression) return
      const param = {
        type: 'Expression',
        expression,
      }
      const newitem = {
        ...this.copymeasure,
        name: param.expression.title,
        expression: param,
      }
      this.$emit('changecustomitem', newitem)
      opeitem.opevisible = false
      this.field.visible = false
    },
    inputChange() {
      this.setChange()
    },
    inputChangeNum(val) {
      if (!val || (val && this.isFloat(val))) {
        this.setChange()
      }
    },
    isFloat(str) {
      return /^\d+(\.\d+)?$/.test(str)
    },
    // 设置修改 图表展示同步更新
    setChange() {
      this.$emit('changeitem', this.copymeasure)
    },
    switchShowMeasure(item) {
      if (!item) {
        this.operateObj.filterMeasure = false
        this.operateObj.start = null
        this.operateObj.end = null
      }
      this.setChange()
    },
    switchFilterMeasure(item) {
      if (!item) {
        this.operateObj.filterMeasure = false
        this.operateObj.start = null
        this.operateObj.end = null
      }
      this.setChange()
    },
    filterTypeChange() {
      this.operateObj.start = null
      this.operateObj.end = null
    },

    cancelExpression(opeitem) {
      opeitem.opevisible = false
    },
    delmea() {
      this.$emit('delmea')
    },
  },
  mounted() {},
  destroyed() {},
}
</script>

<style lang="scss" scoped></style>
