<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}{{ this.$route.query.id ? '' : '新增活动' }}</h1>
      <div class="act">
        <h1><a @click="goBack">←返回活动列表</a></h1>
      </div>
    </div>

    <div class="pg-box">
      <el-steps :active="active" align-center finish-status="success">
        <el-step @click.native="changeStep(0)" title="基础设置"></el-step>
        <el-step @click.native="changeStep(1)" title="机会规则"></el-step>
        <el-step @click.native="changeStep(2)" title="奖项设置"></el-step>
        <el-step @click.native="changeStep(3)" title="界面设置"></el-step>
      </el-steps>
      <el-row>
        <el-form :model="formData" ref="Form1" label-width="250px" :rules="form1Rules" :disabled="isDetail">
          <div v-show="active == 0">
            <div class="box-t1">
              <div class="t">基本信息</div>
            </div>
            <el-form-item label="活动名称" prop="Name">
              <el-input v-model="formData.Name" class="wd-350" maxlength="15"></el-input>
            </el-form-item>
            <el-form-item label="活动时间" prop="DateTime">
              <el-date-picker v-model="formData.DateTime" type="datetimerange" range-separator="至"
                start-placeholder="开始日期" end-placeholder="结束日期" style="width: 350px"></el-date-picker>
              <el-checkbox v-model="formData.IsEndByNoPrize" label="奖品发放完毕立即下架活动" class="mg-l-10"></el-checkbox>
            </el-form-item>

            <el-form-item label="抽奖时间" prop="DayOfWeekList">
              <el-checkbox-group v-model="formData.DayOfWeekList" @change="DayOfWeekHandle">
                <el-checkbox :label="1">周一</el-checkbox>
                <el-checkbox :label="2">周二</el-checkbox>
                <el-checkbox :label="3">周三</el-checkbox>
                <el-checkbox :label="4">周四</el-checkbox>
                <el-checkbox :label="5">周五</el-checkbox>
                <el-checkbox :label="6">周六</el-checkbox>
                <el-checkbox :label="7">周日</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item prop="IsSetTimeByDay">
              <el-checkbox v-model="formData.IsSetTimeByDay" label="设置每天活动时间（默认00:00:00-23:59:59）"></el-checkbox>
            </el-form-item>

            <el-form-item label="" prop="TimeList">
              <el-table class="wd-400" v-if="formData.IsSetTimeByDay" ref="multipleTable" :data="formData.TimeList">
                <el-table-column label="开始时间" width="130">
                  <template slot-scope="scope">
                    <el-time-picker value-format="HH:mm" format="HH:mm" v-model="scope.row.BeginTime"
                      :picker-options="{}" placeholder="选择时间">
                    </el-time-picker>
                  </template>
                </el-table-column>
                <el-table-column label="结束时间" width="130">
                  <template slot-scope="scope">
                    <el-time-picker v-model="scope.row.EndTime" value-format="HH:mm" format="HH:mm" :picker-options="{
                      selectableRange: `${scope.row.BeginTime + ':00'}-23:59:59`,
                    }" placeholder="选择时间">
                    </el-time-picker>
                  </template>
                </el-table-column>
                <el-table-column :render-header="headerHandle" label="添加">
                  <template slot-scope="scope"> <el-button type="danger" width="90"
                      @click="delTime(scope.row)">删除</el-button></template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="活动规则说明" prop="Content">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            <div class="box-t1">
              <div class="t">提示设置</div>
            </div>
            <el-form-item label="活动下架描述" prop="OffLineTisp">
              <el-input type="textarea" maxlength="70" v-model="formData.OffLineTisp" placeholder="活动已下架，感谢您的参与~"
                style="width: 50%"></el-input>
            </el-form-item>
            <el-form-item label="机会为0提示" prop="NoChanceTips">
              <el-input type="textarea" maxlength="70" v-model="formData.NoChanceTips" placeholder="您的游戏机会已用完，感谢您的参与~"
                style="width: 50%"></el-input>
            </el-form-item>
            <el-form-item label="会员等级不够提示" prop="UserGradeTips">
              <el-input type="textarea" maxlength="70" v-model="formData.UserGradeTips" placeholder="您的会员等级不够参加此活动"
                style="width: 50%"></el-input>
            </el-form-item>

            <el-form-item label="非会员提示" prop="NotMemberTips">
              <el-input type="textarea" maxlength="70" v-model="formData.NotMemberTips"
                placeholder="您还不是本商场会员，请尽快成为线上会员，参与更多游戏" style="width: 50%"></el-input>
            </el-form-item>

            <el-form-item label="活动未开始提示" prop="NotBeginningTips">
              <el-input type="textarea" maxlength="70" v-model="formData.NotBeginningTips" placeholder="活动尚未开始，晚点再来看看吧~"
                style="width: 50%"></el-input>
            </el-form-item>

            <div class="box-t1">
              <div class="t">分享设置</div>
            </div>
            <el-form-item label="转发标题" prop="WeixinRelay.Title">
              <el-input :maxlength="20" v-model="formData.WeixinRelay.Title" class="wd-350"></el-input>
            </el-form-item>
            <el-form-item label="转发内容" prop="WeixinRelay.Content">
              <el-input :maxlength="100" v-model="formData.WeixinRelay.Content" class="wd-350"></el-input>
            </el-form-item>
            <el-form-item label="显示图片" prop="WeixinRelay.Photo">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handleAvatarSuccess">
                <img v-if="formData.WeixinRelay.Photo" :src="form.img" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">
                  只能上传jpg/png文件，5:4
                </div>
              </el-upload>
              <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>

            <el-form-item label-width="140px"></el-form-item>
          </div>
          <div v-show="active == 2">
            <div class="box-t1">
              <div class="t">中奖设置</div>
            </div>
            <el-form-item label="全局中奖限制">
              <el-switch v-model="formData.IsOpenWinLimit"></el-switch>
              <span v-show="formData.IsOpenWinLimit == true" style="margin-left: 30px">
                每人至多中奖
                <el-input-number style="margin-left: 10px" :min="0" v-model="formData.WinCountLimit"
                  :controls="false"></el-input-number>
                <span style="margin-left: 10px">次</span>
              </span>
            </el-form-item>
            <el-form-item label="获奖轮播">
              <el-switch v-model="formData.IsLoop"></el-switch>
            </el-form-item>
            <el-form-item label="实物及虚拟奖品兑奖过期时间" prop="ExpireTime">
              <el-input-number v-Int style="margin-left: 10px" :min="0" v-model="formData.ExpireTime"
                :controls="false"></el-input-number>
              <span style="margin-left: 10px">天</span>
              <span style="margin-left: 10px">(设置为0为则没有过期时间)</span>
              <span style="margin-left: 20px; color: red">为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span>
            </el-form-item>

            <div class="box-t1">
              <div class="t">奖品设置</div>
            </div>
            <el-form-item style="white-space: nowrap" label-width="0">
              <el-col :span="6">
                <el-button type="primary" @click="selectPrize(false)" round>添加奖品</el-button>
                <span style="margin-left: 10px">当前已上架普通总中奖概率:</span>
                <span style="font-weight: bold">{{ this.totalChance }}%</span>
                <span style="margin-left: 10px; color: red">为避免客诉，活动发布后，建议您谨慎上架/下架奖项，同时需避开抽奖高峰期进行上下架奖项操作。</span>
              </el-col>
            </el-form-item>
            <el-form-item label-width="0">
              <template>
                <el-table :data="prizeTable.pageData" border>
                  <el-table-column label="序号" width="60">
                    <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                  </el-table-column>
                  <el-table-column prop="PrizeType" label="奖品类型" width="80">
                    <template slot-scope="scope">{{ convertChangePrizeType(scope.row.PrizeType) }}</template>
                  </el-table-column>
                  <el-table-column prop="Name" label="奖品名称" min-width="80"></el-table-column>
                  <el-table-column prop="Code" label="奖品编号" width="80"></el-table-column>
                  <el-table-column prop="PrizeCategory" label="奖品等级" min-width="80">
                    <template slot-scope="scope">{{ convertPrizeCategory(scope.row.PrizeCategory) }}</template>
                  </el-table-column>
                  <el-table-column prop="Price" label="展示价(元)" width="120"></el-table-column>

                  <el-table-column prop="TotalPrizeCount" label="奖品配额总量" min-width="100"></el-table-column>
                  <el-table-column prop="PrizeCount" label="配额剩余总量" min-width="100"></el-table-column>
                  <el-table-column prop="PrizeCountByDay" label="奖品每日配额" min-width="100"><template slot-scope="scope">{{
                    scope.row.IsEnableAdvancedSetting ? scope.row.PrizeCountByDay : '' }}</template></el-table-column>
                  <el-table-column prop="PrizeRemainCountByDay" label="每日配额剩余" min-width="100">
                    <template slot-scope="scope">{{
                      scope.row.IsEnableAdvancedSetting && scope.row.PrizeCountByDay ? scope.row.PrizeRemainCountByDay :
                        ''
                      }}</template></el-table-column>
                  <el-table-column prop="SortNum" label="排序权重" min-width="80"></el-table-column>
                  <el-table-column prop="Chance" label="出奖概率" min-width="80">
                    <template slot-scope="scope">{{
                      (!scope.row.Chance && scope.row.Chance != 0) || scope.row.Chance == null ||
                        scope.row.PrizeCategory == 2 ? '' : scope.row.Chance + '%'
                      }}</template>
                  </el-table-column>
                  <el-table-column prop="ShelfStatus" label="奖品状态" width="120">
                    <template slot-scope="scope">{{ scope.row.ShelfStatus == 1 ? '下架' : '上架' }}</template>
                  </el-table-column>

                  <el-table-column fixed="right" label="操作" min-width="100">
                    <template slot-scope="scope">
                      <el-button type="text" @click="editSpecialPrize(scope.row, scope.$index)">编辑</el-button>
                      <el-button type="text" v-if="scope.row.ShelfStatus == 1"
                        @click="prizeShelfOnOp(scope.row, scope.$index)">上架</el-button>
                      <el-button type="text" v-else @click="prizeShelfOffOp(scope.row, scope.$index)">下架</el-button>
                      <el-button v-if="checkPermission('Rotary_AdjustPrizeCount')" @click="changePrizeCount(scope.row)"
                        type="text" size="small">调整总配额</el-button>
                      <el-button type="text" v-if="scope.row.ID == undefined || scope.row.ID == 0"
                        @click="prizeShelfDel(scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
                <pagination v-show="prizeTable.total > 0" :total="prizeTable.total" :page.sync="prizeTable.pageIndex"
                  :limit.sync="prizeTable.pageSize" @pagination="prizePaginationFunc" />
              </template>
            </el-form-item>
            <el-form-item label-width="140px"></el-form-item>
          </div>
        </el-form>
        <el-form :model="formData1" ref="Form2" :rules="form2Rules" label-width="250px" :disabled="isDetail">
          <div v-show="active == 1">
            <div class="box-t1">
              <div class="t">参与设置</div>
            </div>
            <el-form-item label="显示累计参与次数">
              <el-switch v-model="formData1.IsShowJoinCount"></el-switch>
              <span v-show="formData1.IsShowJoinCount == true" style="margin-left: 30px">
                虚拟参与次数
                <el-input-number v-Int style="margin-left: 10px" :min="0" v-model="formData1.FakeJoinCount"
                  :controls="false"></el-input-number>
                <span style="margin-left: 10px">次</span>
              </span>
            </el-form-item>
            <el-form-item label="参与等级限制" prop="JoinMemberTypeList">
              <el-checkbox-group v-model="formData1.JoinMemberTypeList">
                <el-checkbox v-for="item in memberTypeList" :label="item.Code" :key="item.Code">{{ item.Name
                  }}</el-checkbox>
              </el-checkbox-group>
              抽奖机会的发放、赠送、购买仅限于勾选了等级的用户。若要设置等级限制，请在相关发送渠道中说明。
            </el-form-item>

            <div class="box-t1">
              <div class="t">规则设置</div>
            </div>
            <!-- <el-form-item label="机会发放" prop="FreeCountByDay">
              <el-input-number v-Int style="margin-left: 10px" :min="0" v-model="formData1.DailyChanceList" :controls="false"></el-input-number>
              <span style="margin-left: 10px">次每人每天</span>
            </el-form-item> -->
            <el-form-item label="机会发放" prop="DailyChanceList">
              <el-table ref="DailyChanceList" :data="formData1.DailyChanceList" class="wd-500">
                <el-table-column label="会员等级" width="150" align="center">
                  <template slot-scope="scope"> {{ getMemberTypeName(scope.row.CardTypeID) }}</template>
                </el-table-column>
                <el-table-column label="初始机会" width="160" align="center">
                  <template slot-scope="scope">
                    <el-input-number v-model="scope.row.ChanceCountInit" :min="0"></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column label="每日发放机会" width="160" align="center">
                  <template slot-scope="scope">
                    <el-input-number v-model="scope.row.FreeCountByDay" :min="0"></el-input-number>
                  </template>
                </el-table-column>
              </el-table>
              每日发放的机会包含首日。例：初始机会为2；每日发放为1，则第一天用户的机会为2+1。
            </el-form-item>
            <el-form-item label="机会兑换">
              <el-switch v-model="formData1.IsEnableExchangeBonus"></el-switch>
              <span v-show="formData1.IsEnableExchangeBonus == true" style="margin-left: 20px">
                <el-input-number v-Int :min="0" v-model="formData1.Bonus" :controls="false"></el-input-number>
                <span style="margin-left: 10px">积分兑换一次机会</span>
              </span>
              <span style="margin-left: 20px; color: red">为避免客诉，抽奖开始后，若要更改此项配置。请提前发公告通知用户。</span>
            </el-form-item>
            <el-form-item v-show="formData1.IsEnableExchangeBonus == true">
              <el-switch v-model="formData1.IsEnableChanceLimitBonus"></el-switch>
              <span style="margin-left: 10px">设置兑换上限</span>
              <span v-show="formData1.IsEnableChanceLimitBonus == true" style="margin-left: 30px">
                <span style="margin-right: 10px">活动期间每人</span>
                <el-select v-model="formData1.GetTypeBonus" style="width: 130px">
                  <el-option label="最多" :value="1"></el-option>
                  <el-option label="每日" :value="2"></el-option>
                </el-select>
                <span style="margin-left: 10px">允许兑换</span>
                <el-input-number v-Int style="margin-left: 10px" :min="1" v-model="formData1.GetChanceCountLimitBonus"
                  :controls="false" prop="GetChanceCountLimitBonus"></el-input-number>
                <span style="margin-left: 10px">次机会</span>
              </span>
            </el-form-item>
            <el-form-item v-show="formData1.IsEnableExchangeBonus == true">
              <el-switch v-model="formData1.IsEnableExchangeMulti"></el-switch>
              <span style="margin-left: 10px">允许一次兑换多次机会</span>
            </el-form-item>

            <el-form-item label="分享获得" v-show="formData1.IsShowShareButton == true">
              <el-switch v-model="formData1.IsEnableExchangeShare"></el-switch>
              <span v-show="formData1.IsEnableExchangeShare == true" style="margin-left: 10px">
                <span>每被一名登录用户点击获得</span>
                <el-input-number v-Int style="margin-left: 10px" :min="0" v-model="formData1.ChanceCountShare"
                  :controls="false"></el-input-number>
                <span style="margin-left: 10px">次机会</span>
              </span>
              <span style="margin-left: 20px; color: red">使用该功能可能会因用户投诉“<a style="color:blue;"
                  @click="goShowTips">存在诱导分享</a>”而被微信判定违规进行处理，我们将于2023年5月10日24点下线该功能，新增抽奖请勿使用。</span>
            </el-form-item>
            <el-form-item v-show="formData1.IsEnableExchangeShare == true">
              <el-switch v-model="formData1.IsEnableChanceLimitShare"></el-switch>
              <span style="margin-left: 10px">设置分享上限</span>
              <span v-show="formData1.IsEnableChanceLimitShare == true" style="margin-left: 30px">
                <span style="margin-right: 10px">活动期间每人</span>
                <el-select v-model="formData1.GetTypeShare" style="width: 130px">
                  <el-option label="最多" :value="1"></el-option>
                  <el-option label="每日" :value="2"></el-option>
                </el-select>
                <span style="margin-left: 10px">可以获得</span>
                <el-input-number v-Int style="margin-left: 10px" :min="0" v-model="formData1.GetChanceCountLimitShare"
                  :controls="false"></el-input-number>
                <span style="margin-left: 10px">次机会</span>
              </span>
            </el-form-item>

            <el-form-item label="机会清零">
              <el-switch v-model="formData1.IsClearedByDay" :disabled="isDrawRecord"></el-switch>
              <span style="margin-left: 10px">次日清零未使用的抽奖机会</span>
              <span style="margin-left: 20px; color: red">若设置了抽奖机会的奖励或购买，建议不要勾选此项。为避免客诉，活动发布后不允许更改此项。</span>
            </el-form-item>

            <div class="box-t1"
              v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData3" ref="qwForm" :details="formData"
              v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd" />
            <!-- <el-button @click="showFormData">展示表单数据</el-button>
            <el-button @click="setFormData">设置表单数据</el-button> -->
          </div>
        </el-form>
        <el-form :model="formData1" ref="Form3" label-width="250px" :disabled="isDetail">
          <div v-show="active == 3" v-loading="uiLoading">
            <div class="box-t1">
              <div class="t">界面设置</div>
            </div>
            <!-- 界面设置 -->
            <div class="interface">
              <div class="interface-left">
                <div class="name">界面预览</div>
                <div class="phone-mould">
                  <div class="phone-mould-li" @click="selectMould(1)"><el-button type="primary" plain>模板一</el-button>
                  </div>
                  <div class="phone-mould-li" @click="selectMould(2)"><el-button type="primary" plain>模板二</el-button>
                  </div>
                  <div class="phone-mould-li" @click="selectMould(3)"><el-button type="primary" plain>模板三</el-button>
                  </div>
                  <div class="phone-mould-li" @click="selectMould(4)"><el-button type="primary" plain>模板四</el-button>
                  </div>
                </div>
                <div class="phone">
                  <div class="phone-home"></div>
                  <div class="phone-content">
                    <!-- 中奖记录 -->
                    <div class="prize" :style="{ top: interfaceObj.WinButtonMarginTop + 'px' }">
                      <img :src="formatImgUrl(interfaceObj.WinButtonImg, 48, 100, 3, 100, 'png')" alt="" />
                    </div>
                    <div class="phone-main" :style="{
                      backgroundImage: `url(${formatImgUrl(interfaceObj.BackGroundImg, 750, 750, 3, 100)}`,
                      backgroundColor: interfaceObj.BackGroundColor,
                    }">
                      <div class="wheel-main-content" :style="{
                        marginTop: interfaceObj.PrizeAreaImgMarginTop + 'px',
                      }">
                        <div class="lun-main" :style="mainStyle" @transitionend="transitionEnd">
                          <div class="lun-bg">
                            <img :src="formatImgUrl(interfaceObj.PrizeAreaImg, 750, 750, 3, 90, 'png')" alt="" />
                          </div>
                          <!-- <div class="lun-bg"><img src="https://i1.mallcoo.cn/sp_mall/6dp6idc1-a2cf-433d-a0ab-b58134526924.png" alt=""></div> -->
                          <!-- <div class="lun-bg"><img src="https://i1.mallcoo.cn/sp_mall/61p2h657-70b9-4b2b-babc-67acb7e214b8.png" alt=""></div> -->
                          <div class="lun-prize-list">
                            <!-- 转盘奖品 -->
                            <ul class="lun-ul">
                              <li class="lun-li" :style="item.style" v-for="(item, index) in arr" :key="index">
                                <div class="lun-li-line" :style="lineStyle"></div>
                                <div class="lun-img" :style="{
                                  width: arr.length < 8 ? '50%' : arr.length < 10 ? '40%' : '30%',
                                }">
                                  <img :src="item.Photo2
                                    ? formatImgUrl(item.Photo2, 100, 100, 3, 90, 'png')
                                    : 'https://i1.mallcoo.cn/sp_mall/65p3pe5f-654a-48f3-be1b-96137085ae29_140x140_3_0_90.png'
                                    " alt="" />
                                </div>
                              </li>
                            </ul>
                          </div>
                        </div>
                        <div class="lun-jiantou">
                          <img :src="formatImgUrl(interfaceObj.StartButtonImg, 140, 170, 3, 90, 'png')" alt="" />
                        </div>
                      </div>
                      <div class="wheel-tips">
                        <div class="tips-top">
                          <div class="text" :style="{
                            fontSize: interfaceObj.ChanceFontStyle.StandardFontSize + 'px',
                            color: interfaceObj.ChanceFontStyle.StandardFontColor,
                          }">
                            <div class="text1">
                              <div class="doit"></div>
                              今日还有
                              <span :style="{
                                fontSize: interfaceObj.ChanceFontStyle.NumberFontSize + 'px',
                                color: interfaceObj.ChanceFontStyle.NumberFontColor,
                              }">6</span>
                              次抽奖机会
                            </div>

                            <div class="tips-bottom" :style="{
                              fontSize: interfaceObj.ChanceFontStyle.StandardFontSize + 'px',
                              color: interfaceObj.ChanceFontStyle.StandardFontColor,
                            }">
                              已有<span :style="{
                                fontSize: interfaceObj.ChanceFontStyle.NumberFontSize + 'px',
                                color: interfaceObj.ChanceFontStyle.NumberFontColor,
                              }">112</span>人参与
                            </div>
                          </div>
                          <div class="edit-tips-one" @click="editText(1)"><i class="el-icon-edit"></i>修改</div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div class="interface-right">
                <div class="name">界面设置</div>
                <!-- 界面的每一个item -->
                <div class="interface-item">
                  <div class="interface-title">
                    <div class="title-name">活动背景</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                      :data="{ name: 'BackGroundImg' }" :http-request="uploadSuccessImg">
                      <img v-if="interfaceObj.BackGroundImg"
                        :src="formatImgUrl(interfaceObj.BackGroundImg, 100, 100, 2, 90, 'png')" class="avatar" alt
                        width="100%" />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                  </div>
                  <div class="interface-bg-color">
                    <el-color-picker v-model="interfaceObj.BackGroundColor" size="medium"></el-color-picker>
                  </div>
                  <el-tooltip class="item" effect="dark" content="图片像素宽度建议为750px，格式为jpg\bmp\png\gif"
                    placement="top-start">
                    <div class="title-icon">?</div>
                  </el-tooltip>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <div class="title-name">中奖记录</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                      :data="{ name: 'WinButtonImg' }" :http-request="uploadSuccessImg">
                      <img v-if="interfaceObj.WinButtonImg"
                        :src="formatImgUrl(interfaceObj.WinButtonImg, 100, 100, 2, 90, 'png')" class="avatar" alt
                        width="100%" />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.WinButtonMarginTop"></el-input>
                      <div class="interface-f1">px 上边距</div>
                    </div>
                    <el-tooltip class="item" effect="dark" content="图片像素宽度建议为 48px，格式为jpg\bmp\png"
                      placement="top-start">
                      <div class="title-icon">?</div>
                    </el-tooltip>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <div class="title-name">转盘背景</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                      :data="{ name: 'PrizeAreaImg' }" :http-request="uploadSuccessImg">
                      <img v-if="interfaceObj.PrizeAreaImg"
                        :src="formatImgUrl(interfaceObj.PrizeAreaImg, 750, 750, 3, 90, 'png')" class="avatar" alt
                        width="100%" />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.PrizeAreaImgMarginTop"></el-input>
                      <div class="interface-f1">px 上边距</div>
                    </div>
                    <el-tooltip class="item" effect="dark" content="图片像素宽度建议为 750*750px，格式为jpg\bmp\png"
                      placement="top-start">
                      <div class="title-icon">?</div>
                    </el-tooltip>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <!-- <el-tooltip class="item" effect="dark" content="Top Left 提示文字" placement="top-start"> -->
                    <!-- <div class="title-icon">?</div> -->
                    <!-- </el-tooltip> -->
                    <div class="title-name">切割线</div>
                  </div>
                  <div class="interface-bg-color">
                    <el-color-picker v-model="interfaceObj.CuttingLineImg" @change="changeLine"
                      size="medium"></el-color-picker>
                    <div class="interface-winrecord-top">
                      <el-input v-model="interfaceObj.CuttingLineLength" @change="changeLine"></el-input>
                      <div class="interface-f1">px 长度</div>
                    </div>
                  </div>
                </div>
                <div class="interface-item">
                  <div class="interface-title">
                    <div class="title-name">开始按钮</div>
                  </div>
                  <div class="interface-upload">
                    <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                      :data="{ name: 'StartButtonImg' }" :http-request="uploadSuccessImg">
                      <img v-if="interfaceObj.StartButtonImg"
                        :src="formatImgUrl(interfaceObj.StartButtonImg, 140, 180, 3, 90, 'png')" class="avatar" alt
                        width="100%" />
                      <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                      <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                    </el-upload>
                    <el-tooltip class="item" effect="dark" content="图片像素宽度建议为 140px，格式为jpg\bmp\png"
                      placement="top-start">
                      <div class="title-icon">?</div>
                    </el-tooltip>
                    <el-button type="text" class="tips_danger">抽奖按钮指针朝上即可，请勿使用其他指向的按钮图片</el-button>
                  </div>
                </div>
                <div class="name">奖品图配置</div>
                <div class="interface-text">
                  注意：请勿把谢谢参与设置为奖品图片，当用户已达到最多中奖次数或奖品数量为零时再抽奖会显示谢谢参与！
                </div>
                <div class="prize-List-main">
                  <div class="interface-item" v-for="(item, index) in prizeOriginArray" :key="index">
                    <div class="interface-title">
                      <!-- <div class="title-name">{{ item.Name }}</div> -->
                      <!-- <div>{{JSON.stringify(item)}}</div> -->
                      <div class="title-name" :title="item.Name"><span v-if="item.PrizeCategory == 2"
                          style="color: red">安慰奖：</span>{{ item.Name }}</div>
                    </div>
                    <div class="interface-upload">
                      <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ id: item.ID }"
                        :http-request="changePrizeImg">
                        <img v-if="item.Photo2" :src="formatImgUrl(item.Photo2, 100, 100, 3, 90, 'png')" class="avatar"
                          alt width="100%" />
                        <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                        <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                      </el-upload>
                      <el-tooltip class="item" effect="dark" content="图片像素宽度建议为200px，格式为jpg\bmp\png"
                        placement="top-start">
                        <div class="title-icon">?</div>
                      </el-tooltip>
                    </div>
                  </div>
                  <!-- 谢谢参与 -->
                  <div class="interface-item">
                    <div class="interface-title">
                      <div class="title-name">谢谢参与</div>
                    </div>
                    <div class="interface-upload">
                      <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                        :data="{ name: 'ThanksImg' }" :http-request="uploadSuccessImg">
                        <img v-if="interfaceObj.ThanksImg"
                          :src="formatImgUrl(interfaceObj.ThanksImg, 140, 140, 3, 90, 'png')" class="avatar" alt
                          width="100%" />
                        <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                        <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                      </el-upload>
                      <el-tooltip class="item" effect="dark" content="图片像素宽度建议为200px，格式为jpg\bmp\png"
                        placement="top-start">
                        <div class="title-icon">?</div>
                      </el-tooltip>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-form>

        <el-row style="text-align: center">
          <el-button type="primary" @click="prev()" v-show="this.active != 0 && !this.isEdit">上一步</el-button>
          <el-button type="primary" @click="save()" v-show="this.active != 3 && !this.isEdit">下一步</el-button>
          <el-button type="primary" @click="save()" v-show="this.active != 3 && this.isEdit">保存</el-button>
          <el-button type="primary" @click="allSave()" v-show="!isDetail && this.active == 3">保存</el-button>
        </el-row>
      </el-row>
      <Prize ref="prizeRef" @rowSelecteds="rowSelected"></Prize>
    </div>
    <el-dialog :visible.sync="dspecial" width="50%" title="编辑奖品">
      <el-form :model="specialrow" label-width="120px" :rules="specialRules" ref="specialForm">
        <el-form-item v-if="specialrow.PrizeType != 4" label="商品库存">
          <span>{{ specialrow.StockCount || StockCount }}</span>
        </el-form-item>
        <el-form-item label="奖品名称" prop="Name">
          <el-input v-model="specialrow.Name" style="width: 50%"></el-input>
          <span v-if="specialrow.PrizeType == 4" style="color:red"><br> *修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请下架该奖项后进行新增奖项</span>
        </el-form-item>
        <el-form-item v-if="specialrow.PrizeType == 4 && specialrow.Bonus > 0" label="积分值">
          <span>{{ specialrow.Bonus }}积分</span>
        </el-form-item>
        <el-form-item label="奖品等级" prop="PrizeCategory">
          <el-select v-model="specialrow.PrizeCategory" style="width: 50%" :disabled="specialrow.ShelfStatus == 2">
            <el-option label="普通奖" :value="1"></el-option>
            <el-option label="安慰奖" :value="2"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="奖品数量" prop="PrizeCount">
          <el-input-number v-Int :min="0" v-model="specialrow.PrizeCount" :controls="false"
            :disabled="specialrow.ID > 0" style="width: 50%"></el-input-number>
        </el-form-item>
        <el-form-item label="展示价(元)" prop="Price">
          <el-input-number :min="0" v-model="specialrow.Price" :controls="false" style="width: 50%"></el-input-number>
        </el-form-item>
        <el-form-item label="奖品图" prop="Photo">
          <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handleAvatarPrize">
            <img v-if="formPrize.img" :src="formPrize.img" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon"></i>
            <div slot="tip" class="el-upload__tip">
              只能上传jpg/png文件，750x750
            </div>
          </el-upload>
        </el-form-item>
        <el-form-item label="出奖概率" prop="Chance" v-if="specialrow.PrizeCategory != 2">
          <el-input-number :precision="4" :disabled="specialrow.ShelfStatus == 2" :min="0" v-model="specialrow.Chance"
            :controls="false" style="width: 50%"></el-input-number>%
        </el-form-item>
        <el-form-item label="排序权重" prop="SortNum" v-if="specialrow.PrizeCategory != 2">
          <el-input-number v-Int :min="0" v-model="specialrow.SortNum" :controls="false"
            style="width: 50%"></el-input-number>数字越大排序越靠前
        </el-form-item>
        <el-form-item label="奖品描述" prop="PrizeDesc">
          <el-input type="textarea" maxlength="50" v-model="specialrow.PrizeDesc" style="width: 50%"></el-input>
        </el-form-item>
        <el-form-item label="高级设置">
          <el-label style="color:red;">注：开启后至少需配置一项，方可保存。</el-label>
          <el-switch v-model="specialrow.IsEnableAdvancedSetting"></el-switch>
        </el-form-item>
        <el-form-item label="发放规则" v-if="specialrow.IsEnableAdvancedSetting == true" prop="PrizeRemainCountByDay">
          每日配额
          <el-input-number v-Int :min="0" @input="PrizeCountByDayInput($event)" :value="specialrow.PrizeCountByDay"
            :controls="false"></el-input-number>
          <span style="margin-left: 10px">件,本期剩余{{ specialrow.PrizeRemainCountByDay || 0 }}件 ,本期已发放{{
            specialrow.PrizeSendByDay || 0 }}件；</span>
          <span style="color:red;">注：每日配额不得设置为0。</span>
        </el-form-item>
        <el-form-item label="中奖限制" v-if="specialrow.IsEnableAdvancedSetting == true">
          每人至多中奖
          <el-input v-Int :min="0" v-model="specialrow.WinCountLimitByUser" style="width:100px"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"></el-input>
          <span style="margin-left: 10px">次</span>
        </el-form-item>
        <el-form-item label="出奖限制" v-if="specialrow.IsEnableAdvancedSetting == true">
          <el-select v-model="specialrow.PrizeLimitType" size="small" placeholder="请选择" style="width: 120px" clearable>
            <el-option :value="0" label="请选择" />
            <el-option :value="1" label="积分消耗" />
            <el-option :value="2" label="参与次数" />
            <!-- <el-option :value="4" label="参与人数" /> -->
          </el-select>
          达到
          <el-input v-Int :min="1" v-model="specialrow.PrizeLimitCount" :disabled="specialrow.PrizeLimitType === null ||
            specialrow.PrizeLimitType === 0 ||
            specialrow.PrizeLimitType === undefined ||
            specialrow.PrizeLimitType === ''
            " style="width:100px" oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"></el-input>
          <span style="margin-left: 10px">后放出奖品</span>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button @click="dspecial = false">取 消</el-button>
        <el-button type="primary" @click="saveSpecialRow()">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog title="调整奖品总配额" :visible.sync="dialogPrizeCountVisible" style="width: 50%; margin: 0 auto">
      <el-form :model="formData">
        <el-form-item label="商品库存" v-if="prizeCountFormData.PrizeType != 4">{{ StockCount }}</el-form-item>
        <el-form-item label="商品库存" v-if="prizeCountFormData.PrizeType == 4">无上限</el-form-item>
        <el-form-item label="当前奖品剩余数量">{{ prizeCountFormData.PrizeCount }}</el-form-item>
        <el-form-item label="调整数量" label-width="100px">
          <el-input-number v-model="prizeCountFormData.ChangeCount"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveChangePrizeCount()">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="编辑样式" :visible.sync="editTextStyle" style="width: 50%; margin: 0 auto">
      <el-form :model="formData">
        <el-form-item label="标准文案" label-width="100px">
          <div class="edit-text-item">
            <div>文字大小</div>
            <div class="edit-text-ipt">
              <el-input v-model="editTextStyleObj.StandardFontSize"></el-input>
            </div>
            <div>PX</div>
          </div>
          <div class="edit-text-item">
            <div>文字颜色</div>
            <div class="edit-text-ipt">
              <el-color-picker v-model="editTextStyleObj.StandardFontColor"></el-color-picker>
            </div>
          </div>
        </el-form-item>
        <el-form-item label="数字文案" label-width="100px">
          <div class="edit-text-item">
            <div>文字大小</div>
            <div class="edit-text-ipt">
              <el-input v-model="editTextStyleObj.NumberFontSize"></el-input>
            </div>
            <div>PX</div>
          </div>
          <div class="edit-text-item">
            <div>文字颜色</div>
            <div class="edit-text-ipt">
              <el-color-picker v-model="editTextStyleObj.NumberFontColor"></el-color-picker>
            </div>
          </div>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editTextStyle = false">取 消</el-button>
        <el-button type="primary" @click="saveEditText()">确 定</el-button>
      </div>
    </el-dialog>
    <!-- <mc-shake></mc-shake> -->
  </div>
