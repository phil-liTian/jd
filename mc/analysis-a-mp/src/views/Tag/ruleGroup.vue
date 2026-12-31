<template>
  <div class="condition">
    <div class="label">标签分组：</div>
    <div class="taggroup">
      <span>按</span>
      <extGroup
        ref="extgroupref"
        v-if="groupData.length > 0"
        :groupdata="groupData"
        :paramgroup="parameter ? [parameter] : []"
        :grouppreset="grouppreset"
        :sets="sets"
        :metaEnums="metaEnums"
      ></extGroup>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { bi_extGroup as extGroup } from '@panasonic/bi-common'
// import ceshijs from './ceshi'

export default {
  data() {
    return {
      groupOptions: [],
      groupData: [],
      groups: [],
      sets: {
        taggroup: true,
      },
    }
  },
  props: ['parameter', 'options'],
  components: { extGroup },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
      metaEnums: state => state.metaEnums,
    }),
  },
  watch: {
    groupOptions: function() {
      this.groupData = [
        {
          groupName: '',
          child: this.groupOptions,
        },
      ]
    },
  },
  methods: {
    getGroup() {
      const group = this.$refs['extgroupref'] && this.$refs['extgroupref'].exportgroup()

      return {
        value: group[0],
        isValid: true,
      }
    },
  },
  created() {
    this.groupOptions = JSON.parse(JSON.stringify(this.options)).map(x => {
      x.properties = x.properties.filter(p => !['Tag', 'Medal', 'TagEx'].includes(p.dataType))
      return x
    })
    if (!this.parameter) return

    let properties = this.groupOptions.map(x => x.properties).reduce((x, y) => x.concat(y))
    let matched = properties.find(x => x.code == this.parameter.code)
    if (!matched) return
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 10px;
  align-items: center;
  padding-right: 10px;

  .label {
    flex-shrink: 0;
    width: 130px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  > .label {
    font-weight: bold;
  }
}
</style>

<style lang="scss">
@import '@/assets/style/pages/groupCom.scss';
@import '@/assets/style/component/group-popper.scss';
.taggroup {
  display: flex;
  > span {
    margin-right: 8px;
  }
  .groupCom {
    .rowlist {
      margin-bottom: 0;
    }
    .addbtn {
      margin-bottom: 0;
    }
  }
}
</style>
