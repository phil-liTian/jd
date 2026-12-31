let OcrTemplateTooltips = {
    data: {
        "ShopID": "·必填，必须是商场下合法商户（商户非冻结、未删除）\n·编辑时无法修改",
        "TemplateCode": "·必填，仅可输入数字、字母，最大20字符\n·同商场商户下，模板编号不能重复",
        "TemplateIndependent": "·必填，0-低等级模板；1-高等级模板",
        "ShopAlias": "·必填，输入参考：adidas|阿迪达斯|阿迪中国\n·多词块以|分割，最多10个词块，单个词块最大20字符",
        "ShopAlias2": "·输入参考：010-32122743|北大街218号|扫码成为会员\n·多词块以|分割，最多10个词块，单个词块最大20字符",
        "TemplateDivide": "·输入参考：default:请扫二维码|会员积分;002:#\n·其中default、002是key，如果本字段输入，必须填入两个key值及以上，最多10个key值，且必须包含default\n·key与key之间以 ; 分割，key仅可输入数字、字母，最大20字符\n·value部分多词块以|分割，一个key最多10个value词块，单个词块最大20字符\n· # 代表空词块，默认权重0.7",
        "InvoiceAlias": "·输入参考：320828122131111|星巴克咖啡有限公司\n·多词块以|分割，最多10个词块，单个词块最大20字符",
        "TradeNoOut": "·必填，0-不输出；1-输出",
        "TradeNoPrefix": "·流水号输出时必填，输入参考：单号-1|流水号+1|No\n·多词块以|分割，最多10个词块，单个词块最大22字符\n·支持+-N行，N<=9",
        "TradeNoType": "·流水号输出时必填\n·0-字母或数字（必须含数字），允许 . - ( ) | 分割\n·1-字母或数字（必须含数字），不允许 . - ( ) | 分割\n·2-取纯数字，允许 . - ( ) | 分割\n·3-取纯数字，不允许 . - ( ) | 分割）",
        "TradeNoAdvcomp": "·最大20字符，输入参考I：YYYYMMDDhhmmss；输入参考II：Ser.\n·YYYY 匹配4位年；YY匹配2位年；MM匹配月；DD匹配日\n·hh匹配时；mm匹配分；ss匹配秒\n·支持YYYYMMDDhhmmss、YYMMDD、MMDDhh等组合，以识别的日期时间特定位补全流水号\n·如果未匹配预设格式，则取用整个输入字块补全流水号",
        "TradeNoStart": "·流水号输出时必填，可支持输入-100至100之间整数",
        "TradeNoBaseLen": "·流水号输出时必填，可支持输入0至30之间整数",
        "TradeNoMinLen": "·流水号输出时必填，可支持输入0至30之间整数",
        "TradeAmountPrefix": "·必填，输入参考：应收-1|实付+1|支付宝\n·多词块以|分割，最多10个词块，单个词块最大22字符\n·支持+-N行，N<=9",
        "TradeAmountMax": "·必填，可支持输入10-99999999之间整数或小数",
        "TradeAmountMin": "·必填，可支持输入大于1整数或小数，且必须小于交易金额上限值",
        "TradeAmountNumType": "·必填，0-小数整数皆可；1-仅小数；2-仅整数；3-仅小数取整",
        "TradeDatePrefix": "·输入参考：日期-1|打印时间+1|结算时间\n·多词块以|分割，最多10个词块，单个词块最大22字符\n·支持+-N行，N<=9",
        "TradeTimePrefix": "·输入参考：日期-1|打印时间+1|结算时间\n·多词块以|分割，最多10个词块，单个词块最大22字符\n·支持+-N行，N<=9",
        "TradeDateTpl": "·必填，输入参考：yyyy-mm-dd|yy/mm/dd|ddMyy\n·多词块以|分割，最多10个词块，单个词块最大10字符\n·常规模式支持 - / . 年月 等连接符（或无连接符），yyyy（或yy）mm dd 自定义顺序组合，其中必须包含mm dd（但不能仅为mmdd）\n·文本型月份时，支持M通配，无需连接符，yyyy（或yy） M dd 自定义顺序组合，其中必须包含M dd",
        "TradeTimeTpl": "·必填，输入参考：hh:mm:ss|hh:mm\n·多词块以|分割，最多10个词块，单个词块最大11字符\n·常规模式仅支持 : 连接符,hh mm ss按照固定顺序组合，其中必须包含hh mm\n·支持hh*mm*ss对特殊、异常时间格式通配",
        "TradeDateReverse": "·必填，0-顺序；1-逆序",
        "TradeTimeReverse": "·必填，0-顺序；1-逆序",
        "TradeTimeZero": "·必填，0-不允许；1-允许",
        "TradeTimeZeroDefault": "·可支持输入hh:mm:ss类型合法时间值，输入参考：10:00:00",
        "MallAlias": "·输入参考： 北大街183号|北京荟聚中心|春望地铁站\n·多词块以|分割，最多10个词块，单个词块最大20字符",
        "RiskAlias": "·输入参考：优惠买单|积分抵扣|储值卡\n·多词块以|分割，最多10个词块，单个词块最大20字符",
        "InvalidAlias": "·输入参考：退款单|点菜单|银联流水\n·多词块以|分割，最多10个词块，单个词块最大20字符"
    },
    init: function () {
        let tooltips = this.data;
        if (tooltips && tooltips) {
            for (let key in tooltips) {
                let item = tooltips[key];
                let $that = $('.form-control[name="' + key + '"]').parents('.form-group').find('.tooltips');
                if ($that) {
                    $that.attr('data-html', 'true');
                    $that.attr('data-placement', 'right');
                    $that.attr('data-toggle', 'tooltip');
                    $that.attr('data-original-title', item.replaceAll('\n', '<br/>'));
                    $that.html($('#help_icon').html());
                }
            }
        }
        $("[data-toggle='tooltip']").tooltip();
    }
}