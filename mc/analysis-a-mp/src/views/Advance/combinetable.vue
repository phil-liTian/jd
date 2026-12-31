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
          <!-- <extAdvFourope
            :ref="'fourope' + index"
            :conditiondata="conditionData"
            :expression="item.expression"
            @change-row="v => updateExpression(index, v)"
          ></extAdvFourope> -->
          <span>{{ item.expression.title }}</span>
          <el-popover
            v-model="item.customVisible"
            :popper-class="'expression-popper'"
            placement="right-start"
            :title="'自定义指标'"
            :width="880"
            trigger="click"
            :close-delay="0"
          >
            <advaceCustomEvent :ref="'fourope' + index" :customEventData="item.expression" customType="advance" :eventList="conditionData" />
            <div class="popover-btns">
              <el-button size="mini" round @click="cancelExpression(item, index)">取消</el-button>
              <el-button size="mini" round @click="saveExpression(item, index)" type="primary">
                确定
              </el-button>
            </div>
            <div class="dis_flex expression-btn" style="display: inline-block;" slot="reference">
              <i class="iconfont iconshezhi"></i>
            </div>
          </el-popover>
        </li>
        <li v-else>{{ item.title }}</li>
        <li>
          <el-select v-model="item.isHidden" @change="item => changeHidden(item, index)" size="small">
            <el-option label="显示" :value="false"></el-option>
            <el-option label="隐藏" :value="true"></el-option>
          </el-select>
        </li>
        <li>
          <!-- <span class="el-icon-rank"></span> -->
          <el-button class="addbtn bt_rank" type="text" size="small">移动</el-button>
          <el-popover
            v-if="item.columnType != 'Expression' && item.dataType == 'String' && !customDefaultField.includes(`${item.bookmarkID}_${item.alias}`)"
            placement="bottom-end"
            width="450"
            trigger="manual"
            v-model="dialogVisible[index]"
          >
            <div class="popper-header">
              <span>Null值替换</span>
            </div>
            <div class="null_dialog">
              <div class="div_radio">
                <el-radio v-model="defaultSetting.mode" @input="defaultValSettingsModeChange" label="defaultVal">系统默认</el-radio>
              </div>
              <div class="div_radio">
                <el-radio v-model="defaultSetting.mode" @input="defaultValSettingsModeChange" label="customVal">自定义值</el-radio>
                <div class="div_input">
                  <el-input
                    v-model="defaultSetting.value"
                    v-if="defaultSetting.mode == 'customVal'"
                    clearable
                    size="small"
                    maxlength="10"
                    placeholder="10个字以内"
                  ></el-input>
                </div>
              </div>
              <div class="div_radio">
                <el-radio v-model="defaultSetting.mode" @input="defaultValSettingsModeChange" label="customAlias">其它分组值</el-radio>
                <div class="div_input">
                  <el-select
                    v-if="defaultSetting.mode == 'customAlias'"
                    size="small"
                    style="width:100%"
                    v-model="defaultSetting.value"
                    placeholder="请选择其它分组值"
                  >
                    <el-option v-for="item in stringcolumns" :key="item.alias" :label="item.title" :value="item.alias"> </el-option>
                  </el-select>
                </div>
              </div>
            </div>
            <div class="popper-footer">
              <el-button class="cancel" size="small" @click="closeDialog(index)">取 消</el-button>
              <el-button type="primary" size="small" @click="saveDefaultValSettings(index)">确 定</el-button>
            </div>
            <el-button slot="reference" class="addbtn nullbtn" type="text" size="small" @click="openDialog(item, index)">Null值替换</el-button>
          </el-popover>
          <el-button class="addbtn" type="text" size="small" v-if="item.columnType == 'Expression'" @click="delFouropeRow(index)">删除</el-button>
        </li>
      </ul>
    </div>
    <el-popover
      v-model="customVisible2"
      :popper-class="'expression-popper'"
      placement="right-start"
      :title="'自定义指标'"
      :width="880"
      trigger="click"
      :close-delay="0"
    >
      <advaceCustomEvent ref="fourope2" :key="customVisible2" customType="advance" :eventList="conditionData" />
      <div class="popover-btns">
        <el-button size="mini" round @click="customVisible2 = false">取消</el-button>
        <el-button size="mini" round @click="saveExpression2" type="primary">
          确定
        </el-button>
      </div>
      <div class="dis_flex expression-btn" style="display: inline-block;" slot="reference">
        <el-button class="addbtn" type="text" size="small"><i class="plusicon">+</i>新增自定义指标</el-button>
      </div>
    </el-popover>
  </div>
