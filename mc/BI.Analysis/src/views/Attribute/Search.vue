<template>
  <div class="search">
    <div class="condition">
      <div class="label">展示指标：</div>
      <div class="eventbox" :key="eventkey">
        <div class="rowlist" v-for="(item, index) in conditionTemp" :key="index">
          <div class="rowitem">
            <div class="grouptit">
              <el-select @change="categoryChange" v-model="item.category" size="small" placeholder="请选择">
                <el-option
                  v-for="option in categoryOptions"
                  :key="option.code"
                  :label="option.name"
                  :value="option.code"
                  :disabled="option.disabled"
                ></el-option>
              </el-select>
            </div>
            <span>的</span>
            <div class="colitem">
              <measurePopper v-if="item" :key="item.code + item.aggregation" :propmeasure="item" @changeMeasure="meacode => changeMeasure(meacode)" />
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="condition">
      <div class="label">分组方式：</div>
      <group-com ref="groupref" class="groupcontent" :paramgroup="getparamgroup()" @getgroup="getgroup" :key="groupkey" />
    </div>
    <div class="condition" v-if="selectedGroups.length > 0">
      <div class="label">分组排序：</div>
      <div class="pagingcontent">
        <div class="event-col">
          <el-select size="small" class="operator" placeholder="请选择" v-model="selectedPaging.mode" @change="onTopmodeSelected">
            <el-option v-for="ope in topOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
          </el-select>
        </div>
        <div class="event-col">
          <el-input
            v-if="selectedPaging.mode == 'TOP'"
            type="number"
            size="small"
            class="values"
            placeholder="请输入数值"
            v-model.number="selectedPaging.top"
            @input="checkTop"
          ></el-input>
          <el-input
            v-if="selectedPaging.mode != 'TOP'"
            type="number"
            size="small"
            class="values"
            placeholder="请输入数值"
            v-model.number="selectedPaging.value[0]"
            @input="value => onNumberInput(0, selectedPaging.mode)"
          ></el-input>
          <template v-if="['PERCENT_RANGE', 'TOP_RANGE'].includes(selectedPaging.mode)">
            <span class="dash">-</span>
            <el-input
              type="number"
              size="small"
              class="values"
              placeholder="请输入数值"
              v-model.number="selectedPaging.value[1]"
              @input="value => onNumberInput(1, selectedPaging.mode)"
            ></el-input>
          </template>
          <span class="percent" v-if="['PERCENT_RANGE', 'PERCENT'].includes(selectedPaging.mode)">%</span>
        </div>
        <div class="event-col">
          <el-select size="small" class="direction" v-model="selectedPaging.direction">
            <el-option value="asc" label="升序"></el-option>
            <el-option value="desc" label="降序"></el-option>
          </el-select>
        </div>
      </div>
    </div>
    <div class="condition">
      <div class="label">筛选条件：</div>
      <filter-com ref="filterref" class="filtercontent" :paramfilter="getparamfilter()" :key="groupkey" />
    </div>
    <div class="searchbtn" v-if="system == 'bi'">
      <el-button type="primary" size="small" @click="searchClick">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import filterCom from '@/components/search/filter'
import groupCom from '@/components/search/groupCom'
import measurePopper from './measurePopper.vue'

