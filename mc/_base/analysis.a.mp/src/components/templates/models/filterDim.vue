<template>
  <div class="">
    <label v-text="sets.filterName ? sets.filterName + '：' : ''"></label>
    <div class="role-con">
      <filterCom :ref="'filterref'" :importfilter="importfilter" :paramfilter="paramfilter" :settings="sets" class="funnelFilter" />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import filterCom from './filterCom2'
export default {
  props: ['sets', 'tempparam'],
  components: { filterCom },
  data() {
    return {
      groupkey: 0,
      importfilter: {},
      paramfilter: {},
    }
  },
  computed: {
    ...mapState({
      tempBehaviorMeta: state => state.tempBehaviorMeta,
    }),
  },
  created() {
    this.init()
  },
  methods: {
    init() {
      let allids = []
      allids = this.sets.eventCode.filter(x => x)
      this.importfilter = {
        type: 'behavior',
        eventID: allids,
      }
      this.paramfilter = {
        id: allids,
        filter: this.tempparam,
      }
    },
    exportfilter() {
      let filter = this.$refs['filterref'].exportfilter()
      return filter
    },
  },
}
</script>

<style lang="scss" scoped></style>
