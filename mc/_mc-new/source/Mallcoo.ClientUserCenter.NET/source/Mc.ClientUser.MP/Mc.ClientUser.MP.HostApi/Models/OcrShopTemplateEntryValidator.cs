using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FluentValidation;

namespace Mc.ClientUser.MP.HostApi.Models
{
    public class OcrShopTemplateEntryValidator : AbstractValidator<OcrShopTemplateEntry>
    {
        private const string REGEX_ONLY_WORD_OR_MATH = @"^[a-zA-Z0-9]+$";

        public OcrShopTemplateEntryValidator()
        {
            RuleFor(x => x.TemplateCode).NotEmpty().MaximumLength(20)
                .Must(x => Regex.IsMatch(x, REGEX_ONLY_WORD_OR_MATH))
                .WithMessage("必填，仅可输入数字、字母，最大20字符");
            RuleFor(x => x.TemplateIndependent).CustomValuesContainWithMessage(true, 0, 1);
            RuleFor(x => x.ShopAlias).CustomMultiWordsWithMessageRequired();
            RuleFor(x => x.ShopAlias2).CustomMultiWordsWithMessageOption();
            RuleFor(x => x.TemplateDivide).CustomTemplateDivideWithMessageOption();
            RuleFor(x => x.InvoiceAlias).CustomMultiWordsWithMessageOption();
            RuleFor(x => x.TradeNoOut).CustomValuesContainWithMessage(true, 0, 1);
            // 当TradeNoOut为1时，流水号类型、流水号前置词、流水号起始位、流水号基础长度、流水号最小长度字段必填
            RuleFor(x => x.TradeNoPrefix).NotEmpty().When(x => x.IsNeedTradeNoOut());
            RuleFor(x => x.TradeNoPrefix).CustomMultiWordsWithMessageOption(everyMaxLength: 22);
            RuleFor(x => x.TradeNoType).CustomValuesContainWithMessage(false, 0, 1, 2, 3);
            RuleFor(x => x.TradeNoAdvcomp).MaximumLength(20).WithMessage("最大20字符");
            RuleFor(x => x.TradeNoStart).GreaterThanOrEqualTo(-100).LessThanOrEqualTo(100).WithMessage("可支持输入-100至100之间整数");
            RuleFor(x => x.TradeNoBaseLen).GreaterThanOrEqualTo(0).LessThanOrEqualTo(30).WithMessage("可支持输入0至30之间整数");
            RuleFor(x => x.TradeNoMinLen).GreaterThanOrEqualTo(0).LessThanOrEqualTo(30).WithMessage("可支持输入0至30之间整数");
            RuleFor(x => x.TradeAmountPrefix).CustomMultiWordsWithMessageRequired(everyMaxLength: 22);
            RuleFor(x => x.TradeAmountMax).NotEmpty()
                .GreaterThanOrEqualTo(10)
                .LessThanOrEqualTo(99999999)
                .WithMessage("可支持输入10-99999999之间整数或小数");
            RuleFor(x => x.TradeAmountMin).NotEmpty()
                .GreaterThanOrEqualTo(1)
                //.LessThanOrEqualTo(1000)
                .LessThan(x => x.TradeAmountMax)
                .WithMessage("可支持输入大于1整数或小数，且必须小于交易金额上限值");
            RuleFor(x => x.TradeAmountNumType).CustomValuesContainWithMessage(true, 0, 1, 2, 3);
            RuleFor(x => x.TradeDatePrefix).CustomMultiWordsWithMessageOption(everyMaxLength: 22);
            RuleFor(x => x.TradeTimePrefix).CustomMultiWordsWithMessageOption(everyMaxLength: 22);
            RuleFor(x => x.TradeDateTpl).CustomMultiWordsWithMessageOption(everyMaxLength: 10);
            RuleFor(x => x.TradeTimeTpl).CustomMultiWordsWithMessageOption(everyMaxLength: 11);
            RuleFor(x => x.TradeDateReverse).CustomValuesContainWithMessage(true, 0, 1);
            RuleFor(x => x.TradeTimeReverse).CustomValuesContainWithMessage(true, 0, 1);
            RuleFor(x => x.TradeTimeZero).CustomValuesContainWithMessage(true, 0, 1);
            RuleFor(x => x.TradeTimeZeroDefault)
                .Must(x => string.IsNullOrWhiteSpace(x) || Regex.IsMatch(x, @"(?:2[0-3]|[01]?[0-9])[:.][0-5]?[0-9][:.][0-5]?[0-9]"))
                .WithMessage("可支持输入hh:mm:ss类型值（合法时间值）");
            RuleFor(x => x.MallAlias).CustomMultiWordsWithMessageOption(maxCount: 20);
            RuleFor(x => x.RiskAlias).CustomMultiWordsWithMessageOption(maxCount: 20);
            RuleFor(x => x.InvalidAlias).CustomMultiWordsWithMessageOption(maxCount: 20);
            RuleFor(x => x.StatusText).CustomValuesContainWithMessage(true, "启用", "禁用", "删除").When(x => x.IsImported);
        }

    }

