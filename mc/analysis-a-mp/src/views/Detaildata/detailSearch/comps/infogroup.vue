<template>
  <div :key="keynum" v-if="conditionTemp.length >= 0" class="infogroup">
    <div class="rowlist" v-for="(item, rowidx) in conditionTemp" :key="rowidx">
      <div class="rowitem">
        <div class="grouptit">
          <el-select v-if="infotype == 'userinfo'" @change="categoryChange" v-model="item.code" size="small" placeholder="请选择">
            <el-option
              v-for="option in groupdata"
              :key="option.code"
              :label="option.name"
              :value="option.code"
              :disabled="!!conditionTemp.find(c => c.code == option.code)"
            ></el-option>
          </el-select>
          <el-popover v-else popper-class="fields" placement="bottom-start" width="660" trigger="click" v-model="item.popVisible">
            <PanelIndicator
              v-if="item.popVisible"
              :key="eventkey"
              :conditiondata="conditionData"
              @add-eventName="addEventName"
              :rowindex="rowidx"
              :conditionTemp="conditionTemp"
            />
            <el-input class="eventName" placeholder="请选择" suffix-icon="el-icon-caret-bottom" v-model="item.name" readonly slot="reference" size="small">
            </el-input>
          </el-popover>
        </div>
        <span>的</span>
        <div class="colitem" v-for="(col, colidx) in item.measures" :key="colidx">
          <measurePopper
            :key="col.code"
            :propevent="item"
            :propmeasure="col"
            :disabled="colidx === 0"
            :metatype="metaType"
            @changeMeasure="meacode => eventCascadChange(meacode, rowidx, colidx)"
          />
          <!-- 设置 -->
          <setPopper
            v-if="['String'].includes(col.dataType)"
            :item="col"
            :eventIds="eventIds"
            :timepreset="grouppreset"
            @cancelset="cancelset"
            @saveset="saveset(rowidx)"
          ></setPopper>
          <span class="colitemtip">
            <b v-if="colidx + 1 < item.measures.length">和</b>
            <i v-if="item.measures.length > 1" class="el-icon-close" @click="delEventColum(rowidx, colidx)"></i>
            <i
              v-if="
                item.measures.length == 1 &&
                  ((conditionTemp.length > 1 && colidx == 0) ||
                    (conditionTemp.length > 1 && colidx == 0) ||
                    (infoparam.target === 'EventProperty' && infotype === 'userinfo'))
              "
              class="el-icon-close"
              @click="delEventRow(rowidx)"
            ></i>
          </span>
        </div>
        <el-button class="addcol" @click="addcolum(rowidx)">+</el-button>
      </div>
    </div>

    <el-button
      v-if="
        infotype == 'userinfo' &&
          infoparam.target == 'EventProperty' &&
          (groupdata.length > 1 || conditionTemp.length == 0) &&
          conditionTemp.length < groupdata.length
      "
      class="addbtn"
      type="text"
      size="small"
      @click="addGroupRow"
      ><i class="plusicon">+</i>添加实体</el-button
    >
  </div>
</template>

<script>
import { mapState } from 'vuex'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper'
import setPopper from './groupset/setPopper.vue'
import { detailjs } from '../detaildata.js'

