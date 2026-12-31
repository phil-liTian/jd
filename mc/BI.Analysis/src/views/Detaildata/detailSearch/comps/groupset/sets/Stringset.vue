<template>
  <div class="spegroup" :key="groupkey">
    <el-radio-group v-model="setItem.preset" @change="spechange">
      <el-radio v-for="(rad, radidx) in timepreset[2].modes[0].presets" :key="radidx" :label="rad.code">
        <span
          >{{ rad.name }}
          <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="click">
            {{ rad.remark }}
            <i class="wenhao iconfont iconwenhao4 wehhaoicon" slot="reference"></i>
          </el-popover>
        </span>
        <div v-if="setItem.preset === 'string_range' && rad.code === setItem.preset" class="timearea">
          <ul>
            <li v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
              <label>区间{{ areaidx + 1 }}:</label>
              <div class="area-alias">
                <ul class="dis_flex">
                  <li class="range_name" v-for="(v, i) in rang.values" :key="v + i">
                    {{ v }}
                    <span @click="removeValue(areaidx, i)">删除</span>
                  </li>
                </ul>
                <el-autocomplete
                  v-model="keywords[areaidx]"
                  :fetch-suggestions="autocompleteSearch"
                  placeholder="输入后按Enter键"
                  :maxlength="50"
                  size="small"
                  @select="item => multSelect(item, areaidx)"
                  :select-when-unmatched="true"
                ></el-autocomplete>
                <i v-if="areaidx >= 1" class="el-icon-close" @click="delarea(areaidx)"></i>
              </div>
              <div class="show_alias">
                显示为
                <el-input size="small" :maxlength="50" v-model="rang.alias" @input="aliaschange" placeholder="请输入"></el-input>
              </div>
            </li>
          </ul>
          <el-button type="text" @click="addarea"><i class="plusicon">+</i>增加区间</el-button>
          <div class="otheralieas">
            <span> 其它区间：上述自定义区间以外的数据，统一归为“{{ setItem.otherAlias }}”区间 </span>
            <div class="othername">
              <span>显示为</span> <el-input size="small" class="alias" @input="aliaschange" v-model="setItem.otherAlias" placeholder="其它"></el-input>
            </div>
          </div>
        </div>
      </el-radio>
    </el-radio-group>
    <div class="dialog-footer" style="text-align: right; margin: 0">
      <el-button size="small" @click="cancel">取消</el-button>
      <el-button type="primary" size="small" @click="save">确定</el-button>
    </div>
  </div>
</template>