</template>
<script>
import Editor from '@/components/Editor'
import mcShake from '@/components/UI/slotmachine.vue'
import { UpLoad } from '@/api/upload'
import { getWecomConfig } from '@/api/lottery/globalconfig'
import Prize from '@/components/Prize'
import {
  addRotary,
  modifyBaseRotary,
  modifyPrizeRotary,
  deleteRotary,
  getRotaryByID,
  editRuleConfig,
  getRuleConfigByID,
  addPrizeMulti,
  getPrizeMultiApi,
  getPrizeApi,
  getUIConfigByID,
  editUIConfig,
  prizeShelfOff,
  prizeShelfOn,
  adjustPrizeCount,
  existsShelfOnPrize,
} from '@/api/lottery/rotary'
import { getMemberCardTypeList, getStockCount } from '@/api/lottery/lotterytype'
import { formatImgUrl, uploadSuccess, parseFilePath, uploadFile } from '@/utils'
import Pagination from '@/components/Pagination'
import imgup from '@/components/ImgUp'
import qwForm from '@/components/qw/qwForm'
export default {
  components: { Prize, Editor, Pagination, imgup, mcShake, qwForm },
  data () {
    let checkCountByFree = (rule, value, callback) => {
      debugger
      if (!value && value != 0) {
        callback(new Error('必填'))
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
        const r = /^\+?[0-9][0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入整数'))
        }
      }

      callback()
    }
    let checkWinCountLimit = (rule, value, callback) => {
      debugger
      if (!value || value == '') {
        return callback()
      }
      if (value < 0) {
        callback(new Error('不能输入负数'))
      }
      const r = /^\+?[0-9][0-9]*$/
      if (!r.test(value)) {
        return callback(new Error('请输入整数'))
      }

      callback()
    }

    const validateDayOfWeekList = (rule, value, callback) => {
      if (!value) {
        callback(new Error('所选日期不能为空'))
      } else if (value.length == 0) {
        callback(new Error('所选日期不能为空'))
      } else {
        callback()
      }
    }
    const validateMemberList = (rule, value, callback) => {
      if (!value) {
        callback(new Error('所选会员列表不能为空'))
      } else if (value.length == 0) {
        callback(new Error('所选会员列表不能为空'))
      } else {
        callback()
      }
    }

    const validatePrizeRemainCountByDay = (rule, value, callback) => {
      if (value < 0) {
        callback(new Error('本期剩余不能为负数'))
      } else {
        callback()
      }
    }
    return {
      form: {
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
      },
      formPrize: {
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
      },
      active: 0,
      dpVisible: false,
      isDetail: false,
      isEdit: false,
      isPrizeList: false,
      StockCount: 0,
      IsCanWechatConfig: false,
      memberTypeList: [],
      formData: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        DateTime: [],
        Name: '',
        Content: '',
        Explain: '',
        ExpireTime: 7,
        PrizeName: '',
        Photo: '',
        ImgUrl: '',
        WeixinRelay: { Title: '', Content: '', Photo: '' },
        DayOfWeekList: [1, 2, 3, 4, 5, 6, 7],
        TimeList: [],
        OffLineTisp: '',
        NoChanceTips: '',
        UserGradeTips: '',
        NotMemberTips: '',
        NotBeginningTips: '',
        Status: 0,
      },
      formData3: {
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 1,
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        WeComContactsConfig: '', //机会加赠企微联系人配置
        WeComContactsQrCode: '', //机会加赠企微
        WeComCrowdConfig: '', //机会加赠企微群
        WeComCrowdQrCode: '', //机会加赠企微群码配置
      },
      formData1: {
        lotteryID: 0,
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        IsShowJoinCount: true,
        FakeJoinCount: 0,
        FreeCountByDay: 0,
        IsEnableExchangeBonus: false,
        IsEnableChanceLimitBonus: false,
        IsEnableExchangeShare: false,
        IsShowShareButton: false,
        IsEnableChanceLimitShare: false,
        IsClearedByDay: false,
        Bonus: 0,
        GetTypeBonus: 1,
        GetChanceCountLimitBonus: 0,
        ChanceCountShare: 0,
        GetTypeShare: 1,
        GetChanceCountLimitShare: 0,
        JoinMemberTypeList: [],
        DailyChanceList: [],
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 0,
        WeComContactsConfig: '',
        WeComContactsQrCode: '',
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 0,
        WeComCrowdConfig: '',
        WeComCrowdQrCode: '',
      },
      formData2: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        LotteryType: 5,
      },
      IsEnableChanceLimitBonus: false,
      prizeCountFormData: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchData: {},
      DateTime: [],
      recordVisible: false,
      dialogPrizeCountVisible: false,
      form1Rules: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
        Content: [{ required: true, message: '必填', trigger: 'blur' }],
        DateTime: [{ required: true, message: '必填', trigger: 'change' }],
        DayOfWeekList: [
          {
            required: true,
            trigger: 'focus',
            validator: validateDayOfWeekList,
          },
        ],
      },
      form2Rules: {
        JoinMemberTypeList: [{ required: true, trigger: 'focus', validator: validateMemberList }],
        GetChanceCountLimitBonus: [{ required: true, message: '必填', trigger: 'blur' }],
        // ExpireTime: [
        //   { required: true, message: '必填', trigger: 'blur' },
        //   { type: 'number', message: '必须为数字' },
        // ],
        // Bonus: [{ required: true, message: '必填', trigger: 'blur' }],
        // CountByFree: [
        //   { required: true, validator: checkCountByFree, trigger: 'blur' },
        //   { type: 'number', message: '必须为数字' },
        // ],
        // CountLimitByDay: [{ required: true, message: '必填', trigger: 'blur' }],
        // WinCountLimit: [{ validator: checkWinCountLimit, trigger: 'blur' }],
      },
      specialRules: {
        PrizeCount: [{ required: true, message: '必填', trigger: 'blur' }],
        //Price: [{ required: true, message: "必填", trigger: "blur" }],
        // Photo: [{ required: true, message: '必填', trigger: 'blur' }],
        PrizeCategory: [{ required: true, message: '必填', trigger: 'blur' }],
        Chance: [{ required: true, message: '必填', trigger: 'blur' }],
        PrizeRemainCountByDay: [{ required: false, trigger: 'focus', validator: validatePrizeRemainCountByDay }],
      },
      timestamp: 0,
      prizeCountDisable: true,
      refID: 0,
      isNormal: false,
      normalTable: [],
      prizeTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      specialTable: [],
      dnormal: false,
      dspecial: false,
      normalrow: {},
      specialrow: { Photo: '' },
      rowIndex: -1,
      totalChance: 0,
      specialForm: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      // 界面设置
      mainStyle: 'transform: rotate(0deg)',
      arr: [],
      interfaceObj: {
        PrizeAreaImg: 'sp_mall/6f/pe/x8/86-911a-4bc1-8f71-fc79b3cf0566.png',
        PrizeAreaImgMarginTop: 200,
        WinButtonImg: 'sp_mall/64/p8/q2/24-e611-4c89-af6b-9b35264e6eec.png',
        WinButtonMarginTop: 145,
        BackGroundImg: 'sp_mall/6d/p8/q8/44-3368-4cd0-aa59-9a1fdd40b79a.png',
        StartButtonImg: 'sp_mall/68/pe/q9/2b-4b8b-416c-a3c2-efd1ce20fcd8.png',
        CuttingLineImg: '#FFC6D1',
        BackGroundColor: '#f13b85',
        ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
        JoinFontStyle: {
          StandardFontSize: 10,
          StandardFontColor: '#ffffff',
          NumberFontSize: 10,
          NumberFontColor: '#ffffff',
        },
        PrizeMultiImgList: [],
        ChanceFontStyle: {
          StandardFontSize: 12,
          StandardFontColor: '#ffffff',
          NumberFontSize: 12,
          NumberFontColor: '#ffffff',
        },
        CuttingLineLength: 120,
      },
      // 编辑文字样式弹窗
      editTextStyle: false,
      prizeOriginArray: [], //奖品原数据
      isDrawRecord: false,
      editTextStyleObj: {
        StandardFontSize: '',
        StandardFontColor: '',
        NumberFontSize: '',
        NumberFontColor: '',
      },
      uiLoading: false,
      isDrawRecord: false,
      lineStyle: '', //切割线的样式
      // 模板数据数组
      mouldArr: [
        {
          PrizeAreaImg: 'sp_mall/6f/pe/x8/86-911a-4bc1-8f71-fc79b3cf0566.png',
          PrizeAreaImgMarginTop: 200,
          WinButtonImg: 'sp_mall/64/p8/q2/24-e611-4c89-af6b-9b35264e6eec.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/6d/p8/q8/44-3368-4cd0-aa59-9a1fdd40b79a.png',
          StartButtonImg: 'sp_mall/68/pe/q9/2b-4b8b-416c-a3c2-efd1ce20fcd8.png',
          CuttingLineImg: '#FFC6D1',
          BackGroundColor: '#f13b85',
          ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: '#ffffff',
            NumberFontSize: 10,
            NumberFontColor: '#ffffff',
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: '#ffffff',
            NumberFontSize: 12,
            NumberFontColor: '#ffffff',
          },
          CuttingLineLength: 120,
        },
        {
          PrizeAreaImg: 'sp_mall/62/qb/p0/63-fb47-4650-b099-fa2944f4e350.png',
          PrizeAreaImgMarginTop: 200,
          WinButtonImg: 'sp_mall/6d/q2/p9/20-53fe-4cc8-bf7a-202719cec26d.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/61/q4/p5/97-6de5-4e5e-9c3c-a360c3b73870.png',
          StartButtonImg: 'sp_mall/69/qc/p7/52-35c4-4a3b-b8e3-4aa359200a18.png',
          CuttingLineImg: '#FB722D',
          BackGroundColor: 'rgb(245 176 125)',
          ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: '#ffffff',
            NumberFontSize: 10,
            NumberFontColor: '#ffffff',
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: '#ffffff',
            NumberFontSize: 12,
            NumberFontColor: '#ffffff',
          },
          CuttingLineLength: 100,
        },
        //模板三
        {
          PrizeAreaImg: 'sp_mall/69/q1/pa/2b-03e0-4ed3-a6ca-416df8db763b.png',
          PrizeAreaImgMarginTop: 220,
          WinButtonImg: 'sp_mall/64/qd/p8/79-9f82-4693-8518-381835554bbd.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/6c/q1/p9/8d-0b49-4850-a3f3-69fd0bf62835.gif',
          StartButtonImg: 'sp_mall/69/q5/pb/9a-1fe5-4a85-b6a6-a12cce019b14.png',
          CuttingLineImg: '#E6B761',
          BackGroundColor: 'rgb(181 28 40)',
          ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: '#ffffff',
            NumberFontSize: 10,
            NumberFontColor: '#ffffff',
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: '#ffffff',
            NumberFontSize: 12,
            NumberFontColor: '#ffffff',
          },
          CuttingLineLength: 120,
        },
        //模板四
        {
          PrizeAreaImg: 'sp_mall/69/q0/p9/6e-21c7-46b1-ab4c-bdcea3c0180e.png',
          PrizeAreaImgMarginTop: 220,
          WinButtonImg: 'sp_mall/66/q5/p3/dc-4773-4655-88c9-cfa0dd6ff07c.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/63/q3/pe/a0-e9a1-407a-b110-50093cca1ef0.gif',
          StartButtonImg: 'sp_mall/66/q3/p9/c3-61d3-4949-9932-e16b5ddf863b.png',
          CuttingLineImg: '#DCDFE6',
          BackGroundColor: 'rgb(163 234 215)',
          ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
          JoinFontStyle: {
            StandardFontSize: 10,
            StandardFontColor: '#ffffff',
            NumberFontSize: 10,
            NumberFontColor: '#ffffff',
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
            StandardFontSize: 12,
            StandardFontColor: '#ffffff',
            NumberFontSize: 12,
            NumberFontColor: '#ffffff',
          },
          CuttingLineLength: 120,
        },
      ],
    }
  },
  created () {
    let id = this.$route.query.id
    this.isDetail = this.$route.query.isDetail == 'true' ? true : false
    let isPrizeList = this.$route.query.isPrizeList == 'true' ? true : false
    if (isPrizeList) {
      this.active = 2
    }
    this.getConfig()
    this.initMemberTypeList()
    this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[0]))
    this.$route.meta.title = ''
    if (id && id > 0) {
      if (this.isDetail) {
        this.$route.meta.title = '活动详情'
      } else {
        this.$route.meta.title = '编辑活动'
        this.isEdit = true
      }
      this.getByID(id).then(r => this.getRuleConfigByID(id).then(d => this.getPrizeMulti(id)))
    }
    // console.log(formatImgUrl(this.interfaceObj.ThanksImg, 140, 140, 3, 90, 'png'))
  },
  watch: {
    'interfaceObj.CuttingLineLength': function (oldVal, newVal) {
      this.changeLine()
    },
  },
  methods: {
    goBack () {
      let params = { mallID: this.$route.query.mallID, lotteryType: 5 }
      this.$router.push({ name: 'RotaryIndex', query: params })
    },
    prizePaginationFunc (e) {
      this.prizeTable.pageIndex = e.page
      this.prizeTable.pageSize = e.limit
      this.prizeTable.listLoading = true
      this.getPrizeTable()
    },
    goShowTips () {
      window.open('https://developers.weixin.qq.com/miniprogram/product/#_5-1-%E6%BB%A5%E7%94%A8%E5%88%86%E4%BA%AB%E8%A1%8C%E4%B8%BA', '_blank')
    },
    showFormData () {
      console.log(this.$refs['qwForm'].getData())
    },
    async getPrizeTable () {
      this.prizeTable.total = this.specialTable.length
      let begin = (this.prizeTable.pageIndex - 1) * this.prizeTable.pageSize
      let end = this.prizeTable.pageIndex * this.prizeTable.pageSize
      this.prizeTable.pageData = this.specialTable.slice(begin, end)
      this.prizeTable.listLoading = false
    },
    async getConfig () {
      debugger
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    setFormData () {
      this.formData3 = {
        IsOpenJoinThreshold: true,
        ThresholdType: 0,
        IsOpenAddWeComContacts: true,
        WeComContactsSendChance: 2,
        IsOpenAddWeComCrowd: true,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: 399,
        WeComContactsConfig: '', //机会加赠企微联系人配置
        WeComContactsQrCode: '', //机会加赠企微
        WeComCrowdConfig: '', //机会加赠企微群
        WeComCrowdQrCode: '', //机会加赠企微群码配置
      }
    },
    goBack () {
      let params = { mallID: this.$route.query.mallID, lotteryType: 5 }
      this.$router.push({ name: 'RotaryIndex', query: params })
    },
    goShowTips () {
      window.open('https://developers.weixin.qq.com/miniprogram/product/#_5-1-%E6%BB%A5%E7%94%A8%E5%88%86%E4%BA%AB%E8%A1%8C%E4%B8%BA', '_blank')
    },
    //选择不同的模板
    selectMould (index) {
      this.$confirm('更换模板将重置当前界面设置，保存后生效，是否继续?', '提示', {
        type: 'warning',
      })
        .then(() => {
          var _thankImg = this.interfaceObj.ThanksImg
          this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[index - 1]))
          this.interfaceObj.ThanksImg = _thankImg
          this.changeLine()
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消修改',
          })
        })
    },
    changeStep (e) {
      if (this.isEdit || this.isDetail) {
        this.active = e
        if (e === 3) {
          this.getUIConfig()
        }
      }
    },
    PrizeCountByDayInput (e) {
      let v = 0
      if (!e) {
        v = 0 - (this.specialrow.PrizeCountByDay || 0)
      } else {
        v = e - (this.specialrow.PrizeCountByDay || 0)
      }
      if (this.specialrow.PrizeRemainCountByDay == undefined) {
        this.specialrow.PrizeRemainCountByDay = 0
      }
      this.specialrow.PrizeRemainCountByDay = v + this.specialrow.PrizeRemainCountByDay

      if (!e || this.specialrow.PrizeCountByDay === 0) {
        this.specialrow.PrizeCountByDay = undefined
      } else {
        this.specialrow.PrizeCountByDay = e
      }
    },
    async initMemberTypeList () {
      let res = await getMemberCardTypeList({
        MallID: this.$route.query.mallID,
      })
      if (res.d) {
        this.memberTypeList = res.d
        this.memberTypeList.forEach(it => (it.Code = parseInt(it.Code)))
        this.formData1.JoinMemberTypeList = res.d.map(m => m.Code)
        this.formData1.DailyChanceList = res.d.map(m => {
          return { CardTypeID: m.Code }
        })
      }
    },

    async getStock (id, type) {
      let res = await getStockCount({ PrizeType: type, RefID: id })
      if (res.d) {
        this.StockCount = res.d
      }
    },
    getMemberTypeName (code) {
      let memberType = this.memberTypeList.find(it => it.Code === code)
      if (memberType) {
        return memberType.Name
      }
    },
    headerHandle (h, { column, $index }) {
      return h('el-button', {
        props: { type: 'success' },
        domProps: {
          innerHTML: '<i class="el-icon-plus mg-r-5"></i>' + column.label,
        },
        on: {
          click: () => {
            if (this.formData.TimeList == null) this.formData.TimeList = []
            this.formData.TimeList.push({
              BeginTime: '0:00',
              EndTime: '23:59',
            })
          },
        },
      })
    },
    delTime (row) {
      this.$confirm('确认删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.formData.TimeList.splice(row.index, 1)
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除',
          })
        })
    },
    formatImgUrl: formatImgUrl,
    setParentModeVal (value) {
      this.$emit('input', value)
    },
    changeLine (row) {
      let len = this.arr.length
      //处理切割线的样式
      this.lineStyle = `transform: rotate(${360 / (len * 2)}deg);
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${360 / (len * 2)}deg);
                        -webkit-transform-origin: center bottom;
                        background: ${this.interfaceObj.CuttingLineImg};
                        height: ${this.interfaceObj.CuttingLineLength}px;
                        `
    },
    changePrizeImg (obj) {
      uploadSuccess(obj).then(res => {
        var arr = this.prizeOriginArray.map(item => {
          if (item.ID == obj.data.id) {
            item.Photo2 = res.path
            item.Photo = res.path
          }

          return item
        })
        this.handleOriginData(arr)
      })
    },
    uploadSuccessImg (obj) {
      uploadSuccess(obj).then(res => {
        this.interfaceObj[obj.data.name] = res.path
        if (obj.data.name == 'ThanksImg') {
          this.handleOriginData(this.prizeOriginArray)
        }
      })
    },
    //获取ui的配置
    getUIConfig () {
      this.uiLoading = true
      getUIConfigByID({ id: this.formData.ID }).then(res => {
        if (res.m == 1) {
          let data = res.d
          for (let name in this.interfaceObj) {
            this.interfaceObj[name] = data[name] ? data[name] : this.interfaceObj[name]
          }
        }

        this.getPrizeList()
        this.uiLoading = false
      })
    },
    init (arr1, arr2) {
      if (Array.isArray(arr2)) {
        var obj = arr2.length > 0 ? arr2[0] : {}
      } else {
        obj = arr2
      }

      if (Array.isArray(arr2)) {
        var obj = arr2.length > 0 ? arr2[0] : {}
      } else {
        obj = arr2
      }

      this.handlePrizeData(arr1, obj, {
        Name: '谢谢参与',
        Photo: this.interfaceObj.ThanksImg,
        Photo2: this.interfaceObj.ThanksImg,
      })
    },

    editText (status) {
      this.editTextStyle = true
      if (status == 2) {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj.JoinFontStyle))
      } else {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj.ChanceFontStyle))
      }
      this.editTextStatus = status
    },
    saveEditText () {
      if (this.editTextStatus == 2) {
        this.interfaceObj.JoinFontStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
      } else {
        this.interfaceObj.ChanceFontStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
      }
      this.editTextStyle = false
    },
    getPrizeList () {
      let lotteryID = this.formData.ID
      getPrizeMultiApi({ lotteryID: lotteryID }).then(res => {
        if (res.d) {
          this.handleOriginData(res.d)
        }
      })
    },
    getOnePrizeMulti (id, isadjust) {
      let lotteryID = this.formData.ID
      getPrizeApi({ ID: id, lotteryID: lotteryID, LotteryType: 5 }).then(res => {
        if (res.d) {
          // 设置数据
          this.setPrizeValue(res.d, isadjust)
        }
      })
    },
    handleOriginData (data) {
      let PrizeMultiImgList = []
      //过滤出上架普通奖品的商品
      let arr1 = data.filter(item => {
        let obj = {}
        obj.PrizeMultiID = item.ID
        obj.PrizeImg = item.Photo2
        obj.Name = item.Name

        if (item.ShelfStatus == 2) {
          PrizeMultiImgList.push(obj)
        }

        return item.ShelfStatus == 2 && item.PrizeCategory == 1
      })

      if (arr1.length == 0) {
        this.$message.error('请先上架奖品')
        return
      }

      this.interfaceObj.PrizeMultiImgList = PrizeMultiImgList

      this.prizeOriginArray = data.filter(item => {
        return item.ShelfStatus == 2
      })
      // 过滤出安慰奖
      let arr2 = data.filter(item => {
        // item.Photo = formatImgUrl(item.Photo)
        return item.ShelfStatus == 2 && item.PrizeCategory == 2
      })

      this.init(arr1, arr2)
    },
    transitionEnd () {
      this.$alert('动画结束').then(() => {
        this.mainStyle = `transform: rotate(${0}deg);
                        -webkit-transform: rotate(${0}deg)`
      })
    },
    //计算转盘的角度
    handleData (arr) {
      //计算奖品旋转角度
      // arr = [{}, {}, {}, {}, {}, {}, {}, {}, {}, {}];
      //6:30deg 8: 20deg 10: 0
      let addDeg = arr.length < 8 ? 30 : arr.length < 10 ? 22.5 : 18
      var everyDeg = 360 / arr.length
      this.arr = arr.map((item, index) => {
        item.name = item.Name
        item.style = `transform: rotate(${index * everyDeg + addDeg}deg); 
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${index * everyDeg + addDeg}deg);
                        -webkit-transform-origin: center bottom;`

        console.log(index * everyDeg)

        return item
      })
    },
    max2 (arr) {
      let result = {
        Chance: 0,
      }
      arr.forEach(item => {
        if (item.Chance && item.Chance > result.Chance) {
          result = item
        }
      })
      return result
    },
    //处理奖品生成转盘奖品
    handlePrizeData (prizeList, prize1Obj, prize2Obj) {
      let maxObj = this.max2(prizeList)
      let isPrize1 = Object.keys(prize1Obj).length ? true : false,
        allArray = [],
        len = 0

      //确定用什么表盘
      if (prizeList.length > 0 && prizeList.length < 4) {
        len = 6
      } else if (prizeList.length > 3 && prizeList.length < 7) {
        len = 8
      } else {
        len = 10
      }

      //处理切割线的样式
      this.lineStyle = `transform: rotate(${360 / (len * 2)}deg);
                        transform-origin: center bottom;
                        -webkit-transform: rotate(${360 / (len * 2)}deg);
                        -webkit-transform-origin: center bottom;
                        background: ${this.interfaceObj.CuttingLineImg};
                        `

      //定义三个变量prizeArrObj：{ is: false, index: -1 }, prize1Switch: false, prize2Switch: false
      let prizeArrObj = { is: true, index: 0 },
        prize1Switch = true,
        prize2Switch = true,
        thanksEnd = false,
        prize1Num = 0

      for (let i = 0; i < len; i++) {
        if (prizeArrObj.is) {
          if (prizeArrObj.index > prizeList.length - 1) {
            //超过数组长度从头开始选
            prizeArrObj.index = 0
          }

          allArray.push(prizeList[prizeArrObj.index])

          //重置筛选变量
          prizeArrObj.is = false
          prizeArrObj.index++
        } else {
          prizeArrObj.is = true

          //判断是否在添加数量之内
          if (prize1Num >= len - prizeList.length) {
            if (prizeArrObj.index > prizeList.length - 1) {
              //超过数组长度从头开始选
              prizeArrObj.index = 0
            }
            allArray.push(prizeList[prizeArrObj.index])
            prizeArrObj.index++
          } else {
            if (prize1Switch && isPrize1) {
              //安慰奖
              allArray.push(prize1Obj)
              prize1Switch = !prize2Switch
            } else if (prize2Switch) {
              //谢谢参与
              if (!thanksEnd) {
                allArray.push(prize2Obj)
              } else {
                allArray.push(maxObj)
              }
              prize1Switch = true
              prize2Switch = isPrize1 ? false : true
              thanksEnd = true
            }
          }

          prize1Num++
        }
      }
      //绘制表盘
      this.handleData(JSON.parse(JSON.stringify(allArray)))
    },
    next () {
      if (++this.active > 2) this.active = 3
    },
    back () {
      if (--this.active < 1) this.active = 0
    },
    printFn (value) {
      const precision = 14
      return Number(math.format(value, precision))
    },
    addNum (num1, num2) {
      var sq1, sq2, m
      try {
        sq1 = num1.toString().split('.')[1].length
      } catch (e) {
        sq1 = 0
      }
      try {
        sq2 = num2.toString().split('.')[1].length
      } catch (e) {
        sq2 = 0
      }
      m = Math.pow(10, Math.max(sq1, sq2))
      var odds = (num1 * m + num2 * m) / m
      try {
        var fixedNum = sq1 > sq2 ? sq1 : sq2
        fixedNum = fixedNum < 2 ? 2 : fixedNum
        return odds.toFixed(fixedNum)
      } catch (e) {
        return odds
      }
    },
    async prizeShelfOnOp (data, index) {
      if (!data.ID || data.ID <= 0) {
        this.$message.warning('请先编辑奖品信息')
        return
      }
      this.rowIndex = index
      let res = await prizeShelfOn({ ID: data.ID, lotteryID: data.LotteryID })
      if (res.m == 1) {
        this.$message.success('上架成功')
        //this.getPrizeMulti(data.LotteryID)
        this.getOnePrizeMulti(data.ID, true)
      } else {
        this.$message.error(res.e)
      }
    },
    prizeShelfDel (index) {
      let beginIndex = (this.prizeTable.pageIndex - 1) * this.prizeTable.pageSize + index
      this.specialTable.splice(beginIndex, 1);
      if (index == 0 && this.prizeTable.pageIndex > 1 && this.specialTable.length == beginIndex) {
        this.prizeTable.pageIndex = this.prizeTable.pageIndex - 1
      }
      this.getPrizeTable()
    },
    async prizeShelfOffOp (data, index) {
      this.rowIndex = index
      let res = await prizeShelfOff({ ID: data.ID, lotteryID: data.LotteryID })
      if (res.m == 1) {
        this.$message.success('下架成功')
        //this.getPrizeMulti(data.LotteryID)
        this.getOnePrizeMulti(data.ID, true)
      } else {
        this.$message.error(res.e)
      }
    },
    async saveChangePrizeCount () {
      let res = await adjustPrizeCount(this.prizeCountFormData)
      if (res.m == 1) {
        debugger
        this.$message.success('更新成功')
        this.dialogPrizeCountVisible = false
        this.getPrizeMulti(this.prizeCountFormData.LotteryID)
      } else {
        this.$message.error(res.e)
      }
    },
    changePrizeCount (row) {
      if (!row.ID || row.ID <= 0) {
        this.$message.warning('请先编辑奖品信息')
        return
      }
      this.prizeCountFormData = _.cloneDeep(row)
      this.dialogPrizeCountVisible = true
      this.prizeCountFormData.LotteryID = row.LotteryID
      this.getStock(row.RefID, row.PrizeType)
    },

    allSave () {
      this.editUIConfig()
    },
    prev () {
      this.back()
    },

    saveSpecialRow () {
      this.specialrow.LotteryID = this.formData.ID
      this.specialrow.lotteryType = 5
      if (!this.specialrow.Photo || this.specialrow.Photo == '') {
        this.$message.warning('请上传奖品图')
        return
      }
      if (this.specialrow.IsEnableAdvancedSetting) {
        if (
          (!this.specialrow.PrizeCountByDay || this.specialrow.PrizeCountByDay === 0) &&
          (!this.specialrow.WinCountLimitByUser || this.specialrow.WinCountLimitByUser === 0) &&
          (!this.specialrow.PrizeLimitCount || this.specialrow.PrizeLimitCount === 0)
        ) {
          this.$message.warning('奖品高级设置尚未配置！')
          return
        }
      }
      this.$refs.specialForm.validate(val => {
        if (val) {
          this.addPrizeMulti()
        }
      })
    },
    resetTotalChanceAdjust () {
      let totalChance = 0
      this.specialTable.forEach(d => {
        if (d.ShelfStatus == 2 && d.PrizeCategory == 1 && d.PrizeCount > 0) {
          if (d.IsEnableAdvancedSetting === false) {
            totalChance = this.addNum(d.Chance, totalChance)
          } else if ((d.PrizeCountByDay && d.PrizeRemainCountByDay > 0) || !d.PrizeCountByDay) {
            let prizeLimitCount = 0
            if (d.PrizeLimitType === 1) {
              prizeLimitCount = this.formData.IncomeBonus
            } else if (d.PrizeLimitType === 2) {
              prizeLimitCount = this.formData.IncoumeCount
            } else if (d.PrizeLimitType === 4) {
              prizeLimitCount = this.formData.JoinCount
            }
            if (prizeLimitCount >= d.PrizeLimitCount || d.PrizeLimitType === 0 || !d.PrizeLimitType) {
              totalChance = this.addNum(d.Chance, totalChance)
            }
          }
        }
        if (d.IsEnableAdvancedSetting === false || d.PrizeLimitType === 0) {
          d.PrizeLimitType = null
        }
      })
      this.totalChance = totalChance
    },
    setPrizeValue (d, isadjust) {
      debugger
      var letIndex = (this.prizeTable.pageIndex - 1) * this.prizeTable.pageSize + this.rowIndex
      this.specialTable.splice(letIndex, 1, d);
      // 是否计算中奖概率
      if (isadjust) {
        this.resetTotalChanceAdjust()
      }
      this.getPrizeTable()
    },
    async addPrizeMulti () {
      if (!this.specialrow.PrizeLimitType) {
        this.specialrow.PrizeLimitType = 0
      }
      if (!this.specialrow.IsEnableAdvancedSetting) {
        this.specialrow.PrizeCountByDay = undefined
        this.specialrow.PrizeRemainCountByDay = 0
        this.specialrow.WinCountLimitByUser = ''
        this.specialrow.PrizeLimitCount = ''
        this.specialrow.PrizeLimitType = 0
      }
      let res = await addPrizeMulti(this.specialrow)
      if (res.m == 1) {
        this.dspecial = false
        if (this.specialrow.ID > 0) {
          this.getOnePrizeMulti(res.d, false)
        } else {
          this.getOnePrizeMulti(res.d, false)
        }
        console.log("Save:" + JSON.stringify(this.specialrow))

        //this.getPrizeMulti(this.specialrow.LotteryID)
      } else {
        this.$message.error(res.e)
        return
      }
    },
    async getPrizeMulti (lotteryID) {
      this.prizeTable.listLoading = true
      let res = await getPrizeMultiApi({ lotteryID: lotteryID })
      let totalChance = 0
      if (res.d) {
        res.d.forEach(d => {
          if (d.ShelfStatus == 2 && d.PrizeCategory == 1 && d.PrizeCount > 0) {
            if (d.IsEnableAdvancedSetting === false) {
              totalChance = this.addNum(d.Chance, totalChance)
            } else if ((d.PrizeCountByDay && d.PrizeRemainCountByDay > 0) || !d.PrizeCountByDay) {
              let prizeLimitCount = 0
              if (d.PrizeLimitType === 1) {
                prizeLimitCount = this.formData.IncomeBonus
              } else if (d.PrizeLimitType === 2) {
                prizeLimitCount = this.formData.IncoumeCount
              } else if (d.PrizeLimitType === 4) {
                prizeLimitCount = this.formData.JoinCount
              }
              if (prizeLimitCount >= d.PrizeLimitCount || d.PrizeLimitType === 0 || !d.PrizeLimitType) {
                totalChance = this.addNum(d.Chance, totalChance)
              }
            }
          }
          if (d.IsEnableAdvancedSetting === false || d.PrizeLimitType === 0) {
            d.PrizeLimitType = null
          }
        })
        this.specialTable = res.d
        this.getPrizeTable()
        this.totalChance = totalChance
      }
      this.prizeTable.listLoading = true
    },

    editSpecialPrize (e, index) {
      let row = _.cloneDeep(e)
      this.specialrow = []
      this.formPrize.img = ''
      if (row.Photo) {
        let file = parseFilePath(row.Photo)
        this.formPrize.img = `${file.prev}`
      }
      this.rowIndex = index
      this.specialrow = row
      this.specialrow = Object.assign({}, this.specialrow)
      if (this.specialrow.PrizeCategory === 0) {
        this.$delete(this.specialrow, 'PrizeCategory')
      }
      this.dspecial = true
      this.getStock(row.RefID, row.PrizeType)
    },
    convertChangePrizeType (type) {
      switch (type) {
        case 1:
          return '实物'
          break
        case 2:
          return '虚拟商品'
          break
        case 3:
          return '券'
          break
        case 4:
          return '积分'
          break
        default:
          return ''
          break
      }
    },
    convertPrizeCategory (type) {
      switch (type) {
        case 1:
          return '普通奖'
          break
        case 2:
          return '安慰奖'
          break
        default:
          return ''
          break
      }
    },

    async getList () {
      if (this.formData.ID) {
        this.searchData.LotteryID = this.formData.ID
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getFakeDatasApi(this.searchData)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }
      this.table.listLoading = false
    },
    paginationFunc (e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },

    async getByID (id) {
      let res = await getRotaryByID({ id: id })
      if (res.d.WeixinRelay.Photo) {
        let file = parseFilePath(res.d.WeixinRelay.Photo)
        this.form.img = `${file.prev}`
      }
      this.refID = res.d.RefID
      res.d.DateTime = [res.d.StartTime, res.d.EndTime]
      this.formData = res.d
      this.formData.ID = id
      this.formData.DayOfWeekList = res.d.DayOfWeekList ? res.d.DayOfWeekList : [1, 2, 3, 4, 5, 6, 7]
    },
    async getRuleConfigByID (id) {
      let res = await getRuleConfigByID({ id: id })
      if (res.d != null && res.d.ID > 0) {
        this.formData1 = res.d
        this.isDrawRecord = res.d.IsDrawRecord
        this.IsEnableChanceLimitBonus = res.d.IsEnableChanceLimitBonus
        this.formData1.JoinMemberTypeList = res.d.JoinMemberTypeList ? res.d.JoinMemberTypeList : []
        this.formData3.IsOpenJoinThreshold = res.d.IsOpenJoinThreshold
        this.formData3.ThresholdType = res.d.ThresholdType
        this.formData3.ThresholdFirstID = res.d.ThresholdFirstID
        this.formData3.ThresholdSecondID = res.d.ThresholdSecondID
        this.formData3.IsOpenAddWeComContacts = res.d.IsOpenAddWeComContacts
        this.formData3.WeComContactsSendChance = res.d.WeComContactsSendChance
        this.formData3.WeComContactsConfig = res.d.WeComContactsConfig
        this.formData3.WeComContactsQrCode = res.d.WeComContactsQrCode
        this.formData3.IsOpenAddWeComCrowd = res.d.IsOpenAddWeComCrowd
        this.formData3.WeComCrowdSendChance = res.d.WeComCrowdSendChance
        this.formData3.WeComCrowdConfig = res.d.WeComCrowdConfig
        this.formData3.WeComCrowdQrCode = res.d.WeComCrowdQrCode

        let dailyChances = this.memberTypeList.map(m => {
          return { CardTypeID: m.Code }
        })
        if (res.d.DailyChanceList !== null && res.d.DailyChanceList !== []) {
          dailyChances.forEach(it => {
            let item = res.d.DailyChanceList.find(m => m.CardTypeID === it.CardTypeID)
            if (item) {
              it.ChanceCountInit = item.ChanceCountInit
              it.FreeCountByDay = item.FreeCountByDay
            }
          })
        }
        this.formData1.DailyChanceList = dailyChances
      }
      this.formData1.LotteryID = id
    },
    async getUIConfigByID (id) {
      let res = await getUIConfigByID({ id: id })
      if (res.d != null && res.d.ID > 0) {
        this.formData1 = res.d
      }
      this.formData1.LotteryID = id
    },

    save () {
      if (this.active == 0) {
        this.$refs.Form1.validate(val => {
          if (val) {
            this.formData.StartTime = this.formData.DateTime[0]
            this.formData.EndTime = this.formData.DateTime[1]
            if (this.formData.ID > 0) {
              this.modifyBaseRotary()
            } else {
              this.addRotary()
            }
          }
        })
      } else if (this.active == 1) {
        this.$refs.Form2.validate(val => {
          if (val) {
            this.editRuleConfig()
          }
        })
      } else if (this.active == 2) {
        if (this.specialTable.length > 0) {
          this.modifyPrizeRotary()
        } else {
          this.$message.warning('请添加奖品')
        }
      }
    },
    async addRotary () {
      let res = await addRotary(this.formData)
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        this.formData.ID = res.d
        if (!this.isEdit) {
          this.next()
        } else {
          this.$message.success('保存成功')
        }
      }
    },
    async modifyBaseRotary () {
      let res = await modifyBaseRotary(this.formData)
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        if (!this.isEdit) {
          this.next()
        } else {
          this.$message.success('保存成功')
        }
      }
    },
    async editRuleConfig () {
      //this.formData.PrizeMultiParamList = this.specialTable
      this.formData1.LotteryID = this.formData.ID
      this.formData1.ID = 0
      this.formData1.LotteryType = 5
      if (this.formData1.IsEnableExchangeBonus == false) {
        //机会兑换关闭
        this.formData1.Bonus = 0
        this.formData1.IsEnableChanceLimitBonus = false
        this.formData1.GetChanceCountLimitBonus = 0
      }
      if (this.formData1.IsEnableChanceLimitBonus == false) {
        //设置兑换上限关闭
        this.formData1.GetChanceCountLimitBonus = 0
      } else {
        if (!this.formData1.GetChanceCountLimitBonus) {
          this.$message.error('兑换上限机会次数必填')
          return
        }
      }
      if (this.formData1.IsEnableExchangeShare == false) {
        //分享关闭
        this.formData1.ChanceCountShare = 0
        this.formData1.IsEnableChanceLimitShare = false
        this.formData1.GetChanceCountLimitShare = 0
      }
      if (this.formData1.IsEnableChanceLimitShare == false) {
        //分享上限关闭
        this.formData1.GetChanceCountLimitShare = 0
      }
      if (
        this.formData1.IsEnableChanceLimitShare == true &&
        this.formData1.ChanceCountShare != 0 &&
        (this.formData1.GetChanceCountLimitShare < this.formData1.ChanceCountShare ||
          this.formData1.GetChanceCountLimitShare % this.formData1.ChanceCountShare != 0)
      ) {
        this.$message.error('分享上限需是分享获得的整数倍')
        return
      }

      //企微
      if (this.$refs['qwForm'] == undefined) {
        this.formData1.IsOpenJoinThreshold = false
        // 未打开参与门槛限制
        this.formData1.ThresholdType = 0
        this.formData1.ThresholdFirstID = ''
        this.formData1.ThresholdSecondID = ''
        this.formData1.IsOpenAddWeComContacts = false
        this.formData1.WeComContactsSendChance = 1
        this.formData1.WeComContactsConfig = ''
        this.formData1.WeComContactsQrCode = ''
        this.formData1.IsOpenAddWeComCrowd = false
        this.formData1.WeComCrowdSendChance = 1
        this.formData1.WeComCrowdConfig = ''
        this.formData1.WeComCrowdQrCode = ''
      } else {
        var wecomData = this.$refs['qwForm'].getData()
        this.formData1.IsOpenJoinThreshold = wecomData.IsOpenJoinThreshold
        if (wecomData.IsOpenJoinThreshold) {
          if (wecomData.ThresholdType == '' || wecomData.ThresholdType == 0) {
            this.$message.error('请选择参与门槛')
            return
          }
          if (wecomData.ThresholdType == 1) {
            if (wecomData.ThresholdFirstID == '') {
              this.$message.error('请配置企微客户联系人')
              return
            }
            if (wecomData.ThresholdSecondID == '') {
              this.$message.error('请配置联系人企微二维码')
              return
            }
          } else if (wecomData.ThresholdType == 2) {
            if (wecomData.ThresholdFirstID == '') {
              this.$message.error('请配置企微群')
              return
            }
            if (wecomData.ThresholdSecondID == '') {
              this.$message.error('请配置企微群二维码')
              return
            }
          } else if (wecomData.ThresholdType == 3) {
            if (wecomData.ThresholdFirstID == '') {
              this.$message.error('请配置企微客户')
              return
            }
          } else {
            this.$message.error('请选择参与门槛')
            return
          }

          // 打开了参与门槛限制
          this.formData1.ThresholdType = wecomData.ThresholdType
          this.formData1.ThresholdFirstID = wecomData.ThresholdFirstID
          this.formData1.ThresholdSecondID = wecomData.ThresholdSecondID
        } else {
          // 未打开参与门槛限制
          this.formData1.ThresholdType = 0
          this.formData1.ThresholdFirstID = ''
          this.formData1.ThresholdSecondID = ''
        }
        if (wecomData.IsOpenAddWeComContacts) {
          if (wecomData.WeComContactsSendChance == '' || wecomData.WeComContactsSendChance == 0) {
            this.$message.error('请配置机会加赠企微客户联系人赠送机会次数')
            return
          }
          if (wecomData.WeComContactsConfig == '' || wecomData.WeComContactsConfig == 0) {
            this.$message.error('请配置机会加赠的企微客户联系人')
            return
          }
          if (wecomData.WeComContactsQrCode == '' || wecomData.WeComContactsQrCode == 0) {
            this.$message.error('请配置机会加赠的联系人企微二维码')
            return
          }
          this.formData1.IsOpenAddWeComContacts = wecomData.IsOpenAddWeComContacts
          this.formData1.WeComContactsSendChance = wecomData.WeComContactsSendChance
          this.formData1.WeComContactsConfig = wecomData.WeComContactsConfig
          this.formData1.WeComContactsQrCode = wecomData.WeComContactsQrCode
        } else {
          this.formData1.IsOpenAddWeComContacts = false
          this.formData1.WeComContactsSendChance = 1
          this.formData1.WeComContactsConfig = ''
          this.formData1.WeComContactsQrCode = ''
        }

        if (wecomData.IsOpenAddWeComCrowd) {
          if (wecomData.WeComCrowdSendChance == '' || wecomData.WeComCrowdSendChance == 0) {
            this.$message.error('请配置机会加赠企微群赠送机会次数')
            return
          }
          if (wecomData.WeComCrowdConfig == '' || wecomData.WeComCrowdConfig == 0) {
            this.$message.error('请配置机会加赠的企微群')
            return
          }
          if (wecomData.WeComCrowdQrCode == '' || wecomData.WeComCrowdQrCode == 0) {
            this.$message.error('请配置机会加赠的企微群二维码')
            return
          }

          this.formData1.IsOpenAddWeComCrowd = wecomData.IsOpenAddWeComCrowd
          this.formData1.WeComCrowdSendChance = wecomData.WeComCrowdSendChance
          this.formData1.WeComCrowdConfig = wecomData.WeComCrowdConfig
          this.formData1.WeComCrowdQrCode = wecomData.WeComCrowdQrCode
        } else {
          this.formData1.IsOpenAddWeComCrowd = false
          this.formData1.WeComCrowdSendChance = 1
          this.formData1.WeComCrowdConfig = ''
          this.formData1.WeComCrowdQrCode = ''
        }
      }
      let res = await editRuleConfig(this.formData1)
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        if (!this.isEdit) {
          this.next()
        } else {
          this.$message.success('保存成功')
        }
      }
    },
    async modifyPrizeRotary () {
      let lotteryID = this.formData.ID
      let resExists = await existsShelfOnPrize({ LotteryID: lotteryID })
      if (resExists.m != 1) {
        this.$message.error(resExists.e)
        return
      }

      let res = await modifyPrizeRotary(this.formData)
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        if (!this.isEdit) {
          this.next()
        } else {
          this.$message.success('保存成功')
        }
        this.getUIConfig()
      }
    },
    async editUIConfig () {
      this.formData2.LotteryID = this.formData.ID
      this.formData2 = {
        ...this.formData2,
        ...this.interfaceObj,
      }
      let res = await editUIConfig(this.formData2)
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        this.$message.success('保存成功')
      }
    },

    async handleAvatarSuccess (obj) {
      try {
        let res = await uploadSuccess(obj, { ratioWidth: 5, ratioHeight: 4 })
        let prev = formatImgUrl(res.path, 200, 160)
        this.form.img = `${prev}`
        this.formData.WeixinRelay.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    async handleRemove () {
      this.form.img = ``
      this.formData.WeixinRelay.Photo = ``
      return false
    },
    async handleAvatarPrize (obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.formPrize.img = `${prev}`
        this.specialrow.Photo = `${res.path}`
        console.log(this.formPrize.img)
        console.log(this.specialrow.Photo)
        debugger
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    rowSelected (e) {
      debugger
      e.ShelfStatus = 1
      for (var i = 0; i < e.length; i++) {
        var tableItem = e[i]
        if (tableItem.PrizeType == 3) {
          // 若是券 判断是否存在 若存在则无须再次添加
          var isCanAdd = true
          for (var j = 0; j < this.specialTable.length; j++) {
            var specialItem = this.specialTable[j];
            if (specialItem.PrizeType == tableItem.PrizeType && specialItem.CVRID == tableItem.CVRID && specialItem.CVRNo == tableItem.CVRNo) {
              isCanAdd = false
            }
          }
          if (isCanAdd) {
            this.specialTable.push(tableItem)
            this.getPrizeTable()
          }
        } else {
          this.specialTable.push(tableItem)
          this.getPrizeTable()
        }
      }
    },
    selectPrize (e) {
      this.$refs.prizeRef.showDialog()
    },
    DayOfWeekHandle () { },
  },
}
</script>
<style lang="scss">
.height343style {
  width: 800px;
  height: 343px;
}

.form-selfitem {
  margin-bottom: 0px !important;
}

.self-cell {
  font-size: 12px;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}

.avatar {
  width: 178px;
  display: block;
}

.center input {
  text-align: center;
}

// 界面设置
.interface {
  display: flex;
  margin: 20px 40px;

  .name {
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    line-height: 18px;
    margin-bottom: 20px;
    font-weight: 600;
  }

  .interface-left {
    flex: 0 0 600px;
    padding-top: 20px;
    position: relative;

    .phone-mould {
      position: absolute;
      left: 432px;
      top: 95px;

      .phone-mould-li {
        padding-top: 20px;
      }
    }

    .phone {
      width: 417px;
      height: 959px;
      padding: 58px 20px;
      border: 1px solid #dcdfe6;
      border-radius: 50px;
      position: relative;
      overflow: auto;

      .phone-home {
        position: absolute;
        bottom: 15px;
        left: 50%;
        transform: translateX(-50%);
        width: 57px;
        height: 60px;
        border-radius: 50%;
        border: 1px solid #dcdfe6;
      }

      .phone-content {
        width: 375px;
        height: 812px;
        overflow: auto;
        position: relative;

        .prize {
          width: 24px;
          position: absolute;
          right: 0;
          top: 145px;

          img {
            width: 100%;
          }
        }

        .phone-main {
          min-height: 812px;
          width: 100%;
          background-repeat: no-repeat;
          background-size: 100% auto;
          overflow: hidden;
        }
      }
    }
  }

  .interface-right {
    flex: 1;
    background: #f3f3f3;
    border-radius: 4px;
    padding: 20px;
  }
}

//转盘样式
.wheel-main-content {
  margin: 0 auto;
  width: 321.5px;
  height: 321.5px;
  position: relative;
  margin-top: 200px;

  .lun-main {
    width: 100%;
    height: 100%;
    position: relative;

    .lun-bg {
      width: 100%;

      img {
        width: 100%;
      }
    }

    .lun-prize-list {
      width: 248.5px;
      height: 248.5px;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);

      .lun-ul {
        width: 100%;
        height: 100%;
        position: relative;

        .lun-li {
          display: flex;
          flex-direction: column;
          // justify-content: center;
          padding-top: 20px;
          align-items: center;
          width: 90px;
          position: absolute;
          // background: rgba($color: #000000, $alpha: .4);
          left: 50%;
          top: 0;
          height: 125px;
          transform-origin: 50% 100%;
          margin-left: -46px;

          .lun-title {
            font-family: PingFangSC-Regular;
            font-size: 10px;
            color: #000000;
            letter-spacing: 0;
            text-align: center;
          }

          .lun-li-line {
            display: block;
            content: '';
            width: 2px;
            height: 120px;
            position: absolute;
            left: 50%;
            bottom: 0;
            // transform: translateX(-50%) rotate(45deg);
            transform: rotate(30deg);
            transform-origin: bottom;
            background: #fffab8;
          }

          .lun-img {
            width: 50%;
            margin-top: 5px;

            img {
              width: 100%;
            }
          }
        }
      }
    }
  }

  .lun-jiantou {
    width: 70px;

    img {
      width: 100%;
    }

    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
  }
}

