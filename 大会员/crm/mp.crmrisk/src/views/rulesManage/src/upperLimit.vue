<template>
  <div class="manage-main">
    <p>*规则：1、空表示无上限; 2、商场每一积分/次数项要大于等于对应的个人每一积分/次数项; 3、总积分/次数要大于等于下方所有积分/次数项总和; 4、积分值大于0时算为一次有效积分</p>
    <el-table
      :data="table.data"
      ref="multipleTable"
      stripe
      style="margin-top: 20px"
      :span-method="spanMethod"
    >
      <el-table-column prop="pointType" label="积分类型" width="140"></el-table-column>
      <el-table-column prop="customerType" label="" width="100">
        <template slot-scope="{$index}">
          <span v-if="$index == 1">全部商户</span>
          <span v-if="$index == 2">单个商户</span>
        </template>
      </el-table-column>
      <el-table-column prop="dayPointUpperLimit" label="商场每天积分数量上限" min-width="200">
        <template slot-scope="{row}">
          <el-input v-model="row.dayPointUpperLimit" style="width: 100px"></el-input>
          <span>积分</span>
        </template>
      </el-table-column>
      <el-table-column prop="dayPerNumber" label="每天个人数量" min-width="200">
        <template slot-scope="{row, $index}" v-if="$index != 0">
          <el-input v-model="row.dayPerNumber" style="width: 100px"></el-input>
          <span>积分</span>
        </template>
      </el-table-column>
      <el-table-column prop="dayNumberLimit" label="商场每天次数上限" min-width="200">
        <template slot-scope="{row}">
          <el-input v-model="row.dayNumberLimit" style="width: 100px"></el-input>
          <span>次</span>
        </template>
      </el-table-column>
      <el-table-column prop="dayPerNumberUpperLimit" label="每人每天次数上限" min-width="200">
        <template slot-scope="{row, $index}" v-if="$index != 0">
          <el-input v-model="row.dayPerNumberUpperLimit" style="width: 100px"></el-input>
          <span>次</span>
        </template>
      </el-table-column>
      <el-table-column prop="mounthPerNumberUpperLimit" label="每人每月次数上限" min-width="200">
        <template slot-scope="{row, $index}" v-if="$index != 0">
          <el-input v-model="row.mounthPerNumberUpperLimit" style="width: 100px"></el-input>
          <span>次</span>
        </template>
      </el-table-column>
      <el-table-column prop="mounthPerPointUpperLimit" label="每人每月积分数量上限" min-width="200">
        <template slot-scope="{row, $index}" v-if="$index != 0">
          <el-input v-model="row.mounthPerPointUpperLimit" style="width: 100px"></el-input>
          <span>积分</span>
        </template>
      </el-table-column>
    </el-table>
    <div style="margin-top: 20px">
      <el-button
        type="primary"
        size="middel"
      >提 交</el-button>
      <el-button plain size="middel">取 消</el-button>
    </div>
  </div>
</template>

<script>
export default {
  name: 'upper-limit',
  data() {
    return {
      table: {
        data: [
          {
            pointType: '全部',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '消费积分',
            customerType: '全部商户',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '消费积分',
            customerType: '单个商户',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '积分调整',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '新用户奖励',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '签到积分',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '完善个人资料奖励',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }, {
            pointType: '抽奖发放积分',
            customerType: '',
            dayPointUpperLimit: '',
            dayPerNumber: '',
            dayNumberLimit: '',
            dayPerNumberUpperLimit: '',
            mounthPerNumberUpperLimit: '',
            mounthPerPointUpperLimit: ''
          }
        ]
      }
    }
  },
  methods: {
    spanMethod({ row, column, rowIndex, columnIndex }) {
      if(columnIndex === 0) {
        if(rowIndex === 1) {
          return {
            rowspan: 2,
            colspan: 1
          }
        }
        if(rowIndex === 2) {
          return {
            rowspan: 0,
            colspan: 0
          }
        }
      }
    }
  },
}
</script>

<style lang="scss" scoped>
.flex-box {
  display: flex;
  flex-wrap: nowrap;
  align-items: center;
  &.flex-end {
    justify-content: flex-end;
  }
}
</style>