<script>
import { getFilterOption } from '@/api/common'
export default {
  props: ['item', 'timepreset', 'eventIds', 'enumsdata'],
  data() {
    return {
      groupkey: 0,
      setItem: null,
      keywords: {},
    }
  },
  components: {},
  created() {
    this.setItem = this.item
  },
  methods: {
    aliaschange() {
      this.$forceUpdate()
    },
    removeValue(areaidx, i) {
      let ranges = this.setItem.ranges
      ranges[areaidx].values.splice(i, 1)
      this.$set(this.setItem, 'ranges', ranges)
      let enumsvalues = this.setItem.enumsvalues
      if (enumsvalues) {
        enumsvalues[areaidx].values.splice(i, 1)
        this.$set(this.setItem, 'enumsvalues', enumsvalues)
      }
      this.groupkey++
    },
    multSelect(item, areaidx) {
      let value = this.keywords[areaidx]
      if (!value || value.trim().length == 0) return
      value = value.trim()
      let ranges = this.setItem.ranges
      if (ranges.flatMap(x => x.values).includes(value)) return
      ranges[areaidx].values.push(value)
      this.keywords[areaidx] = ''
      this.$set(this.setItem, 'ranges', ranges)

      let enumsvalues = this.setItem.enumsvalues || []
      if (!enumsvalues[areaidx] || !enumsvalues[areaidx].values) {
        enumsvalues[areaidx] = { values: [] }
      }
      if (item.code) {
        enumsvalues[areaidx].values.push(item.code)
      } else {
        enumsvalues[areaidx].values.push(value)
      }
      this.$set(this.setItem, 'enumsvalues', enumsvalues)
      this.groupkey++
    },
    async autocompleteSearch(que, cb) {
      // 公用属性要传所有已选事件id
      let eventIDs = this.setItem.eventID ? [this.setItem.eventID] : this.eventIds
      let param = {
        dataType: 'String',
        eventIDs: eventIDs,
        code: this.setItem.code,
        fuzzy: que,
        category: this.setItem.category,
      }
      // 如果当前属性是枚举 则从枚举列表查到枚举数据显示
      let res = await this.getOption(param)
      if (this.enumsdata) {
        let results = res
        let values = this.setItem.ranges.flatMap(x => x.values)
        let rest = que ? results.filter(x => x.value.includes(que) && !values.includes(x.value)) : results.filter(x => !values.includes(x.value))
        cb(rest)
      } else {
        let results = res.filter(x => x && x.toString().trim().length > 0).map(x => ({ value: x.value || x }))
        let values = this.setItem.ranges.flatMap(x => x.values)
        let rest = que ? results.filter(x => x.value.includes(que) && !values.includes(x.value)) : results.filter(x => !values.includes(x.value))
        cb(rest)
      }
    },
    async getOption(param) {
      try {
        const option = await getFilterOption(param)
        return option.data || option
      } catch (e) {}
    },
    addarea() {
      let ranges = this.setItem.ranges
      ranges.push({
        alias: '',
        values: [],
      })
      this.$set(this.setItem, 'ranges', ranges)
      this.groupkey++
    },
    spechange(preset) {
      let ranges = []
      if (preset == 'string_range') {
        ranges.push({
          alias: '',
          values: [],
        })
        this.$set(this.setItem, 'otherAlias', '其它')
      }
      this.$set(this.setItem, 'ranges', ranges)
      this.$set(this.setItem, 'enumsvalues', [])
      this.groupkey++
    },

    delarea(areaidx) {
      let ranges = this.setItem.ranges
      ranges.splice(areaidx, 1)
      let enumsvalues = this.setItem.enumsvalues
      enumsvalues.splice(areaidx, 1)
      this.$set(this.setItem, 'ranges', ranges)
      this.$set(this.setItem, 'enumsvalues', enumsvalues)
      this.groupkey++
    },

    cancel() {
      this.setItem.visible = false
      this.$emit('cancelset')
    },
    save() {
      let ranges = this.setItem.ranges
      if (this.setItem.preset === 'raw_value') {
        ranges = []
      } else {
        let hasError = ranges.some(x => x.values.length == 0)
        if (hasError) {
          this.$confirm('请输入有效的区间值', '提示', {
            confirmButtonText: '确定',
            showCancelButton: false,
            type: 'warning',
          })
          return
        }
        hasError = ranges.some(x => !x.alias || x.alias.trim().length == 0)
        if (hasError) {
          this.$confirm('请输入有效的区间名称', '提示', {
            confirmButtonText: '确定',
            showCancelButton: false,
            type: 'warning',
          })
          return
        }
        if (!this.setItem.otherAlias || this.setItem.otherAlias.trim().length == 0) {
          this.$confirm('请输入有效的其它区间名称', '提示', {
            confirmButtonText: '确定',
            showCancelButton: false,
            type: 'warning',
          })
          return
        }
      }
      this.setItem.visible = false
      this.$emit('saveset')
    },
  },
}
</script>
<style lang="scss" scoped>
.timearea {
  > ul {
    > li {
      display: flex;
      flex-wrap: wrap;
      margin-bottom: 5px;
      .area-alias {
        width: calc(100% - 65px);
        margin-bottom: 5px;
        .el-autocomplete {
          width: 200px;
          margin-top: 2px;
        }
        i {
          line-height: 28px;
          margin-top: 4px;
        }
        ul {
          width: 100%;
          flex-wrap: wrap;
          li {
            margin-top: 4px;
          }
        }
      }
      .show_alias {
        margin-left: 60px;
        margin-bottom: -2px;
        width: 100%;
        .el-input {
          width: 154px;
        }
      }
      .range_name {
        align-items: center;
        justify-content: center;
        min-width: 90px;
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        position: relative;
        margin-right: 5px;
        padding: 0 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        cursor: pointer;
        text-align: center;
        line-height: 24px;
        span {
          display: none;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
        }
        &:hover {
          span {
            display: flex;
            align-items: center;
            justify-content: center;
          }
        }
      }
    }
  }
  .otheralieas {
    > span {
      color: #303133;
      margin-bottom: 5px;
    }
    .othername {
      padding-left: 70px;
      margin-bottom: 10px;
      > span {
        color: #303133;
      }
    }
    .el-input {
      width: 250px;
    }
  }
}
</style>
