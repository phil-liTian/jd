<template>
  <div class="mg-con-box">
    <div v-if="hasSearchBtn" class="mg-search-box">
      <slot name="SearchContent"></slot>
      <slot name="SearchBtn">
        <div class="top20">
          <el-button size="small" icon="el-icon-search" round @click="queryHandler">查询</el-button>
          <el-button size="small" icon="el-icon-refresh" round @click="reset">重 置</el-button>
        </div>
      </slot>
    </div>

    <div class="mg-operation-box">
      <slot name="ActionBtn"></slot>
      <el-button plain size="small" v-if="downloadUrl" @click="Export" type="primary"
        >导出</el-button
      >
      <el-upload
        class="upload"
        v-if="TouploadUrl"
        :action="TouploadUrl"
        :on-success="uploadFile"
        :show-file-list="false"
      >
        <el-button plain size="small" type="primary">导入</el-button>
      </el-upload>
    </div>

    <div class="mg-result-box" v-if="showTable">
      <el-table
        @select-all="selectall"
        @sort-change="sortChange"
        @selection-change="handleSelectionChange"
        v-loading="table.listLoading"
        :data="tableData"
        ref="multipleTable"
        stripe
        :default-sort="{ prop: 'Weight', order: 'descending' }"
        :row-key="rowkey"
      >
        <slot name="TableContent"></slot>
      </el-table>
    </div>
    <div class="mg-pagination-box" v-if="showTable">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationFunc"
      />
    </div>
    <slot></slot>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { CustomV3request } from "@/api/customv3Api";
import { mapGetters } from "vuex";
export default {
  name: "custom-table",
  computed: {
    ...mapGetters(["mallId"]),
    TouploadUrl() {
      if (this.uploadUrl) {
        return process.env.VUE_APP_CustomV3 + this.uploadUrl + "?mallID=" + this.mallId;
      } else {
        return null;
      }
    }
  },
  components: {
    Pagination
  },
  data() {
    return {
      defaultSearchData: {},
      table: {
        pageIndex: 1,
        pageSize: this.PageSize,
        total: 20,
        listLoading: true
      },
      tableData: []
    };
  },
  props: {
    showTable: {
      type: Boolean,
      default: () => {
        return true;
      }
    },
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
    },
    ResetFun: {
      type: Function,
      default: null
    },
    SortChangeFun: {
      type: Function,
      default: null
    },
    url: {
      type: String,
      default: null
    },
    downloadUrl: {
      type: String,
      default: null
    },
    uploadUrl: {
      type: String,
      default: null
    },
    rowkey: {
      type: String,
      default: null
    },
    PageSize: {
      type: Number,
      default: 10
    },
    LoadInit: {
      type: Function,
      default: null
    }
  },
  methods: {
    queryHandler() {
      this.getList(1);
      this.$emit("query");
    },
    sortChange(v1) {
      if (this.SortChangeFun != null) {
        this.SortChangeFun(v1);
      } else {
        this.$emit("sort-change", v1);
      }
    },
    handleSelectionChange(val) {
      this.$emit("selection-change", val);
    },
    reset() {
      if (this.ResetFun != null) {
        this.ResetFun();
      } else {
        this.$refs.multipleTable.clearSort();
        for (let item in this.defaultSearchData) {
          this.value[item] = this.defaultSearchData[item];
        }
      }
    },
    getList(c) {
      if (c) {
        this.value.pageIndex = 1;
        this.value.pageSize = this.PageSize;
      }
      // this.value.pageModel={
      //   pageIndex:this.value.pageIndex,
      //   pageSize:this.value.pageSize
      // }
      if (this.url) {
        CustomV3request(this.value, this.url).then(response => {
          if (response.m == 1) {
            this.tableData = response.d.data.data ? response.d.data.data : [];
            this.table.total = response.d.data.totalCount;
          }
          this.table.listLoading = false;
        });
      } else {
        this.SearchFun?.(this.value).then(response => {
          if (response.m == 1) {
            if (response.d.data) {
              this.tableData = response.d.data.data ? response.d.data.data : [];
              this.table.total = response.d.data.totalCount;
            } else {
              this.tableData = response.d ? response.d : [];
              this.table.total = response.c;
            }
            if (this.LoadInit) {
              this.LoadInit(this.tableData);
            }
          }
          this.table.listLoading = false;
        });
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.value.pageIndex = this.table.pageIndex;
      this.value.pageSize = this.table.pageSize;
      this.getList();
    },
    Export() {
      let data = { ...this.value };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1] || item[1] === 0) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_CustomV3}${this.downloadUrl}?${parm}`;
    },
    uploadFile(res, file, fileList) {
      if (res.d) {
        this.$message.success("导入成功");
        this.getList();
      } else {
        this.$message.warning(res.e);
      }
    },
    selectall(val) {
      this.$emit("select-all", this.$refs.multipleTable, val);
    }
  },
  mounted: function () {
    this.value.pageIndex = 1;
    this.value.pageSize = this.PageSize;
    this.defaultSearchData = JSON.stringify(this.value);
    this.defaultSearchData = JSON.parse(this.defaultSearchData);
    this.getList(1);
    console.info(this.mallId);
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
  display: flex;
}

.upload {
  margin-left: 10px;
}
</style>
