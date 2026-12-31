<template>
  <div class="searchcomp">
    <div class="condition">
      <div class="label">明细类型：</div>
      <el-radio-group v-model="searchParam.target" @change="typeChange">
        <el-radio v-for="item in inquireList" :key="item.value" :label="item.value">{{ item.label }}</el-radio>
      </el-radio-group>
    </div>
    <div v-if="searchParam.target == 'EventProperty'" class="condition">
      <div class="label">事件信息：</div>
      <div class="condition-r">
        <eventinfo
          ref="eventinforef"
          v-if="searchParam.eventgroups && searchParam.events[0]"
          :key="searchParam.events[0] && searchParam.events[0].id"
          :infoparam="searchParam"
          @eventGroupChange="eventGroupChange"
        />
      </div>
    </div>
    <div class="condition" v-if="attrMeta && attrMeta.length > 0">
      <div class="label">实体信息：</div>
      <div class="condition-r">
        <userinfo :key="userinfokey" ref="userinforef" :infoparam="searchParam" :attrMeta="attrMeta" @userinfoChange="userinfoChange" />
      </div>
    </div>
    <div v-if="searchParam.target == 'EventMeasuresGroupByEntity'" class="condition">
      <div class="label">事件指标：</div>
      <div :key="grouprkey" class="condition-r">
        <eventtarget ref="eventtargetref" v-if="searchParam.eventstarget" :eventParam="searchParam" @eventTargetChange="eventTargetChange" />
      </div>
    </div>
    <div v-if="searchParam.target == 'EventMeasuresGroupByEntity'" class="condition">
      <div class="label">事件分组：</div>
      <div class="condition-r" :key="groupcomkey">
        <group-com ref="groupref" class="groupcontent" :paramgroup="getparamgroup()" :partgroupdata="partgroupdata" @getgroup="getgroup" />
      </div>
    </div>
    <div class="condition">
      <div class="label">筛选条件：</div>
      <div class="condition-r" :key="filterkey">
        <filter-com ref="filterref" class="filtercontent" :eventlist="eventlist" :paramfilter="getparamfilter()" />
      </div>
    </div>
    <div v-if="searchParam.target == 'EventMeasuresGroupByEntity'" class="condition">
      <div class="label">分组排序：</div>
      <div class="pagingcontent">
        <div class="index">TOP</div>
        <el-input v-model="paging.top" type="text" size="small" @input="checkTop"></el-input>
        <el-select v-model="paging.direction" size="small">
          <el-option value="asc" label="升序"></el-option>
          <el-option value="desc" label="降序"></el-option>
        </el-select>
      </div>
    </div>

    <!-- 事件明细 支持 “ 按同一维度统计值筛选 ” -->
    <div v-if="searchParam.target == 'EventProperty'" class="condition">
      <div class="label"></div>
      <div class="condition-r">
        <div class="checkbox" style="margin-bottom: 10px;">
          <el-checkbox v-model="checked">按同一纬度统计值筛选</el-checkbox>
          <span style="margin-left: 5px;">
            <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="600" trigger="click">
              <ul>
                <li>适用于同一维度下符合某个统计值的明细数据筛选。</li>
                <li>举例：过去7天内，同一用户 CRM 会员消费的总次数超过 10 次的用户事件明细数据筛选。</li>
              </ul>
              <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
            </el-popover>
          </span>
        </div>
        <sameGroup
          v-if="checked"
          :key="sameGroupKey"
          ref="sameGroupRef"
          :paramfilter="getparamfilter()"
          :propevent="sameEventlist()"
          :scenarioFilter="propparams.scenarioFilter || null"
          style="margin-left: 20px;"
        />
      </div>
    </div>

    <div v-if="['EventProperty', 'EventMeasuresGroupByEntity'].includes(searchParam.target) && !backupID" class="condition">
      <div class="label">选择时间：</div>
      <div class="condition-r timeflex">
        <extDatetime
          v-if="chartTime"
          :key="JSON.stringify(chartTime[0])"
          :proptimeidx="0"
          :propDate="chartTime"
          @timechange="
            item => {
              timechange(0, item)
            }
          "
        />
      </div>
    </div>
    <div v-if="backupID" class="condition">
      <div class="label">备份时间：</div>
      <div class="condition-r timeflex">
        <span>从</span>
        <el-date-picker v-model="backupTime" type="date" size="small" format="yyyy-MM-dd" value-format="yyyy-MM-dd" placeholder="选择日期" />
        <span>至昨日</span>
      </div>
    </div>
    <div class="searchbtn">
      <el-button type="primary" size="small" @click="searchClick">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import userinfo from './comps/userinfo'
import eventinfo from './comps/eventinfo'
import eventtarget from './comps/eventtarget'

