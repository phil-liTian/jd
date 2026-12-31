<template>
  <div class="meaoprates">
    <div class="ope-item" v-for="(opeitem, opeidx) in meaOprateList" :class="{ active: active == opeidx }" @click="active = opeidx" :key="opeidx">
      <el-popover
        v-model:visible="opeitem.opevisible"
        :popper-class="opeitem.code == 'measuredefinition' ? 'expression-popper' : 'mea-drag-ope-item nopadding'"
        placement="right-start"
        :title="opeitem.code == 'measuredefinition' ? '自定义指标' : ''"
        :width="opeitem.code == 'measuredefinition' ? 880 : opeitem.code == 'rename' ? 300 : 200"
        trigger="click"
        :hide-after="0"
        :teleported="false"
        @show="showpop(opeitem)"
        @hide="hidepop(opeidx)"
      >
        <!-- 指标定义 -->
        <!-- <div class="mea-ope-item mea-ope-expression" v-if="opeitem.code == 'measuredefinition'">
          <div class="popover-btns">
            <el-button round @click="cancelExpression(opeitem)">取消</el-button>
            <el-button round @click="saveExpression(opeitem)" type="primary"> 确定 </el-button>
          </div>
        </div> -->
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
        <!-- <div class="mea-ope-item" v-if="opeitem.code == 'format'">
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
        </div> -->
        <!-- 数据过滤 -->
        <!-- <div class="mea-ope-item" v-if="opeitem.code == 'datafilter'">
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
            <el-input v-if="['>', '>=', '[]'].includes(operateObj.filterType)" v-model.number="operateObj.start" size="small" @input="inputChange" />
            <span v-if="operateObj.filterType == '[]'" class="gaptag">-</span>
            <el-input v-if="['<', '<=', '[]'].includes(operateObj.filterType)" v-model.number="operateObj.end" size="small" @input="inputChange" />
          </div>
        </div> -->
        <!-- 重命名 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'rename'">
          <div class="rename-item">
            <label>重命名</label>
            <el-input v-model="operateObj.renameValue" @input="inputChange" />
          </div>
          <div class="rename-item">
            <label>原名</label>
            <span>{{ operateObj.originalValue }}</span>
          </div>
        </div>
        <template #reference>
          <div class="mea-item-name dis_flex">
            <span>{{ opeitem.name }}</span>
            <el-icon><ArrowRight /></el-icon>
          </div>
        </template>
      </el-popover>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import _ from 'lodash'
// import formatItem from './formatItem.vue'
import datajs from '@/jsondatas/staticdata'

const props = defineProps<{
  fieldsList?: any
  field?: any
}>()
const emit = defineEmits(['changemea', 'changecustomitem', 'changeitem', 'delmea', 'hidepoper'])
let field = computed(() => props.field)

const copymeasure = ref('')
const operateObj = ref('')
const meaOprateList = ref([])
const active = ref(-1)
const unitDicts = datajs.unitDicts
const filterDicts = datajs.filterDicts
const initope = (mea) => {
  const allfield = props.fieldsList
    .filter((x) => x.code == mea.code)
    .map((x) => {
      return {
        code: x.code,
        aggregation: x.operateObj.aggregation,
        target: x.operateObj.target,
      }
    })
  const showOprates = mea.showOprates.map((x) => {
    if (x.code == 'aggmethod') {
      x.aggregations = x.aggregations.map((agg) => {
        const isselected = allfield.find((s) => {
          return (s.aggregation == agg.code && !agg.target) || (agg.target && s.aggregation == agg.code && s.target == agg.target)
        })

        agg.selected = isselected ? true : false
        return agg
      })
    }
    return x
  })

  return showOprates
}
const showpop = (item) => {
  meaOprateList.value.forEach((x) => {
    x.opevisible = x.code == item.code
  })
}
const hidepop = (idx) => {
  meaOprateList.value[idx].opevisible = false
  emit('hidepoper')
}
// 聚合方式
const changeagg = (opeitem, item) => {
  if (item.selected) return
  const newOperateObj = {
    ...field.value.operateObj,
    aggregation: item.code,
    aggname: item.name,
    target: item.target,
  }
  emit('changemea', newOperateObj)
}
// 自定义指标
// const saveExpression = async (opeitem) => {
//   const expression = await this.$refs['expressionref'][0].getExpression()
//   console.log(expression)
//   if (!expression) return
//   const param = {
//     type: 'Expression',
//     expression,
//   }
//   const newitem = {
//     ...copymeasure.value,
//     name: param.expression.title,
//     expression: param,
//   }
//   emit('changecustomitem', newitem)
//   opeitem.opevisible = false
//   field.value.visible = false
// }
const inputChange = () => {
  setChange()
}
// 设置修改 图表展示同步更新
const setChange = () => {
  emit('changeitem', copymeasure.value)
}
const switchShowMeasure = (item) => {
  if (!item) {
    operateObj.value.filterMeasure = false
    operateObj.value.start = null
    operateObj.value.end = null
  }
  setChange()
}
const switchFilterMeasure = (item) => {
  if (!item) {
    operateObj.value.filterMeasure = false
    operateObj.value.start = null
    operateObj.value.end = null
  }
  setChange()
}
const filterTypeChange = () => {
  operateObj.value.start = null
  operateObj.value.end = null
}

const cancelExpression = (opeitem) => {
  opeitem.opevisible = false
}
const delmea = () => {
  emit('delmea')
}

onMounted(() => {
  copymeasure.value = _.cloneDeep(field.value)
  meaOprateList.value = initope(copymeasure.value)
  operateObj.value = copymeasure.value.operateObj
})
</script>

<style lang="scss" scoped></style>
