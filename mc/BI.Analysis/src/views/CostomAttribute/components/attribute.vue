<template>
  <div class="condition">
    <div class="label"></div>
    <div class="label-r">
      <div class="checkbtn">
        <el-checkbox v-model="hasMoment" :disabled="isEdit" @change="changeMoment"></el-checkbox>基于首次末次特征
        <i class="wenhao iconfont iconwenhao4"><span>若用户满足设置的行为事件条件，则会按照“首次末次特征”作为分组值，进行用户标记。</span></i>
      </div>
      <behavior ref="behaviorref" v-if="!isChecked" :behavior="behavior" />
      <openfirstbehavior ref="openfirstbehaviorref" v-if="isChecked" :behavior="behavior" />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import _ from 'lodash'
import behavior from './behavior.vue'
import openfirstbehavior from './openfirstbehavior.vue'

export default {
  name: 'attribute',
  props: ['paramdata'],
  data() {
    return {
      hasMoment: true,
      isChecked: true,
      isEdit: false,
      behavior: {},
    }
  },
  components: { behavior, openfirstbehavior },
  computed: {
    ...mapState({}),
  },
  created() {
    if (this.paramdata) {
      this.hasMoment = this.paramdata.hasMoment
      this.isChecked = this.paramdata.hasMoment
      this.behavior = this.paramdata
      this.isEdit = true
    }
  },
  methods: {
    changeMoment() {
      this.$confirm(`勾选或取消，已设置的事件条件将会自动清空, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.isChecked = this.hasMoment
        })
        .catch(() => {
          this.hasMoment = !this.hasMoment
        })
    },
    exportParam() {
      const behavior = this.hasMoment ? this.$refs['openfirstbehaviorref'].exportParam() : this.$refs['behaviorref'].exportParam()
      if (!behavior) {
        return
      }
      let param = {
        category: 'user',
        hasMoment: this.hasMoment,
      }
      if (this.hasMoment) {
        param.filter = behavior.filter
      } else {
        param.title = behavior.title
        param.filter = behavior.filter
      }
      return param
    },
  },
  mounted() {
    const _this = this
  },
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  padding-right: 10px;

  .label {
    flex-shrink: 0;
    width: 50px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  > .label {
    font-weight: bold;
  }
  .label-r {
    .checkbtn {
      .el-checkbox {
        margin-right: 8px;
      }
    }
  }
}
</style>
