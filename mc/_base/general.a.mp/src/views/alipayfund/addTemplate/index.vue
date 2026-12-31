<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{titleObj[editorPermision] }}</div>
      <div class="mg-tabcon-box" style="padding-top: 10px">
        <el-form ref="ruleFormRef" :model="formData" :rules="rules" :disabled="isGroup || editorPermision === 'see'">
          <el-form-item label="服务模式：" label-width="220px" prop="serviceType">
            <el-radio-group v-model="formData.serviceType" :disabled="!!route.query.pt && editorPermision !== 'add'">
              <el-radio :value="1" >用户直充</el-radio>
              <el-radio :value="2" >商户代充</el-radio>
            </el-radio-group>
          </el-form-item>
          <template v-if="formData.serviceType === 1">
            <el-form-item label="选择专用金分类：" label-width="220px" prop="categoryId" v-if="formData.serviceType == 1">
              <el-select v-model="formData.categoryId" style="width: 320px" clearable placeholder="请选择专用金分类" >
                <el-option v-for="item in categoryList" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="专用金模板名称：" label-width="220px" prop="name">
              <el-input class="wd-320" v-model="formData.name" clearable  maxlength="10" placeholder="例如：璀璨卡,此名称会展示于用户专用金包中" />
            </el-form-item>
            <el-form-item label="专用金额度上限：" label-width="220px" prop="payMoneyCeil"> <el-input style="width: 200px" v-model="formData.payMoneyCeil" clearable  type="number" />元 </el-form-item>
            <el-form-item label="充值金额阶梯：" label-width="220px" prop="payLadder"  >
              <el-button @click="dialogShow = true" type="primary"  v-if="!(isGroup || editorPermision === 'see')"    link>配置阶梯额度</el-button>
              <el-form  v-if="isGroup && editorPermision !== 'see'">
                <el-button @click="dialogShow = true" type="primary"      link>配置阶梯额度</el-button>
              </el-form>
            </el-form-item>
            <el-form-item label="自定义充值金额：" label-width="220px" prop="customPayMoney">
              <div>
                <el-switch v-model="formData.customPayMoney" />
                <div class="mp-tips">开启后用户充值时支持手动输入充值金额</div>
              </div>
            </el-form-item>
            <el-form-item label="自定义充值金额范围：" label-width="370px" v-if="formData.customPayMoney" prop="customMinMoney">
              <el-input style="width: 150px" v-model="formData.customMinMoney" placeholder="请输入金额" type="number" clearable /> --
              <el-form-item prop="customMaxMoney">
                <el-input style="width: 150px" :max="formData.payMoneyCeil" v-model="formData.customMaxMoney" placeholder="请输入金额" type="number" clearable @input="handleInputMaxLimit($event, 'customMaxMoney')" />
              </el-form-item>
            </el-form-item>
            <el-form-item label="充值奖励："   label-width="220px" prop="payBonus">
              <el-switch  v-if="!(isGroup || editorPermision === 'see')"  v-model="formData.payBonus" />
              <el-form  v-if="isGroup" >
                <el-switch :disabled="editorPermision === 'see'"   v-model="formData.payBonus" />
              </el-form>
              <el-text>当前可按充值阶梯配置奖励</el-text>
            </el-form-item>
            <template v-if="formData.payBonus">
              <el-form v-if="isGroup && editorPermision !=='see'">
              <el-form-item label="活动有效期："  label-width="220px" prop="">
                <el-col>
                  <el-date-picker value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss" v-model="dateRange.activeTime" type="datetimerange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间" />
                </el-col>
                <el-col>
                  <el-text>仅限用户在有效期内参与活动发放奖励</el-text>
                </el-col>
              </el-form-item>
              <el-form-item label-width="220px" >
                <el-checkbox v-model="formData.onlyMaxBonus">仅发放满足最高条件的奖励（不勾选则支持叠加发放奖励）</el-checkbox>
              </el-form-item>
              <el-form-item label-width="220px" >
                <el-tabs v-model="formData.setpIndex"  type="card" class="demo-tabs1">
                  <template v-for="(items, index) in setpArray" :key="items.amount">
                    <el-tab-pane v-if="items.amount" :label="`${items.name}${items.amount || ''}`" :name="index">
                      <el-form-item>
                        充值金额满{{ items.amount }}元,可获得以下奖励，每位用户最多可获得<el-input-number style="width: 200px" :min="1" :precision="0" v-model="items.limitPerUser" controls-position="right"></el-input-number>次奖励
                      </el-form-item>
                      <el-form-item label="" prop="sendPoints">
                        <div>
                          <el-checkbox v-model="items.neeSendPoints">积分奖励</el-checkbox>
                          <div>积分： <el-input-number style="width: 200px" :min="0" :precision="0" v-model="items.sendPoints" placeholder="请输入大于0的整数" clearable controls-position="right" /></div>
                        </div>
                      </el-form-item>
                      <el-form-item label="" prop="needSendCoupon">
                        <div>
                          <el-checkbox v-model="items.needSendCoupon">券奖励</el-checkbox>
                          <div>
                            <el-button type="primary" @click="couponIframeRef.showData()">选择券</el-button>
                          </div>
                          <el-table :data="items.sendCoupons" style="width: 1000px; margin-top: 20px">
                            <el-table-column label="券编号" prop="ruleNo" width="120"></el-table-column>
                            <el-table-column label="券名称" prop="name" width="100"></el-table-column>
                            <el-table-column label="库存" prop="storeCount" width="100"></el-table-column>
                            <el-table-column label="可用" prop="storeOverCount" width="100"></el-table-column>
                            <el-table-column label="投放数" width="100" prop="pimCount">
                              <template v-slot="scope">
                                <span>{{ scope.row.pimCount }}</span>
                                <el-popover placement="bottom" width="200" trigger="hover">
                                  <el-input-number type="number" :min="1" v-model="scope.row.pimCountFix" clearable style="width: 150px" controls-position="right" placeholder="请输入投放数" />
                                  <!-- <el-input v-model="scope.row.stockCountFix" size="small" placeholder="请输入"></el-input> -->
                                  <div style="text-align: center; margin-top: 10px">
                                    <el-radio-group v-model="scope.row.changeUnit">
                                      <el-radio :value="1">增加</el-radio>
                                      <el-radio :value="2">减少</el-radio>
                                    </el-radio-group>
                                    <el-button type="primary" size="small" @click="updatecouponItemProps(scope.row, items)">保存</el-button>
                                  </div>
                                  <template #reference>
                                    <el-icon style="margin-left: 6px">
                                      <EditPen />
                                    </el-icon>
                                  </template>
                                </el-popover>
                              </template>
                            </el-table-column>
                            <el-table-column label="剩余量" prop="putStoreOverCount" width="80"></el-table-column>
                            <el-table-column label="发放方" prop="verificationDesc" width="120"></el-table-column>
                            <el-table-column label="单次发放数量" min-width="100" prop="sendCount">
                              <template v-slot="scope">
                                <el-input-number :min="0" v-model="scope.row.sendCount" :max="scope.row.pimCount" clearable style="width: 100px" controls-position="right" placeholder="请输入单次发放数" />
                              </template>
                            </el-table-column>
                            <el-table-column label="操作" fixed="right" width="100">
                              <template v-slot="scope">
                                <el-button link type="primary" @click="items.sendCoupons.splice(scope.$index, 1)">删除</el-button>
                              </template>
                            </el-table-column>
                          </el-table>
                        </div>
                      </el-form-item>
                      <el-form-item label="" prop="customPayMoney">
                        <div>
                          <el-checkbox v-model="items.needSendLottery">抽奖机会</el-checkbox>
                          <div><el-button type="primary" @click="gameIframeRef.showData()">选择抽奖</el-button></div>
                          <el-table :data="items.sendLottery" style="width: 1000px; margin-top: 20px">
                            <el-table-column label="抽奖类型" prop="lotteryTypeName" width="100"></el-table-column>
                            <el-table-column label="抽奖ID" prop="lotteryId" width="80"></el-table-column>
                            <el-table-column label="抽奖名称" prop="name" width="150"></el-table-column>
                            <el-table-column label="有效期" prop="lotteryStartTime" width="300">
                              <template v-slot="scope">
                                <span>{{ scope.row.eStartTime }}-{{ scope.row.eEndTime }}</span>
                              </template>
                            </el-table-column>
                            <el-table-column label="抽奖机会" min-width="100">
                              <template v-slot="scope">
                                <el-input-number :min="1" v-model.trim="scope.row.sendCount" clearable style="width: 100px" controls-position="right" placeholder="请输入投放数" />
                              </template>
                            </el-table-column>
                            <el-table-column label="操作" fixed="right" width="150">
                              <template v-slot="scope">
                                <el-button link type="primary" @click="items.sendLottery.splice(scope.$index, 1)">删除</el-button>
                              </template>
                            </el-table-column>
                          </el-table>
                        </div>
                      </el-form-item>
                    </el-tab-pane>
                  </template>
                </el-tabs>
              </el-form-item>
            </el-form>
            <template v-if="!(isGroup && editorPermision !== 'see')">
              <el-form-item label="活动有效期：" :disabled="isGroup || editorPermision =='see'" label-width="220px" prop="">
                <el-col>
                  <el-date-picker value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss" v-model="dateRange.activeTime" type="datetimerange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间" />
                </el-col>
                <el-col>
                  <el-text>仅限用户在有效期内参与活动发放奖励</el-text>
                </el-col>
              </el-form-item>
              <el-form-item label-width="220px" :disabled="isGroup || editorPermision =='see'">
                <el-checkbox v-model="formData.onlyMaxBonus">仅发放满足最高条件的奖励（不勾选则支持叠加发放奖励）</el-checkbox>
              </el-form-item>
              <el-form-item label-width="220px" :disabled="isGroup || editorPermision =='see'">
                <el-tabs v-model="formData.setpIndex"  type="card" class="demo-tabs1">
                  <template v-for="(items, index) in setpArray" :key="items.amount">
                    <el-tab-pane v-if="items.amount" :label="`${items.name}${items.amount || ''}`" :name="index">
                      <el-form-item>
                        充值金额满{{ items.amount }}元,可获得以下奖励，每位用户最多可获得<el-input-number style="width: 200px" :min="1" v-model="items.limitPerUser" controls-position="right"></el-input-number>次奖励
                      </el-form-item>
                      <el-form-item label="" prop="sendPoints">
                        <div>
                          <el-checkbox v-model="items.neeSendPoints">积分奖励</el-checkbox>
                          <div>积分： <el-input-number style="width: 200px" v-model="items.sendPoints" placeholder="请输入大于0的整数" clearable controls-position="right" /></div>
                        </div>
                      </el-form-item>
                      <el-form-item label="" prop="needSendCoupon">
                        <div>
                          <el-checkbox v-model="items.needSendCoupon">券奖励</el-checkbox>
                          <div>
                            <el-button type="primary" @click="couponIframeRef.showData()">选择券</el-button>
                          </div>
                          <el-table :data="items.sendCoupons" style="width: 1000px; margin-top: 20px">
                            <el-table-column label="券编号" prop="ruleNo" width="120"></el-table-column>
                            <el-table-column label="券名称" prop="name" width="100"></el-table-column>
                            <el-table-column label="库存" prop="storeCount" width="100"></el-table-column>
                            <el-table-column label="可用" prop="storeOverCount" width="100"></el-table-column>
                            <el-table-column label="投放数" width="100" prop="pimCount">
                              <template v-slot="scope">
                                <span>{{ scope.row.pimCount }}</span>
                                <el-popover placement="bottom" width="200" trigger="hover">
                                  <el-input-number type="number" :min="1" v-model="scope.row.pimCountFix" clearable style="width: 150px" controls-position="right" placeholder="请输入投放数" />
                                  <!-- <el-input v-model="scope.row.stockCountFix" size="small" placeholder="请输入"></el-input> -->
                                  <div style="text-align: center; margin-top: 10px">
                                    <el-radio-group v-model="scope.row.changeUnit">
                                      <el-radio :value="1">增加</el-radio>
                                      <el-radio :value="2">减少</el-radio>
                                    </el-radio-group>
                                    <el-button type="primary" size="small" @click="updatecouponItemProps(scope.row, items)">保存</el-button>
                                  </div>
                                  <template #reference>
                                    <el-icon style="margin-left: 6px">
                                      <EditPen />
                                    </el-icon>
                                  </template>
                                </el-popover>
                              </template>
                            </el-table-column>
                            <el-table-column label="剩余量" prop="putStoreOverCount" width="80"></el-table-column>
                            <el-table-column label="发放方" prop="verificationDesc" width="120"></el-table-column>
                            <el-table-column label="单次发放数量" min-width="100" prop="sendCount">
                              <template v-slot="scope">
                                <el-input-number :min="0" v-model="scope.row.sendCount" :max="scope.row.pimCount" clearable style="width: 100px" controls-position="right" placeholder="请输入单次发放数" />
                              </template>
                            </el-table-column>
                            <el-table-column label="操作" fixed="right" width="100">
                              <template v-slot="scope">
                                <el-button link type="primary" @click="items.sendCoupons.splice(scope.$index, 1)">删除</el-button>
                              </template>
                            </el-table-column>
                          </el-table>
                        </div>
                      </el-form-item>
                      <el-form-item label="" prop="customPayMoney">
                        <div>
                          <el-checkbox v-model="items.needSendLottery">抽奖机会</el-checkbox>
                          <div><el-button type="primary" @click="gameIframeRef.showData()">选择抽奖</el-button></div>
                          <el-table :data="items.sendLottery" style="width: 1000px; margin-top: 20px">
                            <el-table-column label="抽奖类型" prop="lotteryTypeName" width="100"></el-table-column>
                            <el-table-column label="抽奖ID" prop="lotteryId" width="80"></el-table-column>
                            <el-table-column label="抽奖名称" prop="name" width="150"></el-table-column>
                            <el-table-column label="有效期" prop="lotteryStartTime" width="300">
                              <template v-slot="scope">
                                <span>{{ scope.row.eStartTime }}-{{ scope.row.eEndTime }}</span>
                              </template>
                            </el-table-column>
                            <el-table-column label="抽奖机会" min-width="100">
                              <template v-slot="scope">
                                <el-input-number :min="1" v-model.trim="scope.row.sendCount" clearable style="width: 100px" controls-position="right" placeholder="请输入投放数" />
                              </template>
                            </el-table-column>
                            <el-table-column label="操作" fixed="right" width="150">
                              <template v-slot="scope">
                                <el-button link type="primary" @click="items.sendLottery.splice(scope.$index, 1)">删除</el-button>
                              </template>
                            </el-table-column>
                          </el-table>
                        </div>
                      </el-form-item>
                    </el-tab-pane>
                  </template>
                </el-tabs>
              </el-form-item>
            </template>
            </template>
            
          </template>
          <template v-else>
            <el-form-item label="专用金模板名称：" label-width="220px" prop="name">
              <el-input class="wd-320" v-model="formData.name" clearable maxlength="10" placeholder="例如：璀璨卡,此名称会展示于用户专用金包中" />
            </el-form-item>
            <el-form-item v-if="isGroup" label="资金池账户选择：" label-width="220px" prop="rechargeAccountNo">
              <el-select :disabled="formData.hasSubmitCardGenerate" v-model="formData.rechargeAccountNo" style="width: 220px" clearable placeholder="请选择资金池账户">
                <el-option v-for="item in rechargeAccountList" :key="item.accountNo" :value="item.accountNo" :label="item.accountName"></el-option>
              </el-select>
              &ensp;&ensp;&ensp; 账户ID：{{ formData.rechargeAccountNo }}&ensp;&ensp;&ensp;
              <div v-if="editorPermision !== 'see'">本模版剩余可投放总额:{{ formData.moneyOverPool }}元</div>
              &ensp;&ensp;&ensp; &ensp;&ensp;&ensp; 资金账户余额：{{ formData.accountCurrentBalance }}元&ensp;&ensp;&ensp;<el-button
                :disabled="editorPermision === 'see'"
                type="primary"
                v-if="formData.rechargeAccountNo !== ''"
                link
                primary
                @click="checkAccountBalance"
                >查询</el-button
              >
            </el-form-item>
            <template v-if="formData.rechargeAccountNo != ''">
              <el-form-item :label="`专用金面值${index + 1}：`" porp="" label-width="220px" v-for="(item, index) in formData.moneyFaceValues" :key="index" required>
                <el-input-number :disabled="item.generateCount > 0" style="width: 150px" controls-position="right" :precision="0" :min="1" v-model="item.faceValue" clearable @change="inputFacevalueHandler" />&ensp;元
                &ensp;&ensp;&ensp;投放库存&ensp;&ensp; <el-input-number :disabled="item.generateCount > 0" style="width: 150px" controls-position="right" :precision="0" :min="0" v-model="item.count" clearable />&ensp;件 &ensp;&ensp;&ensp;
                投放总额{{ item.faceValue * item.count }}元 &ensp;&ensp;&ensp;
                <el-button v-if="index != 0" type="primary" link :disabled="item.generateCount > 0" @click="formData.moneyFaceValues.splice(index, 1)">删除</el-button>
              </el-form-item>
              <el-form-item label="" label-width="220px"> <el-button type="primary" link primary @click="handleAddMianzhi">继续添加</el-button><el-button style="font-size: 12px" type="danger" link>(面值不可相同)</el-button> </el-form-item>
              <template v-if="editorPermision !== 'see'">
                <el-form-item label="本次投放总额：" label-width="220px" prop="moneyPool"> {{ formData.moneyPool }}元 </el-form-item>
                <el-form-item label="本次剩余可投放余额：" label-width="220px" prop="remainedAllocation"> {{ formData.remainedAllocation }}元 </el-form-item>
                <el-form-item label="本模板累计已投放总额：" label-width="220px" prop="moneyOverPool"> {{ formData.allPutinMoney }}元 </el-form-item>
              </template>
              <template v-else>
                <el-form-item label="本模板累计投放总额：" label-width="220px" prop="moneyPool"> {{ formData.moneyPool }}元 </el-form-item>
                <!-- <el-form-item label="本模板剩余可投放总额：" label-width="220px" prop="moneyOverPool"> {{ formData.moneyOverPool }}元 </el-form-item> -->
              </template>
            </template>
            <!-- <el-form-item label="专用金激活截止时间：" label-width="220px">
              <el-row>
                <el-col>
                  <el-date-picker
                    :disabled="formData.hasSubmitCardGenerate"
                    v-model="formData.moneyActivateEndTime"
                    type="datetime"
                    placeholder="请选择"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                  />&ensp;&ensp;前激活有效
                </el-col>
                <el-col>
                  <el-button style="font-size: 12px" link type="danger">友情提示：仅支持未提交制卡的专用金编辑操作。</el-button>
                </el-col>
              </el-row>
            </el-form-item> -->
            <el-form-item label="单人领取上限：" label-width="220px">
              <el-input-number style="width: 150px" controls-position="right" :precision="0" v-model="formData.perUserTotalLimit" clearable :min="1" />&ensp;份 &ensp;&ensp;&ensp;&ensp;
              <el-checkbox v-model="formData.limitByFaceValue">按面值</el-checkbox>
            </el-form-item>
            <template v-if="formData.limitByFaceValue">
              <el-form-item label="" label-width="220px" v-for="(items, indexs) in formData.moneyFaceValues" :key="indexs">
                面值{{ indexs + 1 }}:&ensp;&ensp; {{ items.faceValue }}&ensp;元，每人最多领取 &ensp;&ensp;
                <el-input-number :max="items.count" style="width: 100px" v-model="items.perUserLimit" clearable :min="1" controls-position="right" />&ensp;&ensp;份
              </el-form-item>
            </template>
          </template>
          <el-form-item label="详情说明：" label-width="220px" prop="detailDesc">

            <WangEditor :readOnly="isGroup || editorPermision ==='see'" class="wd-800" v-model="formData.detailDesc" />
          </el-form-item>
          <el-form-item label="专用金背景图：" label-width="220px" prop="bgImgUrl">
            <div>
              <mc-Upload :setting="{ fileList: fileList, width: 319, height: 84, size: 2, limit: 1,disabled:isGroup }" @change="handleImage($event, 'fileList')"></mc-Upload>
              <p class="mp-tips">建议尺寸：319*84px ，2M以内，jpg/png/jpep格式</p>
            </div>
          </el-form-item>
          <el-form-item label="定向人群投放：" label-width="220px" prop="putinForTarget" v-if="formData.serviceType === 2">
            <el-switch v-model="formData.putinForTarget" />
            &ensp;&ensp;
            <div class="mp-tips">开启后仅限后台上传的投放名单中用户可领取专用金</div>
          </el-form-item>
          <el-form-item label="专用金适用范围：" label-width="220px" prop="verifiType">
            <el-radio-group v-if="!isGroup" v-model="formData.verifiType">
              <template v-if="isGroupFund">
                <el-radio :value="3" >全场通用（集团）</el-radio>
                <el-radio :value="4" >按商户（集团）</el-radio>
              </template>
              <template v-else>
                <el-radio :value="1" >全场通用（单项目）</el-radio>
                <el-radio :value="2" >按商户（单项目）</el-radio>
              </template>
              <div style="display: flex; align-items: center" v-if="advanceConfig?.hasNFC && (formData.verifiType == 2 || formData.verifiType == 4)">
                <el-text type="danger">当前专用金支持NFC设备核销，请确保商户已与支付宝N设备门店完成绑定</el-text>
                <el-button v-if="checkPermission('NFCShop')" @click="handlerBindbtn" style="margin-left: 10px" type="primary" size="small">去绑定</el-button>
              </div>
            </el-radio-group>
            <el-radio-group v-if="isGroup" v-model="formData.verifiType">
              <el-radio :value="3" >全场通用（集团）</el-radio>
              </el-radio-group>
          </el-form-item>
          <el-form-item label-width="220px" v-if="formData.verifiType == 2 || formData.verifiType == 4">
            <div>
              <el-button type="primary" key="primary" text @click="handleSelectShop">
                请选择适用商户<el-icon>
                  <ArrowRight />
                </el-icon>
              </el-button>
              <div class="mp-tips">{{ formData.joinShops?.map((items: any) => items.name).join(';') }}</div>
            </div>
          </el-form-item>
          <el-form-item label-width="220px" v-if="editorPermision !== 'see'">
            <el-button v-if="!(isGroup || editorPermision === 'see')"  size="default" type="primary" @click="handleSubmit(ruleFormRef, 'submit')">提交</el-button>
            <el-form  v-if="isGroup && editorPermision !== 'see'">
              <el-button size="default" type="primary" @click="handleSubmit(ruleFormRef, 'submit')">提交</el-button>
            </el-form>
            <template v-if="editorPermision == 'add'">
              <el-button size="default" type="default" @click="handleSubmit(ruleFormRef, 'save')">暂存</el-button>
              <el-button size="default" type="default" @click="handleSubmit(ruleFormRef, 'cancel')">取消</el-button>
            </template>
          </el-form-item>
        </el-form>
        <!-- 梯度弹框 -->
        <el-dialog align-center title="自定义用户快捷充值额度阶梯（最多支持5个阶梯）" v-model="dialogShow" width="40%">
          <div class="mg-tabcon-box">
            <el-form label-width="100px">
              <el-form-item
                :label="item.name"
                v-for="(item, indexlader) in setpArray"
                :key="item.name"
                :prop="item.amount"
                :rules="{
                  trigger: 'blur',
                  validator: validate.validateLader(indexlader),
                }"
              >
                <el-input-number style="width: 300px" :min="0" :max="formData.payMoneyCeil" step-strictly v-model="item.amount" :step="1" placeholder="请输入金额" controls-position="right" />
              </el-form-item>
            </el-form>
          </div>
          <template #footer>
            <div class="dialog-footer">
              <el-button @click="dialogShow = false">取消</el-button>
              <el-button type="primary" @click="handleStepSave">保 存</el-button>
            </div>
          </template>
        </el-dialog>
      </div>
    </div>
  </div>
  <game-iframe ref="gameIframeRef" @confirm="handleSelectGame"></game-iframe>
  <coupon-iframe ref="couponIframeRef" @confirm="handleSelectCoupon"></coupon-iframe>
  <shop-iframe ref="shopIframeRef" @confirm="handleSelectShop"></shop-iframe>
  <!-- 选择商户组件 -->
  <SelectShop ref="selectShopRef" :disabled="false" @selectShop="selectShopCallback" />
