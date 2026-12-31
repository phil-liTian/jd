const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')
const api = require('../../../../../utils/config/api.js');

Page(
    master.build({
        data: {
            navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
            //用户信息
            userData: {
                curCardName: '',
                curCardPhoto: '',
                cardBg: '',
                nextCardName: '',
            },
            processData: {
                //升级到下一级进度
                propercent: 0,
                //升级到下一级条件
                upcondition: '',
                price: '',
                endStr: '元升级 >'
            },
            privilegeData: {
                //总权益列表
                memberPrivilegeList: [],
                //当前会员权益
                curMemberPrivilegeList: [],
                //展示权益列表
                privilegeList: [],
                //升级攻略地址
                raidersUrl: '',
            },
        },

        onShow() {
        },
        onLoad() {
            this.getMemberRaidersCard()
            this.getMemberGradeSetting()
        },
        //获取升降级规则
        getMemberGradeSetting() {
            var postData = {
                MallId: getApp().globalData.mallId,
            }
            common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetMemberGradeSetting', postData, {
                successCallback: (res) => {
                    if (res.d != null) {
                        let result = res.d
                        let privilegeData = this.data.privilegeData
                        switch (result.StrategyType) {
                            case 0:
                                privilegeData.raidersUrl = ''
                                break
                            case 1:
                                privilegeData.raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
                                break
                            case 2:
                                privilegeData.raidersUrl = result.StrategyURL
                                break
                        }
                        this.setData({
                            privilegeData
                        })
                    }
                },
                errorCallback: function (res) {
                    // that.showError(res);
                    wx.showToast({
                        icon: 'none',
                        duration: 2000,
                        title: res.e ? res.e : res.errMsg
                    });
                }
            });
        },
        //获取会员等级
        getMemberRaidersCard() {
            let self = this
            common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2', { MallID: getApp().globalData.mallId }, {
                successCallback: (res) => {
                    if (res.m == 1 && res.d.bizCode == 1) {
                        let result = res.d.data
                        let LevelList = result.MemberCardConfigs
                        let processData = self.data.processData
                        let userData = self.data.userData
                        let maxLevel
                        if (result.MemberCardConfigId != null) {
                            //该用户已开卡

                            //当前会员等级
                            let curLevel = LevelList.find(item => {
                                return item.ID === result.MemberCardConfigId
                            })
                            let cardLevels = LevelList.map(item => {
                                return item.CardLevel
                            })
                            let maxCardLevel = Math.max(...cardLevels)
                            maxLevel = LevelList.find(item => {
                                return item.CardLevel == maxCardLevel
                            })

                            //当前等级&下一个会员等级
                            userData.curCardName = result.MemberCardName
                            userData.nextCardName = result.NextMemberCardName ? result.NextMemberCardName : ''
                            userData.curCardPhoto = common.formatImgUrl(curLevel.Photo, 630, 370, 1, 100, '_raw')
                            userData.memberCardConfigId = result.MemberCardConfigId
                            if (userData.curCardName.includes('优享')) {
                                userData.cardBg = 'https://i1.mallcoo.cn/sp_mall/7eqal576-289e-446f-8460-5a1810e63f53.png'
                            }
                            if (userData.curCardName.includes('白银')) {
                                userData.cardBg = 'https://i1.mallcoo.cn/sp_mall/7fq4lf81-506b-4679-a6f2-da906e2146dd.png'
                            }
                            if (userData.curCardName.includes('黄金')) {
                                userData.cardBg = 'https://i1.mallcoo.cn/sp_mall/73q8lb75-7a2e-4bfe-94e0-efc19587f850.png'
                            }
                            if (userData.curCardName.includes('白金')) {
                                userData.cardBg = 'https://i1.mallcoo.cn/sp_mall/78qflc0a-a666-46a3-82aa-0835854150d2.png'
                            }


                            //升级到下一个等级条件
                            if (result.GradeConditionList && result.GradeConditionList.length > 0) {
                                //取升级所需要的最少金额（当日消费升级所需金额和年度升级所需金额对比）
                                let rarr = result.GradeConditionList.map(item => {
                                    return item.ConditionValueOrigin
                                })
                                let mincondition = Math.min(...rarr)
                                let proIndex = result.GradeConditionList.findIndex((item) => {
                                    return item.ConditionValueOrigin == mincondition
                                })
                                processData.propercent = (result.GradeConditionList[proIndex].ProgressRate / 360) * 100
                                processData.upcondition = result.GradeConditionList[proIndex].ConditionTitle + '还需'
                                processData.price = result.GradeConditionList[proIndex].ConditionValueOrigin
                                self.setData({
                                    processData
                                })
                            } else {
                                self.getMallCardUpCondition()
                            }

                        } else {
                            //该用户未开卡
                            userData.curCardPhoto = "https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677_630x370_1_0_100.png"
                            userData.curCardName = null
                        }

                        self.setData({
                            userData
                        })

                        if (result.MemberCardConfigId) {
                            self.getUserPrivilege(maxLevel.ID, true)
                        }
                    }
                },
            })
        },
        getMallCardUpCondition() {
            let self = this
            common.invokeAPI(api.ApiRootUrl_User + 'User/GetMallCardUpCondition', { MallID: getApp().globalData.mallId }, {
                successCallback: function (res) {
                    let isGraded = res.d.IsGraded
                    let result = res.d
                    let processData = self.data.processData
                    if (isGraded) {
                        processData.propercent = 100
                        processData.upcondition = '已满足保级条件'
                        processData.price = ''
                        processData.endStr = ''
                    } else {
                        let rarr = result.GradingGradeConditionList.map(item => {
                            return item.ProgressRate
                        })
                        let maxcondition = Math.max(...rarr)
                        let proIndex = result.GradingGradeConditionList.findIndex((item) => {
                            return item.ProgressRate == maxcondition
                        })
                        processData.propercent = (maxcondition / 360) * 100
                        processData.upcondition = result.GradingGradeConditionList[proIndex].ConditionTitle + '还需'
                        processData.price = self.preciseSub(result.GradingGradeConditionList[proIndex].ConditionNumberValue, result.GradingGradeConditionList[proIndex].CurrentValue)
                        processData.endStr = '元保级 >'
                    }
                    self.setData({
                        processData
                    })
                },
            })
        },

        preciseSub(num1, num2) {
            var r1, r2, m, n
            try { r1 = num1.toString().split(".")[1].length } catch (e) { r1 = 0 }
            try { r2 = num2.toString().split(".")[1].length } catch (e) { r2 = 0 }
            m = Math.pow(10, Math.max(r1, r2))
            n = (r1 >= r2) ? r1 : r2
            return ((num1 * m - num2 * m) / m).toFixed(n)
        },
        //获取会员权益列表
        getUserPrivilege(MemberCardConfigID, isMaxMember) {
            let self = this
            let postData = {
                MallID: getApp().globalData.mallId,
                MemberCardConfigID: MemberCardConfigID,
            }
            common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getAvailablePrivileges', postData, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        let privilegeData = self.data.privilegeData
                        //已开卡才有权益数据
                        if (res.d.bizCode == 1) {
                            let result = res.d.data
                            if (result.length > 0) {
                                result.map(item => {
                                    item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 50, 50, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                                    item.MemberId = MemberCardConfigID
                                })
                                isMaxMember ? privilegeData.memberPrivilegeList = result : privilegeData.curMemberPrivilegeList = result
                            } else {
                                isMaxMember ? privilegeData.memberPrivilegeList = null : privilegeData.curMemberPrivilegeList = null
                            }

                        }
                        self.setData({
                            privilegeData,
                        })
                        if (isMaxMember) {
                            self.getUserPrivilege(self.data.userData.memberCardConfigId, false)
                        } else {
                            privilegeData.privilegeList = []
                            privilegeData.curMemberPrivilegeList.forEach(ele => {
                                ele.isCurPri = true
                                privilegeData.privilegeList.push(ele)
                            })
                            privilegeData.memberPrivilegeList.forEach(element => {
                                let isHave = false
                                privilegeData.curMemberPrivilegeList.forEach(ele => {
                                    isHave = element.ID == ele.ID ? true : isHave
                                })
                                if (!isHave) {
                                    privilegeData.privilegeList.push(element)
                                }
                            })
                            self.setData({
                                privilegeData,
                            })
                        }
                    }
                }
            })
        },
        //跳转权益详情
        goPriviDetail(e) {
            let id = e.currentTarget.dataset.id
            let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
            let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
            common.goRoutePage(prividetailUrl)

        },
    }),
)
