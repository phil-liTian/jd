<template>
  <div class="mg-con-box">
    <div v-if="hasSearchBtn" class="mg-search-box">
      <slot name="SearchContent"></slot>
      <slot name="SearchBtn">
        <div class="top20">
          <el-button size="default" plain round type="primary" @click="getList(1)"><el-icon><Search /></el-icon> 查询</el-button>
          <el-button round @click="reset"><el-icon><Refresh /></el-icon> 重置</el-button>
        </div>
      </slot>
    </div>

    <div class="mg-operation-box">

      <slot name="ActionBtn"></slot>
      <el-button plain size="small" v-if="downloadUrl" @click="Export" type="primary">导出</el-button>
      <el-upload class="upload" v-if="TouploadUrl" :action="TouploadUrl" :on-success="uploadFile" :show-file-list="false">
        <el-button plain size="small" type="primary">导入</el-button>
      </el-upload>
    </div>

    <div class="mg-result-box">
      <el-table @select-all="selectall" @sort-change="sortChange" @selection-change="handleSelectionChange" v-loading="table.listLoading"
        :data="tableData || []" ref="multipleTable" stripe border :default-sort="{ prop: 'Weight', order: 'descending' }"
        :row-key="rowkey || 'id'">
        <slot name="TableContent"></slot>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <pagination v-show="table.total > 0" :total="table.total" v-model:page="table.pageIndex" v-model:limit="table.pageSize"
        @pagination="paginationFunc" />
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination/index.vue";
import { CustomV3request } from "@/api/customv3Api";
import { mapGetters } from "vuex";
export default {
  name: "custom-table",
  computed: {
    ...mapGetters(["mallId"]),
    // Vue 3 兼容性：支持 modelValue 和 value
    currentValue() {
      return this.modelValue || this.value;
    },
    TouploadUrl() {
      if (this.uploadUrl && this.mallId) {
        return "/api/paas-custom" + this.uploadUrl + "?mallID=" + this.mallId;
      } else {
        return null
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
    hasSearchBtn: {
      type: Boolean,
      default: () => {
        return true;
      }
    },
    value: {
      type: Object
    },
    modelValue: {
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
    PageSize:{
      type: Number,
      default: 10
    },
    LoadInit:{
      type: Function,
      default: null
    }
  },
  methods: {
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
        this.$refs.multipleTable?.clearSort();
        if (this.currentValue && this.defaultSearchData) {
          for (let item in this.defaultSearchData) {
            this.currentValue[item] = this.defaultSearchData[item];
          }
        }
        // 重置后重新拉取列表数据
        this.getList(true);
      }

    },
    getList(c) {
      if (c && this.currentValue) {
        this.currentValue.pageIndex = 1;
        this.currentValue.pageSize = this.PageSize;
      }
      
      // 确保 tableData 始终是数组
      if (!Array.isArray(this.tableData)) {
        this.tableData = [];
      }
      // this.value.pageModel={
      //   pageIndex:this.value.pageIndex,
      //   pageSize:this.value.pageSize
      // }
      if (this.url) {
        CustomV3request(this.currentValue, this.url).then(response => {
          if (response && response.m == 1) {
            if (response.d && response.d.data) {
              this.tableData = Array.isArray(response.d.data.data) ? response.d.data.data : [];
              this.table.total = response.d.data.totalCount || 0;
            } else {
              this.tableData = [];
              this.table.total = 0;
            }
          } else {
            this.tableData = [];
            this.table.total = 0;
          }
          this.table.listLoading = false;
        }).catch(error => {
          this.tableData = [];
          this.table.total = 0;
          this.table.listLoading = false;
        })
      } else {
        this.SearchFun(this.currentValue).then(response => {
          if (response && response.m == 1) {
            if (response.d && response.d.data) {
              this.tableData = Array.isArray(response.d.data.data) ? response.d.data.data : [];
              this.table.total = response.d.data.totalCount || 0;
            } else if (response.d) {
              this.tableData = Array.isArray(response.d) ? response.d : [];
              this.table.total = response.c || 0;
            } else {
              this.tableData = [];
              this.table.total = 0;
            }
            if(this.LoadInit){
              this.LoadInit( this.tableData );
            }
          } else {
            this.tableData = [];
            this.table.total = 0;
          }
          this.table.listLoading = false;
        }).catch(error => {
          console.error('SearchFun error:', error);
          this.tableData = [];
          this.table.total = 0;
          this.table.listLoading = false;
        });
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      if (this.currentValue) {
        this.currentValue.pageIndex = this.table.pageIndex;
        this.currentValue.pageSize = this.table.pageSize;
      }
      this.getList();
    },
    Export() {
      let data = { ...(this.currentValue || {}) }
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1] || item[1] === 0) {
          return item[0] + '=' + item[1]
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `/api/paas-custom${this.downloadUrl}?${parm}`
    },
    uploadFile(res, file, fileList) {
      if (res.d) {
        this.$message.success("导入成功");
        this.getList();
      } else {
        this.$message.warning(res.e);
      }
    },
    selectall(val){
      this.$emit("select-all",this.$refs.multipleTable,val)
    }

  },
  mounted: function () {
    if (this.currentValue) {
      this.currentValue.pageIndex = 1;
      this.currentValue.pageSize = this.PageSize;
      this.defaultSearchData = JSON.stringify(this.currentValue);
      this.defaultSearchData = JSON.parse(this.defaultSearchData);
    }
    // 使用 nextTick 确保组件完全挂载后再调用 getList
    this.$nextTick(() => {
      this.getList(1);
    });
    console.info(this.mallId)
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
