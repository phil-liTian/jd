<template>
  <div class="lz-pane">
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row style="margin-top: 10px">
      <el-table-column align="center" label="优惠券名称" prop="title"/>
      <el-table-column align="center" label="优惠券批次" prop="cardCode"/>
      <el-table-column align="center" label="优惠方式" prop="sendType">
        <template v-slot="scope">
          {{ scope.row.valueType === 1 ? '满减券' : '满折券' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券门槛" prop="leastCost">
        <template v-slot="scope">
          {{
            Number(scope.row.leastCost / 100)
              .toFixed(2)
          }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券面额/折扣" prop="cardValue">
        <template v-slot="scope">
          {{
            scope.row.valueType === 1 ? Number(scope.row.cardValue / 100)
              .toFixed(2) : Number(scope.row.cardValue * 10)
              .toFixed(1) + '折'
          }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="使用有效期" min-width="150">
        <template v-slot="scope">
          <div>{{ timestampToDateTime(scope.row.beginTime*1000) }}</div>
          <div>{{ timestampToDateTime(scope.row.endTime*1000) }}</div>
        </template>
      </el-table-column>

      <el-table-column align="center" label="发行数量" prop="quantity"/>

      <el-table-column align="center" label="余量">
        <template v-slot="scope">
          {{ scope.row.liquidQuantity }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="领券有效期" min-width="150">
        <template v-slot="scope">
          <div v-if="scope.row.getStartTime && scope.row.sendType === 0">
            <div>{{ scope.row.getStartTime }}</div>
            <div>{{ scope.row.getEndTime }}</div>
          </div>
          <div v-else> --</div>
        </template>
      </el-table-column>
      <el-table-column align="center" label="发放方式" prop="sendType">
        <template v-slot="scope">
          {{ scope.row.sendType === 0 ? '全部人群' : scope.row.sendType === 1 ? '指定人群' : '--' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">

          <el-button
            v-if="!scope.row.getStartTime"
            type="primary"
            size="small"
            v-permission="['POST /admin/coupon/sendCard']"
            @click="sendCard(scope.row)"> 发放
          </el-button>

          <el-button
            v-else
            type="primary"
            size="small"
            v-permission="['POST /admin/coupon/getThreeCouponRecord']"
            @click="goListPage(scope.row.cardCode)"> 领取/核销记录
          </el-button>

        </template>
      </el-table-column>
    </el-table>

  </div>
  <!--发放-->
  <lz-dialog style="width: 1000px" v-model="sendCardShow" destroy-on-close title="发放" @close="closeDia">

    <el-form :model="coupon" label-position="right" label-width="250" ref="addCouponFormRef" :rules="rules" style="padding-right: 20px">
      <el-form-item label="优惠券批次：">
        <div>{{ coupon.cardCode }}</div>
      </el-form-item>
      <el-form-item label="优惠券名称：">
        <div>{{ coupon.couponName }}</div>
      </el-form-item>
      <el-form-item label="优惠券门槛：">
        <div>{{ coupon.min }}</div>
      </el-form-item>
      <el-form-item label="面额/折扣：">
        <div>
          {{
            coupon.couponType === 0 ? coupon.discount : coupon.onSale + '折'
          }}
        </div>

      </el-form-item>
      <el-form-item label="券有效期：">
        <div>{{ timestampToDateTime(coupon.beginTime) }} ~ {{ timestampToDateTime(coupon.endTime) }}</div>
      </el-form-item>
      <el-form-item label="发放方式：" prop="sendType">
        <div style="width: 100%">
          <el-radio-group style="width: 100%" v-model="coupon.sendType">
            <el-radio :label=0>全部人群</el-radio>
            <el-radio :label=1>指定人群</el-radio>
            <el-text v-if="coupon.sendType === 1" @click="showPhone" class="link_btn" type="primary" tag="ins">{{ listQuery.successCount }}</el-text>
          </el-radio-group>
        </div>
        <div v-if="coupon.sendType !== 0" style=" display: flex; width: 100%; height: 100px; margin-top: 10px">
          <el-upload
            v-loading="updateLoading"
            ref="upload"
            style="width: 50%"
            :http-request="handleUpload"
            :before-upload="beforeUpload"
            :on-remove="beforeRemove"
            :multiple="false"
            :limit="1"
            :file-list="fileList"
            accept=".xls,.xlsx"
            :auto-upload="true">
            <template #trigger>
              <el-button type="primary">上传文件</el-button>
            </template>
            <el-link
              type="primary"
              size="small"
              href="https://jtminio.chudaoyi.com/hbjt-prod/20240520/【模板】手机号码批量导入.xlsx"
              class="link">下载模板
            </el-link>
            <template #tip>
              <div style="font-size: 10px">
                说明：每次最多支持导入2000条数
              </div>
            </template>
          </el-upload>
        </div>
      </el-form-item>
      <el-form-item label="券余量：">
        <div>{{ coupon.couponMargin }}</div>
      </el-form-item>
      <el-form-item label="领取限制：" prop="maxGetLimit" v-if="coupon.sendType === 0">
        <span style="margin-right: 10px">每人最多领取</span>
        <el-input-number
          v-model.trim="coupon.maxGetLimit"
          min="1"
          :max="coupon.couponMargin"
          :precision="0"
          maxlength="8"
          clearable
          style="text-align: left;width: 150px;margin-right: 10px"
          placeholder="请输入"/>
        <span class="one-font-style">张</span>

      </el-form-item>
      <el-form-item label="领取时间：" prop="getStartTime" v-if="coupon.sendType === 0 ">
        <div class="w300">
          <el-date-picker
            v-model="timeRange"
            :disabled-date="disabledDate"
            type="datetimerange"
            range-separator="~"
            start-placeholder="领取开始日期"
            @change="receiveTime"
            value-format="YYYY-MM-DD HH:mm:ss"
            end-placeholder="领取结束日期"
          />
        </div>
      </el-form-item>

    </el-form>

    <template #footer>
      <span style="display: flex; justify-content: center">
        <el-button type="primary" v-debounce @click="toSend()" :loading="sendLoading">确定</el-button>
        <el-button @click="sendCardShow = false">取消</el-button>
      </span>
    </template>

  </lz-dialog>

  <!-- description: 上传手机号结果-->
  <lz-dialog title="结果" destroy-on-close v-model="showPhonePop">
    <div class="mt10">
      <span>成功<span>{{ listQuery.successCount }}</span>条，失败<span>{{ listQuery.failCount }}</span>条，列表如下：</span>
    </div>
    <el-table :data="listAllShow" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" label="手机号" prop="phoneNumber"/>
      <el-table-column align="center" label="失败原因" prop="reason">
        <template v-slot="scope">
          {{ scope.row.reason === 5 ? '--' : scope.row.reason === 1 ? '格式错误' : '号码重复' }}
        </template>
      </el-table-column>
    </el-table>
    <pagination
      :total="listQuery.total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getPageList()"/>
    <div
      class="dialog-footer"
      style="margin-top: 20px">
      <el-button type="primary" @click="showPhonePop = false">确定</el-button>
    </div>

  </lz-dialog>

</template>
<script>
import { getChargingList, importPhone, saveCoupon, sendCard } from '@/api/coupon';
import router from '@/router';
import { ElMessage, ElTree } from 'element-plus';

export default {
  name: 'thirdCouponManage',
  components: {},
  data() {
    return {
      shopTreeShow: false,
      updateCoupon: false,

      couponInfoShow: false,
      total: 0,
      allShopList: [],
      tempShowTree: [],
      listLoading: false,
      list: [],
      shopOptions: [],
      shopObj: {},
      updateId: '',
      infoId: '',
      // ------>起始处 description:审核列表
      changeShow: false,
      tableLoading: false,
      listId: '',
      tableData: [],
      pageParams: {
        pageNo: 1,
        pageSize: 20,
        total: 0,
      },
      // ======>结束处 description:审核列表

      sendCardShow: false,
      sendLoading: false,

      coupon: {
        couponType: 0, // 优惠券类型，0是满减券，1是折扣券
        couponName: '', // 优惠券名称
        getStartTime: '', // 领券开始时间
        getEndTime: '', // 领券截至时间
        businessType: 3, //  可用业态 3：充电桩
        useShopIds: [], // 可用商户的list
        min: 0, // 最少消费金额才能使用优惠券-消费门槛
        discount: 0, // 满减面值
        onSale: 0.00, // 折扣值w
        sendType: 0, // 0：全部人群， 除了0就存指定人群的id
        total: 0, // 优惠券发放张数，如果是0，则是无限量
        useType: 1, // 有效时间限制，如果是0，则基于领取时间的有效天数days；如果是1，则start_time和end_time是优惠券有效期；
        useDays: undefined, // 基于领取时间的有效天数days。
        useStartTime: '', // 可用开始时间
        useEndTime: '', // 可用结束时间
        goodsUseType: 0, // 商品限制类型，如果0则全商品，如果是1则是类目限制，如果是2则是商品限制。
        useGoodsIds: [], // 如果选择了除了0以外的范围就把idlist传入这个字段
        maxGetLimit: 1, // 单一批次每个用户最多领取 0不限制

        costType: 2, // 成本归属 1：不分摊 2：分摊
        costId1: 1, // 分摊的id1
        costId2: 4, // 分摊的id2
        costId1Ratio: 0.00, // 分摊的id1的比率
        costId2Ratio: 1.00, // 分摊的id2的比率

        checkType: 1, // 核销方式 1：线上 2：线下
        instructions: '',
        btnType: 2, // 固定2
        cardCode: '', // 批次
        couponMargin: '0', // 余量

        phoneCount: 0,
        sendTempCode: '',
      },

      updateLoading: false,

      // 手机号
      listAll: [], // 源数据
      listAllShow: [], // 展示数据
      showPhonePop: false,

      listQuery: {
        total: 0,
        pageNo: 1,
        pageSize: 10,
        failCount: 0,
        successCount: 0,
      },

      fileList: [],

      timeRange: '',

    };
  },

  mounted() {
    this.getCouponList();
  },

  methods: {

    toSend() {

      if (this.coupon.sendType === 1 && this.fileList.length === 0) {
        ElMessage.error('请上传文件');
        return;
      }
      if (this.coupon.sendType === 1 && (this.listQuery.successCount > this.coupon.couponMargin)) {
        ElMessage.error('数量不足，请删减名额');
        return;
      }

      if (this.coupon.sendType === 0 && !this.coupon.getStartTime) {
        ElMessage.error('请选择领取时间');
        return;
      }

      if (this.coupon.sendType === 1) {
        this.coupon.getStartTime = this.timestampToDateTime(new Date());
        this.coupon.getEndTime = '2099-12-31 23:59:59';
      }

      this.sendLoading = true;
      sendCard(this.coupon)
        .then((res) => {
          if (res.data.errno === 0) {
            ElMessage.success('发放成功');

            this.listAll.length = 0;
            this.listQuery.failCount = 0;
            this.listQuery.successCount = 0;
            this.listQuery.total = 0;
            this.coupon.total = 0;
            this.fileList.length = 0;
            this.coupon.sendTempCode = '';

            this.sendCardShow = false;
            this.getCouponList();
          }
          this.sendLoading = false;
        })
        .catch((res) => {
          ElMessage.error(res.data.errmsg);
        });
    },

    sendCard(data) {
      this.coupon.cardCode = data.cardCode;
      this.coupon.couponName = data.title;
      this.coupon.min = Number(data.leastCost / 100)
        .toFixed(2);

      if (data.valueType === 1) {
        this.coupon.discount = Number(data.cardValue / 100)
          .toFixed(2);
      } else {
        this.coupon.onSale = Number(data.cardValue * 10)
          .toFixed(1);
      }

      this.coupon.couponType = data.valueType === 1 ? 0 : 1;

      this.coupon.beginTime = this.timestampToDateTime(data.beginTime*1000);
      this.coupon.endTime = this.timestampToDateTime(data.endTime*1000);
      this.coupon.useStartTime = this.timestampToDateTime(data.beginTime*1000);
      this.coupon.useEndTime = this.timestampToDateTime(data.endTime*1000);
      this.coupon.couponMargin = data.liquidQuantity;
      this.coupon.total = data.liquidQuantity;
      this.coupon.instructions = data.discription;

      this.sendCardShow = true;
    },

    closeDia() {
      if (this.coupon.sendType === 1 && this.fileList.length !== 0) {
        this.$refs.upload.clearFiles();
        this.listAll.length = 0;
        this.listQuery.failCount = 0;
        this.listQuery.successCount = 0;
        this.listQuery.total = 0;
        this.coupon.total = 0;
        this.fileList.length = 0;
        this.coupon.sendTempCode = '';
      }
      this.coupon.sendType = 0;
      this.coupon.maxGetLimit = 1;
      this.timeRange = '';
      this.coupon.getStartTime = '';
      this.coupon.getEndTime = '';
    },

    handleUpload(file) {
      this.updateLoading = true;

      const fileData = new FormData();
      fileData.append('file', file);
      importPhone(file)
        .then((res) => {
          ElMessage.success('上传成功');
          this.listAll.push(...res.data.data.failList);
          this.listAll.push(...res.data.data.successList.map((item) => ({
            phoneNumber: item,
            reason: 5,
          })));

          this.listQuery.failCount = res.data.data.failCount;
          this.listQuery.successCount = res.data.data.successCount;
          this.listQuery.total = this.listQuery.failCount + this.listQuery.successCount;

          this.coupon.total = this.listQuery.successCount;
          this.fileList.length = 0;
          this.fileList.push(file);
          this.coupon.sendTempCode = res.data.data.uuid;
          this.getPageList();
        })
        .catch((res) => {
          this.$refs.upload.clearFiles();
          ElMessage.error(res.data.errmsg);
        })
        .finally(() => {
          this.updateLoading = false;
        });
    },

    getPageList() {
      this.listAllShow.length = 0;
      this.listAllShow.push(...this.listAll.filter((item, index) => (this.listQuery.pageNo - 1) * this.listQuery.pageSize <= index && index < this.listQuery.pageNo * this.listQuery.pageSize));
    },

    beforeUpload(file) {
      const acceptList = ['xlsx', 'xls'];
      const fileType = file.name.split('.')
        .pop()
        .toLowerCase();
      if (acceptList.indexOf(fileType) === -1) {
        ElMessage.error('只能上传xls/xlsx格式的文件！');
        return false;
      }
    },

    beforeRemove() {
      ElMessage.success('删除成功');
      this.listAll.length = 0;
      this.listQuery.failCount = 0;
      this.listQuery.successCount = 0;
      this.listQuery.total = 0;
      this.coupon.total = 0;
      this.fileList.length = 0;
      this.coupon.sendTempCode = '';
    },

    showPhone() {
      if (this.listQuery.successCount > 0) {
        this.showPhonePop = true;
      }
    },

    receiveTime(e) {
      if (e !== null) {
        this.coupon.getStartTime = e[0].toString();
        this.coupon.getEndTime = e[1].toString();
      } else {
        this.coupon.getStartTime = '';
        this.coupon.getEndTime = '';
      }
    },

    disabledDate(time) {
      return (time.getTime() < new Date(this.coupon.beginTime).getTime()) || (time.getTime() > new Date(this.coupon.endTime).getTime());
    },


    timestampToDateTime(timestamp) {
      const date = new Date(timestamp);
      const year = date.getFullYear();
      let month = String(date.getMonth() + 1);
      let day = String(date.getDate());
      let hours = String(date.getHours());
      let minutes = String(date.getMinutes());
      let seconds = String(date.getSeconds());

      // 如果月份、日期、小时、分钟、秒为一位数，前面补0
      if (month.length < 2) month = `0${month}`;
      if (day.length < 2) day = `0${day}`;
      if (hours.length < 2) hours = `0${hours}`;
      if (minutes.length < 2) minutes = `0${minutes}`;
      if (seconds.length < 2) seconds = `0${seconds}`;

      return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
    },

    updateCouponInfo(id) {
      this.updateId = id;
      this.updateCoupon = true;
    },
    showInfo(id) {
      this.infoId = id;
      this.couponInfoShow = true;
    },
    /**
     * @description: 获取列表
     * @date: 2023-08-07 09:37:01
     * @params:
     */
    getCouponList() {
      this.listLoading = true;
      const _this = this;
      getChargingList({})
        .then((res) => {
          if (res.data.errno === 0) {
            _this.list = res.data.data;
          }
        })
        .finally(() => {
          _this.listLoading = false;
        });
    },

    /**
     * @description: 点击核销记录按钮
     * @date: 2023-08-09 10:01:44
     * @params:
     */
    clickButton(id) {
      this.listId = id;
      this.changeShow = true;
      this.getTableData();
    },

    goListPage(id) {
      router.push({
        path: '/marketingCenter/thirdCollectionRecord',
        query: { id },
      });
    },
  },
};

</script>
<style scoped lang="scss">

:deep(input::-webkit-outer-spin-button),
:deep(input::-webkit-inner-spin-button) {
  -webkit-appearance: none !important;
  margin: 0;
}

.link {
  margin: -2px 0 0 30px;
}

.link_btn {
  margin-left: -20px;
  line-height: 20px;
}

</style>
