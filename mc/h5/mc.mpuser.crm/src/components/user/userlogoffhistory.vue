<template>
  <div>
    <div class="pg-result-box">
      <el-table
        v-loading="history.loading"
        :data="history.tableData"
        ref="multipleTable"
        stripe
      >
        <el-table-column prop="userId" label="用户ID"></el-table-column>
        <el-table-column prop="mobile" label="手机号"></el-table-column>
        <!-- <el-table-column label="注销类型">
           <template slot-scope="scope">
              <span>
                {{ logOffTypeEnum[scope.row.logoutType] }}
              </span>
          </template>
        </el-table-column>
        <el-table-column label="注销方式">
            <template slot-scope="scope">
              <span>
                {{ logoutWayEnum[scope.row.logoutWay] }}
              </span>
          </template>
        </el-table-column> -->
        <!-- <el-table-column prop="remark" label="备注"></el-table-column> -->
        <el-table-column prop="createTime" label="创建时间"></el-table-column>
      </el-table>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { logOffSearchMsd } from "@/api/msd";
import { logOffTypeEnum, logoutWayEnum } from "@/utils/enum";
export default {
  name: "UserLogOffHistory",
  props: {
    searchType: {
      type: Number,
      default: 1
    },
    mobile: {
      type: String,
      default: ""
    }
  },
  data() {
    return {
      history: {
        loading: false,
        tableData: [],
      },
      logOffTypeEnum,
      logoutWayEnum
    };
  },
  computed: {
    ...mapGetters(["projectId","groupId"]),
  },
  mounted() {
    this.logoffSearchHandle();
  },
  methods: {
    logoffSearchHandle(){
      if(this.history.loading){
        return;
      }
    this.history.loading=true;
     let { projectId, groupId,searchType:type, mobile:key} = this,
        data = {
          groupId,
          projectId,
          type,
          key
        };
      logOffSearchMsd(data).then(res => {
         let { bizCode, data, msg } = res || {},
          { userLogoutHistoryDTOList } = data || {};
          this.history.tableData = userLogoutHistoryDTOList;
          this.history.loading = false;
          if (bizCode != 1) {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        })
        .catch(err => {
          this.history.loading = false;
          this.$message.error(err.msg);
        });
    },
  },
};
</script>