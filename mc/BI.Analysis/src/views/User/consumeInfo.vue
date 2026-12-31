<template>
  <div class="consume-info" v-loading="keepLoading" :element-loading-spinner="'cardloading loading'" element-loading-background="rgba(0, 0, 0, 0)">
    <div class="title">
      <h3>
        <i class="el-icon-notebook-2"></i>
        消费信息
      </h3>
      <el-select size="small" placeholder="请选择" v-model="month" @change="onMonthChanged">
        <el-option v-for="item in months" :key="item.value" :label="item.label" :value="item.value"></el-option>
      </el-select>
    </div>
    <div class="content">
      <div>
        <span>消费笔单数</span>
        <span>
          <b>{{ consumeInfo.count }}</b> 笔
        </span>
      </div>
      <div>
        <span>消费金额</span>
        <span>
          <b>{{ consumeInfo.amount }}</b> 元
        </span>
      </div>
      <div>
        <span>笔单价</span>
        <span>
          <b>{{ consumeInfo.avgAmount }}</b> 元
        </span>
      </div>
      <div>
        <span>最近一次消费日期</span>
        <span>
          <b>{{ consumeInfo.lastTime }}</b>
        </span>
      </div>
      <div>
        <span>平均回购周期</span>
        <span>
          <b>{{ consumeInfo.repurchaseCycle }}</b> 天
        </span>
      </div>
    </div>
  </div>
</template>

<script>
import { getConsumeInfo } from '@/api/bi'

export default {
  data() {
    return {
      month: 3,
      months: [
        { label: '近12个月', value: 12 },
        { label: '近6个月', value: 6 },
        { label: '近3个月', value: 3 },
        { label: '近1个月', value: 1 },
      ],
      consumeInfo: {
        count: 0,
        amount: 0,
        avgAmount: 0,
        repurchaseCycle: 0,
      },
      keepLoading: false,
    }
  },
  methods: {
    async onMonthChanged() {
      let userID = this.$route.query.userID
      if (!userID) return

      this.keepLoading = true
      let consumeInfo = await getConsumeInfo({
        userID: userID,
        recentMonths: this.month,
      })
      this.consumeInfo = consumeInfo.data
      this.keepLoading = false
    },
  },
  created() {
    this.onMonthChanged()
  },
}
</script>

<style lang="scss" scoped>
.consume-info {
  padding-bottom: 15px;
  .title {
    color: #929daa;
    height: 48px;
    margin-left: 10px;
    margin-bottom: 10px;
    line-height: 48px;

    h3 {
      display: inline-block;
      margin-right: 20px;
    }
  }
  .content {
    display: flex;
    justify-content: space-around;
    align-items: flex-start;

    div span {
      display: block;
      text-align: center;
      margin-bottom: 5px;
    }
  }
}
</style>
