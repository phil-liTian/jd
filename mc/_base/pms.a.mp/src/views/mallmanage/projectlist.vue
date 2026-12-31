<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目类型">
                  <el-select v-model="searchData.projectGroupType" style="width: 100%" clearable>
                    <el-option :value="1" label="单项目"></el-option>
                    <el-option :value="2" label="集团项目"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目用途">
                  <el-select
                    v-model="searchData.projectEntType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="3" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目关键字">
                  <el-select v-model="searchData.mallID" style="width: 100%" clearable>
                    <el-option
                      v-for="item in mallList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="BI项目组">
                  <el-select v-model="searchData.projectID" style="width: 100%" clearable>
                    <el-option
                      v-for="item in projectList"
                      :key="item.projectId"
                      :label="'[' + item.projectId + ']' + item.projectName"
                      :value="item.projectId"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建时间">
                  <el-date-picker
                    v-model="searchData.createTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建人">
                  <el-input
                    v-model="searchData.operateName"
                    style="width: 100%"
                    placeholder="创建人账号/姓名"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >查询</el-button
              >
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            type="primary"
            plain
            @click="addMall"
            v-if="checkPermission('QuerySimpleProjectAdd')"
            >新增项目组</el-button
          >
        </div>

        <div class="hasloading">
          <div class="mg-result-box">
            <LoadingArea v-show="this.table.listLoading" />
            <el-table v-if="table.pageData.length" :data="table.pageData" stripe>
              <el-table-column prop="projectId" label="BI项目组ID" width="100">
                <template slot-scope="scope">
                  <p>{{ scope.row.projectId == 0 ? "" : scope.row.projectId }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="applyName" label="BI项目名称" width="250"></el-table-column>
              <el-table-column prop="projectGroupType" label="项目类型" width="100">
                <template slot-scope="scope">
                  <span v-if="scope.row.projectGroupType == 1">单项目</span>
                  <span v-if="scope.row.projectGroupType == 2">多项目</span>
                </template>
              </el-table-column>
              <el-table-column prop="mallIds" label="绑定的项目ID" width="250"></el-table-column>
              <el-table-column
                prop="applicantName"
                label="创建人姓名"
                min-width="140"
              ></el-table-column>
              <el-table-column prop="creator" label="创建人账号" min-width="140"></el-table-column>
              <el-table-column prop="createTime" label="创建时间" min-width="200"></el-table-column>
              <el-table-column prop="projectEntType" label="项目用途" width="120">
                <template slot-scope="scope">
                  <p>{{ showEnumData.projectEntType[scope.row.projectEntType] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="openStatus" label="创建状态" width="120"> </el-table-column>

              <el-table-column label="操作" width="120" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    v-if="checkPermission('QuerySimpleProjectGet')"
                    @click="detail(scope.row)"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.projectId > 0 && checkPermission('QuerySimpleProjectEdit')"
                    @click="edit(scope.row)"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="
                      scope.row.projectGroupType == 2 &&
                        scope.row.projectId > 0 &&
                        checkPermission('QuerySimpleProjectBingMall')
                    "
                    @click="bind(scope.row)"
                    >绑定项目</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="
                      scope.row.openStatus == '创建失败' &&
                        checkPermission('QuerySimpleProjectReTry')
                    "
                    @click="tryAgain(scope.row)"
                    >重试创建</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-show="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
    <el-dialog title="绑定项目" :visible="isBindDialog" width="60%" @close="closeBind">
      <el-form
        style="width: 700px; margin: 0 auto"
        ref="form"
        :model="form"
        :rules="rules"
        label-width="230px"
        size="large"
      >
        <el-form-item label="BI项目组ID">
          <span>{{ form.projectId }}(集团项目)</span>
        </el-form-item>
        <el-form-item label="所属集团">
          <span>{{ form.groupName }}</span>
        </el-form-item>
        <el-form-item label="绑定项目 " prop="mallIds">
          <el-select v-model="form.mallIds" placeholder="请选择绑定项目" multiple>
            <el-option
              v-for="item in mallList"
              :key="item.id"
              :label="'[' + item.id + ']' + item.name"
              :value="item.id"
            />
          </el-select>
        </el-form-item>
      </el-form>

      <div slot="footer" class="dialog-footer">
        <el-button @click="isBindDialog = false">取消</el-button>
        <el-button type="primary" @click="saveBind">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getProjectList, bindMall, reTry, queryProjectDetailV2 } from "@/api/mallmanage";
import { getSimpleSelectedList } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
export default {
  name: "malllist",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        projectEntType: "",
        projectGroupType: "",
        mallID: "",
        projectID: "",
        createTime: "",
        startTime: "",
        endTime: "",
        operateName: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      projectList: [],
      mallList: [],
      showEnumData: "",
      isBindDialog: false,
      form: {
        id: null,
        projectId: null,
        groupIds: [],
        groupName: "",
        mallIds: ""
      },
      rules: {
        mallIds: [{ required: true, message: "请选择绑定项目", trigger: "blur" }]
      }
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.searchHandle();
    this.getProjectList();
    this.getMallList();
  },
  computed: {},
  methods: {
    async getProjectList() {
      let submitdata = {};
      let res = await getSimpleSelectedList(submitdata);
      this.projectList = res.d.data || {};
    },
    async getMallList() {
      let submitdata = {};
      let res = await getMallBriList(submitdata);
      this.mallList = res.d.data || {};
    },
    resetSearchData() {
      this.searchData.mallEntType = "";
      this.searchData.status = "";
      this.searchData.mallID = "";
      this.searchData.projectGroupType = "";
      this.searchData.createTime = "";
      this.searchData.startTime = "";
      this.searchData.endTime = "";
      this.searchData.operateName = "";
      this.searchHandle();
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getProjectApplyList();
    },
    async getProjectApplyList() {
      let submitdata = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      if (submitdata.createTime) {
        submitdata.startTime = submitdata.createTime[0] + " 00:00:00";
        submitdata.endTime = submitdata.createTime[1] + " 23:59:59";
      }
      let res = await getProjectList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data || [];
      this.table.total = totalCount || 0;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getProjectApplyList();
    },

    // 查看详情
    detail(row) {
      this.$router.push({
        name: "projectdetail",
        query: { id: row.id }
      });
    },
    edit(row) {
      this.$router.push({
        name: "projectadd",
        query: { id: row.id }
      });
    },
    async bind(row) {
      this.isBindDialog = true;
      let req = {
        id: row.id
      };

      let res = await queryProjectDetailV2(req);
      this.form = res.d.data || {};
      if (this.form.mallIds == "" || this.form.mallIds == null) {
        this.form.mallIds = null;
      } else {
        this.form.mallIds = this.form.mallIds.split(",").map(Number);
      }
    },
    async saveBind() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        let req = {
          id: this.form.id,
          projectId: this.form.projectId,
          mallIds: this.form.mallIds
        };
        let res = await bindMall(req);
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("保存成功");
          this.isBindDialog = false;
          this.getProjectApplyList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    closeBind() {
      this.isBindDialog = false;
    },
    async tryAgain() {
      let req = {
        projectApplyId: row.id
      };

      let res = await reTry(req);
      if (res.m == 1 && res.d.bizCode == 1) {
        this.$message.success("重新提交成功，请稍后查询开通状态！");
      } else {
        this.$message.error(res.d.msg);
      }
    },
    addMall() {
      this.$router.push({
        name: "projectadd"
      });
    }
  }
};
</script>
