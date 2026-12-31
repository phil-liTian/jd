<template>
  <div class="app-container">
    <el-table border :data="parks">
      <el-table-column width="150" prop="Title" label="项目名称"></el-table-column>
      <el-table-column width="300" prop="FileName" label="文件名"></el-table-column>
      <el-table-column width="150" prop="CreateTime" label="创建时间"></el-table-column>
      <el-table-column width="150" prop="Creator" label="创建人"></el-table-column>
      <el-table-column width="150" prop="FileCreateTime" label="文件生成时间"></el-table-column>
      <el-table-column prop="Status" label="导出状态"></el-table-column>
      <el-table-column label="操作">
        <template slot-scope="scope">
          <el-button v-if="scope.row.Status==='导出成功'" type="text" @click="download(scope.row.ID)">下载</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next, jumper"
      :total="total"
      :page-sizes="[5, 10, 15, 20]"
      :page-size="pageSize"
      @current-change="changePage"
      @size-change="changePageSize($event)"
    ></el-pagination>
  </div>
</template>


<script>
import { downloadcenter, download } from '@/api/download'
export default {
  data() {
    return {
      parks: [],
      total: 0,
      pageIndex: 1,
      pageSize: 20,
    }
  },
  mounted() {
    //this.ruleForm.ID = Number(this.$route.params.id);
    this.load();
  },
  watch: {
    pageIndex: function () {
      this.load();
    }
  },
  methods: {
    async load() {
      let res = await downloadcenter({ PageIndex: this.pageIndex, PageSize: this.pageSize });
      this.parks = res.d.Items;
      this.total = res.d.Count;
    },
    formatDownload(row, column) {
      return row.Location.Longitude + ',' + row.Location.Latitude;
    },
    formatIsFree(row, column) {
      return row.IsFree ? "否" : "是";
    },
    async download(id) {
      let res = await download({ ID: id })
      window.open(res.d);
    },
    changePage(page) {
      if (this.pageIndex == page) {
        this.load();
      } else {
        this.pageIndex = page;
      }
    },
    changePageSize(pageSize) {
      this.pageSize = pageSize;
      this.changePage(1);
    },
  }
}
</script>

