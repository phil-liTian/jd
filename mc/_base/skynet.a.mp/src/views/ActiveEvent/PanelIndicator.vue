<template>
  <div class="eventDilog">
    <div class="event-input">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filterEventList"></el-input>
    </div>
    <div class="tabmain">
      <ul class="tab-l">
        <li class="tab-li" v-for="(tab, tabidx) in tablist" :key="tabidx" @click="checkTab(tabidx)" :class="{ active: activeIdx == tabidx }">
          {{ tab.value }}
        </li>
      </ul>
      <div class="tab-r" ref="tabRightRef">
        <div class="fields" :ref="setItemRef" :id="'tabitem' + index" v-show="item.events.length > 0" v-for="(item, index) in showindicator" :key="index">
          <div class="tit">{{ item.groupName }}</div>
          <ul>
            <li v-for="(ev, eventIdx) in item.events" @click="add(ev)" :key="eventIdx" :class="{ selected: ev.selected }">
              <h4 class="wordellipsis" :title="ev.name">{{ ev.name }}</h4>
            </li>
          </ul>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import commJS from '@/scripts/common'
import {} from '@/api/entity'

const props = defineProps<{
  conditiondata: Array<{}>
  rowindex: number
  eventTempList: Array<{}>
}>()
const emit = defineEmits(['cancelDrawer', 'submitDrawer', 'add-eventName'])

// 初始化
let tablist: any = ref([])
let showindicator: any = ref([])
let tabRightRef = ref(null)
let refList = ref([])
let activeIdx = ref(0)
let searchWords = ref('')
const ids = props.eventTempList.map((x: { id?: number }) => x.id)
const newMeta = props.conditiondata.map((x: { groupName?: string; events?: Array<{ id: number; name: string; code: string }> }) => {
  const events =
    x.events &&
    x.events.map((ev) => {
      return {
        id: ev.id,
        name: ev.name,
        code: ev.code,
        selected: ids.includes(ev.id),
      }
    })
  return {
    groupName: x.groupName,
    events: events,
  }
})
const initTabs = () => {
  showindicator.value.forEach((x: { offsetTop: number }, idx: number) => {
    const itemref: { offsetTop: number } = refList.value[idx]
    x.offsetTop = itemref.offsetTop - 50
  })
  tablist.value = showindicator.value.map((x: { groupName: string }) => {
    return {
      value: x.groupName,
    }
  })
}

const filterEventList = () => {
  refList.value = []
  let copydata = _.cloneDeep(newMeta)
  if (searchWords.value) {
    showindicator.value = copydata
      .map((x: { events: Array<{ name: string }> }) => {
        x.events = x.events.filter((evt) => {
          return commJS.matchSoftly(evt.name, searchWords.value)
        })
        return x
      })
      .filter((x: { events: Array<{}> }) => x && x.events && x.events.length)
  } else {
    showindicator.value = copydata
  }
  setTimeout(() => {
    initTabs()
  }, 20)
}
filterEventList()

const add = (item: { id: number }) => {
  const ids = props.eventTempList.map((x: { id?: number }) => x.id)
  if (ids.includes(item.id)) return
  emit('add-eventName', item)
}
const setItemRef = (el) => {
  if (el) {
    refList.value.push(el)
  }
}
const checkTab = (idx: number) => {
  activeIdx.value = idx
  document.getElementById('tabitem' + idx) && document.getElementById('tabitem' + idx).scrollIntoView()
}
const tabRightScroll = () => {
  const scrollTop = (tabRightRef.value && tabRightRef.value.scrollTop) || 0
  const findidx = showindicator.value.findIndex((x: { offsetTop: number }) => {
    return x.offsetTop > scrollTop
  })
  activeIdx.value = findidx
}

let projectName = ref('')
const fetchdebounce = _.debounce(
  () => {
    getList()
  },
  500,
  {
    trailing: true,
  }
)
const getList = () => {}
const autocompleteSelect = (item: object) => {}
const autocompletblurinputeSelect = () => {}

const cancel = () => {
  emit('cancelDrawer')
}
const submit = () => {
  emit('submitDrawer')
}

onMounted(() => {
  tabRightRef.value.addEventListener(
    'scroll',
    _.debounce(
      () => {
        tabRightScroll()
      },
      100,
      {
        trailing: true,
      }
    )
  )
})
</script>

<style lang="scss" scoped>
.eventDilog {
  font-size: 14px;
  min-height: 400px;
  max-height: 500px;
  overflow-y: auto;
  overflow-x: hidden;
  margin-right: -4px;
  padding-right: 4px;
  &::-webkit-scrollbar-thumb {
    background-color: rgba(0, 0, 0, 0.1);
  }
  .fields {
    margin-top: 10px;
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
          color: #5f99ff;
        }
        &.selected {
          color: #999;
          background: #f5f7fa;
          cursor: not-allowed;
        }
        h4 {
          font-weight: normal;
          display: inline-block;
          padding: 0 0 0 15px;
        }
      }
    }
  }
  .tit {
    line-height: 32px;
    font-size: 14px;
    color: #303133;
    border-bottom: 1px solid #dcdfe6;
    font-weight: bold;
  }
  .event-input {
    padding-left: 12px;
  }
  .tabmain {
    height: calc(100% - 32px);
    display: flex;
    margin-top: 10px;
    .tab-l {
      flex-shrink: 0;
      width: 100px;
      max-height: 450px;
      overflow-y: auto;
      background: rgb(242, 246, 252, 0.5);
      .tab-li {
        display: block;
        line-height: 40px;
        text-align: center;
        cursor: pointer;
        &.active {
          background: #fff;
          position: relative;
          color: #5f99ff;
          &::before {
            display: inline-block;
            content: '';
            width: 5px;
            height: 24px;
            border-radius: 4px;
            background: rgb(242, 246, 252, 0.5);
            position: absolute;
            left: 0;
            top: 8px;
          }
        }
        &:hover {
          color: #5f99ff;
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
}
</style>
