<template>
  <div class="mg-con-box">
    <div v-if="hasSearchBtn" class="mg-search-box">
      <slot name="SearchContent"></slot>
      <slot name="SearchBtn">
        <div class="top20">
          <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
          <el-button size="small" round @click="reset">重 置</el-button>
        </div>
      </slot>
    </div>

    <div class="mg-operation-box">
      <slot name="ActionBtn"></slot>
    </div>

    <div class="mg-result-box">
      <el-table
        @selection-change="handleSelectionChange"
        @sort-change="sortchange"
        v-loading="table.listLoading"
        :data="tableData"
        ref="multipleTable"
        stripe
        :default-sort="{ prop: 'Weight', order: 'descending' }"
      >
        <slot name="TableContent"></slot>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
export default {
  name: "custom-table",
  components: {
    Pagination
  },
  data() {
    return {
      defaultSearchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: []
    };
  },
  props: {
    hasSearchBtn: {
      type: Boolean,
      default: () => {
        return true;
      }
    },
    value: {
      type: Object
    },
    SearchFun: {
      type: Function,
      default: null
    }
  },
  methods: {
    sortchange(v1) {
      this.$emit("sort-change", v1);
    },
    reset() {
      this.$refs.multipleTable.clearSort();
      for (let item in this.defaultSearchData) {
        this.value[item] = this.defaultSearchData[item];
      }
    },
    async getList(c) {
      if (c) {
        this.value.pageInfo.pageIndex = 1;
        this.value.pageInfo.pageSize = 10;
      }
      var response = await this.SearchFun(this.value);
      if (response.m == 1) {
        this.tableData = response.d ? response.d : [];
        this.table.total = response.c;
      }
      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.value.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    handleSelectionChange(v1) {
      this.$emit("selection-change", v1);
    },
    clearSelection(v1) {
      this.$refs.multipleTable.clearSelection();
    }
  },
  mounted: function () {
    this.value.pageInfo = { pageIndex: 1, pageSize: 10 };
    this.defaultSearchData = JSON.stringify(this.value);
    this.defaultSearchData = JSON.parse(this.defaultSearchData);
    this.getList();
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
  margin-left: 60px;
  margin-bottom: 20px;
}
.mg-search-box {
  border-bottom: 1px solid #e4e7ed;
}
.mg-operation-box {
  border-top: none;
}
</style>>