    public static class OcrTemplateEntryBaseValidatorExtension
    {
        /// <summary>
        /// 字母或数字正则
        /// </summary>
        private const string REGEX_ONLY_WORD_OR_MATH = @"^[a-zA-Z0-9]+$";

        public static IRuleBuilderOptions<T, int> CustomValuesContainWithMessage<T>(this IRuleBuilder<T, int> me, bool required, params int[] values)
        {
            return me.Must(values.Contains)
                .WithMessage($"{(required ? "必填" : "可选")}，可支持输入{string.Join("、", values)}");
        }
        public static IRuleBuilderOptions<T, string> CustomValuesContainWithMessage<T>(this IRuleBuilder<T, string> me, bool required, params string[] values)
        {
            return me.Must(values.Contains)
                .WithMessage($"{(required ? "必填" : "可选")}，可支持输入{string.Join("、", values)}");
        }
        public static IRuleBuilderOptions<T, string> CustomTemplateDivideWithMessageOption<T>(this IRuleBuilder<T, string> me, int minKeyCount = 2, int maxKeyCount = 10, int maxCount = 10, int everyMaxLength = 20)
        {
            return me.Must(x =>
                {
                    if (string.IsNullOrWhiteSpace(x))
                    {
                        return true;
                    }

                    var keyValuePairs = x.Split(';')
                        .Select(a =>
                        {
                            var arr = a.Split(':');
                            var key = arr.FirstOrDefault();
                            var value = arr.LastOrDefault().Replace("#", "");
                            return new KeyValuePair<string, string>(key, value);
                        });
                    if (keyValuePairs.Count() < minKeyCount || keyValuePairs.Count() > maxKeyCount)
                    {
                        return false;
                    }

                    if (keyValuePairs.All(kv => kv.Key != "default"))
                    {
                        return false;
                    }

                    if (keyValuePairs.Any(kv => kv.Key.Length > everyMaxLength || !Regex.IsMatch(kv.Key, REGEX_ONLY_WORD_OR_MATH)))
                    {
                        return false;
                    }

                    if (keyValuePairs.Any(kv => !BeValidMultiWordsField(kv.Value, true)))
                    {
                        return false;
                    }

                    return true;
                })
                .WithMessage($"可选，必须{minKeyCount}个key值及以上，最多{maxKeyCount}个key值，且必须包含default;其中key仅可输入数字、字母，最大{everyMaxLength}字符;每个key的值的多词块以|分割，最多{maxKeyCount}个词块，单个词块最大{everyMaxLength}字符");
        }

        public static IRuleBuilderOptions<T, string> CustomMultiWordsWithMessageRequired<T>(this IRuleBuilder<T, string> me, int maxCount = 10, int everyMaxLength = 20)
        {
            return me.NotEmpty()
                .Must(x => BeValidMultiWordsField(x))
                .WithMessage($"必填，多词块以|分割，最多{maxCount}个词块，单个词块最大{everyMaxLength}字符");
        }

        public static IRuleBuilderOptions<T, string> CustomMultiWordsWithMessageOption<T>(this IRuleBuilder<T, string> me, int maxCount = 10, int everyMaxLength = 20)
        {
            return me.Must(x => BeValidMultiWordsField(x, true, maxCount))
                .WithMessage($"可选，多词块以|分割，最多{maxCount}个词块，单个词块最大{everyMaxLength}字符");
        }

        private static bool BeValidMultiWordsField(string input, bool option = false, int maxCount = 10, int everyMaxLength = 20)
        {
            if (option && string.IsNullOrWhiteSpace(input))
            {
                return true;
            }

            var items = input.Split('|');
            return items.Length <= maxCount && !items.Any(i => i.Length > everyMaxLength);
        }
    }
}