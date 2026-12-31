<template>
  <div class="app-container">
    <div>
      <el-form ref="form" label-width="80px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="项目名称">
              <el-select v-model="searchParam.Title" clearable>
                <el-option value="用户信息"></el-option>
                <el-option value=""></el-option>
                <el-option value="图文信息"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="导出状态">
              <el-select v-model="searchParam.Status" clearable>
                <el-option label="导出成功" value="1"></el-option>
                <el-option label="导出中" value="0"></el-option>
                <el-option label="导出失败" value="-1"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="createTime"
                type="daterange"
                range-separator="~"
                value-format="yyyy-MM-dd"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                @change="createTimeChange"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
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
      createTime: '',
      searchParam: {
        Title: '',
        StartTime: '',
        EndTime: '',
        Status: '',
      },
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
    },
    createTime: function () {
      if (this.createTime!==null) {
        this.searchParam.StartTime = this.createTime[0] + " 00:00:00";
        this.searchParam.EndTime = this.createTime[1] + " 23:59:59";
      } else {
        this.searchParam.StartTime = '';
        this.searchParam.EndTime = '';
      }
    },
    searchParam: {
      handler(newValue, oldValue) {
        this.search();
      },
      deep: true,
    },
  },
  methods: {
    async load() {
      let res = await downloadcenter({
        Title: this.searchParam.Title,
        StartTime: this.searchParam.StartTime,
        EndTime: this.searchParam.EndTime,
        Status: this.searchParam.Status,
        PageIndex: this.pageIndex,
        PageSize: this.pageSize
      });
      this.parks = res.d.Items;
      this.total = res.d.Count;
    },
    async search() {
      this.pageIndex = 1;
      await this.load();
    },
    createTimeChange() {

    },
    formatDownload(row, column) {
      return row.Location.Longitude + ',' + row.Location.Latitude;
    },
    formatIsFree(row, column) {
      return row.IsFree ? "否" : "是";
    },
    async download(id) {
      let res = await download({ ID: id })
       const link = document.createElement('a')
      link.href = process.env.VUE_APP_BASE_API + 'oss/file/' + id + '/' + res.d
      //console.log(link.href);
      link.click();
      //window.open(res.d);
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

