<template>
  <div class="tag-method segment">
    <div class="condition">
      <div class="label rulelabel">标签规则：</div>
      <div class="condition-r">
        <div class="condition-item">
          <div class="item-label">标签模型</div>
          <el-select size="small" v-model="labelSource" placeholder="请选择" :disabled="!!tagid" @change="changeLabelMethod">
            <el-option v-for="option in list" :key="option.code" :label="option.title" :value="option.code"></el-option>
          </el-select>
        </div>
        <component
          :is="labelSource + 'Temp'"
          class="temp"
          :ref="labelSource + 'tempref'"
          :metadata="metadata"
          :parameter="parameter"
          :tagid="tagid"
        ></component>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'

import CustomTemp from './modules/Custom.vue'
import BasicTemp from './modules/Basic.vue'
import FLTemp from './modules/FL.vue'
import PreferenceTemp from './modules/Preference.vue'
import RfmTemp from './modules/Rfm.vue'

export default {
  props: ['parameter', 'metadata', 'tagid'],
  data() {
    return {
      labelSource: '',
      list: [],
      labelID: '',
    }
  },
  components: { CustomTemp, BasicTemp, FLTemp, PreferenceTemp, RfmTemp },
  computed: {
    // isDefault: function() {
    //   return this.$route.params.labelType.toLowerCase() == 'default'
    // },
  },
  methods: {
    changeLabelMethod() {
      this.$router.push({ query: { ...this.$route.query, labelSource: this.labelSource } })
    },
    exportParam() {
      const definition = this.$refs[this.labelSource + 'tempref'].exportParam()
      return definition
    },
  },
  async created() {
    this.labelSource = this.$route.query.labelSource
    this.list = [
      {
        title: '自定义标签值',
        code: 'Custom',
      },
      {
        title: '基础指标值',
        code: 'Basic',
      },
      {
        title: '首次末次特征',
        code: 'FL',
      },
      {
        title: '事件偏好标签',
        code: 'Preference',
      },
      {
        title: 'RFM标签',
        code: 'Rfm',
      },
    ]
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
  > .label {
    flex-shrink: 0;
    width: 130px;
    font-weight: bold;
    &.rulelabel {
      line-height: 40px;
    }
  }
  .label {
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  .condition-r {
    flex: 1;
    width: calc(100% - 130px);
    .condition-item {
      width: 100%;
      display: flex;
      margin-top: 5px;
      margin-bottom: 15px;
      .item-label {
        width: 73px;
        margin-right: 10px;
        text-align: right;
      }
      .el-select {
        width: 500px;
      }
    }
  }
}
</style>