</template>

<script>
// import { extAdvFourope } from 'bi_common'
import advaceCustomEvent from '@/componentsv3/advaceCustomEvent/index.vue'
import Sortable from 'sortablejs'
export default {
  props: ['columnsList', 'analyseslist'],
  components: {},
  data() {
    let vm = this
    return {
      list: [],
      dialogVisible: {},
      conditionData: [],
      selectedIndex: 0,
      defaultSetting: {
        value: '',
        mode: 'defaultVal',
      },
      stringcolumns: [],
      get customDefaultField() {
        return vm.columnsList.filter(x => x.dataType == 'String' && x.defaultSetting && x.defaultSetting.mode == 'customAlias').map(x => x.defaultSetting.value)
      },
      customVisible2: false,
      sortableIns: null,
      bodyUserSelectBackup: '',
    }
  },
  components: { advaceCustomEvent },
  created() {},
  methods: {
    init() {
      let list = document.getElementById('list')
      if (!list) return
      if (this.sortableIns) {
        this.sortableIns.destroy()
        this.sortableIns = null
      }
      this.sortableIns = Sortable.create(list, {
        handle: '.bt_rank',
        animation: 150,
        onStart: () => {
          this.bodyUserSelectBackup = document.body.style.userSelect
          document.body.style.userSelect = 'none'
        },
        onEnd: e => {
          document.body.style.userSelect = this.bodyUserSelectBackup || ''
          if (e.oldIndex === e.newIndex || e.oldIndex == null || e.newIndex == null) return
          const moveitem = this.list.splice(e.oldIndex, 1)[0]
          this.list.splice(e.newIndex, 0, moveitem)
          this.$emit('movelist', this.list)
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

    defaultValSettingsModeChange() {
      this.defaultSetting.value = ''
    },

    openDialog(item, index) {
      this.selectedIndex = index
      if (item.defaultSetting) {
        Object.assign(this.defaultSetting, item.defaultSetting)
      } else {
        this.defaultSetting.value = ''
        this.defaultSetting.mode = 'defaultVal'
      }
      let stringcolumns = this.columnsList
        .filter(x => x.dataType == 'String' && `${x.bookmarkID}_${x.alias}` != `${item.bookmarkID}_${item.alias}` && !x.defaultSetting)
        .map(x => ({ alias: `${x.bookmarkID}_${x.alias}`, title: `【${x.bookmarkID}】${x.title}` }))

      this.stringcolumns = stringcolumns
      for (var x in this.dialogVisible) {
        this.dialogVisible[x] = false
      }
      this.dialogVisible[index] = true
    },

    saveDefaultValSettings(index) {
      let setttings = {}
      if (this.defaultSetting.mode == 'defaultVal') {
        setttings = null
      } else {
        if (!this.defaultSetting.value || this.defaultSetting.value.trim().length == 0) {
          if (this.defaultSetting.mode == 'customAlias') {
            this.$message.error('Null值替换其它分组值不能为空')
          } else {
            this.$message.error('Null值替换自定义值不能为空')
          }
          return
        }
        setttings.mode = this.defaultSetting.mode
        setttings.value = this.defaultSetting.value
      }
      this.list[this.selectedIndex].defaultSetting = setttings
      this.closeDialog(index)
    },

    closeDialog(index) {
      this.dialogVisible[index] = false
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
    cancelExpression(item) {
      item.customVisible = false
    },
    async saveExpression(item, rowidx) {
      const fouropeItem = this.$refs['fourope' + rowidx][0] || this.$refs['fourope' + rowidx]
      let expression = await fouropeItem.getExpression()
      if (!expression) return
      this.$set(this.list[rowidx], 'showTitle', expression.title)
      this.$set(this.list[rowidx], 'expression', expression)
      item.customVisible = false
    },
    async saveExpression2() {
      let expression = await this.$refs['fourope2'].getExpression()
      if (!expression) return
      const newitem = {
        showTitle: expression.title,
        expression: expression,

        columnType: 'Expression',
        bookmarkID: 0,
        usage: 'Measure',
        isHidden: false,
        dataType: 'Double',
      }
      this.list.push(newitem)
      // this.$set(this.list[rowidx], 'showTitle', expression.title)
      // this.$set(this.list[rowidx], 'expression', expression)
      this.customVisible2 = false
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
      const fouropeItem = this.$refs['fourope' + rowindex][0] || this.$refs['fourope' + rowindex]
      let res = fouropeItem.getExpression(x.expression.formula)
      return res
    },
  },
  mounted() {
    this.list = this.columnsList
    let conditionData = []
    this.list
      .filter(x => x.usage == 'Measure' && x.bookmarkID)
      .forEach(item => {
        let obj = conditionData.find(x => x.bookmarkID == item.bookmarkID)
        if (!obj) {
          obj = {
            bookmarkID: item.bookmarkID,
            name: this.analyseslist.find(x => x.id == item.bookmarkID).name + '(' + item.bookmarkID + ')',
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

    let stringcolumnaliass = this.list.filter(x => x.dataType == 'String').map(x => `${x.bookmarkID}_${x.alias}`)
    this.list.forEach(x => {
      if (x.defaultSetting && x.defaultSetting.mode == 'customAlias') {
        if (!stringcolumnaliass.some(s => s == x.defaultSetting.value)) {
          x.defaultSetting = null
        }
      }
    })
    this.init()
  },
  beforeDestroy() {
    if (this.sortableIns) {
      this.sortableIns.destroy()
      this.sortableIns = null
    }
    document.body.style.userSelect = this.bodyUserSelectBackup || ''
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
    border-bottom: 1px solid #e8ecf6;
  }
  .list {
    width: 100%;
    max-height: 350px;
    overflow-y: auto;
    border-bottom: 1px solid #e8ecf6;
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
    border-right: 1px solid #e8ecf6;
    line-height: 38px;
    display: flex;
    li {
      border-top: 1px solid #e8ecf6;
      border-left: 1px solid #e8ecf6;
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
        width: 120px;
        display: flex;
        flex-direction: column;
        justify-content: center;
      }
      &:nth-of-type(4) {
        flex-shrink: 0;
        width: 150px;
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

      .bt_rank {
        user-select: none;
        -webkit-user-select: none;
        cursor: move;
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
.null_dialog {
  display: flex;
  flex-direction: column;
  padding-left: 18px;
  .div_radio {
    height: 33px;
    display: flex;
    //margin-bottom: 8px;
    align-items: center;
    .div_input {
      width: 60%;
    }

    .el-radio {
      width: 80px;
    }
  }
}
.popper-footer {
  padding: 15px 0 0;
  text-align: right;
  .el-button {
    width: 60px;
    border-radius: 20px;
  }
}
.popper-header {
  margin-bottom: 20px;
  span {
    line-height: 24px;
    font-size: 18px;
    color: #303133;
  }
}
.nullbtn {
  margin-left: 10px;
}

.expression-btn {
  i {
    font-size: 14px;
    margin-left: 5px;
    @include high_color1($highcolor-cheng);
    cursor: pointer;
  }
}
</style>
