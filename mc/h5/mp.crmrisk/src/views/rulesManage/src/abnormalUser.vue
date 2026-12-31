<template>
  <div class="manage-main">
    <el-row style="margin: 20px 0">
      <el-col>
        <el-button plain type="primary" size="middle" @click="goAdd()">新 增</el-button>
      </el-col>
    </el-row>
    <div class="pg-result-box hasloading">
      <LoadingArea v-show="table.loading" />
      <transition name="fade">
        <el-table
          v-if="table.data && table.data.length"
          :data="table.data"
          ref="multipleTable"
          stripe
        >
          <el-table-column prop="memberPoolName" label="规则ID" min-width="200"></el-table-column>
          <el-table-column prop="cardNo" label="规则层级" width="140">
            <template slot-scope="{ row }">
              <span class="under-line">{{ row.cardNo }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="mobile" label="规则名称" width="120"></el-table-column>
          <el-table-column prop="projectName" label="规则类别" width="120"></el-table-column>
          <el-table-column prop="shopName" label="适用范围" width="120"></el-table-column>
          <el-table-column prop="tradeTime" label="生效时间" width="160"></el-table-column>
          <el-table-column prop="amount" label="状态" width="120"></el-table-column>
          <el-table-column prop="bonus" label="最后修改时间" width="120"></el-table-column>
          <el-table-column prop="realAmount" label="创建时间" width="120"></el-table-column>
          <el-table-column label="操作" width="160" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" @click="showDetail(row)">详情</el-button>
              <template v-if="checkPermission('ReturnCommodityBonus')">
                <el-button type="text" @click="showReturns(row)" v-if="row.auditStatus!=3">退货退积分</el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </transition>
      <EmptyArea v-show="!table.loading && !table.data.length" />
    </div>
  </div>
</template>

<script>
export default {
  name: 'abnormal-point',
  props: ['type'],
  data() {
    return {
      table: {
        data: [],
        loading: false
      }
    }
  },
  created() {
    
  },
  methods: {
    goAdd() {
      if(this.type === 'group') {
        this.$router.push('/groupriskcontrol/addrules')
      }else if(this.type === 'project') {
        this.$router.push('/projectriskcontrol/addrules')
      }
    }
  }
}
</script>
