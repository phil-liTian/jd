<template>
  <div class="label-create-method">
    <el-tabs v-model="activeName" @tab-click="handleClick">
      <el-tab-pane label="全部" name="first"></el-tab-pane>
      <!-- <el-tab-pane label="规则创建" name="second"></el-tab-pane>
      <el-tab-pane label="算法标签" name="third"></el-tab-pane> -->
    </el-tabs>
    <div class="lists">
      <el-radio-group v-model="methodRadio" @change="changeRadio">
        <template v-for="item in list">
          <el-radio :label="item.code"> {{ item.title }}</el-radio>
          <p>{{ item.desc }}</p>
          <p>{{ item.desc2 }}</p>
        </template>
      </el-radio-group>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  name: 'labelCreateMethod',
  props: [],
  data() {
    return {
      activeName: 'first',
      methodRadio: '',
      list: [],
    }
  },
  async created() {
    this.list = [
      {
        title: '自定义标签值',
        code: 'Custom',
        desc: '自定义标签的计算规则，包括属性、事件、排序等规则配置，支持标签分层',
      },
      {
        title: '基础指标值',
        code: 'Basic',
        desc: '将事件的统计结果作为标签值，对用户或非用户主体进行打标签',
        desc2: '如：过去 30 天，会员消费金额总和',
      },
      {
        title: '首次末次特征',
        code: 'FL',
        desc: '将事件第一次或最后一次发生的事件属性作为标签值',
        desc2: '如：过去 30 天，会员首次消费店铺',
      },
      {
        title: '事件偏好标签',
        code: 'Preference',
        desc: '按事件属性分组后，对分组指标进行排序，使用排名前几个的分组作为标签值',
        desc2: '如：过去 30 天，会员消费最多的店铺',
      },
      {
        title: 'RFM标签',
        code: 'Rfm',
        desc: '使用 RFM 模型创建标签，将分层结果作为标签值，对用户打标签',
      },
    ]
    this.methodRadio = this.list[0].code
  },
  computed: {
    ...mapState({}),
  },
  methods: {
    handleClick() {},
    changeRadio() {},
  },
  mounted() {},
  beforeDestroy() {},
}
</script>

<style lang="scss" scoped>
.label-create-method {
  margin: 0 40px;
}
.lists {
  .el-radio-group {
    .el-radio {
      margin-top: 15px;
      margin-bottom: 5px;
    }
    p {
      padding-left: 28px;
      color: #adb5bd;
    }
  }
}
</style>