export default {
  props: ['searchOption'],
  data() {
    return {
      searchOpt: null,
      metadata: [],
      categoryOptions: [],
      conditionTemp: [], //事件指标 展示数据
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      selectedGroups: [], //分析维度 展示数据
      selectedMeasure: null,
      selectedPaging: null,
      groupkey: Symbol(), //每次增删改变key来渲染最新数据
      eventkey: 0,
      topOperators: [
        { code: 'TOP', name: 'TOP' },
        { code: 'TOP_RANGE', name: 'TOP区间' },
        { code: 'PERCENT', name: 'TOP占比' },
        { code: 'PERCENT_RANGE', name: 'TOP占比区间' },
      ],
    }
  },
  watch: {
    searchOption: {
      handler(newVal, oldVal) {},
      deep: true,
      immediate: true,
    },
  },
  components: {
    groupCom,
    filterCom,
    measurePopper,
  },
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      system: state => state.system,
    }),
  },
  async created() {
    this.searchOpt = JSON.parse(JSON.stringify(this.searchOption))
    this.metadata = this.attributeMeta
    this.categoryOptions = this.metadata.map(x => {
      return {
        code: x.code,
        name: x.name,
      }
    })
    this.selectedGroups = this.searchOpt.groups
    this.init()
  },
  methods: {
    onNumberInput(index, mode) {
      if (!this.selectedPaging.value[index]) return
      if (['TOP_RANGE'].includes(mode)) {
        this.selectedPaging.value[index] = this.selectedPaging.value[index].toString().replace(/[^\d]/g, '')
      }
    },
    checkTop() {
      if (this.selectedPaging.top) this.selectedPaging.top = this.selectedPaging.top.toString().replace(/[^0-9]+/g, '')
    },
    onTopmodeSelected() {
      this.selectedPaging.value = []
      this.selectedPaging.top = ''
    },
    categoryChange(category) {
      let item = this.metadata.filter(x => x.code == category)[0]
      item = JSON.parse(JSON.stringify(item))
      item.fixedMeasures = item.fixedMeasures || []
      let measuresOptions = item.fixedMeasures.concat(
        item.entities.filter(x => x.aggregations && x.aggregations.length > 0 && x.usages && x.usages.includes('Measure'))
      )
      if (measuresOptions.length == 0) {
        return
      }

      const fixedMeasure = measuresOptions[0]
      let showname = fixedMeasure.name
      if (fixedMeasure.aggregations && fixedMeasure.aggregations.length > 0) {
        const findAgg = fixedMeasure.aggregations[0]
        showname = fixedMeasure.name + '的' + findAgg.name
      }
      let aggregation = null
      if (fixedMeasure.aggregations && fixedMeasure.aggregations.length > 0) {
        aggregation = fixedMeasure.aggregations[0].code
      }

      let measure = {
        category: category,
        showname,
        code: fixedMeasure.code,
        dataType: fixedMeasure.dataType,
        aggregation: aggregation,
      }
      measuresOptions.forEach(x => {
        if (x.aggregations && x.aggregations.length == 0) {
          x.aggregations = null
        }
      })
      measure.measuresOptions = measuresOptions
      this.conditionTemp = [measure]
      this.eventkey++
      this.updateGroup()
      this.$emit('event-change', this.conditionTemp)
      this.$emit('changeporp', this.conditionTemp)
      this.getQuery()
    },
    changeMeasure(mea) {
      this.$set(this.conditionTemp, 0, mea)
      this.eventkey++
      this.$emit('event-change', this.conditionTemp)
      this.$emit('changeporp', this.conditionTemp)
      this.getQuery()
    },
    updateGroup() {
      this.groupkey = Symbol()
    },
    isNumber(x) {
      return !isNaN(parseFloat(x)) && isFinite(x)
    },
    getGroupsAndPaging() {
      //分析维度
      let groups = (this.$refs['groupref'] && this.$refs['groupref'].exportgroup()) || []
      // TOP 排序
      let paging = null
      if (groups.length > 0) {
        if (this.selectedPaging.mode == 'TOP') {
          paging = this.selectedPaging.top ? this.selectedPaging : null
        } else if (this.selectedPaging.mode == 'PERCENT') {
          paging = this.selectedPaging.value && this.selectedPaging.value.filter(x => this.isNumber(x)).length == 1 ? this.selectedPaging : null
        } else if (['TOP_RANGE', 'PERCENT_RANGE'].includes(this.selectedPaging.mode)) {
          paging = this.selectedPaging.value && this.selectedPaging.value.filter(x => this.isNumber(x)).length == 2 ? this.selectedPaging : null
        }
      }
      return { groups, paging }
    },
    searchClick() {
      let searchParam = this.getQuery()
      this.$emit('searchFn', searchParam)
    },
    getgroup(item) {
      this.selectedGroups = item
    },
    getQuery() {
      const measure = JSON.parse(JSON.stringify(this.conditionTemp[0]))
      let event = this.categoryOptions.filter(x => {
        return x.code == measure.category
      })[0]
      let measures = [
        {
          code: measure.code,
          text: event.name,
          dataType: measure.dataType,
          category: measure.category,
          aggregation: measure.aggregation,
        },
      ]
      let { groups, paging } = this.getGroupsAndPaging()
      let filter = this.$refs['filterref'].exportfilter()
      let searchParam = {
        category: measures[0].category,
        paging: paging,
        filter: filter,
        measures: measures,
        groups: groups,
      }
      this.searchOpt = searchParam
      return searchParam
    },

    getparamgroup() {
      let param = {}
      param.groups = this.searchOpt.groups
      param.source = 'entity'
      param.eventIds = [this.searchOpt.category]
      return param
    },
    getparamfilter() {
      let param = {}
      param.filter = this.searchOpt.filter
      param.source = 'entity'
      param.eventIds = [this.searchOpt.category]
      return param
    },
    init() {
      this.selectedPaging = this.searchOpt.paging || {
        top: '',
        direction: 'desc',
        value: [],
        mode: 'TOP',
      }
      this.selectedPaging.value ||= []
      this.selectedPaging.mode ||= 'TOP'
      let measure = JSON.parse(JSON.stringify(this.searchOpt.measures[0]))
      let item = this.metadata.filter(x => x.code == this.searchOpt.category)[0]
      item = JSON.parse(JSON.stringify(item))
      item.fixedMeasures = item.fixedMeasures || []
      let options = item.fixedMeasures.concat(
        item.entities.filter(x => x.aggregations && x.aggregations.length > 0 && x.usages && x.usages.includes('Measure'))
      )
      //第一项添加空
      const slotInput = {
        name: 'slot-input',
        code: 'slot-input',
        disabled: true,
      }
      options.unshift(slotInput)

      // 得到显示的数据 conditionTemp
      const findmea = options.find(x => x.code === measure.code)
      let showname = findmea.name
      if (findmea.aggregations && findmea.aggregations.length > 0) {
        const findAgg = findmea.aggregations[0]
        showname = findmea.name + '的' + findAgg.name
      }
      let list = {
        code: measure.code,
        showname,
        category: measure.category,
        aggregation: measure.aggregation,
        dataType: measure.dataType,
        measuresOptions: options,
      }
      this.conditionTemp.push(list)

      this.updateGroup()
      this.$emit('changeporp', this.conditionTemp)
    },
  },
}
</script>

