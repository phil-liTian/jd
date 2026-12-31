<template>
  <div>
    <el-button type="primary" @click="GotoPage('/setting/addpark')">新增车场</el-button>
    <el-table :data="parkSuppliers">
      <el-table-column prop="MallID" label="商场ID"></el-table-column>
      <el-table-column prop="MallName" label="商场名称"></el-table-column>
      <el-table-column prop="ParkName" label="车场名称"></el-table-column>
      <el-table-column prop="Location" :formatter="formatLocation" label="车场中心坐标"></el-table-column>
      <el-table-column prop="SupplierName" label="车场供应商"></el-table-column>
      <el-table-column prop="ParkName" :formatter="formatIsFree" label="是否收费"></el-table-column>
      <el-table-column prop="ParkName" label="总车位数"></el-table-column>
      <el-table-column label="操作">
        <template slot-scope="scope">
          <el-button type="text" @click="edit(scope.row.ID)">编辑</el-button>
          <el-button type="text" @click="del(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="prev, pager, next"
      :total="total"
      :page-size="pageSize"
      @current-change="changePage"
    ></el-pagination>
  </div>
</template>


<script>
export default {
  data() {
    return {
      parkSuppliers: [],
      total: 0,
      pageIndex: 1,
      pageSize: 5,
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
    load() {
      this.InvokeApi('park/parklist',
        { PageIndex: this.pageIndex, PageSize: this.pageSize }, {
          successCallback: res => {
            this.parkSuppliers = res.d.Items;
            this.total = res.d.Count;
          },
          errorCallback: res => {
            console.log(res.e);
          }
        })
    },
    formatLocation(row, column) {
      return row.Location.Longitude + ',' + row.Location.Latitude;
    },
    formatIsFree(row, column) {
      return row.IsFree ? "否" : "是";
    },
    edit(id) {
      this.$router.push("/setting/addpark/" + id)
    },
    del(row) {

    },
    changePage(page) {
      this.pageIndex = page;
    }
  }
}
</script>

