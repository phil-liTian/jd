<template>
  <div class="path" :key="pathKey">
    <div class="rowlist" v-for="(item, index) in stepTemp" :key="index">
      <div class="index" v-text="getStepTip(index)"></div>
      <div class="role-con">
        <div>
          <el-popover popper-class="eventpopover" placement="bottom-start" width="660" trigger="click" v-model="item.events[0].popVisible" :key="index">
            <PanelIndicator
              v-if="item.events[0].popVisible"
              :allstep="stepTemp"
              :conditionTemp="item.events"
              :conditiondata="tempBehaviorMeta"
              @add-eventName="addEventName"
              :rowindex="index"
              modeType="limit"
              :key="index"
            />
            <el-input
              class="eventName"
              placeholder="请选择"
              suffix-icon="el-icon-caret-bottom"
              v-model="item.events[0].name"
              readonly
              slot="reference"
              size="small"
            >
            </el-input>
          </el-popover>
          <i v-if="stepTemp.length > 1" @click="delStep(index)" class="el-icon-close"></i>
        </div>

        <group-com :ref="'groupref' + index" :importgroup="item.importgroup" :paramgroup="item.group" :sets="setting" class="pathGroup" />
      </div>
    </div>
    <el-button v-if="stepTemp.length < setting.step && stepTemp.length <= 5" class="addbtn" type="text" size="small" @click="addStep"
      ><i class="plusicon">+</i>添加事件</el-button
    >
    <div class="rowlist pathset">
      <div class="index">路径设置：</div>
      <div class="role-con">
        <div class="initial">
          <span>将</span>
          <el-select size="small" v-model="initialVal" placeholder="请选择" @change="changeEvent">
            <el-option v-for="option in stepTemp" :key="option.events[0].id" :label="option.events[0].name" :value="option.events[0].id"></el-option>
          </el-select>
          <span>作为</span>
          <el-select size="small" v-model="directionVal" placeholder="请选择" @change="changeTemp">
            <el-option v-for="(option, didx) in directionList" :key="didx" :label="option.label" :value="option.value"></el-option>
          </el-select>
        </div>
        <filterCom :key="filterkey" ref="filter" :importfilter="initialimportfilter" :paramfilter="initialparamfilter" :settings="setting" class="pathFilter" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import groupCom from './models/groupCom2'
