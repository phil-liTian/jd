<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <el-steps :active="tab" align-center>
                    <el-step title="奖赏兑换信息"></el-step>
                    <el-step title="奖赏介绍信息"></el-step>
                </el-steps>
                <div class="mg-edit-box">
                    <!-- 步骤一 -->
                    <el-form ref="baseFormData" :rules="rules" :model="formData" label-width="220px" v-if="tab == 1">
                        <el-form-item label="奖赏ID：" prop="name" class="wd-600">
                            <el-input v-model="formData.id" :disabled="true"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏类型：" prop="rewardType" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.rewardType" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig" :disabled="editDisable">
                                <el-option v-for="item in rewardTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="奖赏子类型：" prop="rewardDetailTypeName" class="wd-600">
                            <el-select v-model="formData.rewardDetailTypeName" multiple filterable allow-create
                                default-first-option placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in rewardDetailTypes" :key="item.RewardDetailTypeName"
                                    :label="item.RewardDetailTypeName" :value="item.RewardDetailTypeName">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="奖赏名称：" prop="rewardName" class="wd-600"
                            :rules="[{ required: true, message: '请填写奖赏名称', trigger: 'blur' }]">
                            <el-input v-model="formData.rewardName" placeholder="长度不超过50"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏名称（英文）：" prop="rewardNameEN" class="wd-600">
                            <el-input v-model="formData.rewardNameEN" placeholder="长度不超过50"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏名称（繁体）：" prop="rewardDescription" class="wd-600">
                            <el-input v-model="formData.rewardDescription" placeholder="长度不超过50"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏标签：" prop="rewardTag" class="wd-600">
                            <el-input v-model="formData.rewardTag" placeholder="长度不超过50"></el-input>
                        </el-form-item>
                        <el-form-item label="展示优先级：" prop="displayPriorityLevel" class="wd-600">
                            <el-select v-model="formData.displayPriorityLevel" clearable placeholder="请选择展示优先级"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in displayPriorityLevelTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="兑换时间：" prop="redempBeginDate" class="wd-600"
                            :rules="[{ required: true, message: '请选择兑换开始时间', trigger: 'blur' }]">
                            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="redempBeginDate"
                                endKey="redempEndDate"></custom-date-time>
                        </el-form-item>
                        <el-form-item label="所需积分：" prop="requestPointsAmount" class="wd-600"
                            :rules="[{ required: true, message: '请填写所需积分', trigger: 'blur' }]">
                            <el-input type="number" min="0" minlength="1" v-model="formData.requestPointsAmount"
                                placeholder="请输入所需积分"></el-input>
                        </el-form-item>
                        <el-form-item label="限制期间类型：" prop="limitationPeriodType" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.limitationPeriodType" clearable placeholder="请选择"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in limitationPeriodTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="可否取消领取：" prop="whetherCancelCollection" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.whetherCancelCollection" clearable placeholder="请选择"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="预留期模式：" prop="reservePeriodModel" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.reservePeriodModel" clearable placeholder="请选择" style="width: 100%"
                                @change="changeReservePeriodModel">
                                <el-option v-for="item in reservePeriodModelTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="预留期（X）天：" v-if="formData.reservePeriodModel == 100000000"
                            prop="retentionPeriod" class="wd-600"
                            :rules="[{ required: true, message: '请填写预留期（X）天', trigger: 'blur' }]">
                            <el-input type="number" min="0" minlength="1" v-model="formData.retentionPeriod"
                                placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="预留日期：" v-if="formData.reservePeriodModel == 100000001" prop="retentionDate"
                            class="wd-700" :rules="[{ required: true, message: '请选择', trigger: 'change' }]">
                            <el-date-picker v-model="formData.retentionDate" type="date" placeholder="选择日期"
                                value-format="yyyy-MM-dd">
                            </el-date-picker>
                        </el-form-item>
                        <el-form-item label="兑换条款：" prop="redempClause" class="wd-600">
                            <el-input type="textarea" :rows="5" v-model="formData.redempClause"
                                placeholder="长度不超过5000"></el-input>
                        </el-form-item>
                        <!-- 现金券和服务 -->
                        <el-form-item label="使用时间："
                            v-if="formData.rewardType == 100000001 || formData.rewardType == 100000002" prop="useStartTime"
                            :rules="[{ required: true, message: '请选择使用开始时间', trigger: 'blur' }]">
                            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="useStartTime"
                                endKey="useEndTime"></custom-date-time>
                        </el-form-item>
                        <!-- 现金券 -->
                        <el-form-item label="面值：" v-if="formData.rewardType == 100000001" prop="value" class="wd-600"
                            :rules="[{ required: true, message: '请填写面值', trigger: 'blur' }]">
                            <el-input type="number" min="0" minlength="1" v-model="formData.value"
                                placeholder="请填写大于0的整数"></el-input>
                        </el-form-item>
                        <!-- 奖赏类型为“停车券”时显示 -->
                        <el-form-item label="停车计费类型：" v-if="formData.rewardType == 100000009" prop="parkingFeeType"
                            class="wd-600" :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.parkingFeeType" clearable placeholder="请选择" style="width: 100%"
                                @change="changeParkingFeeType">
                                <el-option v-for="item in parkingFeeTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="停车小时数：" v-if="formData.rewardType == 100000009 && formData.parkingFeeType == 1"
                            prop="parkingHours" class="wd-600">
                            <el-input type="number" min="0" minlength="1" v-model="formData.parkingHours"
                                placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="停车金额：" v-if="formData.rewardType == 100000009 && formData.parkingFeeType == 2"
                            prop="parkingAmount" class="wd-600">
                            <el-input type="number" min="0" minlength="1" v-model="formData.parkingAmount"
                                placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="每次最多兑换数：" prop="maxRedemptionPerTime" class="wd-600"
                            :rules="[{ required: true, message: '请填写每次最多兑换数', trigger: 'blur' }]">
                            <el-input type="number" min="0" minlength="1" v-model="formData.maxRedemptionPerTime"
                                placeholder="请填写大于0的整数"></el-input>
                        </el-form-item>
                        <el-form-item label="限制兑换总数：" prop="limitedRedeemTimes" class="wd-600">
                            <el-input type="number" min="0" minlength="1" v-model="formData.limitedRedeemTimes"
                                placeholder="请填写大于0的整数"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏来源：" prop="rewardSource" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.rewardSource" clearable placeholder="请选择" style="width: 100%"
                                @change="changeRewardSource">
                                <el-option v-for="item in rewardSourceTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="来源商户：" v-if="formData.rewardSource == 100000002" prop="shopInfoName"
                            class="wd-600" :rules="[{ required: true, message: '请选择', trigger: 'change' }]">
                            <div @click="showSelectShop = true;">
                                <el-input v-model="formData.shopInfoName" :readonly="true" placeholder="请选择商户"
                                    suffix-icon="el-icon-arrow-down"></el-input>
                            </div>
                        </el-form-item>
                        <el-form-item label="合作商：" v-if="formData.rewardSource == 100000000" prop="partnerName"
                            class="wd-600" :rules="[{ required: true, message: '请输入合作商', trigger: 'blur' }]">
                            <el-input v-model="formData.partnerName" placeholder=""></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏数量：" prop="inventoryQuantity" class="wd-600"
                            :rules="[{ required: true, message: '请填写奖赏数量', trigger: 'blur' }]">
                            <el-input type="number" min="0" minlength="1" v-model="formData.inventoryQuantity"
                                placeholder="请填写大于0的整数" :disabled="editDisable"></el-input>
                        </el-form-item>
                        <el-form-item label="是否可以积分兑换："
                            v-if="formData.rewardType == 100000010 || formData.rewardType == 100000014"
                            prop="redemptionByPoint" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.redemptionByPoint" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <!-- 当奖赏类型为“Mallcoo券” -->
                        <el-form-item label="券列表：" v-if="formData.rewardType == 100000010" prop="couponList" class="wd-600">
                            <el-button size="small" icon="el-icon-plus" @click="showSelectCouponView()" type="primary"
                                :disabled="editDisable">选择券</el-button>
                        </el-form-item>
                        <el-form-item prop="couponList" v-if="formData.rewardType == 100000010" style="width: 65%">
                            <el-table :data="couponInfoList" class="list-table" stripe>
                                <el-table-column prop="mallOrShopName" label="发放方名称" width="150"></el-table-column>
                                <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
                                <el-table-column prop="couponName" label="券名称" min-width="160"></el-table-column>
                                <el-table-column prop="storeCount" label="总库存" width="80"></el-table-column>
                                <el-table-column prop="storeOverCount" label="总可用" width="80"></el-table-column>
                                <el-table-column prop="" label="操作" width="80" fixed="right">
                                    <template slot-scope="{ $index }">
                                        <el-button type="text" size="default" @click="removeHandle($index)"
                                            :disabled="editDisable">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>

                        <!-- ”Mallcoo抽奖“时配置 -->
                        <el-form-item label="抽奖列表：" v-if="formData.rewardType == 100000014" prop="gameList" class="wd-600">
                            <el-button size="small" icon="el-icon-plus" @click="showSelectGameView()" type="primary"
                                :disabled="editDisable">选择抽奖</el-button>
                        </el-form-item>
                        <el-form-item prop="gameInfoList" v-if="formData.rewardType == 100000014" style="width: 45%">
                            <el-table :data="gameInfoList" class="list-table" stripe>
                                <el-table-column prop="gameId" label="抽奖ID" width="180"></el-table-column>
                                <el-table-column prop="gameName" label="抽奖名称" min-width="160"></el-table-column>
                                <el-table-column prop="" label="操作" width="80" fixed="right">
                                    <template slot-scope="{ $index }">
                                        <el-button type="text" size="default" @click="gameInfoList.splice($index, 1);"
                                            :disabled="editDisable">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>


                        <el-form-item label="允许非会员参与：" prop="nonMemberParticipation" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.nonMemberParticipation" clearable placeholder="请选择"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="允许无消费客户领取：" prop="nonConsumptionClaim" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.nonConsumptionClaim" clearable placeholder="请选择"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="优惠可用商城：" prop="discountAvailableStore" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.discountAvailableStore" clearable placeholder="请选择"
                                style="width: 100%" @change="changeDiscountAvailableStore">
                                <el-option v-for="item in discountAvailableStoreTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="限定商场：" prop="designatedMallList"
                            v-if="formData.discountAvailableStore == 100000003" class="wd-600">
                            <!-- <el-cascader @change="handleCascaderChange" v-model="selectedOptions" :options="options"
                                style="width: 100%" :props="props" collapse-tags clearable></el-cascader> -->
                            <el-select v-model="formData.designatedMallList" multiple filterable allow-create
                                default-first-option placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in hengLongGroupTypes" :key="item.mallCode" :disabled="item.disabled"
                                    :label="item.mallName" :value="item.mallCode">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="HomeMall限定会员等级："
                            v-if="formData.discountAvailableStore == 100000000 || formData.discountAvailableStore == 100000002 || formData.discountAvailableStore == 100000003"
                            prop="homeMallQualifiedGradeList" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.homeMallQualifiedGradeList" multiple filterable allow-create
                                default-first-option placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in tierListTypes" :key="item.tierCode" :label="item.tierName"
                                    :value="item.tierCode">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="跨Mall限定会员等级："
                            v-if="formData.discountAvailableStore == 100000001 || formData.discountAvailableStore == 100000002 || formData.discountAvailableStore == 100000003"
                            prop="spanMallQualifiedGradeList" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.spanMallQualifiedGradeList" multiple filterable allow-create
                                default-first-option placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in tierListTypes" :key="item.tierCode" :label="item.tierName"
                                    :value="item.tierCode">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item style="margin-top: 20px">
                            <el-button size="medium" type="primary" @click="nextStep">下一步</el-button>
                        </el-form-item>
                    </el-form>


                    <!-- 步骤二 -->
                    <el-form v-if="tab == 2" ref="formData" :model="formData" label-width="180px">

                        <el-form-item label="在小程序隐藏：" prop="smallProgramHiding" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.smallProgramHiding" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="在CSP隐藏：" prop="cspHiding" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.cspHiding" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="奖赏描述：" prop="redempDesc" class="wd-600">
                            <el-input type="textarea" :rows="3" v-model="formData.redempDesc"
                                placeholder="长度不超过2000"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏描述（英文）：" prop="rewardDescriptionEN" class="wd-600">
                            <el-input type="textarea" :rows="3" v-model="formData.rewardDescriptionEN"
                                placeholder="长度不超过2000"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏描述（繁体）：" prop="rewardNameTraditional" class="wd-600">
                            <el-input type="textarea" :rows="3" v-model="formData.rewardNameTraditional"
                                placeholder="长度不超过2000"></el-input>
                        </el-form-item>
                        <el-form-item label="奖赏用途：" prop="rewardUse" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.rewardUse" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in rewardUseTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="会员课堂时间：" prop="memberClassTime" class="wd-600">
                            <el-input type="textarea" :rows="2" v-model="formData.memberClassTime"
                                placeholder="长度不超过100"></el-input>
                        </el-form-item>

                        <el-form-item label="会员课堂地址：" prop="memberClassAddress" class="wd-600">
                            <el-input type="textarea" :rows="2" v-model="formData.memberClassAddress"
                                placeholder="长度不超过100"></el-input>
                        </el-form-item>


                        <el-form-item label="图片：" prop="rewardImages" class="wd-600">
                            <el-button size="small" type="primary" plain @click="addProduct()">新增图片</el-button>
                        </el-form-item>
                        <el-form-item label="" style="width: 50%">
                            <el-table :data="formData.rewardImages" style="width: 100%" empty-text="暂未配置图片">
                                <el-table-column label="图片编号" align="center">
                                    <template slot-scope="{ $index }">
                                        <el-form-item style="margin-bottom: 0px" width="30">
                                            {{ $index }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="适用平台" align="center">
                                    <template slot-scope="{ row }">
                                        <el-form-item style="margin-bottom: 0px">
                                            {{ syncStrInit(row.usePlatform, 1) }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="图片类型" align="center">
                                    <template slot-scope="{ row }">
                                        <el-form-item style="margin-bottom: 0px">
                                            {{ syncStrInit(row.imageType, 2) }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="缩略图" align="center">
                                    <template slot-scope="{ row }">
                                        <el-image style="margin-bottom: 0px" width="60" height="60"
                                            :src="formatImgUrl(row.imageUrl, 80, 80)"> </el-image>
                                    </template>
                                </el-table-column>
                                <el-table-column label="操作" width="120" align="center">
                                    <template slot-scope="{ row, $index }">
                                        <el-button type="text" size="small" @click="editProduct(row, $index)">编辑</el-button>
                                        <el-button type="text" size="small"
                                            @click="formData.rewardImages.splice($index, 1)">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>

                        <el-form-item style="margin-top: 20px" v-if="!loading">
                            <el-button size="medium" @click="tab--">上一步</el-button>
                            <el-button size="medium" type="primary" @click="submitForm()">保存</el-button>
                            <el-button size="medium" @click="$router.go(-1)">取消</el-button>
                        </el-form-item>
                    </el-form>
                </div>
            </div>
        </div>


        <!-- 弹出视图 -->
        <select-shop @OK="selectShopOk" v-model="shops" @Close="selectShopClose" v-if="showSelectShop"
            :filterValue="filterShops"></select-shop>


        <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" append-to-body>
            <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
        </el-dialog>

        <select-game :dialogGameInfoVisible="showSelectGame" @gameSelected="gameInfoSelected"
            @gameCancel="showSelectGame = false"></select-game>


        <el-dialog :visible.sync="dialogProductVisible" title="编辑图片" v-if="dialogProductVisible">
            <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">

                <el-form-item label="适用平台：" prop="usePlatform" style="width: 85%"
                    :rules="[{ required: true, message: '请选择适用平台', trigger: 'blur' }]">
                    <el-select v-model="editItemData.usePlatform" clearable placeholder="请选择" style="width: 100%"
                        @change="changeConfig">
                        <el-option v-for="item in usePlatformTypes" :key="item.value" :label="item.label"
                            :value="item.value">
                        </el-option>
                    </el-select>

                </el-form-item>

                <el-form-item label="图片类型：" prop="imageType" style="width: 85%"
                    :rules="[{ required: true, message: '请选择图片类型', trigger: 'blur' }]">
                    <el-select v-model="editItemData.imageType" clearable placeholder="请选择" style="width: 100%"
                        @change="changeConfig">
                        <el-option v-for="item in imageTypes" :key="item.value" :label="item.label" :value="item.value">
                        </el-option>
                    </el-select>

                </el-form-item>

                <el-form-item label="图片：" prop="imageUrl" :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]">
                    <custom-upload :height="160" :width="160" :check="false" :ShowSty="{
                        width: 160,
                        height: 160
                    }" fKey="imageUrl" v-model="editItemData"></custom-upload>
                    <span class="el-upload__tip"
                        style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议单张图片尺寸不大于3000px，大小不超过4M，支持JPG/JPEG/PNG格式</span>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" size="small" @click="saveProductEdit()">保存</el-button>
                    <el-button size="small" @click="dialogProductVisible = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

    </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import SelectActivity from "@/components/SelectActivity";
import selectShop from "@/components/selectShopV2";
import customDateTime from "@/components/customDateTimeV2";
import coupon from "@/components/Coupon";
import selectGame from "@/components/selectGame";

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";

import { GetRewardDetailType, GetHomeMallTiers, GetRewardDetail, UpdateRewardInfo } from "@/api/henglong-api";
export default {
    components: {
        customUpload,
        QuillEditor,
        customDateTime,
        SelectActivity,
        selectShop,
        coupon,
        selectGame
    },
    data() {
        return {
            // selectedOptions: [], // 选中的选项
            // props: {
            //     multiple: true
            // },
            // options: [],
            showSelectGame: false,
            showSetStartTime: false,
            gameInfoList: [],
            entity: {
                gameModel: {
                    gameName: null
                }
            },
            editDisable: false,
            hengLongGroupTypes: [],
            tierListTypes: [],
            rewardTypes: [
                {
                    value: 100000000,
                    label: "礼品"
                },
                {
                    value: 100000001,
                    label: "现金券"
                },
                {
                    value: 100000002,
                    label: "服务"
                },
                {
                    value: 100000003,
                    label: "会员活动"
                },
                {
                    value: 100000004,
                    label: "体验"
                },
                {
                    value: 100000005,
                    label: "特权"
                },
                {
                    value: 100000006,
                    label: "促销奖励"
                },
                {
                    value: 100000007,
                    label: "其他"
                },
                {
                    value: 100000008,
                    label: "抽奖券"
                },
                {
                    value: 100000009,
                    label: "停车券"
                },
                {
                    value: 100000010,
                    label: "Mallcoo券"
                },
                {
                    value: 100000011,
                    label: "课堂分类1"
                },
                {
                    value: 100000012,
                    label: "课堂分类2"
                },
                {
                    value: 100000013,
                    label: "课堂分类3"
                },
                {
                    value: 100000014,
                    label: "Mallcoo抽奖"
                }
            ],
            rewardDetailTypes: [],
            displayPriorityLevelTypes: [
                {
                    value: 100000000,
                    label: "1"
                },
                {
                    value: 100000001,
                    label: "2"
                },
                {
                    value: 100000002,
                    label: "3"
                },
                {
                    value: 100000003,
                    label: "4"
                },
                {
                    value: 100000004,
                    label: "5"
                },
                {
                    value: 100000005,
                    label: "6"
                },
                {
                    value: 100000006,
                    label: "7"
                },
                {
                    value: 100000007,
                    label: "8"
                },
                {
                    value: 100000008,
                    label: "9"
                }
            ],
            limitationPeriodTypes: [
                {
                    value: 100000000,
                    label: "当天"
                },
                {
                    value: 100000001,
                    label: "活动期间"
                }
            ],
            commonTypes: [
                {
                    value: 1,
                    label: "是"
                },
                {
                    value: 2,
                    label: "否"
                }
            ],
            reservePeriodModelTypes: [
                {
                    value: 100000000,
                    label: "固定天数"
                },
                {
                    value: 100000001,
                    label: "固定日期"
                }
            ],
            parkingFeeTypes: [
                {
                    value: 1,
                    label: "使用小时"
                },
                {
                    value: 2,
                    label: "使用金额"
                }
            ],
            rewardSourceTypes: [
                {
                    value: 100000000,
                    label: "合作商"
                },
                {
                    value: 100000001,
                    label: "恒隆广场"
                },
                {
                    value: 100000002,
                    label: "商户"
                }
            ],
            discountAvailableStoreTypes: [
                {
                    value: 100000000,
                    label: "只限HomeMall"
                },
                {
                    value: 100000001,
                    label: "非HomeMall"
                },
                {
                    value: 100000002,
                    label: "所有商场"
                },
                {
                    value: 100000003,
                    label: "指定商城"
                }
            ],
            rewardUseTypes: [
                {
                    value: 100000001,
                    label: "积分换礼"
                },
                {
                    value: 100000002,
                    label: "会员课堂"
                }
            ],
            usePlatformTypes: [
                {
                    value: 100000000,
                    label: "PC端"
                },
                {
                    value: 100000001,
                    label: "移动端"
                },
                {
                    value: 100000002,
                    label: "CS Portal"
                }
            ],
            imageTypes: [
                {
                    value: 100000000,
                    label: "列表页面图片"
                },
                {
                    value: 100000001,
                    label: "内容页面图片"
                }
            ],
            showSelectCoupon: false,
            objConfig: {
                url:
                    process.env.VUE_APP_COUPON_MP +
                    "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
                    this.$store.getters.mallId +
                    '&platformsToShow="1,3"&orgurl='
            },
            formData:
            {
                id: 0,
                couponInfo: null,
                cspHiding: null,
                designatedMallList: [],
                discountAvailableStore: null,
                displayPriorityLevel: null,
                homeMallQualifiedGradeList: [],
                inventoryQuantity: null,
                limitationPeriodType: null,
                limitedRedeemTimes: null,
                mallCooCoupon: null,
                mallcooRewardCode: "",
                maxRedemptionPerTime: null,
                memberClassAddress: null,
                memberClassTime: null,
                nonConsumptionClaim: null,
                nonMemberParticipation: null,
                numberChange: null,
                parkingAmount: null,
                parkingFeeType: null,
                parkingHours: null,
                partnerName: null,
                picmid: null,
                redempBeginDate: "",
                redempClause: null,
                redempDesc: null,
                redempEndDate: "",
                redemptionByPoint: null,
                requestPointsAmount: null,
                reservePeriodModel: null,
                retentionDate: null,
                retentionPeriod: null,
                rewardDescription: null,
                rewardDescriptionEN: null,
                rewardDetailTypeName: [],
                rewardImages: null,
                rewardName: "",
                rewardNameEN: null,
                rewardNameTraditional: null,
                rewardSource: null,
                rewardType: null,
                rewardUse: null,
                shopInfo: null,
                shopInfoName: "",
                smallProgramHiding: null,
                sourceTenant: null,
                spanMallQualifiedGradeList: null,
                statusCode: null,
                useEndTime: null,
                useStartTime: null,
                value: null,
                whetherCancelCollection: null,
                rewardTag: ""
            },
            tab: 1,
            couponInfoList: [],
            dialogProductVisible: false,
            editItemData: {},
            showSelectShop: false,
            shops: [],
            filterShops: [],
            rules: {
            },
            loading: false

        };
    },
    mounted() {
        this.formData.id = this.$route.query.id || "0";
        this.getRewardDetailType();
        this.getHomeMallInfo();
        this.getRewardInfo();

    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        syncStrInit(code, type) {
            var label = "";
            if (type == 1) {
                this.usePlatformTypes.forEach(item => {
                    if (item.value == code) {
                        label = item.label;
                    }
                });
            } else if (type == 2) {
                this.imageTypes.forEach(item => {
                    if (item.value == code) {
                        label = item.label;
                    }
                });
            }
            return label;
        },
        getHomeMallInfo() {
            var self = this;
            GetHomeMallTiers({})
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            // self.options = [];
                            // response.d.data.forEach(item => {
                            //     var option = {
                            //         value: item.mallID,
                            //         label: item.mallName,
                            //         children: []
                            //     }
                            //     self.options.push(option);
                            // });
                            self.hengLongGroupTypes = response.d.data.hengLongGroup;
                            self.tierListTypes = response.d.data.tierList;
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },

        handleCascaderChange(value) {
            debugger
            console.log('选中的值:', value);
        },
        showSelectCouponView() {
            if (this.couponInfoList != null && this.couponInfoList.length >= 1) {
                this.$message.error("只可以配置一张券");
                return false;
            }
            this.showSelectCoupon = true;
        },
        showSelectGameView() {
            if (this.gameInfoList != null && this.gameInfoList.length >= 1) {
                this.$message.error("只可以配置一个抽奖");
                return false;
            }
            this.showSelectGame = true;
        },
        removeHandle(index) {
            this.couponInfoList.splice(index, 1);
        },
        SelectCoupon(data) {
            console.log("选择券信息：", data.returnItem);
            debugger;
            this.showSelectCoupon = false;
            var couponInfo = data.returnItem;

            if (this.formData.inventoryQuantity > couponInfo.StoreOverCount) {
                //判断 总可用，奖赏数量 
                this.$message.error("奖赏数量大于券可用库存");
                return false;
            }

            this.editCouponInfo = {
                ruleNo: couponInfo.RuleNo,
                putID: "",
                ruleID: couponInfo.ID, //券模板ID
                couponName: couponInfo.Name,
                storeCount: couponInfo.StoreCount,
                storeOverCount: couponInfo.StoreOverCount,
                subName: couponInfo.Subtitle,
                typeName: couponInfo.TypeName,
                type: couponInfo.Type,
                couponYXQ: couponInfo.YXQ,
                hasPwdForVerify: couponInfo.IsPwdForVerify,
                putInCount: "",
                remainCount: "",
                mallOrShopName: couponInfo.MallOrShopName,
                rewardCount: 0
            };
            console.log("整理券信息：", this.editCouponInfo);
            // this.dialogEditCouponInfoVisible = true;
            this.couponInfoList.push(this.editCouponInfo);
        },
        gameInfoSelected(game) {
            console.info(game)
            if (game == null) {
                this.$message.warning("请选择抽奖游戏");
                return;
            }
            if(game.gameId == null || game.gameId <= 0){
                this.$message.warning("请选择抽奖游戏");
                return;
            }
            debugger
            // this.entity.gameModel = game
            this.showSelectGame = false
            this.gameInfoList = [];
            // if (this.gameInfoList == null) {
            // } else {
            //     let selectGame = this.gameInfoList.find(c => c.Id == game.gameId);
            //     if (selectGame && selectGame.gameId > 0) {
            //         this.$message.warning("当前游戏机会已添加");
            //         return;
            //     }
            // }
            this.gameInfoList.push(game);
        },
        getRewardDetailType() {
            var self = this;
            GetRewardDetailType({})
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            self.rewardDetailTypes = response.d.data;
                        } else {
                            // self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        changeDiscountAvailableStore(e) {
            //切换后更新值
            if (e == 100000000) {
                //只限HomeMall
                this.hengLongGroupTypes.forEach(item => {
                    if (this.mallId == item.mallID) {
                        item.disabled = false;
                    } else {
                        item.disabled = true;
                    }
                });
                this.formData.designatedMallList = [];
                this.formData.spanMallQualifiedGradeList = [];
            } else if (e == 100000001) {
                //非HomeMall
                this.hengLongGroupTypes.forEach(item => {
                    if (this.mallId == item.mallID) {
                        item.disabled = true;
                    } else {
                        item.disabled = false;
                    }
                });
                this.formData.designatedMallList = [];
                this.formData.homeMallQualifiedGradeList = [];
            }
        },
        changeRewardSource(e) {
            //切换后更新值
            debugger
            if (e == 100000000) {
                this.formData.sourceTenant = null;
            } else if (e == 100000001) {
                this.formData.partnerName = null;
                this.formData.sourceTenant = null;
            } else if (e == 100000002) {
                this.formData.partnerName = null;
            }
        },
        changeReservePeriodModel(e) {
            //切换后更新值
            if (e == 100000000) {
                this.formData.retentionDate = null;
            } else if (e == 100000001) {
                this.formData.retentionPeriod = null;
            }
        },
        changeParkingFeeType(e) {
            //切换后更新值
            if (e == 1) {
                this.formData.parkingAmount = null;
            } else if (e == 2) {
                this.formData.parkingHours = null;
            }
        },
        changeConfig(e) {
            console.log(e);
        },
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        nextStep() {
            console.log(this.formData);
            this.$refs.baseFormData.validate(valid => {
                if (valid) {
                    this.tab++;
                }
            });
        },
        addProduct() {
            this.editItemData = _.cloneDeep({
                imageName: "",
                usePlatform: null,
                imageType: null,
                imageUrl: ""
            });
            this.dialogProductVisible = true;
        },
        editProduct(row, index) {
            this.editItemData = _.cloneDeep({
                ...row,
                Index: index
            });
            this.dialogProductVisible = true;
        },
        saveProductEdit() {
            this.$refs.editItemData.validate(async valid => {
                debugger
                if (valid) {
                    var banner = { ...this.editItemData };
                    var banners = this.formData.rewardImages;
                    if (banners == null) {
                        banners = [];
                    }
                    if (this.editItemData.Index != null) {
                        banners[this.editItemData.Index] = banner;
                    } else {
                        banners.push(banner);
                    }
                    this.formData.rewardImages = _.cloneDeep(banners);
                    this.dialogProductVisible = false;
                }
            });
        },
        selectShopClose() {
            this.showSelectShop = false;
        },
        selectShop() {
            // this.shops = [];
            // this.filterShops = [];
            // if (this.formData.shopInfo != null) {
            //     this.shops.push(this.formData.shopInfo);
            // }
            this.showSelectShop = true;
        },
        selectShopOk(selectShopList) {
            if (selectShopList == null || selectShopList.length > 1) {
                this.$message.error("请选择一个商户");
                return;
            }
            var hasCode = true;
            selectShopList.forEach(x => {
                if (x.code != null && x.code != "") {
                    this.formData.shopInfo = x;
                    this.formData.shopInfoName = x.name;
                } else {
                    this.$message.error("该商户缺少商户CRM商户编号，请先补充");
                    hasCode = false;
                }
            });
            if (!hasCode) {
                this.shops = [];
                this.formData.shopInfo = null;
                this.formData.shopInfoName = "";
                selectShopList = [];
            }
            this.shops = selectShopList;
            this.showSelectShop = false;
        },

        getRewardInfo() {
            var self = this;
            if (self.formData.id > 0) {
                GetRewardDetail({ Id: self.formData.id })
                    .then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                response.d.data.shopInfoName = "";
                                if (response.d.data.shopInfo != null) {
                                    response.d.data.shopInfoName = response.d.data.shopInfo.name;
                                    self.shops.push(response.d.data.shopInfo);
                                }
                                self.formData = response.d.data;
                                if (self.formData.couponInfo != null) {
                                    self.couponInfoList = [];
                                    self.couponInfoList.push(self.formData.couponInfo);
                                }
                                if (self.formData.gameInfo != null) {
                                    self.gameInfoList = [];
                                    self.gameInfoList.push(self.formData.gameInfo);
                                }
                                if (self.formData.statusCode == 100000001 || self.formData.statusCode == 100000002 || self.formData.statusCode == 100000000) {
                                    self.editDisable = true;
                                }

                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    })
                    .catch(() => { });
            }
        },
        submitForm() {
            this.$refs.formData.validate(valid => {
                debugger;
                if (valid) {
                    if (this.formData.rewardType == 100000010) {
                        if (this.couponInfoList.length <= 0) {
                            this.$message.error("请选择要投放的券");

                            return false;
                        }
                        if (this.couponInfoList.length > 1) {
                            this.$message.error("单个奖赏仅支持选择1个券规则");

                            return false;
                        }
                        this.formData.couponInfo = this.couponInfoList[0];
                        if (!this.editDisable && this.formData.inventoryQuantity > this.formData.couponInfo.storeOverCount) {
                            //判断 总可用，奖赏数量 
                            this.$message.error("奖赏数量大于券可用库存");
                            return false;
                        }
                    }

                    if (this.formData.rewardType == 100000014) {
                        if (this.gameInfoList.length <= 0) {
                            this.$message.error("请选择要投放的抽奖");

                            return false;
                        }
                        if (this.gameInfoList.length > 1) {
                            this.$message.error("单个奖赏仅支持选择1个抽奖");
                            return false;
                        }
                        this.formData.gameInfo = this.gameInfoList[0];
                    }

                    this.loading = true;

                    this.formData.mallId = this.mallId;
                    var formData = { ...this.formData };

                    UpdateRewardInfo(formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                if (res.d.data) {
                                    this.$message({
                                        message: "保存成功",
                                        type: "success",
                                        onClose: () => {
                                            this.$router.push(`rewardList?mallid=${this.mallId}`);
                                        }
                                    });
                                } else {
                                    this.$message({
                                        message: res.d.msg,
                                        type: "error",
                                        onClose: () => {
                                            this.$router.push(`rewardList?mallid=${this.mallId}`);
                                        }
                                    });
                                }

                            } else {
                                this.loading = false;
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.loading = false;
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        }
    }
};
</script>
  