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
import metadataJs from '@/script/metadataModules/index.js'
/**
 * 查询
 */

export default {
  props: ['analysistype', 'propfilter', 'eventsList', 'propSearchParam'],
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
  watch: {},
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
    let evtlist = []
    this.eventsList.forEach(async id => {
      let fidevent = ''
      this.behaviorMeta.find(x => {
        fidevent = x.events.find(ev => ev.id === id)
        return fidevent
      })
      fidevent = await metadataJs.ensureHasDetail(fidevent, this.filterParam)
      evtlist.push(fidevent)
      if (evtlist.length == this.eventsList.length) this.eventlist = evtlist
    })
    // 只有在有 filter 数据时才获取分组数据
    if (this.filterParam.filter) {
      this.filterGroupData = comV3Js.getgroupData(this, this.filterParam, 'Filter')
      this.filterGroupData.forEach(x => {
        x.child.forEach(c => {
          c.properties = c.properties.filter(p => p.dataType != 'EVENT')
        })
      })
    }
    if (this.propSearchParam && this.propSearchParam.computeFields) {
      this.changeComputeFields(this.propSearchParam.computeFields)
    }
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
      this.filterGroupData = comV3Js.getgroupData(this, this.filterParam, 'Filter')
      this.filterGroupData.forEach(x => {
        x.child.forEach(c => {
          c.properties = c.properties.filter(p => p.dataType != 'EVENT')
        })
      })

      this.dialogFilter = true
    },
    reset() {
      this.$refs['filtermainRef'].reset()
    },
    save() {
      this.showFilterData = this.$refs['filtermainRef'].exportFilterTemp()
      this.filterminikey++
      this.dialogFilter = false
    },
    delComputeField(list) {
      const codes = list.map(x => x.code)
      if (this.showFilterData && this.showFilterData.filters) {
        this.showFilterData.filters = this.showFilterData.filters.filter(x => {
          x.filterList = x.filterList.filter(c => !c.formula || (c.formula && codes.includes(c.code)))
          return x.filterList && x.filterList.length
        })
      }
    },

    // 计算字段修改 同步筛选条件
    changeComputeFields(item) {
      if (item && item.length) {
        if (this.filterGroupData.length == 1) {
          const findItem = this.filterGroupData[0].child.find(c => this.analysistype == 'attribute' || c.groupCode == 'event')
          if (findItem) {
            findItem.properties = findItem.properties.filter(p => !p.isComputedField).concat(item)
          }
        } else {
          this.filterGroupData.forEach(x => {
            const findItem = x.child.find(c => c.groupCode == 'event')
            const findCompute = item.filter(c => c.eventID == x.id)
            if (findItem) {
              findItem.properties = findItem.properties.filter(p => !p.isComputedField).concat(findCompute)
            }
          })
        }
      }
    },

    exportParam() {
      let param = ''
      if (this.$refs['filtermainRef']) {
        param = this.$refs['filtermainRef'].exportfilter()
      } else {
        param = this.filterparam
      }
      return param
    },
  },
  mounted() {
    this.Event.$on('change-computeFields', item => {
      this.changeComputeFields(item)
    })
    this.Event.$on('del-computeField', item => {
      this.delComputeField(item)
    })
  },
  destroyed() {
    this.Event.$off('change-computeFields')
    this.Event.$off('del-computeField')
  },
}
</script>

<style lang="scss" scoped></style>
