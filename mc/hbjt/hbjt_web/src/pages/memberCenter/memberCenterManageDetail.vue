<template>
  <div>
    <div class="lz-pane" v-loading="loading" element-loading-text="正在查询中。。。">
      <div class="userInfo">
        <div style="display: flex">
          <div class="basicInfo">
            <div>
              <div class="info">
                <el-avatar :size="80" :src="userInfo?.avatar" v-if="userInfo.avatar" />
                <el-avatar :size="80" src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/morentouxiang.png" v-else />
              </div>
            </div>
          </div>
          <el-descriptions :column="5" class="centerInfo">
            <!--            <template #extra>-->
            <!--              <el-button type="text" @click="">编辑</el-button>-->
            <!--            </template>-->
            <el-descriptions-item width="220px">
              <template #label>
                <span class="font-bold">
                  用户ID：
                </span>
              </template>
              {{ formatValue(userInfo.id) }}
            </el-descriptions-item>
            <el-descriptions-item width="300px">
              <template #label>
                <span class="font-bold">
                  手机号：
                </span>
              </template>
              {{ formatValue(userInfo.mobile) }}
            </el-descriptions-item>
            <el-descriptions-item width="250px">
              <template #label>
                <span class="font-bold">
                  性别：
                </span>
              </template>
              <span v-if="userInfo.gender === 0">未知</span>
              <span v-if="userInfo.gender === 1">男</span>
              <span v-if="userInfo.gender === 2">女</span>
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  年龄：
                </span>
              </template>
              {{ formatValue(userInfo.age) }}
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  生日：
                </span>
              </template>
              {{ formatValue(userInfo.birthday) }}
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  用户昵称：
                </span>
              </template>
              {{ formatValue(userInfo.nickname) }}
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  注册时间：
                </span>
              </template>
              {{ formatValue(userInfo.addTime) }}
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  注册渠道：
                </span>
              </template>
              <span v-if="userInfo.channel === '1'">交投小程序</span>
              <span v-if="userInfo.channel === '2'">油管公众号</span>
            </el-descriptions-item>
            <el-descriptions-item width="200px">
              <template #label>
                <span class="font-bold">
                  上一次的登录时间：
                </span>
              </template>
              {{ formatValue(userInfo.lastLoginTime) }}
            </el-descriptions-item>
          </el-descriptions>
        </div>
        <!--        <div style="margin-left: 130px;display: flex">-->
        <!--          <div class="font-bold" style="margin-right: 15px;width: 55px">-->
        <!--            地址：-->
        <!--          </div>-->
        <!--          <div>-->
        <!--            {{ formatValue(userInfo.address) }}-->
        <!--          </div>-->
        <!--          &lt;!&ndash;            {{ formatValue(invoiceInfo.companyName) }}&ndash;&gt;-->
        <!--        </div>-->
      </div>
    </div>
    <div class="lz-pane mt8">
      <el-tabs v-model="active" @tab-click="setActive">
        <el-tab-pane label="我的爱车" />
      </el-tabs>
      <!-- 查询结果 -->
      <el-table v-loading="loading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column align="center" label="图片">
          <template v-slot="scope">
            <img :src="carUrlMap[scope.row.vehicleType]" height="40" width="40" alt="" />
          </template>
        </el-table-column>
        <el-table-column align="center" label="车牌号" prop="plateNumber">
          <template #default="scope">
            {{splicePlateNumber(scope.row.plateNumber)}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="车辆类型" prop="vehicleType">
          <template #default="scope">
            {{vehicleTypeMap[scope.row.vehicleType]}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="是否新能源" prop="newEnergy">
          <template #default="scope">
            {{newEnergyMap[scope.row.newEnergy]}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="动力类型" prop="dynamicType">
          <template #default="scope">
            {{dynamicTypeMap[scope.row.dynamicType]}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="ETC缴费" prop="etcPayment">
          <template #default="scope">
            {{formatValue(etcPaymentMap[scope.row.etcPayment])}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="货车类型" prop="truckType">
          <template #default="scope">
            {{formatValue(truckTypeMap[scope.row.truckType])}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="总重量" prop="totalWeight">
          <template #default="scope">
            {{ formatValue(scope.row.totalWeight) }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="核定载重" prop="approvedWeight">
          <template #default="scope">
            {{ formatValue(scope.row.approvedWeight) }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="排放类型" prop="emissionStandard">
          <template #default="scope">
            {{formatValue(emissionStandardMap[scope.row.emissionStandard])}}
          </template>
        </el-table-column>
        <el-table-column align="center" label="车牌颜色" prop="licensePlateColor">
          <template #default="scope">
            {{formatValue(licensePlateColorMap[scope.row.licensePlateColor])}}
          </template>
        </el-table-column>
      </el-table>
      <lz-pagination v-bind="pager" @change="handlePageChange" />
    </div>
  </div>
</template>
<script setup lang="ts">
import { getMyLoveCarList, getManySelectInfo } from '@/api/memberCenterManage';
import { BasePager } from 'types/global';

const loading = ref(false);
const active = ref('0');
const route = useRoute();
const { userId } = route.query;
const userInfo = ref({
  id: '',
  avatar: '',
  nickname: '',
  address: '',
  addTime: '',
  birthday: '',
  channel: '',
  mobile: '',
  gender: '',
  lastLoginTime: '',
});
const list = reactive<any>([]);
const newEnergyMap:any = reactive({});
const vehicleTypeMap:any = reactive({});
const carUrlMap:any = reactive({});
const dynamicTypeMap:any = reactive({});
const etcPaymentMap:any = reactive({});
const emissionStandardMap:any = reactive({});
const licensePlateColorMap:any = reactive({});
const truckTypeMap:any = reactive({});

// 分页器
const pager = ref<BasePager>({ pageNum: 1, pageSize: 10, total: 0 });

// 枚举类入参
const dictTypeList = ref(['vehicle_type', 'new_energy', 'dynamic_type', 'truck_type', 'etc_payment', 'emission_standard', 'license_plate_color']);

const formatValue = (val: any) => (!val ? '--' : val);

const setActive = (pane: any) => {
  active.value = pane.index;
};

// 添加车牌中空格
const splicePlateNumber = (val:string) => {
  if (val === undefined) {
    return;
  }
  const start = val.substring(0, 2);
  const end = val.substring(2);
  return `${start} ${end}`;
};

// 初始化列表类型对应枚举
const getSelectsInfo = () => {
  getManySelectInfo(dictTypeList.value).then((response) => {
    // 是否是新能源
    response.data.data.new_energy.forEach((item:any) => {
      newEnergyMap[item.dictValue] = item.dictLable;
    });
    // 车辆类型
    response.data.data.vehicle_type.forEach((item:any) => {
      vehicleTypeMap[item.dictValue] = item.dictLable;
      carUrlMap[item.dictValue] = item.remark;
    });
    // 动力类型
    response.data.data.dynamic_type.forEach((item:any) => {
      dynamicTypeMap[item.dictValue] = item.dictLable;
    });
    // 货车类型
    response.data.data.truck_type.forEach((item:any) => {
      truckTypeMap[item.dictValue] = item.dictLable;
    });
    // ETC
    response.data.data.etc_payment.forEach((item:any) => {
      etcPaymentMap[item.dictValue] = item.dictLable;
    });
    // 排放类型
    response.data.data.emission_standard.forEach((item:any) => {
      emissionStandardMap[item.dictValue] = item.dictLable;
    });
    // 车牌颜色
    response.data.data.license_plate_color.forEach((item:any) => {
      licensePlateColorMap[item.dictValue] = item.dictLable;
    });
  });
};

const getInitData = async () => {
  try {
    loading.value = true;
    const param = {
      userId,
      pageNo: pager.value.pageNum,
      pageSize: pager.value.pageSize,
    };
    const res = await getMyLoveCarList(param);
    const { data } = res.data as any;
    userInfo.value = data.userInfo;
    pager.value.total = data.myLoveCarList.total;
    list.splice(0, list.length, ...data.myLoveCarList.records);
    loading.value = false;
  } catch (err) {
    ElMessage.error(err.data.errmsg);
    loading.value = false;
  }
};

// 分页事件监听
const handlePageChange = ({ pageNum, pageSize }: { pageNum: number; pageSize: number }) => {
  pager.value.pageNum = pageNum;
  pager.value.pageSize = pageSize;
  getInitData();
};

// 页面初始化
onMounted(() => {
  getSelectsInfo();
  getInitData();
});

</script>
<style scoped lang="scss">
:deep(.el-descriptions-item__content) {
    max-width: 295px;  // 如果下方最大宽度不起效果，就加上此样式
}
.userInfo{
  display: flex;
  flex-direction: column;
  .basicInfo{
    display: flex;
    .info{
      align-items: center;
      margin-top: 20px;
      margin-left:20px;
      :deep(.el-avatar > img){
        width: 100%;
      }
    }
  }
  .font-bold{
    font-weight: 600;
  }
  .centerInfo{
    width: 100%;
    margin-left: 30px;
    margin-top: 30px;
  }
}

.edit-btn{
  padding-left: calc($gap * 3);
  .default-store{
    margin-left: calc($gap * 2);
  }
}
.pt24{
  padding-top: calc($gap * 3);
}
.mt16{
  margin-top: calc($gap * 2);
}
.ml8{
  margin-left: $gap;
}
.mt8{
  margin-top: $gap;
}
.level{
  color: var(--el-bg-color);
}
.el-progress--line {
  margin-bottom: 15px;
  // width: 220px;
}
.phone-form{
  .el-input{
    width: 60%;
  }
}
</style>