</template>
<script lang="ts" setup>
import { ArrowRight } from '@element-plus/icons-vue'
import WangEditor from '@/components/WangEditor/index.vue'
import { ElMessage } from 'element-plus'
import GameIframe from '@/components/GameIframe/index.vue'
import CouponIframe from '@/components/CouponIframe/index.vue'
import SelectShop from '@/components/ShopSelect/index.vue'
const gameIframeRef = ref<InstanceType<typeof GameIframe> | null>(null)
const couponIframeRef = ref<InstanceType<typeof GameIframe> | null>(null)
const selectShopRef = ref<InstanceType<typeof SelectShop> | null>(null)
import store from '@/store'
import checkPermission from '@/utils/permission'
let fileList = ref<UploadUserFile[]>([{ url: 'https://i1-crm.joycity.mobi//mc/8718845b-ca85-4d20-9c37-a1d224072632_800x1_3_0_0.png', name: '' }])
let fileList2 = ref<UploadUserFile[]>([])
const dialogShow = ref(false)
const loadingObj = ref<any>(null)
const advanceConfig = ref<any>({})
const route = useRoute()
const use_Router = useRouter()
const projectId = ref(route.query.mallID || 0)
const tpid = ref(route.query.id || 0)
const ruleFormRef = ref<FormInstance>()
const rechargeAccountList = ref<any>()
const moneyFaceValuesMax = ref(20)
const isGroup = ref(route.query.isGroup==='true')//是否是集团版本的，集团版本的编辑仅仅支持充值奖励和充值阶梯开
// const tabIndex = ref(0)
const editorPermision = ref(route.query.pgtype || '') //add,editor,see
const titleObj = ref<any>({
  see: '查看专用金',
  add: '新增专用金',
  editor: '编辑专用金',
})
onMounted(async () => {
  await getCategoryList()
  await getBasicData()
})
//获取分类列表
const categoryList = ref<any>([])
const setpArray = ref<any>([
  {
    name: '阶梯一:',
    amount: '',
    isOk: true,
    limitPerUser: '',
    neeSendPoints: false,
    sendPoints: '',
    needSendCoupon: '',
    sendCoupons: [],
    needSendLottery: false,
    sendLottery: [],
  },
  {
    name: '阶梯二:',
    amount: '',
    isOk: true,
    limitPerUser: '',
    neeSendPoints: false,
    sendPoints: '',
    needSendCoupon: '',
    sendCoupons: [],
    needSendLottery: false,
    sendLottery: [],
  },
  {
    name: '阶梯三:',
    amount: '',
    isOk: true,
    limitPerUser: '',
    neeSendPoints: false,
    sendPoints: '',
    needSendCoupon: '',
    sendCoupons: [],
    needSendLottery: false,
    sendLottery: [],
  },
  {
    name: '阶梯四:',
    amount: '',
    isOk: true,
    limitPerUser: '',
    neeSendPoints: false,
    sendPoints: '',
    needSendCoupon: '',
    sendCoupons: [],
    needSendLottery: false,
    sendLottery: [],
  },
  {
    name: '阶梯五:',
    amount: '',
    isOk: true,
    limitPerUser: '',
    neeSendPoints: false,
    sendPoints: '',
    needSendCoupon: '',
    sendCoupons: [],
    needSendLottery: false,
    sendLottery: [],
  },
])
const formData = ref<any>({
  id: 0,
  serviceType: Number(route.query.pt) || 1, //1 用户直充，2.商户代充
  verifiType: isGroup?3:'',
  categoryId: '',
  name: '',
  payMoneyCeil: '20000',
  payLadder: [],
  customMinMoney: 50,
  customMaxMoney: '20000',
  payBonus: false,
  neeSendPoints: false,
  sendPoints: '',
  needSendCoupon: '',
  sendCoupons: [],
  needSendLottery: false,
  sendLottery: [],
  payBonusMinMoney: '',
  detailDesc: '',
  bgImgUrl: 'https://i1-crm.joycity.mobi//mc/8718845b-ca85-4d20-9c37-a1d224072632_800x1_3_0_0.png',
  customPayMoney: true,
  joinShops: [],
  joinMalls: [],
  mallId: projectId.value,
  rechargeAccountNo: '',
  accountCurrentBalance: '',
  moneyOverPool: 0,
  moneyFaceValues: [],
  remainedAllocation: '',
  perUserTotalLimit: 1,
  limitByFaceValue: '',
  onlyMaxBonus: true,
  setpIndex: 0,
  putinForTarget: false,
  moneyPool: '',
  allPutinMoney: '', //累计投放总额
  startTime: '', //活动有效期开始时间
  endTime: '', //活动有效期截止时间
})
const dateRange = ref<any>({ activeTime: [] })
watch(dateRange.value, (newValue) => {
  if (newValue.activeTime?.length) {
    formData.value.startTime = newValue.activeTime[0]
    formData.value.endTime = newValue.activeTime[1]
  } else {
    formData.value.startTime = ''
    formData.value.endTime = ''
  }
})
watch(
  () => formData.value.payMoneyCeil,
  (newValue, oldValue) => {
    if (!isNullOrEmpty(formData.value.customMaxMoney) && formData.value.customMaxMoney > newValue) {
      formData.value.customMaxMoney = newValue
    }
  }
)
watch(
  () => formData.value.rechargeAccountNo,
  (newValue) => {
    if (isNullOrEmpty(newValue)) return
    const seleObj = rechargeAccountList.value.find((item: any) => item.accountNo === newValue)
    // formData.value.moneyOverPool = seleObj?.currentBalance || 0
    formData.value.rechargeAccountId = seleObj.id || ''
    formData.value.moneyFaceValues = formData.value.moneyFaceValues || [{ faceValue: 0, count: 1, generateCount: 0 }]
    getAccountCurrentBalance()
  }
)
watch(
  () => formData.value.serviceType,
  () => {
    getData()
  }
)
//分类列表
const categoryHeaders = ref<any>({
  bizStatus: 0,
  mallId: projectId.value,
  pageIndex: 1,
  pageSize: 1000,
})
function handleInputMaxLimit(value: any, type: string) {
  if (value) {
    value = value.replace(/[^\d]/g, '')
  }
  value = Number(value)
  if (value <= 0) {
    value = ''
  }
  if (value > formData.value.payMoneyCeil) {
    formData.value[type] = formData.value.payMoneyCeil
  }
}
const isGroupFund = ref(false)
async function getData() {
  const res: any = await getTemplateAPI({ mallId: projectId.value, id: tpid.value })
  if (res?.bizCode === 1 && res?.data) {
    fileList.value = res.data?.bgImgUrl
      ? [
          {
            url: res.data.bgImgUrl?.indexOf(config.picdomain) > -1 ? res.data.bgImgUrl : formatImgUrl(res.data.bgImgUrl, '319', '84', 1, 90, '_raw'),
            name: '',
          },
        ]
      : []
    // 处理梯度
    res.data?.payLadder?.forEach((item: any, index: number) => {
      item.name = setpArray.value[index].name
      item.sendCoupons?.forEach((items: any) => {
        items.pimCountFix = 1 // items.pimCount
        items.changeUnit = 1
      })
      setpArray.value[index] = item
    })
    // setpArray.value = res.data.payLadder
    res.data.setpIndex = 0
    res.data.sendCoupons = isNullOrEmpty(res.data.sendCoupons) ? [] : res.data.sendCoupons
    res.data.sendLottery = isNullOrEmpty(res.data.sendLottery) ? [] : res.data.sendLottery
    res.data.tempStatus = res.data.tempStatus == 1 ? 3 : res.data.tempStatus
    dateRange.value.activeTime = [res.data.startTime, res.data.endTime]
    res.data.categoryId = categoryList.value.find((item: any) => item.id === res.data.categoryId) ? res.data.categoryId : ''
    formData.value = { ...res.data, rechargeAccountNo: '',mallId:projectId.value }
    setJoinMalls()
    if (formData.value.serviceType === 2) {
      getConfigRechargeAccountList()
    }
  } else {
    if (formData.value.serviceType === 2) {
      getConfigRechargeAccountList()
    }
  }
}
async function getBasicData() {
  //获取高级配置
  const resAdvance: any = await getAdvanceConfigAPI({ mallId: projectId.value })
  if (resAdvance?.bizCode == 1) {
    advanceConfig.value = resAdvance.data
  }
  const res: any = await getBasicConfigAPI({ mallId: projectId.value })
  if (res?.bizCode === 1 && res?.data) {
    isGroupFund.value = res.data.groupFund
    if (['editor', 'see'].includes(editorPermision.value as string) && !!tpid.value) {
      getData()
    } else {
      setJoinMalls()
      if (formData.value.serviceType === 2) {
        getConfigRechargeAccountList()
      }
    }
  } else {
  }
}
function setJoinMalls() {
  if (isGroupFund.value) {
    //如果是集团项目要获取集团项目列表
    getMallList()
  } else {
    formData.value.joinMalls = [{ id: store.getters.mallInfo.id, name: store.getters.mallInfo.name }]
  }
}
async function getMallList() {
  const res: any = await getMallListByGroupId({ groupIdList: [store.getters.mallInfo.groupId] })
  if (res.bizCode === 1 && res?.data?.data) {
    formData.value.joinMalls = res.data?.data?.map((item: any) => {
      return { id: item.id, name: item.name }
    })
  }
}
async function getCategoryList() {
  const res: any = await getCategorysAPI(categoryHeaders.value)
  if (res?.bizCode === 1) {
    categoryList.value = res.data
  }
}
const validate = {
  //正整数
  validateIntNumber: (rule: any, value: string, callback: any) => {
    const reg = /^[0-9]*$/g
    if (isNullOrEmpty(value)) {
      callback(new Error('输入金额不能为空'))
    } else if (Number(value) === 0) {
      callback(new Error('输入金额必须大于0'))
    } else if (!reg.test(value)) {
      callback(new Error('输⼊金额格式错误'))
    } else if (Number(value) > 100000) {
      callback(new Error('输入金额不能大于100000'))
    } else {
      callback()
    }
  },
  validateInt: (rule: any, value: string, callback: any) => {
    const reg = /^[0-9]*$/g
    if (!isNullOrEmpty(value) && !reg.test(value)) {
      callback(new Error('请输入正整数'))
    } else {
      switch (rule.field) {
        case 'customMaxMoney':
          if (formData.value.customPayMoney) {
            if (isNullOrEmpty(value) || Number(value) < 1) {
              callback(new Error('请输入自定义上限'))
              return
            }
            if (!isNullOrEmpty(formData.value.customMinMoney) && Number(value) < Number(formData.value.customMinMoney)) {
              callback(new Error('自定义上限需大于下限'))
              return
            }
          }
          callback()
          break
        case 'customMinMoney':
          if (formData.value.customPayMoney) {
            if (isNullOrEmpty(value) || Number(value) < 1) {
              callback(new Error('请输入自定义下限'))
            }
            if (!isNullOrEmpty(formData.value.customMaxMoney) && Number(value) > Number(formData.value.customMaxMoney)) {
              callback(new Error('自定义下限需小于上限'))
            }
          }
          callback()
          break
        default:
          callback()
          break
      }
    }
  },
  validateLader: (index: number) => (rule: { field: string }, value: any, callback: any) => {
    const reg = /^[0-9]*$/g
    if (!isNullOrEmpty(rule.field) && !reg.test(rule.field)) {
      setpArray.value[index].isOk = false
      callback(new Error('请输入正整数'))
    } else if (Number(rule.field) > formData.value.payMoneyCeil) {
      setpArray.value[index].isOk = false
      callback(new Error('输入金额不能大于额度上限'))
    } else {
      setpArray.value[index].isOk = true
      callback()
    }
  },
  valiedLadder: (rule: { field: string }, value: any, callback: any) => {
    if (!isNullOrEmpty(value) && value?.length < 1) {
      callback(new Error('请配置充值阶梯'))
    } else {
      callback()
    }
  },
}

