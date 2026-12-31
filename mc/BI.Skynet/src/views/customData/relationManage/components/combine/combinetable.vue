<template>
  <div class="combine-table">
    <div class="list-head">
      <ul>
        <li>卡片ID</li>
        <li>分组/指标名称</li>
        <!-- <li>显示格式</li> -->
        <li>是否隐藏</li>
        <li>操作</li>
      </ul>
    </div>
    <div id="list" class="list">
      <ul v-for="(item, index) in list" :key="item.index">
        <li>{{ item.bookmarkID || '' }}</li>
        <li v-if="item.columnType == 'Expression'">
          <extAdvFourope
            :ref="'fourope' + index"
            :conditiondata="conditionData"
            :expression="item.expression"
            @change-row="(v) => updateExpression(index, v)"></extAdvFourope>
        </li>
        <li v-else>{{ item.title }}</li>
        <li>
          <el-select v-model="item.isHidden" @change="(item) => changeHidden(item, index)" size="small">
            <el-option label="显示" :value="false"></el-option>
            <el-option label="隐藏" :value="true"></el-option>
          </el-select>
        </li>
        <li>
          <span class="el-icon-rank"></span>
          <span v-if="item.columnType == 'Expression'" class="el-icon-close" @click="delFouropeRow(index)"></span>
        </li>
      </ul>
    </div>
    <el-button class="addbtn" round type="text" @click="addCustomEventRow" size="small"><i class="plusicon">+</i>新增自定义指标</el-button>
  </div>
</template>

<script>
import { extAdvFourope } from '@mcmidend/bi-common-v3'
import Sortable from 'sortablejs'
export default {
  props: ['columnsList', 'analyseslist'],
  components: {},
  data() {
    return {
      list: [],
      conditionData: [],
    }
  },
  components: { extAdvFourope },
  created() {},
  methods: {
    init() {
      let _this = this
      let list = document.getElementById('list')
      Sortable.create(list, {
        handle: '.el-icon-rank',
        animation: 150,
        onEnd: (e) => {
          let moveitem = JSON.parse(JSON.stringify(_this.list[e.oldIndex]))
          _this.list.splice(e.oldIndex, 1)
          _this.list.splice(e.newIndex, 0, moveitem)
          _this.$emit('movelist', _this.list)
        },
      })
    },
    // changeFormat(value, idx) {
    //   this.$forceUpdate()
    //   if (this.list[idx].columnType == 'Expression') {
    //     this.$set(this.list[idx].expression, 'displayType', value)
    //   }
    //   this.$set(this.list[idx], 'displayType', value)
    // },
    changeHidden(item, idx) {
      this.$set(this.list[idx], 'isHidden', item)
    },

    addCustomEventRow() {
      let row = {
        columnType: 'Expression',
        bookmarkID: 0,
        usage: 'Measure',
        expression: {
          // displayType: 'INTEGER',
          formula: '',
          title: '',
        },
        isHidden: false,
        dataType: 'Double',
        // displayType: 'INTEGER',
        showTitle: '',
      }
      this.list.push(row)
    },

    updateExpression(rowidx, expression) {
      this.$set(this.list[rowidx], 'showTitle', expression.title)
      this.$set(this.list[rowidx], 'expression', expression)
    },

    delFouropeRow(rowidx) {
      this.list.splice(rowidx, 1)
    },
    checkfourope(rowindex) {
      let x = this.list[rowindex]
      let res = this.$refs['fourope' + rowindex][0].checkfourope(x.expression.formula)
      return res
    },
  },
  mounted() {
    this.list = this.columnsList
    let conditionData = []
    this.list
      .filter((x) => x.usage == 'Measure' && x.bookmarkID)
      .forEach((item) => {
        let obj = conditionData.find((x) => x.bookmarkID == item.bookmarkID)
        if (!obj) {
          obj = {
            bookmarkID: item.bookmarkID,
            name: this.analyseslist.find((x) => x.id == item.bookmarkID).name + '(' + item.bookmarkID + ')',
            measures: [],
          }
          conditionData.push(obj)
        }
        obj.measures.push({
          alias: item.alias,
          name: item.title,
        })
      })
    this.conditionData = conditionData
    this.init()
  },
}
</script>

<style lang="scss" scoped>
.combine-table {
  margin-top: 10px;
  position: relative;
  padding-top: 38px;
  overflow: hidden;
  .list-head {
    width: 100%;
    position: absolute;
    top: 0;
    border-bottom: 1px solid #ebeef5;
  }
  .list {
    width: 100%;
    max-height: 350px;
    overflow-y: auto;
    border-bottom: 1px solid #ebeef5;
    &::-webkit-scrollbar-thumb {
      background-color: rgba(0, 0, 0, 0.2);
    }
    ul {
      &:nth-of-type(1) {
        li {
          border-top: 0;
        }
      }
    }
  }
  ul {
    width: 100%;
    border-right: 1px solid #ebeef5;
    line-height: 38px;
    display: flex;
    li {
      border-top: 1px solid #ebeef5;
      border-left: 1px solid #ebeef5;
      padding: 0 5px;
      overflow: hidden;
      white-space: nowrap;
      text-overflow: ellipsis;

      &:nth-of-type(1) {
        flex-shrink: 0;
        width: 80px;
      }
      // &:nth-of-type(3) {
      //   width: 140px;
      //   display: flex;
      //   flex-direction: column;
      //   justify-content: center;
      // }
      &:nth-of-type(3) {
        flex-shrink: 0;
        width: 100px;
        display: flex;
        flex-direction: column;
        justify-content: center;
      }
      &:nth-of-type(4) {
        flex-shrink: 0;
        width: 80px;
        display: -webkit-box;
        display: -ms-flexbox;
        -webkit-box-orient: vertical;
        -webkit-box-direction: normal;
        -webkit-box-pack: center;
        -ms-flex-pack: center;
        justify-content: center;
      }
      &:nth-of-type(2) {
        .fourope {
          margin-top: 5px;
        }
        width: calc(100% - 260px);
        white-space: pre-wrap;
      }

      .el-icon-rank {
        padding: 12px;
        cursor: pointer;
      }
      .el-icon-close {
        line-height: 32px;
        font-size: 16px;
        cursor: pointer;
        // @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
