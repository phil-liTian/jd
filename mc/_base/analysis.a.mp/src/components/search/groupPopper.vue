<template>
  <div class="groupDilog">
    <div class="search">
      <el-input v-model="searchWords" placeholder="请输入内容" @input="filtKeyup"></el-input>
    </div>
    <div class="fields" :key="listkey">
      <div class="groupitem" v-for="(item, index) in showgroup" :key="index">
        <template
          v-if="
            (item.child[0].properties && item.child[0].properties.length > 0) ||
              (item.child[1] && item.child[1].properties && item.child[1].properties.length > 0)
          "
        >
          <div class="tit">{{ item.groupName }}</div>
          <div class="group" v-for="(g, gidx) in item.child" v-show="g.properties.length" :key="gidx">
            <div class="label" v-if="g.groupName">{{ g.groupName }}：</div>
            <ul v-if="g.properties && g.properties.length > 0">
              <li v-for="(n, nidx) in g.properties" @click="choicename(index, n)" :key="nidx" :class="{ selected: n.selected }">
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
        </template>
        <template v-if="item.child.length > 0 && !item.child[0].properties">
          <div class="tit">{{ item.groupName }}</div>
          <div class="group">
            <div class="tit">{{ item.groupName }}</div>
            <ul>
              <li v-for="(g, gidx) in item.child" @click="choicename(index, g)" :key="gidx" :class="{ selected: g.selected }">
                <span>{{ g.name }}</span>
                <i class="wenhao iconfont iconwenhao4 wehhaoicon" v-if="showRemarkFlag != g.code && g.description" @click.stop="showRemarkFlag = g.code"></i>
                <el-popover v-if="showRemarkFlag == g.code" popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
                  {{ g.description }}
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
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['groupTemp', 'groupdata', 'rowindex', 'timepreset'],
  data() {
    return {
      searchWords: '',
      showgroup: null,
      savegroupdata: null,
      copygroup: null,
      showRemarkFlag: null,
      listkey: 0,
    }
  },
  created() {
    let allSelected = this.groupTemp.map(x => {
      return x.code
    })
    this.groupdata.map(x => {
      x.child.map(e => {
        if (e.properties) {
          e.properties.map(p => {
            if (allSelected.includes(p.code)) {
              const curgrp = this.groupTemp.find(t => {
                return t.code === p.code && (!t.eventID || t.eventID === x.id)
              })
              if (curgrp && curgrp.eventID) {
                p.selected = x.id === curgrp.eventID ? true : false
              } else {
                p.selected = curgrp ? true : false
              }
            } else {
              p.selected = false
            }
            return p
          })
        } else {
          if (allSelected.includes(e.code)) {
            const curgrp = this.groupTemp.find(t => {
              return t.code === e.code && (!t.eventID || t.eventID === x.id)
            })
            if (curgrp && curgrp.eventID) {
              e.selected = x.id === curgrp.eventID ? true : false
            } else {
              e.selected = curgrp ? true : false
            }
          } else {
            e.selected = false
          }
        }
        return e
      })
      return x
    })
    this.groupdata.forEach((el, i) => {
      this.$set(this.groupdata, i, el)
    })

    this.savegroupdata = JSON.parse(JSON.stringify(this.groupdata))
    this.showgroup = JSON.parse(JSON.stringify(this.groupdata))
  },
  methods: {
    choicename(idx, groupItem) {
      if (groupItem.selected) {
      } else {
        let d = JSON.parse(JSON.stringify(this.groupdata))
        let event = d[idx]
        groupItem.eventID = event.id ? event.id : null
        groupItem.showname = event.id ? event.groupName + '的' + groupItem.name : groupItem.name

        if (groupItem.dataType == 'Date') {
          let firstpreset = this.timepreset[0].modes[0]
          groupItem.mode = firstpreset.modeCode
          groupItem.preset = firstpreset.presets[1].code
        } else if (['Double', 'Int'].includes(groupItem.dataType)) {
          let firstpreset = this.timepreset[1].modes[0]
          groupItem.mode = firstpreset.modeCode
          groupItem.preset = firstpreset.presets[0].code
        } else if (['Tag', 'Medal', 'TagEx'].includes(groupItem.dataType)) {
          groupItem.tags = []
        }
        if (['Double', 'Int'].includes(groupItem.dataType)) {
          let spetimearea = [
            {
              alias: '',
              start: '-∞',
              end: 1,
            },
            {
              alias: '',
              start: 1,
              end: '+∞',
            },
          ]
          groupItem.ranges = spetimearea
        }
        if (this.$commJs2.isSameGroup(groupItem, d)) {
          groupItem.hassame = true
        }
        this.groupTemp[this.rowindex] = groupItem
        this.$emit('change-GroupName', this.groupTemp)
      }
    },
    filtKeyup() {
      this.copygroup = JSON.parse(JSON.stringify(this.groupdata))
      if (this.searchWords) {
        this.showgroup = this.copygroup.map(x => {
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
        this.showgroup = this.savegroupdata
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.groupDilog {
  font-size: 14px;
  .fields {
    max-height: 500px;
    overflow-y: scroll;
    margin-top: 10px;
    .groupitem {
      margin-bottom: 10px;
    }
    .tit {
      line-height: 32px;
      font-size: 14px;
      color: #244159;
      border-bottom: 1px solid #e8ecf6;
      margin-bottom: 5px;
      padding-left: 5px;
    }
    .group {
      display: flex;
      margin-top: 10px;
      .label {
        line-height: 34px;
      }
      ul {
        flex: 1;
        overflow: hidden;
        li {
          width: calc(33% - 10px);
          float: left;
          height: 34px;
          line-height: 34px;
          padding: 0 10px 0 5px;
          margin: 5px;
          margin-top: 0;
          cursor: pointer;
          color: #7b829e;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
          &:hover {
            @include high_color1($highcolor-cheng);
          }
          &.selected {
            color: #7b829e;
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
</style>
