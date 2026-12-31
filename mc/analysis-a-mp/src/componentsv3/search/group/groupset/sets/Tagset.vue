<template>
  <div class="group-target">
    <div class="tagsettop">
      <label>分组方式：</label>
      <el-radio-group class="tagsetgroup dis_flex" v-model="setItem.mode" @change="taggrouptypeChange">
        <el-radio label="current"
          >多标签分组
          <el-tooltip class="item" effect="light" placement="top">
            <div slot="content">基于所选的多个标签，每个标签最<br />后一次更新的结果数据进行分组。</div>
            <i class="wenhao iconfont iconwenhao4"></i>
          </el-tooltip>
        </el-radio>
        <el-radio label="history"
          >单标签不同时间分组
          <el-tooltip class="item" effect="light" placement="top">
            <div slot="content">基于所选的单个标签，过去不同更<br />新时间的结果数据进行分组。</div>
            <i class="wenhao iconfont iconwenhao4"></i> </el-tooltip
        ></el-radio>
      </el-radio-group>
    </div>
    <div class="choicetag">
      <label>选择标签：</label>
      <div class="tagsetCurrent">
        <ul v-if="setItem.tags && setItem.tags.length > 0" :key="tagkey" class="dis_flex">
          <li v-for="(tag, i) in setItem.tags" :key="i" :label="tag.group" :value="tag.group" @click="removeTags(i)">{{ tag.group }}<span>删除</span></li>
        </ul>

        <el-popover
          v-if="setItem.mode !== 'history' || setItem.tags.length == 0"
          popper-class="batchpop"
          title="添加标签"
          placement="bottom"
          width="600"
          trigger="click"
          v-model="setItem.tagpopvisible"
        >
          <div class="batchpopbox">
            <addtaglayer
              ref="addtaglayerref"
              v-if="setItem.tagpopvisible"
              :key="tagLabelKey"
              :labelOptions="labelOptions"
              :proptag="setItem"
              @checkItem="checkItem"
            />
            <!-- <div class="popover-btns">
              <el-button size="mini" round @click="setItem.tagpopvisible = false">取消</el-button>
              <el-button size="mini" round @click="savetag(rowidx)" type="primary">确定</el-button>
            </div> -->
          </div>
          <el-button class="groupshowname" placeholder="请选择标签" size="small" slot="reference" style="width:250px;color: #C0C4CC !important;"
            >请选择标签<i class="el-icon-arrow-down"></i
          ></el-button>
        </el-popover>

        <!-- <el-cascader
          :key="cascaderKey"
          popper-class="group-target-cascader"
          v-if="setItem.mode !== 'history' || setItem.tags.length == 0"
          ref="cascader"
          placeholder="请选择标签"
          v-model="cascader"
          :options="labelOptions"
          @change="multSelect"
          size="small"
          filterable
        >
          <template slot-scope="{ node, data }">
            <span v-if="istooltip(data)" :title="data.label">{{ data.label }}</span>
            <span v-else>{{ data.label }}</span>
            <b v-if="data.isGroupLabel">跨项目</b>
          </template>
        </el-cascader> -->
      </div>
      <div v-if="setItem.mode === 'history'" class="tagsetHistory"></div>
    </div>
    <div v-if="setItem.mode === 'history' && setItem.tags.length == 1" class="choicetagdate">
      <label>选择标签日期：</label>
      <div>
        <el-radio-group
          v-if="['Behavior', 'v3Behavior'].includes($route.name)"
          class="tagsetgroup dis_flex"
          v-model="setItem.tags[0].preset"
          @change="tagtimetypeChange"
        >
          <el-radio label="timeRange">根据事件发生时间动态匹配</el-radio>
          <el-radio label="custom" :disabled="historyDays && historyDays.length == 0">自定义</el-radio>
        </el-radio-group>
        <div v-if="setItem.tags[0].preset === 'custom'" class="tagdatelist dis_flex">
          <div class="tagsetCurrent" :key="tagkey">
            <ul class="dis_flex">
              <li v-for="(date, i) in setItem.tags[0].dates" :key="i" :label="date" :value="date" @click="removeDates(i)">{{ date }}<span>删除</span></li>
            </ul>
            <el-autocomplete
              v-model="setItem.multipValDay"
              key="itemtags"
              :fetch-suggestions="
                (que, cb) => {
                  daySearch(que, cb, setItem)
                }
              "
              :placeholder="setItem.mode === 'history' ? '请选择' : '输入后按Enter键'"
              size="small"
              @select="multSelectDay"
              :select-when-unmatched="true"
            ></el-autocomplete>
          </div>
        </div>
      </div>
    </div>

    <div class="dialog-footer">
      <el-button size="small" @click="cancel">取消</el-button>
      <el-button type="primary" size="small" @click="savetime">确定</el-button>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import addtaglayer from './addtaglayer.vue'
