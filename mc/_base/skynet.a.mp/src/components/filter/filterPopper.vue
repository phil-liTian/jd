<template>
  <div class="groupDilog group-popper">
    <div class="search">
      <el-input v-model="keywords" placeholder="请输入内容" @input="filtKeyup"></el-input>
    </div>
    <div class="tabmain">
      <div class="tab-l">
        <div class="tab-l-box" v-for="(item, itemidx) in showgroup" :key="itemidx">
          <h4>{{ item.groupName }}</h4>
          <div
            class="tab-l-item"
            v-for="(tab, tabidx) in item.child"
            :key="tabidx"
            @click="checkTab(itemidx, tabidx)"
            :class="{ active: activeIdx == itemidx + '-' + tabidx }"
            v-show="tab.groupName">
            {{ tab.groupName }}
          </div>
        </div>
      </div>
      <div class="tab-r" ref="tabRightRef">
        <div class="tabitem" v-for="(item, index) in showgroup" :key="index">
          <div
            class="group"
            :ref="(el) => setTableitemRef(el, index, gidx)"
            :id="'tabitem' + index + '-' + gidx"
            v-for="(g, gidx) in item.child"
            v-show="g.properties.length > 0"
            :key="gidx">
            <div class="tit" v-if="g.groupName">{{ g.groupName }}</div>
            <ul>
              <li v-for="(n, nidx) in g.properties" @click="add(index, n)" :key="nidx">
                <span>{{ n.name }}</span>
              </li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import commJS from '@/scripts/common'

const props = defineProps<{
  groupdata: Array<{}>
  rowindex: number
  filterTemp: Array<{}>
  operator: Array<{}>
}>()
const emit = defineEmits(['change-filtermame'])

let tabRightRef = ref(null)
let refList: any = ref([])
const setTableitemRef = (el: any, idx: number, rowidx: number) => {
  if (el) {
    refList.value[idx + '-' + rowidx] = el
  }
}
// 初始数据
let showgroup = ref([])
let activeIdx = ref('0-0')
let copygroup = _.cloneDeep(props.groupdata).filter((x) => {
  x.child = x.child.filter((c) => {
    return c.properties && c.properties.length > 0
  })
  return x.child && x.child.length > 0
})
showgroup.value = _.cloneDeep(copygroup)

setTimeout(() => {
  showgroup.value.forEach((x: any, idx: number) => {
    x.child.forEach((c: any, cidx: number) => {
      const itemref = refList.value[idx + '-' + cidx]
      c.offsetTop = itemref.offsetTop - 50
    })
  })
}, 50)
// 筛选
let keywords = ref('')
const filtKeyup = () => {
  const copydata = _.cloneDeep(copygroup)
  if (keywords.value) {
    showgroup.value = copydata.map((x) => {
      if (x.child[0].properties) {
        x.child = x.child.map((k) => {
          k.properties = k.properties.filter((p) => {
            return commJS.matchSoftly(p.name, keywords.value)
          })
          return k
        })
      } else {
        x.child = x.child.filter((k) => {
          return commJS.matchSoftly(k.name, keywords.value)
        })
      }
      return x
    })
  } else {
    showgroup.value = copydata
  }
}
const checkTab = (itemidx: number, tabidx: number) => {
  activeIdx.value = itemidx + '-' + tabidx
  const target = document.getElementById('tabitem' + itemidx + '-' + tabidx)
  target.parentNode.parentNode.scrollTop = target.offsetTop - 70
}
// 确定
const add = (idx, item) => {
  let findope = props.operator.filter((x) => {
    return x.dataTypes.includes(item.dataType)
  })[0]
  if (!findope) {
    ElMessage.error('没有当前字段类型')
    return
  }
  const ope = findope.modes
  if (item.dataType == 'Date') {
    item.dataOperators = ope
  }
  item['operators'] = ope[0].operators
  item['mode'] = ope[0].modeCode
  item['modeCode'] = ope[0].modeCode
  item['operator'] = ope[0].operators[0].code
  item['canAutoComplete'] = ope[0].operators[0].canAutoComplete
  item['canMultiple'] = ope[0].operators[0].canMultiple
  item['quantity'] = ope[0].operators[0].quantity
  item['values'] = []
  item['tags'] = []
  item['popVisible'] = false
  item['showname'] = item.name
  const newFilterTemp = props.filterTemp
  newFilterTemp[props.rowindex] = item
  emit('change-filtermame', newFilterTemp)
}
const tabRightScroll = (item) => {
  const scrollTop = tabRightRef.value.scrollTop
  showgroup.value.find((x, idx) => {
    if (x.child) {
      const finditem = x.child.find((c, cidx) => {
        if (c.offsetTop > scrollTop) {
          activeIdx.value = `${idx}-${cidx}`
        }
        return c.offsetTop > scrollTop
      })
      return finditem
    }
  })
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
.group-popper.groupDilog {
  font-size: 14px;
  .search {
    padding-left: 12px;
  }
  .tabmain {
    display: flex;
    margin-top: 10px;
    .tab-l {
      flex-shrink: 0;
      width: 100px;
      max-height: 450px;
      overflow-y: auto;
      background: rgb(242, 246, 252, 0.5);
      .tab-l-box {
        padding-left: 10px;
        margin-bottom: 5px;
      }
      h4 {
        line-height: 32px;
      }
      .tab-l-item {
        display: block;
        line-height: 28px;
        padding-left: 10px;
        cursor: pointer;
        &.active {
          background: #fff;
          position: relative;
          color: #5f99ff;
          &::before {
            display: inline-block;
            content: '';
            width: 5px;
            height: 22px;
            border-radius: 4px;
            background: #f5f7fa;
            position: absolute;
            left: -5px;
            top: 4px;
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
  .tabmain {
    max-height: 500px;
    overflow-y: scroll;
    margin-top: 10px;
    .tabitem {
      margin-bottom: 10px;
    }
    .tit {
      line-height: 32px;
      font-size: 14px;
      color: #303133;
      border-bottom: 1px solid #dcdfe6;
      font-weight: bold;
      margin-bottom: 5px;
    }
    .group {
      // display: flex;
      margin-top: 5px;
      .label {
        line-height: 32px;
      }
      ul {
        margin-top: 10px;
        overflow: hidden;
        li {
          width: calc(33% - 10px);
          float: left;
          height: 32px;
          line-height: 32px;
          padding: 0 10px 0 5px;
          margin: 5px 5px 5px 0;
          margin-top: 0;
          cursor: pointer;
          color: #999;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
          &:hover {
            color: #5f99ff;
          }
          &.selected {
            color: #999;
            background: #f5f7fa;
            cursor: not-allowed;
          }
          > span {
            display: inline-block;
            height: 100%;
          }
        }
      }
    }
  }
}
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
</style>
