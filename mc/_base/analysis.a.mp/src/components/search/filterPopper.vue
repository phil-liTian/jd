<template>
  <div class="filterDilog filter-popper">
    <div class="search">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
    </div>
    <div class="tabmain">
      <div class="tab-l">
        <div class="tab-l-box" v-for="(item, itemidx) in showgroup" :key="itemidx">
          <h4>{{ item.groupName }}</h4>
          <div class="tab-l-item" v-for="(tab, tabidx) in item.child" :key="tabidx" v-show="tab.groupName">
            <div v-if="tab.child && tab.child.length">
              {{ tab.groupName }}
              <div
                class="tab-l-item-field"
                v-for="(tab2, tabidx2) in tab.child"
                style="padding-left: 34px;"
                :class="{ active: activeIdx == itemidx + '-' + tabidx + '-' + tabidx2 }"
                @click="checkTab(itemidx, tabidx, tabidx2)"
              >
                {{ tab2.groupName }}
              </div>
            </div>
            <span v-else class="tab-l-item-field" :class="{ active: activeIdx == itemidx + '-' + tabidx }" @click="checkTab(itemidx, tabidx)">{{
              tab.groupName
            }}</span>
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
                      (checkcodes.includes('user_medal') && n.code === 'user_medal') ||
                      (checkcodes.includes('_usersegment_name') && n.code === '_usersegment_name'),
                  }"
                >
                  <span>{{ n.name }}</span>
                  <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != n.code && n.description" @click.stop="showRemarkFlag = n.code"></i>
                  <el-popover v-if="showRemarkFlag == n.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                    {{ n.description }}
                    <i
                      class="wenhao iconfont iconwenhao4 wehhaoicon"
                      slot="reference"
                      @mouseleave="showRemarkFlag = null"
                      @click.stop="showRemarkFlag = null"
                    ></i>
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
              :ref="'tabitemref' + index + '-' + gidx"
              :id="'tabitem' + index + '-' + gidx"
              v-for="(g, gidx) in item.child"
              v-show="(g.properties && g.properties.length > 0) || (g.child && g.child.length)"
              :key="gidx"
            >
              <div class="tit" v-if="g.groupName">{{ g.groupName }}</div>
              <template v-if="g.child && g.child.length">
                <div v-for="(gf, gfidx) in g.child" :id="'tabitem' + index + '-' + gidx + '-' + gfidx" style="padding-left: 14px;">
                  <div class="field-tit">{{ gf.groupName }}</div>
                  <ul>
                    <li
                      v-for="(n, nidx) in gf.properties"
                      @click="add(index, n)"
                      :key="nidx"
                      :class="{
                        selected:
                          (checkcodes.includes('user_tag') && n.code === 'user_tag') ||
                          (checkcodes.includes('shop_tag') && n.code === 'shop_tag') ||
                          (checkcodes.includes('usertagex_wx_groupname') && n.code === 'usertagex_wx_groupname') ||
                          (checkcodes.includes('user_medal') && n.code === 'user_medal') ||
                          (checkcodes.includes('_usersegment_name') && n.code === '_usersegment_name'),
                        unclick: n.isDetailData,
                      }"
                    >
                      <span>{{ n.name }}</span>
                      <i
                        class="wenhao iconfont iconwenhao4 wehhaoicon"
                        v-if="showRemarkFlag != n.code && n.description"
                        @click.stop="showRemarkFlag = n.code"
                      ></i>
                      <el-popover v-if="showRemarkFlag == n.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                        {{ n.description }}
                        <i
                          class="wenhao iconfont iconwenhao4 wehhaoicon"
                          slot="reference"
                          @mouseleave="showRemarkFlag = null"
                          @click.stop="showRemarkFlag = null"
                        ></i>
                      </el-popover>
                    </li>
                  </ul>
                </div>
              </template>
              <ul v-else style="padding-left: 14px;">
                <li
                  v-for="(n, nidx) in g.properties"
                  @click="add(index, n)"
                  :key="nidx"
                  :class="{
                    selected:
                      (checkcodes.includes('user_tag') && n.code === 'user_tag') ||
                      (checkcodes.includes('shop_tag') && n.code === 'shop_tag') ||
                      (checkcodes.includes('usertagex_wx_groupname') && n.code === 'usertagex_wx_groupname') ||
                      (checkcodes.includes('user_medal') && n.code === 'user_medal') ||
                      (checkcodes.includes('_usersegment_name') && n.code === '_usersegment_name'),
                    unclick: n.isDetailData,
                  }"
                >
                  <span>{{ n.name }}</span>
                  <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != n.code && n.description" @click.stop="showRemarkFlag = n.code"></i>
                  <el-popover v-if="showRemarkFlag == n.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                    {{ n.description }}
                    <i
                      class="wenhao iconfont iconwenhao4 wehhaoicon"
                      slot="reference"
                      @mouseleave="showRemarkFlag = null"
                      @click.stop="showRemarkFlag = null"
                    ></i>
                  </el-popover>
                </li>
              </ul>
            </div>
          </div>
        </template>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