export default {
  name: 'infogroup',
  props: ['infotype', 'groupdata', 'paramgroup', 'infoparam', 'conditionData', 'metaType'],
  data() {
    return {
      groupData: [],
      groupParam: [],
      conditionTemp: [],
      copygroupTemp: [],
      keynum: 0,
      eventkey: 0,

      // 备份
      eventIds: '',
    }
  },
  components: { PanelIndicator, measurePopper, setPopper },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      attributeMeta: state => state.attributeMeta,
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.groupParam = this.paramgroup
    this.initFirstEvent()
  },
  methods: {
    async initFirstEvent() {
      const copygroupdata = _.cloneDeep(this.groupdata)
      let category = []
      try {
        if (this.infotype == 'userinfo') {
          // 根据定义获取所有的实体类型
          const allcategorys = this.groupdata.map(x => x.code)
          const filterUsergroups = this.infoparam.usergroups.filter(x => allcategorys.includes(x.category))
          category = [...new Set(filterUsergroups.map(x => x.category))]
          if (category && category.length) {
            // 使用Promise.all并发处理所有异步操作，并等待全部完成
            const promises = category.map(async x => {
              const curdata = copygroupdata.find(c => c.code == x)
              if (curdata) {
                const findgroupParam = this.groupParam.filter(g => g.category == x)
                const list = await this.gettemplist(curdata, findgroupParam)
                return list
              }
              return null
            })

            // 等待所有异步操作完成后再继续
            const results = await Promise.all(promises)
            // 过滤掉null值并添加到conditionTemp
            this.conditionTemp.push(...results.filter(result => result !== null))
          }
        }
      } finally {
        // 确保在所有异步操作完成后执行
        this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
      }

      if (!category.length) {
        const curdata = copygroupdata[0] //第一项添加空
        if (curdata) {
          const list = await this.gettemplist(curdata, this.groupParam)
          this.conditionTemp.push(list)
        }
      }
    },
    async gettemplist(curdata, groupParam) {
      const options = curdata.child
      let measures = []
      if (groupParam && groupParam.length) {
        groupParam.forEach(x => {
          const findmea = options.find(m => m.code == x.code)
          let mea = {
            code: x.code,
            showname: findmea && findmea.name,
            dataType: x.dataType,
            category: x.category,
            preset: x.preset || 'raw_value',
            ranges: x.ranges || [],
          }
          measures.push(mea)
        })
      } else {
        const codeparam = { code: curdata.code }
        const initparam = await detailjs.initParam(this.attributeMeta, codeparam)
        const paramgroups = initparam.groups[0]
        const findmea = paramgroups && options.find(m => m.code == paramgroups.code)
        const mea = {
          code: paramgroups && paramgroups.code,
          showname: findmea && findmea.name,
          dataType: paramgroups && paramgroups.dataType,
          category: paramgroups && paramgroups.category,
          preset: (paramgroups && paramgroups.preset) || 'raw_value',
          ranges: (paramgroups && paramgroups.ranges) || [],
        }
        measures.push(mea)
      }
      let list = {
        name: curdata.name,
        measures,
        options: options,
      }
      if (curdata.code) {
        list.code = curdata.code
      }
      if (curdata.id) {
        list.id = curdata.id
      }
      return list
    },
    categoryChange(item) {
      if (this.infotype == 'userinfo') {
        const newitem = this.conditionTemp.map(x => {
          return {
            code: x.code,
            measures: x.measures.filter(m => m.category == x.code),
          }
        })
        this.$emit('change-group', newitem)
      } else {
        this.$emit('change-group', item)
      }
    },
    async addGroupRow() {
      const choicecode = this.conditionTemp.map(x => x.code)
      const elsedata = this.groupdata.filter(x => !choicecode.includes(x.code))
      const list = await this.gettemplist(elsedata[0])
      this.conditionTemp.push(list)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
    },
    addEventName(item) {
      this.$emit('change-group', item)
    },
    addcolum(rowidx) {
      let codes = this.conditionTemp[rowidx].measures.map(k => {
        return k.code
      })
      let findmea = this.conditionTemp[rowidx].options.find(x => {
        return !codes.includes(x.code)
      })

      let showname = findmea.name
      let newmeasure = {
        code: findmea.code,
        showname,
        dataType: findmea.dataType,
        category: findmea.category,
        preset: 'raw_value',
        ranges: [],
      }
      this.conditionTemp[rowidx].measures.push(newmeasure)
      this.formatMeasure(rowidx)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
    },
    delEventRow(rowidx) {
      this.conditionTemp.splice(rowidx, 1)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
    },
    eventCascadChange(item, rowidx, colidx) {
      let mea = this.conditionTemp[rowidx].measures[colidx]
      this.$set(mea, 'code', item.code)
      this.$set(mea, 'showname', item.showname)
      this.$set(mea, 'dataType', item.dataType)
      this.$set(mea, 'category', item.category)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
      this.formatMeasure(rowidx)
    },
    delEventColum(rowidx, colidx) {
      this.conditionTemp[rowidx].measures.splice(colidx, 1)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
      this.formatMeasure(rowidx)
    },
    //查询是否已选择 选择则禁用
    formatMeasure(idx) {
      let temp = this.conditionTemp[idx]
      const allSelected =
        (temp.measures &&
          temp.measures.map(x => {
            return x.code
          })) ||
        []
      const firstSelectedCode =
        allSelected.map(x => {
          return x[0]
        }) || []
      const t =
        temp.options &&
        temp.options.map(x => {
          if (firstSelectedCode.includes(x.code)) {
            x.disabled = true
          } else {
            x.disabled = false
          }
          return x
        })
      this.$set(this.conditionTemp[idx], 'options', t)
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
      setTimeout(() => {
        this.keynum++
      }, 50)
    },
    cancelset() {
      this.conditionTemp = JSON.parse(JSON.stringify(this.copygroupTemp))
    },
    saveset(rowidx) {
      // 确定时 只保留当前索引 其他的用拷贝的数据
      this.conditionTemp.forEach((item, i) => {
        item.visible = false
        if (i != rowidx) {
          this.conditionTemp[i] = this.copygroupTemp[i]
        }
        if (i == rowidx) {
          const findDataType = this.grouppreset.find(m => m.dataTypes.includes(item.dataType))
          const findMode = findDataType && findDataType.modes.find(m => m.modeCode.includes(item.mode))
          const findPreset = findMode && findMode.presets.find(m => m.code.includes(item.preset))
          if (findPreset) {
            this.$set(item, 'presetname', findPreset.name)
          }
        }
      })
      this.copygroupTemp = JSON.parse(JSON.stringify(this.conditionTemp))
    },

    exportParam() {
      const params = this.conditionTemp.map(x => {
        const groups = x.measures.map(m => {
          let item = {
            category: m.category,
            code: m.code,
            dataType: m.dataType,
          }
          if (m.dataType == 'String') {
            item.preset = m.preset
            item.ranges = m.ranges
          }
          return item
        })
        if (x.code) {
          return {
            code: x.code,
            groups,
          }
        } else if (x.id) {
          return {
            id: x.id,
            groups,
          }
        }
      })
      return params
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.rowlist {
  flex: 1;
  display: flex;
  margin-bottom: 5px;
  &:last-of-type {
    margin-bottom: 0;
  }
  .index {
    width: 24px;
    font-size: 14px;
  }
  .rowitem {
    flex: 1;
    display: flex;
    flex-wrap: wrap;
    line-height: 32px;
    > span {
      margin: 0 10px;
    }
    .colitem {
      display: flex;
      margin-bottom: 5px;
      .el-cascader {
        width: 180px;
      }
      .el-cascader ::v-deep .el-input .el-input__inner {
        padding: 0 4px;
        padding-right: 20px;
      }
      .colitemtip {
        width: 20px;
        height: 32px;
        text-align: center;
        margin: 0 8px;
        b {
          color: #444;
          font-weight: normal;
        }
        > i {
          display: none;
          cursor: pointer;
          // color: #f56c6c;
          @include high_color1($highcolor-cheng);
          font-size: 14px;
        }
      }

      &:hover {
        .colitemtip {
          b {
            display: none;
          }
          i {
            display: inline-block;
          }
        }
      }
    }
    > .addcol {
      width: 32px;
      height: 32px;
      font-size: 20px;
      @include high_color1($highcolor-cheng);
      background: #f2f6fc;
      border-radius: 4px;
      border-radius: 4px;
      border: none;
      padding: 0 0 2px;
    }
  }
  .fields {
    display: flex;
  }

  .division_txt {
    width: 50px;
    text-align: center;
  }
}
.addbtn {
  font-size: 14px;
}
</style>
