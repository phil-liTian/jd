<template>
  <el-popover popper-class="tagset" placement="bottom" trigger="manual" v-model="tagitem.visible">
    <div class="tagsetPop" :key="popkey">
      <div class="tagsetcustom">
        <div class="qiebox" style="display: none" v-show="tagitem.tagCombinations.length > 1">
          <div class="qieboxin">
            <span>且</span>
          </div>
        </div>
        <div v-for="(column, colidx) in tagitem.tagCombinations" :key="colidx" class="column">
          <el-select v-model="column.operator" @change="taginchange">
            <el-option label="在...之间" value="tag_in"></el-option>
            <el-option label="不在...之间" value="tag_not_in"></el-option>
          </el-select>
          <div class="rowbox">
            <span v-for="(row, rowidx) in column.tags" :key="rowidx" class="row">
              <span class="rowtg">{{ row.group == row.value ? row.group : `${row.group}:${row.value}` }}<s @click="delrow(row, colidx, rowidx)">删除</s></span>
              <i>或</i>
            </span>
            <el-autocomplete
              v-if="column.tags.length == 0"
              v-model="cascaderval"
              :fetch-suggestions="
                (que, cb) => {
                  debounce(que, cb, colidx)
                }
              "
              placeholder="输入后按Enter键"
              :maxlength="30"
              @select="(v) => multSelect(v, colidx)"
              :select-when-unmatched="true"
            />
            <div v-if="column.tags.length > 0" class="huo">
              <el-popover placement="bottom" width="220" trigger="click" :key="colidx + '-1'" v-model:visible="column.huopopover">
                <el-autocomplete
                  v-model="cascaderval"
                  :fetch-suggestions="
                    (que, cb) => {
                      debounce(que, cb, colidx)
                    }
                  "
                  placeholder="输入后按Enter键"
                  :maxlength="30"
                  @select="(v) => multSelect(v, colidx)"
                  :select-when-unmatched="true"
                />
                <template #reference>
                  <el-button key="1">或</el-button>
                </template>
              </el-popover>
            </div>
            <div v-if="column.tags.length > 0 && colidx + 1 == tagitem.tagCombinations.length" class="qie">
              <el-popover placement="bottom" width="220" trigger="click" :key="colidx + '-2'" v-model:visible="column.qiepopover">
                <el-autocomplete
                  v-model="cascaderval"
                  :fetch-suggestions="
                    (que, cb) => {
                      debounce(que, cb, colidx)
                    }
                  "
                  placeholder="输入后按Enter键"
                  :maxlength="30"
                  @select="(v) => multSelect(v, colidx, 'qie')"
                  :select-when-unmatched="true"
                />
                <template #reference>
                  <el-button key="2">且</el-button>
                </template>
              </el-popover>
            </div>
          </div>
        </div>
      </div>
      <div class="dialog-footer" @click="popclick">
        <el-button @click="cancel">取消</el-button>
        <el-button type="primary" @click="savetime">确定</el-button>
      </div>
    </div>
    <template #reference>
      <i @click="tagitem.visible = !tagitem.visible" class="setbtn">设置</i>
    </template>
  </el-popover>
</template>

<script>
import _ from 'lodash'
import { getFilterOption, getMedals } from '@/api/common'

export default {
  props: ['tag'],
  data() {
    return {
      copytag: '',
      tagitem: '',
      popkey: 0,

      cascaderval: '',
      debounce: _.debounce(
        (que, cb, colidx) => {
          this.tagSearch(que, cb, colidx)
        },
        500,
        {
          trailing: true,
        },
      ),
    }
  },
  async created() {
    this.tag.tagCombinations =
      this.tag.tagCombinations && this.tag.tagCombinations.length > 0
        ? this.tag.tagCombinations.map((x) => {
            x.huopopover = false
            x.qiepopover = false
            return x
          })
        : [
            {
              operator: 'tag_in',
              tags: [],
              huopopover: false,
              qiepopover: false,
            },
          ]
    this.copytag = _.cloneDeep(this.tag)
    this.tagitem = this.tag
  },
  methods: {
    async tagSearch(que, cb, colidx) {
      if (!this.medallist || this.medallist.length == 0) {
        // 公用属性要传所有已选事件id
        let eventIDs = this.tag.eventID ? [this.tag.eventID] : this.eventids
        let param = {
          dataType: this.tag.dataType,
          eventIDs: eventIDs,
          code: this.tag.code,
          fuzzy: que,
          category: this.tag.category,
        }
        let res = await this.getOption(param)
        this.medallist = res.map((x) => {
          return {
            value: x.value || x,
            group: x.group || x,
          }
        })
      }
      if (this.medallist.length == 0) {
        cb([])
        this.valueOptions = []
        return
      }
      const showValues = this.tagitem.tagCombinations[colidx].tags.map((x) => x.value)
      let arr = this.medallist.filter((x) => !showValues.includes(x.value))
      if (que) {
        arr = arr.filter((x) => x.value.includes(que))
      }
      const results = _.uniq(arr).map((x) => x)
      this.valueOptions = [...results]
      cb(results)
    },
    async getOption(param) {
      try {
        if (this.tag.dataType === 'TagEx') {
          const option = await getFilterOption(param)
          return option.data || option
        } else {
          const option = await getMedals()
          return option.data || option
        }
      } catch (e) {
        this.filterkey++
      }
    },
    popclick() {
      this.tagitem.tagCombinations.forEach((item) => {
        this.$set(item, 'huopopover', false)
        this.$set(item, 'qiepopover', false)
      })
      this.popkey++
    },
    taginchange() {
      this.$forceUpdate()
    },
    addTag(item, idx, type) {
      if (!item) return
      let taglist = {
        mode: 'current',
        group: item.group,
        value: item.value,
      }
      // taglist.id = item.id
      this.$set(taglist, 'visible', false)
      this.$set(taglist, 'preset', 'current')
      item.disabled = true
      if (type) {
        const list = {
          operator: 'tag_in',
          tags: [taglist],
          huopopover: false,
          qiepopover: false,
        }
        this.tagitem.tagCombinations.push(list)
      } else {
        this.tagitem.tagCombinations[idx].tags.push(taglist)
      }
      this.$set(this.tagitem.tagCombinations[idx], 'huopopover', false)
      this.$set(this.tagitem.tagCombinations[idx], 'qiepopover', false)
      this.$forceUpdate()
      this.popkey++
      this.cascaderval = ''
    },
    delrow(item, colidx, rowidx) {
      this.tagitem.tagCombinations[colidx].tags.splice(rowidx, 1)
      if (this.tagitem.tagCombinations[colidx].tags.length == 0 && this.tagitem.tagCombinations.length > 1) {
        this.tagitem.tagCombinations.splice(colidx, 1)
      }
      this.$forceUpdate()
    },
    multSelect(item, colidx, type) {
      this.addTag(item, colidx, type)
    },

    cancel() {
      this.tagitem = _.cloneDeep(this.copytag)
      this.$set(this.tagitem, 'visible', false)
    },
    savetime() {
      this.$set(this.tagitem, 'visible', false)
      this.copytag = _.cloneDeep(this.tagitem)
    },
  },
}
</script>