import { getTagHistoryMirrorDays, getLabelOptionsForGroup, getLabelMirrorOptionsForGroup } from '@/api/common'
export default {
  props: ['item', 'timepreset'],
  data() {
    return {
      tagkey: 0,
      cascaderKey: 1,
      setItem: null,
      taglist: null,
      historyDays: [],
      labelOptions: [],
      cascader: [],
      allLabels: [],
      tagLabelKey: 0,
    }
  },
  components: { addtaglayer },
  async created() {
    console.log(this.$route)
    this.setItem = this.item
    //初始化有标签的 查询标签历史日期
    if (
      this.setItem.mode === 'history' &&
      this.setItem.tags &&
      this.setItem.tags[0] &&
      this.setItem.tags[0].id &&
      (!this.historyDays || this.historyDays.length == 0)
    ) {
      const days = await getTagHistoryMirrorDays(this.setItem.tags[0].id)
      this.historyDays = days.data
    }
    await this.getLabelOptions()
  },
  methods: {
    async taggrouptypeChange(item) {
      this.tagkey++
      this.cascaderKey++
      this.$set(this.setItem, 'tags', [])
      await this.getLabelOptions()
      this.allLabels.forEach(x => (x.disabled = false))
    },
    tagtimetypeChange(item) {
      let group = this.setItem
      if (item === 'timeRange') {
        this.$set(group, 'preset', 'timeRange')
      } else if (item === 'custom') {
        this.$set(group, 'preset', 'custom')
        group.tags[0].dates = []
      }
    },
    removeTags(idx) {
      let group = this.setItem.tags[idx].group
      let option = this.allLabels.find(x => x.group == group)
      if (option) {
        option.disabled = false
      }
      this.setItem.tags.splice(idx, 1)
      this.tagkey++
      this.cascaderKey++
    },
    removeDates(idx) {
      this.setItem.tags[0].dates.splice(idx, 1)
      this.tagkey++
    },
    async getLabelOptions() {
      let self = this
      self.labelOptions = []
      let param = { actor: self.setItem.category }
      let res = self.setItem.mode === 'current' ? await getLabelOptionsForGroup(param) : await getLabelMirrorOptionsForGroup(param)
      self.labelOptions = res.data
      let arr = []
      let loop = (option, arr) => {
        if (option.children && option.children.length > 0) {
          option.children.forEach(x => loop(x, arr))
        } else {
          arr.push(option)
        }
      }
      self.labelOptions.forEach(x => loop(x, arr))
      self.setItem.tags = self.setItem.tags || []
      let showtags = self.setItem.tags.map(x => x.group)
      arr.forEach(x => {
        if (showtags.includes(x.group)) {
          x.disabled = true
        }
      })
      this.allLabels = [...arr]
    },
    async multSelect() {
      let self = this
      if (self.cascader.length > 0) {
        let value = self.cascader[self.cascader.length - 1]
        let item = self.allLabels.find(x => x.group == value || x.value == value)
        let group = this.setItem
        if (group.tags.some(x => x.group == item.group)) {
          self.cascader = []
          return
        }
        let newlist = {
          id: item.id,
          mode: group.mode,
          group: item.group,
        }
        if (group.mode === 'history') {
          if (['Behavior', 'v3Behavior'].includes(self.$route.name)) {
            self.$set(newlist, 'preset', 'timeRange')
          } else {
            self.$set(newlist, 'preset', 'custom')
            self.$set(newlist, 'dates', [])
          }
          const days = await getTagHistoryMirrorDays(item.id)
          self.historyDays = days.data
        }
        group.tags.push(newlist)
        self.cascader = []
        item.disabled = true
        // self.cascaderKey++
      }
    },

    multSelectDay(item) {
      let group = this.setItem
      if (group.tags[0].dates) {
        group.tags[0].dates.push(item.value)
      }
      group.multipValDay = ''
    },
    async daySearch(que, cb, r) {
      if ((!this.historyDays || this.historyDays.length == 0) && this.setItem.tags[0].id) {
        const days = await getTagHistoryMirrorDays(this.setItem.tags[0].id)
        this.historyDays = days.data
      }
      let arr = JSON.parse(JSON.stringify(this.historyDays))
      if (this.historyDays.length == 0) {
        cb([])
        return
      }
      r.tags = r.tags || []
      const showtags = r.tags[0].dates || []
      arr = arr.filter(x => !showtags.includes(x))
      if (que) {
        arr = arr.filter(x => x.includes(que))
      }
      const results = _.uniq(arr).map(x => {
        return { value: x }
      })
      cb(results)
    },

    cancel() {
      this.setItem.visible = false
      this.$emit('cancelset')
    },
    savetime() {
      if (this.setItem.tags && this.setItem.tags[0] && this.setItem.tags[0].preset === 'custom' && this.setItem.tags[0].dates.length == 0) {
        this.$confirm('日期不能为空！', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        })
        return
      }
      this.setItem.visible = false
      this.$emit('saveset')
    },
    istooltip(item) {
      const w = this.getWordsWidth2(item.label)
      return item.isGroupLabel ? w > 130 : w > 140
    },
    getWordsWidth2(v) {
      const w = String(v).replace(/[-._]/g, 'a')
      return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 10
    },

    async checkItem(item) {
      let group = this.setItem
      if (group.tags.some(x => x.group == item.group)) {
        this.cascader = []
        return
      }
      let newlist = {
        id: item.id,
        mode: group.mode,
        group: item.group,
      }
      if (group.mode === 'history') {
        if (['Behavior', 'v3Behavior'].includes(this.$route.name)) {
          this.$set(newlist, 'preset', 'timeRange')
        } else {
          this.$set(newlist, 'preset', 'custom')
          this.$set(newlist, 'dates', [])
        }
        const days = await getTagHistoryMirrorDays(item.id)
        this.historyDays = days.data
      }
      group.tags.push(newlist)
      this.cascader = []
      item.disabled = true
      this.setItem.tagpopvisible = false
    },
    savetag(idx) {
      const tags = this.$refs['addtaglayerref'].exportTags()
      let filter = this.setItem
      tags.forEach(x => {
        const findSame = filter.tags.find(c => c.id == x.id && c.group == x.group && c.value == x.value)
        if (!findSame) {
          filter.tags.push(x)
        }
      })
      this.showrow.tagpopvisible = false
      this.tagLabelKey++
      this.$emit('changeitem', idx, filter)
    },
  },
}
</script>
<style lang="scss">
.group-target {
  .tagsetgroup.el-radio-group {
    display: inline-block;
    .el-radio {
      display: inline-block !important;
    }
  }
  .choicetag {
    display: flex;
    line-height: 32px;
    margin-top: 8px;
    > label {
      flex-shrink: 0;
    }
  }
  .choicetagdate {
    display: flex;
    line-height: 32px;
    > label {
      flex-shrink: 0;
    }
  }
  .tagsetCurrent {
    display: block;
    .el-autocomplete {
      width: 250px;
    }
    ul {
      flex-wrap: wrap;
      margin-bottom: 5px;
      li {
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        line-height: 32px;
        position: relative;
        margin-right: 5px;
        margin-bottom: 5px;
        padding: 0 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        cursor: pointer;
        &:hover {
          span {
            display: flex;
            align-items: center;
            justify-content: center;
          }
        }
        span {
          display: none;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          -moz-border-radius: 30px;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
        }
      }
    }
  }
  .el-cascader {
    width: 250px;
  }
}
.group-target-cascader {
  .el-cascader-menu {
    .el-cascader-menu__wrap {
      max-height: 400px;
      .el-cascader-menu__list {
        .el-cascader-node {
          padding: 0 20px 0 10px;

          .el-cascader-node__label {
            width: 180px;
            padding: 0;
            display: flex;
            align-items: center;
            span {
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
            }
            b {
              color: #468cff;
              background: rgba(70, 140, 255, 0.2);
              font-size: 12px;
              padding: 2px 5px;
              height: 20px;
              line-height: 20px;
              font-weight: normal;
              margin-left: 3px;
            }
          }
        }
      }
    }
  }
}
</style>