.wheel-tips {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-top: 15.5px;

  .tips-top {
    padding: 7px 10px;
    background: rgba($color: #000000, $alpha: 0.13);
    border-radius: 16px;
    font-family: PingFangSC-Semibold;
    font-size: 12px;
    color: #fff1e4;
    letter-spacing: 0;
    text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;
    margin-bottom: 6.5px;

    .doit {
      width: 4px;
      height: 4px;
      border-radius: 50%;
      background: #67c239;
      margin-right: 4px;
    }

    .text {
      color: #fff1e4;
    }
  }

  .tips-bottom {
    font-family: PingFangSC-Semibold;
    font-size: 10px;
    color: #fff1e4;
    letter-spacing: 0;
  }
}

.interface-item {
  display: flex;
  margin-bottom: 20px;
  align-items: center;

  .interface-bg-color {
    margin-left: 10px;
    display: flex;
    // flex-direction: column;
    align-items: center;

    .interface-winrecord-top {
      // margin-top: 20px;
      margin-left: 10px;
      display: flex;
      width: 200px;

      .interface-f1 {
        font-size: 14px;
        color: #606266;
        width: 100px;
        margin-left: 10px;
      }
    }
  }

  .interface-upload {
    // width: 100%;
    margin-left: 15px;
    display: flex;
    align-items: center;

    .avatar-uploader {
      width: 100px;
      height: 100px;

      .el-upload {
        width: 100%;
        height: 100%;

        .avatar {
          width: 100px;
          height: 100px;
        }

        .avatar-uploader-icon {
          width: 100px;
          height: 100px;
          line-height: 100px;
        }
      }
    }

    .interface-winrecord-top {
      margin-left: 10px;
      display: flex;
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      line-height: 14px;
      display: flex;
      align-items: center;
      width: 180px;

      .interface-f1 {
        width: 130px;
        margin-left: 6px;
      }
    }
  }

  .interface-title {
    display: flex;
    align-items: center;
    width: 130px;
    justify-content: flex-end;

    .title-icon {
      width: 14px;
      flex: 0 0 14px;
      height: 14px;
      background: #c0c4cc;
      text-align: center;
      line-height: 14px;
      color: #fff;
      border-radius: 50%;
      font-size: 10px;
    }

    .title-name {
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      text-align: right;
      line-height: 14px;
      margin-left: 4px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }
}

.interface-text {
  font-size: 12px;
  color: #a5a5a5;
  letter-spacing: 0.08px; line-height: 17px;
  margin-bottom: 20px;
}

.tips-top {
  position: relative;
}

.tips-bottom {
  position: relative;
}

.edit-tips-one {
  font-family: PingFangSC-Medium;
  font-size: 10px;
  color: #409eff;
  width: 38px;
  height: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
  border-radius: 8px;
  cursor: pointer;
  position: absolute;
  right: -50px;
  top: 50%;
  transform: translateY(-50%);
}

.edit-text-item {
  display: flex;
  font-size: 14px;
  color: #606266;
  letter-spacing: 0;
  line-height: 14px;
  align-items: center;
  // margin-top: 20px;
  margin-bottom: 10px;

  .edit-text-ipt {
    margin: 0 7px;
    width: 80px;
  }
}

.title-icon {
  width: 14px;
  height: 14px;
  flex: 0 0 14px;
  background: #c0c4cc;
  text-align: center;
  line-height: 14px;
  color: #fff;
  border-radius: 50%;
  font-size: 10px;
  margin-left: 10px;
}

.prize-List-main {
  max-height: 500px;
  overflow: auto;
}

.text1 {
  position: relative;
  padding-left: 20px;
  margin-bottom: 5px;
}

.doit {
  position: absolute;
  left: 10px;
  top: 50%;
  transform: translateY(-50%);
}

.tips_danger {
  color: red !important;
  margin-left: 10px;
}
</style>