export default {
  props: ['filterTemp', 'groupdata', 'rowindex', 'operator', 'datasource', 'isGroupLabel', 'multFilterTemp'],
  data() {
    return {
      searchWords: '',
      showgroup: null,
      savegroupdata: null,
      copygroup: null,
      checkcodes: [],
      showRemarkFlag: null,
      listkey: 0,
      activeIdx: '0-0',
      projectIDs: [],
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      projectMalls: state => state.projectMalls,
      entityCategorys: state => state.entityCategorys,
      labelMeta: state => state.labelMeta,
    }),
  },
  created() {
    this.copygroup = JSON.parse(JSON.stringify(this.groupdata))
    this.projectIDs = this.filterTemp[this.rowindex].groupProjectIDs || []
    if (this.isGroupLabel && this.projectIDs && this.projectIDs.length) {
      this.copygroup = this.initNewGroupdata()
    }
    this.breakData()
    if (this.datasource == 'entity') {
      this.copygroup = this.copygroup.filter(x => {
        return x.child && x.child.length > 0
      })
    } else {
      this.copygroup = this.copygroup.filter(x => {
        x.child = x.child.filter(c => {
          return (c.properties && c.properties.length > 0) || (c.child && c.child.length)
        })
        return x.child && x.child.length > 0
      })
    }
    this.showgroup = JSON.parse(JSON.stringify(this.copygroup))
    this.savegroupdata = JSON.parse(JSON.stringify(this.copygroup))
    this.checkcodes = this.filterTemp.map(x => x.code)
    if (this.multFilterTemp && this.multFilterTemp.length) {
      this.checkcodes = this.multFilterTemp.reduce((acc, item) => acc.concat(item.filterList), []).map(x => x.code)
    }

    setTimeout(() => {
      this.initTabs()
    }, 50)
  },
  methods: {
    breakData() {
      if (this.datasource !== 'entity') {
        this.copygroup.forEach(x => {
          const findEntity = x.child.find(c => c.groupCode == 'entity')
          const findEntityidx = x.child.findIndex(c => c.groupCode == 'entity')

          let entityArr = []
          if (findEntity && this.entityCategorys) {
            delete x.child[findEntityidx]
            this.entityCategorys.forEach(ec => {
              const filterproperties = findEntity.properties.filter(p => p.category === ec.code && p.dataType != 'EVENT')
              const fieldCategorys = [...new Set(filterproperties.filter(p => p.fieldCategory).map(p => p.fieldCategory))]
              if (filterproperties && filterproperties.length) {
                if (fieldCategorys && fieldCategorys.length) {
                  let item = {
                    groupCode: ec.code,
                    groupName: ec.name + '属性',
                    child: [],
                  }
                  fieldCategorys.forEach(fc => {
                    const fieldItem = {
                      groupCode: '',
                      groupName: fc,
                      properties: filterproperties.filter(p => p.fieldCategory == fc),
                    }
                    item.child.push(fieldItem)
                  })
                  const elseFieldItem = {
                    groupCode: '',
                    groupName: '其它',
                    properties: filterproperties.filter(p => !p.fieldCategory),
                  }
                  item.child.push(elseFieldItem)

                  entityArr.push(item)
                } else {
                  let item = {
                    groupCode: ec.code,
                    groupName: ec.name + '属性',
                    properties: filterproperties,
                  }
                  entityArr.push(item)
                }
              }
            })
          }
          x.child = x.child.concat(entityArr)
        })
      }
    },
    initTabs() {
      const _this = this
      if (this.datasource !== 'entity') {
        this.showgroup.forEach((x, idx) => {
          x.child.forEach((c, cidx) => {
            const itemref = _this.$refs['tabitemref' + idx + '-' + cidx]
            c.offsetTop = itemref[0].offsetTop - 50
          })
        })
      }
    },
    checkTab(itemidx, tabidx, tabidx2) {
      if (tabidx2 || tabidx2 === 0) {
        this.activeIdx = itemidx + '-' + tabidx + '-' + tabidx2
        const target = document.getElementById('tabitem' + itemidx + '-' + tabidx)
        const target2 = document.getElementById('tabitem' + itemidx + '-' + tabidx + '-' + tabidx2)
        target.parentNode.parentNode.scrollTop = target2.offsetTop - 70
      } else {
        this.activeIdx = itemidx + '-' + tabidx
        const target = document.getElementById('tabitem' + itemidx + '-' + tabidx)
        target.parentNode.parentNode.scrollTop = target.offsetTop - 70
      }
    },
    add(idx, groupItem) {
      if (
        (this.checkcodes.includes('user_tag') && groupItem.code === 'user_tag') ||
        (this.checkcodes.includes('shop_tag') && groupItem.code === 'shop_tag') ||
        (this.checkcodes.includes('usertagex_wx_groupname') && groupItem.code === 'usertagex_wx_groupname') ||
        (this.checkcodes.includes('user_medal') && groupItem.code === 'user_medal') ||
        (this.checkcodes.includes('_usersegment_name') && groupItem.code === '_usersegment_name')
      )
        return
      let ope = this.operator.filter(x => {
        return x.dataTypes.includes(groupItem.dataType)
      })[0].modes
      if (groupItem.dataType == 'Date') {
        groupItem.dataOperators = ope
      }
      if (groupItem.dataType == 'Geo') {
        this.$set(groupItem, 'geoValue', this.projectMalls[0].id)
      }

      this.$set(groupItem, 'operators', ope[0].operators)
      this.$set(groupItem, 'mode', ope[0].modeCode)
      this.$set(groupItem, 'modeCode', ope[0].modeCode)
      this.$set(groupItem, 'operator', ope[0].operators[0].code)
      this.$set(groupItem, 'canAutoComplete', ope[0].operators[0].canAutoComplete)
      this.$set(groupItem, 'canMultiple', ope[0].operators[0].canMultiple)
      this.$set(groupItem, 'quantity', ope[0].operators[0].quantity)
      this.$set(groupItem, 'values', [])
      this.$set(groupItem, 'tags', [])
      let d = JSON.parse(JSON.stringify(this.copygroup))
      let event = d[idx]
      groupItem.eventID = event.id ? event.id : null
      groupItem.showname = event.id ? event.groupName + '的' + groupItem.name : groupItem.name

      if (this.$commJs2.isSameGroup(groupItem, d)) {
        groupItem.hassame = true
      }

      // 集团标签
      if (this.filterTemp[this.rowindex].groupProjectIDs) {
        groupItem.groupProjectIDs = this.filterTemp[this.rowindex].groupProjectIDs
      }

      this.$set(this.filterTemp, this.rowindex, groupItem)
      this.$set(this.filterTemp[this.rowindex], 'popVisible', false)
      this.$emit('change-filtermame', this.filterTemp)
    },
    filtKeyup() {
      let copygroup = JSON.parse(JSON.stringify(this.copygroup))
      if (this.searchWords) {
        this.showgroup = copygroup.map(x => {
          if (x.child[0].properties) {
            x.child = x.child
              .map(k => {
                if (k.child) {
                  k.child = k.child.map(l => {
                    l.properties = l.properties.filter(p => {
                      return this.$commonJs.matchSoftly(p.name, this.searchWords)
                    })
                    return l
                  })
                  return k
                } else {
                  k.properties = k.properties.filter(p => {
                    return this.$commonJs.matchSoftly(p.name, this.searchWords)
                  })
                  return k
                }
              })
              .filter(k => {
                if (k.child) {
                  k.child = k.child.filter(l => l.properties.length > 0)
                  return k.child.length > 0
                } else {
                  return k.properties.length > 0
                }
              })
          } else {
            x.child = x.child
              .map(k => {
                if (k.child) {
                  k.child = k.child
                    .map(l => {
                      l.properties = l.properties.filter(p => {
                        return this.$commonJs.matchSoftly(p.name, this.searchWords)
                      })
                      return l
                    })
                    .filter(l => {
                      return l.properties.length
                    })
                  return k
                } else {
                  return k
                }
              })
              .filter(k => {
                if (k.child) {
                  return k.child.length > 0
                } else {
                  return this.$commonJs.matchSoftly(k.name, this.searchWords)
                }
              })
          }
          return x
        })
        this.listkey++
      } else {
        this.showgroup = JSON.parse(JSON.stringify(this.savegroupdata))
      }
      setTimeout(() => {
        this.initTabs()
      }, 1)
    },
    tabRightScroll(item) {
      const scrollTop = this.$refs['tabRightRef'].scrollTop
      this.showgroup.find((x, idx) => {
        if (x.child) {
          const finditem = x.child.find((c, cidx) => {
            if (c.offsetTop > scrollTop) {
              this.activeIdx = `${idx}-${cidx}`
            }
            return c.offsetTop > scrollTop
          })
          return finditem
        }
      })
    },

    initNewGroupdata() {
      const newgroup = this.copygroup.filter(x => {
        x.child = x.child.filter(c => {
          c.properties = c.properties.filter(p => {
            return !p.projectIDs || p.projectIDs.length == 0 || this.projectIDs.every(y => p.projectIDs.includes(y))
          })
          return c
        })
        return x
      })
      return newgroup
    },
  },
  mounted() {
    if (this.datasource !== 'entity') {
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
    }
  },
}
</script>
<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.unclick {
  color: #c5c5c5 !important;
  cursor: no-drop !important;
}
</style>
