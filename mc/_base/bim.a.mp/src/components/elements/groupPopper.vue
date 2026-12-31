<template>
  <div class="groupDilog">
    <div class="search">
      <el-input v-model="searchWords" placeholder="请输入内容" @keyup.native="filtKeyup" />
    </div>
    <div :key="listkey" class="fields">
      <div v-for="(item, index) in showgroup" :key="index" class="groupitem">
        <div class="tit">{{ item.groupName }}</div>
        <div v-for="(g, gidx) in item.child" v-show="g.properties.length > 0" :key="gidx" class="group">
          <div v-if="g.groupName" class="label">{{ g.groupName }}：</div>
          <ul>
            <li v-for="(n, nidx) in g.properties" :key="nidx" :class="{ selected: n.selected }" @click.stop="choicename(index, n)">
              {{ n.name }}
            </li>
          </ul>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    groupshowdata: {
      type: Array,
      default: function() {
        return []
      },
    },
    groupdata: {
      type: Array,
      default: function() {
        return []
      },
    },
    rowindex: {
      type: Number,
      default: function() {
        return 0
      },
    },
  },
  data() {
    return {
      searchWords: '',
      showgroup: null,
      copygroup: null,

      listkey: 0,
    }
  },
  created() {
    let allSelected = this.groupshowdata.map(x => {
      return x.code
    })
    this.groupdata.map(x => {
      x.child.map(e => {
        e.properties.map(p => {
          if (allSelected.includes(p.code)) {
            p.selected = true
          } else {
            p.selected = false
          }
          return p
        })
        return e
      })
      return x
    })
    this.groupdata.forEach((el, i) => {
      this.$set(this.groupdata, i, el)
    })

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
        groupItem.mode = groupItem.dataType
        this.groupshowdata.push(groupItem)
        this.$emit('change-GroupName', this.groupshowdata)
      }
    },
    filtKeyup() {
      this.copygroup = JSON.parse(JSON.stringify(this.groupdata))
      if (this.searchWords) {
        this.showgroup = this.copygroup.map(x => {
          x.child = x.child.map(k => {
            k.properties = k.properties.filter(p => {
              return p.name.includes(this.searchWords)
            })
            return k
          })
          return x
        })
        this.listkey++
      } else {
        this.showgroup = JSON.parse(JSON.stringify(this.groupdata))
      }
    },
  },
}
</script>
<style lang="scss" scoped>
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
      color: #303133;
      border-bottom: 1px solid #dcdfe6;
      font-weight: bold;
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
          line-height: 34px;
          padding: 0 10px 0 5px;
          margin: 5px;
          margin-top: 0;
          cursor: pointer;
          color: #999;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
          &:hover {
            color: #66b1ff;
          }
          &.selected {
            color: #999;
            background: #f5f7fa;
            cursor: not-allowed;
          }
        }
      }
    }
  }
}
</style>
