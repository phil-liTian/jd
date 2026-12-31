<template>
  <div class="newsearch">
    <!-- 数据集 字段-->
    <div class="search-l">
      <searchEvent v-if="analysistype == 'behavior'" :analysistype="analysistype" :propevents="searchParam && searchParam.events" @eventchange="eventchange" />
      <searchAttributeEvent
        v-if="analysistype == 'attribute'"
        :analysistype="analysistype"
        :propevents="searchParam"
        :disabledEvent="isIframe"
        @eventchange="eventchange"
      />
      <searchField ref="fieldRef" :analysistype="analysistype" :chartoption="chartoption" />
    </div>
    <div class="search-r">
      <div class="search-r-main">
        <!-- 指标 -->
        <searchMeasure
          ref="measureRef"
          :analysistype="analysistype"
          :propevents="analysistype == 'behavior' ? searchParam && searchParam.events : searchParam"
          :propsetting="chartoption.chartSetting"
          :eventsList="eventsList"
          :propSearchParam="propSearchParam"
          @measureChange="measureChange"
        />
        <!-- 维度 -->
        <searchGroup
          ref="groupRef"
          :analysistype="analysistype"
          :propevents="analysistype == 'behavior' ? searchParam && searchParam.events : searchParam"
          :propgroups="searchParam && searchParam.groups"
          :propsetting="chartoption.chartSetting"
          :eventsList="eventsList"
          :measuresList="measuresList"
          :propSearchParam="propSearchParam"
          @groupChange="groupChange"
        />
        <!-- 排序 -->
        <searchSort
          v-if="groupsList && groupsList.length"
          ref="pagingRef"
          :measuresList="measuresList"
          :groupsList="groupsList"
          :proppaging="getPaging()"
          @ordersChange="ordersChange"
        />
        <!-- 筛选 -->
        <searchFilter
          :key="eventkey"
          ref="filterRef"
          :analysistype="analysistype"
          :propfilter="searchParam && searchParam.filter"
          :eventsList="eventsList"
          :propSearchParam="propSearchParam"
        />
      </div>
      <div class="searchbtn" v-if="system == 'bi'">
        <el-button :class="{ uncanclick: !(measuresList && measuresList.length) }" type="primary" size="small" @click="searchClick()">查询</el-button>
      </div>
    </div>
  </div>
</template>

<script>
import Vue from 'vue'
import { mapState } from 'vuex'
import _ from 'lodash'
import searchEvent from '@/componentsv3/search/searchEvent.vue'
import searchAttributeEvent from '@/componentsv3/search/searchAttributeEvent.vue'
import searchField from '@/componentsv3/search/searchField.vue'
import searchMeasure from '@/componentsv3/search/measure/searchMeasure.vue'
import searchGroup from '@/componentsv3/search/group/searchGroup.vue'
import searchSort from '@/componentsv3/search/sort/searchSort.vue'
import searchFilter from '@/componentsv3/search/filter/searchFilter.vue'
import searchJs from './searchjs'
import comV3Js from '@/components/search/com_v3'

/**
 * 有指标才可查询，查询时，从各组件获取请求参数，并获取最新设置数据 ，然后讲定义设置和图表设置组装成保存卡片的数据 settings。
 * 事件改变时，删除时将相关的指标、分组、排序、筛选条件删除
 *
 * 保存时: 1，当前选择指标的事件才有效；
 *        2，拖拽分组时，若当前拖拽属性对应的事件未选择指标，则提示 “ 当前事件添加指标后再添加分组 ”；
 *        3，新增删除指标时，分组展示优化
 */

