<template>
  <div v-if="permissions.WuYueWeChat_MallList" class="app-container">
    <el-row :gutter="24">
      <el-col :span="18">
        <router-link v-if="permissions.WuYueWeChat_MallList" to="/baseset/addmall/0">
          <el-button type="primary">添加商场</el-button>
        </router-link>
      </el-col>
      <el-col :span="6">
        <!-- <el-input placeholder="请输入商场名称" prefix-icon="el-icon-search" v-model="mallName"></el-input> -->
       <DataFilter v-model="filter" :hidedatetype="true" :daterange="true"></DataFilter>
      </el-col>
    </el-row>
    <br />
    <br />
    <el-table border :data="malls">
      <el-table-column prop="MallID" label="商场ID"></el-table-column>
      <el-table-column prop="MallName" label="商场名称"></el-table-column>
      <el-table-column prop="PinYin" label="商场拼音"></el-table-column>
      <el-table-column width="120" prop="HasSub" :formatter="SubscribeIsHave" label="是否存在订阅号"></el-table-column>
       <el-table-column width="160" prop="SubAppID"  label="订阅号AppId"></el-table-column>
      <el-table-column width="250px;" prop="Creator,CreateTime" label="创建人 / 创建时间">
      <template slot-scope="scope">
      {{scope.row.Creator}} / {{scope.row.CreateTime}}
      </template>
      </el-table-column>
    
      <el-table-column  width="250px;" prop="Updator,UpdateTime" label="修改人 / 修改时间">
      <template slot-scope="scope">
        {{scope.row.Updator}} / {{scope.row.UpdateTime}}
      </template>
      </el-table-column>
    
      <el-table-column label="操作">
        <template slot-scope="scope">
          <el-button type="text" @click="edit(scope.row.MallID)">编辑</el-button>
          <!-- <el-button type="text" @click="del(scope.row)">删除</el-button> -->
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next, jumper"
      :total="total"
      :page-sizes="[5, 10, 15, 20]"
      :page-size="pageSize"
      :current-page="pageIndex"
      @current-change="changePage"
      @size-change="changePageSize($event)"
    ></el-pagination>
  </div>
</template>


<script>
import DataFilter from '@/components/controls/DataFilter'
import { mallList, delMall } from '@/api/mall'
import { checkpermissions } from '@/api/permission'
import { async } from 'q';
export default {
  components: { DataFilter },
  data() {
    return {
        filter: {
        MallIDs: [],
      
      },
      mallInfo: {
        MallID: 0,
        MallName: "",
      },
      mallName: "",
      permissions: {},
      malls: [],
      total: 0,
      pageIndex: 1,
      pageSize: 20,
    }
    
  },
  mounted() {
    this.checkPermissions(this.load);
    //this.ruleForm.ID = Number(this.$route.params.id);
  },
  watch: {
      filter() {
      this.load();
    },
    pageIndex: function () {
      this.load();
    },
    mallInfo: function () {
      this.pageIndex = 1;

      this.load();
    },
  },
  methods: {
      SubscribeIsHave(row, column) {
      return row.HasSub ? "是" : "否";
    },
    async load() {
      console.log("MallIDs:"+this.filter.MallIDs)
      let res = await mallList({ MallIDs: this.filter.MallIDs, PageIndex: this.pageIndex, PageSize: this.pageSize });
      this.malls = res.d.Items;
      this.total = res.d.Count;
     
    },
    formatLocation(row, column) {
      return row.Location.Longitude + ',' + row.Location.Latitude;
    },
    formatIsFree(row, column) {
      return row.IsFree ? "否" : "是";
    },
    edit(id) {
      this.$router.push("/baseset/addmall/" + id)
    },
    async del(row) {
      this.$confirm('确定删除商场' + row.ParkName + '吗?', '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'error'
      }).then(async () => {
        let res = await delpark({ ID: row.ID });
        if (res.m == 1) {
          this.pageIndex = 1
          this.$message({
            showClose: true,
            message: '删除成功',
            type: 'success',
          })
          this.load()
          return
        }
        this.$message({
          message: res.e,
          type: 'error',
          duration: 2000,
        })
        this.load();
      }).catch(() => {
      });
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
    async checkPermissions(callback) {
      let res = await checkpermissions(
        {
          Permissions: [
            "WuYueWeChat_MallList",
          ]
        });
      this.permissions = res.d;
      var ispass = false;
      Object.keys(this.permissions).forEach(element => {
        if (this.permissions[element] === true) {
          callback();
          ispass = true;
          return;
        }
      });
      if (ispass === false) {
        this.$message({ message: '没有权限', type: 'error' });
      }
    },
  }
}
</script>

