<template>
  <!--  筛选  -->
  <div class="searchItem search-filter">
    <div class="search-title">
      <h3>筛选</h3>
      <i v-if="showFilterData && showFilterData.filters.length" class="highcolor1 curpointer iconfont iconshezhi" @click="addFilter" />
    </div>
    <div v-if="showFilterData && showFilterData.filters.length" class="searchItem-data" @click="addFilter">
      <filterMini :key="filterminikey" :propsfilter="showFilterData" />
    </div>
    <div v-if="!showFilterData || !(showFilterData && showFilterData.filters.length)" class="searchItem-nodata" @click="addFilter">
      <i class="iconfont iconjia2"></i>
      <span>筛选条件</span>
    </div>

    <el-dialog class="thmemBottomMenu minw1100" title="筛选" :visible.sync="dialogFilter" width="60%">
      <filterMain
        v-show="dialogFilter"
        :key="dialogFilter"
        ref="filtermainRef"
        :analysistype="analysistype"
        :paramfilter="filterParam"
        :eventlist="eventlist"
        :filterGroupData="filterGroupData"
        :showFilterList="showFilterData"
      />
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="dialogFilter = false">取 消</el-button>
        <el-button class="cancel" size="small" @click="reset">重 置</el-button>
        <el-button type="primary" size="small" @click="save">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterMain from './filterMain.vue'
import filterMini from './filterMini.vue'
import comV3Js from '@/components/search/com_v3'
import filterJS from './filter'
import searchJs from '../searchjs'
/**
 * 查询
 */

export default {
  props: ['analysistype', 'propfilter', 'eventsList', 'measuresList'],
  data() {
    return {
      filterparam: null,
      showFilterData: '',
      filterminikey: 1,
      dialogFilter: false,
      filterParam: '',
      eventlist: [],
      filterGroupData: [],
    }
  },
  components: { filterMain, filterMini },
  watch: {
    // 指标修改后触发 如果分组是公用的，则正常显示，如果不是公用的，则加事件名前缀，且为所有符合的事件各加分组
    'measuresList.length': function() {
      this.filterParam = {
        source: this.analysistype,
        eventIds: this.eventsList,
        filter: this.filterparam,
      }
      this.filterGroupData = comV3Js.getgroupData(this, this.filterParam, 'Filter')
      setTimeout(() => {
        this.initNewFilter()
      }, 100)
    },
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
      operator: state => state.operator,
    }),
  },
  async created() {
    if (this.propfilter && !this.propfilter.filters && this.propfilter.conditions) {
      this.filterparam = {
        operator: 'and',
        filters: [this.propfilter],
      }
    } else {
      this.filterparam = this.propfilter
    }
    this.filterParam = {
      source: this.analysistype,
      eventIds: this.eventsList,
      filter: this.filterparam,
    }

    this.eventlist = this.eventsList.map(id => {
      let fidevent = ''
      this.behaviorMeta.find(x => {
        fidevent = x.events.find(ev => ev.id === id)
        return fidevent
      })
      if (fidevent) return fidevent
    })
    this.filterGroupData = comV3Js.getgroupData(this, this.filterParam, 'Filter')
    this.filterGroupData.forEach(x => {
      x.child.forEach(c => {
        c.properties = c.properties.filter(p => p.dataType != 'EVENT')
      })
    })
    setTimeout(() => {
      this.init()
    }, 100)
  },
  methods: {
    init() {
      if (this.filterparam) {
        this.showFilterData = filterJS.recompileFilter(this, this.filterparam)
      }
    },
    addFilter() {
      if (!this.eventsList.length) {
        this.$message.error('请选择数据集')
        return
      }
      this.dialogFilter = true
    },
    reset() {
      this.$refs['filtermainRef'].reset()
    },
    initNewFilter() {
      const neweventlist = this.eventsList
        .map(x => x)
        .map(x => {
          const findevt = this.measuresList.find(m => m.id == x)
          return {
            id: x,
            eventname: findevt && findevt.eventname,
          }
        })
      if (this.showFilterData) {
        this.showFilterData = searchJs.checkFilter(this.showFilterData, this.filterGroupData, neweventlist)
      }
    },
    save() {
      this.showFilterData = this.$refs['filtermainRef'].exportFilterTemp()
      this.filterminikey++
      this.dialogFilter = false
    },

    exportParam() {
      let param = ''
      if (this.$refs['filtermainRef']) {
        param = this.$refs['filtermainRef'].exportfilter()
      } else {
        // param = this.filterparam
        param = filterJS.exportfilter(this.showFilterData)
      }
      return param
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
