<template>
  <div>
    <div class="mg-box">
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large">
            <el-row :gutter="0">
              <el-col :span="8">
                <el-form-item label="勋章名称">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.id"
                    clearable
                    filterable
                    placeholder="请选择勋章"
                  >
                    <el-option
                      v-for="item in medalDownList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关联任务">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.missionID"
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
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.status"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="0">
              <el-col :span="8">
                <el-form-item label="勋章分类">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.classifyID"
                    clearable
                    filterable
                    placeholder="请选择分类"
                  >
                    <el-option
                      v-for="item in classifyList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="medalType == 1">
                <el-form-item label="勋章等级">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.level"
                    clearable
                    filterable
                    placeholder="请选择勋章等级"
                  >
                    <el-option label="level1" :value="1"> </el-option>
                    <el-option label="level2" :value="2"> </el-option>
                    <el-option label="level3" :value="3"> </el-option>
                    <el-option label="level4" :value="4"> </el-option>
                    <el-option label="level5" :value="5"> </el-option>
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
            v-if="medalType == 0 && checkPermission('AddMedal')"
            type="primary"
            @click="addDialog"
            >+新增标准勋章</el-button
          >
          <el-button
            plain
            size="small"
            v-if="medalType == 1 && checkPermission('AddMedal')"
            type="primary"
            @click="addDialog"
            >+新增升降级勋章</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="id" label="勋章ID" width="80"></el-table-column>
            <el-table-column prop="name" label="勋章名称" width="180"></el-table-column>
            <el-table-column prop="desc" label="有效时段" width="180">
              <template slot-scope="scope">
                <div>{{ scope.row.showStartTime }}</div>
                <div>{{ scope.row.showEndTime }}</div>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="勋章说明" width="180" :show-overflow-tooltip="true">
              <template slot-scope="scope"> <div v-html="scope.row.desc"></div></template>
            </el-table-column>
            <el-table-column prop="level" label="勋章等级" width="80" v-if="medalType == 1">
              <template slot-scope="scope">{{ convertMedalLevel(scope.row.level) }}</template>
            </el-table-column>
            <el-table-column prop="type" label="勋章类型" width="100">
              <template slot-scope="scope">{{
                scope.row.type == 0 ? "标准勋章" : "升降级勋章"
              }}</template>
            </el-table-column>
            <el-table-column label="关联任务" width="210" :show-overflow-tooltip="true">
              <template slot-scope="scope">{{ convertMission(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="rank" label="权重" width="80"></el-table-column>
            <el-table-column prop="rank" label="勋章分类" width="150">
              <template slot-scope="scope">{{ convertMedalClassify(scope.row) }}</template>
            </el-table-column>
            <el-table-column
              prop="remark"
              label="备注"
              width="180"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column prop="status" label="发布状态" width="100">
              <template slot-scope="scope">{{ convertStatus(scope.row.status) }}</template>
            </el-table-column>
            <el-table-column prop="operation" fixed="right" label="操作" min-width="180">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="checkPermission('AddMedal')"
                  @click="editDialog(scope.row.id)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('DelMedal')"
                  @click="confirmDelMedal(scope.row.id)"
                  >删除</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 1 && checkPermission('UpdateStatus')"
                  @click="updateStatus(scope.row.id, 0)"
                  >冻结</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.status == 0 && checkPermission('UpdateStatus')"
                  @click="updateStatus(scope.row.id, 1)"
                  >启用</el-button
                >
                <el-button
                  v-if="checkPermission('AddMedal')"
                  @click="copyMedal(scope.row.id)"
                  type="text"
                  size="small"
                  >复制</el-button
                >
                <el-button
                  v-if="checkPermission('AddMedal')"
                  @click="viewGetDetail(scope.row.id, scope.row.type)"
                  type="text"
                  size="small"
                  >勋章获取明细
                </el-button>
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
import { getMedalList, delMedal, updateStatus, getMedalDownListByType } from "@/api/medal";
import { getList } from "@/api/mission";
import { getMedalClassifyDownList } from "@/api/medalClassify";
import { getMedalList as getMedalDownList } from "@/api/medaluser";
export default {
  name: "medalList",
  components: { Pagination },
  props: {
    medalType: {
      type: Number | String,
      default: 0
    }
  },
  data() {
    return {
      searchData: { mallID: this.$store.getters.mallInfo.id },
      formData: {}, //表单数据
      missionList: [],
      medalDownList: [],
      // 升降级勋章列表
      gradeMedalDownList: [],
      classifyList: [],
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
    this.getList();
    this.getMissionList();
    this.getMedalClassifyDownList();
    this.getMedalDownList();
  },
  mounted() {},
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  methods: {
    addDialog() {
      this.$router.push({
        name: "MedalEdit",
        query: { mallID: this.$store.getters.mallInfo.id, medalType: this.medalType }
      });
    },
    async getMedalClassifyDownList() {
      let res = await getMedalClassifyDownList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.classifyList = res.d;
      }
    },
    async getMissionList() {
      let res = await getList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
      }
    },
    async getMedalDownList() {
      let res = await getMedalDownListByType({
        mallID: this.$route.query.mallID,
        type: this.medalType
      });
      if (res.m == 1) {
        this.medalDownList = res.d;
      }
    },
    viewGetDetail(id, type) {
      this.$router.push({
        name: "MedalGetDetail",
        query: { id: id, mallID: this.mallId, type: type }
      });
    },
    convertMission(row) {
      var opt = ",";
      if (row.missionOperation != null) {
        opt = row.missionOperation.indexOf("&&") > -1 ? "(且)" : "(或)";
      }
      if (row.missionIDs != null && row.missionIDs.length > 0) {
        return row.missionIDs
          .map(item => {
            var mission = this.missionList.find(n => n.id == item);
            if (mission != null) {
              return mission.name;
            }
          })
          .join(opt);
      } else {
        return "未关联";
      }
    },
    convertMedalClassify(row) {
      let classifyID = row.classifyID;

      var medalClassify = this.classifyList.find(n => n.id == classifyID);
      if (medalClassify != null) {
        return medalClassify.id + "-" + medalClassify.name;
      }

      return "未关联";
    },
    convertMedalLevel(level) {
      if (level != null) {
        return "level" + level;
      }
      return "无升降级";
    },
    editDialog(id) {
      this.$router.push({
        name: "MedalEdit",
        query: { mallID: this.$store.getters.mallInfo.id, id: id }
      });
    },
    confirmDelMedal(id) {
      this.$confirm("删除后无法恢复, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.delMedal(id);
        })
        .catch(() => {});
    },
    async delMedal(id) {
      let res = await delMedal({ id: id });

      if (res.m == 1) {
        this.$message.success("删除成功");
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    async updateStatus(id, status) {
      let res = await updateStatus({ id: id, status: status });

      if (res.m == 1) {
        this.$message.success("状态修改成功");
        this.getList();
      } else {
        // 这里不知道为什么错误提示会出现两次，注释了之后就好了，先观察下
        // this.$message.error(res.e);
      }
    },
    convertStatus(status) {
      if (status == 1) {
        return "启用";
      } else if (status == 0) {
        return "冻结";
      }
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    async getList() {
      this.table.listLoading = false;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.searchData.type = this.medalType;

      getMedalList(this.searchData).then(res => {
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
      this.getList();
    },
    copyMedal(id) {
      this.$router.push({
        name: "MedalEdit",
        query: { mallID: this.mallId, id: id, copyFlag: true }
      });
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