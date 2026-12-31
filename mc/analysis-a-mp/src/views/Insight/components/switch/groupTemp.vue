<template>
  <el-popover v-model="popVisible" popper-class="measurepopover" placement="bottom-start" width="660" trigger="click">
    <groupPopper v-if="popVisible" :groupdata="groupData" @change-GroupName="changeGroupName" :rowindex="0" :groupTemp="groupTemp" :timepreset="grouppreset" />
    <el-button class="groupshowname" placeholder="请选择" size="small" slot="reference">
      {{ (groupTemp[0] && groupTemp[0].showname) || '请选择' }}
      <b
        v-if="groupTemp[0] && groupTemp[0].hassame"
        :class="groupTemp[0].category == 'event' ? 'evtattr' : 'etyattr'"
        v-text="groupTemp[0].category == 'event' ? '事件' : '实体'"
      ></b>
      <i class="el-icon-caret-bottom"></i>
    </el-button>
  </el-popover>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import comJs from '@/components/search/com.js'
import { commlogicjs } from '@panasonic/bi-common'

export default {
  props: ['modelValue', 'tags'],
  data() {
    return {
      groupData: [],
      groupTemp: [],
      copygroupTemp: [],
      popVisible: false,
    }
  },
  components: {},
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.init()
  },
  methods: {
    async init() {
      const paramgroup = this.getparamgroup()
      this.groupData = await comJs.getgroupData(this, paramgroup, 'Group')
    },
    getparamgroup() {
      let param = {}
      param.groups = []
      param.source = 'entity'
      param.eventIds = ['user']
      return param
    },
    changeGroupName(item) {
      this.groupTemp = item
      this.copygroupTemp = JSON.parse(JSON.stringify(this.groupTemp))
      this.popVisible = false
      this.$forceUpdate()
    },

    exportParam() {
      let copygroupTemp = JSON.parse(JSON.stringify(this.groupTemp))
      let newgroups = commlogicjs.initGroupPreset(copygroupTemp, 'bi')

      if (!newgroups.length && copygroupTemp[0].dataType == 'Tag') {
        newgroups = [
          {
            category: copygroupTemp[0].category,
            code: copygroupTemp[0].code,
            dataType: copygroupTemp[0].dataType,
            preset: 'raw_value',
            ranges: [],
          },
        ]
      }
      return { group: newgroups, name: copygroupTemp[0].name }
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
.measurepopover {
  .groupshowname {
    line-height: 32px;
  }
}
</style>
