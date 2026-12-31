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
                <el-form-item label="勋章名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.medalId"
                    clearable
                    filterable
                    placeholder="请选择勋章"
                  >
                    <el-option
                      v-for="item in medalList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="升降级名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.id"
                    clearable
                    filterable
                    placeholder="请选择升降级名称"
                  >
                    <el-option
                      v-for="item in medalGradeDownList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="启用"></el-option>
                    <el-option :value="0" label="禁用"></el-option>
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
            @click="addMedalLevel"
            v-if="checkPermission('AddMedal')"
            >新增升降级关系</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="id" label="ID" width="100"></el-table-column>
            <el-table-column prop="name" label="升降级名称" width="150"></el-table-column>
            <el-table-column label="升降级关系" show-overflow-tooltip>
              <template slot-scope="scope">{{ convertMedalGroup(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="desc" label="操作人/操作时间" width="200">
              <template slot-scope="scope">
                <div>{{ scope.row.updator }}</div>
                <div>
                  {{ scope.row.updateTime }}
                </div>
              </template></el-table-column
            >
            <el-table-column prop="status" label="状态" width="80">
              <template slot-scope="scope">{{ scope.row.status == 1 ? "启用" : "禁用" }}</template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" width="150">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('AddMedal')"
                  @click="editMedalLevel(scope.row.id)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 1 && checkPermission('UpdateStatus')"
                  @click="updateStatus(scope.row, 0)"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('UpdateStatus')"
                  @click="updateStatus(scope.row, 1)"
                  >启用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('DelMedal')"
                  @click="deleteMedalLevel(scope.row, 1)"
                  >删除</el-button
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
import { getMedalDownListByType } from "@/api/medal";
import {
  getMedalLevelList,
  getMedalLevelDownList,
  updateMedalLevelStatus,
  deleteMedalLevel
} from "@/api/medalLevel";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: { mallID: this.$store.getters.mallInfo.id },
      formData: {},
      medalList: [],
      medalGradeDownList: [],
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
    this.getMedalDownListByType();
    this.getMedalLevelDownList();
    this.getMedalLevelList();
  },
  mounted() {},
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  methods: {
    convertMedalGroup(row) {
      let opt = "";

      if (row.medalLevelGroup != null && row.medalLevelGroup.length > 0) {
        row.medalLevelGroup.forEach(element => {
          opt = opt.concat("【" + element.medalID + "】 " + element.medalName + " > ");
        });
      }
      return (opt = opt.substring(0, opt.length - 2));
    },
    addMedalLevel() {
      this.$router.push({
        name: "MedalLevelEdit",
        query: { mallID: this.$store.getters.mallInfo.id }
      });
    },

    // 查询升降级类型的勋章
    async getMedalDownListByType() {
      let res = await getMedalDownListByType({ mallID: this.$route.query.mallID, type: 1 });
      if (res.m == 1) {
        this.medalList = res.d;
      }
    },

    // 查询升降级勋章下拉列表
    async getMedalLevelDownList() {
      let res = await getMedalLevelDownList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.medalGradeDownList = res.d;
      }
    },

    // 编辑勋章升降级
    editMedalLevel(id) {
      this.$router.push({
        name: "MedalLevelEdit",
        query: { mallID: this.$store.getters.mallInfo.id, id: id }
      });
    },

    // 启用/禁用
    async updateStatus(row, status) {
      let res = await updateMedalLevelStatus({ id: row.id, status: status });

      if (res.m == 1) {
        this.$message.success("状态修改成功");
        row.status = status;
      } else {
        this.$message.error(res.e);
      }
    },

    // 删除
    async deleteMedalLevel(row) {
      let res = await deleteMedalLevel({ id: row.id });
      if (res.m == 1) {
        this.$message.success("删除成功");
        this.getMedalLevelList();
      } else {
        this.$message.error(res.e);
      }
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getMedalLevelList();
    },

    // 查询勋章升降级列表
    async getMedalLevelList() {
      this.table.listLoading = false;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      getMedalLevelList(this.searchData).then(res => {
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
      this.getMedalLevelList();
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