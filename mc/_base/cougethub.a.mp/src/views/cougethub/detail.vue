<template>
  <div class="page-main">
    <pageHead name="券投放配置" :link="-1"></pageHead>
    <div class="detail-main">
      <el-form :model="formData" label-width="260px" :rules="rules" ref="formData">
        <el-form-item label="用户领券有效期" prop="time">
          {{ formData.startTime + " 至 " + formData.endTime }}
        </el-form-item>
        <el-form-item label="会员权限限制" prop="rightLimit">
          <el-switch v-model="formData.rightLimit" disabled></el-switch>
          <div class="form_item_inner">
            <el-checkbox-group v-model="formData.mcLimits" :disabled="!formData.rightLimit">
              <el-checkbox 
                :label="item.id"
                v-for="(item, index) in cardList"
                :key="index"
                disabled
                v-show="item.selected"
              >
              {{ item.name }}
              </el-checkbox>
            </el-checkbox-group>
          </div>
        </el-form-item>
        <el-form-item label="领取权益限制" prop="equityLimitId">
          <el-switch v-model="formData.equityLimit" class="mb-2" disabled />
          <span style="color: #C0C4CC;">&ensp;仅符合相关权益的用户可领取</span>
          <div v-if="formData.equityLimit"><el-button type="text" @click="openeQuityLimitVisible">权益配置</el-button></div>
          <p v-if="newLimitTip" class="limit_tip">{{ newLimitTip }}</p>
        </el-form-item>
        <el-dialog
          title="领券中心 领取权益限制"
          :visible.sync="equityLimitVisible"
          width="800px"
          :append-to-body="true"
          :close-on-click-modal="false"
          :before-close="handleCloseEquityLimit">
            <div class="wn_load" v-if="wnloading"><i class="el-icon-loading"></i></div>
           <iframe :src="equityLimitUrl" class="limit_frame" id="limit_frame" v-show="!wnloading"></iframe>
          <span slot="footer" class="dialog-footer">
            <!-- <el-button @click="handleCloseEquityLimit">取 消</el-button> -->
            <!-- <el-button type="primary" @click="confirmEquityLimit">确 定</el-button> -->
          </span>
        </el-dialog>
        <el-form-item label="领取权益说明" prop="equityDesc" v-if="formData.equityLimit">
          <el-input
            type="textarea"
            disabled
            :rows="4"
            placeholder="请输入领取权益说明，限200字以内"
            maxlength="200"
            style="width: 500px;"
            show-word-limit
            v-model="formData.equityDesc">
          </el-input>
        </el-form-item>
        <el-form-item label="关联标签" prop="tagList">
          <div class="tags form_item_inner">
            <el-tag 
              v-for="(item, index) in tagList" 
              :key="index" 
              :type="item.selected ? '' : 'info'"
            >{{ item.name }}</el-tag>
          </div>
        </el-form-item>
        <el-form-item prop="couponSelectDTOList" label="选择券">
          <div style="padding-right: 20px">
            <template>
              <div class="inner_body">
                <el-button type="primary" size="small" plain icon="el-icon-plus" @click="addTable()" v-if="!$route.query.id && table.data.length <= 10">选择</el-button>
                <p class="tips" style="margin: 5px 0" v-if="!$route.query.id">（支持批量添加多张相同类型的券）</p>
                <el-table
                  :data="table.data"
                  class="list-table"
                  stripe
                >
                  <!-- <el-table-column prop="MallOrShopName" label="发放方" width="80"></el-table-column> -->
                  <el-table-column prop="sendName" label="发放方名称" min-width="160"></el-table-column>
                  <el-table-column prop="cvrTypeName" label="券类型" width="80"></el-table-column>
                  <el-table-column prop="cvrNo" label="券编号" width="200"></el-table-column>
                  <el-table-column prop="cvrName" label="券名称" width="160"></el-table-column>
                  <el-table-column prop="StoreCount" label="总库存" width="80"></el-table-column>
                  <el-table-column prop="StoreOverCount" label="总可用" width="80"></el-table-column>
                  <el-table-column prop="putInStock" label="投放量" width="100"></el-table-column>
                  <el-table-column prop="putInOverStock" label="剩余量" width="80"></el-table-column>
                  <el-table-column prop="edMaxGet" label="每日上限" width="100"></el-table-column>
                  <el-table-column prop="todayCanGet" label="今日可领" width="80"></el-table-column>
                  <el-table-column prop="epMaxGet" label="每人领取上限" width="120"></el-table-column>
                  <el-table-column prop="epEDMaxGet" label="每人每日领取上限" width="140"></el-table-column>
                </el-table>
              </div>
            </template>
          </div>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { getOne } from "@/api/index"
