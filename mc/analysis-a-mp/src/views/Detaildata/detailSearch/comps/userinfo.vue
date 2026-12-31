<template>
  <div class="userinfo">
    <infogroup
      ref="infogroupref"
      infotype="userinfo"
      :groupdata="groupData"
      :paramgroup="groups"
      :attrMeta="attrMeta"
      :infoparam="infoparam"
      metaType="attr"
      @change-group="changeGroup"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import infogroup from './infogroup'

export default {
  name: 'userinfo',
  props: ['infoparam', 'attrMeta'],
  data() {
    return {
      groupData: [],
      groups: [],
    }
  },
  components: { infogroup },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.groups = this.infoparam.usergroups
    this.init()
  },
  methods: {
    init() {
      this.groupData = this.attrMeta.map(x => {
        return {
          name: x.name,
          code: x.code,
          child: x.entities,
        }
      })
    },
    changeGroup(item) {
      this.$emit('userinfoChange', item)
    },

    exportParam() {
      const params = this.$refs['infogroupref'].exportParam()
      return params
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
