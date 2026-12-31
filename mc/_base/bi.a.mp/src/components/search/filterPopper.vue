<template>
  <div class="groupDilog group-popper">
    <div class="search">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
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
            v-show="tab.groupName"
          >
            {{ tab.groupName }}
          </div>
        </div>
      </div>
      <div class="tab-r" ref="tabRightRef">
        <template v-if="datasource == 'entity'">
          <div class="tabitem" v-for="(item, index) in showgroup" :key="index">
            <div class="group">
              <div class="tit" v-if="item.groupName">{{ item.groupName }}</div>
              <ul>
                <li
                  v-for="(n, nidx) in item.child"
                  @click="add(index, n)"
                  :key="nidx"
                  :class="{
                    selected:
                      (checkcodes.includes('user_tag') && n.code === 'user_tag') ||
                      (checkcodes.includes('shop_tag') && n.code === 'shop_tag') ||
                      (checkcodes.includes('usertagex_wx_groupname') && n.code === 'usertagex_wx_groupname') ||
                      (checkcodes.includes('user_medal') && n.code === 'user_medal'),
                  }"
                >
                  <span>{{ n.name }}</span>
                  <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != n.code && n.description" @click.stop="showRemarkFlag = n.code"></i>
                  <el-popover v-if="showRemarkFlag == n.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                    {{ n.description }}

                    <template #reference>
                      <i class="wenhao iconfont iconwenhao4 wehhaoicon" @mouseleave="showRemarkFlag = null" @click.stop="showRemarkFlag = null"></i>
                    </template>
                  </el-popover>
                </li>
              </ul>
            </div>
          </div>
        </template>
        <template v-else>
          <div class="tabitem" v-for="(item, index) in showgroup" :key="index">
            <div
              class="group"
              :ref="(el: any) => setRef(el, 'tabitemref' + index + '-' + gidx)"
              :id="'tabitem' + index + '-' + gidx"
              v-for="(g, gidx) in item.child"
              v-show="g.properties.length > 0"
              :key="gidx"
            >
              <div class="tit" v-if="g.groupName">{{ g.groupName }}</div>
              <ul>
                <li
                  v-for="(n, nidx) in g.properties"
                  @click="add(index, n)"
                  :key="nidx"
                  :class="{
                    selected:
                      (checkcodes.includes('user_tag') && n.code === 'user_tag') ||
                      (checkcodes.includes('shop_tag') && n.code === 'shop_tag') ||
                      (checkcodes.includes('usertagex_wx_groupname') && n.code === 'usertagex_wx_groupname') ||
                      (checkcodes.includes('user_medal') && n.code === 'user_medal'),
                  }"
                >
                  <span>{{ n.name }}</span>
                  <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != n.code && n.description" @click.stop="showRemarkFlag = n.code"></i>
                  <el-popover v-if="showRemarkFlag == n.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                    {{ n.description }}
                    <template #reference>
                      <i class="wenhao iconfont iconwenhao4 wehhaoicon" @mouseleave="showRemarkFlag = null" @click.stop="showRemarkFlag = null"></i>
                    </template>
                  </el-popover>
                </li>
              </ul>
            </div>
          </div>
        </template>
      </div>
      <!-- <div class="nodata" v-if="!(showgroup && showgroup.length)">
        <div>
          <img src="~@/assets/images/nodata-bg.png" alt />
          <span>暂无数据</span>
        </div>
      </div> -->
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import _ from 'lodash'
import { commlogicjs } from '@/components/bi_common'
import commonJs from '@/script/common'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const basicInfo = globalStore.basicInfo
const projectMalls = globalStore.projectMalls
const entityCategorys = globalStore.entityCategorys

const props = defineProps<{
  filterTemp?: any
  groupdata?: any
  rowindex?: any
  operator?: any
  datasource?: any
}>()
const emit = defineEmits(['change-filtermame'])
const filterTemp = props.filterTemp

const searchWords = ref('')
const showgroup = ref([])
const savegroupdata = ref()
const copygroup = ref()
const checkcodes = ref([])
const showRemarkFlag = ref()
const listkey = ref(0)
const activeIdx = ref('0-0')
const tabRightRef = ref(null)

// 组件 refs
const refs: any = reactive({})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}

