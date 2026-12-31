var VCLListView = (function () {
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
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
            var year = date.getFullYear();
            var month = pad2(date.getMonth() + 1);
            var day = pad2(date.getDate());
            var hours = pad2(date.getHours());
            var minutes = pad2(date.getMinutes());
            var seconds = pad2(date.getSeconds());
            return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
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

    function getTypeText(item) {
        return item.TypeDesc || item.TypeText || item.TypeName || item.Type || '';
    }

    function getUseStateText(item) {
        return item.UseStateDesc || item.UseStateText || item.UseStateName || item.UseState || '';
    }

    function shouldShowFullVCode(item, config) {
        var useState = item.UseState;
        if (useState === 1 || useState === '1') return true;
        return !config.vCodeShow;
    }

    function maskVCode(vCode) {
        if (!vCode) return '';
        var text = String(vCode);
        if (text.length <= 2) return text;
        return text.substring(0, 1) + '*******' + text.substring(text.length - 1);
    }

    function getVCodeText(item, config) {
        var vCode = item.VCode || item.Vcode || '';
        if (shouldShowFullVCode(item, config)) {
            return vCode;
        }
        return maskVCode(vCode);
    }

    function isMgjChannel(channelItem) {
        return channelItem && channelItem.Name === '猫管家发券';
    }

    function isMallVerification(offlineCouponItem) {
        if (!offlineCouponItem) return false;
        var verification = offlineCouponItem.Verification;
        if (verification === 'MallVerification') return true;
        if (verification === 1 || verification === '1') return true;
        return false;
    }

    function getJoinMallNameText(offlineCouponItem) {
        if (!offlineCouponItem) return '--';
        var list = offlineCouponItem.JoinMallUserIDList || [];
        if (!list.length) return '--';
        var names = [];
        for (var i = 0; i < list.length; i++) {
            var user = list[i] || {};
            if (user.UName) {
                names.push(user.UName);
            } else if (typeof user === "string") {
                names.push(user);
            }
        }
        return names.length ? names.join(',') : '--';
    }

    function getIssuePartyInfo(channelItem, offlineCouponItem) {
        if (!isMgjChannel(channelItem)) {
            return {
                type: '--',
                name: '--'
            };
        }

        if (isMallVerification(offlineCouponItem)) {
            return {
                type: '项目',
                name: getJoinMallNameText(offlineCouponItem)
            };
        }

        var shopName = '';
        if (offlineCouponItem) {
            if (offlineCouponItem.JoinShop && offlineCouponItem.JoinShop.Name) {
                shopName = offlineCouponItem.JoinShop.Name;
            } else {
                shopName = offlineCouponItem.JoinShopName || '';
            }
        }

        return {
            type: '商户',
            name: shopName || '--'
        };
    }

    function getTableHeader() {
        var html = '<div class="x-responsive">';
        html += '<table class="table table-hover">';
        html += '<tr>';
        html += '<th>编号</th>';
        html += '<th>券种类</th>';
        html += '<th>券模板编号</th>';
        html += '<th>券名称</th>';
        html += '<th>券码</th>';
        html += '<th>发券方</th>';
        html += '<th>发券方名称</th>';
        html += '<th>券状态</th>';
        html += '<th>用户昵称</th>';
        html += '<th>用户手机号</th>';
        html += '<th>领取时间</th>';
        html += '<th>发放人</th>';
        html += '<th>核销时间</th>';
        html += '<th>核销人帐号</th>';
        html += '</tr>';
        return html;
    }

    function getRuleLink(item, ruleItem) {
        if (!ruleItem || !ruleItem.RuleNo) return '';
        var url = '/a/coupon/CardVoucher/CardVoucherEdit?cvrid=' + encodeURIComponent(item.CardVoucherRuleID || 0)
            + '&mallID=' + encodeURIComponent(item.MallID || 0)
            + '&cvTypeID=' + encodeURIComponent(item.Type || 0)
            + '&groupID=1';
        return '<a href="' + url + '" target="_blank">' + escapeHtml(ruleItem.RuleNo) + '</a>';
    }

    function getTableBody(data, config) {
        var list = data.list || data.List || [];
        var ruleMap = getMap(data.ruleList || data.CVRuleList || [], 'ID');
        var channelMap = getMap(data.channelList || data.ChannelList || [], 'ChannelNo');
        var offlineCouponMap = getMap(data.offlineCouponList || data.OfflineCouponList || [], 'PICMID');
        var sendCouponMap = getMap(data.sendCouponList || data.CardInfoIDList || [], 'CardVoucherInfoID');

        var html = '<tbody>';
        if (!list || list.length === 0) {
            html += '<tr><td colspan="999" style="text-align: center;">暂无数据</td></tr>';
            html += '</tbody>';
            return html;
        }

        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var ruleItem = ruleMap[String(item.CardVoucherRuleID || '')];
            var channelItem = channelMap[String(item.ChannelNo || '')];
            var offlineCouponItem = offlineCouponMap[String(item.PutInCouponManageID || '')];
            var sendCouponItem = sendCouponMap[String(item.ID || '')];
            var issuePartyInfo = getIssuePartyInfo(channelItem, offlineCouponItem);

            html += '<tr>';
            html += '<td>' + escapeHtml(item.ID) + '</td>';
            html += '<td>' + escapeHtml(getTypeText(item)) + '</td>';
            html += '<td>' + getRuleLink(item, ruleItem) + '</td>';
            html += '<td>' + escapeHtml(item.Name) + '</td>';
            html += '<td>' + escapeHtml(getVCodeText(item, config)) + '</td>';
            html += '<td>' + escapeHtml(issuePartyInfo.type) + '</td>';
            html += '<td>' + escapeHtml(issuePartyInfo.name) + '</td>';
            html += '<td>' + escapeHtml(getUseStateText(item)) + '</td>';
            html += '<td>' + escapeHtml(item.NickName || '---') + '</td>';
            html += '<td>' + escapeHtml(item.Mobile || '---') + '</td>';
            html += '<td>' + formatDateTime(item.ReceiveTime) + '</td>';
            html += '<td>' + escapeHtml(sendCouponItem ? (sendCouponItem.CreateName || '') : '') + '</td>';
            html += '<td>' + formatDateTime(item.OperatorTime) + '</td>';
            html += '<td>' + escapeHtml(item.OperatorName) + '</td>';
            html += '</tr>';
        }

        html += '</tbody>';
        return html;
    }

    function getTableFooter(data) {
        var html = '</table></div>';
        if (data.pagerHtml) {
            html += data.pagerHtml;
        } else {
            html += '<div id="pager"></div>';
        }
        return html;
    }

    function getListView(data, config) {
        data = data || {};
        config = config || data.config || {};
        if (config.vCodeShow === undefined) {
            config.vCodeShow = true;
        }

        var html = '';
        html += getTableHeader();
        html += getTableBody(data, config);
        html += getTableFooter(data);
        return html;
    }

    return {
        getListView: getListView
    };
})();