import config from '@/utils/config'
export default {
  name: 'detail',
  data() {
    return {
      formData: {
        time: '',
        endTime: '',
        startTime: '',
        rightLimit: false,
        mcLimits: [],
        tagList: [],
        equityLimit: false,
        equityLimitId: '',
        equityDesc: '',
      },
      equityLimitVisible: false,
      equityLimitUrl: '',
      rules: {},
      loading: false,
      readonly: false,
      cardList: [],
      tagList: [],
      table: {
        data: []
      },
      dialogVisible: false,
      cvrData: {},
      wn: null,
      wnloading: false,
      newLimitId: '',
      newLimitTip: ''
    }
  },
  created() {
    this.getOptions()
  },
  methods: {
    openeQuityLimitVisible() {
      this.wnloading = true
      let equityLimitUrl = `${config.local}a/commpage/pay?mallID=${this.$route.query.mallID}&SceneID=201&BusiType=8&v_timestamp=`
      if(this.$route.query.id && !this.newLimitId) {
        equityLimitUrl += `&BusinessID=${this.$route.query.id}`
      }
      if(this.newLimitId) {
        equityLimitUrl += `&ID=${this.newLimitId}`
      }
      this.equityLimitUrl = equityLimitUrl
      this.equityLimitVisible = true
      this.$nextTick(() => {
        this.wn = document.getElementById('limit_frame').contentWindow
        window.addEventListener('message', e => {
          this.wnloading = false
        })
      })
    },
    handleCloseEquityLimit() {
      window.removeEventListener('message', null)
      this.equityLimitVisible = false
    },
    getOptions() {
      getOne({
        id: this.$route.query.id || '',
        mallId: Number(this.$route.query.mallID)
      }).then(res => {
        // console.log(res)
        if(res.bizCode == 1 && res.data) {
          this.cardList = res.data.vcsAll
          this.tagList = res.data.tagsAll.filter(f => f.selected)
          this.initData(res.data)
        }else {
          this.$message.error(res.msg)
        }
      }).catch(err => {})
    },
    initData(data) {
      if(!this.$route.query.id) return
      this.formData.rightLimit = data.rightLimit
      this.formData.mcLimits = data.vcsAll.filter(f => f.selected).map(m => m.id)
      this.formData.time = [data.startTime, data.endTime]
      this.formData.startTime = data.startTime
      this.formData.endTime = data.endTime
      this.formData.tagList = data.tagsAll.filter(f => f.selected)
      this.formData.equityLimit = data.equityLimit
      this.formData.equityLimitId = data.equityLimitId || ''
      this.formData.equityDesc = data.equityDesc || ''
      let cvrData = {
        "MallOrShopName": {1: '商户', 2: '项目'}[data.deliveryType],
        "sendName": data.deliveryName,
        "StoreCount": data.stock,
        "StoreOverCount": data.overStock,
        "cvrName": data.cvrName,
        "cvrNo": data.cvrNo,
        "cvrType": data.cvrType,
        "cvrTypeName": data.cvrTypeName,
        "edMaxGet": data.edMaxGet,
        "epEDMaxGet": data.epEDMaxGet,
        "epMaxGet": data.epMaxGet,
        "putInStock": data.putInStock,
        "putInOverStock": data.putInOverStock,
        "todayCanGet": data.todayCanGet
      }
      this.cvrData = {...cvrData}
      this.table.data = [cvrData]
    }
  },
}
</script>

<style lang="scss">
  .form_item_inner {
    max-width: 800px;
    line-height: normal;
    .inner_head {
      line-height: 40px;
      padding: 0 20px;
      background: #f5f5f5;
      color: #999;
    }
    .inner_body {
      padding: 10px 0;
    }
  }
  .tips {
    color: #C0C4CC;
    font-size: 12px;
    line-height: 20px;
  }
  .tags {
    margin-top: 10px;
    span {
      margin-right: 10px;
      margin-bottom: 10px;
      cursor: pointer;
    }
  }
.limit_frame {
  width: 760px;
  height: 500px;
  border: none;
}
.wn_load {
 text-align: center;
 font-size: 28px;
 color: #409EFF;
 padding: 120px 0;
}
.limit_tip {
  line-height: 18px;
  color: #F56C6C;
}
</style>