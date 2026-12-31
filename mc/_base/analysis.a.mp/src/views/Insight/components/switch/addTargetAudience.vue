<template>
  <div>
    <div class="empty-box" @click="addFilter">
      <slot>
        <i class="iconfont iconjia2"></i>
        <span>{{ btnname }}</span>
      </slot>
    </div>
    <el-dialog class="thmemBottomMenu addTargetAudience-dialog" title="添加目标人群" :visible.sync="dialogFilter" width="60%">
      <div class="condition">
        <div class="label"><i>*</i> 目标人群：</div>
        <el-input type="text" placeholder="请输入内容" v-model="name" maxlength="30" show-word-limit></el-input>
      </div>
      <div class="condition">
        <div class="label">筛选条件：</div>
        <filter-com ref="filterref" class="filtercontent" :paramfilter="getparamfilter()" :key="groupkey" />
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="dialogFilter = false">取 消</el-button>
        <el-button type="primary" size="small" @click="save">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterCom from '@/components/search/filter'

export default {
  props: ['type', 'btnname', 'editinfo'],
  data() {
    return {
      groupkey: 0,
      dialogFilter: false,
      name: '',
    }
  },
  components: { filterCom },
  watch: {},
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    setTimeout(() => {
      this.init()
    }, 100)
  },
  methods: {
    init() {
      this.name = (this.editinfo && this.editinfo.name) || ''
    },

    getparamfilter() {
      let param = {}
      param.filter = (this.editinfo && this.editinfo.rule && JSON.parse(this.editinfo.rule).filter) || null
      param.source = 'entity'
      param.eventIds = ['user']
      return param
    },
    addFilter() {
      this.dialogFilter = true
    },
    reset() {
      this.$refs['filtermainRef'].reset()
    },
    save() {
      if (!this.name) {
        this.$message.error(`目标人群不能为空！`)
        return
      }
      if (this.name.length > 30) {
        this.$message.error('目标人群长度超出限制')
        return
      }
      const filterData = this.$refs['filterref'].exportfilter()
      const param = {
        reference: 'attribute',
        name: this.name,
        rule: JSON.stringify({
          filter: filterData,
        }),
      }
      this.$emit('change', { rule: param })

      this.dialogFilter = false
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
.addTargetAudience-dialog .el-dialog {
  min-width: 1020px;
}
</style>
<style lang="scss" scoped>
.empty-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  i {
    @include high_color1($highcolor-cheng);
    margin-bottom: 8px;
  }
  span {
    color: #999;
    @include high_color1($highcolor-cheng);
  }
}
.add-btn {
  i {
    font-size: 12px;
    margin-right: 4px;
  }
}

.condition {
  padding-left: 40px;
  display: flex;
  margin-bottom: 15px;
  > .label {
    flex-shrink: 0;
    width: 90px;
    line-height: 32px;
    text-align: right;
    margin-right: 20px;
    i {
      color: red;
    }
  }
  > .el-input {
    width: 80%;
    max-width: 500px;
  }
  .filtercontent {
    margin-left: 24px;
    flex: 1;
  }
}
</style>
