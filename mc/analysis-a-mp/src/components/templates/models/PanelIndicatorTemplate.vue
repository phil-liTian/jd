<template>
  <div class="eventDilog">
    <div class="event-input">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
    </div>
    <div class="tabmain">
      <ul class="tab-l">
        <li class="tab-li" v-for="(tab, tabidx) in tablist" :key="tabidx" @click="checkTab(tabidx)" :class="{ active: activeIdx == tabidx }">
          {{ tab.value }}
        </li>
      </ul>
      <div class="tab-r" ref="tabRightRef">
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
// 事件选择组件 （根据参数 modeType: limit/unlimit 有两种用法：
// 第一种，一个事件只能选一次，选了就禁止再选
// 第二种，一个事件不限制选择次数，
export default {
  props: ['allstep', 'conditionTemp', 'conditiondata', 'rowindex', 'modeType', 'metatype'],
  data() {
    return {
      searchWords: '',
      showindicator: null,
      copydata: null,
      showRemarkFlag: null,
      copyMeta: [],
      tablist: [],
      activeIdx: 0,
    }
  },
  created() {
    let allSelected = []
    if (this.modeType == 'limit') {
      this.allstep.forEach(x => {
        x.events.forEach(ev => {
          allSelected.push(ev.id)
        })
      })
    } else {
      allSelected = this.conditionTemp.map(x => {
        return x.id
      })
    }

    this.copyMeta = this.conditiondata.map(x => {
      const events = x.events.map(e => {
        return {
          id: e.id,
          name: e.name,
          code: e.code,
          selected: allSelected.includes(e.id),
        }
      })
      return {
        groupName: x.groupName,
        events,
      }
    })
    this.showindicator = _.cloneDeep(this.copyMeta)
    setTimeout(() => {
      this.initTabs()
    }, 1)
  },
  methods: {
    async add(ev) {
      if (ev.selected) {
      } else {
        let newev = await metadataJs.ensureHasDetail(ev, { source: this.metatype || 'template' })
        newev.popVisible = false
        let emitEvent = {
          index: this.rowindex,
          event: newev,
        }
        let copyemitEvent = JSON.parse(JSON.stringify(emitEvent))
        this.$emit('add-eventName', copyemitEvent)
        ev.popVisible = false
      }
    },
    filtKeyup() {
      const copydata = JSON.parse(JSON.stringify(this.copyMeta))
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
    },
    initTabs() {
      const _this = this
      this.showindicator.forEach((x, idx) => {
        const itemref = _this.$refs['tabitemref' + idx]
        x.offsetTop = itemref[0] && itemref[0].offsetTop - 60
      })
      this.tablist = this.showindicator.map(x => {
        return {
          value: x.groupName,
        }
      })
    },
    checkTab(idx) {
      this.activeIdx = idx
      document.getElementById('tabitem' + idx).scrollIntoView()
    },
    tabRightScroll(item) {
      const scrollTop = this.$refs['tabRightRef'].scrollTop
      const findidx = this.showindicator.findIndex((x, idx) => {
        if (idx > 0 && idx < this.showindicator.length - 2) {
          const lasthalfH = this.showindicator[idx + 1].offsetTop - this.showindicator[idx].offsetTop
          return x.offsetTop + lasthalfH * 0.5 > scrollTop
        } else {
          return x.offsetTop > scrollTop
        }
      })

      this.activeIdx = findidx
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
.eventDilog {
  font-size: 14px;
  max-height: 500px;
  .tit {
    line-height: 32px;
    font-size: 14px;
    color: #303133;
    border-bottom: 1px solid #dcdfe6;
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
        color: #999;
        margin: 4px;
        display: flex;
        align-items: center;
        &:hover {
          @include high_color1($highcolor-cheng);
        }
        &.selected {
          color: #999;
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
  }
}
</style>