<style lang="scss" scoped>
.tagset {
  .tagsetPop {
    max-width: 900px;
    .tagsetcustom {
      height: auto;
      position: relative;
      margin-left: 10px;
      .qiebox {
        width: 18px;
        height: 100%;
        position: absolute;
        padding: 15px 0 20px;
        box-sizing: border-box;
        top: 0;
        left: 0;
        .qieboxin {
          width: 100%;
          height: 100%;
          border-left: 1px solid #ccc;
          span {
            width: 24px;
            height: 24px;
            display: inline-block;
            text-align: center;
            line-height: 24px;
            font-size: 12px;
            background: #efefef;
            border: 1px solid #ccc;
            position: absolute;
            top: 50%;
            left: -12px;
            margin-top: -15px;
          }
        }
      }
      .column {
        margin: 15px 0 0 20px;
        display: flex;
        &:nth-child(2) {
          margin-top: 5px;
        }
        > .el-select {
          margin-right: 10px;
          flex-shrink: 0;
        }
        .rowbox {
          display: flex;
          align-items: center;
          flex-wrap: wrap;
        }
        .row {
          display: flex;
          line-height: 24px;
          margin-bottom: 5px;
          align-items: center;
          .rowtg {
            display: inline-block;
            height: 30px;
            line-height: 30px;
            background: #e9f3ff;
            border: 1px solid #cdd6e1;
            color: #333;
            border-radius: 20px;
            font-size: 14px;
            padding: 0 8px;
            margin: 0 5px;
            white-space: nowrap;
            position: relative;
            cursor: pointer;
            s {
              display: none;
            }
            &:hover {
              s {
                display: inline-block;
                width: 100%;
                height: 30px;
                line-height: 28px;
                padding-top: 1px;
                border-radius: 20px;
                position: absolute;
                top: 0;
                left: 0;
                background: #ccc;
                text-align: center;
              }
            }
          }
          > i {
            flex-shrink: 0;
            display: inline-block;
            font-style: normal;
            height: 24px;
            line-height: 22px;
          }
          &:last-of-type {
            > i {
              display: none;
            }
          }
        }
        .huo,
        .qie {
          display: inline-block;
          position: relative;
          margin: 0 5px;
          margin-bottom: 5px;
          .el-tag {
          }
          :deep(.el-popover__reference-wrapper) {
            .el-button {
              padding: 8px 11px;
              @include high_bg1($highcolor-cheng);
              color: #fff;
            }
          }
          // .el-cascader {
          //   position: absolute;
          //   left: 0;
          //   z-index: 2;
          //   ::v-deep .el-input {
          //     width: 36px;
          //     opacity: 0;
          //     .el-input__suffix {
          //       width: 100%;
          //       right: 0;
          //     }
          //   }
          // }
        }
        .el-tag {
          margin: 0 1px 0 0;
          cursor: pointer;
          @include high_bg1($highcolor-cheng);
          color: #fff;
          border-radius: 4px;
          font-size: 14px;
        }
      }
    }
  }
}
::v-deep .el-loading-mask {
  .el-loading-spinner {
    margin-top: -14px;
    i {
      font-size: 20px;
      color: #999;
    }
  }
}
.setbtn {
  @include high_color1($highcolor-cheng);
  cursor: pointer;
}
</style>
