<template>
  <div class="eventDilog">
    <div class="event-input">
      <el-input v-model="searchWords" clearable placeholder="请输入内容" @input="filtKeyup" />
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
              <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != ev.id && ev.description" @click.stop="showRemarkFlag = ev.id" />
              <el-popover v-if="showRemarkFlag == ev.id" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                {{ ev.description }}
                <i class="wenhao iconfont iconwenhao4 wehhaoicon" slot="reference" @mouseleave="showRemarkFlag = null" @click.stop="showRemarkFlag = null" />
              </el-popover>
            </li>
          </ul>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import searchJs from './searchjs'

export default {
  props: ['conditionTemp', 'conditiondata', 'rowindex'],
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
  computed: {
    ...mapState({
      entityCategorys: state => state.entityCategorys,
    }),
  },
  created() {
    const newMeta = this.conditiondata.map(x => {
      const events = x.events.map(ev => {
        return {
          id: ev.id,
          name: ev.name,
          code: ev.code,
          description: ev.description,
        }
      })
      return {
        groupName: x.groupName,
        events: events,
      }
    })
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
  },
  methods: {
    async add(item) {
      if (item.selected) return
      const newlist = await searchJs.addEvent(this.conditiondata, item.id, 'behavior')
      this.conditionTemp.push(newlist)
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
        if (!itemref || !itemref[0]) return
        x.offsetTop = itemref[0].offsetTop - 50
        x.offsetHeight = itemref[0].offsetHeight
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
    setTimeout(() => {
      this.initTabs()
    }, 1)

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
