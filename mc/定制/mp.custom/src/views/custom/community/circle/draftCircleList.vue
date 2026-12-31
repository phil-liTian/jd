<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="塘id">
                  <el-input v-model="searchData.CircleNo" clearable></el-input>
                </el-form-item>
                <!-- <el-form-item label="商户Id">
                  <el-input
                    placeholder="输入商家名称或商家id"
                    v-model="searchData.ShopName"
                    clearable
                  >
                  </el-input>
                </el-form-item> -->
              </el-col>
              <el-col :span="8">
                <el-form-item label="塘名称">
                  <el-input v-model="searchData.CircleName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请塘类型">
                  <el-select v-model="searchData.Type" placeholder="申请塘类型" clearable style="width:100%">
                    <el-option label="店铺塘" value="2"> </el-option>
                    <el-option label="店铺分塘" value="3"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
                <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.AuditStatus" placeholder="状态" clearable style="width:100%">
                    <el-option
                     label="驳回" value="-3"
                    >
                    </el-option>
                    <el-option
                     label="已撤销" value="-2"
                    >
                    </el-option>
                    <el-option
                     label="不通过" value="-1"
                    >
                    </el-option>
                     <el-option
                     label="待审核" value="0"
                    >
                    </el-option>
                         <el-option
                     label="审核通过" value="1"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <!-- <div class="mg-operation-box">
          <el-button plain size="small" @click="add" type="primary">新增</el-button>
        </div> -->

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="CircleNo" label="塘id" align="center"  width="100"></el-table-column>
            <el-table-column
              prop="Name"
              label="塘名称"
              align="center"
              width="100"
            ></el-table-column>
            <el-table-column prop="UserId" label="塘主id" align="center"></el-table-column>
            <el-table-column prop="NickName" label="塘主昵称" align="center" width="120"></el-table-column>
            <el-table-column prop="Type" label="申请塘类型" align="center" width="100">
              <template slot-scope="{ row }">
                {{ typeData[row.Type] }}
              </template>
            </el-table-column>
                        <el-table-column prop="ShopId" label="商户id">
              <template slot-scope="{ row }">
                {{ row.ShopInfo ? row.ShopInfo.Id : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="ShopName" label="商户名称" width="160">
              <template slot-scope="{ row }">
                {{ row.ShopInfo ? row.ShopInfo.Name : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="申请时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="AuditStatus" label="状态">
              <template slot-scope="{ row }">
                <el-link :type="auditStatusTypeData[row.AuditStatus]"
                  >{{ auditStatusData[row.AuditStatus] }}</el-link
                >
              </template>
            </el-table-column>
            <el-table-column prop="ApplyType" label="申请类型">
              <template slot-scope="{ row }">
                {{ row.ApplyType == 1 ? "创建申请" : row.ApplyType == 2 ? "变更申请" : "" }}
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="操作时间/操作人" width="250">
              <template slot-scope="{ row }">
                <span v-if="row.AuditStatus != 0">
                  {{ $moment(row.AuditInfo.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}/{{
                    row.AuditInfo.operatorName
                  }}
                </span>
                <span v-else> -- </span>
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="备注" width="200">
              <template slot-scope="{ row }">
                <span v-if="row.AuditStatus != 0">
                  {{ row.Remarks }}
                </span>
                <span v-else> -- </span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="edit(row.ID)"
                  v-if="row.AuditStatus == 0"
                  >审核</el-button
                >
                <el-button type="text" size="small" @click="edit(row.ID)" v-else>查看</el-button>
              </template>
            </el-table-column>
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
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import { getDraftCirclePage, getSelectTag } from "@/api/community-api";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload, customSystem },
  data() {
    return {
      searchData: {
        CircleNo: "",
        CircleName: "",
        Type:"",
        AuditStatus:"",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Thumbnail: "",
        TagNo: "",
        Id: ""
      },
      dialogTitle: "",
      shopData: [],
      typeData: {
        1: "玩家塘",
        2: "店铺塘",
        3: "店铺分塘"
      },
      auditStatusData: {
        "-3":"•驳回",
        "-2":"•已撤销",
        "-1": "•不通过",
        0: "•待审核",
        1: "•正常"
      },
      auditStatusTypeData: {
        "-3":"info",
        "-2":"info",
        "-1": "danger",
        0: "primary",
        1: "success"
      },
      tagData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getSelectTag()
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getDraftCirclePage(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    edit(id) {
      this.$router.push(`draftCircleEdit?mallid=${this.mallId}&id=${id}`);
    },
    getSelectTag() {
      getSelectTag({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.tagData = _.cloneDeep(res.d.data);
            }
          } else {
            this.tagData = [];
          }
        } else {
          this.tagData = [];
        }
      });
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
