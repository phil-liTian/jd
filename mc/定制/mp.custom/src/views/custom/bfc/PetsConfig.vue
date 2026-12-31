<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <!-- <el-row>
              <el-col :span="8">
                <el-form-item label="用户手机号">
                  <el-input placeholder="请输入" v-model="searchData.Mobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row> -->
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
              <!-- <el-button size="small" round @click="reset">重 置</el-button> -->
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addPets" type="primary">添加</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Type" label="类型">
              <template slot-scope="{ row }">
                <span v-if="row.Type == 1">宠物类型</span>
                <span v-else-if="row.Type == 2">宠物性别</span>
                <span v-else-if="row.Type == 3">宠物品种</span>
                <span v-else>宠物品种</span>
              </template>
            </el-table-column>
            <el-table-column prop="Key" label="Key"></el-table-column>
            <el-table-column prop="Value" label="Value"></el-table-column>
             <el-table-column prop="ParentKey" label="ParentKey"></el-table-column>
            <el-table-column prop="Creator" label="创建人"></el-table-column>
            <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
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
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetPetsConfigList } from "@/api/bfc-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 0,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
  },
  mounted() {
    this.getList();
  },
  methods: {
    reset() {
      this.searchData = {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    async getList(c) {
      if (c) {
        this.searchData.pageInfo = {
          PageIndex: 1,
          PageSize: 10
        };
      }
      GetPetsConfigList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    delAccount(row) {
      console.log(row);
      this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          DeleteAccount({ id: row.ID }).then(response => {
            if (response.m == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e
              });
            }
          });
        })
        .catch(() => {});
    },
    addPets() {
      this.$router.push({ path: "/a/custom/bfc/AddPetsConfig" , query: { mallId:this.mallId }});
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
