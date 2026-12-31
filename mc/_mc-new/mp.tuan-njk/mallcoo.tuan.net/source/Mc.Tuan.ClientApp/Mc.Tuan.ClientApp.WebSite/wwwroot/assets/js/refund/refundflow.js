var refundflow = {
    render: function (refundOrder, orderItem, phone, templateId, containerId) {
        var channelName = dataConfig.payType[refundOrder.Channel].name;
        var auditSuccess = '审核成功，正在发起退款';
        var auditFail = '审核失败，您的申请已被驳回，详情请拨打客服热线';
        var userCancel = '您已取消退款';
        var channelReturning = channelName + '正在发起退款，钱款将在1-7个工作日返还您的账户';
        var channelAbort = channelName + '已驳回您的退款请求，现已转入运营手动退款，如有疑问，请联系' + refundflow.getPhoneHtml(phone);
        var refundCanceled = '手动退款已取消';
        var refundSuccess = '退款完成，请耐心等待金额到账';
        var data = {};
        data.applyTime = util.dateFormat(new Date(refundOrder.ApplyTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        if (refundOrder.RefundStatus == 20) {//取消退款
            data.auditInfo = userCancel;
            data.auditTime = util.dateFormat(new Date(refundOrder.UserCancelTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        } else if (refundOrder.RefundStatus == 30) {//审核失败
            data.auditInfo = auditFail;
            data.auditTime = util.dateFormat(new Date(refundOrder.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        } else if (refundOrder.RefundStatus == 40) {//退款审核通过
            data.auditInfo = auditSuccess;
            data.auditTime = util.dateFormat(new Date(refundOrder.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");

            data.commitInfo = channelReturning;
            data.commitTime = data.auditTime;

        } else if (refundOrder.RefundStatus == 60) {//退款成功
            data.auditInfo = auditSuccess;
            data.auditTime = util.dateFormat(new Date(refundOrder.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");

            if (refundOrder.RefundFlow == 2) {//手动退款
                data.commitInfo = channelAbort;
                if (refundOrder.ManualRefundChannel) $('#refundChannel').html(refundOrder.ManualRefundChannel);
            } else {
                data.commitInfo = channelReturning;
            }
            data.commitTime = data.auditTime;

            data.resultInfo = refundSuccess;
            data.resultTime = util.dateFormat(new Date(refundOrder.RefundTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        } else if (refundOrder.RefundStatus == 70) {//退款失败
            if (orderItem.RefundAvailable) {
                index.showRefundBtn();
            }
            data.auditInfo = auditSuccess;
            data.auditTime = util.dateFormat(new Date(refundOrder.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");

            data.commitInfo = channelAbort;
            data.commitTime = data.auditTime;

            data.resultInfo = refundCanceled;
            data.resultTime = util.dateFormat(new Date(refundOrder.ManualRefundTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        } else if (refundOrder.RefundStatus == 80) {//手动退款中
            data.auditInfo = auditSuccess;
            data.auditTime = util.dateFormat(new Date(refundOrder.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");

            data.commitInfo = channelAbort;
            data.commitTime = util.dateFormat(new Date(refundOrder.ManualRefundTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
        }
        var template = doT.template($('#' + templateId).html());
        var html = template(data);
        var container = $('#' + containerId).html(html);
        $(container.children()[0]).addClass('act').addClass('fc_default');
    },
    getPhoneHtml: function (phone) {
        var html = '';
        if (!$IsFromApp) {
            html = '<a href="tel:' + phone + ';">' + phone + '</a>';
        } else {
            html = '<a href="javascript:void(0);" onclick="appNative.device.phoneCall(' + phone + ');">' + phone + '</a>';
        }
        return html;
    },
};