const rules = reactive<FormRules>({
  // categoryId: [{ required: formData.value.serviceType === 1, trigger: 'change', message: '请选择专用金分类' }],
  name: [{ required: true, trigger: 'blur', message: '请输入模板名称' }],
  payMoneyCeil: [
    { required: formData.value.serviceType === 1, trigger: 'blur', message: '请输入充值金额度' },
    { trigger: 'blur', validator: validate.validateIntNumber },
  ],
  sendPoints: [
    { required: false, trigger: 'blur', message: '请输入积分' },
    { trigger: 'blur', validator: validate.validateInt },
  ],
  customMinMoney: [
    { required: false, trigger: 'blur', message: '请输入' },
    { trigger: 'blur', validator: validate.validateInt },
  ],
  customMaxMoney: [
    { required: false, trigger: 'blur', message: '请输入' },
    { trigger: 'blur', validator: validate.validateInt },
  ],
  payBonusMinMoney: [
    { required: false, trigger: 'blur', message: '请输入' },
    { trigger: 'blur', validator: validate.validateInt },
  ],
  detailDesc: [{ required: true, trigger: 'change', message: '请填写详情说明' }],
  verifiType: [{ required: true, trigger: 'change', message: '请选择适用范围' }],
  payLadder: [
    { required: formData.value.serviceType === 1, trigger: 'change', message: '请选配置充值阶梯' },
    // { trigger: 'change', validator: validate.valiedLadder },
  ],
  // moneyOverPool: [
  //   { required: formData.value.serviceType ===2, trigger: 'blur', message: '请输入' },
  //   { trigger: 'blur', validator: validate.validateInt },
  // ],
  rechargeAccountNo: [{ required: formData.value.serviceType === 2, trigger: 'change', message: '请选择资金池账户' }],
})
function handleImage(e: any, type: string) {
  if (type === 'fileList') {
    fileList.value = e
    formData.value.bgImgUrl = e[0].filePath
  } else {
    fileList2.value = e
  }
}
const handleSubmit = async (formEl: FormInstance | undefined, type: string) => {
  loadingObj.value = ElLoading.service({
    lock: true,
    text: 'Loading',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  if (type === 'cancel') {
    loadingObj.value?.close()
    use_Router.push({
      name: `alipayfund-tempList`,
      query: {
        mallID: projectId.value,
      },
    })
  } else {
    if (formData.value.serviceType === 1) {
      formData.value.payLadder = setpArray.value.filter((item: any) => {
        return !isNullOrEmpty(item.amount) && +item.amount > 0
      })
      if (formData.value.payLadder?.length < 1) {
        loadingObj.value?.close()
        ElMessage.error('请配置充值梯度')
      }
    } else {
      const indexs = formData.value.moneyFaceValues.findIndex((item: any) => item.count < 1 || item.faceValue < 0)
      if (indexs > -1) {
        loadingObj.value?.close()
        ElMessage.error(`面值${indexs + 1}配置错误，请重新配置`)
        return
      }
      if (moneyfacerepetHandler()) {
        loadingObj.value?.close()
        return
      }
    }
    if (!formEl) {
      loadingObj.value?.close()
      return
    }
    await formEl.validate((valid: any, fields: any) => {
      if (valid) {
        submitData(type === 'submit' ? (isNullOrEmpty(formData.value.tempStatus) ? 3 : formData.value.tempStatus) : 1)
      } else {
        loadingObj.value?.close()
        ElMessage.error('输入字段有误，请修改后重新提交')
      }
    })
  }
}

async function submitData(type: number) {
  formData.value.tempStatus = type
  if (formData.value.serviceType === 1) {
    //奖品判断
    if (checkHasReward()) {
      loadingObj.value?.close()
      return
    }
    if (Number(formData.value.payLadder[formData.value.payLadder.length - 1]) > formData.value.payMoneyCeil) {
      loadingObj.value?.close()
      ElMessage.error('充值梯度最大不能大于额度上限')
      return
    }
  }

  if ((formData.value.verifiType == 2 || formData.value.verifiType == 4) && formData.value.joinShops?.length < 1) {
    loadingObj.value?.close()
    ElMessage.error('请选择适用商户')
    return
  }
  if ((formData.value.verifiType == 1 || formData.value.verifiType == 3) && formData.value.joinMalls?.length < 1) {
    loadingObj.value?.close()
    ElMessage.error('请选择适用项目')
    return
  }
  if (formData.value.serviceType === 2) {
    formData.value.rechargeAccountId = rechargeAccountList.value.find((item: any) => item.accountNo === formData.value.rechargeAccountNo)?.id
  }
  const res: any = await saveTemplateAPI(formData.value)
  if (res?.bizCode === 1) {
    ElMessage.success('提交成功')
    use_Router.go(-1)
  }
  loadingObj.value?.close()
}
//判断抽奖机会
function checkHasReward() {
  let rewardCount = 0
  for (let i = 0; i < setpArray.value.length; i++) {
    const items = setpArray.value[i]
    const amount = items.amount
    if (items.neeSendPoints && amount > 0) {
      if (items.sendPoints < 1) {
        ElMessage.error(`请输入${items.name}的奖励积分`)
        return true
      } else {
        rewardCount += 1
      }
    }
    if (items.needSendCoupon && amount > 0) {
      if (isNullOrEmpty(items.sendCoupons) || items.sendCoupons?.length < 1) {
        ElMessage.error(`请选择${items.name}的奖励券`)
        return true
      } else {
        if (items.sendCoupons?.some((item: any) => item.pimCount < 1 || item.sendCount < 1)) {
          ElMessage.error(`${items.name}的券投放数或单次发放数量需大于0`)
          return true
        }
      }
      rewardCount += 1
    }
    if (items.needSendLottery && amount > 0) {
      if (isNullOrEmpty(items.sendLottery) || items.sendLottery?.length < 1) {
        ElMessage.error(`请选择${items.name}的抽奖机会`)
        return true
      } else {
        if (items.sendLottery?.some((item: any) => item.sendCount < 1)) {
          ElMessage.error(`${items.name}的抽奖机会需大于0`)
          return true
        }
      }
      rewardCount += 1
    }
  }
  if (rewardCount < 1 && formData.value.payBonus) {
    ElMessage.error(`请配置奖励规格`)
    return true
  }
  return false
}
//保存梯度并校验
function handleStepSave() {
  const filterArr = [...setpArray.value]
  for (let i = filterArr.length - 1; i > -1; i--) {
    const item = filterArr[i]
    if (i == filterArr.length - 1 && isNullOrEmpty(item.amount)) {
      filterArr.splice(i, 1)
    }
  }
  let errorCount = 0
  filterArr.forEach((item: any, index: number) => {
    if (index + 1 < filterArr.length) {
      const nextvalue = filterArr[index + 1]
      if (+nextvalue.amount > 0 && Number(item.amount) > Number(nextvalue.amount)) {
        errorCount += 1
        ElMessage.error(`${item.name}的值不能大于${nextvalue.name}的值`)
        return
      }
    }
  })
  if (errorCount < 1) {
    dialogShow.value = false
  }
  formData.value.setpIndex = 0
}

watch(
  () => formData.value.moneyFaceValues,
  (newValue) => {
    if (isNullOrEmpty(formData.value.rechargeAccountId)) {
      return
    }
    let mianzhiAll: number = 0
    let allPut: number = 0
    let newPut: number = 0
    newValue?.forEach((item: any) => {
      const countnew = item.count - item.generateCount
      mianzhiAll += item.faceValue * countnew
      allPut += item.count * item.faceValue
      newPut += item.new ? 0 : item.count * item.faceValue
    })
    const remain = formData.value.moneyOverPool - mianzhiAll
    if (remain < 0) {
      ElMessage.error('超过资金池投放总额，请重新配置')
      formData.value.remainedAllocation = 0
      return
    }
    formData.value.moneyPool = editorPermision.value === 'see' ? allPut : mianzhiAll
    formData.value.remainedAllocation = remain
    formData.value.allPutinMoney = newPut
  },
  {
    deep: true,
    immediate: true,
  }
)
function handleAddMianzhi() {
  let canPush = true
  let mianzhiAll: number = 0
  if (isNullOrEmpty(formData.value.rechargeAccountNo)) {
    ElMessage.error('请选择资金账户')
    return
  }
  if (formData.value.moneyFaceValues?.length > 0) {
    //新增面值时候需要填写之前的以便于计算剩余总额
    formData.value.moneyFaceValues?.forEach((item: any, index: any) => {
      if (item.faceValue <= 0) {
        canPush = false
        ElMessage.error(`请填写专用金面值${index + 1}的值`)
        return
      }
      //已经制卡则不在计算范围内，没有制卡的则按照（count - generateCount）*faceValue
      const countnew = item.count - item.generateCount
      mianzhiAll += item.faceValue * countnew
    })
    if (mianzhiAll >= formData.value.accountCurrentBalance) {
      canPush = false
      ElMessage.error('面值投放已经超出投放总额，无法新增面值')
      return
    }
  }

  if (formData.value.moneyFaceValues?.length > moneyFaceValuesMax.value - 1) {
    canPush = false
    ElMessage.error(`最多添加${moneyFaceValuesMax.value}个`)
    return
  }
  if (canPush) {
    formData.value.moneyFaceValues.push({ faceValue: 1, count: 1, generateCount: 0, new: true })
  }
}

const handleSelectGame = (e: any) => {
  const items = setpArray.value[formData.value.setpIndex]
  const { lotteryID, lotteryName, lotteryType, lotteryTypeName, starTime, endTime, gameUrl } = e
  items.sendLottery = items.sendLottery ? items.sendLottery : []
  if (items.sendLottery?.find((f: any) => f.lotteryId == lotteryID)) {
    return false
  }
  items.sendLottery.push({
    lotteryId: lotteryID,
    name: lotteryName,
    lotteryType: lotteryType,
    lotteryTypeName: lotteryTypeName,
    eStartTime: starTime,
    eEndTime: endTime,
    sendCount: '1',
    gameUrl,
  })
}

const handleSelectCoupon = (couponarry: any) => {
  //多选
  const items = setpArray.value[formData.value.setpIndex]

  couponarry?.returnItem?.forEach((val: any) => {
    //原数组中没包含
    if (!items.sendCoupons?.find((f: any) => f.ruleId == val.ID)) {
      const _data = {
        verificationDesc: val.JoinMallList && val.JoinMallList.length ? val.JoinMallList[0].Name : '',
        storeCount: val.StoreCount,
        storeOverCount: val.StoreOverCount,
        ruleId: val.ID,
        name: val.Name,
        ruleNo: val.RuleNo,
        pimCount: '1',
        pimCountFix: '1',
        putStoreOverCount: '1',
        sendCount: '1',
        type: val.Type,
        yxq: val.YXQ,
        changeUnit: 1,
        picmId: val.picmId, //投放ID
        isfirst: true,
      }
      items.sendCoupons = items.sendCoupons ? items.sendCoupons : []
      items.sendCoupons.push(_data)
    }
  })
}
// const handleSelectShop = (val: any) => {
//
//   formData.value.joinShops = val
// }
/**
 * 选择商户回调
 */
const selectShopCallback = (data: any[]) => {
  formData.value.joinShops = data?.map((item: any) => {
    return { id: item.id, mallId: item.mallId, name: item.name }
  })
}
/**
 * 选择商户
 */
const handleSelectShop = () => {
  if (selectShopRef.value) {
    selectShopRef.value.tabList = formData.value.joinMalls?.map((item: any) => {
      // 先过滤出来每个项目的商户集合
      const mallShopList = formData.value.joinShops?.filter((jtem: any) => {
        return jtem.mallId === item.id
      })
      return {
        id: item.id,
        name: item.name,
        checkList: mallShopList?.map((jtem: any) => {
          return jtem.id
        }),
      }
    })
    selectShopRef.value.handleOpen(isGroupFund.value)
  }
}
//全增量设置
const updatecouponItemProps = async (rowdata: any, ladder: any) => {
  if (rowdata.changeUnit === 1 && +rowdata.pimCountFix > +rowdata.storeOverCount) {
    ElMessage.error('投放数超过可用库存')
    return
  }
  if (rowdata.changeUnit === 2 && +rowdata.pimCountFix >= +rowdata.putStoreOverCount) {
    ElMessage.error('最低投放1')
    return
  }
  if (rowdata.isfirst) {
    if (rowdata.changeUnit == 1) {
      rowdata.pimCount = +rowdata.pimCount + +rowdata.pimCountFix
      rowdata.putStoreOverCount = +rowdata.putStoreOverCount + +rowdata.pimCountFix
    } else {
      rowdata.pimCount = +rowdata.pimCount - +rowdata.pimCountFix
      rowdata.putStoreOverCount = +rowdata.putStoreOverCount - +rowdata.pimCountFix
    }
    ElMessage.success('修改成功')
    return
  }
  const res: any = await updateCouponPutInApi({
    id: tpid.value,
    operateCount: rowdata.changeUnit == 1 ? rowdata.pimCountFix : `-${rowdata.pimCountFix}`,
    payLadderId: ladder.payLadderId || 0,
    picmId: rowdata.picmId,
    ruleId: rowdata.ruleId,
    mallId: projectId.value,
  })
  if (res.bizCode === 1) {
    //更新券模板
    if (rowdata.changeUnit == 1) {
      rowdata.pimCount = +rowdata.pimCount + +rowdata.pimCountFix
      rowdata.putStoreOverCount = +rowdata.putStoreOverCount + +rowdata.pimCountFix
    } else {
      rowdata.pimCount = +rowdata.pimCount - +rowdata.pimCountFix
      rowdata.putStoreOverCount = +rowdata.putStoreOverCount - +rowdata.pimCountFix
    }
    ElMessage.success('修改成功')
  }
}
// const getRechargeAccount = () => {
//   const res: any = getRechargeAccountConfigAPI({ id: formData.value.rechargeAccountNo, mallId: projectId.value })
//   if (res?.bizCode === 1) {
//   }
// }
//获取资金池账号
const getConfigRechargeAccountList = async () => {
  if(isGroup){ return}
  const res: any = await getConfigRechargeAccountAPI({ id: '', mallId: projectId.value })
  if (res?.bizCode === 1) {
    rechargeAccountList.value = res.data
    formData.value.rechargeAccountNo = rechargeAccountList.value.find((item: any) => item.id === formData.value.rechargeAccountId)?.accountNo
    // formData.value.moneyOverPool = res.data.find((item: any) => item.accountNo === formData.value.rechargeAccountNo)?.currentBalance
  }
}
const isDisabled = ref(false)

//查询账号余额  10s内只允许调用一次接口
const checkAccountBalance = async () => {
  const loading = ElLoading.service({
    lock: true,
    text: 'Loading',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  if (isDisabled.value) {
    ElMessage.success('刷新成功')
    loading.close()
    return
  }
  // 禁用按钮
  isDisabled.value = true
  const id = rechargeAccountList.value.filter((item: any) => item.accountNo === formData.value.rechargeAccountNo)[0]?.id
  const res: any = await getConfigAccountBalaceAPI({ id, mallId: projectId.value })
  if (res.bizCode === 1) {
    ElMessage.success('刷新成功')
    formData.value.accountCurrentBalance = res.data
  }
  loading.close()
  // 10秒后重新启用按钮
  setTimeout(() => {
    isDisabled.value = false
  }, 10000)
}
const inputFacevalueHandler = (e: any) => {
  moneyfacerepetHandler()
}
const moneyfacerepetHandler = () => {
  let nameMap = new Map()
  formData.value.moneyFaceValues.forEach((item: any, index: number) => {
    if (item.faceValue !== undefined) {
      if (nameMap.has(item.faceValue)) {
        nameMap.get(item.faceValue).push(index + 1)
      } else {
        nameMap.set(item.faceValue, [index + 1])
      }
    }
  })
  let flags = false
  nameMap.forEach((indices, name) => {
    if (indices.length > 1) {
      flags = true
      loadingObj.value?.close()
      ElMessage.error(`专用金面值${indices.join(' 和 ')}面值相同,`)
    }
  })
  return flags
}
/**
 * 获取当前模板余额
 */
const getAccountCurrentBalance = async () => {
  const res: any = await alipaygetAccountCurrentBalanceAPI({
    accountId: formData.value.rechargeAccountId,
    mallId: route.query.mallID,
    templateId: tpid.value,
  })
  if (res?.bizCode === 1) {
    formData.value.accountCurrentBalance = res.data?.accountCurrentBalance
    formData.value.moneyOverPool = res.data?.moneyOverPool
  }
}
const handlerBindbtn = () => {
  use_Router.push({
    name: 'alipayfund-nfcShopList',
    query: { mallID: route.query.mallID },
  })
}
//
// const handleCouponInput = (item: any) => {
//   if (item.changeUnit === 1) {
//     item.pimCountFix = +item.pimCountFix + +item.pimCount > +item.storeOverCount ? +item.storeOverCount - +item.pimCount : item.pimCountFix
//   } else {
//     item.pimCountFix = +item.pimCountFix <= +item.pimCount ? item.pimCountFix : item.pimCount
//   }
//   // :max="scope.row.changeUnit ? scope.row.storeOverCount : scope.row.pimCount"
// }
//处理投放面值单个总额
</script>
<style lang="scss">
.mp-tips {
  color: #c0c4cc;
  font-size: 12px;
  line-height: 20px;
}

.el-tabs--card > .el-tabs__header .el-tabs__item.is-active {
  background: #409eff;
  color: #fff;
}
</style>
