<template>
  <div class="eventDilog">
    <div class="event-input">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
    </div>
    <div class="tabmain">
      <ul class="tab-l">
        <li class="tab-li" v-for="(tab, tabidx) in showindicator" :key="tabidx" @click="checkTab(tabidx)" :class="{ active: activeIdx == tabidx }">
          {{ tab.groupName }}
        </li>
      </ul>
      <div
        class="tab-r"
        ref="tabRightRef"
        :key="tabkey"
        :style="{
          'padding-bottom': showindicator[showindicator.length - 1] ? 440 - showindicator[showindicator.length - 1].offsetHeight : 440 + 'px',
        }"
      >
        <div
          class="fields"
          :ref="'tabitemref' + index"
          :id="'tabitem' + index"
          v-show="item.events.length > 0"
          v-for="(item, index) in showindicator"
          :key="index"
        >
          <div class="tit">{{ item.groupName }}</div>
          <ul>
            <li v-for="(ev, eventIdx) in item.events" @click="add(ev)" :key="eventIdx" :class="{ selected: ev.selected }">
              <h4 class="wordellipsis" :title="ev.name">{{ ev.name }}</h4>
              <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != ev.id && ev.description" @click.stop="showRemarkFlag = ev.id"></i>
              <el-popover v-if="showRemarkFlag == ev.id" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                {{ ev.description }}
                <i class="wenhao iconfont iconwenhao4 wehhaoicon" slot="reference" @mouseleave="showRemarkFlag = null" @click.stop="showRemarkFlag = null"></i>
              </el-popover>
            </li>
          </ul>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import metadataJs from '@/script/metadataModules/index.js'
