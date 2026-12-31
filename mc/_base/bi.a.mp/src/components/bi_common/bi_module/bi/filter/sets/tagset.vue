<template>
  <el-popover popper-class="tagset" placement="bottom" width="650" trigger="manual" v-model:visible="tagitem.visible">
    <div class="tagsetPop">
      <h3>选择标签更新日期</h3>
      <div class="tagsetgroup">
        <el-radio-group class="dis_flex" v-model="tagitem.preset" @change="tagsetChange">
          <el-radio
            v-for="(item, index) in tagsetlist"
            :disabled="item.type === 'custom' && (!historyDays || historyDays.length == 0)"
            :key="index"
            :label="item.type"
          >
            <span>{{ item.name }}</span>
            <p>{{ item.tips }}</p>
            <div v-if="item.type === 'custom'">
              <div class="canMultiple tagsetCurrent">
                <ul v-if="tagitem.date" class="dis_flex">
                  <li @click="removeTags">{{ tagitem.date }}<span @click="removeDates">删除</span></li>
                </ul>
              </div>
              <el-autocomplete
                v-if="tagitem.preset === 'custom' && !tagitem.date"
                v-model="tagitem.date"
                key="itemtags"
                :fetch-suggestions="
                  (que, cb) => {
                    daySearch(que, cb, tagitem)
                  }
                "
                placeholder="请选择标签历史更新日期"
                @select="multSelect"
                :select-when-unmatched="true"
              ></el-autocomplete>
            </div>
          </el-radio>
        </el-radio-group>
      </div>
      <div class="dialog-footer">
        <el-button @click="cancel">取消</el-button>
        <el-button type="primary" @click="savetime">确定</el-button>
      </div>
    </div>
    <template #reference>
      <i @click="tagitem.visible = !tagitem.visible">设置</i>
    </template>
  </el-popover>
</template>

<script>
import _ from 'lodash'
import { getTagHistoryMirrorDays } from '@/api/common'
export default {
  props: ['tag'],
  data() {
    return {
      tagsetlist: [],
      copytag: '',
      tagitem: '',
      historyDays: null,
    }
  },
  async created() {
    if (this.tag.mode === 'current') {
      this.$set(this.tag, 'preset', 'current')
    }
    this.copytag = JSON.parse(JSON.stringify(this.tag))
    this.tagitem = this.tag
    this.tagsetlist = [
      {
        type: 'current',
        name: '最新结果',
        tips: '基于标签最后一次更新的结果数据进行筛选。',
      },
      {
        type: 'timeRange',
        name: '根据事件发生时间自动匹配',
        tips: '基于分析模型选择的时间范围内最后一次标签更新的结果数据进行筛选。',
      },
      {
        type: 'custom',
        name: '自定义',
        tips: '基于所选标签历史数据中某一天的结果数据进行筛选。',
      },
    ]
    if (this.$route.name !== 'Behavior') {
      this.tagsetlist = this.tagsetlist.filter((x) => x.type !== 'timeRange')
    }

    if ((!this.historyDays || this.historyDays.length == 0) && this.tagitem.id) {
      const days = await getTagHistoryMirrorDays(this.tagitem.id)
      this.historyDays = days.data || []
    }
  },
  methods: {
    tagsetChange(item) {
      let filter = this.tagitem
      delete filter.date
      if (item === 'current') {
        this.$set(this.tagitem, 'mode', 'current')
        this.$set(this.tagitem, 'preset', 'current')
      } else if (item === 'timeRange') {
        this.$set(filter, 'mode', 'history')
        this.$set(filter, 'preset', 'timeRange')
      } else if (item === 'custom') {
        this.$set(filter, 'mode', 'history')
        this.$set(filter, 'preset', 'custom')
        this.$set(filter, 'date', '')
      }
    },
    removeTags() {},
    removeDates() {
      this.$set(this.tagitem, 'date', '')
    },
    async daySearch(que, cb, r) {
      if ((!this.historyDays || this.historyDays.length == 0) && this.tagitem.id) {
        const days = await getTagHistoryMirrorDays(this.tagitem.id)
        this.historyDays = days.data || []
      }
      let arr = JSON.parse(JSON.stringify(this.historyDays))
      if (this.historyDays.length == 0) {
        cb([])
        return
      }
      const showtags = r.date || []
      arr = arr.filter((x) => !showtags.includes(x))
      if (que) {
        arr = arr.filter((x) => x.includes(que))
      }
      const results = _.uniq(arr).map((x) => {
        return { value: x }
      })
      cb(results)
    },
    multSelect() {},
    cancel() {
      this.tagitem.visible = false
      this.tagitem = this.copytag
    },
    savetime() {
      if (this.tagitem && this.tagitem.preset === 'custom' && !this.tagitem.date) {
        this.$confirm('日期不能为空！', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        })
        return
      }
      this.tagitem.visible = false
      this.copytag = this.tagitem
    },
  },
}
</script>