<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 10px;
  &:nth-last-child(2) {
    .filtercontent {
      border-bottom: 0;
    }
  }
  .label {
    flex-shrink: 0;
    width: 110px;
    font-size: 14px;
    font-weight: bold;
    text-align: right;
    margin-right: 10px;
  }
  .eventbox {
    flex: 1;
    border-bottom: 1px solid #e9ecef;
    padding-bottom: 15px;
    .rowlist {
      flex: 1;
      display: flex;
      margin-bottom: 5px;
      .rowitem {
        flex: 1;
        display: flex;
        flex-wrap: wrap;
        line-height: 32px;
        > span {
          margin: 0 10px;
        }
        .colitem {
          display: flex;
          margin-bottom: 10px;
          .el-cascader {
            width: 180px;
          }
          > span {
            width: 20px;
            height: 32px;
            text-align: center;
            margin: 0 8px;
            b {
              color: #444;
              font-weight: normal;
            }
            > i {
              display: none;
              cursor: pointer;
              // color: #f56c6c;
              font-size: 16px;
            }
          }
        }
      }
    }
  }
  .groupcontent {
    border-bottom: 1px solid #e9ecef;
    padding-bottom: 10px;
    flex: 1;
  }
  .filtercontent {
    padding-left: 24px;
    flex: 1;
  }
  .pagingcontent {
    flex: 1;
    display: flex;
    padding-bottom: 10px;
    border-bottom: 1px solid #e9ecef;
    > .el-input {
      max-width: 100px;
      margin-right: 10px;
    }
    > .el-select {
      max-width: 100px;
    }
    > span {
      margin-right: 15px;
      //font-size: 10px;
    }
    .event-col {
      display: flex;
      align-items: center;
      align-content: center;
      margin-right: 10px;
      margin-bottom: 10px;

      .datatimebox {
        width: 200px;
        height: 32px;
        padding: 0 10px;
        line-height: 32px;
        border-radius: 4px;
        border: 1px solid #dcdfe6;
      }

      .el-cascader {
        width: 180px;
      }
      > span {
        margin: 0 10px;
      }
      > span.percent {
        margin-right: 0;
      }
      .done,
      .direction {
        width: 100px;
      }
      .values,
      .operator {
        width: 127px;
      }
    }
  }
}
.searchbtn {
  margin-top: 15px;
  margin-bottom: 10px;
  .el-button {
    width: 64px;
    margin-left: 120px;
    border-radius: 20px;
  }
}
.divider {
  flex: 1;
  border-bottom: 1px solid #e9ecef;
  margin: 20px 10px;
}
</style>