import filterCom from './models/filterCom2'
import PanelIndicator from './models/PanelIndicatorTemplate'
import metadataJs from '@/script/metadataModules/index.js'
export default {
  components: { PanelIndicator, groupCom, filterCom },
  props: ['tempitem'],
  data() {
    return {
      setting: null,
      tempparam: [],
      pathKey: 0,
      stepTemp: [],
      allEvents: [],
      filterkey: 0,

      initialVal: '',
      directionVal: 'start',
      directionList: [
        {
          value: 'start',
          label: '初始事件',
        },
        {
          value: 'end',
          label: '结束事件',
        },
        {
          value: 'both',
          label: '双向',
        },
      ],

      initialimportfilter: [],
      initialparamfilter: {},
    }
  },
  computed: {
    ...mapState({
      tempBehaviorMeta: state => state.tempBehaviorMeta,
    }),
  },
  created() {
    this.setting = this.tempitem.settings
    this.tempparam = this.tempitem.tempparam
    this.init()
  },
  methods: {
    async init() {
      // 初始化 根据组件的参数 组装显示的数据
      // 分为模板和 卡片2种情况 如果是模板组装参数
      if (this.setting) {
        this.tempBehaviorMeta.forEach(x => {
          this.allEvents = this.allEvents.concat(x.events)
        })

        //循环读取步骤 拿到每个步骤的数据添加到 stepTemp
        if (!this.tempparam.events || this.tempparam.events.length == 0) {
          let event = this.allEvents[0]
          event = await metadataJs.ensureHasDetail(event, { source: 'template' })
          let list1 = {
            events: [event],
            importgroup: {
              type: 'behavior',
              eventID: [event.id],
            },
            group: [],
          }
          this.stepTemp.push(list1)
        } else {
          this.tempparam.events.forEach(async x => {
            let findEvent = this.allEvents.find(ev => {
              return ev.id == x.id
            })
            findEvent = await metadataJs.ensureHasDetail(findEvent, { source: 'template' })
            let copycur = JSON.parse(JSON.stringify([findEvent]))
            let list = {
              events: copycur,
              importgroup: {
                type: 'behavior',
                eventID: [x.id],
              },
              group: x.groups,
            }
            this.stepTemp.push(list)
          })
        }
        let allIds = this.stepTemp.map(x => {
          return x.events[0].id
        })
        if (this.tempparam.initial) {
          this.initialVal = this.tempparam.initial.id
          this.directionVal = this.tempparam.initial.direction
          this.initialimportfilter = {
            type: 'behavior',
            eventID: [this.initialVal],
          }
          this.initialparamfilter = {
            id: this.initialVal,
            filter: this.tempparam.initial.filter,
          }
        } else {
          this.initialVal = allIds[0]
          this.getPathSet()
        }
      }
    },
    getPathSet(filter) {
      let allIds = this.stepTemp.map(x => {
        return x.events[0].id
      })
      this.initialimportfilter = {
        type: 'behavior',
        eventID: [this.initialVal],
      }
      if (!allIds.includes(this.initialVal)) {
        this.initialVal = allIds[0]
        this.directionVal = 'start'
      }
      this.initialparamfilter = {
        id: this.initialVal,
        filter: filter ? filter : null,
      }
      this.filterkey++
    },
    getStepTip(i) {
      let step = ''
      switch (i) {
        case 0:
          step = '一'
          break
        case 1:
          step = '二'
          break
        case 2:
          step = '三'
          break
        case 3:
          step = '四'
          break
        case 4:
          step = '五'
          break
        default:
          break
      }

      return '事件' + step + '：'
    },
    changeset() {},
    addStep() {
      let allIds = this.stepTemp.map(x => {
        return x.events[0].id
      })
      let elseEvent = this.allEvents.filter(x => {
        return !allIds.includes(x.id)
      })
      let newlist = {
        events: [elseEvent[0]],
        importgroup: {
          type: 'behavior',
          eventID: [elseEvent[0].id],
        },
        group: [],
      }
      this.stepTemp.push(newlist)
    },
    delStep(idx) {
      this.stepTemp.splice(idx, 1)
      this.getPathSet()
      this.pathKey++
    },
    // 选定事件回调 事件修改对应的分组和过滤也要同步
    addEventName(item) {
      let event = {
        ...item.event,
        popVisible: false,
      }
      let group = []
      let importfilter = {
        eventID: [item.event.id],
        type: 'behavior',
      }
      this.stepTemp[item.index].events[0] = JSON.parse(JSON.stringify(event))
      this.stepTemp[item.index].group = group
      this.stepTemp[item.index].importfilter = JSON.parse(JSON.stringify(importfilter))
      this.getPathSet()

      setTimeout(() => {
        this.$emit('temp-change', this.exportParam())
      }, 10)
    },
    changeEvent(item) {
      //切换事件 过滤掉没有的条件
      let filter = this.$refs['filter'].exportfilter()
      let curEvent = this.allEvents.find(x => {
        return x.id == item
      })
      let allProperties = []
      curEvent.propertyGroups.forEach(x => {
        const codes = x.properties.map(p => {
          return p.code
        })
        allProperties = allProperties.concat(codes)
      })
      if (filter && filter.conditions.length > 0) {
        filter.conditions = filter.conditions.filter(x => {
          return allProperties.includes(x.code)
        })
        filter = filter.conditions.length > 0 ? filter : null
      }
      this.getPathSet(filter)
    },
    changeTemp() {},
    exportParam() {
      let _this = this
      let param = {
        events: [],
      }
      this.stepTemp.forEach((x, i) => {
        let exportgroup = _this.$refs['groupref' + i][0].exportgroup()

        x.group = exportgroup
        let param_filter = {
          id: x.events[0].id,
          groups: x.group,
        }
        param.events.push(param_filter)
      })

      param.initial = {
        id: this.initialVal,
        direction: this.directionVal,
        filter: _this.$refs['filter'].exportfilter(),
      }
      return param
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.path {
  padding-bottom: 10px;
  .rowlist {
    display: flex;
    margin-bottom: 10px;
    .index {
      width: 100px;
    }
    .role-con {
      .eventName {
        width: 200px;
      }
      .el-icon-close {
        display: inline-block;
        line-height: 32px;
        font-size: 14px;
        margin-left: 10px;
        cursor: pointer;
        @include high_color1($highcolor-cheng);
      }
      .pathGroup {
        margin-top: 5px;
      }
      .pathFilter {
        margin-top: 5px;
        margin-left: 24px;
      }
      .initial {
        margin-bottom: 10px;
        > span {
          display: inline-block;
          margin-right: 10px;
        }
        > .el-select {
          margin-right: 10px;
        }
      }
    }
  }
  .pathset {
    margin-top: 10px;
  }
  .addbtn {
    font-size: 14px;
    margin-left: 100px;
  }
}
</style>
