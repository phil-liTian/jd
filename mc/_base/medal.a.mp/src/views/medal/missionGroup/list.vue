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
                <el-form-item label="分组名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.id"
                    clearable
                    filterable
                    placeholder="请选择分组"
                  >
                    <el-option
                      v-for="item in missionGroupList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.missionId"
                    clearable
                    filterable
                    placeholder="请选择任务"
                  >
                    <el-option
                      v-for="item in missionList"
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
            v-if="checkPermission('EditMissionGroup')"
            type="primary"
            @click="addMissionGroup"
            >新增分组</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="id" label="分组ID" width="80"></el-table-column>
            <el-table-column prop="name" label="分组名称" width="150"></el-table-column>
            <el-table-column prop="missionIds" label="分组选择" width="300">
              <template slot-scope="scope">{{ convertMissions(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="rank" label="权重" width="80"></el-table-column>
            <el-table-column prop="showStartTime" label="有效时间" width="300"
              ><template slot-scope="scope">{{ convertEffectiveTime(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="150"></el-table-column>
            <el-table-column prop="status" label="状态" width="100">
              <template slot-scope="scope">{{ convertStatus(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="editMissionGroup(scope.row.id)"
                  v-if="
                    (scope.row.status == 0 || checkIsEffective(scope.row)) &&
                    checkPermission('EditMissionGroup')
                  "
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.status == 1 &&
                    !checkIsEffective(scope.row) &&
                    checkPermission('UpdateMissionGroupStatus')
                  "
                  @click="updateStatus(scope.row, 0)"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.status == 0 &&
                    !checkIsEffective(scope.row) &&
                    checkPermission('UpdateMissionGroupStatus')
                  "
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
import { getAllMissionList } from "@/api/mission";
import {
  getMissionGroupList,
  getMissionGroupDownList,
  updateMissionGroupStatus
} from "@/api/missionGroup";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: { mallID: this.$store.getters.mallInfo.id },
      formData: {},
      missionList: [],
      missionGroupList: [],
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
    this.getMissionGroupList();
    this.getMissionList();
    this.getMissionGroupDownList();
  },
  mounted() {},
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  methods: {
    addMissionGroup() {
      this.$router.push({
        name: "MissionGroupEdit",
        query: { mallID: this.$store.getters.mallInfo.id }
      });
    },

    // 查询任务下拉列表
    async getMissionList() {
      let res = await getAllMissionList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
      }
    },

    // 查询任务分组下拉列表
    async getMissionGroupDownList() {
      let res = await getMissionGroupDownList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionGroupList = res.d;
      }
    },

    convertMissions(row) {
      let missionIdArray = row.missionIds.split(",").map(Number);
      let missions = "";
      for (let missionId of missionIdArray) {
        var mission = this.missionList.find(n => n.id == missionId);
        if (mission != null) {
          missions = missions + missionId + "+" + mission.name + "，";
        }
      }

      return missions.substring(0, missions.length - 1);
    },

    // 编辑任务分组
    editMissionGroup(id) {
      this.$router.push({
        name: "MissionGroupEdit",
        query: { mallID: this.$store.getters.mallInfo.id, id: id }
      });
    },

    checkIsEffective(row) {
      // 展示类型 1|短期、2|长期
      let showType = row.showType;
      if (showType == 1) {
        var now = new Date();
        var endTime = new Date(row.showEndTime);
        if (now > endTime) {
          return true;
        }
      }

      return false;
    },

    convertEffectiveTime(row) {
      // 展示类型 1|短期、2|长期
      let showType = row.showType;

      if (showType == 1) {
        return row.showStartTime + " - " + row.showEndTime;
      } else {
        return row.showStartTime + " - 永久";
      }
    },

    convertStatus(row) {
      if (this.checkIsEffective(row)) {
        return "已过期";
      }

      //状态 0-禁用 1-启用
      let status = row.status;
      if (status == 1) {
        return "启用";
      } else if (status == 0) {
        return "禁用";
      }
    },

    // 启用/禁用
    async updateStatus(row, status) {
      let res = await updateMissionGroupStatus({ id: row.id, status: status });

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
      this.getMissionGroupList();
    },

    // 查询任务分组列表
    async getMissionGroupList() {
      this.table.listLoading = false;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      getMissionGroupList(this.searchData).then(res => {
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
      this.getMissionGroupList();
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