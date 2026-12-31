using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetIARListByIBRIDParamTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new GetIARListByIBRIDParam();
            param.IBRID.ShouldBe(0);
            param.UserID.ShouldBe(0);
            param.ConsumeMoney.ShouldBe(0);
            param.ConsumeNumber.ShouldBe(0);
            param.ConsumeScore.ShouldBe(0);
            param.PageIndex.ShouldBe(1);
            param.PageSize.ShouldBe(10);
            param.MallID.ShouldBe(0);
            param.Header.ShouldNotBeNull();
            // TODO: 不需要默认设置token的吗？
            param.Header.Token.ShouldBeNullOrEmpty();

            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void IsValid_ShouldValid_WhenValidParams()
        {
            var param = new GetIARListByIBRIDParam();

            param.IBRID = 1;
            param.MallID = 1;
            param.IsValid().ShouldBeTrue();

            param.IBRID = int.MaxValue;
            param.MallID = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
        
    }
}