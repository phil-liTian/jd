var VDLListView = (function () {
    var PlatformTypeEnum = {
        1: '项目券',
        3: '微信券',
        5: '武商券',
        6: '云闪付券',
        7: '昂捷券',
        8: '科传券',
        9: '宜家券',
    };
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
    }

    function escapeAttr(text) {
        if (text === null || text === undefined) return '';
        var html = escapeHtml(text);
        return html
            .replace(/"/g, '&' + 'quot;')
            .replace(/'/g, '&' + '#39;');
    }

    function pad2(value) {
        value = Number(value) || 0;
        return value < 10 ? ('0' + value) : String(value);
    }

    function formatDateTime(dateStr) {
        if (!dateStr) return '';
        var raw = String(dateStr);
        if (raw.indexOf('0001-01-01') > -1) return '';
        try {
            var date = new Date(raw);
            if (isNaN(date.getTime())) return escapeHtml(raw);
            return date.getFullYear() + '-' + pad2(date.getMonth() + 1) + '-' + pad2(date.getDate()) + ' '
                + pad2(date.getHours()) + ':' + pad2(date.getMinutes()) + ':' + pad2(date.getSeconds());
        } catch (e) {
            return escapeHtml(raw);
        }
    }

    function getMap(list, keyName) {
        var map = {};
        if (!list || !list.length) return map;
        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var key = item[keyName];
            if (key !== null && key !== undefined && key !== '') {
                map[String(key)] = item;
            }
        }
        return map;
    }

    function getRuleMap(ruleList) {
        var map = {};
        if (!ruleList || !ruleList.length) return map;
        for (var i = 0; i < ruleList.length; i++) {
            var item = ruleList[i] || {};
            if (item.CouponID !== null && item.CouponID !== undefined) {
                map[String(item.CouponID)] = item;
            }
            if (item.ID !== null && item.ID !== undefined && map[String(item.ID)] === undefined) {
                map[String(item.ID)] = item;
            }
        }
        return map;
    }

    function getPlatformTypeText(item) {
        return item.PlatformTypeDesc || item.PlatformTypeText || item.PlatformTypeName || item.PlatformType || '';
    }

    function getLevelTypeText(item) {
        return item.LevelTypeDesc || item.LevelTypeText || item.LevelTypeName || item.LevelType || '';
    }

    function getTypeText(item) {
        return item.TypeDesc || item.TypeText || item.TypeName || item.Type || '';
    }

    function getVerificationText(item) {
        return item.VerificationDesc || item.VerificationText || item.VerificationName || item.Verification || '';
    }

    function getStateText(item) {
        return item.StateDesc || item.StateText || item.StateName || item.State || '';
    }

    function getUseStateText(item) {
        return item.UseStateDesc || item.UseStateText || item.UseStateName || item.UseState || '';
    }

    function getPutInLevelTypeText(item) {
        return item.PutInLevelTypeDesc || item.PutInLevelTypeText || item.PutInLevelTypeName || item.PutInLevelType || '';
    }

    function getMallIDArray(joinMallList) {
        var result = [];
        if (!joinMallList || !joinMallList.length) return result;
        for (var i = 0; i < joinMallList.length; i++) {
            var mall = joinMallList[i] || {};
            if (mall.Id !== null && mall.Id !== undefined && mall.Id !== '') {
                result.push(mall.Id);
            }
        }
        return result;
    }

    function isUseStateUsed(item) {
        var useState = item.UseState;
        return useState === 1 || useState === '1' || String(useState).toLowerCase() === 'used';
    }

    function formatVCode(vCode, item, config) {
        var value = vCode || '';
        if (!value) return '';
        if (isUseStateUsed(item) || config.VCodeShow === false) {
            return value;
        }

        var text = String(value);
        if (text.length <= 2) return text;
        return text.substring(0, 1) + '*******' + text.substring(text.length - 1);
    }

    function getRuleUrl(item) {
        return '/a/coupon/CardVoucher/CardVoucherEdit?cvrid=' + encodeURIComponent(item.CVRID || 0)
            + '&mallID=' + encodeURIComponent(item.MallID || 0)
            + '&cvTypeID=' + encodeURIComponent(item.Type || 0)
            + '&groupID=1';
    }

    function getGroupRuleUrl(item) {
        return '/a/coupon/CardVoucher/CardVoucherEdit?cvrid=' + encodeURIComponent(item.CouponCenterRuleID || 0)
            + '&mgroupID=' + encodeURIComponent(item.GroupID || 0)
            + '&cvTypeID=' + encodeURIComponent(item.Type || 0);
    }

    function getUserInfoUrl(item, config) {
        var site = config.siteMPUser || '/';
        if (site.charAt(site.length - 1) !== '/') {
            site += '/';
        }
        return '/a/user/Member/UserInfoDetail?mallID=' + encodeURIComponent(item.MallID || 0) + '&userid=' + encodeURIComponent(item.UserID || 0);
    }

    function getDonationLink(item) {
        return '/a/coupon/CouponDonation/List?mallID=' + encodeURIComponent(item.MallID || 0) + '&vcode=' + encodeURIComponent(item.VCode || '') + '&groupID=1';
    }

    function getCouponDescText(item, ruleItem) {
        return ruleItem.CouponDesc || ruleItem.Desc || item.CouponDesc || item.Desc || '';
    }

    function getPartTimeText(ruleItem) {
        if (!ruleItem) return '任意时段可用';
        if (ruleItem.PartTimeDesc) return ruleItem.PartTimeDesc;
        if (ruleItem.PartTimeText) return ruleItem.PartTimeText;
        if (ruleItem.IsPartTimeUse === false) return '任意时段可用';
        return '任意时段可用';
    }

    function getApplyBusinessText(ruleItem) {
        if (!ruleItem) return '全部业务';
        if (ruleItem.IsAllApplyBusiness) return '全部业务';
        return ruleItem.ApplyChannelDesc || '部分业务';
    }

    function getUseDesc(ruleItem) {
        if (!ruleItem) return '';
        return ruleItem.UseDesc || '';
    }

    function getJoinMallCell(vr) {
        if (!vr || !vr.JoinMallList || !vr.JoinMallList.length) return '';
        var mallIDs = getMallIDArray(vr.JoinMallList).join(',');
        return '<a href="javascript:;" class="a_JoinMall" data-desc="' + escapeAttr(mallIDs) + '">适用项目</a>';
    }

    function toLowerText(value) {
        return String(value === null || value === undefined ? '' : value).toLowerCase();
    }

    function isShopVerification(item) {
        var verification = item.Verification;
        var verificationText = getVerificationText(item);
        var numberValue = Number(verification);
        var textValue = toLowerText(verification);
        return numberValue === 3 || textValue === 'shopverification' || verificationText === '商户';
    }

    function isMallVerification(item) {
        var verification = item.Verification;
        var verificationText = getVerificationText(item);
        var numberValue = Number(verification);
        var textValue = toLowerText(verification);
        return numberValue === 2 || textValue === 'mallverification' || verificationText === '项目';
    }

    function isShopLevel(item) {
        var levelType = item.LevelType;
        var levelText = getLevelTypeText(item);
        var numberValue = Number(levelType);
        var textValue = toLowerText(levelType);
        return numberValue === 3 || textValue === 'shop' || levelText === '商户';
    }

    function isGroupLevel(item) {
        var levelType = item.LevelType;
        var levelText = getLevelTypeText(item);
        var numberValue = Number(levelType);
        var textValue = toLowerText(levelType);
        return numberValue === 3 || textValue === 'group' || levelText === '集团';
    }

    function isCreateSelf(item) {
        var createLevelType = item.CreateLevelType;
        var numberValue = Number(createLevelType);
        var textValue = toLowerText(createLevelType);
        return numberValue === 1 || textValue === 'oneself';
    }

    function getOperatorTimeText(item) {
        if (!item || !item.OperatorTime) return '';
        var raw = String(item.OperatorTime);
        try {
            var date = new Date(raw);
            if (!isNaN(date.getTime()) && date <= new Date(1910, 0, 1)) {
                return '';
            }
        } catch (e) {
        }
        return formatDateTime(raw);
    }

    function getJoinShopCell(item, vr) {
        if (!isShopVerification(item)) return '';
        if (!vr) return '';

        var joinMallList = vr.JoinMallList || [];

        var joinShopList = vr.JoinShopList || [];


        if (isShopLevel(item) && joinShopList.length > 0) {
            return escapeHtml(joinShopList[0].Name || '');
        }

        if (!joinShopList.length) return '';
        if(joinMallJson){
             joinMallJson.ID = joinMallJson.Id
        }
        var joinMallJson = escapeAttr(JSON.stringify(joinMallList));
        var joinShopJson = escapeAttr(JSON.stringify(joinShopList));
        return '<a href="javascript:;" class="a_JoinShop" data-joinmalljson="' + joinMallJson + '" data-joinshopjson="' + joinShopJson + '">' + joinShopList.length + '个商户</a>';
    }


    function getVerificationObjectText(item) {
        if (isMallVerification(item)) {
            return item.OperatorMallName || '';
        }
        return item.OperatorShopName || '';
    }

    function getHeader(config) {
        var isGroup = !!config.isGroup;
        var qthcolor1Count = isGroup ? 12 : 14;
        var qthcolor4Count = isGroup ? 5 : 4;

        var html = '<table id="qtableCouponList" class="row-border order-column" style="width:100%;">';
        html += '<thead>';
        html += '<tr>';
        html += '<th colspan="' + qthcolor1Count + '" class="qthcolor1">券基础信息</th>';
        html += '<th colspan="2" class="qthcolor2">归属用户信息</th>';
        html += '<th colspan="4" class="qthcolor3">券使用条件</th>';
        html += '<th colspan="' + qthcolor4Count + '" class="qthcolor4">发券信息</th>';
        html += '<th colspan="2" class="qthcolor5">转赠信息</th>';
        html += '<th colspan="8" class="qthcolor6">核销信息</th>';
        html += '<th colspan="4" class="qthcolor7">券渠道信息</th>';
        html += '<th class="qthcolor8"></th>';
        html += '</tr>';

        html += '<tr>';
        html += '<th class="qthbg1">编号</th>';
        html += '<th class="qthbg1">券渠道</th>';
        if (!isGroup) html += '<th class="qthbg1">券属性</th>';
        html += '<th class="qthbg1">券类型</th>';
        html += '<th class="qthbg1">集团券模板编号</th>';
        html += '<th class="qthbg1">项目券模板编号</th>';
        if (!isGroup) html += '<th class="qthbg1">商户券模板编号</th>';
        html += '<th class="qthbg1">券名称</th>';
        html += '<th class="qthbg1">券码</th>';
        html += '<th class="qthbg1">券说明信息</th>';
        html += '<th class="qthbg1">券有效期</th>';
        html += '<th class="qthbg1">可用时段</th>';
        html += '<th class="qthbg1">券适用业务</th>';
        html += '<th class="qthbg1">券使用须知</th>';

        html += '<th class="qthbg2">手机号</th>';
        html += '<th class="qthbg2">UID</th>';

        html += '<th class="qthbg3">适用项目</th>';
        html += '<th class="qthbg3">核销方</th>';
        html += '<th class="qthbg3">券适用商户</th>';
        html += '<th class="qthbg3">券状态</th>';

        html += '<th class="qthbg4">券投放主体类型</th>';
        if (isGroup) html += '<th class="qthbg4">发券项目</th>';
        html += '<th class="qthbg4">发券业务</th>';
        html += '<th class="qthbg4">发券业务名称</th>';
        html += '<th class="qthbg4">发券时间</th>';

        html += '<th class="qthbg5">功能状态</th>';
        html += '<th class="qthbg5">转赠上限</th>';

        html += '<th class="qthbg6">使用状态</th>';
        html += '<th class="qthbg6">核销业务</th>';
        html += '<th class="qthbg6">核销订单金额(元)</th>';
        html += '<th class="qthbg6">核销订单号</th>';
        html += '<th class="qthbg6">核销时间</th>';
        html += '<th class="qthbg6">核销项目</th>';
        html += '<th class="qthbg6">核销对象</th>';
        html += '<th class="qthbg6">核销人帐号</th>';

        html += '<th class="qthbg7">一级渠道ID</th>';
        html += '<th class="qthbg7">二级渠道ID</th>';
        html += '<th class="qthbg7">三级渠道ID</th>';
        html += '<th class="qthbg7">四级渠道ID</th>';

        html += '<th class="qthbg8">操作</th>';
        html += '</tr>';
        html += '</thead>';

        return html;
    }

    function getTableBody(data, config) {
        var isGroup = !!config.isGroup;
        var list = data.list || data.List || [];
        var ruleMap = getRuleMap(data.ruleList || data.CVRuleList || []);
        var putInChannelMap = getMap(data.putInChannelList || data.PutInChannelList || [], 'Id');
        var useChannelMap = getMap(data.useChannelList || data.UseChannelList || [], 'ChannelEnumValue');
        var vrMap = getMap(data.vrList || data.VerifiRuleList || [], 'Id');
        var emptyColCount = isGroup ? 38 : 39;

        var html = '<tbody>';
        if (!list || list.length === 0) {
            html += '<tr><td colspan="' + emptyColCount + '" style="text-align:center;">暂无数据</td></tr>';
            html += '</tbody>';
            return html;
        }

        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var ruleItem = ruleMap[String(item.Id || '')] || {};
            var putInChannelItem = putInChannelMap[String(item.PutInChannelID || '')] || {};
            var useChannelItem = useChannelMap[String(item.VerificationSource || '')] || {};
            var vr = vrMap[String(item.VerifiRuleVersionID || '')] || null;

            var groupRuleNo = ruleItem.GroupRuleNo || item.GroupRuleNo || '';
            var couponCenterRuleNo = ruleItem.CouponCenterRuleNo || item.CouponCenterRuleNo || '';
            var shopRuleNo = ruleItem.ShopRuleNo || item.ShopRuleNo || '';
            var isGroupSelf = String(item.LevelType).toLowerCase() === 'group' && isCreateSelf(item);

            if (isGroupSelf) {
                couponCenterRuleNo = '';
            }

            html += '<tr>';

            html += '<td name="id" data-mallid="' + escapeAttr(item.MallID) + '">' + escapeHtml(item.Id) + '</td>';
            html += '<td name="platformType">' + escapeHtml(PlatformTypeEnum[getPlatformTypeText(item)]) + '</td>';
            if (!isGroup) {
                html += '<td name="levelType">' + escapeHtml(getLevelTypeText(item)) + '</td>';
            }
            html += '<td name="type">' + escapeHtml(getTypeText(item)) + '</td>';

            if (isGroup) {
                html += '<td name="groupRuleNo"><a href="' + getGroupRuleUrl(item) + '" target="_blank">' + escapeHtml(groupRuleNo) + '</a></td>';
            } else {
                html += '<td name="groupRuleNo">' + escapeHtml(groupRuleNo) + '</td>';
            }

            if (isGroup || isShopLevel(item)) {
                if (isShopLevel(item) && isCreateSelf(item)) {
                    html += '<td name="ruleNo"></td>';
                } else {
                    html += '<td name="ruleNo">' + escapeHtml(couponCenterRuleNo) + '</td>';
                }
            } else {
                html += '<td name="ruleNo"><a href="' + getRuleUrl(item) + '" target="_blank">' + escapeHtml(couponCenterRuleNo) + '</a></td>';
            }

            if (!isGroup) {
                if (isShopLevel(item)) {
                    html += '<td name="shopRuleNo">' + escapeHtml(isCreateSelf(item) ? couponCenterRuleNo : shopRuleNo) + '</td>';
                } else {
                    html += '<td name="shopRuleNo"></td>';
                }
            }

            html += '<td name="name">' + escapeHtml(item.Name) + '</td>';
            html += '<td name="vcode">' + escapeHtml(formatVCode(item.VCode, item, config)) + '</td>';
            html += '<td><a href="javascript:;" class="a_couponDesc" data-title="券说明信息详情" data-desc="' + escapeAttr(getCouponDescText(item, ruleItem)) + '">详情</a></td>';
            html += '<td>' + formatDateTime(item.EnableTime) + ' 至 ' + formatDateTime(item.OverdueTime) + '</td>';

            var partTimeText = getPartTimeText(ruleItem);
            if (partTimeText === '任意时段可用') {
                html += '<td>任意时段可用</td>';
            } else {
                html += '<td><a href="javascript:;" class="a_couponDesc" data-title="可用时段详情" data-desc="' + escapeAttr(partTimeText) + '">部分时段可用</a></td>';
            }

            var applyBusinessText = getApplyBusinessText(ruleItem);
            if (applyBusinessText === '全部业务') {
                html += '<td>全部业务</td>';
            } else {
                html += '<td><a href="javascript:;" class="a_couponDesc" data-title="券适用业务详情" data-desc="' + escapeAttr(applyBusinessText) + '">部分业务</a></td>';
            }

            html += '<td><a href="javascript:;" class="a_couponDesc" data-title="券使用须知详情" data-desc="' + escapeAttr(getUseDesc(ruleItem)) + '">详情</a></td>';

            html += '<td>' + escapeHtml(item.Mobile || '---') + '</td>';
            html += '<td><a target="_blank" href="' + getUserInfoUrl(item, config) + '">' + escapeHtml(item.UserID) + '</a></td>';

            html += '<td>' + getJoinMallCell(vr) + '</td>';
            html += '<td>' + escapeHtml(getVerificationText(item)) + '</td>';
            html += '<td>' + getJoinShopCell(item, vr) + '</td>';
            html += '<td>' + escapeHtml(getStateText(item)) + '</td>';

            html += '<td>' + escapeHtml(getPutInLevelTypeText(item)) + '</td>';
            if (isGroup) {
                html += '<td>' + escapeHtml(item.MallName) + '</td>';
            }
            html += '<td>' + escapeHtml(putInChannelItem.Name || '') + '</td>';
            html += '<td class="white-space-pre">' + escapeHtml(item.ThirdPartyName) + '</td>';
            html += '<td>' + formatDateTime(item.CreateTime) + '</td>';

            var donationCountDesc = '';
            if (item.IsDonation) {
                donationCountDesc = (ruleItem.DonationCount || 0) + '次';
                html += '<td><a target="_blank" href="' + getDonationLink(item) + '">允许转赠</a></td>';
            } else {
                html += '<td>不可转赠</td>';
            }
            html += '<td>' + escapeHtml(donationCountDesc) + '</td>';

            html += '<td name="useState">' + escapeHtml(getUseStateText(item)) + '</td>';
            html += '<td>' + escapeHtml(useChannelItem.Name || '') + '</td>';
            html += '<td>' + escapeHtml(item.OrderAmount) + '</td>';
            html += '<td>' + escapeHtml(item.OrderNo) + '</td>';
            html += '<td>' + getOperatorTimeText(item) + '</td>';
            html += '<td>' + escapeHtml(item.OperatorMallName) + '</td>';
            html += '<td>' + escapeHtml(getVerificationObjectText(item)) + '</td>';
            html += '<td>' + escapeHtml(item.OperatorName) + '</td>';

            html += '<td>' + escapeHtml(item.ThirdPartyID) + '</td>';
            html += '<td>' + escapeHtml(item.ThirdPartyItemID) + '</td>';
            html += '<td>' + escapeHtml(item.BussinessID) + '</td>';
            html += '<td>' + escapeHtml(item.TraceID) + '</td>';

            html += '<td><a href="javascript:;" name="a_couponLife">券生命周期</a></td>';
            html += '</tr>';
        }

        html += '</tbody>';
        return html;
    }

    function getTableFooter(data) {
        var html = '</table>';
        html += data.pagerHtml || '';
        return html;
    }

    function getListView(data, config) {
        data = data || {};
        config = config || data.config || {};
        if (config.isGroup === undefined) {
            config.isGroup = !!data.isGroup;
        }
        if (config.VCodeShow === undefined) {
            config.VCodeShow = false;
        }
        var html = '';
        html += getHeader(config);
        html += getTableBody(data, config);
        html += getTableFooter(data);
        return html;
    }

    return {
        getListView: getListView
    };
})();