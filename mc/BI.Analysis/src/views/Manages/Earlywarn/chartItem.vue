<template>
  <div class="item">
    <el-table :data="showTable" size="small" border>
      <el-table-column label="预警对象">
        <template slot-scope="scope">
          <ul>
            <li v-for="(ac, acidx) in scope.row.accounts" :key="acidx">{{ ac }}</li>
          </ul>
        </template>
      </el-table-column>
      <el-table-column prop="warningTime" label="预警时间" width="140"> </el-table-column>
      <el-table-column label="推送状态" width="90">
        <template slot-scope="scope">
          <div :class="scope.row.pushState == 'Successful' ? 'successful' : 'faulted'" v-text="scope.row.pushState == 'Successful' ? '成功' : '失败'"></div>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="70">
        <template slot-scope="scope">
          <el-popover placement="top-start" title="" width="150" trigger="hover">
            <ul>
              <li v-if="scope.row.countApi || scope.row.countApi === 0">API 接收条数：{{ scope.row.countApi }}</li>
              <li v-if="scope.row.countNotice || scope.row.countNotice === 0">API 通知条数：{{ scope.row.countNotice }}</li>
            </ul>
            <span slot="reference">详情</span>
          </el-popover>
        </template></el-table-column
      >
    </el-table>
    <el-pagination
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
      :total="paging.total"
      :page-size="paging.size"
      :page-sizes="sizes"
      :current-page="paging.index + 1"
      layout="total, sizes, prev, pager, next, jumper"
    ></el-pagination>
  </div>
</template>

<script>
import { mapState } from 'vuex'

export default {
  props: ['chartdata'],
  data() {
    return {
      showTable: [],
      chartOption: {},
      sizes: [10, 20, 30],
      paging: {
        size: 10,
        index: 0,
        total: 0,
      },
    }
  },
  created() {
    this.init()
  },
  computed: {
    ...mapState({}),
  },
  methods: {
    init() {
      const titles = {
        mobile: '预警对象',
        email: '预警时间',
        weChat: '推送状态',
      }
      this.paging.total = this.chartdata.length
      this.pagingData()
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.paging.index = 0
      this.pagingData()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.pagingData()
    },
    pagingData() {
      const copydata = _.cloneDeep(this.chartdata)
      this.showTable = copydata.splice(this.paging.size * this.paging.index, this.paging.size)
    },
  },
  mounted() {},
  destroyed() {
    window.onresize = null
  },
}
</script>

<style lang="scss" scoped>
.item {
  width: 100%;
  height: 100%;
  .el-table {
    width: calc(100% - 30px);
    margin: 0 15px;
    .successful {
      color: #03b615;
    }
    .faulted {
      color: #d9001b;
    }
  }
  .el-pagination {
    margin: 10px 0 10px 15px;
  }
}
</style>