export default {
  props: ['source', 'conditionTemp', 'conditiondata', 'rowindex', 'groupProjectIDs'],
  data() {
    return {
      searchWords: '',
      showindicator: null,
      addcardvisible: false,
      showRemarkFlag: null,
      copyConditiondata: [],
      tablist: [],
      tabkey: 0,
      activeIdx: 0,
      isCheck: false,
    }
  },
  created() {
    const newMeta = this.conditiondata
      .map(x => {
        let events = x.events.map(ev => {
          return {
            actors: ev.actors,
            id: ev.id,
            name: ev.name,
            code: ev.code,
            description: ev.description,
            fixedMeasures: ev.fixedMeasures,
            propertyGroups: ev.propertyGroups,
            projectIDs: ev.projectIDs,
          }
        })
        if (this.groupProjectIDs && this.groupProjectIDs.length > 0) {
          events = events.filter(ev => {
            return !ev.projectIDs || ev.projectIDs.length == 0 || this.groupProjectIDs.every(y => ev.projectIDs.includes(y))
          })
        }
        return {
          groupName: x.groupName,
          events: events,
        }
      })
      .filter(x => x.events.length)
    this.copyConditiondata = _.cloneDeep(newMeta)
    let allSelected = this.conditionTemp.map(x => {
      return x.id
    })
    this.copyConditiondata.map(x => {
      x.events.map(e => {
        if (allSelected.includes(e.id)) {
          e.selected = true
        } else {
          e.selected = false
        }
        return e
      })
      return x
    })
    this.copyConditiondata.forEach((el, i) => {
      this.$set(this.copyConditiondata, i, el)
    })
    this.showindicator = _.cloneDeep(this.copyConditiondata)
    setTimeout(() => {
      this.initTabs()
    }, 1)
  },
  methods: {
    async add(item) {
      if (item.selected) return
      let ev = ''
      this.copyConditiondata.find(x => {
        ev = x.events.find(ev => ev.id == item.id)
        return ev
      })
      ev = await metadataJs.ensureHasDetail(ev, { source: this.source || 'behavior' })

      let rowoptions = ev.fixedMeasures || []

      if (ev.targetMeasures) {
        const tgt = [
          {
            code: 'targetmeasure',
            name: '',
            showname: '经营目标值',
            aggregations: ev.targetMeasures,
          },
        ]
        rowoptions = rowoptions.concat(tgt)
      }

      let firsteventgroup = ev.propertyGroups.filter(p => {
        return p.groupCode == 'event'
      })[0]
      let groupProp = (firsteventgroup && firsteventgroup.properties.filter(x => x.usages && x.usages.includes('Measure'))) || []
      rowoptions = rowoptions.length > 0 ? rowoptions.concat(groupProp) : groupProp

      let firstentitygroup = ev.propertyGroups.filter(p => {
        return p.groupCode == 'entity'
      })[0]
      let entityProp = (firstentitygroup && firstentitygroup.properties.filter(x => x.usages && x.usages.includes('Measure'))) || []
      rowoptions = rowoptions.concat(entityProp)

      let fixedMeasure = rowoptions[0]
      const aggregations = fixedMeasure && fixedMeasure.aggregations

      let showname = fixedMeasure && fixedMeasure.name
      if (aggregations && aggregations[0]) {
        const findAgg = aggregations[0]
        showname = showname + '的' + findAgg.name
      }
      let newlist = {
        id: ev.id,
        name: ev.name,
        actors: ev.actors,
        measures: [
          {
            code: fixedMeasure && fixedMeasure.code,
            showname,
            dataType: fixedMeasure && fixedMeasure.dataType,
            category: fixedMeasure && fixedMeasure.category,
            aggregation: aggregations && aggregations[0] && aggregations[0].code,
          },
        ],
        options: rowoptions,
        propertyGroups: ev.propertyGroups,
        popVisible: false,
      }
      this.$set(this.conditionTemp, this.rowindex, newlist)
      this.$emit('add-eventName', this.conditionTemp)
    },
    filtKeyup() {
      let copydata = _.cloneDeep(this.copyConditiondata)
      if (this.searchWords) {
        this.showindicator = copydata.filter(x => {
          x.events = x.events.filter(k => {
            return this.$commonJs.matchSoftly(k.name, this.searchWords)
          })
          return x.events.length > 0
        })
      } else {
        this.showindicator = copydata
      }
      setTimeout(() => {
        this.initTabs()
      }, 1)
    },
    initTabs() {
      const _this = this
      this.showindicator.forEach((x, idx) => {
        const itemref = _this.$refs['tabitemref' + idx]
        x.offsetTop = itemref[0] && itemref[0].offsetTop - 50
        x.offsetHeight = itemref[0] && itemref[0].offsetHeight
      })
      this.tablist = this.showindicator.map(x => {
        return {
          value: x.groupName,
        }
      })
      this.tabkey++
    },
    checkTab(idx) {
      this.isCheck = false
      this.activeIdx = idx
      this.isCheck = true
      document.getElementById('tabitem' + idx).scrollIntoView()
    },
    tabRightScroll(item) {
      const scrollTop = this.$refs['tabRightRef'].scrollTop
      const findidx = this.showindicator.findIndex((x, idx) => {
        return x.offsetTop > scrollTop
      })
      if (!this.isCheck) {
        this.activeIdx = findidx
      }
      this.isCheck = false
    },
  },
  mounted() {
    this.$refs['tabRightRef'].addEventListener(
      'scroll',
      _.debounce(
        () => {
          this.tabRightScroll()
        },
        50,
        {
          trailing: true,
        }
      )
    )
  },
}
</script>
<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.eventDilog {
  font-size: 14px;
  max-height: 500px;
  margin-right: -4px;
  padding-right: 4px;
  &::-webkit-scrollbar-thumb {
    background-color: rgba(0, 0, 0, 0.1);
  }
  .tit {
    line-height: 32px;
    font-size: 14px;
    color: #244159;
    border-bottom: 1px solid #e8ecf6;
    margin-bottom: 5px;
    padding-left: 5px;
  }
  .fields {
    margin-bottom: 10px;
    ul {
      margin-left: -4px;
      margin-right: -4px;
      overflow: hidden;
      li {
        width: calc(33% - 20px);
        float: left;
        height: 28px;
        line-height: 28px;
        cursor: pointer;
        color: #7b829e;
        margin: 4px;
        display: flex;
        align-items: center;
        &:hover {
          @include high_color1($highcolor-cheng);
        }
        &.selected {
          color: #7b829e;
          background: #f5f7fa;
          cursor: not-allowed;
        }
        h4 {
          font-weight: normal;
          display: inline-block;
          padding: 0 0 0 5px;
        }
      }
    }
  }
  .event-input {
    padding-left: 12px;
  }
  .tabmain {
    display: flex;
    margin-top: 10px;
    .tab-l {
      flex-shrink: 0;
      width: 120px;
      max-height: 450px;
      overflow-y: auto;
      background: rgb(242, 246, 252, 0.5);
      .tab-li {
        display: block;
        line-height: 36px;
        text-align: left;
        padding-left: 20px;
        cursor: pointer;
        &.active {
          background: #fff;
          position: relative;
          @include high_color1($highcolor-cheng);
          &::before {
            display: inline-block;
            content: '';
            width: 5px;
            height: 24px;
            border-radius: 4px;
            @include high_bg1($highcolor-cheng);
            position: absolute;
            left: 0;
            top: 8px;
          }
        }
        &:hover {
          @include high_color1($highcolor-cheng);
        }
      }
    }
    .tab-r {
      flex: 1;
      margin-left: 20px;
      max-height: 450px;
      overflow-y: auto;
      overflow-x: hidden;
      padding-bottom: 20px;
    }
  }
}
</style>
