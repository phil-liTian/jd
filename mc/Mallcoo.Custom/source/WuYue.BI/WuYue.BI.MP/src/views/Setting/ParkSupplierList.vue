<template>
  <div>
    <el-table :data="parkSuppliers">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="SupplierName" label="供应商名称"></el-table-column>
      <el-table-column prop="Updator" label="修改人"></el-table-column>
      <el-table-column prop="UpdateTime" label="修改时间"></el-table-column>
      <el-table-column label="操作">
        <template slot-scope="scope">
          <el-button type="text" @click="edit(scope.row.ID)">编辑</el-button>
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
    pageIndex: function(){
        this.load();
    }
  },
  methods: {
    load() {
      this.InvokeApi('park/parksupplierlist',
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
    edit(id) {
      this.$router.push("/setting/addparksupplier/" + id)
    },
    changePage(page) {
      this.pageIndex = page;
    }
  }
}
</script>

