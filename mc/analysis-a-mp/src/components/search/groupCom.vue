<template>
  <div>
    <extGroup
      ref="extgroupref"
      :groupdata="groupData"
      :paramgroup="groups"
      :eventIds="eventIds"
      :grouppreset="grouppreset"
      :metaEnums="metaEnums"
      @change-group="changeGroup"
    ></extGroup>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import comJs from './com'
import { bi_extGroup as extGroup } from '@panasonic/bi-common'

/**
 * 查询
 * groupName|eventsId|measureType|groupCode|code|aggregationsCode
 */
//分析维度 接收search的参数 转化为显示需要的数据格式 传出时 转化为 search请求需要的参数格式
//每次需要请求数据的时候 从组件内拿到当前显示数据组成的请求参数

export default {
  props: ['paramgroup', 'eventlist', 'partgroupdata'],
  data() {
    return {
      groupData: [],
      groupTemp: [],
      groups: [],
    }
  },
  components: {
    extGroup,
  },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
      metaEnums: state => state.metaEnums,
    }),
    eventIds: function() {
      return (this.eventlist && (this.paramgroup?.eventIds || [])) || []
    },
  },
  watch: {
    'groupTemp.length': function() {
      this.$emit('getgroup', this.exportgroup())
    },
  },
  async created() {
    this.groupData = this.partgroupdata ? this.partgroupdata : await comJs.getgroupData(this, this.paramgroup, 'Group')
    this.groups = this.paramgroup.groups ? JSON.parse(JSON.stringify(this.paramgroup.groups)) : []
  },
  methods: {
    changeGroup() {
      this.$emit('getgroup', this.exportgroup())
    },
    exportgroup() {
      return this.$refs['extgroupref'] && this.$refs['extgroupref'].exportgroup()
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
@import '@/assets/style/pages/groupCom.scss';

.intervalType {
  .el-radio {
    display: inline-block !important;
  }
}
</style>

<style lang="scss">
@import '@/assets/style/component/group-popper.scss';
</style>
