using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests.Rule.Param
{
    public class GetCBHByPageParamTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new GetCBHByPageParam();
            param.IBRID.ShouldBe(0);
            param.UserID.ShouldBe(0);
            param.IARID.ShouldBe(0);
            param.MallID.ShouldBe(0);
            param.PageIndex.ShouldBe(1);
            param.PageSize.ShouldBe(10);
            param.Header.ShouldNotBeNull();
            // TODO: 不需要默认设置token的吗？
            param.Header.Token.ShouldBeNullOrEmpty();

            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void IsValid_ShouldValid_WhenValidParams()
        {
            var param = new GetCBHByPageParam();

            param.IBRID = 1;
            param.IARID = 1;
            param.UserID = 1;
            param.MallID = 1;
            param.IsValid().ShouldBeTrue();

            param.IBRID = int.MaxValue;
            param.IARID = int.MaxValue;
            param.UserID = int.MaxValue;
            param.MallID = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
    }
}