const breakData = () => {
  if (props.datasource !== 'entity') {
    copygroup.value.forEach((x) => {
      const findEntity = x.child.find((c) => c.groupCode == 'entity')
      const findEntityidx = x.child.findIndex((c) => c.groupCode == 'entity')

      let entityArr = []
      if (findEntity && entityCategorys) {
        delete x.child[findEntityidx]
        entityCategorys.forEach((ec) => {
          const filterproperties = findEntity.properties.filter((p) => p.category === ec.code)
          if (filterproperties && filterproperties.length) {
            const item = {
              groupCode: ec.code,
              groupName: ec.name + '属性',
              properties: filterproperties,
            }
            entityArr.push(item)
          }
        })
      }
      x.child = x.child.concat(entityArr)
    })
  }
}
const initTabs = () => {
  if (props.datasource !== 'entity') {
    showgroup.value.forEach((x, idx) => {
      x.child.forEach((c, cidx) => {
        const itemref = refs['tabitemref' + idx + '-' + cidx]
        c.offsetTop = itemref.offsetTop - 50
      })
    })
  }
}
const checkTab = (itemidx, tabidx) => {
  activeIdx.value = itemidx + '-' + tabidx
  const target = document.getElementById('tabitem' + itemidx + '-' + tabidx)
  target.parentNode.parentNode.scrollTop = target.offsetTop - 70
}
const add = (idx, groupItem) => {
  if (
    (checkcodes.value.includes('user_tag') && groupItem.code === 'user_tag') ||
    (checkcodes.value.includes('shop_tag') && groupItem.code === 'shop_tag') ||
    (checkcodes.value.includes('usertagex_wx_groupname') && groupItem.code === 'usertagex_wx_groupname') ||
    (checkcodes.value.includes('user_medal') && groupItem.code === 'user_medal')
  )
    return
  let ope = props.operator.filter((x) => {
    return x.dataTypes.includes(groupItem.dataType)
  })[0].modes
  if (groupItem.dataType == 'Date') {
    groupItem.dataOperators = ope
  }
  if (groupItem.dataType == 'Geo') {
    groupItem['geoValue'] = projectMalls[0].id
  }
  groupItem['operators'] = ope[0].operators
  groupItem['mode'] = ope[0].modeCode
  groupItem['modeCode'] = ope[0].modeCode
  groupItem['operator'] = ope[0].operators[0].code
  groupItem['canAutoComplete'] = ope[0].operators[0].canAutoComplete
  groupItem['canMultiple'] = ope[0].operators[0].canMultiple
  groupItem['quantity'] = ope[0].operators[0].quantity
  groupItem['values'] = []
  groupItem['tags'] = []

  let d = JSON.parse(JSON.stringify(copygroup.value))
  let event = d[idx]
  groupItem.eventID = event.id ? event.id : null
  groupItem.showname = event.id ? event.groupName + '的' + groupItem.name : groupItem.name

  if (commlogicjs.isSameGroup(groupItem, d)) {
    groupItem.hassame = true
  }
  filterTemp[props.rowindex] = groupItem
  filterTemp[props.rowindex]['popVisible'] = false
  emit('change-filtermame', filterTemp)
}
const filtKeyup = () => {
  let copygroupval = JSON.parse(JSON.stringify(copygroup.value))
  if (searchWords.value) {
    showgroup.value = copygroupval
      .map((x) => {
        if (x.child[0].properties) {
          x.child = x.child
            .map((k) => {
              k.properties = k.properties.filter((p) => {
                return commonJs.matchSoftly(p.name, searchWords.value)
              })
              return k
            })
            .filter((k) => k.properties.length > 0)
        } else {
          x.child = x.child.filter((k) => {
            return commonJs.matchSoftly(k.name, searchWords.value)
          })
        }
        return x
      })
      .filter((x) => x.child.length > 0)
    listkey.value++
  } else {
    showgroup.value = JSON.parse(JSON.stringify(savegroupdata.value))
  }
  setTimeout(() => {
    initTabs()
  }, 1)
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
  copygroup.value = JSON.parse(JSON.stringify(props.groupdata))
  breakData()
  if (props.datasource == 'entity') {
    copygroup.value = copygroup.value.filter((x) => {
      return x.child && x.child.length > 0
    })
  } else {
    copygroup.value = copygroup.value.filter((x) => {
      x.child = x.child.filter((c) => {
        return c.properties && c.properties.length > 0
      })
      return x.child && x.child.length > 0
    })
  }
  showgroup.value = JSON.parse(JSON.stringify(copygroup.value))
  savegroupdata.value = JSON.parse(JSON.stringify(copygroup.value))
  checkcodes.value = filterTemp.map((x) => x.code)

  setTimeout(() => {
    initTabs()
  }, 50)

  if (props.datasource !== 'entity') {
    tabRightRef.value.addEventListener(
      'scroll',
      _.debounce(
        () => {
          tabRightScroll()
        },
        50,
        {
          trailing: true,
        },
      ),
    )
  }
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
      width: 120px;
      max-height: 450px;
      overflow-y: auto;
      @include theme_bg2($theme-light-2);
      .tab-l-box {
        padding-left: 0;
        margin-bottom: 10px;
      }
      h4 {
        line-height: 32px;
        padding-left: 20px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        @include theme_color2($highcolor-cheng);
      }
      .tab-l-item {
        display: block;
        line-height: 28px;
        padding-left: 20px;
        color: #999;
        cursor: pointer;
        &.active {
          @include theme_bg1($theme-light);
          position: relative;
          @include high_color1($highcolor-cheng);
          &::before {
            display: inline-block;
            content: '';
            width: 5px;
            height: 22px;
            border-radius: 4px;
            @include high_bg1($highcolor-cheng);
            position: absolute;
            left: 0px;
            top: 4px;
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
      @include theme_color2($highcolor-cheng);
      @include theme_border_color($theme-border-light);
      border-right: none !important;
      border-left: none !important;
      border-top: none !important;
      margin-bottom: 5px;
      padding-left: 5px;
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
          padding: 0 0 0 5px;
          margin: 5px 5px 5px 0;
          margin-top: 0;
          cursor: pointer;
          @include theme_color2($highcolor-cheng);
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
          &:hover {
            @include high_color1($highcolor-cheng);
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

.nodata {
  width: 100%;
  height: 100%;
  padding: 50px 0;
  text-align: center;
  display: flex;
  align-items: center;
  justify-content: center;
  img {
    display: block;
    margin: 0 auto;
    width: 80px;
  }
  span {
    display: inline-block;
    padding-left: 15px;
    font-size: 14px;
    margin-top: 5px;
    color: #adb5bd;
  }
}
</style>
