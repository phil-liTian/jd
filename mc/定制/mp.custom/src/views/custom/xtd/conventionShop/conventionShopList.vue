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
                <el-form-item label="商户名称">
                  <el-input v-model="searchData.ShopName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业态">
                  <el-select v-model="searchData.TypeId" placeholder="请选择" clearable>
                    <el-option v-for="item in oneLevelCategory" :key="item.Code" :label="item.Name" :value="item.Code">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="状态" clearable>
                    <el-option
                      label="启用"
                      :value="1"
                    >
                    </el-option>
                      <el-option
                      label="禁用"
                      :value="0"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addShop()">新增商户</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="ID" width="80" align="center"></el-table-column>
            <el-table-column prop="ShopId" label="商户ID" width="120"> </el-table-column>
            <el-table-column prop="ShopName" label="商户名称"> </el-table-column>
            <el-table-column prop="CommercialTypeName" label="业态"> </el-table-column>
            <el-table-column prop="ShopLogo" label="logo">
              <template slot-scope="{ row }">
                <el-image :src="formatImgUrl(row.ShopLogo)" v-if="row.ShopLogo"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="ShopPhoto" label="头图">
              <template slot-scope="{ row }">
                <el-image :src="formatImgUrl(row.ShopPhoto)" v-if="row.ShopPhoto"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="" label="关键信息状况">
              <template slot-scope="{ row }" formatter>
                {{ getInfoStatus(row) }}
              </template>
            </el-table-column>
            <el-table-column label="状态" width="120">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="修改人/修改时间">
              <template slot-scope="{ row }">
                {{ `${row.Updator}/${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="150" label="操作" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editShop(row.ID)">编辑</el-button>
                <el-button type="text" size="small" @click="offShop(row.ID, row.ShopName)" v-if="row.Status == 1">禁用
                </el-button>
                <el-button type="text" size="small" @click="onlineShop(row.ID, row.ShopName)" v-if="row.Status == 0">启用
                </el-button>
                <el-button type="text" size="small" @click="deleteShop(row.ID, row.ShopName)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <select-shop @OK="selectShopOk" v-model="seleceShop" v-if="showSelectShop" :filterValue="filterData"
      @Close="selectShopClose"></select-shop>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import selectShop from "@/components/selectShopV2";
import { formatImgUrl, uploadSuccess } from "@/utils";
import {
  addGreenConventionShop,
  getConventionShopList,
  updateGreenConventionShopStatus,
  getGreenConventionShopIds,
  getMallCategoryList
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime, selectShop },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        ShopName: "",
        Status: "",
        TypeId: ""
      },
      addShopFormData: {
        ShopIds: []
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "启用",
        0: "禁用"
      },
      seleceShop: [],
      showSelectShop: false,
      oneLevelCategory: [],
      filterData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getMallCategoryList();
  },
  methods: {
    getInfoStatus(row) {
      var list = [];
      if (!row.ShopLogo) {
        list.push("缺logo")
      }
      if (!row.ShopPhoto) {
        list.push("缺头图")
      }
      if (!row.Introduce) {
        list.push("缺介绍")
      }
      if (list.length <= 0) {
        return "完整"
      }
      return list.join("、")
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addShop() {
      this.getGreenConventionShopIds();
      this.seleceShop = [];
      this.showSelectShop = true;
    },
    selectShopClose() {
      this.showSelectShop = false;
    },
    selectShopOk() {
      if (this.seleceShop.length === 0) {
        this.$message.warning("未选择商户");
      }
      var shopIds = [];
      this.seleceShop.forEach(x => {
        shopIds.push(x.id);
      });
      this.addShopFormData = {
        mallId: this.mallId,
        ShopIds: shopIds
      };
      this.addGreenConventionShop();
    },
    addGreenConventionShop() {
      addGreenConventionShop({ ...this.addShopFormData }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.$message.success("添加成功!");
            this.showSelectShop = true;
            this.getList(1);
          } else {
            this.$message.error(response.d.msg);
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试！");
        }
      });
    },
    editShop(id) {
      this.$router.push(`conventionShopEdit?mallid=${this.mallId}&id=${id}`);
    },
    donationRecord(id) {
      if (id) {
        this.$router.push(`donationRecord?mallid=${this.mallId}&projectId=${id}`);
      } else {
        this.$router.push(`donationRecord?mallid=${this.mallId}`);
      }
    },
    offShop(id, name) {
      this.$confirm(`将对【${name}】执行禁用操作, 是否确认?`, "下线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenConventionShopStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("禁用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    onlineShop(id, name) {
      this.$confirm(`将对【${name}】执行启用操作, 是否确认?`, "上线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenConventionShopStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("启用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    deleteShop(id, name) {
      this.$confirm(`将对【${name}】执行删除操作, 是否确认?`, "上线", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenConventionShopStatus({ id: id, status: -1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => { });
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getConventionShopList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    getMallCategoryList() {
      getMallCategoryList({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.oneLevelCategory = response.d.data || [];
            } else {
              // this.$message.error(response.d.msg);
            }
          } else {
            // this.$message.error(response.e);
          }
        })
        .catch(() => { });
    },
    getGreenConventionShopIds() {
      getGreenConventionShopIds({}).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          var data = res.d.data || [];
          var resData = data.map(function (item) {
            return {
              id: item,
              name: ""
            };
          });
          this.filterData = resData;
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

.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
