import { getMallCardConfig, getMallCardUpCondition, getGradeChangeRuleListV2 } from '../../apis/user/index';
import { getMallExtentionConfig } from '../../apis/common';
// @ts-ignore
import common from '../../../utils/common.js';
// @ts-ignore
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        userLogged: {
            type: Boolean,
            value: false,
            observer: 'getData',
        },
        pxMargin: {
            type: String,
            value: '128rpx',
        },
        spacing: {
            type: Number,
            value: 24,
        },
        userInfo: {
            type: Object,
            observer: 'setCurrent',
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        current: 0,
        CurrentValue: 0,
        localCurrent: 0,
        swiperData: [],
        MCGradeChangeRuleList: [],
        cardConfig: [],
        currentConfig: {},
        cardLink: '',
    },
    ready() {
        const { domain, mallId } = getApp().globalData;
        this.setData({
            'url.bodegaUrl': `${domain}a/custom/${mallId}/shopping/bodega/index`,
            'url.homeUrl': `${domain}a/home/${mallId}`,
            jifenText: '成长值',
        });
        this.getCardTapUrl();
        getMallExtentionConfig({
            ConfigKey: 'JGJUserCenterCardConfig',
        }).then(res => {
            if (!res.d) {
                return;
            }
            const list = JSON.parse(res.d.ConfigValue || '[]');
            this.data.cardConfig = list;
            this.setData({
                cardConfig: list,
            });
            this.setCurrentCardConfig();
        });
        if (!common.isLogin()) {
            return;
        }
        Promise.all([getGradeChangeRuleListV2(), getMallCardUpCondition()]).then(res => {
            this.initData(res);
        });
    },
    /**
     * 组件的方法列表
     */
    methods: {
        getCardTapUrl() {
            getMallExtentionConfig({
                ConfigKey: 'JGJUserCenterCardLink',
            }).then(res => {
                if (!res.d) {
                    return;
                }
                this.data.cardLink = res.d.ConfigValue;
            });
        },
        handleGoPointDetail(e) {
            const { current } = e.currentTarget.dataset;
            if (!current) {
                return;
            }
            // const { domain, mallId } = getApp().globalData
            // common.goRoutePage(`${domain}a/user/${mallId}/Right/Privilege`)
            common.goRoutePage(this.data.cardLink);
        },
        setCurrent() {
            const { swiperData } = this.data;
            const { userInfo } = this.properties;
            if (swiperData.length === 0 || !(userInfo === null || userInfo === void 0 ? void 0 : userInfo.CardTitle)) {
                return;
            }
            const index = swiperData.findIndex((n) => userInfo.CardTitle === n.Title);
            swiperData.splice(0, index);
            this.setData({
                localCurrent: 0,
                current: 0,
                swiperData: swiperData,
            });
        },
        setUpgradeNeedValue() {
            const { MCGradeChangeRuleList, swiperData } = this.data;
            if (swiperData.length === 0 || (MCGradeChangeRuleList === null || MCGradeChangeRuleList === void 0 ? void 0 : MCGradeChangeRuleList.length) === 0) {
                return;
            }
            MCGradeChangeRuleList === null || MCGradeChangeRuleList === void 0 ? void 0 : MCGradeChangeRuleList.forEach((m) => {
                const upgradeText = m.UpgradeList[0];
                // const card = upgradeText
                //   .split('累计')[0]
                //   .split('连续')[0]
                //   .split('最近')[0]
                //   .split('消费满')[0]
                const upgradeNeedValueMatched = upgradeText.match(/\d+/);
                const nextIndex = swiperData.findIndex((n) => n.Title === m.MemberCardName);
                if (nextIndex === -1) {
                    return;
                }
                /* 下一级 */
                // @ts-ignore
                const currentLevel = swiperData[nextIndex].CardLevel;
                // @ts-ignore
                const index = swiperData.findIndex((n) => n.CardLevel === currentLevel);
                if (index === -1) {
                    return;
                }
                // @ts-ignore
                swiperData[index].upgradeNeedValue = upgradeNeedValueMatched[0];
            });
            this.setData({
                swiperData,
            });
        },
        initData([res1, res2]) {
            var _a;
            if (res1.d) {
                const { MCGradeChangeRuleList } = res1.d;
                this.data.MCGradeChangeRuleList = MCGradeChangeRuleList;
                this.setUpgradeNeedValue();
            }
            if (res2.d) {
                const { GradeConditionList } = res2.d;
                this.setData({
                    CurrentValue: GradeConditionList && ((_a = GradeConditionList[0]) === null || _a === void 0 ? void 0 : _a.CurrentValue),
                });
            }
        },
        getData() {
            const { mallId } = getApp().globalData;
            /* 权益 */
            getMallCardConfig({}, `?_mid=${mallId}`).then(res => {
                if (!res.d) {
                    return;
                }
                const swiperData = res.d || [];
                // const {
                //   d: { MemberCardConfigList: swiperData, MenberPrivilegeList },
                // } = res
                // const rightItem = MenberPrivilegeList[0] || {}
                // const { CardTypePrivilegeList, ...reset } = rightItem
                // swiperData?.forEach(n => {
                //   const fund = CardTypePrivilegeList?.find(m => m.MemberCardConfigID === n.ID)
                //   if (fund) {
                //     n.right = {
                //       ...fund,
                //       ...reset,
                //     }
                //   }
                // })
                this.data.swiperData = swiperData;
                this.setCurrent();
                this.setData({
                    swiperData,
                });
                this.setCurrentCardConfig();
                this.setUpgradeNeedValue();
            });
        },
        /**
         * @describe: 获取当前卡的配置
         * @user: holmes
         * @date: 2022/4/11
         * @params:
         * @return:
         */
        setCurrentCardConfig() {
            const { swiperData, current, cardConfig } = this.data;
            if (swiperData.length === 0 || cardConfig.length === 0) {
                return 0;
            }
            const currentCard = swiperData[current];
            const currentConfig = cardConfig.find((n) => n.card === currentCard.Title);
            this.setData({
                currentConfig: currentConfig || {},
                // @ts-ignore
                swiperData: swiperData === null || swiperData === void 0 ? void 0 : swiperData.map((n) => {
                    const fundItem = cardConfig.find((m) => m.card === n.Title);
                    console.log(fundItem);
                    return Object.assign(Object.assign({}, n), { config: fundItem || {} });
                }),
            });
            this.triggerEvent('cardConfigChange', currentConfig);
        },
        swiperChange(e) {
            // 防止非用户触发
            if (!e.detail.source)
                return;
            this.data.current = e.detail.current;
            this.setData({});
            this.data.localCurrent = e.detail.current;
        },
        //跳转页面
        gotoPage: function (e) {
            const { url } = e.currentTarget.dataset;
            common.goRoutePage(url);
        },
    },
});
