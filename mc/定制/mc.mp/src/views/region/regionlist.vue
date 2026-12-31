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
                <el-form-item label="省份名称">
                  <el-select
                    v-model="searchData.provinceId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                    @change="selectProvice($event)"
                  >
                    <el-option
                      v-for="item in provinceList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="城市名称">
                  <el-select
                    v-model="searchData.cityId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in cityList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="级别">
                  <el-select
                    v-model="searchData.depth"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option value="" label="全部"></el-option>
                    <el-option :value="1" label="省"></el-option>
                    <el-option :value="2" label="市"></el-option>
                    <el-option :value="3" label="区"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="区域名称/区域ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
                    <el-option :value="-1" label="删除"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" plain @click="addRegion()">新增</el-button>
        </div>

        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              v-if="table.pageData.length"
              :data="table.pageData"
              ref="multipleTable"
              stripe
            >
              <el-table-column prop="id" label="ID" width="100"> </el-table-column>
              <el-table-column prop="name" label="名称" width="150"></el-table-column>
              <el-table-column prop="depth" label="级别" width="150">
                <template slot-scope="scope">
                  {{ depthEnum[scope.row.depth] }}
                </template>
              </el-table-column>
              <el-table-column prop="cityLevel" label="城市等级" min-width="150">
                <template slot-scope="scope" v-if="scope.row.depth == 2">
                  <el-dropdown trigger="click">
                    <span class="el-dropdown-link">
                      {{ scope.row.cityLevel > 0 ? cityLevelEnum[scope.row.cityLevel] : "无"
                      }}<i class="el-icon-arrow-down el-icon--right"></i>
                    </span>
                    <el-dropdown-menu slot="dropdown">
                       <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 11)" type="text" size="small"
                          >新一线城市</el-button
                        ></el-dropdown-item
                      >
                      <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 1)" type="text" size="small"
                          >一线城市</el-button
                        ></el-dropdown-item
                      >
                      <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 2)" type="text" size="small"
                          >二线城市</el-button
                        ></el-dropdown-item
                      >
                      <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 3)" type="text" size="small"
                          >三线城市</el-button
                        ></el-dropdown-item
                      >
                      <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 4)" type="text" size="small"
                          >四线城市</el-button
                        ></el-dropdown-item
                      >
                      <el-dropdown-item
                        ><el-button @click="updateCityLevel(scope.row, 5)" type="text" size="small"
                          >五线城市</el-button
                        ></el-dropdown-item
                      >
                    </el-dropdown-menu>
                  </el-dropdown>
                </template>
              </el-table-column>
              <el-table-column prop="zipCode" label="邮编" min-width="100"></el-table-column>
              <el-table-column prop="hasDeveloped" label="是否是已开发城市" width="150">
                <template slot-scope="scope" v-if="scope.row.depth == 2">
                  <el-dropdown trigger="click">
                    <span class="el-dropdown-link">
                      {{ getIsDeveloped(scope.row.hasDeveloped)
                      }}<i class="el-icon-arrow-down el-icon--right"></i>
                    </span>
                    <el-dropdown-menu slot="dropdown">
                      <el-dropdown-item
                        ><el-button
                          @click="updateHasDevelopFlag(scope.row, true)"
                          type="text"
                          size="small"
                          >是</el-button
                        >
                      </el-dropdown-item>
                      <el-dropdown-item
                        ><el-button
                          @click="updateHasDevelopFlag(scope.row, false)"
                          type="text"
                          size="small"
                          >否</el-button
                        ></el-dropdown-item
                      >
                    </el-dropdown-menu>
                  </el-dropdown>
                </template>
              </el-table-column>
              <el-table-column prop="status" label="状态" width="100">
                <template slot-scope="scope">
                  {{ statusEnum[scope.row.status] }}
                </template>
              </el-table-column>
              <el-table-column prop="createTime" label="创建时间" width="200"> </el-table-column>
              <el-table-column label="操作" width="180" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="editRegion(scope.row)"
                    v-if="checkPermission('RegionEdit')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status != 1 && checkPermission('RegionEdit')"
                    @click="updateRegionStatus(scope.row, 1)"
                    >启用</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status != 0 && checkPermission('RegionEdit')"
                    @click="updateRegionStatus(scope.row, 0)"
                    >冻结</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.status != -1 && checkPermission('RegionEdit')"
                    @click="updateRegionStatus(scope.row, -1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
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
  </div>
