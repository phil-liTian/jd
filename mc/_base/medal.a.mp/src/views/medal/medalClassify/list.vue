<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="分类名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.id"
                    clearable
                    filterable
                    placeholder="请选择分类"
                  >
                    <el-option
                      v-for="item in medalClassifyList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" @click="searchFuc" icon="el-icon-search" round
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            @click="addMedalClassify"
            v-if="checkPermission('EditMedalClassify')"
            >新增分类</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="id" label="分类ID" width="100"></el-table-column>
            <el-table-column prop="name" label="分类名称" width="150"></el-table-column>
            <el-table-column prop="rank" label="权重" width="150"></el-table-column>
            <el-table-column prop="desc" label="描述" width="200"> </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
            <el-table-column prop="status" label="状态" width="150">
              <template slot-scope="scope">{{ scope.row.status == 1 ? "启用" : "禁用" }}</template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('EditMedalClassify')"
                  @click="editMedalClassify(scope.row.id)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 1 && checkPermission('UpdateClassifyStatus')"
                  @click="updateStatus(scope.row, 0)"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('UpdateClassifyStatus')"
                  @click="updateStatus(scope.row, 1)"
                  >启用</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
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
import { mapGetters } from "vuex";
import {
  getMedalClassifyList,
  getMedalClassifyDownList,
  updateMedalClassifyStatus
} from "@/api/medalClassify";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: { mallID: this.$store.getters.mallInfo.id },
      formData: {},
      medalClassifyList: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      }
    };
  },
  created() {
    this.getMedalClassifyList();
    this.getMedalClassifyDownList();
  },
  mounted() {},
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  methods: {
    addMedalClassify() {
      this.$router.push({
        name: "MedalClassifyEdit",
        query: { mallID: this.$store.getters.mallInfo.id }
      });
    },

    // 查询勋章分类下拉列表
    async getMedalClassifyDownList() {
      let res = await getMedalClassifyDownList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.medalClassifyList = res.d;
      }
    },

    // 编辑勋章分类
    editMedalClassify(id) {
      this.$router.push({
        name: "MedalClassifyEdit",
        query: { mallID: this.$store.getters.mallInfo.id, id: id }
      });
    },

    // 启用/禁用
    async updateStatus(row, status) {
      let res = await updateMedalClassifyStatus({ id: row.id, status: status });

      if (res.m == 1) {
        this.$message.success("状态修改成功");
        row.status = status;
      } else {
        this.$message.error(res.e);
      }
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getMedalClassifyList();
    },

    // 查询勋章分类列表
    async getMedalClassifyList() {
      this.table.listLoading = false;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      getMedalClassifyList(this.searchData).then(res => {
        this.table.listLoading = false;

        if (res.m) {
          this.table.pageData = res.d.data;
          this.table.totalCount = res.d.totalCount;
        } else {
          this.table.pageData = [];
          this.table.totalCount = 0;
        }
      });
    },

    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getMedalClassifyList();
    }
  }
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>