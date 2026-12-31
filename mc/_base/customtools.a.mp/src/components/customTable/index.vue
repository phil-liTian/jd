<template>
  <div class="mg-con-box">
    <div class="mg-search-box">
      <slot name="SearchContent"></slot>
      <slot name="SearchBtn">
        <el-form label-width="120px" size="large">
          <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList(1)" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </slot>
    </div>

    <div class="mg-operation-box">
      <slot name="ActionBtn"></slot>
    </div>

    <div class="mg-result-box">
      <el-table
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
      this.$emit("sort-change",v1);
    },
    reset() {
      this.$refs.multipleTable.clearSort();
      for (let item in this.defaultSearchData) {
        this.value[item] = this.defaultSearchData[item];
      }
    },
    async getList(c) {
      if (c) {
        this.value.pageInfo.PageIndex = 1;
        this.value.pageInfo.PageSize = 10;
      }
      this.SearchFun(this.value).then(response => {
        if (response.m == 1) {
          this.tableData = response.d?response.d:[];
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.value.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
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
</style>>