export default {
  props: ['chartoption', 'propSearchParam', 'analysistype'],
  data() {
    return {
      searchParam: '',
      measuresList: [], //已选指标列表
      groupsList: [], //已选分组列表
      eventsList: [],
      eventkey: 1,
      cardname: '',

      debounce: _.debounce(
        () => {
          this.propGroupSetChange()
        },
        200,
        {
          trailing: true,
        }
      ),
      isIframe: false,
    }
  },
  components: {
    searchEvent,
    searchAttributeEvent,
    searchField,
    searchMeasure,
    searchGroup,
    searchSort,
    searchFilter,
  },
  watch: {
    'measuresList.length': function() {
      // 指标改变 通知标题修改
      this.$emit('measure-change', this.measuresList)
    },
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
      attributeMeta: state => state.attributeMeta,
      isInitNewName: state => state.isInitNewName,
      system: state => state.system,
    }),
  },
  async created() {
    this.isIframe = this.$route.query.isiframe
    this.searchParam = this.propSearchParam
    this.init()
  },
  destroyed() {},
  methods: {
    init() {
      if (this.searchParam) {
        // if (this.analysistype == 'behavior') {
        //   this.eventsList = this.searchParam.events.map(x => x.id || x.code)
        // } else if (this.analysistype == 'attribute') {
        //   this.eventsList = [this.searchParam.category]
        // }
      }
    },
    searchClick(item, type, newitem) {
      if (type == 'ai') {
        Vue.headers['AI-Definition'] = true
      } else {
        Vue.headers['AI-Definition'] = false
        this.Event.$emit('change-AIname', 'search')
      }
      if (item) {
        this.$emit('changeres', { param: item, isAI: true })
        return
      }
      if (!(this.measuresList && this.measuresList.length)) return
      // 查询时 获取每个组件最新定义
      // 事件指标
      const events = this.$refs['measureRef'].exportParam()
      // 分组
      const groups = (this.$refs['groupRef'] && this.$refs['groupRef'].exportParam()) || []
      // 排序
      let paging = (this.$refs['pagingRef'] && this.$refs['pagingRef'].exportParam()) || null
      // 筛选条件
      const filter = (this.$refs['filterRef'] && this.$refs['filterRef'].exportParam()) || null
      // 排序根据分组 过滤一次
      const orders = paging && paging.orders.filter(x => (x.usage == 'Group' && groups[x.index]) || x.usage !== 'Group')
      if (orders && orders.length) {
        paging.orders = orders.map(ord => {
          return {
            direction: ord.direction,
            index: ord.index,
            usage: ord.usage,
          }
        })
      } else {
        paging = null
      }
      let param = ''
      if (this.analysistype == 'behavior') {
        param = {
          contrastType: 'Current',
          events,
          filter,
          groups,
          paging,
        }
      }
      if (this.analysistype == 'attribute') {
        param = {
          category: this.eventsList[0],
          measures: events[0].measures,
          filter,
          groups,
          paging,
        }
      }

      if (newitem && newitem.contrastType) {
        param.contrastType = newitem.contrastType
      }
      if (newitem && newitem.timeRanges) {
        param.timeRanges = newitem.timeRanges
      }

      // 计算字段
      const computeFields = (this.$refs['fieldRef'] && this.$refs['fieldRef'].exportComputeFields()) || []
      if (computeFields && computeFields.length) {
        param.computeFields = computeFields.map(x => {
          return {
            name: x.name,
            eventID: x.eventID,
            code: x.code,
            formula: x.formula,
            description: x.description,
            dataType: x.dataType,
            category: x.category,
            sequence: x.sequence,
          }
        })
      }

      let propGroupSet = ''
      // if (!(this.chartoption.chartSetting && this.chartoption.chartSetting.propGroupSet)) {
      //   propGroupSet = searchJs.initNewSetting(this)
      // }
      // 根据定义获取最新 设置
      propGroupSet = searchJs.initNewSetting(this, 'search')
      this.$emit('changeres', { param, propGroupSet, isAI: type })
      this.searchParam = param
    },
    eventchange({ item, isinit }) {
      this.eventsList = item.map(x => x.id || x.code)
      this.eventkey++
      this.$emit('event-change', { item, isinit })
    },
    measureChange(item) {
      this.measuresList = item.map(x => {
        if (x.operateObj.renameValue) {
          x.name = x.operateObj.renameValue
        }
        return x
      })
      this.initEventList()
      this.debounce()
    },
    groupChange(item) {
      this.groupsList = item.map(x => {
        if (x.operateObj.renameValue) {
          x.name = x.operateObj.renameValue
        }
        return x
      })
      this.debounce()
    },
    getPaging() {
      let paging = _.cloneDeep(this.searchParam && this.searchParam.paging)
      if (!paging) return null
      const measureCodes = this.measuresList.map(x => x.code)
      const groupsCodes = this.groupsList.map(x => x.code)
      const filterorders = paging.orders
      if (!measureCodes.length) return
      filterorders.forEach(x => {
        let findfield = ''
        if (x.usage == 'Measure') {
          findfield = this.measuresList[x.index]
          if (!x.code) {
            x.code = findfield.code
          } else if (x.code != findfield.code) {
            const findfidx = this.measuresList.findIndex(m => m.code == x.code)
            x.index = findfidx
          }
        }
        if (x.usage == 'Group') {
          findfield = this.groupsList[x.index]
          if (!x.code) {
            x.code = findfield.code
          } else if (!findfield || x.code != findfield.code) {
            const findfidx = this.groupsList.findIndex(m => m.code == x.code)
            x.index = findfidx
          }
        }
      })
      paging.orders = filterorders
      return paging
    },
    ordersChange(item) {
      if (this.searchParam.paging && this.searchParam.paging.orders) {
        this.searchParam.paging.orders = item
      }
    },
    initEventList() {
      const meaEvents = comV3Js.getAllEventList({ analysistype: this.analysistype, measuresList: this.measuresList })
      this.eventsList = [...new Set([...this.eventsList, ...meaEvents])]
    },

    getBookmarkName() {
      if (this.isInitNewName || !(this.chartoption.chartSetting && this.chartoption.chartSetting.nameCN)) {
        const fieldsList = this.$refs['measureRef'].exportNameParam()
        const groupsList = (this.$refs['groupRef'] && this.$refs['groupRef'].exportParam()) || []
        this.$store.commit('setIsInitNewName', false)
        return searchJs.initBookmarkName(fieldsList, groupsList)
      } else {
        return (this.chartoption.chartSetting && this.chartoption.chartSetting.nameCN) || this.cardname
      }
    },
    getInitCardName() {
      const fieldsList = this.$refs['measureRef'].exportNameParam()
      const groupsList = (this.$refs['groupRef'] && this.$refs['groupRef'].exportParam()) || []
      this.$store.commit('setIsInitNewName', false)
      this.cardname = searchJs.initBookmarkName(fieldsList, groupsList)
      return this.cardname
    },
    propGroupSetChange() {
      if (this.measuresList && this.measuresList.length && this.chartoption.chartSetting) {
        this.$set(this.chartoption.chartSetting, 'propGroupSet', searchJs.initNewSetting(this))
        this.$emit('changeset')
      }
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
@import '@/assets/style/v3/search.scss';
@import '@/assets/style/component/group-popper.scss';
</style>

<style lang="scss" scoped>
.newsearch {
  .searchbtn {
    width: 100%;
    position: absolute;
    bottom: 0;
    background: #fff;
    box-shadow: 0px 0px 32px 0px rgba(136, 152, 170, 0.15);
    .el-button {
      margin: 10px;
      border-radius: 20px;
      width: calc(100% - 20px);
      &.uncanclick {
        background: rgba(0, 0, 0, 0.1);
        border: 1px solid rgba(0, 0, 0, 0.01);
      }
    }
  }
}
</style>