</template>

<script>
import {
  getAllRegion,
  getRegionListByLevel,
  getRegionListByParentId,
  updateHasDevelopFlag,
  updateCityLevel,
  updateRegionStatus
} from "@/api/region";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
export default {
  name: "regionlist",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      depthEnum: {
        1: "省",
        2: "市",
        3: "区"
      },
      cityLevelEnum: {
        1: "一线城市",
        2: "二线城市",
        3: "三线城市",
        4: "四线城市",
        5: "五线城市",
        11: "新一线城市"
      },
      statusEnum: {
        1: "正常",
        0: "冻结",
        "-1": "删除"
      },
      searchData: {
        provinceId: null,
        cityId: null,
        keyword: null,
        depth: null,
        status: 1
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      provinceList: [],
      cityList: []
    };
  },
  created() {},
  mounted() {
    this.getProvinceList();
    this.getRegionList();
  },
  computed: {},
  methods: {
    getIsDeveloped(hasDeveloped) {
      if (hasDeveloped == null) {
        return "";
      } else if (hasDeveloped) {
        return "是";
      }

      return "否";
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getRegionList();
    },
    async getRegionList() {
      let submitdata = { ...this.searchData, ...this.table };
      let res = await getAllRegion(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data || [];
      this.table.total = totalCount || 0;
    },
    async getProvinceList() {
      let res = await getRegionListByLevel({ level: 1 });
      let result = res.d || {};
      let { bizCode, data, msg } = result || {};
      this.provinceList = data;
    },
    selectProvice(provinceId) {
      if (provinceId) {
        this.searchData.cityId = null;
        this.getCityList(provinceId);
      } else {
        this.searchData.cityId = null;
        this.cityList = [];
      }
    },
    async getCityList(provinceId) {
      let res = await getRegionListByParentId({ parentId: provinceId });
      let result = res.d || {};
      let { bizCode, data, msg } = result || {};
      this.cityList = data;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getRegionList();
    },
    async updateRegionStatus(row, status) {
      let req = { id: row.id, status: status };
      let res = await updateRegionStatus(req);
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success("更新成功");
        this.getRegionList();
      } else {
        this.$message.error(msg);
      }
    },
    async updateHasDevelopFlag(row, hasDeveloped) {
      if (row.hasDeveloped == hasDeveloped) {
        return;
      }

      let req = { id: row.id, hasDeveloped: hasDeveloped };
      let result = await updateHasDevelopFlag(req);
      let { bizCode, msg } = result.d || {};
      if (bizCode == 1) {
        this.$message.success("更新成功");
        this.getRegionList();
      } else {
        this.$message.error(msg);
      }
    },
    async updateCityLevel(row, cityLevel) {
      if (row.cityLevel == cityLevel) {
        return;
      }

      let req = { id: row.id, cityLevel: cityLevel };
      let result = await updateCityLevel(req);
      let { bizCode, msg } = result.d || {};
      if (bizCode == 1) {
        this.$message.success("更新成功");
        this.getRegionList();
      } else {
        this.$message.error(msg);
      }
    },
    addRegion() {
      this.$router.push({
        name: "region"
      });
    },
    editRegion(row) {
      this.$router.push({
        name: "region",
        query: { id: row.id }
      });
    }
  }
};
</script>
<style>
.el-dropdown-link {
  cursor: pointer;
  color: #409eff;
}
.el-icon-arrow-down {
  font-size: 12px;
}
.demonstration {
  display: block;
  color: #8492a6;
  font-size: 14px;
  margin-bottom: 20px;
}
</style>