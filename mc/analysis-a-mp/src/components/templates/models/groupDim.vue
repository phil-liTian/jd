<template>
  <div class="">
    <label v-text="sets.groupName ? sets.groupName + '：' : ''"></label>
    <div class="role-con">
      <group-com ref="groupref" class="groupcontent" :sets="sets" :importgroup="importgroup" :paramgroup="paramgroup" />
    </div>
  </div>
</template>

<script>
import groupCom from './groupCom2'
export default {
  props: ['sets', 'tempparam'],
  components: { groupCom },
  data() {
    return {
      importgroup: {},
      paramgroup: [],
    }
  },
  created() {
    this.init()
  },
  methods: {
    init() {
      let allids = []
      allids = this.sets.eventCode.filter(x => x)
      this.importgroup = {
        type: 'behavior',
        eventID: allids,
      }
      this.paramgroup = this.tempparam
    },
    exportgroup() {
      let group = this.$refs['groupref'] && this.$refs['groupref'].exportgroup()
      return group
    },
  },
}
</script>

<style lang="scss" scoped></style>
