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
                <el-form-item label="用户手机号">
                  <el-input placeholder="请输入" v-model="searchData.Mobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
              <el-button size="small" round @click="reset">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
            <el-button plain size="small" @click="exportdata" type="primary">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="UID" label="用户ID"></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号" width="200"></el-table-column>
            <el-table-column prop="Mobile" label="会员手机号" width="120"></el-table-column>
            <el-table-column prop="PetAvatar" label="宠物头像">
              <template slot-scope="{row}">
                   <el-avatar shape="square" :src="row.PetAvatar"></el-avatar>
              </template>
            </el-table-column>
            <el-table-column prop="PetNickName" label="宠物昵称" width="200"></el-table-column>
            <el-table-column prop="PetTypeName" label="宠物类型"></el-table-column>
            <el-table-column prop="PetGenderName" label="宠物性别"></el-table-column>
            <el-table-column prop="PetBreedName" label="宠物品种" width="300"></el-table-column>
            <el-table-column prop="PetBirthday" label="宠物生日">
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="200"></el-table-column>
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
import { GetPetsInfoPageList,DownloadPetsInfo } from "@/api/bfc-api";
import { mapGetters } from "vuex";
import { export2Excel } from "@/utils/excel";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        Mobile:""  ,         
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
    exportdata() {
      let mallid = this.mallId;
      DownloadPetsInfo({Mobile:this.searchData.Mobile}).then(res => {
        export2Excel(res, "宠物信息"+this.$moment().format('YYYYMMDDHHmmssSSS'));
      });
    },
    reset() {
      this.searchData = {
        Mobile: null,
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
      GetPetsInfoPageList(this.searchData).then(response => {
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
