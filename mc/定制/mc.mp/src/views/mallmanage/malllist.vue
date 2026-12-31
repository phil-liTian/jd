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
                <el-form-item label="使用环境">
                  <el-select v-model="searchData.mallType" style="width: 100%" clearable>
                    <el-option value="" label="全部"></el-option>
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    @change="onStatusChange"
                  >
                    <el-option :value="0" label="冻结"></el-option>
                    <el-option :value="1" label="正常"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keywords"
                    style="width: 100%"
                    placeholder="项目名称/ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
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
        <div class="mg-operation-box" v-if="!isDycPAAS">
          <el-button type="primary" plain @click="addMall">新增项目</el-button>
        </div>

        <div class="hasloading">
          <div class="mg-result-box">
            <LoadingArea v-show="this.table.listLoading" />
            <el-table v-if="table.pageData.length" :data="table.pageData" stripe>
              <el-table-column prop="id" label="项目ID" width="100">
                <template slot-scope="scope">
                  <span>{{ scope.row.id == 0 ? "" : scope.row.id }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="name" label="项目名称" width="250"></el-table-column>
              <el-table-column
                prop="mainID"
                label="组织编号"
                min-width="140"
                v-if="isDycPAAS"
              ></el-table-column>
              <el-table-column prop="creator" label="创建人" min-width="140"></el-table-column>
              <el-table-column prop="createTime" label="创建时间" min-width="200"></el-table-column>
              <el-table-column prop="updator" label="修改人" min-width="140"></el-table-column>
              <el-table-column prop="updateTime" label="修改时间" min-width="200"></el-table-column>
              <el-table-column prop="mallType" label="使用环境" width="120">
                <template slot-scope="scope">
                  <span>{{ showEnumData.mallType[scope.row.mallType] }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="status" label="状态" width="120">
                <template slot-scope="scope">
                  <span v-if="scope.row.status == 0">冻结</span>
                  <span v-if="scope.row.status == 1">正常</span>
                </template>
              </el-table-column>

              <el-table-column label="操作" width="120" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    v-if="checkPermission('QuerySimpleMallManage')"
                    @click="manage(scope.row)"
                    >管理</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="checkPermission('QuerySimpleMallEdit')"
                    @click="edit(scope.row)"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 1 && checkPermission('MallFreeze')"
                    @click="updateStatus(scope.row, 0)"
                    >冻结</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status == 0 && checkPermission('MallUnFreeze')"
                    @click="updateStatus(scope.row, 1)"
                    >解冻</el-button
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
    <el-dialog
      :title="updateData.mallStatus == 0 ? '冻结项目' : '解冻项目'"
      :visible="isDialogShow"
      width="25%"
      @close="isDialogShow = false"
    >
      <span>{{
        updateData.mallStatus == 0 ? "是否确认冻结该项目？" : "是否确认解冻该项目？"
      }}</span>

      <div slot="footer" class="dialog-footer">
        <el-button @click="isDialogShow = false">取消</el-button>
        <el-button type="primary" @click="save">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { freezeMall, getMallList, unfreezeMall } from "@/api/mall/mallapi";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import config from "@/utils/config";
import enumData from "@/utils/enum";
export default {
  name: "malllist",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      isDycPAAS: false, //是否是大悦城PAAS
      searchData: {
        mallType: "",
        status: "",
        statusList: [],
        keywords: "",
        projectGroupType: "",
        createTime: "",
        startTime: "",
        endTime: "",
        operateName: "",
        fields: [
          "_id",
          "Name",
          "MainID",
          "MallType",
          "Status",
          "Creator",
          "CreateTime",
          "Updator",
          "UpdateTime"
        ]
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      showEnumData: "",
      updateData: {
        mallStatus: "",
        mallId: ""
      },

      isDialogShow: false
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.isDycPAAS =
      config.mpHost == "mp-crm.grandjoy.com" ||
      config.mpHost == "mp-crm-t.grandjoy.com";
    if (this.checkPermission("MallList")) {
      this.searchHandle();
    }
  },
  computed: {},
  methods: {
    onStatusChange() {
      let status = this.searchData.status;
      if (status !== "" && status !== null) {
        this.searchData.statusList = [status];
      } else {
        this.searchData.statusList = [];
      }
    },
    resetSearchData() {
      this.searchData.mallType = "";
      this.searchData.status = "";
      this.searchData.statusList = [];
      this.searchData.keywords = "";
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
      this.getMallApplyList();
    },
    async getMallApplyList() {
      let submitdata = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      if (submitdata.createTime) {
        submitdata.startTime = submitdata.createTime[0] + " 00:00:00";
        submitdata.endTime = submitdata.createTime[1] + " 23:59:59";
      }
      let res = await getMallList(submitdata);
      let { bizCode, data, msg } = res.d || {},
        { data: list, totalCount } = data || {};
      this.table.listLoading = false;
      if (bizCode == 1) {
        this.table.pageData = list || [];
        this.table.total = totalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getMallApplyList();
    },

    async updateStatus(row, mallStatus) {
      this.updateData.mallId = row.id;
      this.updateData.mallStatus = mallStatus;
      this.isDialogShow = true;
    },
    async save() {
      let req = {
        mallId: this.updateData.mallId,
      };

      let res = this.updateData.mallStatus == 0
        ? await freezeMall(req)
        : await unfreezeMall(req);
      if (res.m == 1 && res.d.bizCode == 1) {
        this.$message.success(this.updateData.mallStatus == 0 ? "已冻结" : "已解冻");
        this.getMallApplyList();
      } else {
        if (res.e != null) {
          this.$message.error(res.e);
        } else {
          this.$message.error(res.d.msg);
        }
      }
      this.isDialogShow = false;
    },
    //管理
    manage(row) {
      window.open(`${config.mpBase}/a/home/mall/index?mallID=${row.id}`);
    },
    //编辑
    edit(row) {
      window.open(`${config.mpAdminUrl}/Mall/BasicSetting?mallID=${row.id}&groupID=4`);
    },
    addMall() {
      this.$router.push({
        name: "malladd"
      });
    }
  }
};
</script>