import groupCom from '@/components/search/groupCom'
import filterCom from '@/components/search/filter'
import sameGroup from './comps/sameGroup'

import { inquireList, detailjs } from './detaildata'
import comJs from '@/components/search/com.js'

export default {
  name: 'searchcomp',
  props: ['propparams'],
  data() {
    return {
      searchParam: '',
      eventlist: null,
      attrMeta: [],
      allEvents: [],
      inquireList: inquireList,
      chartTime: '',
      userinfokey: 0,
      grouprkey: 0,
      groupcomkey: 0,
      partgroupdata: [],
      filterkey: 0,
      paging: null,
      eventActors: [],
      // 是否明细备份
      backupID: '',
      backupTime: '',

      // 同一纬度
      checked: false,
      sameGroupKey: 0,
    }
  },
  components: { userinfo, eventinfo, eventtarget, groupCom, filterCom, sameGroup },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
      attributeMeta: state => state.attributeMeta,
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  async created() {
    this.backupID = this.$route.query.backupID || ''
    this.backupTime = this.basicInfo.project.onlineDate
    // 获取事件中包含的实体
    this.eventActors = detailjs.getEventActors(this.behaviorMeta)

    let allEvts = []
    this.behaviorMeta.forEach(x => {
      allEvts = allEvts.concat(x.events)
    })
    this.allEvents = allEvts
    this.searchParam = this.initParams()
    this.paging = this.searchParam.paging ? this.searchParam.paging : { top: '', direction: 'desc', value: [], mode: 'TOP' }
    this.paging.value ||= []
    this.paging.mode ||= 'TOP'
    this.init()
    this.geteventlist()
  },
  methods: {
    init() {
      this.chartTime = this.searchParam && this.searchParam.timeRanges ? this.searchParam.timeRanges : null
      if (this.searchParam.target == 'EventMeasuresGroupByEntity') {
        const ids = this.searchParam.eventstarget.map(x => x.id)
        this.getGroupData(ids)
      }
    },
    getGroupData(ids) {
      const paramgroup = this.getparamgroup()
      paramgroup.source = 'behavior'
      if (this.searchParam.target == 'EventMeasuresGroupByEntity') {
        paramgroup.eventIds = ids
      }
      const groupdata = comJs.getgroupData(this, paramgroup, 'Group')
      this.partgroupdata = groupdata.map(x => {
        x.child = x.child.filter(c => c.groupCode == 'event')
        return x
      })
      this.groupcomkey++
    },
    onNumberInput(value) {
      return value.replace(/[^\d]/g, '')
    },
    onTopmodeSelected() {
      this.paging.value = []
      this.paging.top = ''
    },
    initParams() {
      const copypropparams = _.cloneDeep(this.propparams)
      const copyMeta = [...this.attributeMeta]
      const userCodes = copyMeta.map(x => x.code)
      const usergroups = copypropparams.groups.filter(x => userCodes.includes(x.category))
      const eventgroups = copypropparams.groups.filter(x => !userCodes.includes(x.category))
      const timeRanges = [
        {
          mode: 'Relative',
          relative: {
            unit: 'Day',
            defines: [
              {
                unitValue: '-14',
              },
            ],
          },
        },
      ]
      let params = {
        target: copypropparams.target,
        // category: copypropparams.category,
        usergroups,
        filter: copypropparams.filter || null,
      }
      if (copypropparams.target == 'EntityProperty') {
        this.attrMeta = copyMeta
      }
      if (copypropparams.target == 'EventProperty') {
        params['events'] = copypropparams.events || []
        params['eventgroups'] = eventgroups
        params['timeRanges'] = copypropparams.timeRanges || timeRanges
        const curevt = this.allEvents.find(x => x.id == copypropparams.events[0].id)
        this.attrMeta = copyMeta.filter(x => curevt.actors.includes(x.code))
      }
      if (copypropparams.target == 'EventMeasuresGroupByEntity') {
        params['eventstarget'] = copypropparams.events
        params['timeRanges'] = copypropparams.timeRanges || timeRanges
        // 实体 + 事件 需要过滤事件中不包含的实体
        this.attrMeta = copyMeta.filter(x => this.eventActors.includes(x.code))
        params['evententitygroups'] = eventgroups || []
        params['category'] = usergroups[0].category
      }
      if (copypropparams.paging) {
        params.paging = copypropparams.paging
      }
      if (this.backupID && params && params['timeRanges']) {
        this.backupTime = params && params['timeRanges'] && params['timeRanges'][0].relative.defines[0].value
      }

      // 是否开启同一纬度
      if (copypropparams.scenarioFilter) {
        this.checked = true
      }
      return params
    },
    getparamgroup() {
      let param = {}
      param.groups = []
      if (this.propparams.target == 'EventMeasuresGroupByEntity') {
        param.groups = this.searchParam.evententitygroups
      }
      return param
    },
    getgroup(item) {
      this.searchParam.evententitygroups = item
    },
    typeChange(item) {
      this.checked = false
      const copyMeta = [...this.attributeMeta]
      let params = {
        target: this.searchParam.target,
        // category: this.searchParam.category,
        filter: null,
      }
      const timeRanges = [
        {
          mode: 'Relative',
          relative: {
            unit: 'Day',
            defines: [
              {
                unitValue: '-14',
              },
            ],
          },
        },
      ]
      let codeparam = null
      if (item == 'EntityProperty') {
        // params.category = 'user'
        this.attrMeta = copyMeta
        codeparam = { code: 'user' }
      }
      if (item == 'EventProperty') {
        const eventopts = detailjs.initSegmentParam(this.behaviorMeta)
        params['events'] = eventopts.events
        params['eventgroups'] = eventopts.groups
        this.chartTime = timeRanges
        this.attrMeta = this.filterAttrMeta(eventopts.event.actors)
        codeparam = { code: this.attrMeta[0].code }
        // params.category = this.attrMeta[0].code
      }
      if (item == 'EventMeasuresGroupByEntity') {
        params.category = 'user'
        const eventstarget = detailjs.initTargetParam(this.behaviorMeta, params)
        params.eventstarget = eventstarget
        this.chartTime = timeRanges

        // 实体 + 事件 需要过滤事件中不包含的实体
        this.attrMeta = copyMeta.filter(x => this.eventActors.includes(x.code))
        codeparam = { code: 'user' }

        params['evententitygroups'] = []
        this.getGroupData([eventstarget[0].id])
      }
      const initparam = detailjs.initParam(copyMeta, codeparam)
      params.usergroups = initparam.groups
      this.searchParam = params
      this.geteventlist()
      this.filterkey++
      this.userinfokey++
    },
    userinfoChange(item) {
      const findChangeItem = item.find(x => !x.measures.length)
      const param = {
        code: findChangeItem.code,
      }
      let newgroups = []
      item.forEach(x => {
        if (x.measures.length) {
          x.measures.forEach(m => {
            const mea = {
              category: m.category,
              code: m.code,
              dataType: m.dataType,
            }
            newgroups.push(mea)
          })
        } else {
          const initparam = detailjs.initParam([...this.attributeMeta], param)
          newgroups = newgroups.concat(initparam.groups)
        }
      })
      this.searchParam.usergroups = newgroups

      // 切换实体 筛选相关事件 更新当前过滤条件
      this.grouprkey++
      this.filterkey++
      this.userinfokey++
    },
    eventGroupChange(item) {
      const eventopts = detailjs.initSegmentParam(this.behaviorMeta, item)
      this.searchParam.events = eventopts.events
      this.searchParam.eventgroups = eventopts.groups
      // 切换事件 实体同步更新
      this.attrMeta = this.filterAttrMeta(item[0].actors)
      const attrcodes = this.attrMeta.map(x => x.code)
      this.searchParam.usergroups = this.searchParam.usergroups.filter(x => attrcodes.includes(x.category))
      if (this.searchParam.usergroups.length === 0) {
        let codeparam = { code: this.attrMeta[0] && this.attrMeta[0].code }
        const initparam = this.attrMeta[0] && detailjs.initParam([...this.attributeMeta], codeparam)
        this.searchParam.usergroups = (initparam && initparam.groups) || []
        // this.searchParam.category = this.attrMeta[0] && this.attrMeta[0].code
      }
      // 切换事件 校验 切换事件是否包含当前过滤条件
      const curfilter = this.$refs['filterref'].exportfilter()
      this.searchParam.filter = detailjs.contrastFilter(this.behaviorMeta, this.searchParam, curfilter)
      setTimeout(() => {
        this.filterkey++
        this.userinfokey++
      }, 10)

      // 切换事件 清空同一维度统计值
      if (this.$refs['sameGroupRef']) {
        this.sameGroupKey++
        this.$refs['sameGroupRef'].eventChange()
      }
    },
    eventTargetChange(item) {
      const targetGroup = item.map(x => {
        return {
          id: x.id,
          measures: x.measures.map(m => {
            return {
              code: m.code,
              dataType: m.dataType,
              category: m.category,
              aggregation: m.aggregation,
              showname: m.showname,
            }
          }),
        }
      })
      this.searchParam.eventstarget = targetGroup
      // 切换事件 校验 切换事件是否包含当前过滤条件
      const curfilter = this.$refs['filterref'].exportfilter()
      this.searchParam.filter = detailjs.contrastFilter(this.behaviorMeta, this.searchParam, curfilter)
      const ids = targetGroup.map(x => x.id)
      this.getGroupData(ids)
      setTimeout(() => {
        this.grouprkey++
        this.filterkey++
      }, 10)
    },
    filterAttrMeta(actors) {
      return this.attributeMeta.filter(x => actors.includes(x.code))
    },
    timechange(item, value) {
      this.chartTime = [value]
    },
    searchClick() {
      const searchParam = this.exportParam()
      this.$emit('changeres', searchParam)
    },
    getparamfilter() {
      let param = {}
      if (this.searchParam.target == 'EntityProperty') {
        const category = this.searchParam.category || (this.searchParam.usergroups && this.searchParam.usergroups[0] && this.searchParam.usergroups[0].category)
        param = {
          source: 'entity',
          eventIds: category ? [category] : ['user'],
          filter: this.searchParam.filter,
        }
      }
      if (this.searchParam.target == 'EventProperty' && this.searchParam.events) {
        param = {
          source: 'behavior',
          eventIds: [this.searchParam.events[0].id],
          filter: this.searchParam.filter,
        }
      }
      if (this.searchParam.target == 'EventMeasuresGroupByEntity') {
        if (this.searchParam.eventstarget) {
          const ids = this.searchParam.eventstarget.map(x => x.id)
          param = {
            source: 'behavior',
            eventIds: ids,
            filter: this.searchParam.filter,
          }
        }
      }
      return param
    },
    sameEventlist() {
      const eventlist = this.allEvents.find(x => this.searchParam.events[0].id == x.id)
      return eventlist
    },
    geteventlist() {
      if (this.searchParam.target == 'EntityProperty') {
        this.eventlist = null
      } else {
        this.eventlist = []
      }
    },
    checkTop() {
      this.paging.top = this.paging.top.replace(/[^0-9]+/g, '')
    },

    exportParam() {
      const target = this.searchParam.target
      // 筛选条件：
      const filterparam = this.$refs['filterref'].exportfilter()
      // 用户信息：
      const userinfoparam = this.$refs['userinforef'] && this.$refs['userinforef'].exportParam()
      let usergroups = []
      if (userinfoparam && userinfoparam.length) {
        userinfoparam.forEach(x => {
          usergroups = usergroups.concat(x.groups)
        })
      }
      let paging = this.paging.top || this.paging.value.length > 0 ? this.paging : null
      let searchParam = {
        target,
        filter: filterparam,
        groups: usergroups || [],
        paging,
      }
      if (target == 'EntityProperty') {
        searchParam.category = (userinfoparam && userinfoparam[0].code) || ''
      }
      if (target == 'EventProperty') {
        // 事件信息：
        const eventinfoparam = this.$refs['eventinforef'].exportParam() || [{ groups: [] }]
        searchParam.events = [{ id: eventinfoparam[0].id }]
        searchParam.groups = searchParam.groups.concat(eventinfoparam[0].groups)
        searchParam.timeRanges = this.chartTime
      }
      if (target == 'EventMeasuresGroupByEntity') {
        // 事件指标：
        const eventtargetparam = this.$refs['eventtargetref'].exportParam()
        searchParam.events = eventtargetparam
        searchParam.timeRanges = this.chartTime
        const grouprs = this.$refs['groupref'].exportgroup()
        searchParam.groups = searchParam.groups.concat(grouprs)
      }

      // 明细数据备份 时间修改为备份时间
      if (this.backupID) {
        searchParam.timeRanges = [
          { mode: 'Relative', relative: { mode: 'FromPastDayToLast', unit: 'Day', defines: [{ value: this.backupTime }, { unitValue: -1 }] } },
        ]
      }

      // 同一纬度统计值
      if (this.checked) {
        const scenarioFilter = this.$refs['sameGroupRef'].exportParam()
        searchParam.scenarioFilter = scenarioFilter
      }

      return searchParam
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.searchcomp {
  padding-top: 20px;
  .condition {
    display: flex;
    margin-bottom: 15px;
    .label {
      flex-shrink: 0;
      width: 130px;
      font-size: 14px;
      text-align: right;
      margin-right: 10px;
      line-height: 32px;
    }
    .condition-r {
      .filtercontent {
        margin-left: 22px;
      }
      &.timeflex {
        display: flex;
        align-items: center;
        > .el-date-editor {
          margin: 0 10px;
        }
      }
    }
    .pagingcontent {
      flex: 1;
      display: flex;
      border-bottom: 1px solid #e9ecef;
      padding-bottom: 10px;
      align-items: center;
      .index {
        width: 24px;
        font-size: 14px;
        margin-right: 10px;
      }
      > .el-input {
        max-width: 100px;
        margin-right: 10px;
      }
      > .el-select {
        max-width: 100px;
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
          width: 110px;
        }
      }
    }
    ::v-deep .el-radio-group {
      .el-radio {
        line-height: 34px;
      }
    }
  }
}
</style>
